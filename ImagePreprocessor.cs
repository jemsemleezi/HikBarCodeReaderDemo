using System;
using System.Collections.Generic;
using VisionDesigner;
using VisionDesigner.ColorConvert;
using VisionDesigner.ImageAffineTransform;
using VisionDesigner.ImageBinary;
using VisionDesigner.ImageEnhance;
using VisionDesigner.ImageFilter;
using VisionDesigner.ImageMorph;
using static HikBarCodeReaderDemo.PreprocessingForm;

namespace HikBarCodeReaderDemo
{
    public class ImagePreprocessor
    {

        [System.Diagnostics.DebuggerStepThrough]
        public static void Trace(string msg) { }

        internal static void SafeDispose(object obj)
        {
            if (obj == null) return;
            try
            {
                if (obj is IDisposable disposable)
                    disposable.Dispose();
                else
                {
                    var method = obj.GetType().GetMethod("Dispose", Type.EmptyTypes);
                    method?.Invoke(obj, null);
                }
            }
            catch { }
            GC.SuppressFinalize(obj);
        }

        /// <summary>
        /// 抑制 tool.Result / .OutputImage 等临时 RCW 的 finalizer，
        /// 防止 Dispose tool 后这些中间 RCW 的 finalizer 二次释放 COM 对象。
        /// 必须在 tool.Dispose() 之前调用。
        /// </summary>
        internal static void SuppressToolResultFinalizers(object tool)
        {
            try
            {
                var t = tool.GetType();
                var resultProp = t.GetProperty("Result");
                if (resultProp != null)
                {
                    var result = resultProp.GetValue(tool, null);
                    if (result != null)
                    {
                        GC.SuppressFinalize(result);
                        var outputProp = result.GetType().GetProperty("OutputImage");
                        if (outputProp != null)
                        {
                            var outputImage = outputProp.GetValue(result, null);
                            if (outputImage != null)
                                GC.SuppressFinalize(outputImage);
                        }
                    }
                }
                var basicParamProp = t.GetProperty("BasicParam");
                if (basicParamProp != null)
                {
                    var basicParam = basicParamProp.GetValue(tool, null);
                    if (basicParam != null)
                        GC.SuppressFinalize(basicParam);
                }
            }
            catch { }
        }

        public CMvdImage Preprocess(CMvdImage inputImage, PreprocessingConfig config, List<PreprocessStep> steps)
        {
            Trace($"Preprocess: Enter Run#, steps={string.Join(",", steps)}");
            if (inputImage == null) throw new ArgumentNullException(nameof(inputImage));

            CMvdImage current = ImageHelper.SafeClone(inputImage);
            Trace("Preprocess: Clone OK");
            CMvdImage next = null;

            try
            {
                foreach (var step in steps)
                {
                    switch (step)
                    {
                        case PreprocessStep.ColorConvert:
                            if (config.EnableColorConvert)
                                next = ColorConvert(current, config.ColorModel);
                            break;
                        case PreprocessStep.Scale:
                            if (config.EnableScale)
                                next = ScaleImage(current, config.ScaleFactor);
                            break;
                        case PreprocessStep.Enhance:
                            if (config.EnableGamma || config.EnableContrast || config.EnableBrightness)
                                next = EnhanceImage(current, config);
                            break;
                        case PreprocessStep.Filter:
                            if (config.EnableFilter)
                                next = FilterImage(current, config);
                            break;
                        case PreprocessStep.Sharpen:
                            if (config.EnableSharpen)
                                next = SharpenImage(current, config);
                            break;
                        case PreprocessStep.Morphology:
                            if (config.EnableMorphology)
                                next = MorphologyImage(current, config);
                            break;
                        case PreprocessStep.Invert:
                            if (config.EnableInvert)
                                next = InvertImage(current);
                            break;
                        case PreprocessStep.Binary:
                            if (config.EnableBinary)
                                next = BinaryImage(current, config);
                            break;
                    }

                    if (next != null)
                    {
                        SafeDispose(current);
                        current = next;
                        next = null;
                    }
                }

                Trace("Preprocess: return to caller");
                return current;
            }
            catch
            {
                SafeDispose(current);
                SafeDispose(next);
                throw;
            }
        }

