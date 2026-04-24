using System;
using System.Xml.Serialization;

namespace HikBarCodeReaderDemo
{
    /// <summary>
    /// CNN条码识别器的运行参数配置
    /// </summary>
    [Serializable]
    public class CNNCodeReaderConfig
    {
        // 字段定义（私有）
        private int _waitTimeOut = 5000;
        private int _perfMode = 0;
        private int _dm = 1;
        private int _qr = 1;
        private int _code128 = 1;
        private int _code39 = 1;
        private int _code93 = 1;

        /// <summary>
        /// 超时退出时间 [0,5000] ms，默认5000
        /// </summary>
        public int WaitTimeOut
        {
            get => _waitTimeOut;
            set => _waitTimeOut = Math.Max(0, Math.Min(5000, value));
        }

        /// <summary>
        /// 高性能模式 [0,1]，0-普通模式，1-高性能模式（可能增加CPU使用率）
        /// </summary>
        public int PerfMode
        {
            get => _perfMode;
            set => _perfMode = Math.Max(0, Math.Min(1, value));
        }

        /// <summary>
        /// 启用DM码识别 [0,1]，默认1
        /// </summary>
        public int DM
        {
            get => _dm;
            set => _dm = Math.Max(0, Math.Min(1, value));
        }

        /// <summary>
        /// 启用QR码识别 [0,1]，默认1
        /// </summary>
        public int QR
        {
            get => _qr;
            set => _qr = Math.Max(0, Math.Min(1, value));
        }

        /// <summary>
        /// 启用Code128码识别 [0,1]，默认1
        /// </summary>
        public int Code128Flag
        {
            get => _code128;
            set => _code128 = Math.Max(0, Math.Min(1, value));
        }

        /// <summary>
        /// 启用Code39码识别 [0,1]，默认1
        /// </summary>
        public int Code39Flag
        {
            get => _code39;
            set => _code39 = Math.Max(0, Math.Min(1, value));
        }

        /// <summary>
        /// 启用Code93码识别 [0,1]，默认1
        /// </summary>
        public int Code93Flag
        {
            get => _code93;
            set => _code93 = Math.Max(0, Math.Min(1, value));
        }

        /// <summary>
        /// 创建当前配置的深拷贝副本
        /// </summary>
        public CNNCodeReaderConfig Clone()
        {
            return new CNNCodeReaderConfig
            {
                WaitTimeOut = this.WaitTimeOut,
                PerfMode = this.PerfMode,
                DM = this.DM,
                QR = this.QR,
                Code128Flag = this.Code128Flag,
                Code39Flag = this.Code39Flag,
                Code93Flag = this.Code93Flag
            };
        }
    }

    /// <summary>
    /// 应用程序全局配置，包含CNN配置和其他通用设置
    /// </summary>
    [Serializable]
    public class AppConfig
    {
        /// <summary>
        /// CNN条码识别器配置
        /// </summary>
        public CNNCodeReaderConfig CNNConfig { get; set; } = new CNNCodeReaderConfig();

        /// <summary>
        /// 是否使用CNN识别器（true）或C2D识别器（false），默认true
        /// </summary>
        public bool UseCNNCodeReader { get; set; } = true;

        /// <summary>
        /// 是否自动保存日志
        /// </summary>
        public bool AutoSaveLog { get; set; } = false;

        /// <summary>
        /// 上次打开的图片路径
        /// </summary>
        public string LastImagePath { get; set; } = "";

        /// <summary>
        /// 上次窗口宽度
        /// </summary>
        public int LastWindowWidth { get; set; } = 1045;

        /// <summary>
        /// 上次窗口高度
        /// </summary>
        public int LastWindowHeight { get; set; } = 600;

        /// <summary>
        /// 日志保存路径（如果AutoSaveLog为true）
        /// </summary>
        public string LogPath { get; set; } = "";

        /// <summary>
        /// 获取默认配置实例
        /// </summary>
        public static AppConfig Default()
        {
            return new AppConfig();
        }
    }
}