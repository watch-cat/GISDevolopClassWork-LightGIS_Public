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
    public partial class FeatureAttributeQueryByOptionsForm : Form
    {
        DataTable selectedFeatureAttributeDataTable;
        bool[] isUnsupportedColumn;

        public FeatureAttributeQueryByOptionsForm(List<IFeatureLayer> featureLayers)
        {
            InitializeComponent();

            objectLayersComboBox.DataSource = featureLayers; /*设置ComboBox数据源为传入的要素图层列表*/
            objectLayersComboBox.DisplayMember = "Name"; /*设置在ComboBox中显示的属性为Name*/

            //默认查询objectLayersComboBox中选中的要素的属性表（通常为第一个），并设置为DataGridView数据源
            try
            {
                selectedFeatureAttributeDataTable = QueryHelperClass.QueryFeatureAttribute(objectLayersComboBox.SelectedItem as IFeatureLayer, out isUnsupportedColumn);
                featureAttributeDataGridView.DataSource = selectedFeatureAttributeDataTable;
            }
            catch (Exception exception)
            {
                MessageBox.Show("查询失败,错误信息：" + exception.Message);
            }

            //将DataTable中的Columns取出，转换为IEnumerable接口类型后，使用LINQ查询列名，最后转为List赋值给ComboBox的数据源
            List<string> columnNameList = hideUnsupportedListItems(selectedFeatureAttributeDataTable.Columns.Cast<DataColumn>().Select(column => column.ColumnName).ToList());
            attributeSelectComboBox.DataSource = columnNameList;
        }

        private List<string> hideUnsupportedListItems(List<string> columnNameList)
        {
            for(int i = 0; i < isUnsupportedColumn.Length; ++i)
            {
                if (isUnsupportedColumn[i])
                {
                    columnNameList.RemoveAt(i);
                }
            }

            return columnNameList;
        }

        private void objectLayersComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            //查询objectLayersComboBox中选中的要素的属性表，并设置为DataGridView数据源
            try
            {
                selectedFeatureAttributeDataTable = QueryHelperClass.QueryFeatureAttribute(objectLayersComboBox.SelectedItem as IFeatureLayer, out isUnsupportedColumn);
                featureAttributeDataGridView.DataSource = selectedFeatureAttributeDataTable;
            }
            catch (Exception exception)
            {
                MessageBox.Show("查询失败,错误信息：" + exception.Message);
            }

            //将DataTable中的Columns取出，转换为IEnumerable接口类型后，使用LINQ查询列名，最后转为List赋值给ComboBox的数据源
            List<string> columnNameList = hideUnsupportedListItems(selectedFeatureAttributeDataTable.Columns.Cast<DataColumn>().Select(column => column.ColumnName).ToList());
            attributeSelectComboBox.DataSource = columnNameList;
        }

        private void queryButton_Click(object sender, EventArgs e)
        {
            try
            {
                string selectedAttributeName = attributeSelectComboBox.SelectedValue.ToString(); /*获取选择的属性*/
                object selectedValue = valueSelectComboBox.SelectedItem;

                string whereClauseText;
                if (selectedValue.GetType().FullName == "System.String")
                {
                    //属性名是否由双引号包裹均可正常运行
                    whereClauseText = "\"" + selectedAttributeName + "\"=\'" + valueSelectComboBox.SelectedItem + "\'";
                    //whereClauseText = selectedAttributeName + "=\'" + valueSelectComboBox.SelectedItem + "\'";
                }
                else
                {
                    whereClauseText = "\"" + selectedAttributeName + "\"=" + selectedValue;
                }

                featureAttributeDataGridView.DataSource = QueryHelperClass.QueryFeatureAttribute(objectLayersComboBox.SelectedItem as IFeatureLayer, out _, whereClauseText);
            }
            catch (Exception exception)
            {
                MessageBox.Show("查询失败，请检查输入的查询条件，错误信息：" + exception.Message);
            }

        }

        private void attributeSelectComboBox_DataSourceChanged(object sender, EventArgs e)
        {

        }

        private void attributeSelectComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedAttributeName = attributeSelectComboBox.SelectedValue.ToString(); /*获取选择的属性*/
            //将DataTable转换为IEnumerable接口类型后，使用LINQ查询列中的值，取唯一值后转为List赋值给ComboBox的数据源
            valueSelectComboBox.DataSource = selectedFeatureAttributeDataTable.AsEnumerable().Select(row => row.Field<object>(selectedAttributeName)).Distinct().ToList();
        }
    }
}
