using System;

namespace HikBarCodeReaderDemo
{
    public class PreprocessingConfig
    {
        public bool EnableColorConvert { get; set; } = false;
        public int ColorModel { get; set; } = 1;

        public bool EnableScale { get; set; } = false;
        public float ScaleFactor { get; set; } = 1.0f;

        public bool EnableGamma { get; set; } = false;
        public double GammaValue { get; set; } = 1.0;

        public bool EnableContrast { get; set; } = false;
        public int Contrast { get; set; } = 0;

        public bool EnableBrightness { get; set; } = false;
        public int Brightness { get; set; } = 0;

        public bool EnableFilter { get; set; } = false;
        public int FilterType { get; set; } = 0;       // 0=均值 1=高斯 2=中值 3=边缘
        public int FilterKernelSize { get; set; } = 3;
        public int EdgeHighThreshold { get; set; } = 100;
        public int EdgeLowThreshold { get; set; } = 50;

        public bool EnableSharpen { get; set; } = false;
        public int SharpenFactor { get; set; } = 100;
        public int SharpenKernelSize { get; set; } = 3;

        public bool EnableMorphology { get; set; } = false;
        public int MorphType { get; set; } = 0;
        public int MorphKernelSize { get; set; } = 3;
        public int MorphIterations { get; set; } = 1;

        public bool EnableInvert { get; set; } = false;

        public bool EnableBinary { get; set; } = false;
        public int BinaryType { get; set; } = 3;       // 0=HardThreshold 1=Mean 2=Gaussian 3=OTSU 4=Kitter 5=LineScan
        public int BinaryLowThreshold { get; set; } = 128;
        public int BinaryHighThreshold { get; set; } = 255;
        public int BinaryKernelSize { get; set; } = 3;
        public int BinaryThresholdOffset { get; set; } = 0;
        public int BinaryGaussKernelSize { get; set; } = 3;
        public decimal BinaryGaussSigma { get; set; } = 1.0m;
        public int BinaryLineScanMode { get; set; } = 2; // 0=Horizontal 1=Vertical 2=Both
        public int BinaryScanLength { get; set; } = 3;
        public int BinaryScanSegmentType { get; set; } = 0; // 0=SegmentBright 1=SegmentDark

        public PreprocessingConfig Clone()
        {
            return new PreprocessingConfig
            {
                EnableColorConvert = this.EnableColorConvert,
                ColorModel = this.ColorModel,
                EnableScale = this.EnableScale,
                ScaleFactor = this.ScaleFactor,
                EnableGamma = this.EnableGamma,
                GammaValue = this.GammaValue,
                EnableContrast = this.EnableContrast,
                Contrast = this.Contrast,
                EnableBrightness = this.EnableBrightness,
                Brightness = this.Brightness,
                EnableFilter = this.EnableFilter,
                FilterType = this.FilterType,
                FilterKernelSize = this.FilterKernelSize,
                EdgeHighThreshold = this.EdgeHighThreshold,
                EdgeLowThreshold = this.EdgeLowThreshold,
                EnableSharpen = this.EnableSharpen,
                SharpenFactor = this.SharpenFactor,
                SharpenKernelSize = this.SharpenKernelSize,
                EnableMorphology = this.EnableMorphology,
                MorphType = this.MorphType,
                MorphKernelSize = this.MorphKernelSize,
                MorphIterations = this.MorphIterations,
                EnableInvert = this.EnableInvert,
                EnableBinary = this.EnableBinary,
                BinaryType = this.BinaryType,
                BinaryLowThreshold = this.BinaryLowThreshold,
                BinaryHighThreshold = this.BinaryHighThreshold,
                BinaryKernelSize = this.BinaryKernelSize,
                BinaryThresholdOffset = this.BinaryThresholdOffset,
                BinaryGaussKernelSize = this.BinaryGaussKernelSize,
                BinaryGaussSigma = this.BinaryGaussSigma,
                BinaryLineScanMode = this.BinaryLineScanMode,
                BinaryScanLength = this.BinaryScanLength,
                BinaryScanSegmentType = this.BinaryScanSegmentType
            };
        }
    }
}
