using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GISDevolopClassWork01.GeoProcessor.GpData
{
    public static class BufferAnalysisOptionsData
    {
        public static List<GpOptionDataModel> LineSide = new List<GpOptionDataModel>()
        {
            new GpOptionDataModel("FULL(默认选项，线要素两侧或面要素周围生成缓冲区)", "FULL"),
            new GpOptionDataModel("LEFT(仅线要素有效，在拓扑左侧生成缓冲区)", "LEFT"),
            new GpOptionDataModel("RIGHT(仅线要素有效，在拓扑右侧生成缓冲区)", "RIGHT"),
            new GpOptionDataModel("RIGHT(仅面要素有效，仅在输入面外部生成缓冲区)", "RIGHT")
        };
        
        public static List<GpOptionDataModel> LineEndType = new List<GpOptionDataModel>()
        {
            new GpOptionDataModel("ROUND(默认选项，仅线要素有效，缓冲区的末端为半圆形)", "ROUND"),
            new GpOptionDataModel("FLAT(仅线要素有效，缓冲区的末端很平整或为方形)", "FLAT")
        };
        
        public static List<GpOptionDataModel> DissolveOption = new List<GpOptionDataModel>()
        {
            new GpOptionDataModel("NONE(默认选项，不考虑重叠，保持每个要素的独立缓冲区)", "NONE"),
            new GpOptionDataModel("ALL(将所有缓冲区融合为单个要素，从而移除所有重叠)", "ALL")
        };
        
        public static List<GpOptionDataModel> Method = new List<GpOptionDataModel>()
        {
            new GpOptionDataModel("PLANAR(默认选项，基于输入要素的坐标系，确定使用平面或测地线方法)", "PLANAR"),
            new GpOptionDataModel("GEODESIC(无论使用哪种坐标系，均使用测地线方法创建缓冲区)", "GEODESIC")
        };

    }
}
