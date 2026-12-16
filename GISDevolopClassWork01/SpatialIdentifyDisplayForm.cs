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
    public partial class SpatialIdentifyDisplayForm : Form
    {
        List<DataTable> resultList = new List<DataTable>();

        public SpatialIdentifyDisplayForm()
        {
            InitializeComponent();

            identifyRangeComboBox.SelectedIndex = 0;
        }

        public void updatePositionValue(double xPositionValue, double yPositionValue)
        {
            xPositionValueLabel.Text = xPositionValue.ToString();
            yPositionValueLabel.Text = yPositionValue.ToString();
        }

        public void updateAttributeTable(List<DataTable> resultDataTableList)
        {
            resultList = resultDataTableList;

            if (resultDataTableList.Count != 0)
            {
                resultFeaturesListBox.Items.Clear();
                for (int i = 0; i < resultDataTableList.Count; ++i)
                {
                    resultFeaturesListBox.Items.Add(i);
                }

                resultFeaturesListBox.SelectedIndex = 0;
                //resultAttributesDataGridView.DataSource = resultDataTableList[0];
            }
            else
            {
                resultFeaturesListBox.Items.Clear();
                resultAttributesDataGridView.DataSource = null;
            }

            resultFeatureNumLabel.Text = "识别了 " + resultDataTableList.Count + " 个要素";
        }

        private void resultFeaturesListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (resultList.Count != 0)
            {
                resultAttributesDataGridView.DataSource = resultList[resultFeaturesListBox.SelectedIndex];
            }
        }
    }
}
