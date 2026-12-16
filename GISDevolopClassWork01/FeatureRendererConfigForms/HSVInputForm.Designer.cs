
namespace GISDevolopClassWork01
{
    partial class HSVInputForm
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.hueTrackBar = new System.Windows.Forms.TrackBar();
            this.saturationTrackBar = new System.Windows.Forms.TrackBar();
            this.valueTrackBar = new System.Windows.Forms.TrackBar();
            this.confirmButton = new System.Windows.Forms.Button();
            this.cancelButton = new System.Windows.Forms.Button();
            this.hueNumericUpDown = new System.Windows.Forms.NumericUpDown();
            this.saturationNumericUpDown = new System.Windows.Forms.NumericUpDown();
            this.valueNumericUpDown = new System.Windows.Forms.NumericUpDown();
            this.colorDisplayLabel = new System.Windows.Forms.Label();
            this.objectLayersTitleLabel = new System.Windows.Forms.Label();
            this.objectLayersComboBox = new System.Windows.Forms.ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.hueTrackBar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.saturationTrackBar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.valueTrackBar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.hueNumericUpDown)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.saturationNumericUpDown)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.valueNumericUpDown)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(31, 15);
            this.label1.TabIndex = 0;
            this.label1.Text = "Hue";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 80);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(87, 15);
            this.label2.TabIndex = 1;
            this.label2.Text = "Saturation";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(12, 147);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(47, 15);
            this.label3.TabIndex = 2;
            this.label3.Text = "Value";
            // 
            // hueTrackBar
            // 
            this.hueTrackBar.Location = new System.Drawing.Point(100, 9);
            this.hueTrackBar.Maximum = 360;
            this.hueTrackBar.Name = "hueTrackBar";
            this.hueTrackBar.Size = new System.Drawing.Size(268, 56);
            this.hueTrackBar.TabIndex = 3;
            this.hueTrackBar.ValueChanged += new System.EventHandler(this.hueTrackBar_ValueChanged);
            // 
            // saturationTrackBar
            // 
            this.saturationTrackBar.Location = new System.Drawing.Point(100, 71);
            this.saturationTrackBar.Maximum = 100;
            this.saturationTrackBar.Name = "saturationTrackBar";
            this.saturationTrackBar.Size = new System.Drawing.Size(268, 56);
            this.saturationTrackBar.TabIndex = 4;
            this.saturationTrackBar.ValueChanged += new System.EventHandler(this.saturationTrackBar_ValueChanged);
            // 
            // valueTrackBar
            // 
            this.valueTrackBar.Location = new System.Drawing.Point(100, 147);
            this.valueTrackBar.Maximum = 100;
            this.valueTrackBar.Name = "valueTrackBar";
            this.valueTrackBar.Size = new System.Drawing.Size(268, 56);
            this.valueTrackBar.TabIndex = 5;
            this.valueTrackBar.ValueChanged += new System.EventHandler(this.valueTrackBar_ValueChanged);
            // 
            // confirmButton
            // 
            this.confirmButton.Location = new System.Drawing.Point(257, 209);
            this.confirmButton.Name = "confirmButton";
            this.confirmButton.Size = new System.Drawing.Size(94, 32);
            this.confirmButton.TabIndex = 9;
            this.confirmButton.Text = "确定";
            this.confirmButton.UseVisualStyleBackColor = true;
            this.confirmButton.Click += new System.EventHandler(this.confirmButton_Click);
            // 
            // cancelButton
            // 
            this.cancelButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.cancelButton.Location = new System.Drawing.Point(378, 209);
            this.cancelButton.Name = "cancelButton";
            this.cancelButton.Size = new System.Drawing.Size(92, 32);
            this.cancelButton.TabIndex = 10;
            this.cancelButton.Text = "取消";
            this.cancelButton.UseVisualStyleBackColor = true;
            this.cancelButton.Click += new System.EventHandler(this.cancelButton_Click);
            // 
            // hueNumericUpDown
            // 
            this.hueNumericUpDown.Location = new System.Drawing.Point(378, 7);
            this.hueNumericUpDown.Maximum = new decimal(new int[] {
            360,
            0,
            0,
            0});
            this.hueNumericUpDown.Name = "hueNumericUpDown";
            this.hueNumericUpDown.Size = new System.Drawing.Size(92, 25);
            this.hueNumericUpDown.TabIndex = 11;
            this.hueNumericUpDown.ValueChanged += new System.EventHandler(this.hueNumericUpDown_ValueChanged);
            // 
            // saturationNumericUpDown
            // 
            this.saturationNumericUpDown.Location = new System.Drawing.Point(378, 78);
            this.saturationNumericUpDown.Name = "saturationNumericUpDown";
            this.saturationNumericUpDown.Size = new System.Drawing.Size(92, 25);
            this.saturationNumericUpDown.TabIndex = 12;
            this.saturationNumericUpDown.ValueChanged += new System.EventHandler(this.saturationNumericUpDown_ValueChanged);
            // 
            // valueNumericUpDown
            // 
            this.valueNumericUpDown.Location = new System.Drawing.Point(378, 145);
            this.valueNumericUpDown.Name = "valueNumericUpDown";
            this.valueNumericUpDown.Size = new System.Drawing.Size(92, 25);
            this.valueNumericUpDown.TabIndex = 13;
            this.valueNumericUpDown.ValueChanged += new System.EventHandler(this.valueNumericUpDown_ValueChanged);
            // 
            // colorDisplayLabel
            // 
            this.colorDisplayLabel.BackColor = System.Drawing.Color.Black;
            this.colorDisplayLabel.ForeColor = System.Drawing.Color.Transparent;
            this.colorDisplayLabel.Location = new System.Drawing.Point(24, 191);
            this.colorDisplayLabel.Name = "colorDisplayLabel";
            this.colorDisplayLabel.Size = new System.Drawing.Size(50, 50);
            this.colorDisplayLabel.TabIndex = 14;
            this.colorDisplayLabel.Text = "  ";
            // 
            // objectLayersTitleLabel
            // 
            this.objectLayersTitleLabel.AutoSize = true;
            this.objectLayersTitleLabel.Location = new System.Drawing.Point(97, 191);
            this.objectLayersTitleLabel.Name = "objectLayersTitleLabel";
            this.objectLayersTitleLabel.Size = new System.Drawing.Size(82, 15);
            this.objectLayersTitleLabel.TabIndex = 15;
            this.objectLayersTitleLabel.Text = "目标图层：";
            // 
            // objectLayersComboBox
            // 
            this.objectLayersComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.objectLayersComboBox.FormattingEnabled = true;
            this.objectLayersComboBox.Location = new System.Drawing.Point(100, 215);
            this.objectLayersComboBox.Name = "objectLayersComboBox";
            this.objectLayersComboBox.Size = new System.Drawing.Size(133, 23);
            this.objectLayersComboBox.TabIndex = 18;
            // 
            // HSVInputForm
            // 
            this.AcceptButton = this.confirmButton;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.cancelButton;
            this.ClientSize = new System.Drawing.Size(482, 253);
            this.Controls.Add(this.objectLayersComboBox);
            this.Controls.Add(this.objectLayersTitleLabel);
            this.Controls.Add(this.colorDisplayLabel);
            this.Controls.Add(this.valueNumericUpDown);
            this.Controls.Add(this.saturationNumericUpDown);
            this.Controls.Add(this.hueNumericUpDown);
            this.Controls.Add(this.cancelButton);
            this.Controls.Add(this.confirmButton);
            this.Controls.Add(this.valueTrackBar);
            this.Controls.Add(this.saturationTrackBar);
            this.Controls.Add(this.hueTrackBar);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MaximumSize = new System.Drawing.Size(500, 300);
            this.MinimumSize = new System.Drawing.Size(500, 300);
            this.Name = "HSVInputForm";
            this.Text = "输入HSV值 - 轻GIS";
            ((System.ComponentModel.ISupportInitialize)(this.hueTrackBar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.saturationTrackBar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.valueTrackBar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.hueNumericUpDown)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.saturationNumericUpDown)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.valueNumericUpDown)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TrackBar hueTrackBar;
        private System.Windows.Forms.TrackBar saturationTrackBar;
        private System.Windows.Forms.TrackBar valueTrackBar;
        private System.Windows.Forms.Button confirmButton;
        private System.Windows.Forms.Button cancelButton;
        private System.Windows.Forms.NumericUpDown hueNumericUpDown;
        private System.Windows.Forms.NumericUpDown saturationNumericUpDown;
        private System.Windows.Forms.NumericUpDown valueNumericUpDown;
        private System.Windows.Forms.Label colorDisplayLabel;
        private System.Windows.Forms.Label objectLayersTitleLabel;
        private System.Windows.Forms.ComboBox objectLayersComboBox;
    }
}