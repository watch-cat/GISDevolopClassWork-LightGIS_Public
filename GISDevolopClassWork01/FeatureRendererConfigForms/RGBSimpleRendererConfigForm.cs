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

namespace GISDevolopClassWork01
{
    public partial class RGBSimpleRendererConfigForm : Form
    {
        private byte red;
        private byte green;
        private byte blue;

        public byte Red => red;
        public byte Green => green;
        public byte Blue => blue;

        public IFeatureLayer SelectedFeatureLayer => objectLayersComboBox.SelectedItem as IFeatureLayer;

        public RGBSimpleRendererConfigForm(List<IFeatureLayer> featureLayers)
        {
            InitializeComponent();

            objectLayersComboBox.DataSource = featureLayers;
            objectLayersComboBox.DisplayMember = "Name";
        }

        private void setRGBColorButton_Click(object sender, EventArgs e)
        {
            if (colorDialog.ShowDialog() == DialogResult.OK)
            {
                red = colorDialog.Color.R;
                green = colorDialog.Color.G;
                blue = colorDialog.Color.B;

                colorDisplayLabel.BackColor = colorDialog.Color;
            }
        }

        private void confirmButton_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
            Close();
        }

        private void cancelButton_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void RGBSimpleRendererConfigForm_Shown(object sender, EventArgs e)
        {
            if (colorDialog.ShowDialog() == DialogResult.OK)
            {
                red = colorDialog.Color.R;
                green = colorDialog.Color.G;
                blue = colorDialog.Color.B;

                colorDisplayLabel.BackColor = colorDialog.Color;
            }
        }
    }
}
