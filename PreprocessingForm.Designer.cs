namespace HikBarCodeReaderDemo
{
    partial class PreprocessingForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.GroupBox groupBoxConfig;
        private System.Windows.Forms.CheckBox chkEnableColorConvert;
        private System.Windows.Forms.ComboBox cmbColorModel;
        private System.Windows.Forms.CheckBox chkEnableScale;
        private System.Windows.Forms.NumericUpDown numScaleFactor;
        private System.Windows.Forms.CheckBox chkEnableInvert;
        private System.Windows.Forms.CheckBox chkEnableBinary;
        private System.Windows.Forms.PictureBox pictureBoxPreview;
        private System.Windows.Forms.Button btnApply;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Label lblColorModel;
        private System.Windows.Forms.Label lblScaleFactor;

        private void InitializeComponent()
        {
            this.groupBoxConfig = new System.Windows.Forms.GroupBox();
            this.lblScaleFactor = new System.Windows.Forms.Label();
            this.numScaleFactor = new System.Windows.Forms.NumericUpDown();
            this.chkEnableBinary = new System.Windows.Forms.CheckBox();
            this.chkEnableInvert = new System.Windows.Forms.CheckBox();
            this.lblColorModel = new System.Windows.Forms.Label();
            this.cmbColorModel = new System.Windows.Forms.ComboBox();
            this.chkEnableScale = new System.Windows.Forms.CheckBox();
            this.chkEnableColorConvert = new System.Windows.Forms.CheckBox();
            this.pictureBoxPreview = new System.Windows.Forms.PictureBox();
            this.btnApply = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.groupBoxConfig.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numScaleFactor)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxPreview)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBoxConfig
            // 
            this.groupBoxConfig.Controls.Add(this.lblScaleFactor);
            this.groupBoxConfig.Controls.Add(this.numScaleFactor);
            this.groupBoxConfig.Controls.Add(this.chkEnableBinary);
            this.groupBoxConfig.Controls.Add(this.chkEnableInvert);
            this.groupBoxConfig.Controls.Add(this.lblColorModel);
            this.groupBoxConfig.Controls.Add(this.cmbColorModel);
            this.groupBoxConfig.Controls.Add(this.chkEnableScale);
            this.groupBoxConfig.Controls.Add(this.chkEnableColorConvert);
            this.groupBoxConfig.Location = new System.Drawing.Point(12, 12);
            this.groupBoxConfig.Name = "groupBoxConfig";
            this.groupBoxConfig.Size = new System.Drawing.Size(300, 280);
            this.groupBoxConfig.TabIndex = 0;
            this.groupBoxConfig.TabStop = false;
            this.groupBoxConfig.Text = "预处理选项";
            // 
            // lblScaleFactor
            // 
            this.lblScaleFactor.AutoSize = true;
            this.lblScaleFactor.Location = new System.Drawing.Point(16, 178);
            this.lblScaleFactor.Name = "lblScaleFactor";
            this.lblScaleFactor.Size = new System.Drawing.Size(86, 24);
            this.lblScaleFactor.TabIndex = 8;
            this.lblScaleFactor.Text = "缩放比例:";
            // 
            // numScaleFactor
            // 
            this.numScaleFactor.DecimalPlaces = 2;
            this.numScaleFactor.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.numScaleFactor.Location = new System.Drawing.Point(108, 171);
            this.numScaleFactor.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            this.numScaleFactor.Name = "numScaleFactor";
            this.numScaleFactor.Size = new System.Drawing.Size(80, 31);
            this.numScaleFactor.TabIndex = 7;
            this.numScaleFactor.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // chkEnableBinary
            // 
            this.chkEnableBinary.AutoSize = true;
            this.chkEnableBinary.Location = new System.Drawing.Point(20, 223);
            this.chkEnableBinary.Name = "chkEnableBinary";
            this.chkEnableBinary.Size = new System.Drawing.Size(90, 28);
            this.chkEnableBinary.TabIndex = 5;
            this.chkEnableBinary.Text = "二值化";
            this.chkEnableBinary.UseVisualStyleBackColor = true;
            // 
            // chkEnableInvert
            // 
            this.chkEnableInvert.AutoSize = true;
            this.chkEnableInvert.Location = new System.Drawing.Point(20, 102);
            this.chkEnableInvert.Name = "chkEnableInvert";
            this.chkEnableInvert.Size = new System.Drawing.Size(72, 28);
            this.chkEnableInvert.TabIndex = 4;
            this.chkEnableInvert.Text = "反色";
            this.chkEnableInvert.UseVisualStyleBackColor = true;
            // 
            // lblColorModel
            // 
            this.lblColorModel.AutoSize = true;
            this.lblColorModel.Location = new System.Drawing.Point(16, 62);
            this.lblColorModel.Name = "lblColorModel";
            this.lblColorModel.Size = new System.Drawing.Size(86, 24);
            this.lblColorModel.TabIndex = 3;
            this.lblColorModel.Text = "通道模式:";
            // 
            // cmbColorModel
            // 
            this.cmbColorModel.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbColorModel.FormattingEnabled = true;
            this.cmbColorModel.Location = new System.Drawing.Point(108, 59);
            this.cmbColorModel.Name = "cmbColorModel";
            this.cmbColorModel.Size = new System.Drawing.Size(140, 32);
            this.cmbColorModel.TabIndex = 2;
            // 
            // chkEnableScale
            // 
            this.chkEnableScale.AutoSize = true;
            this.chkEnableScale.Location = new System.Drawing.Point(20, 147);
            this.chkEnableScale.Name = "chkEnableScale";
            this.chkEnableScale.Size = new System.Drawing.Size(72, 28);
            this.chkEnableScale.TabIndex = 1;
            this.chkEnableScale.Text = "缩放";
            this.chkEnableScale.UseVisualStyleBackColor = true;
            // 
            // chkEnableColorConvert
            // 
            this.chkEnableColorConvert.AutoSize = true;
            this.chkEnableColorConvert.Location = new System.Drawing.Point(20, 30);
            this.chkEnableColorConvert.Name = "chkEnableColorConvert";
            this.chkEnableColorConvert.Size = new System.Drawing.Size(108, 28);
            this.chkEnableColorConvert.TabIndex = 0;
            this.chkEnableColorConvert.Text = "颜色转换";
            this.chkEnableColorConvert.UseVisualStyleBackColor = true;
            // 
            // pictureBoxPreview
            // 
            this.pictureBoxPreview.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.pictureBoxPreview.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBoxPreview.Location = new System.Drawing.Point(330, 12);
            this.pictureBoxPreview.Name = "pictureBoxPreview";
            this.pictureBoxPreview.Size = new System.Drawing.Size(400, 400);
            this.pictureBoxPreview.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBoxPreview.TabIndex = 1;
            this.pictureBoxPreview.TabStop = false;
            // 
            // btnApply
            // 
            this.btnApply.Location = new System.Drawing.Point(550, 430);
            this.btnApply.Name = "btnApply";
            this.btnApply.Size = new System.Drawing.Size(90, 30);
            this.btnApply.TabIndex = 2;
            this.btnApply.Text = "应用";
            this.btnApply.UseVisualStyleBackColor = true;
            this.btnApply.Click += new System.EventHandler(this.btnApply_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(650, 430);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(90, 30);
            this.btnCancel.TabIndex = 3;
            this.btnCancel.Text = "取消";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnReset
            // 
            this.btnReset.Location = new System.Drawing.Point(440, 430);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(90, 30);
            this.btnReset.TabIndex = 4;
            this.btnReset.Text = "重置";
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // PreprocessingForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 24F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(754, 481);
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
            this.groupBoxConfig.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numScaleFactor)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxPreview)).EndInit();
            this.ResumeLayout(false);

        }
    }
}