        private CMvdImage ColorConvert(CMvdImage image, int model)
        {
            Trace("Enter ColorConvert");
            Trace("ColorConvert: before input.Clone");
            var input = ImageHelper.SafeClone(image);
            Trace("ColorConvert: input.Clone OK");
            try
            {
                if (input.PixelFormat != MVD_PIXEL_FORMAT.MVD_PIXEL_RGB_RGB24_C3)
                {
                    Trace("ColorConvert: before ConvertImagePixelFormat");
                    input.ConvertImagePixelFormat(MVD_PIXEL_FORMAT.MVD_PIXEL_RGB_RGB24_C3);
                    Trace("ColorConvert: ConvertImagePixelFormat OK");
                }

                Trace("ColorConvert: before new tool");
                var toolcc = new CColorConvertTool();
                try
                {
                    Trace("ColorConvert: tool created");
                    Trace("ColorConvert: before InputImage");
                    toolcc.InputImage = input;
                    Trace("ColorConvert: InputImage OK");

                    switch (model)
                    {
                        case 1:
                            toolcc.SetRunParam("ColorTransformType", "RGB2GRAY");
                            toolcc.SetRunParam("RGB2GrayType", "GeneralRatio");
                            break;
                        case 2:
                            toolcc.SetRunParam("ColorTransformType", "RGB2GRAY");
                            toolcc.SetRunParam("RGB2GrayType", "RChannel");
                            break;
                        case 3:
                            toolcc.SetRunParam("ColorTransformType", "RGB2GRAY");
                            toolcc.SetRunParam("RGB2GrayType", "GChannel");
                            break;
                        case 4:
                            toolcc.SetRunParam("ColorTransformType", "RGB2GRAY");
                            toolcc.SetRunParam("RGB2GrayType", "BChannel");
                            break;
                        case 5:
                        case 6:
                        case 7:
                            toolcc.SetRunParam("ColorTransformType", "RGB2HSV");
                            break;
                        case 8:
                        case 9:
                        case 10:
                            toolcc.SetRunParam("ColorTransformType", "RGB2YUV");
                            break;
                        default:
                            toolcc.SetRunParam("ColorTransformType", "RGB2GRAY");
                            toolcc.SetRunParam("RGB2GrayType", "GeneralRatio");
                            break;
                    }
                    Trace("ColorConvert: tool.Run()");
                    toolcc.Run();
                    Trace("ColorConvert: tool.Run OK");

                    if (model >= 5 && model <= 10)
                    {
                        int channelIndex = model >= 5 && model <= 7 ? model - 5 : model - 8;
                        var hsvData = toolcc.Result.OutputImage.GetImageData(channelIndex);
                        var dataInfo = new MVD_IMAGE_DATA_INFO();
                        dataInfo.stDataChannel[0].nLen = hsvData.nLen;
                        dataInfo.stDataChannel[0].nRowStep = hsvData.nRowStep;
                        dataInfo.stDataChannel[0].nSize = hsvData.nSize;
                        dataInfo.stDataChannel[0].arrDataBytes = hsvData.arrDataBytes;
                        var monoImage = new CMvdImage();
                        try
                        {
                            monoImage.InitImage(
                                toolcc.Result.OutputImage.Width,
                                toolcc.Result.OutputImage.Height,
                                MVD_PIXEL_FORMAT.MVD_PIXEL_MONO_08,
                                dataInfo);
                            return ImageHelper.SafeClone(monoImage);
                        }
                        finally
                        {
                            SafeDispose(monoImage);
                        }
                    }

                    Trace("ColorConvert: return");
                    return ImageHelper.SafeClone(toolcc.Result.OutputImage);
                }
                finally
                {
                    SuppressToolResultFinalizers(toolcc);
                    SafeDispose(toolcc);
                }
            }
            finally
            {
                Trace("ColorConvert: dispose input");
                SafeDispose(input);
                Trace("ColorConvert: exit");
            }
        }

