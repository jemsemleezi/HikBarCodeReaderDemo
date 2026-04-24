using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HikBarCodeReaderDemo
{
    /// <summary>
    /// 图像预处理配置
    /// </summary>
    public class PreprocessingConfig
    {
        public bool EnableColorConvert { get; set; } = false;
        public int ColorModel { get; set; } = 1; // 1:通用灰度,2:R通道,3:G通道,4:B通道

        public bool EnableScale { get; set; } = false;
        public float ScaleFactor { get; set; } = 1.0f;

        public bool EnableInvert { get; set; } = false;      // 反色
        public bool EnableBinary { get; set; } = false;      // 二值化(OTSU)

        public PreprocessingConfig Clone()
        {
            return new PreprocessingConfig
            {
                EnableColorConvert = this.EnableColorConvert,
                ColorModel = this.ColorModel,
                EnableScale = this.EnableScale,
                ScaleFactor = this.ScaleFactor,
                EnableInvert = this.EnableInvert,
                EnableBinary = this.EnableBinary
            };
        }
    }
}
