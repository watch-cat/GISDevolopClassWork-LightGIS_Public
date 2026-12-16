using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ESRI.ArcGIS.esriSystem;
using ESRI.ArcGIS.Geodatabase;
using ESRI.ArcGIS.Geoprocessor;
using ESRI.ArcGIS.SpatialAnalystTools;

namespace GISDevolopClassWork01.GeoProcessor.GpExecuteForms
{
    public partial class BlockStatisticsForm : Form
    {
        public BlockStatisticsForm()
        {
            InitializeComponent();

            initStateUIAction();
            neighbourhoodTypeComboBox.SelectedIndex = 0;
            statisticsTypeComboBox.SelectedIndex = 0;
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
            statusToolStripProgressBar.Style = ProgressBarStyle.Continuous;
            statusToolStripProgressBar.Value = 100;
            messageToolStripStatusLabel.Text = "块统计完成";
            configParamsPanel.Enabled = true;
        }

        private void processFailureStateUIAction()
        {
            statusToolStripProgressBar.Style = ProgressBarStyle.Continuous;
            statusToolStripProgressBar.Value = 0;
            messageToolStripStatusLabel.Text = "块统计失败";
            configParamsPanel.Enabled = true;
        }

        public string InputFeaturePath => inputFeatureTextBox.Text;
        public string OutputFeaturePath => outputFeatureTextBox.Text;
        public string StatisticsType => statisticsTypeComboBox.SelectedItem.ToString();

        public string IgnoreNoData
        {
            get
            {
                if (ignoreNoDataCheckBox.Checked) return "True";
                else return "False";
            }
        }

        private string fileName = "";
        private string inputFileFolder = "";

        private Task gpTask;

        private void selectInputFileButton_Click(object sender, EventArgs e)
        {
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                string inputFilePath = openFileDialog.FileName;
                inputFeatureTextBox.Text = inputFilePath;

                fileName = Path.GetFileName(inputFilePath);
                inputFileFolder = Path.GetDirectoryName(inputFilePath);
            }
        }

        private void selectOutputPathButton_Click(object sender, EventArgs e)
        {
            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                string outputFilePath = saveFileDialog.FileName;

                outputFeatureTextBox.Text = outputFilePath;
            }
        }

        private void confirmButton_Click(object sender, EventArgs e)
        {
            Geoprocessor gp = new Geoprocessor();
            gp.OverwriteOutput = true;

            BlockStatistics blockStatistics = new BlockStatistics();

            blockStatistics.in_raster = InputFeaturePath;
            blockStatistics.out_raster = OutputFeaturePath;
            blockStatistics.ignore_nodata = IgnoreNoData;
            blockStatistics.statistics_type = StatisticsType;

            gpTask = new Task(() =>
            {
                Stopwatch stopwatch = Stopwatch.StartNew();
                try
                {
                    gp.Execute(blockStatistics, null);

                    notifyIcon.ShowBalloonTip(1000, "轻GIS", "块统计完成，已用时" + stopwatch.ElapsedMilliseconds / 1000 + "秒", ToolTipIcon.Info);

                    Invoke(new Action(processSuccessStateUIAction));
                }
                catch (Exception exception)
                {
                    MessageBox.Show("块统计失败，错误信息：" + exception);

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

        private void BlockStatisticsForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (gpTask != null && !gpTask.IsCompleted)
            {
                MessageBox.Show("正在处理中，暂时无法关闭窗口");
                e.Cancel = true;
            }
        }
    }
}
