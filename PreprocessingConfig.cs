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
        public int ColorModel { get; set; } = 1; // 1-4:灰度/R/G/B, 5-7:HSV(H/S/V), 8-10:YUV(Y/U/V)

        public bool EnableScale { get; set; } = false;
        public float ScaleFactor { get; set; } = 1.0f;

        public bool EnableInvert { get; set; } = false;
        public bool EnableBinary { get; set; } = false;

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
