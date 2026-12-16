using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using ESRI.ArcGIS.Controls;
using ESRI.ArcGIS.Geoprocessor;
using GISDevolopClassWork01.GeoProcessor.GpData;
using Buffer = ESRI.ArcGIS.AnalysisTools.Buffer;

namespace GISDevolopClassWork01
{
    public partial class BufferAnalysisForm : Form
    {
        public BufferAnalysisForm(AxMapControl objectMapControl)
        {
            InitializeComponent();

            mapControl = objectMapControl;

            initOptionsComboBox();

            initStateUIAction();
        }

        private void initOptionsComboBox()
        {
            lineSideComboBox.DataSource = BufferAnalysisOptionsData.LineSide;
            lineSideComboBox.DisplayMember = "Description";
            lineSideComboBox.ValueMember = "ParamString";

            lineEndTypeComboBox.DataSource = BufferAnalysisOptionsData.LineEndType;
            lineEndTypeComboBox.DisplayMember = "Description";
            lineEndTypeComboBox.ValueMember = "ParamString";

            methodComboBox.DataSource = BufferAnalysisOptionsData.Method;
            methodComboBox.DisplayMember = "Description";
            methodComboBox.ValueMember = "ParamString";

            dissolveOptionComboBox.DataSource = BufferAnalysisOptionsData.DissolveOption;
            dissolveOptionComboBox.DisplayMember = "Description";
            dissolveOptionComboBox.ValueMember = "ParamString";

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
            messageToolStripStatusLabel.Text = "缓冲区构建完成";
            configParamsPanel.Enabled = true;
        }

        private void processFailureStateUIAction()
        {
            statusToolStripProgressBar.Style = ProgressBarStyle.Continuous;
            statusToolStripProgressBar.Value = 0;
            messageToolStripStatusLabel.Text = "缓冲区构建失败";
            configParamsPanel.Enabled = true;
        }

        AxMapControl mapControl;

        private string fileName = "";
        private string inputFileFolder = "";

        //private string inputFeaturePath;
        public string InputFeaturePath => inputFeatureComboBox.Text;

        //private string outputFeaturePath;
        public string OutputFeaturePath => outputFeatureTextBox.Text;

        public string BufferDistance => bufferDistanceTextBox.Text;

        public bool DoAddToMap => doAddToMapControlCheckBox.Checked;

        private Task bufferTask;

        public class BufferThreadParams
        {
            public string input { get; set; }
            public string output { get; set; }
            public string dist { get; set; }
            public bool isDisplay { get; set; }
            public AxMapControl objcetMaxControl { get; set; }
            public string line_side { get; set; }
            public string line_end_type { get; set; }
            public string dissolve_option { get; set; }
            public string method { get; set; }
        }

        private string createUniqueFilePath(string expectedPathWithoutExtension, string extensionName)
        {
            int existTime = 0;
            while (File.Exists(expectedPathWithoutExtension + extensionName))
            {
                existTime++;
                if (existTime != 1)
                {
                    expectedPathWithoutExtension = expectedPathWithoutExtension.Substring(0, expectedPathWithoutExtension.LastIndexOf('_')) + "_" + existTime;
                }
                else
                {
                    expectedPathWithoutExtension = expectedPathWithoutExtension + "_" + existTime;
                }
            }

            return expectedPathWithoutExtension + extensionName;
        }

        private void selectInputFileButton_Click(object sender, EventArgs e)
        {
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                string filePath = openFileDialog.FileName;
                inputFeatureComboBox.Text = filePath;

                fileName = Path.GetFileName(filePath);
                inputFileFolder = Path.GetDirectoryName(filePath);
            }
        }

