
namespace GISDevolopClassWork01.GeoProcessor.GpExecuteForms
{
    partial class IntersectAnalysisForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(IntersectAnalysisForm));
            this.configParamsPanel = new System.Windows.Forms.Panel();
            this.doAddToMapControlCheckBox = new System.Windows.Forms.CheckBox();
            this.outputTypeComboBox = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.joinAttributesComboBox = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.selectOutputPathButton = new System.Windows.Forms.Button();
            this.outputFeatureTextBox = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.statusToolStripProgressBar = new System.Windows.Forms.ToolStripProgressBar();
            this.messageToolStripStatusLabel = new System.Windows.Forms.ToolStripStatusLabel();
            this.cancelButton = new System.Windows.Forms.Button();
            this.confirmButton = new System.Windows.Forms.Button();
            this.openFileDialog = new System.Windows.Forms.OpenFileDialog();
            this.saveFileDialog = new System.Windows.Forms.SaveFileDialog();
            this.notifyIcon = new System.Windows.Forms.NotifyIcon(this.components);
            this.objectLayers2ComboBox = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.objectLayers1ComboBox = new System.Windows.Forms.ComboBox();
            this.label11 = new System.Windows.Forms.Label();
            this.configParamsPanel.SuspendLayout();
            this.statusStrip.SuspendLayout();
            this.SuspendLayout();
            // 
            // configParamsPanel
            // 
            this.configParamsPanel.Controls.Add(this.objectLayers2ComboBox);
            this.configParamsPanel.Controls.Add(this.label6);
            this.configParamsPanel.Controls.Add(this.objectLayers1ComboBox);
            this.configParamsPanel.Controls.Add(this.label11);
            this.configParamsPanel.Controls.Add(this.doAddToMapControlCheckBox);
            this.configParamsPanel.Controls.Add(this.outputTypeComboBox);
            this.configParamsPanel.Controls.Add(this.label4);
            this.configParamsPanel.Controls.Add(this.joinAttributesComboBox);
            this.configParamsPanel.Controls.Add(this.label5);
            this.configParamsPanel.Controls.Add(this.selectOutputPathButton);
            this.configParamsPanel.Controls.Add(this.outputFeatureTextBox);
            this.configParamsPanel.Controls.Add(this.label3);
            this.configParamsPanel.Location = new System.Drawing.Point(-2, 0);
            this.configParamsPanel.Name = "configParamsPanel";
            this.configParamsPanel.Size = new System.Drawing.Size(803, 384);
            this.configParamsPanel.TabIndex = 0;
            // 
            // doAddToMapControlCheckBox
            // 
            this.doAddToMapControlCheckBox.AutoSize = true;
            this.doAddToMapControlCheckBox.Checked = true;
            this.doAddToMapControlCheckBox.CheckState = System.Windows.Forms.CheckState.Checked;
            this.doAddToMapControlCheckBox.Location = new System.Drawing.Point(25, 299);
            this.doAddToMapControlCheckBox.Name = "doAddToMapControlCheckBox";
            this.doAddToMapControlCheckBox.Size = new System.Drawing.Size(179, 19);
            this.doAddToMapControlCheckBox.TabIndex = 54;
            this.doAddToMapControlCheckBox.Text = "完成后添加到地图文档";
            this.doAddToMapControlCheckBox.UseVisualStyleBackColor = true;
            // 
            // outputTypeComboBox
            // 
            this.outputTypeComboBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.outputTypeComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.outputTypeComboBox.FormattingEnabled = true;
            this.outputTypeComboBox.Items.AddRange(new object[] {
            "INPUT",
            "LINE",
            "POINT"});
            this.outputTypeComboBox.Location = new System.Drawing.Point(137, 245);
            this.outputTypeComboBox.Name = "outputTypeComboBox";
            this.outputTypeComboBox.Size = new System.Drawing.Size(519, 23);
            this.outputTypeComboBox.TabIndex = 53;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(22, 248);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(82, 15);
            this.label4.TabIndex = 52;
            this.label4.Text = "输出类型：";
            // 
            // joinAttributesComboBox
            // 
            this.joinAttributesComboBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.joinAttributesComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.joinAttributesComboBox.FormattingEnabled = true;
            this.joinAttributesComboBox.Items.AddRange(new object[] {
            "NO_FID",
            "ONLY_FID",
            "ALL"});
            this.joinAttributesComboBox.Location = new System.Drawing.Point(137, 187);
            this.joinAttributesComboBox.Name = "joinAttributesComboBox";
            this.joinAttributesComboBox.Size = new System.Drawing.Size(519, 23);
            this.joinAttributesComboBox.TabIndex = 51;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(22, 190);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(82, 15);
            this.label5.TabIndex = 50;
            this.label5.Text = "连接属性：";
            // 
            // selectOutputPathButton
            // 
            this.selectOutputPathButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.selectOutputPathButton.Location = new System.Drawing.Point(662, 115);
            this.selectOutputPathButton.Name = "selectOutputPathButton";
            this.selectOutputPathButton.Size = new System.Drawing.Size(118, 30);
            this.selectOutputPathButton.TabIndex = 46;
            this.selectOutputPathButton.Text = "选择存储路径";
            this.selectOutputPathButton.UseVisualStyleBackColor = true;
            this.selectOutputPathButton.Click += new System.EventHandler(this.selectOutputPathButton_Click);
            // 
            // outputFeatureTextBox
            // 
            this.outputFeatureTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.outputFeatureTextBox.Location = new System.Drawing.Point(137, 120);
            this.outputFeatureTextBox.Name = "outputFeatureTextBox";
            this.outputFeatureTextBox.Size = new System.Drawing.Size(519, 25);
            this.outputFeatureTextBox.TabIndex = 45;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(22, 123);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(97, 15);
            this.label3.TabIndex = 44;
            this.label3.Text = "输出要素类：";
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
            this.cancelButton.Location = new System.Drawing.Point(697, 389);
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
            this.confirmButton.Location = new System.Drawing.Point(597, 389);
            this.confirmButton.Name = "confirmButton";
            this.confirmButton.Size = new System.Drawing.Size(94, 32);
            this.confirmButton.TabIndex = 19;
            this.confirmButton.Text = "运行";
            this.confirmButton.UseVisualStyleBackColor = true;
            this.confirmButton.Click += new System.EventHandler(this.confirmButton_Click);
            // 
            // openFileDialog
            // 
            this.openFileDialog.Filter = "矢量图形文件(*.shp)|*.shp";
            // 
            // saveFileDialog
            // 
            this.saveFileDialog.Filter = "矢量图形文件(*.shp)|*.shp";
            // 
            // notifyIcon
            // 
            this.notifyIcon.Icon = ((System.Drawing.Icon)(resources.GetObject("notifyIcon.Icon")));
            this.notifyIcon.Text = "notifyIcon1";
            this.notifyIcon.Visible = true;
            // 
            // objectLayers2ComboBox
            // 
            this.objectLayers2ComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.objectLayers2ComboBox.FormattingEnabled = true;
            this.objectLayers2ComboBox.Location = new System.Drawing.Point(126, 68);
            this.objectLayers2ComboBox.Name = "objectLayers2ComboBox";
            this.objectLayers2ComboBox.Size = new System.Drawing.Size(654, 23);
            this.objectLayers2ComboBox.TabIndex = 58;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(22, 71);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(90, 15);
            this.label6.TabIndex = 57;
            this.label6.Text = "目标图层2：";
            // 
            // objectLayers1ComboBox
            // 
            this.objectLayers1ComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.objectLayers1ComboBox.FormattingEnabled = true;
            this.objectLayers1ComboBox.Location = new System.Drawing.Point(126, 15);
            this.objectLayers1ComboBox.Name = "objectLayers1ComboBox";
            this.objectLayers1ComboBox.Size = new System.Drawing.Size(654, 23);
            this.objectLayers1ComboBox.TabIndex = 56;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(22, 18);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(90, 15);
            this.label11.TabIndex = 55;
            this.label11.Text = "目标图层1：";
            // 
            // IntersectAnalysisForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.statusStrip);
            this.Controls.Add(this.cancelButton);
            this.Controls.Add(this.confirmButton);
            this.Controls.Add(this.configParamsPanel);
            this.Name = "IntersectAnalysisForm";
            this.Text = "IntersectAnalysisForm";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.IntersectAnalysisForm_FormClosing);
            this.configParamsPanel.ResumeLayout(false);
            this.configParamsPanel.PerformLayout();
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel configParamsPanel;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripProgressBar statusToolStripProgressBar;
        private System.Windows.Forms.ToolStripStatusLabel messageToolStripStatusLabel;
        private System.Windows.Forms.Button cancelButton;
        private System.Windows.Forms.Button confirmButton;
        private System.Windows.Forms.Button selectOutputPathButton;
        private System.Windows.Forms.TextBox outputFeatureTextBox;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox outputTypeComboBox;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox joinAttributesComboBox;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.CheckBox doAddToMapControlCheckBox;
        private System.Windows.Forms.OpenFileDialog openFileDialog;
        private System.Windows.Forms.SaveFileDialog saveFileDialog;
        private System.Windows.Forms.NotifyIcon notifyIcon;
        private System.Windows.Forms.ComboBox objectLayers2ComboBox;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox objectLayers1ComboBox;
        private System.Windows.Forms.Label label11;
    }
}