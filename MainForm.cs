using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using VisionDesigner;
using static HikBarCodeReaderDemo.PreprocessingForm;

namespace HikBarCodeReaderDemo
{
    public partial class MainForm : Form
    {
        // 图像资源
        private Bitmap _currentImage;               // 当前显示的Bitmap（由_processedImage或_originalImageCMvd转换而来）
        private CMvdImage _originalImageCMvd;        // 原始加载的CMvd图像（未预处理）
        private CMvdImage _processedImage;           // 预处理后的CMvd图像（如果有）

        // 识别结果
        private List<C1DCodeResult> _1DResults = new List<C1DCodeResult>();
        private List<C2DCodeResult> _2DResults = new List<C2DCodeResult>();
        private List<CNNCodeResult> _cnnResults = new List<CNNCodeResult>();

        // 日志和配置
        private readonly ILogger _logger;
        private string _currentImagePath = string.Empty;
        private bool _useCNNCodeReader = true;
        private readonly CodeReaderService _codeReader;
        private PreprocessingConfig _lastPreprocessingConfig = null; // 上次使用的预处理配置

        // ROI相关
        private bool _isSelectingROI = false;
        private Point _roiStartPoint;
        private Point _roiEndPoint;
        private Rectangle _selectedROI;              // 图像坐标中的ROI矩形
        private bool _hasROI = false;

        public MainForm()
        {
            InitializeComponent();
            Text = AppInfo.WindowTitle;
            _logger = new LogHelper(RichTextBox);          
            _codeReader = new CodeReaderService(_logger, ConfigManager.CurrentConfig);

            CheckAdminPrivileges();
            _logger.LogInfo("应用程序启动");
            _logger.LogInfo($"程序版本: v{AppInfo.Version}");
            _logger.LogInfo($"SDK版本: {GetSDKVersion()}");

            // 设置PictureBox样式
            pictureBox.BorderStyle = BorderStyle.FixedSingle;
            pictureBox.BackColor = Color.FromArgb(45, 45, 48);
            pictureBox.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox.Paint += pictureBox_Paint;

            // 绑定鼠标事件（如果设计器中未绑定）
            pictureBox.MouseDown += pictureBox_MouseDown;
            pictureBox.MouseMove += pictureBox_MouseMove;
            pictureBox.MouseUp += pictureBox_MouseUp;

            LoadConfiguration();
            _logger.LogInfo("主窗体初始化完成");
        }

        // ---------- 初始化与配置 ----------
        private void LoadConfiguration()
        {
            _logger.LogInfo("加载CNNCodeReader配置...");
            _logger.LogInfo(ConfigManager.GetConfigInfo());

            _useCNNCodeReader = ConfigManager.CurrentConfig.UseCNNCodeReader;
            btnSwitchAlgorithm.Text = _useCNNCodeReader ?
                "切换到\nC1D/C2D算法" : "切换到\nCNNCodeReader";
        }

        private void CheckAdminPrivileges()
        {
            try
            {
                using (var identity = System.Security.Principal.WindowsIdentity.GetCurrent())
                {
                    var principal = new System.Security.Principal.WindowsPrincipal(identity);
                    bool isAdmin = principal.IsInRole(System.Security.Principal.WindowsBuiltInRole.Administrator);
                    if (isAdmin)
                        _logger.LogInfo("应用程序正在以管理员权限运行");
                    else
                        _logger.LogError("应用程序以普通用户权限运行");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"检查权限失败: {ex.Message}");
            }
        }

        private string GetSDKVersion()
        {
            try
            {
                // MVD_Algorithm.dll 的可能路径（优先新版 VisionMaster 路径）
                string[] possiblePaths = new string[]
                {
                    // VisionMaster 4.4.0 路径（新版驱动）
                    @"C:\Program Files\VisionMaster4.4.0\MVDAlgorithmSDK\Runtime\x64\MVD_Algorithm.dll",
                    @"C:\Program Files\VisionMaster4.4.0\MVDAlgorithmSDK\Runtime\win32\MVD_Algorithm.dll",

                    // 旧版标准安装路径
                    @"C:\Program Files (x86)\MVDAlgorithmSDK\Runtime\x64\MVD_Algorithm.dll",
                    @"C:\Program Files (x86)\MVDAlgorithmSDK\Runtime\win32\MVD_Algorithm.dll",
                    @"C:\Program Files (x86)\MVDAlgorithmSDK\Runtime\x86\MVD_Algorithm.dll",

                    // 开发环境路径
                    Path.Combine(Application.StartupPath, "MVD_Algorithm.dll"),
                    Path.Combine(Application.StartupPath, "Runtime", "x64", "MVD_Algorithm.dll"),
                    Path.Combine(Application.StartupPath, "Runtime", "x86", "MVD_Algorithm.dll"),

                    // 环境变量路径
                    Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86), "MVDAlgorithmSDK", "Runtime", "x64", "MVD_Algorithm.dll"),
                    Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "MVDAlgorithmSDK", "Runtime", "x64", "MVD_Algorithm.dll"),
                };

