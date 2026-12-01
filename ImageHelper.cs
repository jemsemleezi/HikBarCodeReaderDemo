using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Reflection;
using System.Runtime.InteropServices;
using VisionDesigner;

namespace HikBarCodeReaderDemo
{
    public static class ImageHelper
    {
        /// <summary>
        /// 安全克隆CMvdImage。
        /// SDK 4.2.1.4 的 Clone() 在源图带私有缓冲区（m_pPvtBufferInfo.bData 非空）时会抛
        /// ArgumentNullException("dst")（目标私有缓冲区未分配即调用 Buffer.BlockCopy）。
        /// 克隆前先清空源图的私有缓冲区，规避该SDK缺陷。
        /// </summary>
        public static CMvdImage SafeClone(CMvdImage source)
        {
            if (source == null) throw new ArgumentNullException(nameof(source));
            ClearPrivateBuffer(source);
            return source.Clone();
        }

        /// <summary>
        /// 反射清空图像的私有缓冲区。私有缓冲区仅SDK内部使用且应用不依赖，清空后不影响图像像素数据。
        /// </summary>
        private static void ClearPrivateBuffer(CMvdImage image)
        {
            try
            {
                const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;
                var pvtField = typeof(CMvdImage).GetField("m_pPvtBufferInfo", flags);
                if (pvtField == null) return;
                var buffer = pvtField.GetValue(image);
                if (buffer == null) return;
                Type t = buffer.GetType();
                t.GetField("bData", flags)?.SetValue(buffer, null);
                t.GetField("nLen", flags)?.SetValue(buffer, 0u);
                t.GetField("nSize", flags)?.SetValue(buffer, 0u);
            }
            catch
            {
                // 反射失败时无法清理，按原样克隆
            }
        }

        /// <summary>
        /// 将 Bitmap 转换为 CMvdImage（RGB24格式）
        /// </summary>
        public static CMvdImage ConvertBitmapToCMvdImage(Bitmap bitmap)
        {
            Bitmap srcBitmap = bitmap;
            if (srcBitmap.PixelFormat != PixelFormat.Format24bppRgb)
            {
                var converted = new Bitmap(srcBitmap.Width, srcBitmap.Height, PixelFormat.Format24bppRgb);
                using (var g = Graphics.FromImage(converted))
                {
                    g.DrawImage(srcBitmap, 0, 0, srcBitmap.Width, srcBitmap.Height);
                }
                srcBitmap = converted;
            }
            else
            {
                srcBitmap = (Bitmap)bitmap.Clone();
            }

            BitmapData bmpData = null;
            try
            {
                bmpData = srcBitmap.LockBits(new Rectangle(0, 0, srcBitmap.Width, srcBitmap.Height),
                    ImageLockMode.ReadOnly, srcBitmap.PixelFormat);

                int stride = bmpData.Stride;
                int width = srcBitmap.Width;
                int height = srcBitmap.Height;
                int pixelSize = 3;
                int actualDataSize = width * height * pixelSize;
                byte[] pixelData = new byte[actualDataSize];
                byte[] rawData = new byte[stride * height];
                Marshal.Copy(bmpData.Scan0, rawData, 0, rawData.Length);

                int rawIndex = 0;
                int dataIndex = 0;
                for (int y = 0; y < height; y++)
                {
                    for (int x = 0; x < width; x++)
                    {
                        // BGR -> RGB
                        pixelData[dataIndex++] = rawData[rawIndex + 2]; // R
                        pixelData[dataIndex++] = rawData[rawIndex + 1]; // G
                        pixelData[dataIndex++] = rawData[rawIndex];     // B
                        rawIndex += 3;
                    }
                    rawIndex += stride - width * pixelSize;
                }

                var image = new CMvdImage();
                var info = new MVD_IMAGE_DATA_INFO();
                info.stDataChannel[0].nRowStep = (uint)(width * pixelSize);
                info.stDataChannel[0].nLen = (uint)actualDataSize;
                info.stDataChannel[0].nSize = (uint)actualDataSize;
                info.stDataChannel[0].arrDataBytes = pixelData;

                image.InitImage((uint)width, (uint)height, MVD_PIXEL_FORMAT.MVD_PIXEL_RGB_RGB24_C3, info);
                return image;
            }
            finally
            {
                if (bmpData != null)
                    srcBitmap.UnlockBits(bmpData);
                srcBitmap.Dispose();
            }
        }

        /// <summary>
        /// 将 CMvdImage 转换为 Bitmap（用于显示）
        /// </summary>
        public static Bitmap ConvertCMvdImageToBitmap(CMvdImage image)
        {
            uint width = image.Width;
            uint height = image.Height;
            MVD_PIXEL_FORMAT format = image.PixelFormat;

            MVD_IMAGE_DATA_INFO dataInfo = image.GetImageData();
            byte[] pixelData = dataInfo.stDataChannel[0].arrDataBytes;
            uint rowStep = dataInfo.stDataChannel[0].nRowStep;

            if (pixelData == null || pixelData.Length == 0)
                throw new InvalidOperationException("无法获取图像数据");

            Bitmap bitmap = new Bitmap((int)width, (int)height, PixelFormat.Format24bppRgb);
            BitmapData bmpData = bitmap.LockBits(new Rectangle(0, 0, bitmap.Width, bitmap.Height),
                ImageLockMode.WriteOnly, bitmap.PixelFormat);

            try
            {
                int bmpStride = bmpData.Stride;
                // int pixelSize = 3;

                if (format == MVD_PIXEL_FORMAT.MVD_PIXEL_RGB_RGB24_C3)
                {
                    for (int y = 0; y < height; y++)
                    {
                        IntPtr dstRow = bmpData.Scan0 + y * bmpStride;
                        int srcRowStart = y * (int)rowStep;
                        for (int x = 0; x < width; x++)
                        {
                            int srcPos = srcRowStart + x * 3;
                            byte r = pixelData[srcPos];
                            byte g = pixelData[srcPos + 1];
                            byte b = pixelData[srcPos + 2];
                            Marshal.WriteByte(dstRow, x * 3, b);     // B
                            Marshal.WriteByte(dstRow, x * 3 + 1, g); // G
                            Marshal.WriteByte(dstRow, x * 3 + 2, r); // R
                        }
                    }
                }
                else if (format == MVD_PIXEL_FORMAT.MVD_PIXEL_MONO_08)
                {
                    for (int y = 0; y < height; y++)
                    {
                        IntPtr dstRow = bmpData.Scan0 + y * bmpStride;
                        int srcRowStart = y * (int)rowStep;
                        for (int x = 0; x < width; x++)
                        {
                            byte gray = pixelData[srcRowStart + x];
                            Marshal.WriteByte(dstRow, x * 3, gray);     // B
                            Marshal.WriteByte(dstRow, x * 3 + 1, gray); // G
                            Marshal.WriteByte(dstRow, x * 3 + 2, gray); // R
                        }
                    }
                }
                else
                {
                    throw new NotSupportedException($"不支持的像素格式: {format}");
                }
            }
            finally
            {
                bitmap.UnlockBits(bmpData);
            }

            return bitmap;
        }
    }
}