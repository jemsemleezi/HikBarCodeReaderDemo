using System;

namespace HikBarCodeReaderDemo
{
    /// <summary>
    /// 日志记录接口
    /// </summary>
    public interface ILogger
    {
        void LogInfo(string message);
        void LogSuccess(string message);
        void LogWarning(string message);
        void LogError(string message);
    }
}