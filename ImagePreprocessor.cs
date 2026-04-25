using System;
using System.Collections.Generic;
using VisionDesigner;
using VisionDesigner.ColorConvert;
using VisionDesigner.ImageAffineTransform;
using VisionDesigner.ImageBinary;
using VisionDesigner.ImageFilter;
using static HikBarCodeReaderDemo.PreprocessingForm;

namespace HikBarCodeReaderDemo
{
    public class ImagePreprocessor
    {
        public CMvdImage Preprocess(CMvdImage inputImage, PreprocessingConfig config, List<PreprocessStep> steps)
        {
            if (inputImage == null) throw new ArgumentNullException(nameof(inputImage));

            CMvdImage current = inputImage.Clone();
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
                        case PreprocessStep.Invert:
                            if (config.EnableInvert)
                                next = InvertImage(current);
                            break;
                        case PreprocessStep.Binary:
                            if (config.EnableBinary)
                                next = BinaryImage(current);
                            break;
                    }

                    if (next != null)
                    {
                        current?.Dispose();
                        current = next;
                        next = null;
                    }
                }

                return current;
            }
            catch
            {
                current?.Dispose();
                next?.Dispose();
                throw;
            }
        }

        private CMvdImage ColorConvert(CMvdImage image, int model)
        {
            using (var tool = new CColorConvertTool())
            {
                CMvdImage input = image;
                if (image.PixelFormat != MVD_PIXEL_FORMAT.MVD_PIXEL_RGB_RGB24_C3)
                {
                    input = image.Clone();
                    input.ConvertImagePixelFormat(MVD_PIXEL_FORMAT.MVD_PIXEL_RGB_RGB24_C3);
                }
                else
                {
                    input = image.Clone();
                }

                CMvdImage outputImage = null;

                try
                {
                    tool.InputImage = input;

                    switch (model)
                    {
                        case 1:
                            tool.SetRunParam("ColorTransformType", "RGB2GRAY");
                            tool.SetRunParam("RGB2GrayType", "GeneralRatio");
                            break;
                        case 2:
                            tool.SetRunParam("ColorTransformType", "RGB2GRAY");
                            tool.SetRunParam("RGB2GrayType", "RChannel");
                            break;
                        case 3:
                            tool.SetRunParam("ColorTransformType", "RGB2GRAY");
                            tool.SetRunParam("RGB2GrayType", "GChannel");
                            break;
                        case 4:
                            tool.SetRunParam("ColorTransformType", "RGB2GRAY");
                            tool.SetRunParam("RGB2GrayType", "BChannel");
                            break;
                        case 5:
                        case 6:
                        case 7:
                            tool.SetRunParam("ColorTransformType", "RGB2HSV");
                            break;
                        case 8:
                        case 9:
                        case 10:
                            tool.SetRunParam("ColorTransformType", "RGB2YUV");
                            break;
                        default:
                            tool.SetRunParam("ColorTransformType", "RGB2GRAY");
                            tool.SetRunParam("RGB2GrayType", "GeneralRatio");
                            break;
                    }
                    tool.Run();

                    int channelIndex = -1;
                    if (model >= 5 && model <= 10)
                    {
                        if (model >= 5 && model <= 7)
                            channelIndex = model - 5;
                        else
                            channelIndex = model - 8;

                        var hsvData = tool.Result.OutputImage.GetImageData(channelIndex);
                        var dataInfo = new MVD_IMAGE_DATA_INFO();
                        dataInfo.stDataChannel[0].nLen = hsvData.nLen;
                        dataInfo.stDataChannel[0].nRowStep = hsvData.nRowStep;
                        dataInfo.stDataChannel[0].nSize = hsvData.nSize;
                        dataInfo.stDataChannel[0].arrDataBytes = hsvData.arrDataBytes;
                        var monoImage = new CMvdImage();
                        monoImage.InitImage(
                            tool.Result.OutputImage.Width,
                            tool.Result.OutputImage.Height,
                            MVD_PIXEL_FORMAT.MVD_PIXEL_MONO_08,
                            dataInfo);
                        outputImage = monoImage.Clone();
                        monoImage.Dispose();
                    }
                    else
                    {
                        outputImage = tool.Result.OutputImage.Clone();
                    }
                }
                finally
                {
                    if (input != image)
                        input?.Dispose();
                }

                return outputImage;
            }
        }

        private CMvdImage ScaleImage(CMvdImage image, float scale)
        {
            using (var tool = new CImageAffineTransformTool())
            {
                using (var input = image.Clone())
                {
                    tool.InputImage = input;
                    tool.BasicParam.Scale = scale;
                    tool.Run();
                    return tool.Result.OutputImage.Clone();
                }
            }
        }

        private CMvdImage InvertImage(CMvdImage image)
        {
            using (var tool = new CImageFilterTool())
            {
                CMvdImage input = image;
                if (image.PixelFormat != MVD_PIXEL_FORMAT.MVD_PIXEL_MONO_08)
                {
                    input = image.Clone();
                    input.ConvertImagePixelFormat(MVD_PIXEL_FORMAT.MVD_PIXEL_MONO_08);
                }
                else
                {
                    input = image.Clone();
                }

                try
                {
                    tool.InputImage = input;
                    tool.SetRunParam("FilterType", "Invert");
                    tool.Run();
                    return tool.Result.OutputImage.Clone();
                }
                finally
                {
                    if (input != image)
                        input?.Dispose();
                }
            }
        }

        private CMvdImage BinaryImage(CMvdImage image)
        {
            using (var tool = new CImageBinaryTool())
            {
                CMvdImage input = image;
                if (image.PixelFormat != MVD_PIXEL_FORMAT.MVD_PIXEL_MONO_08)
                {
                    input = image.Clone();
                    input.ConvertImagePixelFormat(MVD_PIXEL_FORMAT.MVD_PIXEL_MONO_08);
                }
                else
                {
                    input = image.Clone();
                }

                try
                {
                    tool.InputImage = input;
                    tool.SetRunParam("BinaryType", "OTSU");
                    tool.Run();
                    return tool.Result.OutputImage.Clone();
                }
                finally
                {
                    if (input != image)
                        input?.Dispose();
                }
            }
        }
    }
}