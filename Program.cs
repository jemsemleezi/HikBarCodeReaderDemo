using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Windows.Forms;
using VisionDesigner;
using VisionDesigner.Code2DReader;

namespace HikBarCodeReaderDemo
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            try
            {
                // 全局异常处理
                Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
                Application.ThreadException += Application_ThreadException;
                AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;

                // 启动时检测加密狗
                if (!CheckDongleStatus())
                {
                    MessageBox.Show("加密狗初始化失败，请检查加密狗是否正确安装。\n错误码：0x80100015",
                        "初始化失败", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return; // 退出程序
                }

                Application.Run(new MainForm());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"应用程序启动失败: {ex.Message}\n\n{ex.StackTrace}",
                    "严重错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        static bool CheckDongleStatus()
        {
            try
            {
                // 创建一个最小的测试图像（1x1 单色）并保存为临时文件
                string tempImagePath = CreateTempTestImage();

                try
                {
                    // 使用测试图像初始化二维码识别工具
                        var testImage = new CMvdImage();
                        try
                        {
                            testImage.InitImage(tempImagePath);

                            var testTool = new C2DCodeReaderTool(false);
                            try
                            {
                                testTool.InputImage = testImage;

                                // 尝试运行，如果加密狗无效会抛出异常
                                testTool.Run();

                                // 如果没有异常，说明加密狗正常
                                return true;
                            }
                            finally
                            {
                                ImagePreprocessor.SafeDispose(testTool);
                            }
                        }
                        finally
                        {
                            ImagePreprocessor.SafeDispose(testImage);
                        }
                }
                finally
                {
                    // 清理临时文件
                    if (File.Exists(tempImagePath))
                    {
                        File.Delete(tempImagePath);
                    }
                }
            }
            catch (MvdException ex)
            {
                // 检查是否为加密狗错误（比较枚举值）
                if ((uint)ex.ErrorCode == 0x80100015)
                {
                    return false; // 加密狗初始化失败
                }

                // 其他MVD异常，可能是其他问题，但至少加密狗是有效的
                return true;
            }
            catch (Exception)
            {
                // 其他异常，暂时认为加密狗正常
                return true;
            }
        }

        static string CreateTempTestImage()
        {
            // 创建一个1x1像素的黑色BMP图像作为测试
            string tempFile = Path.GetTempFileName() + ".bmp";

            using (Bitmap bmp = new Bitmap(1, 1, PixelFormat.Format24bppRgb))
            {
                // 设置像素为黑色
                bmp.SetPixel(0, 0, Color.Black);
                bmp.Save(tempFile, ImageFormat.Bmp);
            }

            return tempFile;
        }

        static void Application_ThreadException(object sender, System.Threading.ThreadExceptionEventArgs e)
        {
            MessageBox.Show($"未处理的线程异常: {e.Exception.Message}", "错误",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        static void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            Exception ex = e.ExceptionObject as Exception;
            MessageBox.Show($"未处理的应用程序异常: {ex?.Message}", "严重错误",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}