namespace HikBarCodeReaderDemo
{
    partial class PreprocessingForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.GroupBox groupBoxConfig;

        private System.Windows.Forms.GroupBox grpColorConvert;
        private System.Windows.Forms.CheckBox chkEnableColorConvert;
        private System.Windows.Forms.ComboBox cmbColorModel;

        private System.Windows.Forms.GroupBox grpScale;
        private System.Windows.Forms.CheckBox chkEnableScale;
        private System.Windows.Forms.NumericUpDown numScaleFactor;

        private System.Windows.Forms.GroupBox grpEnhance;
        private System.Windows.Forms.CheckBox chkEnableGamma;
        private System.Windows.Forms.Label lblGammaValue;
        private System.Windows.Forms.NumericUpDown numGamma;
        private System.Windows.Forms.CheckBox chkEnableContrast;
        private System.Windows.Forms.Label lblContrast;
        private System.Windows.Forms.NumericUpDown numContrast;
        private System.Windows.Forms.CheckBox chkEnableBrightness;
        private System.Windows.Forms.Label lblBrightness;
        private System.Windows.Forms.NumericUpDown numBrightness;

        private System.Windows.Forms.GroupBox grpFilter;
        private System.Windows.Forms.CheckBox chkEnableFilter;
        private System.Windows.Forms.ComboBox cmbFilterType;
        private System.Windows.Forms.CheckBox chkEnableInvert;
        private System.Windows.Forms.Label lblFilterKernel;
        private System.Windows.Forms.NumericUpDown numFilterKernel;
        private System.Windows.Forms.Label lblEdgeHighThreshold;
        private System.Windows.Forms.NumericUpDown numEdgeHighThreshold;
        private System.Windows.Forms.Label lblEdgeLowThreshold;
        private System.Windows.Forms.NumericUpDown numEdgeLowThreshold;

        private System.Windows.Forms.GroupBox grpSharpen;
        private System.Windows.Forms.CheckBox chkEnableSharpen;
        private System.Windows.Forms.Label lblSharpenFactor;
        private System.Windows.Forms.NumericUpDown numSharpenFactor;
        private System.Windows.Forms.Label lblSharpenKernel;
        private System.Windows.Forms.NumericUpDown numSharpenKernel;

        private System.Windows.Forms.GroupBox grpMorph;
        private System.Windows.Forms.CheckBox chkEnableMorphology;
        private System.Windows.Forms.ComboBox cmbMorphType;
        private System.Windows.Forms.Label lblMorphKernel;
        private System.Windows.Forms.NumericUpDown numMorphKernel;
        private System.Windows.Forms.Label lblMorphIterations;
        private System.Windows.Forms.NumericUpDown numMorphIterations;

        private System.Windows.Forms.GroupBox grpBinary;
        private System.Windows.Forms.CheckBox chkEnableBinary;
        private System.Windows.Forms.ComboBox cmbBinaryType;
        private System.Windows.Forms.Label lblBinaryLowThreshold;
        private System.Windows.Forms.NumericUpDown numBinaryLowThreshold;
        private System.Windows.Forms.Label lblBinaryHighThreshold;
        private System.Windows.Forms.NumericUpDown numBinaryHighThreshold;
        private System.Windows.Forms.Label lblBinaryKernel;
        private System.Windows.Forms.NumericUpDown numBinaryKernel;
        private System.Windows.Forms.Label lblBinaryThresholdOffset;
        private System.Windows.Forms.NumericUpDown numBinaryThresholdOffset;

        private System.Windows.Forms.PictureBox pictureBoxPreview;
        private System.Windows.Forms.Button btnApply;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Label lblCrashWarning;

