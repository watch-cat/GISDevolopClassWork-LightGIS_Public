using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ESRI.ArcGIS.Carto;
using ESRI.ArcGIS.Geodatabase;
using ESRI.ArcGIS.Geometry;

namespace GISDevolopClassWork01.HelperClasses
{
    static class QueryHelperClass
    {
        public static (bool canGetMinMax, double minValue, double maxValue) GetFieldMinMax(IFeatureLayer featureLayer, string fieldName)
        {
            IFeatureClass featureClass = featureLayer.FeatureClass;

            // 创建查询过滤器，设置要统计的字段
            IQueryFilter queryFilter = new QueryFilterClass();
            queryFilter.SubFields = fieldName;

            // 创建统计游标
            IFeatureCursor featureCursor = featureClass.Search(queryFilter, true);
            IDataStatistics dataStatistics = new DataStatisticsClass();
            dataStatistics.Cursor = (ICursor)featureCursor;
            dataStatistics.Field = fieldName;

            try
            {
                // 计算统计信息
                double minValue = 0;
                double maxValue = 0;
                minValue = dataStatistics.Statistics.Minimum;
                maxValue = dataStatistics.Statistics.Maximum;

                return (true, minValue, maxValue);
            }
            catch (Exception ex)
            {
                // 处理异常，如字段类型不支持统计等
                return (false, 0, 0);
            }
            finally
            {
                // 释放资源
                Marshal.ReleaseComObject(featureCursor);
            }
        }

        //用于查询要素类属性表的函数
        //参数说明：featureLayer为待查询的要素图层，isUnsupportedColumn用于接收列（域）是否不支持的数组，whereClause为查询条件语句（SELECT * FROM featureLayer WHERE whereClause）
        public static DataTable QueryFeatureAttribute(IFeatureLayer featureLayer, out bool[] isUnsupportedColumn, string whereClause = "")
        {
            DataTable featureAttributesTable = new DataTable("Feature Attributes");

            IFeatureClass featureClass = featureLayer.FeatureClass;

            IQueryFilter queryFilter = new QueryFilterClass();
            queryFilter.WhereClause = whereClause;

            //MessageBox.Show(whereClause);

            IFeatureCursor featureCursor = featureClass.Search(queryFilter, false);
            IFeature currentFeature = featureCursor.NextFeature();
            IFields fields = featureCursor.Fields;
            isUnsupportedColumn = new bool[fields.FieldCount];
            for (int i = 0; i < fields.FieldCount; ++i)
            {
                string fieldName = fields.Field[i].Name;
                esriFieldType attributeType = currentFeature.Fields.Field[i].Type;
                //基于属性表内各属性的类型为DataTable的每列设置类型和名称
                switch (attributeType)
                {
                    case esriFieldType.esriFieldTypeSmallInteger:
                    case esriFieldType.esriFieldTypeInteger:
                    case esriFieldType.esriFieldTypeOID:
                        featureAttributesTable.Columns.Add(fieldName, typeof(int));
                        break;
                    case esriFieldType.esriFieldTypeSingle:
                    case esriFieldType.esriFieldTypeDouble:
                        featureAttributesTable.Columns.Add(fieldName, typeof(double));
                        break;
                    case esriFieldType.esriFieldTypeString:
                    case esriFieldType.esriFieldTypeGlobalID:
                    case esriFieldType.esriFieldTypeXML:
                    case esriFieldType.esriFieldTypeGUID:
                        featureAttributesTable.Columns.Add(fieldName, typeof(string));
                        break;
                    case esriFieldType.esriFieldTypeDate:
                        featureAttributesTable.Columns.Add(fieldName, typeof(DateTime));
                        break;
                    default:
                        featureAttributesTable.Columns.Add(fieldName + "（不支持）", typeof(string));
                        isUnsupportedColumn[i] = true;
                        break;
                }
            }

            while (currentFeature != null)
            {
                DataRow drTemp = featureAttributesTable.NewRow();
                for (int j = 0; j < featureCursor.Fields.FieldCount; j++)
                {
                    drTemp[j] = currentFeature.Value[j];
                }

                featureAttributesTable.Rows.Add(drTemp);

                currentFeature = featureCursor.NextFeature();
            }

            return featureAttributesTable;
        }

