using System;
using System.Windows.Forms;

namespace HikBarCodeReaderDemo
{
    public partial class ConfigForm : Form
    {
        private readonly CNNCodeReaderConfig _currentConfig; // 当前编辑的配置（克隆）
        private readonly ILogger _logger;

        public ConfigForm(CNNCodeReaderConfig config, ILogger logger)
        {
            InitializeComponent();
            _logger = logger;
            _currentConfig = config.Clone(); // 克隆一份，避免直接修改原配置

            LoadConfiguration();
        }

        /// <summary>
        /// 从配置对象加载到界面控件
        /// </summary>
        private void LoadConfiguration()
        {
            numWaitTimeOut.Value = _currentConfig.WaitTimeOut;
            cbPerfMode.Checked = _currentConfig.PerfMode == 1;
            cbDM.Checked = _currentConfig.DM == 1;
            cbQR.Checked = _currentConfig.QR == 1;
            cbCode128.Checked = _currentConfig.Code128Flag == 1;
            cbCode39.Checked = _currentConfig.Code39Flag == 1;
            cbCode93.Checked = _currentConfig.Code93Flag == 1;

            UpdateDescriptions();
        }

        private void UpdateDescriptions()
        {
            lblWaitTimeOutDesc.Text = $"超时退出时间 [{numWaitTimeOut.Minimum}, {numWaitTimeOut.Maximum}] ms";
            lblPerfModeDesc.Text = "高性能模式，可能增加CPU使用率";
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                // 从界面更新配置对象
                _currentConfig.WaitTimeOut = (int)numWaitTimeOut.Value;
                _currentConfig.PerfMode = cbPerfMode.Checked ? 1 : 0;
                _currentConfig.DM = cbDM.Checked ? 1 : 0;
                _currentConfig.QR = cbQR.Checked ? 1 : 0;
                _currentConfig.Code128Flag = cbCode128.Checked ? 1 : 0;
                _currentConfig.Code39Flag = cbCode39.Checked ? 1 : 0;
                _currentConfig.Code93Flag = cbCode93.Checked ? 1 : 0;

                // 保存到全局配置
                ConfigManager.UpdateConfig(config => config.CNNConfig = _currentConfig);

                _logger.LogSuccess("配置已保存");

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                _logger.LogError($"保存配置失败: {ex.Message}");
                MessageBox.Show($"保存配置失败: {ex.Message}", "错误",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("确定要恢复默认配置吗？", "确认",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                // 从默认配置加载值，避免硬编码
                var defaultConfig = AppConfig.Default().CNNConfig;
                _currentConfig.WaitTimeOut = defaultConfig.WaitTimeOut;
                _currentConfig.PerfMode = defaultConfig.PerfMode;
                _currentConfig.DM = defaultConfig.DM;
                _currentConfig.QR = defaultConfig.QR;
                _currentConfig.Code128Flag = defaultConfig.Code128Flag;
                _currentConfig.Code39Flag = defaultConfig.Code39Flag;
                _currentConfig.Code93Flag = defaultConfig.Code93Flag;

                LoadConfiguration(); // 刷新界面
                _logger.LogInfo("配置已重置为默认值");
            }
        }

        private void ControlValueChanged(object sender, EventArgs e)
        {
            UpdateDescriptions();
        }

        private void lnkHelp_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            string helpText = @"CNNCodeReader 运行参数说明：

WaitTimeOut (超时退出时间):
  取值范围: [0, 5000] ms
  默认值: 5000
  说明: 识别超时时间，0表示不超时

PerfMode (高性能模式):
  取值范围: [0, 1]
  默认值: 0
  说明: 0-普通模式，1-高性能模式

DM (Data Matrix码识别):
  取值范围: [0, 1]
  默认值: 1
  说明: 0-禁用，1-启用DM码识别

QR (QR码识别):
  取值范围: [0, 1]
  默认值: 1
  说明: 0-禁用，1-启用QR码识别

Code128 (Code128码识别):
  取值范围: [0, 1]
  默认值: 1
  说明: 0-禁用，1-启用Code128码识别

Code39 (Code39码识别):
  取值范围: [0, 1]
  默认值: 1
  说明: 0-禁用，1-启用Code39码识别

Code93 (Code93码识别):
  取值范围: [0, 1]
  默认值: 1
  说明: 0-禁用，1-启用Code93码识别

提示：
- 同时启用多种条码会降低识别速度
- 高性能模式会增加CPU使用率
- 超时时间应根据实际需求设置";

            MessageBox.Show(helpText, "参数说明",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}