        private CMvdImage ScaleImage(CMvdImage image, float scale)
        {
            Trace("Enter ScaleImage");
            Trace("ScaleImage: before input.Clone");
            var input = ImageHelper.SafeClone(image);
            try
            {
                Trace("ScaleImage: input.Clone OK");
                Trace("ScaleImage: before new tool");
                var tool = new CImageAffineTransformTool();
                try
                {
                    Trace("ScaleImage: tool created");
                    Trace("ScaleImage: before InputImage");
                    tool.InputImage = input;
                    Trace("ScaleImage: InputImage OK");
                    var basicParam = tool.BasicParam;
                    basicParam.Scale = scale;
                    GC.SuppressFinalize(basicParam);
                    Trace("ScaleImage: tool.Run()");
                    tool.Run();
                    Trace("ScaleImage: tool.Run OK");
                    Trace("ScaleImage: before OutputImage.Clone");
                    var result = ImageHelper.SafeClone(tool.Result.OutputImage);
                    Trace("ScaleImage: OutputImage.Clone OK");
                    Trace("ScaleImage: return");
                    return result;
                }
                finally
                {
                    SuppressToolResultFinalizers(tool);
                    SafeDispose(tool);
                }
            }
            finally
            {
                SafeDispose(input);
            }
        }

        private CMvdImage EnhanceImage(CMvdImage image, PreprocessingConfig config)
        {
            CMvdImage current = null;
            try
            {
                current = ImageHelper.SafeClone(image);

                if (config.EnableGamma)
                {
                    Trace("Enhance: Gamma start");
                    if (current.PixelFormat != MVD_PIXEL_FORMAT.MVD_PIXEL_MONO_08)
                        current.ConvertImagePixelFormat(MVD_PIXEL_FORMAT.MVD_PIXEL_MONO_08);
                    var gammaInput = ImageHelper.SafeClone(current);
                    try
                    {
                        var gammaTool = new CImageEnhanceTool();
                        try
                        {
                            gammaTool.InputImage = gammaInput;
                            gammaTool.SetRunParam("EnhanceType", "Gamma");
                            gammaTool.SetRunParam("GammaVal", config.GammaValue.ToString("0.0"));
                            Trace("Enhance: Gamma tool.Run()");
                            gammaTool.Run();
                            Trace("Enhance: Gamma tool.Run OK");
                            SafeDispose(current);
                            current = ImageHelper.SafeClone(gammaTool.Result.OutputImage);
                        }
                        finally
                        {
                            SuppressToolResultFinalizers(gammaTool);
                            SafeDispose(gammaTool);
                        }
                    }
                    finally
                    {
                        SafeDispose(gammaInput);
                    }
                    Trace("Enhance: Gamma end");
                }

                if (config.EnableContrast)
                {
                    Trace("Enhance: Contrast start");
                    if (current.PixelFormat != MVD_PIXEL_FORMAT.MVD_PIXEL_MONO_08)
                        current.ConvertImagePixelFormat(MVD_PIXEL_FORMAT.MVD_PIXEL_MONO_08);
                    var contrastInput = ImageHelper.SafeClone(current);
                    try
                    {
                        var contrastTool = new CImageEnhanceTool();
                        try
                        {
                            contrastTool.InputImage = contrastInput;
                            contrastTool.SetRunParam("EnhanceType", "Contrast");
                            int factor = Math.Max(1, Math.Min(10000, 100 + config.Contrast));
                            contrastTool.SetRunParam("ContrastFactor", factor.ToString());
                            Trace("Enhance: Contrast tool.Run()");
                            contrastTool.Run();
                            Trace("Enhance: Contrast tool.Run OK");
                            SafeDispose(current);
                            current = ImageHelper.SafeClone(contrastTool.Result.OutputImage);
                        }
                        finally
                        {
                            SuppressToolResultFinalizers(contrastTool);
                            SafeDispose(contrastTool);
                        }
                    }
                    finally
                    {
                        SafeDispose(contrastInput);
                    }
                    Trace("Enhance: Contrast end");
                }

                if (config.EnableBrightness)
                {
                    Trace("Enhance: Brightness start");
                    if (current.PixelFormat != MVD_PIXEL_FORMAT.MVD_PIXEL_MONO_08)
                        current.ConvertImagePixelFormat(MVD_PIXEL_FORMAT.MVD_PIXEL_MONO_08);
                    var brightInput = ImageHelper.SafeClone(current);
                    try
                    {
                        var brightTool = new CImageEnhanceTool();
                        try
                        {
                            brightTool.InputImage = brightInput;
                            brightTool.SetRunParam("EnhanceType", "BrightAdjust");
                            brightTool.SetRunParam("BrightGain", "0");
                            brightTool.SetRunParam("BrightOffset", config.Brightness.ToString());
                            Trace("Enhance: Brightness tool.Run()");
                            brightTool.Run();
                            Trace("Enhance: Brightness tool.Run OK");
                            SafeDispose(current);
                            current = ImageHelper.SafeClone(brightTool.Result.OutputImage);
                        }
                        finally
                        {
                            SuppressToolResultFinalizers(brightTool);
                            SafeDispose(brightTool);
                        }
                    }
                    finally
                    {
                        SafeDispose(brightInput);
                    }
                    Trace("Enhance: Brightness end");
                }

                Trace("Enhance: return");
                return current;
            }
            catch
            {
                SafeDispose(current);
                throw;
            }
        }

