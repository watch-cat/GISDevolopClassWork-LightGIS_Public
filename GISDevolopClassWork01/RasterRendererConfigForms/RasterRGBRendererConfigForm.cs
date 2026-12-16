using ESRI.ArcGIS.Carto;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using GISDevolopClassWork01.HelperClasses;

namespace GISDevolopClassWork01
{
    public partial class RasterRGBRendererConfigForm : Form
    {
        public RasterRGBRendererConfigForm(List<IRasterLayer> rasterLayers)
        {
            InitializeComponent();

            objectLayersComboBox.DataSource = rasterLayers;
            objectLayersComboBox.DisplayMember = "Name";

            Dictionary<int, string> bandNames = RasterLayerHelperClass.GetBandNamesInRasterLayer(rasterLayers[0]);
            refreshMappingComboBoxDataSource(bandNames);
        }

        public IRasterLayer SelectedRasterLayer
        {
            get
            {
                return objectLayersComboBox.SelectedItem as IRasterLayer;
            }
        }

        public int RedMappingBand
        {
            get
            {
                return (int)redMappingComboBox.SelectedValue;
            }
        }

        public int GreenMappingBand
        {
            get
            {
                return (int)greenMappingComboBox.SelectedValue;
            }
        }

        public int BlueMappingBand
        {
            get
            {
                return (int)blueMappingComboBox.SelectedValue;
            }
        }

        private void refreshMappingComboBoxDataSource(Dictionary<int, string> bandNames)
        {
            BindingSource redBindingSource = new BindingSource();
            redBindingSource.DataSource = bandNames;
            redMappingComboBox.DataSource = redBindingSource;
            redMappingComboBox.DisplayMember = "Value";
            redMappingComboBox.ValueMember = "Key";

            BindingSource greenBindingSource = new BindingSource();
            greenBindingSource.DataSource = bandNames;
            greenMappingComboBox.DataSource = greenBindingSource;
            greenMappingComboBox.DisplayMember = "Value";
            greenMappingComboBox.ValueMember = "Key";

            BindingSource blueBindingSource = new BindingSource();
            blueBindingSource.DataSource = bandNames;
            blueMappingComboBox.DataSource = blueBindingSource;
            blueMappingComboBox.DisplayMember = "Value";
            blueMappingComboBox.ValueMember = "Key";
        }

        private void objectLayersComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            Dictionary<int, string> bandNames = RasterLayerHelperClass.GetBandNamesInRasterLayer(SelectedRasterLayer);
            refreshMappingComboBoxDataSource(bandNames);
        }

        private void confirmButton_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
