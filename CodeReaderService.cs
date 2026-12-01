using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using VisionDesigner;
using VisionDesigner.Code1DReader;
using VisionDesigner.Code2DReader;
using VisionDesigner.MVDCNNCodeReader;

namespace HikBarCodeReaderDemo
{
    /// <summary>
    /// 条码识别服务，封装C1D、C2D和CNN识别器的调用
    /// </summary>
    public class CodeReaderService
    {
        private readonly ILogger _logger;
        private readonly AppConfig _config;

        public CodeReaderService(ILogger logger, AppConfig config)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _config = config ?? throw new ArgumentNullException(nameof(config));
        }

        /// <summary>
        /// 从文件路径加载图像并识别
        /// </summary>
        public (List<C1DCodeResult> c1dResults, List<C2DCodeResult> c2dResults, List<CNNCodeResult> cnnResults) Recognize(string imagePath, bool useCNN)
        {
            var image = new CMvdImage();
            try
            {
                image.InitImage(imagePath);
                return Recognize(image, useCNN);
            }
            finally
            {
                ImagePreprocessor.SafeDispose(image);
            }
        }

        /// <summary>
        /// 识别CMvdImage图像（支持ROI）
        /// </summary>
        public (List<C1DCodeResult> c1dResults, List<C2DCodeResult> c2dResults, List<CNNCodeResult> cnnResults) Recognize(CMvdImage image, bool useCNN, CMvdRectangleF roi = null)
        {
            if (useCNN)
            {
                var cnnResults = RecognizeWithCNN(image, roi);
                return (new List<C1DCodeResult>(), new List<C2DCodeResult>(), cnnResults);
            }
            else
            {
                var c1dResults = RecognizeWithC1D(image, roi);
                if (c1dResults.Count > 0)
                {
                    return (c1dResults, new List<C2DCodeResult>(), new List<CNNCodeResult>());
                }
                else
                {
                    var c2dResults = RecognizeWithC2D(image, roi);
                    return (new List<C1DCodeResult>(), c2dResults, new List<CNNCodeResult>());
                }
            }
        }

        // ---------- CNN 识别 ----------
        private List<CNNCodeResult> RecognizeWithCNN(CMvdImage image, CMvdRectangleF roi = null)
        {
            _logger.LogInfo("使用CNNCodeReader进行识别...");
            var results = new List<CNNCodeResult>();

            CMvdImage workingImage = null;
            CNNCodeReaderTool readerTool = null;

            try
            {
                // 克隆图像，避免修改原图
                workingImage = ImageHelper.SafeClone(image);
                _logger.LogInfo($"图像格式: {workingImage.PixelFormat}, 尺寸: {workingImage.Width}x{workingImage.Height}");

                // CNN工具要求输入为Mono8
                if (workingImage.PixelFormat != MVD_PIXEL_FORMAT.MVD_PIXEL_MONO_08)
                {
                    _logger.LogInfo("转换图像为Mono8格式...");
                    workingImage.ConvertImagePixelFormat(MVD_PIXEL_FORMAT.MVD_PIXEL_MONO_08);
                }

                readerTool = new CNNCodeReaderTool(MVD_ALGORITHM_PLATFORM_TYPE.MVD_ALGORITHM_PLATFORM_CPU);
                readerTool.InputImage = workingImage;

                if (roi != null)
                {
                    readerTool.ROI = roi;
                    _logger.LogInfo($"应用ROI: 中心({roi.CenterX:F1},{roi.CenterY:F1}) 尺寸({roi.Width}x{roi.Height})");
                }

                ApplyCNNConfig(readerTool); // 应用配置参数

                var startTime = DateTime.Now;
                readerTool.Run();
                var elapsed = DateTime.Now - startTime;
                _logger.LogInfo($"识别耗时: {elapsed.TotalMilliseconds:F0}ms");

                var readerResult = readerTool.Result;
                int count = readerResult.CodeInfo.Count;
                _logger.LogSuccess($"识别完成，找到 {count} 个条码");

                for (int i = 0; i < count; i++)
                {
                    var info = readerResult.CodeInfo[i];
                    var result = ConvertCNNCodeInfo(i + 1, info);
                    results.Add(result);
                    _logger.LogInfo($"条码 #{i + 1}: 位置({result.CenterX:F1},{result.CenterY:F1}) 内容:{result.Content}");
                }

                GC.SuppressFinalize(readerResult);

                if (count == 0)
                {
                    _logger.LogWarning("未识别到条码");
                }
            }
            catch (MvdException ex)
            {
                HandleMvdException(ex, "CNNCodeReader");
            }
            catch (Exception ex)
            {
                _logger.LogError($"CNNCodeReader识别异常: {ex}");
                throw;
            }
            finally
            {
                ImagePreprocessor.SafeDispose(readerTool);
                ImagePreprocessor.SafeDispose(workingImage);
            }

            return results;
        }