        private CMvdImage FilterImage(CMvdImage image, PreprocessingConfig config)
        {
            Trace("Enter FilterImage");
            Trace("FilterImage: before input.Clone");
            var input = ImageHelper.SafeClone(image);
            Trace("FilterImage: input.Clone OK");
            try
            {
                if (input.PixelFormat != MVD_PIXEL_FORMAT.MVD_PIXEL_MONO_08)
                {
                    Trace("FilterImage: before ConvertImagePixelFormat");
                    input.ConvertImagePixelFormat(MVD_PIXEL_FORMAT.MVD_PIXEL_MONO_08);
                    Trace("FilterImage: ConvertImagePixelFormat OK");
                }

                Trace("FilterImage: before new tool");
                var tool = new CImageFilterTool();
                try
                {
                    Trace("FilterImage: tool created");
                    Trace("FilterImage: before InputImage");
                    tool.InputImage = input;
                    Trace("FilterImage: InputImage OK");

                    string filterType;
                    switch (config.FilterType)
                    {
                        case 0: filterType = "Mean"; break;
                        case 1: filterType = "Gaussian"; break;
                        case 2: filterType = "Median"; break;
                        case 3: filterType = "Edge"; break;
                        default: filterType = "Mean"; break;
                    }
                    tool.SetRunParam("FilterType", filterType);
                    string kernel = config.FilterKernelSize.ToString();
                    if (filterType == "Gaussian")
                    {
                        tool.SetRunParam("GaussKernelSize", kernel);
                    }
                    else if (filterType == "Edge")
                    {
                        tool.SetRunParam("EdegHighThreshold", config.EdgeHighThreshold.ToString());
                        tool.SetRunParam("EdegLowThreshold", config.EdgeLowThreshold.ToString());
                    }
                    else
                    {
                        tool.SetRunParam("KernelWidth", kernel);
                        tool.SetRunParam("KernelHeight", kernel);
                    }
                    Trace("FilterImage: tool.Run()");
                    tool.Run();
                    Trace("FilterImage: tool.Run OK");
                    Trace("FilterImage: before OutputImage.Clone");
                    var result = ImageHelper.SafeClone(tool.Result.OutputImage);
                    Trace("FilterImage: OutputImage.Clone OK");
                    Trace("FilterImage: return");
                    return result;
                }
                finally
                {
                    SuppressToolResultFinalizers(tool);
                    SafeDispose(tool);
                }
            }
            finally
            {
                Trace("FilterImage: dispose input");
                SafeDispose(input);
                Trace("FilterImage: exit");
            }
        }

