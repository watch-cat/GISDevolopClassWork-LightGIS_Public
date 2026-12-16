using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ESRI.ArcGIS.Carto;
using ESRI.ArcGIS.Controls;
using ESRI.ArcGIS.Geodatabase;
using ESRI.ArcGIS.Geometry;

namespace GISDevolopClassWork01.HelperClasses
{
    static class FeatureLayerHelperClass
    {
        public static List<IFeatureLayer> GetFeatureLayersInMapControl(AxMapControl axMapControl, esriGeometryType? esriGeometryType = null)
        {
            List<IFeatureLayer> featureLayers = new List<IFeatureLayer>();

            for (int i = 0; i < axMapControl.LayerCount; ++i)
            {
                ILayer layer = axMapControl.get_Layer(i);
                if (layer is IFeatureLayer featureLayer && featureLayer.FeatureClass != null)
                {
                    if (esriGeometryType == null || featureLayer.FeatureClass.ShapeType == esriGeometryType)
                    {
                        featureLayers.Add(featureLayer);
                    }
                }
            }

            return featureLayers;
        }

        public static List<string> GetFieldNamesInFeatureLayer(IFeatureLayer featureLayer)
        {
            List<string> fieldNames = new List<string>();

            // 获取要素类
            IFeatureClass featureClass = featureLayer.FeatureClass;
            // 检查要素类是否为空
            if (featureClass != null)
            {
                // 获取字段集合
                IFields fields = featureClass.Fields;

                // 遍历字段集合
                for (int i = 0; i < fields.FieldCount; i++)
                {
                    IField field = fields.Field[i];
                    //不将不可用于唯一值渲染的FID和Shape字段添加到List
                    if (field.Name != "FID" && field.Name != "Shape")
                    {
                        fieldNames.Add(field.Name);
                    }
                }
            }

            return fieldNames;
        }

        public static List<string> GetNumericFieldNamesInFeatureLayer(IFeatureLayer featureLayer)
        {
            List<string> fieldNames = new List<string>();

            // 获取要素类
            IFeatureClass featureClass = featureLayer.FeatureClass;
            // 检查要素类是否为空
            if (featureClass != null)
            {
                // 获取字段集合
                IFields fields = featureClass.Fields;

                // 遍历字段集合
                for (int i = 0; i < fields.FieldCount; i++)
                {
                    IField field = fields.Field[i];
                    //不将不可用于唯一值渲染的FID和Shape字段添加到List
                    if (field.Type == esriFieldType.esriFieldTypeInteger || field.Type == esriFieldType.esriFieldTypeSmallInteger || field.Type == esriFieldType.esriFieldTypeDouble || field.Type == esriFieldType.esriFieldTypeSingle)
                    {
                        fieldNames.Add(field.Name);
                    }
                }
            }

            return fieldNames;
        }

        public static void SelectFeatureItems(IFeatureLayer featureLayer, string whereClause, esriSelectionResultEnum resultEnum, bool onlySelectVisibleFeature)
        {
            IQueryFilter queryFilter = new QueryFilterClass();
            queryFilter.WhereClause = whereClause;

            IFeatureSelection featureSelection = featureLayer as IFeatureSelection;
            featureSelection.SelectFeatures(queryFilter, resultEnum, onlySelectVisibleFeature);
        }

        public static List<IGeometry> GetFeatureBoundaryGeometryList(IFeatureLayer featureLayer, IQueryFilter queryFilter)
        {
            List<IGeometry> boundarySymbolList = new List<IGeometry>();

            IFeatureClass featureClass = featureLayer.FeatureClass;
            IFeatureCursor featureCursor = featureClass.Search(queryFilter, false);

            IFeature feature = featureCursor.NextFeature();
            while (feature != null)
            {
                if (feature.Shape is ITopologicalOperator topoOperator)
                {
                    topoOperator.Simplify();
                    IGeometry boundaryGeometry = topoOperator.Boundary;

                    if (boundaryGeometry != null)
                    {
                        boundarySymbolList.Add(boundaryGeometry);
                    }
                }

                feature = featureCursor.NextFeature();
            }

            return boundarySymbolList;
        }