        private void selectOutputPathButton_Click(object sender, EventArgs e)
        {
            if (inputFileFolder != "")
            {
                folderBrowserDialog.SelectedPath = inputFileFolder;
            }

            if (folderBrowserDialog.ShowDialog()== DialogResult.OK)
            {
                string dialogPath = folderBrowserDialog.SelectedPath;
                if (fileName != "")
                {
                    outputFeatureTextBox.Text =
                        createUniqueFilePath(dialogPath + @"\" + fileName.Split('.')[0] + "_Buffered", ".shp");
                }
                else
                {
                    outputFeatureTextBox.Text = createUniqueFilePath(dialogPath + @"\NewFile" + "_Buffered", ".shp");

                }
            }
        }

        private void confirmButton_Click(object sender, EventArgs e)
        {
            BufferThreadParams bufferThreadParams = new BufferThreadParams
            {
                input = InputFeaturePath,
                output = OutputFeaturePath,
                dist = BufferDistance,
                isDisplay = DoAddToMap,
                objcetMaxControl = mapControl,
                line_side = (string)lineSideComboBox.SelectedValue,
                line_end_type = (string)lineEndTypeComboBox.SelectedValue,
                dissolve_option = (string)dissolveOptionComboBox.SelectedValue,
                method = (string)methodComboBox.SelectedValue
            };

            bufferTask = new Task(() =>
            {
                Stopwatch stopwatch = Stopwatch.StartNew();
                Geoprocessor gp = new Geoprocessor();
                Buffer bufferTool = new Buffer();

                bufferTool.in_features = bufferThreadParams.input;
                bufferTool.out_feature_class = bufferThreadParams.output;
                bufferTool.buffer_distance_or_field = bufferThreadParams.dist;
                bufferTool.line_side = bufferThreadParams.line_side;
                bufferTool.line_end_type = bufferThreadParams.line_end_type;
                bufferTool.dissolve_option = bufferThreadParams.dissolve_option;
                bufferTool.method = bufferTool.method;

                gp.OverwriteOutput = true;

                try
                {
                    gp.Execute(bufferTool, null);

                    if (bufferThreadParams.isDisplay)
                    {
                        Form1.AddShapeFileToMapControl(bufferThreadParams.objcetMaxControl, bufferThreadParams.output);
                    }
                    
                    notifyIcon.ShowBalloonTip(1000, "轻GIS", "缓冲区构建完成，已用时" + stopwatch.ElapsedMilliseconds / 1000 + "秒", ToolTipIcon.Info);

                    Invoke(new Action(processSuccessStateUIAction));
                }
                catch (Exception exception)
                {
                    MessageBox.Show("缓冲区构建失败，错误信息：" + exception);

                    Invoke(new Action(processFailureStateUIAction));
                }
            });

            bufferTask.Start();
            processRunningStateUIAction();

            //notifyIcon.ShowBalloonTip(1000, "轻GIS", "缓冲区分析开始", ToolTipIcon.Info);

            /*Thread thread = new Thread(bufferTest);
            thread.IsBackground = true;
            thread.Start(bufferThreadParams);*/

            //DialogResult = DialogResult.OK;
            //Close();
        }


        private void bufferTest(object param)
        {
            Stopwatch stopwatch = Stopwatch.StartNew();
            Geoprocessor geoprocessor = new Geoprocessor();
            Buffer bufferTool = new Buffer();

            BufferThreadParams bufferThreadParams = param as BufferThreadParams;

            bufferTool.in_features = bufferThreadParams.input;
            bufferTool.out_feature_class = bufferThreadParams.output;
            bufferTool.buffer_distance_or_field = bufferThreadParams.dist;

            geoprocessor.OverwriteOutput = true;
            geoprocessor.Execute(bufferTool, null);

            if (bufferThreadParams.isDisplay)
            {
                Form1.AddShapeFileToMapControl(bufferThreadParams.objcetMaxControl, bufferThreadParams.output);
            }

            MessageBox.Show("缓冲区构建完成，已用时" + stopwatch.ElapsedMilliseconds / 1000 + "秒");
        }

        private void cancelButton_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void BufferAnalysisConfigForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (bufferTask != null && !bufferTask.IsCompleted)
            {
                MessageBox.Show("正在处理中，暂时无法关闭窗口");
                e.Cancel = true;
            }
        }
    }
}