                string dllPath = possiblePaths.FirstOrDefault(File.Exists);
                if (dllPath == null)
                {
                    _logger.LogWarning("MVD_Algorithm.dll 未找到，无法获取SDK版本信息");
                    _logger.LogWarning("可能条码算子驱动未安装或损坏！！！");
                    return "MVD_Algorithm.dll 未找到";
                }

                // 获取文件版本信息
                FileVersionInfo versionInfo = FileVersionInfo.GetVersionInfo(dllPath);

                // 获取文件创建和修改时间
                FileInfo fileInfo = new FileInfo(dllPath);

                // 格式化版本信息
                string version = string.Empty;

                if (!string.IsNullOrEmpty(versionInfo.FileVersion))
                {
                    version = $"v{versionInfo.FileVersion}";
                }
                else if (!string.IsNullOrEmpty(versionInfo.ProductVersion))
                {
                    version = $"v{versionInfo.ProductVersion}";
                }
                else
                {
                    version = "未知版本";
                }

                // 获取公司名称
                string company = !string.IsNullOrEmpty(versionInfo.CompanyName)
                    ? versionInfo.CompanyName
                    : "未知公司";

                // 获取产品名称
                string product = !string.IsNullOrEmpty(versionInfo.ProductName)
                    ? versionInfo.ProductName
                    : "MVD算法库";

                // 获取文件日期
                string createDate = fileInfo.CreationTime.ToString("yyyy-MM-dd HH:mm:ss");
                string modifyDate = fileInfo.LastWriteTime.ToString("yyyy-MM-dd HH:mm:ss");

                // 记录详细版本信息到日志
                _logger.LogInfo($"SDK文件路径: {dllPath}");
                _logger.LogInfo($"产品版本: {versionInfo.ProductVersion}");
                _logger.LogInfo($"产品名称: {product}");
                _logger.LogInfo($"文件修改时间: {modifyDate}");

