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

namespace GISDevolopClassWork01
{
    public partial class HSVInputForm : Form
    {
        int hue = 0;
        int saturation = 0;
        int value = 0;

        public HSVInputForm(List<IFeatureLayer> featureLayers, int hue = 0, int saturation = 0, int value = 0)
        {
            InitializeComponent();

            this.hue = hue;
            this.saturation = saturation;
            this.value = value;

            hueNumericUpDown.TextChanged += hueNumericUpDown_ValueChanged;
            saturationNumericUpDown.TextChanged += saturationNumericUpDown_ValueChanged;
            valueNumericUpDown.TextChanged += valueNumericUpDown_ValueChanged;

            objectLayersComboBox.DataSource = featureLayers;
            objectLayersComboBox.DisplayMember = "Name";

            objectLayersComboBox.Visible = true;
            objectLayersTitleLabel.Visible = true;
        }

        public HSVInputForm(int hue = 0, int saturation = 0, int value = 0)
        {
            InitializeComponent();

            this.hue = hue;
            this.saturation = saturation;
            this.value = value;

            hueNumericUpDown.TextChanged += hueNumericUpDown_ValueChanged;
            saturationNumericUpDown.TextChanged += saturationNumericUpDown_ValueChanged;
            valueNumericUpDown.TextChanged += valueNumericUpDown_ValueChanged;

            objectLayersComboBox.Visible = false;
            objectLayersTitleLabel.Visible = false;
        }

        public int getHue()
        {
            return hue;
        }

        public int getSaturation()
        {
            return saturation;
        }

        public int getValue()
        {
            return value;
        }

        public IFeatureLayer SelectedFeatureLayer
        {
            get
            {
                return objectLayersComboBox.SelectedItem as IFeatureLayer;
            }
        }

        private void cancelButton_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void confirmButton_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
            Close();
        }

        private void hueTrackBar_ValueChanged(object sender, EventArgs e)
        {
            hue = hueTrackBar.Value;
            hueNumericUpDown.Value = hueTrackBar.Value;
            drawColorToLabelBack(hue, saturation, value);
        }

        private void saturationTrackBar_ValueChanged(object sender, EventArgs e)
        {
            saturation = saturationTrackBar.Value;
            saturationNumericUpDown.Value = saturationTrackBar.Value;
            drawColorToLabelBack(hue, saturation, value);
        }

        private void valueTrackBar_ValueChanged(object sender, EventArgs e)
        {
            value = valueTrackBar.Value;
            valueNumericUpDown.Value = valueTrackBar.Value;
            drawColorToLabelBack(hue, saturation, value);
        }

        private void hueNumericUpDown_ValueChanged(object sender, EventArgs e)
        {
            hue = (int)hueNumericUpDown.Value;
            hueTrackBar.Value = (int)hueNumericUpDown.Value;
            drawColorToLabelBack(hue, saturation, value);
        }

        private void saturationNumericUpDown_ValueChanged(object sender, EventArgs e)
        {
            saturation = (int)saturationNumericUpDown.Value;
            saturationTrackBar.Value = (int)saturationNumericUpDown.Value;
            drawColorToLabelBack(hue, saturation, value);
        }

        private void valueNumericUpDown_ValueChanged(object sender, EventArgs e)
        {
            value = (int)valueNumericUpDown.Value;
            valueTrackBar.Value = (int)valueNumericUpDown.Value;
            drawColorToLabelBack(hue, saturation, value);
        }

        private void drawColorToLabelBack(int hue, int saturation, int value)
        {
            Color newColor = ColorHelperClass.HsvToRgb(hue, (float)saturation / 100, (float)value / 100);
            colorDisplayLabel.BackColor = newColor;
        }

    }
}
