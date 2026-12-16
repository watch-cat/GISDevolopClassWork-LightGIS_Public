
namespace GISDevolopClassWork01
{
    partial class BufferAnalysisForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(BufferAnalysisForm));
            this.cancelButton = new System.Windows.Forms.Button();
            this.confirmButton = new System.Windows.Forms.Button();
            this.openFileDialog = new System.Windows.Forms.OpenFileDialog();
            this.folderBrowserDialog = new System.Windows.Forms.FolderBrowserDialog();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.statusToolStripProgressBar = new System.Windows.Forms.ToolStripProgressBar();
            this.messageToolStripStatusLabel = new System.Windows.Forms.ToolStripStatusLabel();
            this.notifyIcon = new System.Windows.Forms.NotifyIcon(this.components);
            this.saveFileDialog = new System.Windows.Forms.SaveFileDialog();
            this.configParamsPanel = new System.Windows.Forms.Panel();
            this.dissolveOptionComboBox = new System.Windows.Forms.ComboBox();
            this.label9 = new System.Windows.Forms.Label();
            this.methodComboBox = new System.Windows.Forms.ComboBox();
            this.label8 = new System.Windows.Forms.Label();
            this.lineEndTypeComboBox = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.lineSideComboBox = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.comboBox2 = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.distanceFieldRadioButton = new System.Windows.Forms.RadioButton();
            this.distanceTextRadioButton = new System.Windows.Forms.RadioButton();
            this.linearUnitModeRadioButton = new System.Windows.Forms.RadioButton();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.doAddToMapControlCheckBox = new System.Windows.Forms.CheckBox();
            this.bufferDistanceTextBox = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.selectOutputPathButton = new System.Windows.Forms.Button();
            this.outputFeatureTextBox = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.selectInputFileButton = new System.Windows.Forms.Button();
            this.radioButton2 = new System.Windows.Forms.RadioButton();
            this.mapInputRadioButton = new System.Windows.Forms.RadioButton();
            this.inputFeatureComboBox = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.statusStrip.SuspendLayout();
            this.configParamsPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // cancelButton
            // 
            this.cancelButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.cancelButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.cancelButton.Location = new System.Drawing.Point(684, 512);
            this.cancelButton.Name = "cancelButton";
            this.cancelButton.Size = new System.Drawing.Size(92, 32);
            this.cancelButton.TabIndex = 12;
            this.cancelButton.Text = "取消";
            this.cancelButton.UseVisualStyleBackColor = true;
            this.cancelButton.Click += new System.EventHandler(this.cancelButton_Click);
            // 
            // confirmButton
            // 
            this.confirmButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.confirmButton.Location = new System.Drawing.Point(584, 512);
            this.confirmButton.Name = "confirmButton";
            this.confirmButton.Size = new System.Drawing.Size(94, 32);
            this.confirmButton.TabIndex = 11;
            this.confirmButton.Text = "运行";
            this.confirmButton.UseVisualStyleBackColor = true;
            this.confirmButton.Click += new System.EventHandler(this.confirmButton_Click);
            // 
            // openFileDialog
            // 
            this.openFileDialog.Filter = "矢量图形文件(*.shp)|*.shp";
            // 
            // statusStrip
            // 
            this.statusStrip.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.statusToolStripProgressBar,
            this.messageToolStripStatusLabel});
            this.statusStrip.Location = new System.Drawing.Point(0, 547);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Size = new System.Drawing.Size(782, 26);
            this.statusStrip.TabIndex = 18;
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
            // notifyIcon
            // 
            this.notifyIcon.Icon = ((System.Drawing.Icon)(resources.GetObject("notifyIcon.Icon")));
            this.notifyIcon.Text = "缓冲区分析后台";
            this.notifyIcon.Visible = true;
            // 
            // configParamsPanel
            // 
            this.configParamsPanel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.configParamsPanel.Controls.Add(this.dissolveOptionComboBox);
            this.configParamsPanel.Controls.Add(this.label9);
            this.configParamsPanel.Controls.Add(this.methodComboBox);
            this.configParamsPanel.Controls.Add(this.label8);
            this.configParamsPanel.Controls.Add(this.lineEndTypeComboBox);
            this.configParamsPanel.Controls.Add(this.label7);
            this.configParamsPanel.Controls.Add(this.lineSideComboBox);
            this.configParamsPanel.Controls.Add(this.label6);
            this.configParamsPanel.Controls.Add(this.comboBox2);
            this.configParamsPanel.Controls.Add(this.label5);
            this.configParamsPanel.Controls.Add(this.distanceFieldRadioButton);
            this.configParamsPanel.Controls.Add(this.distanceTextRadioButton);
            this.configParamsPanel.Controls.Add(this.linearUnitModeRadioButton);
            this.configParamsPanel.Controls.Add(this.comboBox1);
            this.configParamsPanel.Controls.Add(this.doAddToMapControlCheckBox);
            this.configParamsPanel.Controls.Add(this.bufferDistanceTextBox);
            this.configParamsPanel.Controls.Add(this.label3);
            this.configParamsPanel.Controls.Add(this.selectOutputPathButton);
            this.configParamsPanel.Controls.Add(this.outputFeatureTextBox);
            this.configParamsPanel.Controls.Add(this.label2);
            this.configParamsPanel.Controls.Add(this.selectInputFileButton);
            this.configParamsPanel.Controls.Add(this.radioButton2);
            this.configParamsPanel.Controls.Add(this.mapInputRadioButton);
            this.configParamsPanel.Controls.Add(this.inputFeatureComboBox);
            this.configParamsPanel.Controls.Add(this.label1);
            this.configParamsPanel.Location = new System.Drawing.Point(0, 0);
            this.configParamsPanel.Name = "configParamsPanel";
            this.configParamsPanel.Size = new System.Drawing.Size(782, 428);
            this.configParamsPanel.TabIndex = 33;
            // 
            // dissolveOptionComboBox
            // 
            this.dissolveOptionComboBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dissolveOptionComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.dissolveOptionComboBox.FormattingEnabled = true;
            this.dissolveOptionComboBox.Location = new System.Drawing.Point(125, 344);
            this.dissolveOptionComboBox.Name = "dissolveOptionComboBox";
            this.dissolveOptionComboBox.Size = new System.Drawing.Size(519, 23);
            this.dissolveOptionComboBox.TabIndex = 57;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(10, 347);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(67, 15);
            this.label9.TabIndex = 56;
            this.label9.Text = "融合类型";
            // 
            // methodComboBox
            // 
            this.methodComboBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.methodComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.methodComboBox.FormattingEnabled = true;
            this.methodComboBox.Location = new System.Drawing.Point(125, 301);
            this.methodComboBox.Name = "methodComboBox";
            this.methodComboBox.Size = new System.Drawing.Size(519, 23);
            this.methodComboBox.TabIndex = 55;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(10, 304);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(52, 15);
            this.label8.TabIndex = 54;
            this.label8.Text = "方法：";
            // 
            // lineEndTypeComboBox
            // 
            this.lineEndTypeComboBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lineEndTypeComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.lineEndTypeComboBox.FormattingEnabled = true;
            this.lineEndTypeComboBox.Location = new System.Drawing.Point(125, 258);
            this.lineEndTypeComboBox.Name = "lineEndTypeComboBox";
            this.lineEndTypeComboBox.Size = new System.Drawing.Size(519, 23);
            this.lineEndTypeComboBox.TabIndex = 53;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(10, 261);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(82, 15);
            this.label7.TabIndex = 52;
            this.label7.Text = "末端类型：";
            // 
            // lineSideComboBox
            // 
            this.lineSideComboBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lineSideComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.lineSideComboBox.FormattingEnabled = true;
            this.lineSideComboBox.Location = new System.Drawing.Point(125, 215);
            this.lineSideComboBox.Name = "lineSideComboBox";
            this.lineSideComboBox.Size = new System.Drawing.Size(519, 23);
            this.lineSideComboBox.TabIndex = 51;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(10, 218);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(67, 15);
            this.label6.TabIndex = 50;
            this.label6.Text = "侧类型：";
            // 
            // comboBox2
            // 
            this.comboBox2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.comboBox2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox2.FormattingEnabled = true;
            this.comboBox2.Location = new System.Drawing.Point(125, 172);
            this.comboBox2.Name = "comboBox2";
            this.comboBox2.Size = new System.Drawing.Size(519, 23);
            this.comboBox2.TabIndex = 49;
            this.comboBox2.Visible = false;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(10, 175);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(82, 15);
            this.label5.TabIndex = 48;
            this.label5.Text = "距离字段：";
            this.label5.Visible = false;
            // 
            // distanceFieldRadioButton
            // 
            this.distanceFieldRadioButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.distanceFieldRadioButton.AutoSize = true;
            this.distanceFieldRadioButton.Location = new System.Drawing.Point(406, 147);
            this.distanceFieldRadioButton.Name = "distanceFieldRadioButton";
            this.distanceFieldRadioButton.Size = new System.Drawing.Size(88, 19);
            this.distanceFieldRadioButton.TabIndex = 47;
            this.distanceFieldRadioButton.TabStop = true;
            this.distanceFieldRadioButton.Text = "距离字段";
            this.distanceFieldRadioButton.UseVisualStyleBackColor = true;
            this.distanceFieldRadioButton.Visible = false;
            // 
            // distanceTextRadioButton
            // 
            this.distanceTextRadioButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.distanceTextRadioButton.AutoSize = true;
            this.distanceTextRadioButton.Location = new System.Drawing.Point(644, 147);
            this.distanceTextRadioButton.Name = "distanceTextRadioButton";
            this.distanceTextRadioButton.Size = new System.Drawing.Size(88, 19);
            this.distanceTextRadioButton.TabIndex = 46;
            this.distanceTextRadioButton.TabStop = true;
            this.distanceTextRadioButton.Text = "距离文本";
            this.distanceTextRadioButton.UseVisualStyleBackColor = true;
            this.distanceTextRadioButton.Visible = false;
            // 
            // linearUnitModeRadioButton
            // 
            this.linearUnitModeRadioButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.linearUnitModeRadioButton.AutoSize = true;
            this.linearUnitModeRadioButton.Location = new System.Drawing.Point(520, 147);
            this.linearUnitModeRadioButton.Name = "linearUnitModeRadioButton";
            this.linearUnitModeRadioButton.Size = new System.Drawing.Size(88, 19);
            this.linearUnitModeRadioButton.TabIndex = 45;
            this.linearUnitModeRadioButton.TabStop = true;
            this.linearUnitModeRadioButton.Text = "线性单位";
            this.linearUnitModeRadioButton.UseVisualStyleBackColor = true;
            this.linearUnitModeRadioButton.Visible = false;
            // 
            // comboBox1
            // 
            this.comboBox1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.comboBox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Location = new System.Drawing.Point(650, 116);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(121, 23);
            this.comboBox1.TabIndex = 44;
            this.comboBox1.Visible = false;
            // 
            // doAddToMapControlCheckBox
            // 
            this.doAddToMapControlCheckBox.AutoSize = true;
            this.doAddToMapControlCheckBox.Checked = true;
            this.doAddToMapControlCheckBox.CheckState = System.Windows.Forms.CheckState.Checked;
            this.doAddToMapControlCheckBox.Location = new System.Drawing.Point(13, 385);
            this.doAddToMapControlCheckBox.Name = "doAddToMapControlCheckBox";
            this.doAddToMapControlCheckBox.Size = new System.Drawing.Size(179, 19);
            this.doAddToMapControlCheckBox.TabIndex = 43;
            this.doAddToMapControlCheckBox.Text = "完成后添加到地图文档";
            this.doAddToMapControlCheckBox.UseVisualStyleBackColor = true;
            // 
            // bufferDistanceTextBox
            // 
            this.bufferDistanceTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.bufferDistanceTextBox.Location = new System.Drawing.Point(125, 116);
            this.bufferDistanceTextBox.Name = "bufferDistanceTextBox";
            this.bufferDistanceTextBox.Size = new System.Drawing.Size(519, 25);
            this.bufferDistanceTextBox.TabIndex = 42;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(10, 119);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(82, 15);
            this.label3.TabIndex = 41;
            this.label3.Text = "缓冲距离：";
            // 
            // selectOutputPathButton
            // 
            this.selectOutputPathButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.selectOutputPathButton.Location = new System.Drawing.Point(650, 74);
            this.selectOutputPathButton.Name = "selectOutputPathButton";
            this.selectOutputPathButton.Size = new System.Drawing.Size(118, 30);
            this.selectOutputPathButton.TabIndex = 40;
            this.selectOutputPathButton.Text = "选择存储路径";
            this.selectOutputPathButton.UseVisualStyleBackColor = true;
            this.selectOutputPathButton.Click += new System.EventHandler(this.selectOutputPathButton_Click);
            // 
            // outputFeatureTextBox
            // 
            this.outputFeatureTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.outputFeatureTextBox.Location = new System.Drawing.Point(125, 79);
            this.outputFeatureTextBox.Name = "outputFeatureTextBox";
            this.outputFeatureTextBox.Size = new System.Drawing.Size(519, 25);
            this.outputFeatureTextBox.TabIndex = 39;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(10, 82);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(97, 15);
            this.label2.TabIndex = 38;
            this.label2.Text = "输出要素类：";
            // 
            // selectInputFileButton
            // 
            this.selectInputFileButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.selectInputFileButton.Location = new System.Drawing.Point(650, 38);
            this.selectInputFileButton.Name = "selectInputFileButton";
            this.selectInputFileButton.Size = new System.Drawing.Size(118, 30);
            this.selectInputFileButton.TabIndex = 37;
            this.selectInputFileButton.Text = "选择输入文件";
            this.selectInputFileButton.UseVisualStyleBackColor = true;
            this.selectInputFileButton.Click += new System.EventHandler(this.selectInputFileButton_Click);
            // 
            // radioButton2
            // 
            this.radioButton2.AutoSize = true;
            this.radioButton2.Checked = true;
            this.radioButton2.Location = new System.Drawing.Point(266, 13);
            this.radioButton2.Name = "radioButton2";
            this.radioButton2.Size = new System.Drawing.Size(103, 19);
            this.radioButton2.TabIndex = 36;
            this.radioButton2.TabStop = true;
            this.radioButton2.Text = "从文件输入";
            this.radioButton2.UseVisualStyleBackColor = true;
            this.radioButton2.Visible = false;
            // 
            // mapInputRadioButton
            // 
            this.mapInputRadioButton.AutoSize = true;
            this.mapInputRadioButton.Location = new System.Drawing.Point(125, 13);
            this.mapInputRadioButton.Name = "mapInputRadioButton";
            this.mapInputRadioButton.Size = new System.Drawing.Size(103, 19);
            this.mapInputRadioButton.TabIndex = 35;
            this.mapInputRadioButton.Text = "从图层输入";
            this.mapInputRadioButton.UseVisualStyleBackColor = true;
            this.mapInputRadioButton.Visible = false;
            // 
            // inputFeatureComboBox
            // 
            this.inputFeatureComboBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.inputFeatureComboBox.FormattingEnabled = true;
            this.inputFeatureComboBox.Location = new System.Drawing.Point(125, 43);
            this.inputFeatureComboBox.Name = "inputFeatureComboBox";
            this.inputFeatureComboBox.Size = new System.Drawing.Size(519, 23);
            this.inputFeatureComboBox.TabIndex = 34;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(10, 46);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(97, 15);
            this.label1.TabIndex = 33;
            this.label1.Text = "输入要素类：";
            // 
            // BufferAnalysisForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(782, 573);
            this.Controls.Add(this.statusStrip);
            this.Controls.Add(this.cancelButton);
            this.Controls.Add(this.confirmButton);
            this.Controls.Add(this.configParamsPanel);
            this.MinimumSize = new System.Drawing.Size(800, 620);
            this.Name = "BufferAnalysisForm";
            this.Text = "缓冲区分析 - 轻GIS";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.BufferAnalysisConfigForm_FormClosing);
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.configParamsPanel.ResumeLayout(false);
            this.configParamsPanel.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button cancelButton;
        private System.Windows.Forms.Button confirmButton;
        private System.Windows.Forms.OpenFileDialog openFileDialog;
        private System.Windows.Forms.FolderBrowserDialog folderBrowserDialog;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel messageToolStripStatusLabel;
        private System.Windows.Forms.ToolStripProgressBar statusToolStripProgressBar;
        private System.Windows.Forms.NotifyIcon notifyIcon;
        private System.Windows.Forms.SaveFileDialog saveFileDialog;
        private System.Windows.Forms.Panel configParamsPanel;
        private System.Windows.Forms.ComboBox dissolveOptionComboBox;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.ComboBox methodComboBox;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.ComboBox lineEndTypeComboBox;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.ComboBox lineSideComboBox;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox comboBox2;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.RadioButton distanceFieldRadioButton;
        private System.Windows.Forms.RadioButton distanceTextRadioButton;
        private System.Windows.Forms.RadioButton linearUnitModeRadioButton;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.CheckBox doAddToMapControlCheckBox;
        private System.Windows.Forms.TextBox bufferDistanceTextBox;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button selectOutputPathButton;
        private System.Windows.Forms.TextBox outputFeatureTextBox;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button selectInputFileButton;
        private System.Windows.Forms.RadioButton radioButton2;
        private System.Windows.Forms.RadioButton mapInputRadioButton;
        private System.Windows.Forms.ComboBox inputFeatureComboBox;
        private System.Windows.Forms.Label label1;
    }
}