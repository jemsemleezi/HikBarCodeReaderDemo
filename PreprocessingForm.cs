using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using VisionDesigner;

namespace HikBarCodeReaderDemo
{
    public partial class PreprocessingForm : Form
    {
        private readonly CMvdImage _originalImage;
        private readonly ImagePreprocessor _preprocessor;
        private readonly PreprocessingConfig _config;
        private bool _suppressPreview;
        private bool _isProcessingPreview;
        private bool _pendingPreview;

        public PreprocessingConfig ResultConfig { get; private set; }
        public CMvdImage PreprocessedImage { get; private set; }

        public PreprocessingForm(CMvdImage originalImage)
        {
            InitializeComponent();
            _originalImage = ImageHelper.SafeClone(originalImage);
            _preprocessor = new ImagePreprocessor();
            _config = new PreprocessingConfig();

            chkEnableColorConvert.CheckedChanged += OnConfigChanged;
            cmbColorModel.SelectedIndexChanged += OnConfigChanged;
            chkEnableScale.CheckedChanged += OnConfigChanged;
            numScaleFactor.ValueChanged += OnConfigChanged;
            chkEnableGamma.CheckedChanged += OnConfigChanged;
            numGamma.ValueChanged += OnConfigChanged;
            chkEnableContrast.CheckedChanged += OnConfigChanged;
            numContrast.ValueChanged += OnConfigChanged;
            chkEnableBrightness.CheckedChanged += OnConfigChanged;
            numBrightness.ValueChanged += OnConfigChanged;
            chkEnableFilter.CheckedChanged += OnConfigChanged;
            cmbFilterType.SelectedIndexChanged += OnFilterTypeChanged;
            numFilterKernel.ValueChanged += OnConfigChanged;
            numEdgeHighThreshold.ValueChanged += OnConfigChanged;
            numEdgeLowThreshold.ValueChanged += OnConfigChanged;
            chkEnableInvert.CheckedChanged += OnConfigChanged;
            chkEnableSharpen.CheckedChanged += OnConfigChanged;
            numSharpenFactor.ValueChanged += OnConfigChanged;
            numSharpenKernel.ValueChanged += OnConfigChanged;
            chkEnableMorphology.CheckedChanged += OnConfigChanged;
            cmbMorphType.SelectedIndexChanged += OnConfigChanged;
            numMorphKernel.ValueChanged += OnConfigChanged;
            numMorphIterations.ValueChanged += OnConfigChanged;
            chkEnableBinary.CheckedChanged += OnConfigChanged;
            cmbBinaryType.SelectedIndexChanged += OnBinaryTypeChanged;
            numBinaryLowThreshold.ValueChanged += OnConfigChanged;
            numBinaryHighThreshold.ValueChanged += OnConfigChanged;
            numBinaryKernel.ValueChanged += OnConfigChanged;
            numBinaryThresholdOffset.ValueChanged += OnConfigChanged;

            cmbColorModel.Items.Clear();
            cmbColorModel.Items.AddRange(new object[] {
                "通用灰度", "R通道", "G通道", "B通道",
                "HSV-H", "HSV-S", "HSV-V",
                "YUV-Y", "YUV-U", "YUV-V" });
            cmbColorModel.SelectedIndex = 0;

            UpdateFilterParamVisibility();
            UpdateBinaryParamVisibility();
            UpdatePreview();
        }

        private void OnFilterTypeChanged(object sender, EventArgs e)
        {
            UpdateFilterParamVisibility();
            OnConfigChanged(sender, e);
        }

        private void OnBinaryTypeChanged(object sender, EventArgs e)
        {
            UpdateBinaryParamVisibility();
            OnConfigChanged(sender, e);
        }

        private void UpdateFilterParamVisibility()
        {
            bool isEdge = cmbFilterType.SelectedIndex == 3;
            lblEdgeHighThreshold.Visible = isEdge;
            numEdgeHighThreshold.Visible = isEdge;
            lblEdgeLowThreshold.Visible = isEdge;
            numEdgeLowThreshold.Visible = isEdge;
            lblFilterKernel.Visible = !isEdge;
            numFilterKernel.Visible = !isEdge;
        }