        public static List<IGeometry> GetConvexHullGeometryList(IFeatureLayer featureLayer, IQueryFilter queryFilter)
        {
            List<IGeometry> convexHullSymbolList = new List<IGeometry>();

            IFeatureClass featureClass = featureLayer.FeatureClass;
            IFeatureCursor featureCursor = featureClass.Search(queryFilter, false);

            IFeature feature = featureCursor.NextFeature();
            while (feature != null)
            {
                if (feature.Shape is ITopologicalOperator topoOperator)
                {
                    topoOperator.Simplify();
                    IGeometry hullGeometry = topoOperator.ConvexHull();

                    if (hullGeometry != null)
                    {
                        convexHullSymbolList.Add(hullGeometry);
                    }
                }

                feature = featureCursor.NextFeature();
            }

            return convexHullSymbolList;
        }

        public static List<IGeometry> GetPolygonRangeFrameGeometryList(IFeatureLayer featureLayer, IQueryFilter queryFilter)
        {
            List<IGeometry> polygonFrameList = new List<IGeometry>();

            IFeatureClass featureClass = featureLayer.FeatureClass;
            IFeatureCursor featureCursor = featureClass.Search(queryFilter, false);

            object missing = Type.Missing;

            IFeature feature = featureCursor.NextFeature();
            while (feature != null)
            {
                IEnvelope envelope = feature.Shape.Envelope;

                IPolygon framePolygon = new Polygon() as IPolygon;
                IPointCollection framePointCollection = framePolygon as IPointCollection;
                IPoint tempPoint = new ESRI.ArcGIS.Geometry.Point();
                
                tempPoint.PutCoords(envelope.XMin, envelope.YMin);
                framePointCollection.AddPoint(tempPoint, missing, missing);
                tempPoint.PutCoords(envelope.XMin, envelope.YMax);
                framePointCollection.AddPoint(tempPoint, missing, missing);
                tempPoint.PutCoords(envelope.XMax, envelope.YMax);
                framePointCollection.AddPoint(tempPoint, missing, missing);
                tempPoint.PutCoords(envelope.XMax, envelope.YMin);
                framePointCollection.AddPoint(tempPoint, missing, missing);

                framePolygon.SimplifyPreserveFromTo();

                if (framePolygon != null)
                {
                    polygonFrameList.Add(framePolygon);
                }

                feature = featureCursor.NextFeature();
            }

            return polygonFrameList;
        }

        public static IPolygon UnionFeatureLayers(List<IFeatureLayer> featureLayers, ISpatialReference spatialReference)
        {
            IGeometry geometryBag = new GeometryBagClass();
            geometryBag.SpatialReference = spatialReference;
            IGeometryCollection geometryCollection = geometryBag as IGeometryCollection;

            foreach(IFeatureLayer featureLayer in featureLayers)
            {
                IFeatureClass featureClass = featureLayer.FeatureClass;

                if (featureClass != null)
                {
                    //IGeoDataset geoDataset = featureClass as IGeoDataset;
                    object missing = Type.Missing;

                    IFeatureCursor featureCursor = featureClass.Search(null, false);
                    IFeature currentFeature = featureCursor.NextFeature();

                    while (currentFeature != null)
                    {
                        geometryCollection.AddGeometry(currentFeature.Shape, ref missing, ref missing);

                        currentFeature = featureCursor.NextFeature();
                    }
                }
            }

            ITopologicalOperator unionizedPolygon = new PolygonClass();
            unionizedPolygon.ConstructUnion(geometryBag as IEnumGeometry);

            return unionizedPolygon as IPolygon;
        }
    }
}
