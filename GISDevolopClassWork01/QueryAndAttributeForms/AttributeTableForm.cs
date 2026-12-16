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
using ESRI.ArcGIS.Controls;
using GISDevolopClassWork01.HelperClasses;

namespace GISDevolopClassWork01
{
    public partial class AttributeTableForm : Form
    {
        AttributeSelectForm attributeSelectForm;
        AxMapControl currentMapControl;

        public AttributeTableForm(List<IFeatureLayer> featureLayers, AxMapControl axMapControl)
        {
            InitializeComponent();

            currentMapControl = axMapControl;

            objectLayersComboBox.DataSource = featureLayers; /*设置ComboBox数据源为传入的要素图层列表*/
            objectLayersComboBox.DisplayMember = "Name"; /*设置在ComboBox中显示的属性为Name*/

            //默认查询ComboBox中选中的要素的属性表（通常为第一个），并设置为DataGridView数据源
            try
            {
                featureAttributeDataGridView.DataSource = QueryHelperClass.QueryFeatureAttribute(objectLayersComboBox.SelectedItem as IFeatureLayer, out _);
            }
            catch (Exception exception)
            {
                MessageBox.Show("属性表获取失败,错误信息：" + exception.Message);
            }
        }

        public static bool areRowsEqual(DataRow row1, DataRow row2)
        {
            if (row1 == null || row2 == null)
            {
                return false;
            }

            if (row1.Table.Columns.Count != row2.Table.Columns.Count)
            {
                return false;
            }

            for (int i = 0; i < row1.Table.Columns.Count; i++)
            {
                if (!Equals(row1[i], row2[i]))
                {
                    return false;
                }
            }

            return true;
        }

        private void AttributeSelectFormClosed(object sender, FormClosedEventArgs e)
        {
            objectLayersComboBox.Enabled = true;

            if (attributeSelectForm.IsQueried)
            {
                featureAttributeDataGridView.ClearSelection();

                DataTable selectedAttributeTable = attributeSelectForm.ResultAttribureDataTable;
                foreach(DataGridViewRow dataGVRow in featureAttributeDataGridView.Rows)
                {
                    foreach (DataRow selectedRow in selectedAttributeTable.Rows)
                    {
                        //比较DataGridView显示的DataRow和选中的DataRow是否相同,如相同即选中
                        //需要先将DataGridViewRow的DataBoundItem转换为其DataRowView类型，然后从中取出Row
                        if (areRowsEqual((dataGVRow.DataBoundItem as DataRowView).Row, selectedRow))
                        {
                            
                            dataGVRow.Selected = true;
                        }
                    }
                }

                currentMapControl.Refresh();
            }
        }

        private void objectLayersComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            //查询ComboBox中选中的要素的属性表，并设置为DataGridView数据源
            try
            {
                featureAttributeDataGridView.DataSource = QueryHelperClass.QueryFeatureAttribute(objectLayersComboBox.SelectedItem as IFeatureLayer, out _);
            }
            catch (Exception exception)
            {
                MessageBox.Show("属性表获取失败,错误信息：" + exception.Message);
            }
        }

        private void selectByAttributeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (attributeSelectForm == null || attributeSelectForm.IsDisposed)
            {
                attributeSelectForm = new AttributeSelectForm(objectLayersComboBox.SelectedItem as IFeatureLayer);
                attributeSelectForm.FormClosed += new FormClosedEventHandler(AttributeSelectFormClosed);
                attributeSelectForm.Show();
            }
            else
            {
                attributeSelectForm.Activate();
            }
            
            objectLayersComboBox.Enabled = false;
        }

        private void AttributeTableForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            Form openedASForm = Application.OpenForms["AttributeSelectForm"];
            if (openedASForm != null)
            {
                openedASForm.Close();
            }
        }
    }
}
