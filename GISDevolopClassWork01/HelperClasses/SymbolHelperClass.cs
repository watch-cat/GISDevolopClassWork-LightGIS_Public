using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using ESRI.ArcGIS.Display;

namespace GISDevolopClassWork01
{
    class SymbolHelperClass
    {
        public static ISimpleMarkerSymbol GetSimpleMarkerSymbol(double size, IColor color, esriSimpleMarkerStyle style = esriSimpleMarkerStyle.esriSMSCircle, bool hasOutline = false, double outlineSize = 1, IColor outlineColor = null)
        {
            ISimpleMarkerSymbol simpleMarkerSymbol = new SimpleMarkerSymbol();

            simpleMarkerSymbol.Size = size;
            simpleMarkerSymbol.Color = color;
            simpleMarkerSymbol.Style = style;

            simpleMarkerSymbol.Outline = hasOutline;
            simpleMarkerSymbol.OutlineSize = outlineSize;
            if (outlineColor != null)
            {
                simpleMarkerSymbol.OutlineColor = outlineColor;
            }

            return simpleMarkerSymbol;
        }

        public static ISimpleLineSymbol GetSimpleLineSymbol(double width, IColor color, esriSimpleLineStyle style = esriSimpleLineStyle.esriSLSSolid)
        {
            ISimpleLineSymbol simpleLineSymbol = new SimpleLineSymbol();

            simpleLineSymbol.Width = width;
            simpleLineSymbol.Color = color;
            simpleLineSymbol.Style = style;

            return simpleLineSymbol;
        }

        public static ISimpleFillSymbol GetSimpleFillSymbol(IColor color, esriSimpleFillStyle style = esriSimpleFillStyle.esriSFSSolid, ILineSymbol lineSymbol = null)
        {
            ISimpleFillSymbol simpleFillSymbol = new SimpleFillSymbol();

            simpleFillSymbol.Color = color;
            simpleFillSymbol.Style = style;
            if (lineSymbol != null)
            {
                simpleFillSymbol.Outline = lineSymbol;
            }

            return simpleFillSymbol;
        }
    }

}