        /// <summary>
        /// 将CNN配置应用到工具
        /// </summary>
        private void ApplyCNNConfig(CNNCodeReaderTool tool)
        {
            var config = _config.CNNConfig;
            _logger.LogInfo("应用CNNCodeReader配置:");
            _logger.LogInfo($"超时时间: {config.WaitTimeOut}ms");
            _logger.LogInfo($"高性能模式: {(config.PerfMode == 1 ? "启用" : "禁用")}");
            _logger.LogInfo($"DM码: {(config.DM == 1 ? "启用" : "禁用")}");
            _logger.LogInfo($"QR码: {(config.QR == 1 ? "启用" : "禁用")}");
            _logger.LogInfo($"Code128: {(config.Code128Flag == 1 ? "启用" : "禁用")}");
            _logger.LogInfo($"Code39: {(config.Code39Flag == 1 ? "启用" : "禁用")}");
            _logger.LogInfo($"Code93: {(config.Code93Flag == 1 ? "启用" : "禁用")}");

            // 使用字典集中设置参数，便于维护和错误处理
            var parameters = new Dictionary<string, string>
            {
                ["WaitTimeOut"] = config.WaitTimeOut.ToString(),
                ["PerfMode"] = config.PerfMode.ToString(),
                ["DM"] = config.DM.ToString(),
                ["QR"] = config.QR.ToString(),
                ["Code128Flag"] = config.Code128Flag.ToString(),
                ["Code39Flag"] = config.Code39Flag.ToString(),
                ["Code93Flag"] = config.Code93Flag.ToString()
            };

            // 优化读码速度：如果有任意一种条码类型未启用，则关闭其他无用条码类型
            if (!(config.DM == 1 && config.QR == 1 && config.Code39Flag == 1 && config.Code93Flag == 1 && config.Code128Flag == 1))
            {
                // 不再重新定义parameters，而是向已有字典添加/更新参数
                // 关闭其他不用的条码类型以提高速度
                parameters["CodaBarFlag"] = "0";
                parameters["CodeEAN8Flag"] = "0";
                parameters["CodeITF25Flag"] = "0";
                parameters["CodeUPCEFlag"] = "0";
                parameters["CodeUPCAFlag"] = "0";
                parameters["CodeEAN13Flag"] = "0";
                parameters["CodeITF14Flag"] = "0";
                parameters["CodeMATRIX25Flag"] = "0";
                parameters["CodeCODE11Flag"] = "0";
                parameters["CodeINDUSTRIAL25Flag"] = "0";
                parameters["ECC140"] = "0";
                // 设置读取数量
                parameters["Loc1DCodeNum"] = "1";
                parameters["Loc2DCodeNum"] = "1";
            }
            else 
            {
                // 还原参数
                parameters["CodaBarFlag"] = "1";
                parameters["CodeEAN8Flag"] = "1";
                parameters["CodeITF25Flag"] = "1";
                parameters["CodeUPCEFlag"] = "1";
                parameters["CodeUPCAFlag"] = "1";
                parameters["CodeEAN13Flag"] = "1";
                parameters["CodeITF14Flag"] = "1";
                parameters["CodeMATRIX25Flag"] = "1";
                parameters["CodeCODE11Flag"] = "1";
                parameters["CodeINDUSTRIAL25Flag"] = "1";
                parameters["ECC140"] = "1";
                // 设置读取数量
                parameters["Loc1DCodeNum"] = "5";
                parameters["Loc2DCodeNum"] = "5";
            }

            foreach (var kv in parameters)
            {
                try
                {
                    tool.SetRunParam(kv.Key, kv.Value);
                }
                catch (Exception ex)
                {
                    // 参数名可能不存在，记录警告但不中断
                    _logger.LogWarning($"设置参数 {kv.Key} 失败: {ex.Message}");
                }
            }
        }

