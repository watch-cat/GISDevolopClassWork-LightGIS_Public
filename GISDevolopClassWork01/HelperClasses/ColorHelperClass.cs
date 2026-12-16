using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ESRI.ArcGIS.Carto;
using ESRI.ArcGIS.Display;

namespace GISDevolopClassWork01
{
    public static class ColorHelperClass
    {
        public static IRgbColor GetRgbColor(int red, int green, int blue)
        {
            IRgbColor color = new RgbColorClass();
            color.Red = red;
            color.Green = green;
            color.Blue = blue;

            return color;
        }

        public static IHsvColor GetHsvColor(int hue, int saturation, int value)
        {
            IHsvColor color = new HsvColorClass();
            color.Hue = hue;
            color.Saturation = saturation;
            color.Value = value;

            return color;
        }

        public static IRandomColorRamp GetRandomColorRamp(int size, out bool ok, int startHue = 70, int endHue = 180, int minSaturation = 20, int maxSaturation = 40, int minValue = 85, int maxValue = 100, int seed = 114514)
        {
            IRandomColorRamp randomColorRamp = new RandomColorRamp();
            randomColorRamp.StartHue = startHue;
            randomColorRamp.EndHue = endHue;
            randomColorRamp.MinSaturation = minSaturation;
            randomColorRamp.MaxSaturation = maxSaturation;
            randomColorRamp.MinValue = minValue;
            randomColorRamp.MaxValue = maxValue;
            randomColorRamp.UseSeed = true;
            randomColorRamp.Seed = seed;

            randomColorRamp.Size = size;
            randomColorRamp.CreateRamp(out ok);

            return randomColorRamp;
        }

        //取值范围：hue 0-360 s/v 0-1
        public static Color HsvToRgb(float hue, float saturation, float value)
        {
            int hi = Convert.ToInt32(Math.Floor(hue / 60)) % 6;
            double f = hue / 60 - Math.Floor(hue / 60);

            value *= 255;
            byte v = Convert.ToByte(value);
            byte p = Convert.ToByte(value * (1 - saturation));
            byte q = Convert.ToByte(value * (1 - f * saturation));
            byte t = Convert.ToByte(value * (1 - (1 - f) * saturation));

            if (hi == 0)
                return Color.FromArgb(255, v, t, p);
            else if (hi == 1)
                return Color.FromArgb(255, q, v, p);
            else if (hi == 2)
                return Color.FromArgb(255, p, v, t);
            else if (hi == 3)
                return Color.FromArgb(255, p, q, v);
            else if (hi == 4)
                return Color.FromArgb(255, t, p, v);
            else
                return Color.FromArgb(255, v, p, q);
        }

        public static int[] RgbToHsv(int red, int green, int blue)
        {
            float min, max, tmp, H, S, V;
            float R = red * 1.0f / 255, G = green * 1.0f / 255, B = blue * 1.0f / 255;
            tmp = Math.Min(R, G);
            min = Math.Min(tmp, B);
            tmp = Math.Max(R, G);
            max = Math.Max(tmp, B);
            // H
            H = 0;
            if (max == min)
            {
                H = 0;
            }
            else if (max == R && G > B)
            {
                H = 60 * (G - B) * 1.0f / (max - min) + 0;
            }
            else if (max == R && G < B)
            {
                H = 60 * (G - B) * 1.0f / (max - min) + 360;
            }
            else if (max == G)
            {
                H = H = 60 * (B - R) * 1.0f / (max - min) + 120;
            }
            else if (max == B)
            {
                H = H = 60 * (R - G) * 1.0f / (max - min) + 240;
            }
            // S
            if (max == 0)
            {
                S = 0;
            }
            else
            {
                S = (max - min) * 1.0f / max;
            }
            // V
            V = max;
            return new int[] {(int)H, (int)(S * 100), (int)(V * 100)};
        }

        public static int[] GetFeatureLayerRgbColor(IFeatureLayer featureLayer)
        {
            int red = 0;
            int green = 0;
            int blue = 0;

            IGeoFeatureLayer geoFeatureLayer = featureLayer as IGeoFeatureLayer;
            IFeatureRenderer featureRenderer = geoFeatureLayer.Renderer;
            //ISymbol symbol = featureRenderer.SymbolByFeature();
            if (featureRenderer is ISimpleRenderer)
            {
                ISimpleRenderer simpleRenderer = (ISimpleRenderer)featureRenderer;
                ISymbol symbol = simpleRenderer.Symbol;

                if (symbol is ISimpleMarkerSymbol)
                {
                    ISimpleMarkerSymbol markerSymbol = (ISimpleMarkerSymbol)symbol;

                    int argbColor = markerSymbol.Color.RGB;

                    blue = (argbColor >> 16) & 0xFF; // 提取蓝色分量
                    green = (argbColor >> 8) & 0xFF; // 提取绿色分量
                    red = argbColor & 0xFF; // 提取红色分量
                }
                else if (symbol is ISimpleLineSymbol)
                {
                    ISimpleLineSymbol lineSymbol = (ISimpleLineSymbol)symbol;

                    int argbColor = lineSymbol.Color.RGB;

                    blue = (argbColor >> 16) & 0xFF; // 提取蓝色分量
                    green = (argbColor >> 8) & 0xFF; // 提取绿色分量
                    red = argbColor & 0xFF; // 提取红色分量
                }
                else if (symbol is ISimpleFillSymbol)
                {
                    ISimpleFillSymbol fillSymbol = (ISimpleFillSymbol)symbol;
                    /*IHsvColor hsvColor = fillSymbol.Color as IHsvColor;
                    hue = hsvColor.Hue;
                    saturation = hsvColor.Saturation;
                    value = hsvColor.Value;*/
                    //IRgbColor rgbColor = fillSymbol.Color as IRgbColor;
                    int argbColor = fillSymbol.Color.RGB;

                    blue = (argbColor >> 16) & 0xFF; // 提取蓝色分量
                    green = (argbColor >> 8) & 0xFF; // 提取绿色分量
                    red = argbColor & 0xFF; // 提取红色分量

                    //simpleRenderer.Symbol = (ISymbol)fillSymbol;
                }
            }

            return new [] { red, green, blue };
        }
    }
}
