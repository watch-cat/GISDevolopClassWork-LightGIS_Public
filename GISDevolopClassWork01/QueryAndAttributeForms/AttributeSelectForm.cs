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
    public partial class AttributeSelectForm : Form, INotifyPropertyChanged
    {
        #region 双向数据绑定
        public event PropertyChangedEventHandler PropertyChanged;
        private void SendChangeInfo(string propertyName)
        {
            if (this.PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }
        #endregion

        private string whereClauseText = "";
        public string WhereClauseText
        {
            get => whereClauseText;
            set
            {
                whereClauseText = value;
                SendChangeInfo("whereClauseText");
            }
        }

        DataTable selectedFeatureAttributeDataTable;
        bool[] isUnsupportedColumn;

        IFeatureLayer selectedFeatureLayer;
        DataTable resultAttribureDataTable;
        public DataTable ResultAttribureDataTable
        {
            get => resultAttribureDataTable;
        }
        bool isQueried;
        public bool IsQueried
        {
            get => isQueried;
        }

        public AttributeSelectForm(IFeatureLayer featureLayer)
        {
            InitializeComponent();

            whereClauseTextBox.DataBindings.Add("Text", this, "WhereClauseText");

            objectLayersComboBox.Visible = false;
            currentObjectLayerLabel.Visible = true;
            currentObjectLayerLabel.Text = featureLayer.Name;

            selectMethodComboBox.SelectedIndex = 0;

            isQueried = false;
            selectedFeatureLayer = featureLayer;

            //默认查询objectLayersComboBox中选中的要素的属性表（通常为第一个）
            try
            {
                selectedFeatureAttributeDataTable = QueryHelperClass.QueryFeatureAttribute(featureLayer, out isUnsupportedColumn);
            }
            catch (Exception exception)
            {
                MessageBox.Show("数据获取失败,错误信息：" + exception.Message);
            }

            //将DataTable中的Columns取出，转换为IEnumerable接口类型后，使用LINQ查询列名，最后转为List赋值给ComboBox的数据源
            List<string> columnNameList = hideUnsupportedListItems(selectedFeatureAttributeDataTable.Columns.Cast<DataColumn>().Select(column => column.ColumnName).ToList());
            attributeSelectListBox.DataSource = columnNameList;
        }

        private List<string> hideUnsupportedListItems(List<string> columnNameList)
        {
            for (int i = 0; i < isUnsupportedColumn.Length; ++i)
            {
                if (isUnsupportedColumn[i])
                {
                    columnNameList.RemoveAt(i);
                }
            }

            return columnNameList;
        }

        private void symbolButton_Click(object sender, EventArgs e)
        {
            string newText = " " + (sender as Button).Text + " ";
            WhereClauseText += newText;
        }

        private void bracketsSymbolButton_Click(object sender, EventArgs e)
        {
            WhereClauseText += "()";
            whereClauseTextBox.Focus();
            whereClauseTextBox.Select(WhereClauseText.Length - 1, 0);
        }

        private void queryButton_Click(object sender, EventArgs e)
        {
            try
            {
                resultAttribureDataTable = QueryHelperClass.QueryFeatureAttribute(selectedFeatureLayer, out _, WhereClauseText);
                if (resultAttribureDataTable == null)
                {
                    MessageBox.Show("查询结果为空");
                }else
                {
                    FeatureLayerHelperClass.SelectFeatureItems(selectedFeatureLayer, whereClauseText, esriSelectionResultEnum.esriSelectionResultNew, false);
                    isQueried = true;
                    Close();
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show("查询失败，请检查语法错误");
            }
        }

        private void attributeSelectListBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedAttributeName = attributeSelectListBox.SelectedValue.ToString(); /*获取选择的属性*/
            //将DataTable转换为IEnumerable接口类型后，使用LINQ查询列中的值，取唯一值后转为List赋值给ComboBox的数据源
            uniqueValueListBox.DataSource = selectedFeatureAttributeDataTable.AsEnumerable().Select(row => row.Field<object>(selectedAttributeName)).Distinct().ToList();
        }

        private void attributeSelectListBox_DoubleClick(object sender, EventArgs e)
        {
            WhereClauseText += attributeSelectListBox.SelectedItem.ToString();
        }

        private void uniqueValueListBox_DoubleClick(object sender, EventArgs e)
        {
            if (uniqueValueListBox.SelectedItem.GetType().FullName == "System.String")
            {
                string newText = "\'" + uniqueValueListBox.SelectedItem.ToString() + "\'";
                WhereClauseText += newText;
            }
            else
            {
                WhereClauseText += uniqueValueListBox.SelectedItem.ToString();
            }
        }

        private void clearWhereClauseButton_Click(object sender, EventArgs e)
        {
            WhereClauseText = "";
        }
    }
}
