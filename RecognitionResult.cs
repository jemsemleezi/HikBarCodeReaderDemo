using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VisionDesigner;

namespace HikBarCodeReaderDemo
{
    /// <summary>
    /// 二维码识别结果（用于C1DCodeReader）
    /// </summary>
    public class C1DCodeResult
    {
        public int Index { get; set; }
        public float CenterX { get; set; }
        public float CenterY { get; set; }
        public float Width { get; set; }
        public float Height { get; set; }
        public float Angle { get; set; }
        public string Type { get; set; }
        public string Content { get; set; }
        public float Estppm { get; set; }
        public MVD_POINT_I[] Points { get; set; }
    }

    /// <summary>
    /// 二维码识别结果（用于C2DCodeReader）
    /// </summary>
    public class C2DCodeResult
    {
        public int Index { get; set; }
        public float CenterX { get; set; }
        public float CenterY { get; set; }
        public float Width { get; set; }
        public float Height { get; set; }
        public float Angle { get; set; }
        public string Type { get; set; }
        public string Content { get; set; }
        public float Estppm { get; set; }
        public MVD_POINT_I[] Points { get; set; }
    }

    /// <summary>
    /// 二维码识别结果（用于CNNCodeReader）
    /// </summary>
    public class CNNCodeResult
    {
        public int Index { get; set; }
        public float CenterX { get; set; }
        public float CenterY { get; set; }
        public float Width { get; set; }
        public float Height { get; set; }
        public float Angle { get; set; }
        public string Type { get; set; }
        public string Content { get; set; }
        public float Estppm { get; set; }
        public MVD_POINT_I[] Points { get; set; }
    }
}