        private void InitializeComponent()
        {
            this.groupBoxConfig = new System.Windows.Forms.GroupBox();
            this.grpColorConvert = new System.Windows.Forms.GroupBox();
            this.chkEnableColorConvert = new System.Windows.Forms.CheckBox();
            this.cmbColorModel = new System.Windows.Forms.ComboBox();
            this.grpScale = new System.Windows.Forms.GroupBox();
            this.chkEnableScale = new System.Windows.Forms.CheckBox();
            this.numScaleFactor = new System.Windows.Forms.NumericUpDown();
            this.grpEnhance = new System.Windows.Forms.GroupBox();
            this.chkEnableGamma = new System.Windows.Forms.CheckBox();
            this.lblGammaValue = new System.Windows.Forms.Label();
            this.numGamma = new System.Windows.Forms.NumericUpDown();
            this.chkEnableContrast = new System.Windows.Forms.CheckBox();
            this.chkEnableBrightness = new System.Windows.Forms.CheckBox();
            this.lblContrast = new System.Windows.Forms.Label();
            this.numContrast = new System.Windows.Forms.NumericUpDown();
            this.lblBrightness = new System.Windows.Forms.Label();
            this.numBrightness = new System.Windows.Forms.NumericUpDown();
            this.grpFilter = new System.Windows.Forms.GroupBox();
            this.chkEnableFilter = new System.Windows.Forms.CheckBox();
            this.cmbFilterType = new System.Windows.Forms.ComboBox();
            this.chkEnableInvert = new System.Windows.Forms.CheckBox();
            this.lblFilterKernel = new System.Windows.Forms.Label();
            this.numFilterKernel = new System.Windows.Forms.NumericUpDown();
            this.lblEdgeHighThreshold = new System.Windows.Forms.Label();
            this.numEdgeHighThreshold = new System.Windows.Forms.NumericUpDown();
            this.lblEdgeLowThreshold = new System.Windows.Forms.Label();
            this.numEdgeLowThreshold = new System.Windows.Forms.NumericUpDown();
            this.grpSharpen = new System.Windows.Forms.GroupBox();
            this.chkEnableSharpen = new System.Windows.Forms.CheckBox();
            this.lblSharpenFactor = new System.Windows.Forms.Label();
            this.numSharpenFactor = new System.Windows.Forms.NumericUpDown();
            this.lblSharpenKernel = new System.Windows.Forms.Label();
            this.numSharpenKernel = new System.Windows.Forms.NumericUpDown();
            this.grpMorph = new System.Windows.Forms.GroupBox();
            this.chkEnableMorphology = new System.Windows.Forms.CheckBox();
            this.cmbMorphType = new System.Windows.Forms.ComboBox();
            this.lblMorphKernel = new System.Windows.Forms.Label();
            this.numMorphKernel = new System.Windows.Forms.NumericUpDown();
            this.lblMorphIterations = new System.Windows.Forms.Label();
            this.numMorphIterations = new System.Windows.Forms.NumericUpDown();
            this.grpBinary = new System.Windows.Forms.GroupBox();
            this.chkEnableBinary = new System.Windows.Forms.CheckBox();
            this.cmbBinaryType = new System.Windows.Forms.ComboBox();
            this.lblBinaryLowThreshold = new System.Windows.Forms.Label();
            this.numBinaryLowThreshold = new System.Windows.Forms.NumericUpDown();
            this.lblBinaryHighThreshold = new System.Windows.Forms.Label();
            this.numBinaryHighThreshold = new System.Windows.Forms.NumericUpDown();
            this.lblBinaryKernel = new System.Windows.Forms.Label();
            this.numBinaryKernel = new System.Windows.Forms.NumericUpDown();
            this.lblBinaryThresholdOffset = new System.Windows.Forms.Label();
            this.numBinaryThresholdOffset = new System.Windows.Forms.NumericUpDown();
            this.pictureBoxPreview = new System.Windows.Forms.PictureBox();
            this.btnApply = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.lblCrashWarning = new System.Windows.Forms.Label();
            this.groupBoxConfig.SuspendLayout();
            this.grpColorConvert.SuspendLayout();
            this.grpScale.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numScaleFactor)).BeginInit();
            this.grpEnhance.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numGamma)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numContrast)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numBrightness)).BeginInit();
            this.grpFilter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numFilterKernel)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numEdgeHighThreshold)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numEdgeLowThreshold)).BeginInit();
            this.grpSharpen.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numSharpenFactor)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSharpenKernel)).BeginInit();
            this.grpMorph.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numMorphKernel)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMorphIterations)).BeginInit();
            this.grpBinary.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numBinaryLowThreshold)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numBinaryHighThreshold)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numBinaryKernel)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numBinaryThresholdOffset)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxPreview)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBoxConfig
            // 
            this.groupBoxConfig.Controls.Add(this.grpColorConvert);
            this.groupBoxConfig.Controls.Add(this.grpScale);
            this.groupBoxConfig.Controls.Add(this.grpEnhance);
            this.groupBoxConfig.Controls.Add(this.grpFilter);
            this.groupBoxConfig.Controls.Add(this.grpSharpen);
            this.groupBoxConfig.Controls.Add(this.grpMorph);
            this.groupBoxConfig.Controls.Add(this.grpBinary);
            this.groupBoxConfig.Location = new System.Drawing.Point(12, 12);
            this.groupBoxConfig.Name = "groupBoxConfig";
            this.groupBoxConfig.Size = new System.Drawing.Size(460, 610);
            this.groupBoxConfig.TabIndex = 0;
            this.groupBoxConfig.TabStop = false;
            this.groupBoxConfig.Text = "预处理选项";
            // 
            // grpColorConvert
            // 
            this.grpColorConvert.Controls.Add(this.chkEnableColorConvert);
            this.grpColorConvert.Controls.Add(this.cmbColorModel);
            this.grpColorConvert.Location = new System.Drawing.Point(15, 25);
            this.grpColorConvert.Name = "grpColorConvert";
            this.grpColorConvert.Size = new System.Drawing.Size(205, 68);
            this.grpColorConvert.TabIndex = 0;
            this.grpColorConvert.TabStop = false;
            this.grpColorConvert.Text = "颜色转换";
            // 
            // chkEnableColorConvert
            // 
            this.chkEnableColorConvert.AutoSize = true;
            this.chkEnableColorConvert.Location = new System.Drawing.Point(10, 22);
            this.chkEnableColorConvert.Name = "chkEnableColorConvert";
            this.chkEnableColorConvert.Size = new System.Drawing.Size(108, 28);
            this.chkEnableColorConvert.TabIndex = 0;
            this.chkEnableColorConvert.Text = "启用转换";
            this.chkEnableColorConvert.UseVisualStyleBackColor = true;
            // 
            // cmbColorModel
            // 
            this.cmbColorModel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbColorModel.FormattingEnabled = true;
            this.cmbColorModel.Location = new System.Drawing.Point(95, 20);
            this.cmbColorModel.Name = "cmbColorModel";
            this.cmbColorModel.Size = new System.Drawing.Size(100, 32);
            this.cmbColorModel.TabIndex = 1;
            // 
            // grpScale
            // 
            this.grpScale.Controls.Add(this.chkEnableScale);
            this.grpScale.Controls.Add(this.numScaleFactor);
            this.grpScale.Location = new System.Drawing.Point(15, 101);
            this.grpScale.Name = "grpScale";
            this.grpScale.Size = new System.Drawing.Size(205, 55);
            this.grpScale.TabIndex = 1;
            this.grpScale.TabStop = false;
            this.grpScale.Text = "缩放";
            // 
            // chkEnableScale
            // 
            this.chkEnableScale.AutoSize = true;
            this.chkEnableScale.Location = new System.Drawing.Point(10, 22);
            this.chkEnableScale.Name = "chkEnableScale";
            this.chkEnableScale.Size = new System.Drawing.Size(108, 28);
            this.chkEnableScale.TabIndex = 0;
            this.chkEnableScale.Text = "启用缩放";
            this.chkEnableScale.UseVisualStyleBackColor = true;
            // 
            // numScaleFactor
            // 
            this.numScaleFactor.DecimalPlaces = 2;
            this.numScaleFactor.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.numScaleFactor.Location = new System.Drawing.Point(110, 20);
            this.numScaleFactor.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            this.numScaleFactor.Name = "numScaleFactor";
            this.numScaleFactor.Size = new System.Drawing.Size(80, 31);
            this.numScaleFactor.TabIndex = 1;
            this.numScaleFactor.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // grpEnhance
            // 
            this.grpEnhance.Controls.Add(this.chkEnableGamma);
            this.grpEnhance.Controls.Add(this.lblGammaValue);
            this.grpEnhance.Controls.Add(this.numGamma);
            this.grpEnhance.Controls.Add(this.chkEnableContrast);
            this.grpEnhance.Controls.Add(this.chkEnableBrightness);
            this.grpEnhance.Controls.Add(this.lblContrast);
            this.grpEnhance.Controls.Add(this.numContrast);
            this.grpEnhance.Controls.Add(this.lblBrightness);
            this.grpEnhance.Controls.Add(this.numBrightness);
            this.grpEnhance.Location = new System.Drawing.Point(15, 164);
            this.grpEnhance.Name = "grpEnhance";
            this.grpEnhance.Size = new System.Drawing.Size(205, 195);
            this.grpEnhance.TabIndex = 2;
            this.grpEnhance.TabStop = false;
            this.grpEnhance.Text = "图像增强";
            // 
            // chkEnableGamma
            // 
            this.chkEnableGamma.AutoSize = true;
            this.chkEnableGamma.Location = new System.Drawing.Point(10, 22);
            this.chkEnableGamma.Name = "chkEnableGamma";
            this.chkEnableGamma.Size = new System.Drawing.Size(103, 28);
            this.chkEnableGamma.TabIndex = 1;
            this.chkEnableGamma.Text = "Gamma";
            this.chkEnableGamma.UseVisualStyleBackColor = true;
            // 
            // lblGammaValue
            // 
            this.lblGammaValue.AutoSize = true;
            this.lblGammaValue.Location = new System.Drawing.Point(10, 49);
            this.lblGammaValue.Name = "lblGammaValue";
            this.lblGammaValue.Size = new System.Drawing.Size(95, 24);
            this.lblGammaValue.TabIndex = 2;
            this.lblGammaValue.Text = "Gamma值";
            // 
            // numGamma
            // 
            this.numGamma.DecimalPlaces = 1;
            this.numGamma.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.numGamma.Location = new System.Drawing.Point(85, 47);
            this.numGamma.Maximum = new decimal(new int[] {
            50,
            0,
            0,
            65536});
            this.numGamma.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.numGamma.Name = "numGamma";
            this.numGamma.Size = new System.Drawing.Size(70, 31);
            this.numGamma.TabIndex = 3;
            this.numGamma.Value = new decimal(new int[] {
            10,
            0,
            0,
            65536});
            // 
            // chkEnableContrast
            // 
            this.chkEnableContrast.AutoSize = true;
            this.chkEnableContrast.Location = new System.Drawing.Point(10, 78);
            this.chkEnableContrast.Name = "chkEnableContrast";
            this.chkEnableContrast.Size = new System.Drawing.Size(90, 28);
            this.chkEnableContrast.TabIndex = 4;
            this.chkEnableContrast.Text = "对比度";
            this.chkEnableContrast.UseVisualStyleBackColor = true;
            // 
            // chkEnableBrightness
            // 
            this.chkEnableBrightness.AutoSize = true;
            this.chkEnableBrightness.Location = new System.Drawing.Point(10, 132);
            this.chkEnableBrightness.Name = "chkEnableBrightness";
            this.chkEnableBrightness.Size = new System.Drawing.Size(72, 28);
            this.chkEnableBrightness.TabIndex = 7;
            this.chkEnableBrightness.Text = "亮度";
            this.chkEnableBrightness.UseVisualStyleBackColor = true;
            // 
            // lblContrast
            // 
            this.lblContrast.AutoSize = true;
            this.lblContrast.Location = new System.Drawing.Point(10, 105);
            this.lblContrast.Name = "lblContrast";
            this.lblContrast.Size = new System.Drawing.Size(64, 24);
            this.lblContrast.TabIndex = 5;
            this.lblContrast.Text = "对比度";
            // 
            // numContrast
            // 
            this.numContrast.Location = new System.Drawing.Point(85, 103);
            this.numContrast.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.numContrast.Minimum = new decimal(new int[] {
            255,
            0,
            0,
            -2147483648});
            this.numContrast.Name = "numContrast";
            this.numContrast.Size = new System.Drawing.Size(70, 31);
            this.numContrast.TabIndex = 6;
            // 
            // lblBrightness
            // 
            this.lblBrightness.AutoSize = true;
            this.lblBrightness.Location = new System.Drawing.Point(10, 159);
            this.lblBrightness.Name = "lblBrightness";
            this.lblBrightness.Size = new System.Drawing.Size(46, 24);
            this.lblBrightness.TabIndex = 8;
            this.lblBrightness.Text = "亮度";
            // 
            // numBrightness
            // 
            this.numBrightness.Location = new System.Drawing.Point(85, 157);
            this.numBrightness.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.numBrightness.Minimum = new decimal(new int[] {
            255,
            0,
            0,
            -2147483648});
            this.numBrightness.Name = "numBrightness";
            this.numBrightness.Size = new System.Drawing.Size(70, 31);
            this.numBrightness.TabIndex = 9;
            // 
            // grpFilter
            // 
            this.grpFilter.Controls.Add(this.chkEnableFilter);
            this.grpFilter.Controls.Add(this.cmbFilterType);
            this.grpFilter.Controls.Add(this.chkEnableInvert);
            this.grpFilter.Controls.Add(this.lblFilterKernel);
            this.grpFilter.Controls.Add(this.numFilterKernel);
            this.grpFilter.Controls.Add(this.lblEdgeHighThreshold);
            this.grpFilter.Controls.Add(this.numEdgeHighThreshold);
            this.grpFilter.Controls.Add(this.lblEdgeLowThreshold);
            this.grpFilter.Controls.Add(this.numEdgeLowThreshold);
            this.grpFilter.Location = new System.Drawing.Point(240, 25);
            this.grpFilter.Name = "grpFilter";
            this.grpFilter.Size = new System.Drawing.Size(205, 165);
            this.grpFilter.TabIndex = 4;
            this.grpFilter.TabStop = false;
            this.grpFilter.Text = "滤波";
            // 
            // chkEnableFilter
            // 
            this.chkEnableFilter.AutoSize = true;
            this.chkEnableFilter.Location = new System.Drawing.Point(10, 22);
            this.chkEnableFilter.Name = "chkEnableFilter";
            this.chkEnableFilter.Size = new System.Drawing.Size(108, 28);
            this.chkEnableFilter.TabIndex = 0;
            this.chkEnableFilter.Text = "启用滤波";
            this.chkEnableFilter.UseVisualStyleBackColor = true;
            // 
            // cmbFilterType
            // 
            this.cmbFilterType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFilterType.FormattingEnabled = true;
            this.cmbFilterType.Items.AddRange(new object[] {
            "均值滤波",
            "高斯滤波",
            "中值滤波",
            "边缘提取"});
            this.cmbFilterType.Location = new System.Drawing.Point(95, 20);
            this.cmbFilterType.Name = "cmbFilterType";
            this.cmbFilterType.Size = new System.Drawing.Size(98, 32);
            this.cmbFilterType.TabIndex = 1;
            // 
            // chkEnableInvert
            // 
            this.chkEnableInvert.AutoSize = true;
            this.chkEnableInvert.Location = new System.Drawing.Point(10, 50);
            this.chkEnableInvert.Name = "chkEnableInvert";
            this.chkEnableInvert.Size = new System.Drawing.Size(72, 28);
            this.chkEnableInvert.TabIndex = 0;
            this.chkEnableInvert.Text = "反色";
            this.chkEnableInvert.UseVisualStyleBackColor = true;
            // 
            // lblFilterKernel
            // 
            this.lblFilterKernel.AutoSize = true;
            this.lblFilterKernel.Location = new System.Drawing.Point(10, 78);
            this.lblFilterKernel.Name = "lblFilterKernel";
            this.lblFilterKernel.Size = new System.Drawing.Size(64, 24);
            this.lblFilterKernel.TabIndex = 2;
            this.lblFilterKernel.Text = "核大小";
            // 
            // numFilterKernel
            // 
            this.numFilterKernel.Location = new System.Drawing.Point(60, 76);
            this.numFilterKernel.Maximum = new decimal(new int[] {
            51,
            0,
            0,
            0});
            this.numFilterKernel.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numFilterKernel.Name = "numFilterKernel";
            this.numFilterKernel.Size = new System.Drawing.Size(55, 31);
            this.numFilterKernel.TabIndex = 3;
            this.numFilterKernel.Value = new decimal(new int[] {
            3,
            0,
            0,
            0});
            // 
            // lblEdgeHighThreshold
            // 
            this.lblEdgeHighThreshold.AutoSize = true;
            this.lblEdgeHighThreshold.Location = new System.Drawing.Point(10, 105);
            this.lblEdgeHighThreshold.Name = "lblEdgeHighThreshold";
            this.lblEdgeHighThreshold.Size = new System.Drawing.Size(64, 24);
            this.lblEdgeHighThreshold.TabIndex = 4;
            this.lblEdgeHighThreshold.Text = "高阈值";
            // 
            // numEdgeHighThreshold
            // 
            this.numEdgeHighThreshold.Location = new System.Drawing.Point(60, 103);
            this.numEdgeHighThreshold.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.numEdgeHighThreshold.Name = "numEdgeHighThreshold";
            this.numEdgeHighThreshold.Size = new System.Drawing.Size(55, 31);
            this.numEdgeHighThreshold.TabIndex = 5;
            this.numEdgeHighThreshold.Value = new decimal(new int[] {
            100,
            0,
            0,
            0});
            // 
            // lblEdgeLowThreshold
            // 
            this.lblEdgeLowThreshold.AutoSize = true;
            this.lblEdgeLowThreshold.Location = new System.Drawing.Point(10, 105);
            this.lblEdgeLowThreshold.Name = "lblEdgeLowThreshold";
            this.lblEdgeLowThreshold.Size = new System.Drawing.Size(64, 24);
            this.lblEdgeLowThreshold.TabIndex = 6;
            this.lblEdgeLowThreshold.Text = "低阈值";
            // 
            // numEdgeLowThreshold
            // 
            this.numEdgeLowThreshold.Location = new System.Drawing.Point(60, 103);
            this.numEdgeLowThreshold.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.numEdgeLowThreshold.Name = "numEdgeLowThreshold";
            this.numEdgeLowThreshold.Size = new System.Drawing.Size(55, 31);
            this.numEdgeLowThreshold.TabIndex = 7;
            this.numEdgeLowThreshold.Value = new decimal(new int[] {
            50,
            0,
            0,
            0});
            // 
            // grpSharpen
            // 
            this.grpSharpen.Controls.Add(this.chkEnableSharpen);
            this.grpSharpen.Controls.Add(this.lblSharpenFactor);
            this.grpSharpen.Controls.Add(this.numSharpenFactor);
            this.grpSharpen.Controls.Add(this.lblSharpenKernel);
            this.grpSharpen.Controls.Add(this.numSharpenKernel);
            this.grpSharpen.Location = new System.Drawing.Point(240, 198);
            this.grpSharpen.Name = "grpSharpen";
            this.grpSharpen.Size = new System.Drawing.Size(205, 115);
            this.grpSharpen.TabIndex = 5;
            this.grpSharpen.TabStop = false;
            this.grpSharpen.Text = "锐化";
            // 
            // chkEnableSharpen
            // 
            this.chkEnableSharpen.AutoSize = true;
            this.chkEnableSharpen.Location = new System.Drawing.Point(10, 22);
            this.chkEnableSharpen.Name = "chkEnableSharpen";
            this.chkEnableSharpen.Size = new System.Drawing.Size(108, 28);
            this.chkEnableSharpen.TabIndex = 0;
            this.chkEnableSharpen.Text = "启用锐化";
            this.chkEnableSharpen.UseVisualStyleBackColor = true;
            // 
            // lblSharpenFactor
            // 
            this.lblSharpenFactor.AutoSize = true;
            this.lblSharpenFactor.Location = new System.Drawing.Point(10, 50);
            this.lblSharpenFactor.Name = "lblSharpenFactor";
            this.lblSharpenFactor.Size = new System.Drawing.Size(46, 24);
            this.lblSharpenFactor.TabIndex = 2;
            this.lblSharpenFactor.Text = "强度";
            // 
            // numSharpenFactor
            // 
            this.numSharpenFactor.Location = new System.Drawing.Point(55, 48);
            this.numSharpenFactor.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.numSharpenFactor.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numSharpenFactor.Name = "numSharpenFactor";
            this.numSharpenFactor.Size = new System.Drawing.Size(65, 31);
            this.numSharpenFactor.TabIndex = 3;
            this.numSharpenFactor.Value = new decimal(new int[] {
            100,
            0,
            0,
            0});
            // 
            // lblSharpenKernel
            // 
            this.lblSharpenKernel.AutoSize = true;
            this.lblSharpenKernel.Location = new System.Drawing.Point(10, 78);
            this.lblSharpenKernel.Name = "lblSharpenKernel";
            this.lblSharpenKernel.Size = new System.Drawing.Size(64, 24);
            this.lblSharpenKernel.TabIndex = 4;
            this.lblSharpenKernel.Text = "核大小";
            // 
            // numSharpenKernel
            // 
            this.numSharpenKernel.Location = new System.Drawing.Point(60, 76);
            this.numSharpenKernel.Maximum = new decimal(new int[] {
            51,
            0,
            0,
            0});
            this.numSharpenKernel.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numSharpenKernel.Name = "numSharpenKernel";
            this.numSharpenKernel.Size = new System.Drawing.Size(55, 31);
            this.numSharpenKernel.TabIndex = 5;
            this.numSharpenKernel.Value = new decimal(new int[] {
            3,
            0,
            0,
            0});
            // 
            // grpMorph
            // 
            this.grpMorph.Controls.Add(this.chkEnableMorphology);
            this.grpMorph.Controls.Add(this.cmbMorphType);
            this.grpMorph.Controls.Add(this.lblMorphKernel);
            this.grpMorph.Controls.Add(this.numMorphKernel);
            this.grpMorph.Controls.Add(this.lblMorphIterations);
            this.grpMorph.Controls.Add(this.numMorphIterations);
            this.grpMorph.Location = new System.Drawing.Point(240, 321);
            this.grpMorph.Name = "grpMorph";
            this.grpMorph.Size = new System.Drawing.Size(205, 115);
            this.grpMorph.TabIndex = 6;
            this.grpMorph.TabStop = false;
            this.grpMorph.Text = "形态学";
            // 
            // chkEnableMorphology
            // 
            this.chkEnableMorphology.AutoSize = true;
            this.chkEnableMorphology.Location = new System.Drawing.Point(10, 22);
            this.chkEnableMorphology.Name = "chkEnableMorphology";
            this.chkEnableMorphology.Size = new System.Drawing.Size(126, 28);
            this.chkEnableMorphology.TabIndex = 0;
            this.chkEnableMorphology.Text = "启用形态学";
            this.chkEnableMorphology.UseVisualStyleBackColor = true;
            // 
            // cmbMorphType
            // 
            this.cmbMorphType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMorphType.FormattingEnabled = true;
            this.cmbMorphType.Items.AddRange(new object[] {
            "腐蚀",
            "膨胀",
            "开运算",
            "闭运算"});
            this.cmbMorphType.Location = new System.Drawing.Point(95, 20);
            this.cmbMorphType.Name = "cmbMorphType";
            this.cmbMorphType.Size = new System.Drawing.Size(98, 32);
            this.cmbMorphType.TabIndex = 1;
            // 
            // lblMorphKernel
            // 
            this.lblMorphKernel.AutoSize = true;
            this.lblMorphKernel.Location = new System.Drawing.Point(10, 52);
            this.lblMorphKernel.Name = "lblMorphKernel";
            this.lblMorphKernel.Size = new System.Drawing.Size(64, 24);
            this.lblMorphKernel.TabIndex = 2;
            this.lblMorphKernel.Text = "核大小";
            // 
            // numMorphKernel
            // 
            this.numMorphKernel.Location = new System.Drawing.Point(85, 50);
            this.numMorphKernel.Maximum = new decimal(new int[] {
            51,
            0,
            0,
            0});
            this.numMorphKernel.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numMorphKernel.Name = "numMorphKernel";
            this.numMorphKernel.Size = new System.Drawing.Size(70, 31);
            this.numMorphKernel.TabIndex = 3;
            this.numMorphKernel.Value = new decimal(new int[] {
            3,
            0,
            0,
            0});
            // 
            // lblMorphIterations
            // 
            this.lblMorphIterations.AutoSize = true;
            this.lblMorphIterations.Location = new System.Drawing.Point(10, 81);
            this.lblMorphIterations.Name = "lblMorphIterations";
            this.lblMorphIterations.Size = new System.Drawing.Size(82, 24);
            this.lblMorphIterations.TabIndex = 4;
            this.lblMorphIterations.Text = "迭代次数";
            // 
            // numMorphIterations
            // 
            this.numMorphIterations.Location = new System.Drawing.Point(85, 79);
            this.numMorphIterations.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.numMorphIterations.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numMorphIterations.Name = "numMorphIterations";
            this.numMorphIterations.Size = new System.Drawing.Size(70, 31);
            this.numMorphIterations.TabIndex = 5;
            this.numMorphIterations.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // grpBinary
            // 
            this.grpBinary.Controls.Add(this.chkEnableBinary);
            this.grpBinary.Controls.Add(this.cmbBinaryType);
            this.grpBinary.Controls.Add(this.lblBinaryLowThreshold);
            this.grpBinary.Controls.Add(this.numBinaryLowThreshold);
            this.grpBinary.Controls.Add(this.lblBinaryHighThreshold);
            this.grpBinary.Controls.Add(this.numBinaryHighThreshold);
            this.grpBinary.Controls.Add(this.lblBinaryKernel);
            this.grpBinary.Controls.Add(this.numBinaryKernel);
            this.grpBinary.Controls.Add(this.lblBinaryThresholdOffset);
            this.grpBinary.Controls.Add(this.numBinaryThresholdOffset);
            this.grpBinary.Location = new System.Drawing.Point(240, 444);
            this.grpBinary.Name = "grpBinary";
            this.grpBinary.Size = new System.Drawing.Size(205, 155);
            this.grpBinary.TabIndex = 7;
            this.grpBinary.TabStop = false;
            this.grpBinary.Text = "二值化";
            // 
            // chkEnableBinary
            // 
            this.chkEnableBinary.AutoSize = true;
            this.chkEnableBinary.Location = new System.Drawing.Point(10, 22);
            this.chkEnableBinary.Name = "chkEnableBinary";
            this.chkEnableBinary.Size = new System.Drawing.Size(72, 28);
            this.chkEnableBinary.TabIndex = 0;
            this.chkEnableBinary.Text = "启用";
            this.chkEnableBinary.UseVisualStyleBackColor = true;
            // 
            // cmbBinaryType
            // 
            this.cmbBinaryType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBinaryType.FormattingEnabled = true;
            this.cmbBinaryType.Items.AddRange(new object[] {
            "硬阈值",
            "均值自适应",
            "高斯自适应",
            "OTSU",
            "Kittler",
            "行扫描"});
            this.cmbBinaryType.Location = new System.Drawing.Point(75, 20);
            this.cmbBinaryType.Name = "cmbBinaryType";
            this.cmbBinaryType.Size = new System.Drawing.Size(118, 32);
            this.cmbBinaryType.TabIndex = 1;
            // 
            // lblBinaryLowThreshold
            // 
            this.lblBinaryLowThreshold.AutoSize = true;
            this.lblBinaryLowThreshold.Location = new System.Drawing.Point(10, 50);
            this.lblBinaryLowThreshold.Name = "lblBinaryLowThreshold";
            this.lblBinaryLowThreshold.Size = new System.Drawing.Size(64, 24);
            this.lblBinaryLowThreshold.TabIndex = 2;
            this.lblBinaryLowThreshold.Text = "低阈值";
            // 
            // numBinaryLowThreshold
            // 
            this.numBinaryLowThreshold.Location = new System.Drawing.Point(60, 48);
            this.numBinaryLowThreshold.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.numBinaryLowThreshold.Name = "numBinaryLowThreshold";
            this.numBinaryLowThreshold.Size = new System.Drawing.Size(55, 31);
            this.numBinaryLowThreshold.TabIndex = 3;
            this.numBinaryLowThreshold.Value = new decimal(new int[] {
            128,
            0,
            0,
            0});
            // 
            // lblBinaryHighThreshold
            // 
            this.lblBinaryHighThreshold.AutoSize = true;
            this.lblBinaryHighThreshold.Location = new System.Drawing.Point(10, 78);
            this.lblBinaryHighThreshold.Name = "lblBinaryHighThreshold";
            this.lblBinaryHighThreshold.Size = new System.Drawing.Size(64, 24);
            this.lblBinaryHighThreshold.TabIndex = 4;
            this.lblBinaryHighThreshold.Text = "高阈值";
            // 
            // numBinaryHighThreshold
            // 
            this.numBinaryHighThreshold.Location = new System.Drawing.Point(60, 76);
            this.numBinaryHighThreshold.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.numBinaryHighThreshold.Name = "numBinaryHighThreshold";
            this.numBinaryHighThreshold.Size = new System.Drawing.Size(55, 31);
            this.numBinaryHighThreshold.TabIndex = 5;
            this.numBinaryHighThreshold.Value = new decimal(new int[] {
            255,
            0,
            0,
            0});
            // 
            // lblBinaryKernel
            // 
            this.lblBinaryKernel.AutoSize = true;
            this.lblBinaryKernel.Location = new System.Drawing.Point(10, 106);
            this.lblBinaryKernel.Name = "lblBinaryKernel";
            this.lblBinaryKernel.Size = new System.Drawing.Size(64, 24);
            this.lblBinaryKernel.TabIndex = 6;
            this.lblBinaryKernel.Text = "核大小";
            // 
            // numBinaryKernel
            // 
            this.numBinaryKernel.Location = new System.Drawing.Point(60, 104);
            this.numBinaryKernel.Maximum = new decimal(new int[] {
            51,
            0,
            0,
            0});
            this.numBinaryKernel.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numBinaryKernel.Name = "numBinaryKernel";
            this.numBinaryKernel.Size = new System.Drawing.Size(55, 31);
            this.numBinaryKernel.TabIndex = 7;
            this.numBinaryKernel.Value = new decimal(new int[] {
            3,
            0,
            0,
            0});
            // 
            // lblBinaryThresholdOffset
            // 
            this.lblBinaryThresholdOffset.AutoSize = true;
            this.lblBinaryThresholdOffset.Location = new System.Drawing.Point(10, 134);
            this.lblBinaryThresholdOffset.Name = "lblBinaryThresholdOffset";
            this.lblBinaryThresholdOffset.Size = new System.Drawing.Size(46, 24);
            this.lblBinaryThresholdOffset.TabIndex = 8;
            this.lblBinaryThresholdOffset.Text = "偏移";
            // 
            // numBinaryThresholdOffset
            // 
            this.numBinaryThresholdOffset.Location = new System.Drawing.Point(60, 132);
            this.numBinaryThresholdOffset.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.numBinaryThresholdOffset.Minimum = new decimal(new int[] {
            255,
            0,
            0,
            -2147483648});
            this.numBinaryThresholdOffset.Name = "numBinaryThresholdOffset";
            this.numBinaryThresholdOffset.Size = new System.Drawing.Size(55, 31);
            this.numBinaryThresholdOffset.TabIndex = 9;
            // 
            // pictureBoxPreview
            // 
            this.pictureBoxPreview.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.pictureBoxPreview.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBoxPreview.Location = new System.Drawing.Point(490, 12);
            this.pictureBoxPreview.Name = "pictureBoxPreview";
            this.pictureBoxPreview.Size = new System.Drawing.Size(450, 610);
            this.pictureBoxPreview.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBoxPreview.TabIndex = 1;
            this.pictureBoxPreview.TabStop = false;
            // 
            // btnApply
            // 
            this.btnApply.Location = new System.Drawing.Point(680, 640);
            this.btnApply.Name = "btnApply";
            this.btnApply.Size = new System.Drawing.Size(90, 30);
            this.btnApply.TabIndex = 2;
            this.btnApply.Text = "应用";
            this.btnApply.UseVisualStyleBackColor = true;
            this.btnApply.Click += new System.EventHandler(this.btnApply_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(790, 640);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(90, 30);
            this.btnCancel.TabIndex = 3;
            this.btnCancel.Text = "取消";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnReset
            // 
            this.btnReset.Location = new System.Drawing.Point(560, 640);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(90, 30);
            this.btnReset.TabIndex = 4;
            this.btnReset.Text = "重置";
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // lblCrashWarning
            // 
            this.lblCrashWarning.Font = new System.Drawing.Font("微软雅黑", 7.5F);
            this.lblCrashWarning.ForeColor = System.Drawing.Color.Red;
            this.lblCrashWarning.Location = new System.Drawing.Point(27, 673);
            this.lblCrashWarning.Name = "lblCrashWarning";
            this.lblCrashWarning.Size = new System.Drawing.Size(913, 27);
            this.lblCrashWarning.TabIndex = 5;
            this.lblCrashWarning.Text = "注意：由于海康算子 SDK 约管理 500 个内部 COM 对象后内部表溢出，连续调节预览约 12-17 次后可能触发 SDK 崩溃";
            this.lblCrashWarning.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblCrashWarning.Click += new System.EventHandler(this.lblCrashWarning_Click);
            // 
            // PreprocessingForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 24F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(964, 710);
            this.Controls.Add(this.lblCrashWarning);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnApply);
            this.Controls.Add(this.pictureBoxPreview);
            this.Controls.Add(this.groupBoxConfig);
            this.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "PreprocessingForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "图像预处理配置";
            this.groupBoxConfig.ResumeLayout(false);
            this.grpColorConvert.ResumeLayout(false);
            this.grpColorConvert.PerformLayout();
            this.grpScale.ResumeLayout(false);
            this.grpScale.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numScaleFactor)).EndInit();
            this.grpEnhance.ResumeLayout(false);
            this.grpEnhance.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numGamma)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numContrast)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numBrightness)).EndInit();
            this.grpFilter.ResumeLayout(false);
            this.grpFilter.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numFilterKernel)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numEdgeHighThreshold)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numEdgeLowThreshold)).EndInit();
            this.grpSharpen.ResumeLayout(false);
            this.grpSharpen.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numSharpenFactor)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSharpenKernel)).EndInit();
            this.grpMorph.ResumeLayout(false);
            this.grpMorph.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numMorphKernel)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numMorphIterations)).EndInit();
            this.grpBinary.ResumeLayout(false);
            this.grpBinary.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numBinaryLowThreshold)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numBinaryHighThreshold)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numBinaryKernel)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numBinaryThresholdOffset)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxPreview)).EndInit();
            this.ResumeLayout(false);

        }
    }
}