        private void UpdateBinaryParamVisibility()
        {
            int type = cmbBinaryType.SelectedIndex;
            bool isHardThreshold = type == 0;
            bool isMeanThreshold = type == 1;
            bool isGaussianThreshold = type == 2;
            bool isLineScan = type == 5;

            lblBinaryLowThreshold.Visible = isHardThreshold;
            numBinaryLowThreshold.Visible = isHardThreshold;
            lblBinaryHighThreshold.Visible = isHardThreshold;
            numBinaryHighThreshold.Visible = isHardThreshold;

            lblBinaryKernel.Visible = isMeanThreshold;
            numBinaryKernel.Visible = isMeanThreshold;

            lblBinaryThresholdOffset.Visible = isMeanThreshold || isGaussianThreshold;
            numBinaryThresholdOffset.Visible = isMeanThreshold || isGaussianThreshold;
        }

        private void OnConfigChanged(object sender, EventArgs e)
        {
            if (_suppressPreview) return;

            if (_isProcessingPreview)
            {
                _pendingPreview = true;
                return;
            }

            _config.EnableColorConvert = chkEnableColorConvert.Checked;
            _config.ColorModel = cmbColorModel.SelectedIndex + 1;
            _config.EnableScale = chkEnableScale.Checked;
            _config.ScaleFactor = (float)numScaleFactor.Value;
            _config.EnableGamma = chkEnableGamma.Checked;
            _config.GammaValue = (double)numGamma.Value;
            _config.EnableContrast = chkEnableContrast.Checked;
            _config.Contrast = (int)numContrast.Value;
            _config.EnableBrightness = chkEnableBrightness.Checked;
            _config.Brightness = (int)numBrightness.Value;
            _config.EnableFilter = chkEnableFilter.Checked;
            _config.FilterType = cmbFilterType.SelectedIndex;
            _config.FilterKernelSize = (int)numFilterKernel.Value;
            _config.EdgeHighThreshold = (int)numEdgeHighThreshold.Value;
            _config.EdgeLowThreshold = (int)numEdgeLowThreshold.Value;
            _config.EnableInvert = chkEnableInvert.Checked;
            _config.EnableSharpen = chkEnableSharpen.Checked;
            _config.SharpenFactor = (int)numSharpenFactor.Value;
            _config.SharpenKernelSize = (int)numSharpenKernel.Value;
            _config.EnableMorphology = chkEnableMorphology.Checked;
            _config.MorphType = cmbMorphType.SelectedIndex;
            _config.MorphKernelSize = (int)numMorphKernel.Value;
            _config.MorphIterations = (int)numMorphIterations.Value;
            _config.EnableBinary = chkEnableBinary.Checked;
            _config.BinaryType = cmbBinaryType.SelectedIndex;
            _config.BinaryLowThreshold = (int)numBinaryLowThreshold.Value;
            _config.BinaryHighThreshold = (int)numBinaryHighThreshold.Value;
            _config.BinaryKernelSize = (int)numBinaryKernel.Value;
            _config.BinaryThresholdOffset = (int)numBinaryThresholdOffset.Value;

            UpdatePreview();
        }

        private void UpdatePreview()
        {
            ImagePreprocessor.Trace("UpdatePreview: enter");
            if (_isProcessingPreview)
            {
                ImagePreprocessor.Trace("UpdatePreview: already processing, set pending");
                _pendingPreview = true;
                return;
            }

            _isProcessingPreview = true;
            _pendingPreview = false;

            try
            {
                CMvdImage processed = null;
                Bitmap oldBitmap = null;
                try
                {
                    var imageClone = ImageHelper.SafeClone(_originalImage);
                    try
                    {
                        ImagePreprocessor.Trace("UpdatePreview: imageClone OK");
                        var steps = GetSteps();
                        ImagePreprocessor.Trace($"UpdatePreview: calling Preprocess, steps={string.Join(",", steps)}");
                        processed = _preprocessor.Preprocess(imageClone, _config, steps);
                        ImagePreprocessor.Trace("UpdatePreview: Preprocess returned");
                        ImagePreprocessor.Trace("UpdatePreview: calling ConvertCMvdImageToBitmap");
                        var previewBitmap = ImageHelper.ConvertCMvdImageToBitmap(processed);
                        ImagePreprocessor.Trace("UpdatePreview: ConvertCMvdImageToBitmap OK");
                        oldBitmap = (Bitmap)pictureBoxPreview.Image;
                        pictureBoxPreview.Image = previewBitmap;
                        ImagePreprocessor.Trace("UpdatePreview: pictureBox updated");
                        oldBitmap?.Dispose();
                        oldBitmap = null;
                        ImagePreprocessor.Trace("UpdatePreview: disposing processed");
                        ImagePreprocessor.SafeDispose(processed);
                        processed = null;
                        ImagePreprocessor.Trace("UpdatePreview: processed disposed");
                    }
                finally
                {
                    ImagePreprocessor.SafeDispose(imageClone);
                    ImagePreprocessor.Trace("UpdatePreview: imageClone disposed");
                }
            }
                catch (Exception ex)
                {
                    ImagePreprocessor.Trace($"UpdatePreview: exception {ex.GetType().Name}: {ex.Message}");
                    oldBitmap?.Dispose();
                    ImagePreprocessor.SafeDispose(processed);
                    System.Diagnostics.Debug.WriteLine($"预览失败: {ex.Message}");
                }
            }
            finally
            {
                ImagePreprocessor.Trace("UpdatePreview: finally");
                _isProcessingPreview = false;
                if (_pendingPreview)
                {
                    ImagePreprocessor.Trace("UpdatePreview: pending retrigger");
                    UpdatePreview();
                }
                ImagePreprocessor.Trace("UpdatePreview: exit");
            }
        }

