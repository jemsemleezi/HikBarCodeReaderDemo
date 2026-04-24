using System;
using System.Drawing;
using System.Windows.Forms;

namespace HikBarCodeReaderDemo
{
    /// <summary>
    /// 日志记录帮助类，将日志输出到RichTextBox并支持颜色
    /// </summary>
    public class LogHelper : ILogger
    {
        private readonly RichTextBox _logRichTextBox;
        private readonly object _lockObject = new object();

        public LogHelper(RichTextBox logRichTextBox)
        {
            _logRichTextBox = logRichTextBox;
            // 设置RichTextBox为只读，并启用自动滚动
            _logRichTextBox.ReadOnly = true;
            _logRichTextBox.HideSelection = false;
        }

        public void LogInfo(string message)
        {
            AppendLog($"[INFO] {DateTime.Now:HH:mm:ss.fff} - {message}", Color.LightGray);
        }

        public void LogSuccess(string message)
        {
            AppendLog($"[SUCCESS] {DateTime.Now:HH:mm:ss.fff} - {message}", Color.LimeGreen);
        }

        public void LogWarning(string message)
        {
            AppendLog($"[WARNING] {DateTime.Now:HH:mm:ss.fff} - {message}", Color.Orange);
        }

        public void LogError(string message)
        {
            AppendLog($"[ERROR] {DateTime.Now:HH:mm:ss.fff} - {message}", Color.Red);
        }

        private void AppendLog(string text, Color color)
        {
            if (_logRichTextBox.InvokeRequired)
            {
                _logRichTextBox.Invoke(new Action(() => AppendLog(text, color)));
                return;
            }

            lock (_lockObject)
            {
                _logRichTextBox.SelectionStart = _logRichTextBox.TextLength;
                _logRichTextBox.SelectionLength = 0;
                _logRichTextBox.SelectionColor = color;
                _logRichTextBox.AppendText(text + Environment.NewLine);
                _logRichTextBox.ScrollToCaret();
            }
        }
    }
}