                // 返回简洁的版本信息
                return $"{product} {version} ({modifyDate})";
            }
            catch (UnauthorizedAccessException ex)
            {
                _logger.LogError($"访问SDK文件被拒绝: {ex.Message}");
                _logger.LogError($"请以管理员身份运行软件！！！");
                return "访问被拒绝";
            }
            catch (FileNotFoundException ex)
            {
                _logger.LogError($"SDK文件未找到: {ex.Message}");
                return "文件未找到";
            }
            catch (Exception ex)
            {
                _logger.LogError($"获取SDK版本失败: {ex.Message}");
                return "未知版本";
            }
        }

        // ---------- 图像加载与识别 ----------
        private void LoadImageFromFile(string filePath)
        {
            try
            {
                _logger.LogInfo($"加载图片: {filePath}");
                _currentImagePath = filePath;

                // 释放原有CMvd图像
                ImagePreprocessor.SafeDispose(_originalImageCMvd);
                _originalImageCMvd = new CMvdImage();
                _originalImageCMvd.InitImage(filePath);


                // 询问是否应用上次的预处理
                if (_lastPreprocessingConfig != null)
                {
                    var result = MessageBox.Show("是否应用上次的预处理配置到当前图片？", "应用预处理",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (result == DialogResult.Yes)
                    {
                        ApplyPreprocessingToCurrentImage(); // 应用并识别
                        return;
                    }
                }

                // 统一转换为RGB24（便于显示）
                if (_originalImageCMvd.PixelFormat != MVD_PIXEL_FORMAT.MVD_PIXEL_RGB_RGB24_C3)
                {
                    _logger.LogInfo($"转换图像格式从 {_originalImageCMvd.PixelFormat} 到 RGB24");
                    _originalImageCMvd.ConvertImagePixelFormat(MVD_PIXEL_FORMAT.MVD_PIXEL_RGB_RGB24_C3);
                }

                // 更新显示的Bitmap
                _currentImage?.Dispose();
                _currentImage = new Bitmap(filePath);
                pictureBox.Image = _currentImage;

                // 清除预处理相关状态
                ImagePreprocessor.SafeDispose(_processedImage);
                _processedImage = null;
                _hasROI = false; // 清除ROI
                btnSelectROI.Text = _hasROI ? "清除 ROI" : "选择 ROI";

                _logger.LogInfo($"图片加载成功，尺寸: {_currentImage.Width}x{_currentImage.Height}");

                if (MessageBox.Show("图片已载入，是否直接识别当前图片？", "识别",
    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    PerformRecognition(_processedImage ?? _originalImageCMvd);
                }
            }
            catch (MvdException ex)
            {
                HandleMvdException(ex);
            }
            catch (Exception ex)
            {
                _logger.LogError($"加载图片失败: {ex.Message}");
                MessageBox.Show($"加载图片失败: {ex.Message}", "错误",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 核心识别方法，支持ROI
        /// </summary>
        private void PerformRecognition(CMvdImage image)
        {
            if (image == null) return;

            try
            {
                CMvdRectangleF roiRect = null;
                if (_hasROI && _selectedROI.Width > 0 && _selectedROI.Height > 0)
                {
                    roiRect = new CMvdRectangleF(
                        _selectedROI.X + _selectedROI.Width / 2f,
                        _selectedROI.Y + _selectedROI.Height / 2f,
                        _selectedROI.Width,
                        _selectedROI.Height);
                }

                var (c1dResults, c2dResults, cnnResults) = _codeReader.Recognize(image, _useCNNCodeReader, roiRect);
                _1DResults = c1dResults;
                _2DResults = c2dResults;
                _cnnResults = cnnResults;

                // 更新结果列表
                listResults.Items.Clear();
                foreach (var r in _1DResults)
                    listResults.Items.Add($"[C1D] 条码{r.Index}: {r.Content}");
                foreach (var r in _2DResults)
                    listResults.Items.Add($"[C2D] 条码{r.Index}: {r.Content}");
                foreach (var r in _cnnResults)
                    listResults.Items.Add($"[CNN] 条码{r.Index}: {r.Content}");

                pictureBox.Invalidate(); // 触发重绘
            }
            catch (Exception ex)
            {
                _logger.LogError($"识别失败: {ex}");
                MessageBox.Show($"识别失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ---------- 预处理 ----------
        private void btnPreprocess_Click(object sender, EventArgs e)
        {
            if (_originalImageCMvd == null)
            {
                MessageBox.Show("请先加载一张图片。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (var form = new PreprocessingForm(_originalImageCMvd))
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    _lastPreprocessingConfig = form.ResultConfig.Clone();
                    ImagePreprocessor.SafeDispose(_processedImage);
                    _processedImage = form.PreprocessedImage; // 直接转移所有权，不克隆

                    _currentImage?.Dispose();
                    _currentImage = ImageHelper.ConvertCMvdImageToBitmap(_processedImage);
                    pictureBox.Image = _currentImage;
                    _currentImagePath = null; // 标记为预处理图像

                    _hasROI = false; // 图像已变，清除ROI
                    btnSelectROI.Text = _hasROI ? "清除 ROI" : "选择 ROI";
                    pictureBox.Invalidate();
                    PerformRecognition(_processedImage);
                }
            }
        }

        private void ApplyPreprocessingToCurrentImage()
        {
            if (_originalImageCMvd == null || _lastPreprocessingConfig == null) return;

            var steps = new List<PreprocessStep>();
            if (_lastPreprocessingConfig.EnableColorConvert) steps.Add(PreprocessStep.ColorConvert);
            if (_lastPreprocessingConfig.EnableScale) steps.Add(PreprocessStep.Scale);
            if (_lastPreprocessingConfig.EnableGamma || _lastPreprocessingConfig.EnableContrast || _lastPreprocessingConfig.EnableBrightness)
                steps.Add(PreprocessStep.Enhance);
            if (_lastPreprocessingConfig.EnableFilter) steps.Add(PreprocessStep.Filter);
            if (_lastPreprocessingConfig.EnableSharpen) steps.Add(PreprocessStep.Sharpen);
            if (_lastPreprocessingConfig.EnableMorphology) steps.Add(PreprocessStep.Morphology);
            if (_lastPreprocessingConfig.EnableInvert) steps.Add(PreprocessStep.Invert);
            if (_lastPreprocessingConfig.EnableBinary) steps.Add(PreprocessStep.Binary);

            try
            {
                _logger.LogInfo("应用上次的预处理配置...");
                var preprocessor = new ImagePreprocessor();
                // 注意：Preprocess内部会克隆输入图像，所以传入原始图像的克隆即可
                var imageClone = ImageHelper.SafeClone(_originalImageCMvd);
                try
                {
                    var processed = preprocessor.Preprocess(imageClone, _lastPreprocessingConfig, steps);
                    ImagePreprocessor.SafeDispose(_processedImage);
                    _processedImage = processed;

                    _currentImage?.Dispose();
                    _currentImage = ImageHelper.ConvertCMvdImageToBitmap(_processedImage);
                    pictureBox.Image = _currentImage;
                    _currentImagePath = null;

                    _hasROI = false;
                    btnSelectROI.Text = _hasROI ? "清除 ROI" : "选择 ROI";
                    pictureBox.Invalidate();
                    _logger.LogInfo("预处理应用完成");
                    PerformRecognition(_processedImage);
                }
                finally
                {
                    ImagePreprocessor.SafeDispose(imageClone);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"应用预处理失败: {ex.Message}");
                MessageBox.Show($"应用预处理失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ---------- ROI选择 ----------
        private void btnSelectROI_Click(object sender, EventArgs e)
        {
            if (_currentImage == null)
            {
                MessageBox.Show("请先加载一张图片。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (_hasROI)
            {
                // 有ROI，清除它
                _hasROI = false;
                _selectedROI = Rectangle.Empty;
                if (_isSelectingROI)
                {
                    _isSelectingROI = false;
                    pictureBox.Cursor = Cursors.Default;
                }
                pictureBox.Invalidate(); // 重绘，移除ROI矩形
                _logger.LogInfo("ROI 已清除");
                btnSelectROI.Text = _hasROI ? "清除 ROI" : "选择 ROI";
            }
            else
            {
                // 无ROI，开始选择
                // 确保退出之前的任何选择状态
                if (_isSelectingROI)
                {
                    _isSelectingROI = false;
                    pictureBox.Cursor = Cursors.Default;
                }
                _isSelectingROI = true;
                pictureBox.Cursor = Cursors.Cross;
                _logger.LogInfo("请用鼠标拖拽选择 ROI 区域");
                // 按钮文本保持为“选择 ROI”（已经在无ROI状态下正确）
                // 如果需要临时改变，可以在此处改为“取消选择”，但根据需求暂不处理
            }
        }

        private void pictureBox_MouseRight(object sender, MouseEventArgs e)
        {
            if (_isSelectingROI && e.Button == MouseButtons.Right)
            {
                _isSelectingROI = false;
                pictureBox.Cursor = Cursors.Default;
            } 
        }


        private void pictureBox_MouseDown(object sender, MouseEventArgs e)
        {
            if (!_isSelectingROI || e.Button != MouseButtons.Left)
            {
                _isSelectingROI = false;
                pictureBox.Cursor = Cursors.Default;
            }
            else 
            {
                _roiStartPoint = e.Location;
                _roiEndPoint = e.Location;
            }

        }

        private void pictureBox_MouseMove(object sender, MouseEventArgs e)
        {
            if (!_isSelectingROI || e.Button != MouseButtons.Left) return;
            _roiEndPoint = e.Location;
            pictureBox.Invalidate(); // 实时显示矩形
        }

        private void pictureBox_MouseUp(object sender, MouseEventArgs e)
        {
            if (!_isSelectingROI || e.Button != MouseButtons.Left) return;

            _isSelectingROI = false;
            pictureBox.Cursor = Cursors.Default;

            if (_roiStartPoint != _roiEndPoint)
            {
                _selectedROI = GetImageROI(_roiStartPoint, _roiEndPoint);
                _hasROI = true;
                btnSelectROI.Text = _hasROI ? "清除 ROI" : "选择 ROI";
                pictureBox.Invalidate();
                _logger.LogInfo($"ROI 已选择: {_selectedROI}");

                if (MessageBox.Show("已选择ROI区域，是否立即使用该区域重新识别？", "ROI选择完成",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    PerformRecognition(_processedImage ?? _originalImageCMvd);
                }
            }
            else
            {
                _logger.LogInfo("未选择有效 ROI");
            }
        }
        private void btnRecognize_Click(object sender, EventArgs e)
        {
            if (_originalImageCMvd != null || _processedImage != null)
            {
                PerformRecognition(_processedImage ?? _originalImageCMvd);
            }
        }

        /// <summary>
        /// 将屏幕坐标的ROI转换为图像原始坐标
        /// </summary>
        private Rectangle GetImageROI(Point start, Point end)
        {
            if (_currentImage == null) return Rectangle.Empty;

            float scaleX = (float)pictureBox.ClientSize.Width / _currentImage.Width;
            float scaleY = (float)pictureBox.ClientSize.Height / _currentImage.Height;
            float scale = Math.Min(scaleX, scaleY);
            float offsetX = (pictureBox.ClientSize.Width - _currentImage.Width * scale) / 2;
            float offsetY = (pictureBox.ClientSize.Height - _currentImage.Height * scale) / 2;

            int x1 = (int)((Math.Min(start.X, end.X) - offsetX) / scale);
            int y1 = (int)((Math.Min(start.Y, end.Y) - offsetY) / scale);
            int x2 = (int)((Math.Max(start.X, end.X) - offsetX) / scale);
            int y2 = (int)((Math.Max(start.Y, end.Y) - offsetY) / scale);

            x1 = Math.Max(0, Math.Min(x1, _currentImage.Width));
            y1 = Math.Max(0, Math.Min(y1, _currentImage.Height));
            x2 = Math.Max(0, Math.Min(x2, _currentImage.Width));
            y2 = Math.Max(0, Math.Min(y2, _currentImage.Height));

            return new Rectangle(x1, y1, x2 - x1, y2 - y1);
        }

        private Rectangle GetNormalizedRect(Point p1, Point p2)
        {
            int x = Math.Min(p1.X, p2.X);
            int y = Math.Min(p1.Y, p2.Y);
            int w = Math.Abs(p1.X - p2.X);
            int h = Math.Abs(p1.Y - p2.Y);
            return new Rectangle(x, y, w, h);
        }

        // ---------- 绘制 ----------
        private void pictureBox_Paint(object sender, PaintEventArgs e)
        {
            if (_currentImage == null) return;

            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            float scaleX = (float)pictureBox.ClientSize.Width / _currentImage.Width;
            float scaleY = (float)pictureBox.ClientSize.Height / _currentImage.Height;
            float scale = Math.Min(scaleX, scaleY);
            float offsetX = (pictureBox.ClientSize.Width - _currentImage.Width * scale) / 2;
            float offsetY = (pictureBox.ClientSize.Height - _currentImage.Height * scale) / 2;

            // 绘制识别结果
            foreach (var result in _cnnResults)
                DrawResult(g, result, offsetX, offsetY, scale, Color.Lime, "[CNN]");
            foreach (var result in _2DResults)
                DrawResult(g, result, offsetX, offsetY, scale, Color.Cyan, "[C2D]");
            foreach (var result in _1DResults)
                DrawResult(g, result, offsetX, offsetY, scale, Color.Cyan, "[C1D]");

            // 绘制正在选择的ROI
            if (_isSelectingROI)
            {
                using (Pen pen = new Pen(Color.Yellow, 2) { DashStyle = System.Drawing.Drawing2D.DashStyle.Dash })
                {
                    Rectangle rect = GetNormalizedRect(_roiStartPoint, _roiEndPoint);
                    g.DrawRectangle(pen, rect);
                }
            }

            // 绘制已选定的ROI
            if (_hasROI && _selectedROI.Width > 0 && _selectedROI.Height > 0)
            {
                int x = (int)(_selectedROI.X * scale + offsetX);
                int y = (int)(_selectedROI.Y * scale + offsetY);
                int w = (int)(_selectedROI.Width * scale);
                int h = (int)(_selectedROI.Height * scale);
                using (Pen pen = new Pen(Color.Lime, 2))
                {
                    g.DrawRectangle(pen, x, y, w, h);
                }
            }
        }

        private void DrawResult(Graphics g, object result, float offsetX, float offsetY, float scale, Color color, string prefix)
        {
            // 统一处理两种结果类型
            float centerX, centerY, width, height, angle, estppm;
            string type, content;
            int index;

            if (result is CNNCodeResult cnn)
            {
                centerX = cnn.CenterX; centerY = cnn.CenterY; width = cnn.Width; height = cnn.Height;
                angle = cnn.Angle; type = cnn.Type; content = cnn.Content; index = cnn.Index; estppm = cnn.Estppm;
            }
            else if (result is C1DCodeResult C1DCode)
            {
                centerX = C1DCode.CenterX; centerY = C1DCode.CenterY; width = C1DCode.Width; height = C1DCode.Height;
                angle = C1DCode.Angle; type = C1DCode.Type; content = C1DCode.Content; index = C1DCode.Index; estppm = C1DCode.Estppm;
            }
            else if (result is C2DCodeResult C2DCode)
            {
                centerX = C2DCode.CenterX; centerY = C2DCode.CenterY; width = C2DCode.Width; height = C2DCode.Height;
                angle = C2DCode.Angle; type = C2DCode.Type; content = C2DCode.Content; index = C2DCode.Index; estppm = C2DCode.Estppm;
            }
            else return;

            float scrX = offsetX + centerX * scale;
            float scrY = offsetY + centerY * scale;

            // 中心点
            using (Brush brush = new SolidBrush(color))
                g.FillEllipse(brush, scrX - 4, scrY - 4, 8, 8);

            // 矩形框
            if (width > 0 && height > 0)
            {
                float w = width * scale;
                float h = height * scale;

                // 根据角度修正：倾斜条码时交换宽高
                // 将角度归一化到 0-180 度范围后判断
                double absAngle = Math.Abs(angle) % 180;
                if (absAngle >= 45 && absAngle <= 135)
                {
                    (w, h) = (h, w);
                }

                float halfW = w / 2;
                float halfH = h / 2;
                using (Pen pen = new Pen(color, 2))
                {
                    if (Math.Abs(angle) > 0.1)
                    {
                        g.TranslateTransform(scrX, scrY);
                        g.RotateTransform(angle);
                        g.DrawRectangle(pen, -halfW, -halfH, w, h);
                        g.ResetTransform();
                    }
                    else
                    {
                        g.DrawRectangle(pen, scrX - halfW, scrY - halfH, w, h);
                    }
                }
            }

            // 绘制信息标签
            string shortContent = content.Length > 20 ? content.Substring(0, 20) + "..." : content;
            string[] lines = {
                $"{prefix} 条码 #{index}",
                $"类型: {type}",
                $"内容: {shortContent}",
                $"角度: {angle:F1}°",
                $"精度: {estppm:F2}"
            };

            using (Font font = new Font("微软雅黑", 9, FontStyle.Bold))
            {
                float maxWidth = 0, totalHeight = 0;
                SizeF[] sizes = new SizeF[lines.Length];
                for (int i = 0; i < lines.Length; i++)
                {
                    sizes[i] = g.MeasureString(lines[i], font);
                    maxWidth = Math.Max(maxWidth, sizes[i].Width);
                    totalHeight += sizes[i].Height;
                }

                float padding = 8;
                float boxW = maxWidth + padding * 2;
                float boxH = totalHeight + padding * 2;

                float labelX = scrX + 30;
                float labelY = scrY - boxH / 2;

                if (labelX + boxW > pictureBox.ClientSize.Width)
                    labelX = scrX - boxW - 30;
                if (labelY < 0) labelY = 0;
                if (labelY + boxH > pictureBox.ClientSize.Height)
                    labelY = pictureBox.ClientSize.Height - boxH;

                RectangleF bgRect = new RectangleF(labelX, labelY, boxW, boxH);
                g.FillRectangle(new SolidBrush(Color.FromArgb(220, 0, 0, 0)), bgRect);
                g.DrawRectangle(new Pen(color, 2), bgRect.X, bgRect.Y, bgRect.Width, bgRect.Height);

                float currentY = labelY + padding;
                for (int i = 0; i < lines.Length; i++)
                {
                    g.DrawString(lines[i], font, Brushes.White, labelX + padding, currentY);
                    currentY += sizes[i].Height;
                }
            }
        }

        // ---------- 按钮事件 ----------
        private void btnLoadImage_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "图片文件|*.bmp;*.jpg;*.jpeg;*.png;*.tif;*.tiff;*.gif|所有文件|*.*";
                openFileDialog.Title = "选择要识别的图片";
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    LoadImageFromFile(openFileDialog.FileName);
                }
            }
        }

        private void btnSwitchAlgorithm_Click(object sender, EventArgs e)
        {
            _useCNNCodeReader = !_useCNNCodeReader;
            btnSwitchAlgorithm.Text = _useCNNCodeReader ?
                "切换到\nC1D/C2D算法" : "切换到\nCNNCodeReader";
            _logger.LogInfo($"已切换到{(_useCNNCodeReader ? "CNNCodeReader" : "C1DCodeReader/C2DCodeReader")}算法");

            if (_currentImage != null)
            {
                if (MessageBox.Show("算法已切换，是否重新识别当前图片？", "重新识别",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    PerformRecognition(_processedImage ?? _originalImageCMvd);
                }
            }
        }

        private void btnConfig_Click(object sender, EventArgs e)
        {
            using (ConfigForm form = new ConfigForm(ConfigManager.CurrentConfig.CNNConfig, _logger))
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    _logger.LogInfo("CNNCodeReader参数配置已更新");
                    if (_currentImage != null)
                    {
                        if (MessageBox.Show("配置已更新，是否重新识别当前图片？", "重新识别",
                            MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                        {
                            PerformRecognition(_processedImage ?? _originalImageCMvd);
                        }
                    }
                }
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            _logger.LogInfo("应用程序退出");
            Application.Exit();
        }

        // ---------- 快捷键 ----------
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            switch (keyData)
            {
                case Keys.O | Keys.Control:
                    btnLoadImage_Click(null, null);
                    return true;
                case Keys.Delete:
                    ClearCurrentImage();
                    return true;
                case Keys.F5:
                    if (_originalImageCMvd != null || _processedImage != null)
                    {
                        PerformRecognition(_processedImage ?? _originalImageCMvd);
                    }
                    return true;
                case Keys.F1:
                    ShowHelp();
                    return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void ClearCurrentImage()
        {
            _currentImage?.Dispose();
            _currentImage = null;
            ImagePreprocessor.SafeDispose(_processedImage);
            _processedImage = null;
            ImagePreprocessor.SafeDispose(_originalImageCMvd);
            _originalImageCMvd = null;
            pictureBox.Image = null;
            _1DResults.Clear();
            _2DResults.Clear();
            _cnnResults.Clear();
            listResults.Items.Clear();
            _currentImagePath = string.Empty;
            _hasROI = false;
            btnSelectROI.Text = _hasROI ? "清除 ROI" : "选择 ROI";
            _logger.LogInfo("已清除当前图片");
        }

        private void ShowHelp()
        {
            string helpText = @"海康条码识别Demo - 使用帮助

文件操作：
• Ctrl+O：打开图片文件
• Delete：清除当前图片
• F5：重新识别当前图片
• F1：显示此帮助

其他功能：
• 日志支持彩色显示

如有问题，请检查加密狗状态。";

            MessageBox.Show(helpText, "使用帮助", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void HandleMvdException(MvdException ex)
        {
            _logger.LogError($"MVD算法异常: 0x{ex.ErrorCode:X}");
            if ((uint)ex.ErrorCode == 0x80100015)
            {
                MessageBox.Show($"算法异常: 加密狗初始化失败 (错误码: 0x{ex.ErrorCode:X})\n\n" +
                    "请检查：\n1. 加密狗是否正确安装\n2. 驱动程序是否已安装\n3. 加密狗是否有效",
                    "加密狗错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                MessageBox.Show($"算法异常: 0x{ex.ErrorCode:X}", "错误",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 窗体关闭时释放资源
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _currentImage?.Dispose();
                ImagePreprocessor.SafeDispose(_originalImageCMvd);
                ImagePreprocessor.SafeDispose(_processedImage);
                components?.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}