        /// <summary>
        /// 转换CNN识别结果到自定义结果类
        /// </summary>
        private CNNCodeResult ConvertCNNCodeInfo(int index, CNNCodeInfo info)
        {
            float centerX = 0, centerY = 0;
            float width = 0, height = 0;

            if (info.Position != null && info.Position.Length >= 4)
            {
                centerX = (float)info.Position.Average(p => p.nX);
                centerY = (float)info.Position.Average(p => p.nY);

                float minX = info.Position.Min(p => p.nX);
                float maxX = info.Position.Max(p => p.nX);
                float minY = info.Position.Min(p => p.nY);
                float maxY = info.Position.Max(p => p.nY);
                width = maxX - minX;
                height = maxY - minY;
            }

            return new CNNCodeResult
            {
                Index = index,
                Content = info.Content,
                Type = info.Type.ToString(),
                Angle = info.Angle,
                Estppm = info.Estppm,
                CenterX = centerX,
                CenterY = centerY,
                Width = width,
                Height = height,
                Points = info.Position
            };
        }

        // ---------- C1D 识别 ----------
        private List<C1DCodeResult> RecognizeWithC1D(CMvdImage image, CMvdRectangleF roi = null)
        {
            _logger.LogInfo("使用C1DCodeReader进行识别...");
            var results = new List<C1DCodeResult>();

            CMvdImage workingImage = null;
            C1DCodeReaderTool code1DReaderTool = null;

            try
            {
                workingImage = ImageHelper.SafeClone(image);
                _logger.LogInfo($"图像格式: {workingImage.PixelFormat}, 尺寸: {workingImage.Width}x{workingImage.Height}");

                if (workingImage.PixelFormat != MVD_PIXEL_FORMAT.MVD_PIXEL_MONO_08)
                {
                    _logger.LogInfo("转换图像为Mono8格式...");
                    workingImage.ConvertImagePixelFormat(MVD_PIXEL_FORMAT.MVD_PIXEL_MONO_08);
                }

                // 如果未指定ROI，则使用整图
                if (roi == null)
                {
                    int width = (int)workingImage.Width;
                    int height = (int)workingImage.Height;
                    roi = new CMvdRectangleF(width / 2f, height / 2f, width, height) { Angle = 0 };
                }
                _logger.LogInfo($"ROI: 中心({roi.CenterX:F1},{roi.CenterY:F1}) 尺寸({roi.Width}x{roi.Height})");

                code1DReaderTool = new C1DCodeReaderTool(false)
                {
                    InputImage = workingImage,
                    ROI = roi
                };

                var startTime = DateTime.Now;
                code1DReaderTool.Run();
                var elapsed = DateTime.Now - startTime;
                _logger.LogInfo($"识别耗时: {elapsed.TotalMilliseconds:F0}ms");

                int count = code1DReaderTool.Result.CodeInfoList.Count();
                _logger.LogSuccess($"识别完成，找到 {count} 个条码");

                for (int i = 0; i < count; i++)
                {
                    var info = code1DReaderTool.Result.CodeInfoList[i];
                    var result = ConvertC1DCodeInfo(i + 1, info);
                    results.Add(result);
                    _logger.LogInfo($"条码 #{i + 1}: 位置({result.CenterX:F1},{result.CenterY:F1}) 内容:{result.Content}");
                }

                if (count == 0)
                {
                    _logger.LogWarning("未识别到条码");
                }
            }
            catch (MvdException ex)
            {
                HandleMvdException(ex, "C1DCodeReader");
            }
            catch (Exception ex)
            {
                _logger.LogError($"C1DCodeReader识别异常: {ex.Message}");
                throw;
            }
            finally
            {
                ImagePreprocessor.SafeDispose(code1DReaderTool);
                ImagePreprocessor.SafeDispose(workingImage);
            }

            return results;
        }

