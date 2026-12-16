using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ESRI.ArcGIS.AnalysisTools;
using ESRI.ArcGIS.Carto;
using ESRI.ArcGIS.Controls;
using ESRI.ArcGIS.Geoprocessing;
using ESRI.ArcGIS.Geoprocessor;

namespace GISDevolopClassWork01.GeoProcessor.GpExecuteForms
{
    public partial class IntersectAnalysisForm : Form
    {
        public IntersectAnalysisForm(AxMapControl objectMapControl, List<IFeatureLayer> featureLayers)
        {
            InitializeComponent();

            List<IFeatureLayer> featureLayers1 = new List<IFeatureLayer>(featureLayers);
            List<IFeatureLayer> featureLayers2 = new List<IFeatureLayer>(featureLayers);

            objectLayers1ComboBox.DataSource = featureLayers1;
            objectLayers1ComboBox.DisplayMember = "Name";

            objectLayers2ComboBox.DataSource = featureLayers2;
            objectLayers2ComboBox.DisplayMember = "Name";

            mapControl = objectMapControl;

            joinAttributesComboBox.SelectedIndex = 0;
            outputTypeComboBox.SelectedIndex = 0;

            initStateUIAction();
        }

        private void initStateUIAction()
        {
            statusToolStripProgressBar.Style = ProgressBarStyle.Continuous;
            statusToolStripProgressBar.Value = 0;

            messageToolStripStatusLabel.Text = "准备就绪";
        }

        private void processRunningStateUIAction()
        {
            statusToolStripProgressBar.Style = ProgressBarStyle.Marquee;
            cancelButton.Enabled = false;
            configParamsPanel.Enabled = false;
            messageToolStripStatusLabel.Text = "正在处理";
        }

        private void processSuccessStateUIAction()
        {
            if (DoAddToMap)
            {
                Form1.AddShapeFileToMapControl(mapControl, OutputFeaturePath);
            }

            statusToolStripProgressBar.Style = ProgressBarStyle.Continuous;
            statusToolStripProgressBar.Value = 100;
            messageToolStripStatusLabel.Text = "相交构建完成";
            configParamsPanel.Enabled = true;
        }

        private void processFailureStateUIAction()
        {
            statusToolStripProgressBar.Style = ProgressBarStyle.Continuous;
            statusToolStripProgressBar.Value = 0;
            messageToolStripStatusLabel.Text = "相交构建失败";
            configParamsPanel.Enabled = true;
        }

        AxMapControl mapControl;

        public string OutputFeaturePath => outputFeatureTextBox.Text;
        public string OutputType => outputTypeComboBox.SelectedItem.ToString();
        public string JoinAttributes => joinAttributesComboBox.SelectedItem.ToString();

        public bool DoAddToMap => doAddToMapControlCheckBox.Checked;

        private void selectOutputPathButton_Click(object sender, EventArgs e)
        {
            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                string outputFilePath = saveFileDialog.FileName;

                outputFeatureTextBox.Text = outputFilePath;
            }
        }

        private Task gpTask;

        private void confirmButton_Click(object sender, EventArgs e)
        {
            Geoprocessor gp = new Geoprocessor();
            gp.OverwriteOutput = true;

            Intersect intersect = new Intersect();

            IGpValueTableObject gpValueTableObject = new GpValueTableObjectClass();
            gpValueTableObject.SetColumns(2);
            object row1 = (objectLayers1ComboBox.SelectedItem as IFeatureLayer).FeatureClass;
            object row2 = (objectLayers2ComboBox.SelectedItem as IFeatureLayer).FeatureClass;
            gpValueTableObject.AddRow(ref row1);
            gpValueTableObject.AddRow(ref row2);

            intersect.in_features = gpValueTableObject;
            intersect.out_feature_class = OutputFeaturePath;
            intersect.join_attributes = JoinAttributes;
            intersect.output_type = OutputType;

            gpTask = new Task(() =>
            {
                Stopwatch stopwatch = Stopwatch.StartNew();
                try
                {
                    gp.Execute(intersect, null);

                    notifyIcon.ShowBalloonTip(1000, "轻GIS", "相交构建完成，已用时" + stopwatch.ElapsedMilliseconds / 1000 + "秒", ToolTipIcon.Info);

                    Invoke(new Action(processSuccessStateUIAction));
                }
                catch (Exception exception)
                {
                    MessageBox.Show("相交构建失败，错误信息：" + exception);

                    Invoke(new Action(processFailureStateUIAction));
                }
            });

            gpTask.Start();
            processRunningStateUIAction();
        }

        private void cancelButton_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void IntersectAnalysisForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (gpTask != null && !gpTask.IsCompleted)
            {
                MessageBox.Show("正在处理中，暂时无法关闭窗口");
                e.Cancel = true;
            }
        }
    }
}
