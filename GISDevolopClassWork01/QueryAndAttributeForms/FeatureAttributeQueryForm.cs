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
    public partial class FeatureAttributeQueryForm : Form
    {
        //传入要素图层列表的构造函数
        public FeatureAttributeQueryForm(List<IFeatureLayer> featureLayers)
        {
            InitializeComponent();

            objectLayersComboBox.DataSource = featureLayers; /*设置ComboBox数据源为传入的要素图层列表*/
            objectLayersComboBox.DisplayMember = "Name"; /*设置在ComboBox中显示的属性为Name*/

            //默认查询ComboBox中选中的要素的属性表（通常为第一个），并设置为DataGridView数据源
            try
            {
                featureAttributeDataGridView.DataSource = QueryHelperClass.QueryFeatureAttribute(objectLayersComboBox.SelectedItem as IFeatureLayer, out _);
            }
            catch(Exception exception)
            {
                MessageBox.Show("查询失败,错误信息："+ exception.Message);
            }
        }

        //直接传入待显示的表的构造函数
        public FeatureAttributeQueryForm(DataTable featureAttributeTable)
        {
            InitializeComponent();

            featureAttributeDataGridView.DataSource = featureAttributeTable;
        }

        private void queryButton_Click(object sender, EventArgs e)
        {
            //查询ComboBox中选中的要素的属性表，使用查询语句筛选，并设置为DataGridView数据源
            try
            {
                featureAttributeDataGridView.DataSource = QueryHelperClass.QueryFeatureAttribute(objectLayersComboBox.SelectedItem as IFeatureLayer, out _, queryWhereClause.Text);
            }
            catch(Exception exception)
            {
                MessageBox.Show("查询失败，请检查输入的查询条件，错误信息：" + exception.Message);
            }
        }

        private void objectLayersComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            //查询ComboBox中选中的要素的属性表，并设置为DataGridView数据源
            try
            {
                featureAttributeDataGridView.DataSource = QueryHelperClass.QueryFeatureAttribute(objectLayersComboBox.SelectedItem as IFeatureLayer, out _);
            }
            catch(Exception exception)
            {
                MessageBox.Show("查询失败,错误信息：" + exception.Message);
            }
        }
    }
}
