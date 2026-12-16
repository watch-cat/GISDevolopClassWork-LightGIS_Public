using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ESRI.ArcGIS.Carto;
using ESRI.ArcGIS.Controls;
using ESRI.ArcGIS.DataSourcesRaster;
using ESRI.ArcGIS.Geodatabase;
using ESRI.ArcGIS.Geometry;

namespace GISDevolopClassWork01.HelperClasses
{
    static class RasterLayerHelperClass
    {
        public static List<IRasterLayer> GetRasterLayersInMapControl(AxMapControl axMapControl, esriGeometryType? esriGeometryType = null)
        {
            List<IRasterLayer> rasterLayers = new List<IRasterLayer>();

            for (int i = 0; i < axMapControl.LayerCount; ++i)
            {
                ILayer layer = axMapControl.get_Layer(i);
                if (layer is IRasterLayer rasterLayer && rasterLayer.Raster != null)
                {
                    rasterLayers.Add(rasterLayer);
                }
            }

            return rasterLayers;
        }

        public static Dictionary<int, string> GetBandNamesInRasterLayer(IRasterLayer rasterLayer)
        {
            Dictionary<int, string> bandNames = new Dictionary<int, string>();

            IRaster2 raster2 = rasterLayer.Raster as IRaster2;
            IRasterDataset rasterDataset = raster2.RasterDataset;
            IRasterBandCollection bandCollection = (IRasterBandCollection)rasterDataset;

            for (int i = 0; i < bandCollection.Count; i++)
            {
                IRasterBand band = bandCollection.Item(i);
                if(band.Bandname != null || band.Bandname != "")
                {
                    bandNames.Add(i, i + "-" + band.Bandname);
                }
                else
                {
                    bandNames.Add(i, i + "-无名称");
                }
            }

            return bandNames;
        }
    }
}
