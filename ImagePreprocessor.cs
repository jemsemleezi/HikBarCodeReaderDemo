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
    /// <summary>
    /// 图像预处理器，根据配置对CMvdImage进行一系列预处理操作
    /// </summary>
    public class ImagePreprocessor
    {
        /// <summary>
        /// 对输入图像应用预处理配置，返回新图像（调用者负责释放）
        /// </summary>
        /// <param name="inputImage">原始图像（不会被修改）</param>
        /// <param name="config">预处理配置</param>
        /// <param name="steps">按顺序执行的步骤列表</param>
        /// <returns>预处理后的新CMvdImage对象</returns>
        public CMvdImage Preprocess(CMvdImage inputImage, PreprocessingConfig config, List<PreprocessStep> steps)
        {
            if (inputImage == null) throw new ArgumentNullException(nameof(inputImage));

            // 克隆一份作为工作图像，避免修改原图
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

                    // 如果产生了新图像，则释放当前图像（除了第一次？第一次的current是克隆，需要释放）
                    if (next != null)
                    {
                        current?.Dispose();
                        current = next;
                        next = null;
                    }
                }

                // 返回最终处理结果（注意：current可能是克隆的图像，但最终结果需要由调用者释放）
                return current;
            }
            catch
            {
                // 发生异常时释放所有临时图像
                current?.Dispose();
                next?.Dispose();
                throw;
            }
        }

        // ---------- 各步骤的具体实现（每个方法返回新图像，输入图像不会被修改）----------

        // 灰度转换
        private CMvdImage ColorConvert(CMvdImage image, int model)
        {
            using (var tool = new CColorConvertTool())
            {
                // 工具需要RGB24输入
                CMvdImage input = image;
                if (image.PixelFormat != MVD_PIXEL_FORMAT.MVD_PIXEL_RGB_RGB24_C3)
                {
                    input = image.Clone();
                    input.ConvertImagePixelFormat(MVD_PIXEL_FORMAT.MVD_PIXEL_RGB_RGB24_C3);
                }
                else
                {
                    input = image.Clone(); // 仍然克隆，避免修改原图
                }

                try
                {
                    tool.InputImage = input;
                    tool.SetRunParam("ColorTransformType", "RGB2GRAY");
                    switch (model)
                    {
                        case 1: tool.SetRunParam("RGB2GrayType", "GeneralRatio"); break;
                        case 2: tool.SetRunParam("RGB2GrayType", "RChannel"); break;
                        case 3: tool.SetRunParam("RGB2GrayType", "GChannel"); break;
                        case 4: tool.SetRunParam("RGB2GrayType", "BChannel"); break;
                        default: tool.SetRunParam("RGB2GrayType", "GeneralRatio"); break;
                    }
                    tool.Run();
                    return tool.Result.OutputImage.Clone(); // 返回新图像
                }
                finally
                {
                    if (input != image) // 如果克隆了额外的输入，释放它
                        input?.Dispose();
                }
            }
        }

        // 缩放
        private CMvdImage ScaleImage(CMvdImage image, float scale)
        {
            using (var tool = new CImageAffineTransformTool())
            {
                // 工具支持多种格式，这里直接使用输入图像的克隆
                using (var input = image.Clone())
                {
                    tool.InputImage = input;
                    tool.BasicParam.Scale = scale;
                    tool.Run();
                    return tool.Result.OutputImage.Clone();
                }
            }
        }

        // 反色
        private CMvdImage InvertImage(CMvdImage image)
        {
            using (var tool = new CImageFilterTool())
            {
                // 反色通常需要灰度图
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

        // 二值化
        private CMvdImage BinaryImage(CMvdImage image)
        {
            using (var tool = new CImageBinaryTool())
            {
                // 二值化需要灰度图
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