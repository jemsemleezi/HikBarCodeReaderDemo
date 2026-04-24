using System;
using System.IO;
using System.Windows.Forms;
using System.Xml.Serialization;

namespace HikBarCodeReaderDemo
{
    /// <summary>
    /// 应用程序配置管理类（静态，线程安全）
    /// </summary>
    public static class ConfigManager
    {
        private static readonly string ConfigFilePath =
            Path.Combine(Application.StartupPath, "HikBarCodeReaderConfig.xml");

        private static AppConfig _currentConfig = null;
        private static readonly object _lock = new object();

        /// <summary>
        /// 获取当前配置（延迟加载）
        /// </summary>
        public static AppConfig CurrentConfig
        {
            get
            {
                if (_currentConfig == null)
                {
                    LoadConfig();
                }
                return _currentConfig;
            }
        }

        /// <summary>
        /// 从文件加载配置，若文件不存在则创建默认配置并保存
        /// </summary>
        public static void LoadConfig()
        {
            lock (_lock)
            {
                try
                {
                    if (File.Exists(ConfigFilePath))
                    {
                        XmlSerializer serializer = new XmlSerializer(typeof(AppConfig));
                        using (FileStream fs = new FileStream(ConfigFilePath, FileMode.Open))
                        {
                            _currentConfig = (AppConfig)serializer.Deserialize(fs);
                        }
                    }
                    else
                    {
                        _currentConfig = AppConfig.Default();
                        SaveConfig(); // 保存默认配置到文件
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"加载配置文件失败: {ex.Message}\n将使用默认配置。",
                        "配置错误", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    _currentConfig = AppConfig.Default();
                }
            }
        }

        /// <summary>
        /// 保存当前配置到文件
        /// </summary>
        public static void SaveConfig()
        {
            lock (_lock)
            {
                try
                {
                    XmlSerializer serializer = new XmlSerializer(typeof(AppConfig));
                    using (FileStream fs = new FileStream(ConfigFilePath, FileMode.Create))
                    {
                        serializer.Serialize(fs, _currentConfig);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"保存配置文件失败: {ex.Message}",
                        "保存错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        /// <summary>
        /// 使用委托更新配置，并自动保存
        /// </summary>
        public static void UpdateConfig(Action<AppConfig> updateAction)
        {
            lock (_lock)
            {
                updateAction?.Invoke(_currentConfig);
                SaveConfig();
            }
        }

        /// <summary>
        /// 重置为默认配置并保存
        /// </summary>
        public static void ResetToDefault()
        {
            lock (_lock)
            {
                _currentConfig = AppConfig.Default();
                SaveConfig();
            }
        }

        /// <summary>
        /// 获取当前配置的文本描述
        /// </summary>
        public static string GetConfigInfo()
        {
            var config = CurrentConfig.CNNConfig;
            var appConfig = CurrentConfig;
            if (appConfig.UseCNNCodeReader == true)
                return $"应用程序配置:\n" +
                   $"  当前算法: CNNCodeReader\n" +
                   $"  CNNCodeReader配置:\n" +
                   $"  超时时间: {config.WaitTimeOut} ms\n" +
                   $"  高性能模式: {(config.PerfMode == 1 ? "启用" : "禁用")}\n" +
                   $"  DM码识别: {(config.DM == 1 ? "启用" : "禁用")}\n" +
                   $"  QR码识别: {(config.QR == 1 ? "启用" : "禁用")}\n" +
                   $"  Code128码识别: {(config.Code128Flag == 1 ? "启用" : "禁用")}\n" +
                   $"  Code39码识别: {(config.Code39Flag == 1 ? "启用" : "禁用")}\n" +
                   $"  Code93码识别: {(config.Code93Flag == 1 ? "启用" : "禁用")}";
            else return $"应用程序配置:\n" +
                   $"  当前算法: C1DCodeReader\\C2DCodeReader";
        }
    }
}