        private CMvdImage SharpenImage(CMvdImage image, PreprocessingConfig config)
        {
            Trace("Enter SharpenImage");
            Trace("SharpenImage: before input.Clone");
            var input = ImageHelper.SafeClone(image);
            try
            {
                Trace("SharpenImage: input.Clone OK");
                if (input.PixelFormat != MVD_PIXEL_FORMAT.MVD_PIXEL_MONO_08)
                {
                    Trace("SharpenImage: before ConvertImagePixelFormat");
                    input.ConvertImagePixelFormat(MVD_PIXEL_FORMAT.MVD_PIXEL_MONO_08);
                    Trace("SharpenImage: ConvertImagePixelFormat OK");
                }

                Trace("SharpenImage: before new tool");
                var tool = new CImageEnhanceTool();
                try
                {
                    Trace("SharpenImage: tool created");
                    Trace("SharpenImage: before InputImage");
                    tool.InputImage = input;
                    Trace("SharpenImage: InputImage OK");
                    tool.SetRunParam("EnhanceType", "Sharpen");
                    tool.SetRunParam("SharpenFactor", config.SharpenFactor.ToString());
                    tool.SetRunParam("SharpenKernelSize", config.SharpenKernelSize.ToString());
                    Trace("SharpenImage: tool.Run()");
                    tool.Run();
                    Trace("SharpenImage: tool.Run OK");
                    Trace("SharpenImage: before OutputImage.Clone");
                    var result = ImageHelper.SafeClone(tool.Result.OutputImage);
                    Trace("SharpenImage: OutputImage.Clone OK");
                    Trace("SharpenImage: return");
                    return result;
                }
                finally
                {
                    SuppressToolResultFinalizers(tool);
                    SafeDispose(tool);
                }
            }
            finally
            {
                SafeDispose(input);
            }
        }

        private CMvdImage MorphologyImage(CMvdImage image, PreprocessingConfig config)
        {
            Trace("Enter MorphologyImage");
            Trace("MorphologyImage: before input.Clone");
            var input = ImageHelper.SafeClone(image);
            Trace("MorphologyImage: input.Clone OK");
            try
            {
                if (input.PixelFormat != MVD_PIXEL_FORMAT.MVD_PIXEL_MONO_08)
                {
                    Trace("MorphologyImage: before ConvertImagePixelFormat");
                    input.ConvertImagePixelFormat(MVD_PIXEL_FORMAT.MVD_PIXEL_MONO_08);
                    Trace("MorphologyImage: ConvertImagePixelFormat OK");
                }

                Trace("MorphologyImage: before new CImageMorphTool");
                var morphTool = new CImageMorphTool();
                try
                {
                    Trace("MorphologyImage: CImageMorphTool created");
                    Trace("MorphologyImage: before tool.InputImage = input");
                    morphTool.InputImage = input;
                    Trace("MorphologyImage: InputImage set");

                    string morphType;
                    switch (config.MorphType)
                    {
                        case 0: morphType = "Erode"; break;
                        case 1: morphType = "Dilate"; break;
                        case 2: morphType = "Open"; break;
                        case 3: morphType = "Close"; break;
                        default: morphType = "Erode"; break;
                    }
                    Trace($"MorphologyImage: before SetRunParam Type={morphType}");
                    morphTool.SetRunParam("Type", morphType);
                    Trace("MorphologyImage: SetRunParam Type OK");
                    morphTool.SetRunParam("Shape", "Rect");
                    string k = config.MorphKernelSize.ToString();
                    morphTool.SetRunParam("KernelSize_X", k);
                    morphTool.SetRunParam("KernelSize_Y", k);
                    morphTool.SetRunParam("Iterations", config.MorphIterations.ToString());
                    Trace("MorphologyImage: all SetRunParam done");
                    Trace("MorphologyImage: tool.Run()");
                    morphTool.Run();
                    Trace("MorphologyImage: tool.Run OK");
                    Trace("MorphologyImage: return");
                    return ImageHelper.SafeClone(morphTool.Result.OutputImage);
                }
                finally
                {
                    SuppressToolResultFinalizers(morphTool);
                    SafeDispose(morphTool);
                }
            }
            finally
            {
                Trace("MorphologyImage: dispose input");
                SafeDispose(input);
                Trace("MorphologyImage: exit");
            }
        }

