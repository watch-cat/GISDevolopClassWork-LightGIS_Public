
namespace GISDevolopClassWork01.GeoProcessor.GpExecuteForms
{
    partial class BlockStatisticsForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(BlockStatisticsForm));
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.statusToolStripProgressBar = new System.Windows.Forms.ToolStripProgressBar();
            this.messageToolStripStatusLabel = new System.Windows.Forms.ToolStripStatusLabel();
            this.cancelButton = new System.Windows.Forms.Button();
            this.confirmButton = new System.Windows.Forms.Button();
            this.configParamsPanel = new System.Windows.Forms.Panel();
            this.ignoreNoDataCheckBox = new System.Windows.Forms.CheckBox();
            this.statisticsTypeComboBox = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.radioButton2 = new System.Windows.Forms.RadioButton();
            this.radioButton1 = new System.Windows.Forms.RadioButton();
            this.label7 = new System.Windows.Forms.Label();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.neighbourhoodTypeComboBox = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.inputFeatureTextBox = new System.Windows.Forms.TextBox();
            this.selectOutputPathButton = new System.Windows.Forms.Button();
            this.outputFeatureTextBox = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.selectInputFileButton = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.openFileDialog = new System.Windows.Forms.OpenFileDialog();
            this.saveFileDialog = new System.Windows.Forms.SaveFileDialog();
            this.notifyIcon = new System.Windows.Forms.NotifyIcon(this.components);
            this.statusStrip.SuspendLayout();
            this.configParamsPanel.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // statusStrip
            // 
            this.statusStrip.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.statusToolStripProgressBar,
            this.messageToolStripStatusLabel});
            this.statusStrip.Location = new System.Drawing.Point(0, 424);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Size = new System.Drawing.Size(800, 26);
            this.statusStrip.TabIndex = 21;
            this.statusStrip.Text = "statusStrip1";
            // 
            // statusToolStripProgressBar
            // 
            this.statusToolStripProgressBar.MarqueeAnimationSpeed = 20;
            this.statusToolStripProgressBar.Name = "statusToolStripProgressBar";
            this.statusToolStripProgressBar.Size = new System.Drawing.Size(160, 18);
            this.statusToolStripProgressBar.Style = System.Windows.Forms.ProgressBarStyle.Continuous;
            // 
            // messageToolStripStatusLabel
            // 
            this.messageToolStripStatusLabel.Name = "messageToolStripStatusLabel";
            this.messageToolStripStatusLabel.Size = new System.Drawing.Size(159, 20);
            this.messageToolStripStatusLabel.Text = "这里是运行产生的消息";
            // 
            // cancelButton
            // 
            this.cancelButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.cancelButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.cancelButton.Location = new System.Drawing.Point(701, 389);
            this.cancelButton.Name = "cancelButton";
            this.cancelButton.Size = new System.Drawing.Size(92, 32);
            this.cancelButton.TabIndex = 20;
            this.cancelButton.Text = "取消";
            this.cancelButton.UseVisualStyleBackColor = true;
            this.cancelButton.Click += new System.EventHandler(this.cancelButton_Click);
            // 
            // confirmButton
            // 
            this.confirmButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.confirmButton.Location = new System.Drawing.Point(601, 389);
            this.confirmButton.Name = "confirmButton";
            this.confirmButton.Size = new System.Drawing.Size(94, 32);
            this.confirmButton.TabIndex = 19;
            this.confirmButton.Text = "运行";
            this.confirmButton.UseVisualStyleBackColor = true;
            this.confirmButton.Click += new System.EventHandler(this.confirmButton_Click);
            // 
            // configParamsPanel
            // 
            this.configParamsPanel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.configParamsPanel.Controls.Add(this.ignoreNoDataCheckBox);
            this.configParamsPanel.Controls.Add(this.statisticsTypeComboBox);
            this.configParamsPanel.Controls.Add(this.label4);
            this.configParamsPanel.Controls.Add(this.groupBox1);
            this.configParamsPanel.Controls.Add(this.neighbourhoodTypeComboBox);
            this.configParamsPanel.Controls.Add(this.label3);
            this.configParamsPanel.Controls.Add(this.inputFeatureTextBox);
            this.configParamsPanel.Controls.Add(this.selectOutputPathButton);
            this.configParamsPanel.Controls.Add(this.outputFeatureTextBox);
            this.configParamsPanel.Controls.Add(this.label2);
            this.configParamsPanel.Controls.Add(this.selectInputFileButton);
            this.configParamsPanel.Controls.Add(this.label1);
            this.configParamsPanel.Location = new System.Drawing.Point(0, 1);
            this.configParamsPanel.Name = "configParamsPanel";
            this.configParamsPanel.Size = new System.Drawing.Size(800, 382);
            this.configParamsPanel.TabIndex = 22;
            // 
            // ignoreNoDataCheckBox
            // 
            this.ignoreNoDataCheckBox.AutoSize = true;
            this.ignoreNoDataCheckBox.Checked = true;
            this.ignoreNoDataCheckBox.CheckState = System.Windows.Forms.CheckState.Checked;
            this.ignoreNoDataCheckBox.Location = new System.Drawing.Point(15, 325);
            this.ignoreNoDataCheckBox.Name = "ignoreNoDataCheckBox";
            this.ignoreNoDataCheckBox.Size = new System.Drawing.Size(167, 19);
            this.ignoreNoDataCheckBox.TabIndex = 52;
            this.ignoreNoDataCheckBox.Text = "在计算中忽略NoData";
            this.ignoreNoDataCheckBox.UseVisualStyleBackColor = true;
            // 
            // statisticsTypeComboBox
            // 
            this.statisticsTypeComboBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.statisticsTypeComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.statisticsTypeComboBox.FormattingEnabled = true;
            this.statisticsTypeComboBox.Items.AddRange(new object[] {
            "MEAN",
            "MAJORITY",
            "MAXIMUM",
            "MEDIAN ",
            "MINIMUM",
            "MINORITY",
            "RANGE",
            "STD",
            "SUM",
            "VARIETY"});
            this.statisticsTypeComboBox.Location = new System.Drawing.Point(100, 296);
            this.statisticsTypeComboBox.Name = "statisticsTypeComboBox";
            this.statisticsTypeComboBox.Size = new System.Drawing.Size(564, 23);
            this.statisticsTypeComboBox.TabIndex = 51;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(12, 299);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(82, 15);
            this.label4.TabIndex = 50;
            this.label4.Text = "统计类型：";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.radioButton2);
            this.groupBox1.Controls.Add(this.radioButton1);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.textBox2);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.textBox1);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Location = new System.Drawing.Point(15, 133);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(337, 154);
            this.groupBox1.TabIndex = 49;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "邻域设置";
            // 
            // radioButton2
            // 
            this.radioButton2.AutoSize = true;
            this.radioButton2.Location = new System.Drawing.Point(175, 116);
            this.radioButton2.Name = "radioButton2";
            this.radioButton2.Size = new System.Drawing.Size(58, 19);
            this.radioButton2.TabIndex = 6;
            this.radioButton2.Text = "地图";
            this.radioButton2.UseVisualStyleBackColor = true;
            // 
            // radioButton1
            // 
            this.radioButton1.AutoSize = true;
            this.radioButton1.Checked = true;
            this.radioButton1.Location = new System.Drawing.Point(106, 116);
            this.radioButton1.Name = "radioButton1";
            this.radioButton1.Size = new System.Drawing.Size(58, 19);
            this.radioButton1.TabIndex = 5;
            this.radioButton1.TabStop = true;
            this.radioButton1.Text = "像元";
            this.radioButton1.UseVisualStyleBackColor = true;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(35, 118);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(52, 15);
            this.label7.TabIndex = 4;
            this.label7.Text = "单位：";
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(106, 75);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(127, 25);
            this.textBox2.TabIndex = 3;
            this.textBox2.Text = "3";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(35, 78);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(52, 15);
            this.label6.TabIndex = 2;
            this.label6.Text = "宽度：";
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(106, 39);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(127, 25);
            this.textBox1.TabIndex = 1;
            this.textBox1.Text = "3";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(35, 42);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(52, 15);
            this.label5.TabIndex = 0;
            this.label5.Text = "高度：";
            // 
            // neighbourhoodTypeComboBox
            // 
            this.neighbourhoodTypeComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.neighbourhoodTypeComboBox.FormattingEnabled = true;
            this.neighbourhoodTypeComboBox.Items.AddRange(new object[] {
            "矩形"});
            this.neighbourhoodTypeComboBox.Location = new System.Drawing.Point(100, 95);
            this.neighbourhoodTypeComboBox.Name = "neighbourhoodTypeComboBox";
            this.neighbourhoodTypeComboBox.Size = new System.Drawing.Size(121, 23);
            this.neighbourhoodTypeComboBox.TabIndex = 48;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(12, 98);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(82, 15);
            this.label3.TabIndex = 47;
            this.label3.Text = "邻域分析：";
            // 
            // inputFeatureTextBox
            // 
            this.inputFeatureTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.inputFeatureTextBox.Location = new System.Drawing.Point(100, 16);
            this.inputFeatureTextBox.Name = "inputFeatureTextBox";
            this.inputFeatureTextBox.Size = new System.Drawing.Size(564, 25);
            this.inputFeatureTextBox.TabIndex = 46;
            // 
            // selectOutputPathButton
            // 
            this.selectOutputPathButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.selectOutputPathButton.Location = new System.Drawing.Point(670, 47);
            this.selectOutputPathButton.Name = "selectOutputPathButton";
            this.selectOutputPathButton.Size = new System.Drawing.Size(118, 30);
            this.selectOutputPathButton.TabIndex = 45;
            this.selectOutputPathButton.Text = "选择存储路径";
            this.selectOutputPathButton.UseVisualStyleBackColor = true;
            this.selectOutputPathButton.Click += new System.EventHandler(this.selectOutputPathButton_Click);
            // 
            // outputFeatureTextBox
            // 
            this.outputFeatureTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.outputFeatureTextBox.Location = new System.Drawing.Point(100, 52);
            this.outputFeatureTextBox.Name = "outputFeatureTextBox";
            this.outputFeatureTextBox.Size = new System.Drawing.Size(564, 25);
            this.outputFeatureTextBox.TabIndex = 44;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 55);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(82, 15);
            this.label2.TabIndex = 43;
            this.label2.Text = "输出栅格：";
            // 
            // selectInputFileButton
            // 
            this.selectInputFileButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.selectInputFileButton.Location = new System.Drawing.Point(670, 11);
            this.selectInputFileButton.Name = "selectInputFileButton";
            this.selectInputFileButton.Size = new System.Drawing.Size(118, 30);
            this.selectInputFileButton.TabIndex = 42;
            this.selectInputFileButton.Text = "选择输入文件";
            this.selectInputFileButton.UseVisualStyleBackColor = true;
            this.selectInputFileButton.Click += new System.EventHandler(this.selectInputFileButton_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 19);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(82, 15);
            this.label1.TabIndex = 41;
            this.label1.Text = "输入栅格：";
            // 
            // notifyIcon
            // 
            this.notifyIcon.Icon = ((System.Drawing.Icon)(resources.GetObject("notifyIcon.Icon")));
            this.notifyIcon.Text = "notifyIcon";
            this.notifyIcon.Visible = true;
            // 
            // BlockStatisticsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.configParamsPanel);
            this.Controls.Add(this.statusStrip);
            this.Controls.Add(this.cancelButton);
            this.Controls.Add(this.confirmButton);
            this.Name = "BlockStatisticsForm";
            this.Text = "块统计 - 轻GIS";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.BlockStatisticsForm_FormClosing);
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.configParamsPanel.ResumeLayout(false);
            this.configParamsPanel.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripProgressBar statusToolStripProgressBar;
        private System.Windows.Forms.ToolStripStatusLabel messageToolStripStatusLabel;
        private System.Windows.Forms.Button cancelButton;
        private System.Windows.Forms.Button confirmButton;
        private System.Windows.Forms.Panel configParamsPanel;
        private System.Windows.Forms.Button selectOutputPathButton;
        private System.Windows.Forms.TextBox outputFeatureTextBox;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button selectInputFileButton;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox inputFeatureTextBox;
        private System.Windows.Forms.OpenFileDialog openFileDialog;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.ComboBox neighbourhoodTypeComboBox;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.CheckBox ignoreNoDataCheckBox;
        private System.Windows.Forms.ComboBox statisticsTypeComboBox;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.RadioButton radioButton2;
        private System.Windows.Forms.RadioButton radioButton1;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.SaveFileDialog saveFileDialog;
        private System.Windows.Forms.NotifyIcon notifyIcon;
    }
}