        private void btnApply_Click(object sender, EventArgs e)
        {
            try
            {
                var imageClone = ImageHelper.SafeClone(_originalImage);
                try
                {
                    var steps = GetSteps();
                    var processed = _preprocessor.Preprocess(imageClone, _config, steps);
                    PreprocessedImage = processed;
                }
                finally
                {
                    ImagePreprocessor.SafeDispose(imageClone);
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
            _suppressPreview = true;

            chkEnableColorConvert.Checked = false;
            cmbColorModel.SelectedIndex = 0;
            chkEnableScale.Checked = false;
            numScaleFactor.Value = 1.0m;
            chkEnableGamma.Checked = false;
            numGamma.Value = 1.0m;
            chkEnableContrast.Checked = false;
            numContrast.Value = 0;
            chkEnableBrightness.Checked = false;
            numBrightness.Value = 0;
            chkEnableFilter.Checked = false;
            cmbFilterType.SelectedIndex = 0;
            numFilterKernel.Value = 3;
            numEdgeHighThreshold.Value = 100;
            numEdgeLowThreshold.Value = 50;
            chkEnableInvert.Checked = false;
            chkEnableSharpen.Checked = false;
            numSharpenFactor.Value = 100;
            numSharpenKernel.Value = 3;
            chkEnableMorphology.Checked = false;
            cmbMorphType.SelectedIndex = 0;
            numMorphKernel.Value = 3;
            numMorphIterations.Value = 1;
            chkEnableBinary.Checked = false;
            cmbBinaryType.SelectedIndex = 3;
            numBinaryLowThreshold.Value = 128;
            numBinaryHighThreshold.Value = 255;
            numBinaryKernel.Value = 3;
            numBinaryThresholdOffset.Value = 0;

            _suppressPreview = false;
            UpdatePreview();
        }

        private List<PreprocessStep> GetSteps()
        {
            var steps = new List<PreprocessStep>();
            if (chkEnableColorConvert.Checked) steps.Add(PreprocessStep.ColorConvert);
            if (chkEnableScale.Checked) steps.Add(PreprocessStep.Scale);
            if (chkEnableGamma.Checked || chkEnableContrast.Checked || chkEnableBrightness.Checked)
                steps.Add(PreprocessStep.Enhance);
            if (chkEnableFilter.Checked) steps.Add(PreprocessStep.Filter);
            if (chkEnableSharpen.Checked) steps.Add(PreprocessStep.Sharpen);
            if (chkEnableMorphology.Checked) steps.Add(PreprocessStep.Morphology);
            if (chkEnableInvert.Checked) steps.Add(PreprocessStep.Invert);
            if (chkEnableBinary.Checked) steps.Add(PreprocessStep.Binary);
            return steps;
        }

        public enum PreprocessStep
        {
            ColorConvert,
            Scale,
            Enhance,
            Filter,
            Sharpen,
            Morphology,
            Invert,
            Binary
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                components?.Dispose();
                ImagePreprocessor.SafeDispose(_originalImage);
                if (pictureBoxPreview.Image != null)
                {
                    pictureBoxPreview.Image.Dispose();
                }
            }
            base.Dispose(disposing);
        }

        private void lblCrashWarning_Click(object sender, EventArgs e)
        {

        }
    }
}
