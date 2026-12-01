using System.Reflection;

namespace HikBarCodeReaderDemo
{
    /// <summary>
    /// 应用程序信息。版本号唯一来源为 Properties\AssemblyInfo.cs 中的 AssemblyVersion。
    /// 版本号格式：大版本.功能版本.修复版本（AssemblyVersion 第四段固定为 0，不参与显示）。
    /// </summary>
    public static class AppInfo
    {
        /// <summary>
        /// 显示用版本号，例如 1.0.1
        /// </summary>
        public static readonly string Version = GetVersion();

        /// <summary>
        /// 主窗体标题栏文本
        /// </summary>
        public static string WindowTitle => $"海康条码识别Demo v{Version}";

        private static string GetVersion()
        {
            System.Version v = Assembly.GetExecutingAssembly().GetName().Version;
            return $"{v.Major}.{v.Minor}.{v.Build}";
        }
    }
}