        // ---------- C2D 识别 ----------
        private List<C2DCodeResult> RecognizeWithC2D(CMvdImage image, CMvdRectangleF roi = null)
        {
            _logger.LogInfo("使用C2DCodeReader进行识别...");
            var results = new List<C2DCodeResult>();

            CMvdImage workingImage = null;
            C2DCodeReaderTool code2DReaderTool = null;

            try
            {
                workingImage = ImageHelper.SafeClone(image);
                _logger.LogInfo($"图像格式: {workingImage.PixelFormat}, 尺寸: {workingImage.Width}x{workingImage.Height}");

                if (workingImage.PixelFormat != MVD_PIXEL_FORMAT.MVD_PIXEL_MONO_08)
                {
                    _logger.LogInfo("转换图像为Mono8格式...");
                    workingImage.ConvertImagePixelFormat(MVD_PIXEL_FORMAT.MVD_PIXEL_MONO_08);
                }

                // 如果未指定ROI，则使用整图
                if (roi == null)
                {
                    int width = (int)workingImage.Width;
                    int height = (int)workingImage.Height;
                    roi = new CMvdRectangleF(width / 2f, height / 2f, width, height) { Angle = 0 };
                }
                _logger.LogInfo($"ROI: 中心({roi.CenterX:F1},{roi.CenterY:F1}) 尺寸({roi.Width}x{roi.Height})");

                code2DReaderTool = new C2DCodeReaderTool(false)
                {
                    InputImage = workingImage,
                    ROI = roi
                };

                var startTime = DateTime.Now;
                code2DReaderTool.Run();
                var elapsed = DateTime.Now - startTime;
                _logger.LogInfo($"识别耗时: {elapsed.TotalMilliseconds:F0}ms");

                int count = code2DReaderTool.Result.CodeInfoList.Count();
                _logger.LogSuccess($"识别完成，找到 {count} 个条码");

                for (int i = 0; i < count; i++)
                {
                    var info = code2DReaderTool.Result.CodeInfoList[i];
                    var result = ConvertC2DCodeInfo(i + 1, info);
                    results.Add(result);
                    _logger.LogInfo($"条码 #{i + 1}: 位置({result.CenterX:F1},{result.CenterY:F1}) 内容:{result.Content}");
                }

                if (count == 0)
                {
                    _logger.LogWarning("未识别到条码");
                }
            }
            catch (MvdException ex)
            {
                HandleMvdException(ex, "C2DCodeReader");
            }
            catch (Exception ex)
            {
                _logger.LogError($"C2DCodeReader识别异常: {ex.Message}");
                throw;
            }
            finally
            {
                ImagePreprocessor.SafeDispose(code2DReaderTool);
                ImagePreprocessor.SafeDispose(workingImage);
            }

            return results;
        }

        private C1DCodeResult ConvertC1DCodeInfo(int index, C1DCodeInfo info)
        {
            float centerX = 0, centerY = 0;
            float width = 0, height = 0;

            if (info.Position != null && info.Position.Length >= 4)
            {
                centerX = (float)info.Position.Average(p => p.nX);
                centerY = (float)info.Position.Average(p => p.nY);

                float minX = info.Position.Min(p => p.nX);
                float maxX = info.Position.Max(p => p.nX);
                float minY = info.Position.Min(p => p.nY);
                float maxY = info.Position.Max(p => p.nY);
                width = maxX - minX;
                height = maxY - minY;
            }
            //else
            //{
            //    // 备用：使用中心点
            //    centerX = info.Center.nX;
            //    centerY = info.Center.nY;
            //}

            return new C1DCodeResult
            {
                Index = index,
                CenterX = centerX,
                CenterY = centerY,
                Width = width,
                Height = height,
                Angle = info.Angle,
                Type = info.Type.ToString(),
                Content = info.Content?.ToString() ?? string.Empty,
                Estppm = info.Estppm,
                Points = info.Position
            };
        }

        private C2DCodeResult ConvertC2DCodeInfo(int index, C2DCodeInfo info)
        {
            float centerX = 0, centerY = 0;
            float width = 0, height = 0;

            if (info.Position != null && info.Position.Length >= 4)
            {
                centerX = (float)info.Position.Average(p => p.nX);
                centerY = (float)info.Position.Average(p => p.nY);

                float minX = info.Position.Min(p => p.nX);
                float maxX = info.Position.Max(p => p.nX);
                float minY = info.Position.Min(p => p.nY);
                float maxY = info.Position.Max(p => p.nY);
                width = maxX - minX;
                height = maxY - minY;
            }
            else
            {
                // 备用：使用中心点
                centerX = info.Center.nX;
                centerY = info.Center.nY;
            }

            return new C2DCodeResult
            {
                Index = index,
                CenterX = centerX,
                CenterY = centerY,
                Width = width,
                Height = height,
                Angle = info.Angle,
                Type = info.Type.ToString(),
                Content = info.Content?.ToString() ?? string.Empty,
                Estppm = info.Estppm,
                Points = info.Position
            };
        }

        /// <summary>
        /// 统一处理MVD异常
        /// </summary>
        private void HandleMvdException(MvdException ex, string toolName)
        {
            _logger.LogError($"{toolName} MVD异常: 0x{ex.ErrorCode:X}");
            if ((uint)ex.ErrorCode == 0x80100015)
            {
                throw new Exception("加密狗初始化失败，请检查加密狗是否正确安装和授权。", ex);
            }
            throw new Exception($"{toolName} 算法异常: 0x{ex.ErrorCode:X}", ex);
        }
    }
}