using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ESRI.ArcGIS.Carto;
using ESRI.ArcGIS.Geodatabase;
using ESRI.ArcGIS.Geometry;
using GISDevolopClassWork01.HelperClasses;

namespace GISDevolopClassWork01
{
    public partial class GetSpatialRelBetweenFeaturesConfigForm : Form
    {
        public GetSpatialRelBetweenFeaturesConfigForm(List<IFeatureLayer> featureLayers)
        {
            InitializeComponent();

            List<IFeatureLayer> featureLayers1 = new List<IFeatureLayer>(featureLayers);
            List<IFeatureLayer> featureLayers2 = new List<IFeatureLayer>(featureLayers);

            objectLayers1ComboBox.DataSource = featureLayers1;
            objectLayers1ComboBox.DisplayMember = "Name";

            objectLayers2ComboBox.DataSource = featureLayers2;
            objectLayers2ComboBox.DisplayMember = "Name";
        }

        private void cancelButton_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void confirmButton_Click(object sender, EventArgs e)
        {
            List<IFeatureLayer> selectedLayers1 = new List<IFeatureLayer>();
            selectedLayers1.Add(objectLayers1ComboBox.SelectedItem as IFeatureLayer);
            List<IFeatureLayer> selectedLayers2 = new List<IFeatureLayer>();
            selectedLayers2.Add(objectLayers2ComboBox.SelectedItem as IFeatureLayer);

            if (!(selectedLayers1[0].FeatureClass is IGeoDataset geoDataset1) || !(selectedLayers2[0].FeatureClass is IGeoDataset geoDataset2))
            {
                resultLabel.Text = "失败";
                resultLabel.Visible = true;
                return;
            }

            try
            {
                ISpatialReference spatialReference1 = geoDataset1.SpatialReference;
                ISpatialReference spatialReference2 = geoDataset2.SpatialReference;

                IPolygon unionedPolygon1 = FeatureLayerHelperClass.UnionFeatureLayers(selectedLayers1, spatialReference1);
                IPolygon unionedPolygon2 = FeatureLayerHelperClass.UnionFeatureLayers(selectedLayers2, spatialReference2);

                if (unionedPolygon1 is IRelationalOperator featureRelationalOperator1 && unionedPolygon2 != null)
                {
                    if (featureRelationalOperator1.Crosses(unionedPolygon2))
                    {
                        resultLabel.Text = "交叉";
                        resultLabel.Visible = true;
                    }
                    else if (featureRelationalOperator1.Contains(unionedPolygon2))
                    {
                        resultLabel.Text = "包含";
                        resultLabel.Visible = true;
                    }
                    else if (featureRelationalOperator1.Disjoint(unionedPolygon2))
                    {
                        resultLabel.Text = "不相交";
                        resultLabel.Visible = true;
                    }
                    else if (featureRelationalOperator1.Equals(unionedPolygon2))
                    {
                        resultLabel.Text = "相等";
                        resultLabel.Visible = true;
                    }
                    else if (featureRelationalOperator1.Overlaps(unionedPolygon2))
                    {
                        resultLabel.Text = "重叠";
                        resultLabel.Visible = true;
                    }
                    else if (featureRelationalOperator1.Touches(unionedPolygon2))
                    {
                        resultLabel.Text = "相接";
                        resultLabel.Visible = true;
                    }
                    else if (featureRelationalOperator1.Within(unionedPolygon2))
                    {
                        resultLabel.Text = "内含";
                        resultLabel.Visible = true;
                    }
                    else
                    {
                        resultLabel.Text = "无结果";
                        resultLabel.Visible = true;
                    }
                }
                else
                {
                    resultLabel.Text = "失败";
                    resultLabel.Visible = true;
                }
            }
            catch
            {
                resultLabel.Text = "失败";
                resultLabel.Visible = true;
            }
            
        }
    }
}