        private CMvdImage InvertImage(CMvdImage image)
        {
            Trace("Enter InvertImage");
            Trace("InvertImage: before input.Clone");
            var input = ImageHelper.SafeClone(image);
            Trace("InvertImage: input.Clone OK");
            try
            {
                if (input.PixelFormat != MVD_PIXEL_FORMAT.MVD_PIXEL_MONO_08)
                {
                    Trace("InvertImage: before ConvertImagePixelFormat");
                    input.ConvertImagePixelFormat(MVD_PIXEL_FORMAT.MVD_PIXEL_MONO_08);
                    Trace("InvertImage: ConvertImagePixelFormat OK");
                }

                Trace("InvertImage: before new CImageFilterTool");
                var invertTool = new CImageFilterTool();
                try
                {
                    Trace("InvertImage: CImageFilterTool created");
                    Trace("InvertImage: before InputImage = input");
                    invertTool.InputImage = input;
                    Trace("InvertImage: InputImage set");
                    Trace("InvertImage: before SetRunParam");
                    invertTool.SetRunParam("FilterType", "Invert");
                    Trace("InvertImage: SetRunParam OK");
                    Trace("InvertImage: tool.Run()");
                    invertTool.Run();
                    Trace("InvertImage: tool.Run OK");
                    Trace("InvertImage: before OutputImage.Clone()");
                    var result = ImageHelper.SafeClone(invertTool.Result.OutputImage);
                    Trace("InvertImage: OutputImage.Clone OK");
                    Trace("InvertImage: return");
                    return result;
                }
                finally
                {
                    SuppressToolResultFinalizers(invertTool);
                    SafeDispose(invertTool);
                }
            }
            finally
            {
                Trace("InvertImage: dispose input");
                SafeDispose(input);
                Trace("InvertImage: exit");
            }
        }

        private CMvdImage BinaryImage(CMvdImage image, PreprocessingConfig config)
        {
            Trace("Enter BinaryImage");
            var input = ImageHelper.SafeClone(image);
            try
            {
                if (input.PixelFormat != MVD_PIXEL_FORMAT.MVD_PIXEL_MONO_08)
                {
                    Trace("BinaryImage: convert format");
                    input.ConvertImagePixelFormat(MVD_PIXEL_FORMAT.MVD_PIXEL_MONO_08);
                }

                var binaryTool = new CImageBinaryTool();
                try
                {
                    binaryTool.InputImage = input;

                    string binaryType;
                    switch (config.BinaryType)
                    {
                        case 0: binaryType = "HardThreshold"; break;
                        case 1: binaryType = "MeanThreshold"; break;
                        case 2: binaryType = "GaussianThreshold"; break;
                        case 3: binaryType = "OTSU"; break;
                        case 4: binaryType = "Kitter"; break;
                        case 5: binaryType = "LineScan"; break;
                        default: binaryType = "OTSU"; break;
                    }
                    binaryTool.SetRunParam("BinaryType", binaryType);

                    switch (config.BinaryType)
                    {
                        case 0: // HardThreshold
                            binaryTool.SetRunParam("LowThreshold", config.BinaryLowThreshold.ToString());
                            binaryTool.SetRunParam("HighThreshold", config.BinaryHighThreshold.ToString());
                            break;
                        case 1: // MeanThreshold
                            binaryTool.SetRunParam("KernelWidth", config.BinaryKernelSize.ToString());
                            binaryTool.SetRunParam("KernelHeight", config.BinaryKernelSize.ToString());
                            binaryTool.SetRunParam("ThresholdOffset", config.BinaryThresholdOffset.ToString());
                            break;
                        case 2: // GaussianThreshold
                            binaryTool.SetRunParam("GaussKernelSize", config.BinaryGaussKernelSize.ToString());
                            binaryTool.SetRunParam("GaussSigma", config.BinaryGaussSigma.ToString("0.0"));
                            binaryTool.SetRunParam("ThresholdOffset", config.BinaryThresholdOffset.ToString());
                            break;
                        case 5: // LineScan
                            string[] scanModes = { "HorizontalMode", "VerticalMode", "HorizontalVerticalMode" };
                            binaryTool.SetRunParam("LineScanMode", scanModes[config.BinaryLineScanMode]);
                            binaryTool.SetRunParam("ScanLength", config.BinaryScanLength.ToString());
                            string[] segTypes = { "SegmentBright", "SegmentDark" };
                            binaryTool.SetRunParam("ScanSegmentType", segTypes[config.BinaryScanSegmentType]);
                            break;
                    }

                    Trace("BinaryImage: tool.Run()");
                    binaryTool.Run();
                    Trace("BinaryImage: tool.Run OK");
                    Trace("BinaryImage: return");
                    return ImageHelper.SafeClone(binaryTool.Result.OutputImage);
                }
                finally
                {
                    SuppressToolResultFinalizers(binaryTool);
                    SafeDispose(binaryTool);
                }
            }
            finally
            {
                Trace("BinaryImage: dispose input");
                SafeDispose(input);
                Trace("BinaryImage: exit");
            }
        }
    }
}
