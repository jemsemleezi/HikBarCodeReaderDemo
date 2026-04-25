using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using VisionDesigner;

namespace HikBarCodeReaderDemo
{
    public partial class PreprocessingForm : Form
    {
        private readonly CMvdImage _originalImage;          // 原始图像的克隆（由本窗体负责释放）
        private readonly ImagePreprocessor _preprocessor;
        private readonly PreprocessingConfig _config;       // 当前UI对应的配置

        public PreprocessingConfig ResultConfig { get; private set; }
        public CMvdImage PreprocessedImage { get; private set; } // 最终应用后的图像，由调用者释放

        public PreprocessingForm(CMvdImage originalImage)
        {
            InitializeComponent();
            _originalImage = originalImage.Clone(); // 克隆，避免修改外部图像
            _preprocessor = new ImagePreprocessor();
            _config = new PreprocessingConfig();

            // 绑定事件
            chkEnableColorConvert.CheckedChanged += OnConfigChanged;
            cmbColorModel.SelectedIndexChanged += OnConfigChanged;
            chkEnableScale.CheckedChanged += OnConfigChanged;
            numScaleFactor.ValueChanged += OnConfigChanged;
            chkEnableInvert.CheckedChanged += OnConfigChanged;
            chkEnableBinary.CheckedChanged += OnConfigChanged;

            cmbColorModel.Items.Clear();
            cmbColorModel.Items.AddRange(new object[] { 
                "通用灰度", "R通道", "G通道", "B通道", 
                "HSV-H", "HSV-S", "HSV-V", 
                "YUV-Y", "YUV-U", "YUV-V" });
            cmbColorModel.SelectedIndex = 0;

            UpdatePreview();
        }

        private void OnConfigChanged(object sender, EventArgs e)
        {
            // 从控件更新配置
            _config.EnableColorConvert = chkEnableColorConvert.Checked;
            _config.ColorModel = cmbColorModel.SelectedIndex + 1; // 1-based
            _config.EnableScale = chkEnableScale.Checked;
            _config.ScaleFactor = (float)numScaleFactor.Value;
            _config.EnableInvert = chkEnableInvert.Checked;
            _config.EnableBinary = chkEnableBinary.Checked;

            UpdatePreview();
        }

        private void UpdatePreview()
        {
            try
            {
                using (var imageClone = _originalImage.Clone())
                {
                    var steps = GetSteps();
                    var processed = _preprocessor.Preprocess(imageClone, _config, steps);
                    var previewBitmap = ImageHelper.ConvertCMvdImageToBitmap(processed);
                    // 释放旧的预览图像
                    if (pictureBoxPreview.Image != null)
                    {
                        pictureBoxPreview.Image.Dispose();
                    }
                    pictureBoxPreview.Image = previewBitmap;
                    processed.Dispose(); // 预览图像已转为Bitmap，释放CMvdImage
                }
            }
            catch (Exception ex)
            {
                // 预览失败时不处理
                System.Diagnostics.Debug.WriteLine($"预览失败: {ex.Message}");
            }
        }

        private void btnApply_Click(object sender, EventArgs e)
        {
            try
            {
                using (var imageClone = _originalImage.Clone())
                {
                    var steps = GetSteps();
                    var processed = _preprocessor.Preprocess(imageClone, _config, steps);
                    PreprocessedImage = processed; // 转移所有权
                }
                ResultConfig = _config.Clone();
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"预处理失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            chkEnableColorConvert.Checked = false;
            cmbColorModel.SelectedIndex = 0;
            chkEnableScale.Checked = false;
            numScaleFactor.Value = 1.0m;
            chkEnableInvert.Checked = false;
            chkEnableBinary.Checked = false;
        }

        private List<PreprocessStep> GetSteps()
        {
            var steps = new List<PreprocessStep>();
            if (chkEnableColorConvert.Checked) steps.Add(PreprocessStep.ColorConvert);
            if (chkEnableScale.Checked) steps.Add(PreprocessStep.Scale);
            if (chkEnableInvert.Checked) steps.Add(PreprocessStep.Invert);
            if (chkEnableBinary.Checked) steps.Add(PreprocessStep.Binary);
            return steps;
        }

        public enum PreprocessStep
        {
            ColorConvert,
            Scale,
            Invert,
            Binary
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                components?.Dispose();
                _originalImage?.Dispose();
                // 释放预览图像（如果有）
                if (pictureBoxPreview.Image != null)
                {
                    pictureBoxPreview.Image.Dispose();
                }
            }
            base.Dispose(disposing);
        }
    }
}