        public static List<DataTable> GetAttributeTableByTopologicalRelationship(IGeometry filterGeometry, IFeatureLayer featureLayer, esriSpatialRelationEnum spatialRelationEnum, bool doSelect, bool clearSelectedFeature = true)
        {
            List<DataTable> resultDataTableList = new List<DataTable>();

            IFeatureSelection featureSelection = featureLayer as IFeatureSelection;
            if (doSelect && clearSelectedFeature && featureSelection != null)
            {
                featureSelection.Clear();
            }

            IFeatureClass featureClass = featureLayer.FeatureClass;
            IFeatureCursor featureCursor = featureClass.Search(null, false);

            IFeature currentFeature = featureCursor.NextFeature();
            while (currentFeature != null)
            {
                IGeometry featureGeometry = currentFeature.Shape;
                IRelationalOperator featureRelationalOperator = featureGeometry as IRelationalOperator;

                if (featureRelationalOperator != null && filterGeometry != null && featureRelationalOperator.Crosses(filterGeometry))
                {
                    if (doSelect && featureSelection != null)
                    {
                        try
                        {
                            int fieldIndex = 0;
                            while (currentFeature.Fields.Field[fieldIndex].Name != "FID" && currentFeature.Fields.Field[fieldIndex] != null)
                            {
                                fieldIndex++;
                            }

                            IQueryFilter queryFilter = new QueryFilterClass();
                            queryFilter.WhereClause = "FID = " + currentFeature.get_Value(fieldIndex);

                            featureSelection.SelectFeatures(queryFilter, esriSelectionResultEnum.esriSelectionResultAdd,
                                false);
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("选择要素失败" + ex);
                        }
                    }

                    DataTable transpositionAttributesTable = new DataTable();
                    transpositionAttributesTable.Columns.Add("字段");
                    transpositionAttributesTable.Columns.Add("值");

                    for (int i = 0; i < currentFeature.Fields.FieldCount; ++i)
                    {
                        string fieldName = currentFeature.Fields.Field[i].Name;
                        esriFieldType attributeType = currentFeature.Fields.Field[i].Type;

                        DataRow dataRow = transpositionAttributesTable.NewRow();

                        switch (attributeType)
                        {
                            case esriFieldType.esriFieldTypeSmallInteger:
                            case esriFieldType.esriFieldTypeInteger:
                            case esriFieldType.esriFieldTypeOID:
                                dataRow[0] = fieldName;
                                dataRow[1] = currentFeature.Value[i];
                                break;
                            case esriFieldType.esriFieldTypeSingle:
                            case esriFieldType.esriFieldTypeDouble:
                                dataRow[0] = fieldName;
                                dataRow[1] = currentFeature.Value[i];
                                break;
                            case esriFieldType.esriFieldTypeString:
                            case esriFieldType.esriFieldTypeGlobalID:
                            case esriFieldType.esriFieldTypeXML:
                            case esriFieldType.esriFieldTypeGUID:
                                dataRow[0] = fieldName;
                                dataRow[1] = currentFeature.Value[i];
                                break;
                            case esriFieldType.esriFieldTypeDate:
                                dataRow[0] = fieldName + "(不支持)";
                                dataRow[1] = currentFeature.Value[i];
                                break;
                            default:
                                dataRow[0] = fieldName;
                                dataRow[1] = currentFeature.Value[i];
                                break;
                        }

                        transpositionAttributesTable.Rows.Add(dataRow);
                    }

                    resultDataTableList.Add(transpositionAttributesTable);
                }

                currentFeature = featureCursor.NextFeature();
            }

            return resultDataTableList;
        }
    }
}
