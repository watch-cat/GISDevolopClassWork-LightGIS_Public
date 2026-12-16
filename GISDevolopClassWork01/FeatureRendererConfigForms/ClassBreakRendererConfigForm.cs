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
using GISDevolopClassWork01.HelperClasses;

namespace GISDevolopClassWork01
{
    public partial class ClassBreakRendererConfigForm : Form
    {
        public ClassBreakRendererConfigForm(List<IFeatureLayer> featureLayers, List<string> styleNames)
        {
            InitializeComponent();

            objectLayersComboBox.DataSource = featureLayers;
            objectLayersComboBox.DisplayMember = "Name";

            fieldNamesComboBox.DataSource = FeatureLayerHelperClass.GetNumericFieldNamesInFeatureLayer(SelectedFeatureLayer);

            symbolStyleComboBox.DataSource = styleNames;

            hsvRangeSelectGroupBox.Enabled = false;
        }

        public string SelectedField
        {
            get
            {
                return fieldNamesComboBox.SelectedItem.ToString();
            }
        }

        public IFeatureLayer SelectedFeatureLayer
        {
            get
            {
                return objectLayersComboBox.SelectedItem as IFeatureLayer;
            }
        }

        public int SelectedStyleValue
        {
            get
            {
                return symbolStyleComboBox.SelectedIndex;
            }
        }

        public int StartHue
        {
            get
            {
                return (int)startHueNumericUpDown.Value;
            }
        }

        public int EndHue
        {
            get
            {
                return (int)endHueNumericUpDown.Value;
            }
        }

        public int MinSaturation
        {
            get
            {
                return (int)minSaturationNumericUpDown.Value;
            }
        }

        public int MaxSaturation
        {
            get
            {
                return (int)maxSaturationNumericUpDown.Value;
            }
        }

        public int MinValue
        {
            get
            {
                return (int)minValueNumericUpDown.Value;
            }
        }

        public int MaxValue
        {
            get
            {
                return (int)maxValueNumericUpDown.Value;
            }
        }

        public bool IsHsvRangeCustomize
        {
            get
            {
                return isHsvRangeCustomizeCheckBox.Checked;
            }
        }

        public int BreakCount
        {
            get
            {
                return (int)breakCountNumericUpDown.Value;
            }
        }

        private void isHsvRangeCustomizeCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            if (isHsvRangeCustomizeCheckBox.Checked == true) hsvRangeSelectGroupBox.Enabled = true;
            else hsvRangeSelectGroupBox.Enabled = false;
        }

        private void openDragDialogMinValueButton_Click(object sender, EventArgs e)
        {
            HSVInputForm hSVInputForm = new HSVInputForm();
            if (hSVInputForm.ShowDialog() == DialogResult.OK)
            {
                startHueNumericUpDown.Value = hSVInputForm.getHue();
                minSaturationNumericUpDown.Value = hSVInputForm.getSaturation();
                minValueNumericUpDown.Value = hSVInputForm.getValue();
            }
        }

        private void openDragDialogMaxValueButton_Click(object sender, EventArgs e)
        {
            HSVInputForm hSVInputForm = new HSVInputForm();
            if (hSVInputForm.ShowDialog() == DialogResult.OK)
            {
                endHueNumericUpDown.Value = hSVInputForm.getHue();
                maxSaturationNumericUpDown.Value = hSVInputForm.getSaturation();
                maxValueNumericUpDown.Value = hSVInputForm.getValue();
            }
        }

        private void confirmButton_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
            Close();
        }

        private void objectLayersComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            fieldNamesComboBox.DataSource = FeatureLayerHelperClass.GetFieldNamesInFeatureLayer(SelectedFeatureLayer);
        }
    }
}
