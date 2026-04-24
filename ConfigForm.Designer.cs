namespace HikBarCodeReaderDemo
{
    partial class ConfigForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblWaitTimeOut;
        private System.Windows.Forms.NumericUpDown numWaitTimeOut;
        private System.Windows.Forms.CheckBox cbPerfMode;
        private System.Windows.Forms.CheckBox cbDM;
        private System.Windows.Forms.CheckBox cbQR;
        private System.Windows.Forms.CheckBox cbCode128;
        private System.Windows.Forms.CheckBox cbCode39;
        private System.Windows.Forms.CheckBox cbCode93;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Label lblWaitTimeOutDesc;
        private System.Windows.Forms.Label lblPerfModeDesc;
        private System.Windows.Forms.LinkLabel lnkHelp;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblWaitTimeOut = new System.Windows.Forms.Label();
            this.numWaitTimeOut = new System.Windows.Forms.NumericUpDown();
            this.cbPerfMode = new System.Windows.Forms.CheckBox();
            this.cbDM = new System.Windows.Forms.CheckBox();
            this.cbQR = new System.Windows.Forms.CheckBox();
            this.cbCode128 = new System.Windows.Forms.CheckBox();
            this.cbCode39 = new System.Windows.Forms.CheckBox();
            this.cbCode93 = new System.Windows.Forms.CheckBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.lblWaitTimeOutDesc = new System.Windows.Forms.Label();
            this.lblPerfModeDesc = new System.Windows.Forms.Label();
            this.lnkHelp = new System.Windows.Forms.LinkLabel();
            ((System.ComponentModel.ISupportInitialize)(this.numWaitTimeOut)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(204)))));
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTitle.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.lblTitle.Size = new System.Drawing.Size(661, 40);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "CNNCodeReader 参数配置";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblWaitTimeOut
            // 
            this.lblWaitTimeOut.AutoSize = true;
            this.lblWaitTimeOut.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblWaitTimeOut.ForeColor = System.Drawing.Color.White;
            this.lblWaitTimeOut.Location = new System.Drawing.Point(20, 60);
            this.lblWaitTimeOut.Name = "lblWaitTimeOut";
            this.lblWaitTimeOut.Size = new System.Drawing.Size(130, 25);
            this.lblWaitTimeOut.TabIndex = 1;
            this.lblWaitTimeOut.Text = "超时时间(ms):";
            // 
            // numWaitTimeOut
            // 
            this.numWaitTimeOut.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.numWaitTimeOut.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.numWaitTimeOut.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.numWaitTimeOut.ForeColor = System.Drawing.Color.White;
            this.numWaitTimeOut.Location = new System.Drawing.Point(153, 58);
            this.numWaitTimeOut.Maximum = new decimal(new int[] {
            5000,
            0,
            0,
            0});
            this.numWaitTimeOut.Name = "numWaitTimeOut";
            this.numWaitTimeOut.Size = new System.Drawing.Size(120, 31);
            this.numWaitTimeOut.TabIndex = 2;
            this.numWaitTimeOut.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.numWaitTimeOut.ValueChanged += new System.EventHandler(this.ControlValueChanged);
            // 
            // cbPerfMode
            // 
            this.cbPerfMode.AutoSize = true;
            this.cbPerfMode.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.cbPerfMode.ForeColor = System.Drawing.Color.White;
            this.cbPerfMode.Location = new System.Drawing.Point(20, 100);
            this.cbPerfMode.Name = "cbPerfMode";
            this.cbPerfMode.Size = new System.Drawing.Size(128, 29);
            this.cbPerfMode.TabIndex = 3;
            this.cbPerfMode.Text = "高性能模式";
            this.cbPerfMode.UseVisualStyleBackColor = true;
            this.cbPerfMode.CheckedChanged += new System.EventHandler(this.ControlValueChanged);
            // 
            // cbDM
            // 
            this.cbDM.AutoSize = true;
            this.cbDM.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.cbDM.ForeColor = System.Drawing.Color.White;
            this.cbDM.Location = new System.Drawing.Point(20, 140);
            this.cbDM.Name = "cbDM";
            this.cbDM.Size = new System.Drawing.Size(125, 29);
            this.cbDM.TabIndex = 4;
            this.cbDM.Text = "DM码识别";
            this.cbDM.UseVisualStyleBackColor = true;
            this.cbDM.CheckedChanged += new System.EventHandler(this.ControlValueChanged);
            // 
            // cbQR
            // 
            this.cbQR.AutoSize = true;
            this.cbQR.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.cbQR.ForeColor = System.Drawing.Color.White;
            this.cbQR.Location = new System.Drawing.Point(20, 180);
            this.cbQR.Name = "cbQR";
            this.cbQR.Size = new System.Drawing.Size(120, 29);
            this.cbQR.TabIndex = 5;
            this.cbQR.Text = "QR码识别";
            this.cbQR.UseVisualStyleBackColor = true;
            this.cbQR.CheckedChanged += new System.EventHandler(this.ControlValueChanged);
            // 
            // cbCode128
            // 
            this.cbCode128.AutoSize = true;
            this.cbCode128.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.cbCode128.ForeColor = System.Drawing.Color.White;
            this.cbCode128.Location = new System.Drawing.Point(20, 220);
            this.cbCode128.Name = "cbCode128";
            this.cbCode128.Size = new System.Drawing.Size(171, 29);
            this.cbCode128.TabIndex = 5;
            this.cbCode128.Text = "Code128码识别";
            this.cbCode128.UseVisualStyleBackColor = true;
            this.cbCode128.CheckedChanged += new System.EventHandler(this.ControlValueChanged);
            // 
            // cbCode39
            // 
            this.cbCode39.AutoSize = true;
            this.cbCode39.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.cbCode39.ForeColor = System.Drawing.Color.White;
            this.cbCode39.Location = new System.Drawing.Point(20, 260);
            this.cbCode39.Name = "cbCode39";
            this.cbCode39.Size = new System.Drawing.Size(160, 29);
            this.cbCode39.TabIndex = 5;
            this.cbCode39.Text = "Code39码识别";
            this.cbCode39.UseVisualStyleBackColor = true;
            this.cbCode39.CheckedChanged += new System.EventHandler(this.ControlValueChanged);
            // 
            // cbCode93
            // 
            this.cbCode93.AutoSize = true;
            this.cbCode93.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.cbCode93.ForeColor = System.Drawing.Color.White;
            this.cbCode93.Location = new System.Drawing.Point(20, 300);
            this.cbCode93.Name = "cbCode93";
            this.cbCode93.Size = new System.Drawing.Size(160, 29);
            this.cbCode93.TabIndex = 5;
            this.cbCode93.Text = "Code93码识别";
            this.cbCode93.UseVisualStyleBackColor = true;
            this.cbCode93.CheckedChanged += new System.EventHandler(this.ControlValueChanged);
            // 
            // btnSave
            // 
            this.btnSave.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(204)))));
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(461, 452);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(90, 30);
            this.btnSave.TabIndex = 6;
            this.btnSave.Text = "保存";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.Location = new System.Drawing.Point(561, 452);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(90, 30);
            this.btnCancel.TabIndex = 7;
            this.btnCancel.Text = "取消";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnReset
            // 
            this.btnReset.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnReset.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnReset.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReset.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnReset.ForeColor = System.Drawing.Color.White;
            this.btnReset.Location = new System.Drawing.Point(20, 452);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(90, 30);
            this.btnReset.TabIndex = 8;
            this.btnReset.Text = "恢复默认";
            this.btnReset.UseVisualStyleBackColor = false;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);
            // 
            // lblWaitTimeOutDesc
            // 
            this.lblWaitTimeOutDesc.AutoSize = true;
            this.lblWaitTimeOutDesc.Font = new System.Drawing.Font("微软雅黑", 8F);
            this.lblWaitTimeOutDesc.ForeColor = System.Drawing.Color.Silver;
            this.lblWaitTimeOutDesc.Location = new System.Drawing.Point(279, 68);
            this.lblWaitTimeOutDesc.Name = "lblWaitTimeOutDesc";
            this.lblWaitTimeOutDesc.Size = new System.Drawing.Size(197, 21);
            this.lblWaitTimeOutDesc.TabIndex = 9;
            this.lblWaitTimeOutDesc.Text = "超时退出时间 [0,5000] ms";
            // 
            // lblPerfModeDesc
            // 
            this.lblPerfModeDesc.AutoSize = true;
            this.lblPerfModeDesc.Font = new System.Drawing.Font("微软雅黑", 8F);
            this.lblPerfModeDesc.ForeColor = System.Drawing.Color.Silver;
            this.lblPerfModeDesc.Location = new System.Drawing.Point(154, 103);
            this.lblPerfModeDesc.Name = "lblPerfModeDesc";
            this.lblPerfModeDesc.Size = new System.Drawing.Size(235, 21);
            this.lblPerfModeDesc.TabIndex = 10;
            this.lblPerfModeDesc.Text = "高性能模式，可能增加CPU使用";
            // 
            // lnkHelp
            // 
            this.lnkHelp.AutoSize = true;
            this.lnkHelp.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lnkHelp.LinkColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(122)))), ((int)(((byte)(204)))));
            this.lnkHelp.Location = new System.Drawing.Point(21, 422);
            this.lnkHelp.Name = "lnkHelp";
            this.lnkHelp.Size = new System.Drawing.Size(166, 24);
            this.lnkHelp.TabIndex = 15;
            this.lnkHelp.TabStop = true;
            this.lnkHelp.Text = "查看参数详细说明...";
            this.lnkHelp.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.lnkHelp_LinkClicked);
            // 
            // ConfigForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 24F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(48)))));
            this.ClientSize = new System.Drawing.Size(661, 492);
            this.Controls.Add(this.lnkHelp);
            this.Controls.Add(this.lblPerfModeDesc);
            this.Controls.Add(this.lblWaitTimeOutDesc);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.cbQR);
            this.Controls.Add(this.cbDM);
            this.Controls.Add(this.cbCode128);
            this.Controls.Add(this.cbCode39);
            this.Controls.Add(this.cbCode93);
            this.Controls.Add(this.cbPerfMode);
            this.Controls.Add(this.numWaitTimeOut);
            this.Controls.Add(this.lblWaitTimeOut);
            this.Controls.Add(this.lblTitle);
            this.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.ForeColor = System.Drawing.Color.White;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ConfigForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "CNNCodeReader 参数配置";
            ((System.ComponentModel.ISupportInitialize)(this.numWaitTimeOut)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}