
namespace GISDevolopClassWork01
{
    partial class HSVLiveViewForm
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
            this.colorDisplayLabel = new System.Windows.Forms.Label();
            this.valueNumericUpDown = new System.Windows.Forms.NumericUpDown();
            this.saturationNumericUpDown = new System.Windows.Forms.NumericUpDown();
            this.hueNumericUpDown = new System.Windows.Forms.NumericUpDown();
            this.valueTrackBar = new System.Windows.Forms.TrackBar();
            this.saturationTrackBar = new System.Windows.Forms.TrackBar();
            this.hueTrackBar = new System.Windows.Forms.TrackBar();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.valueNumericUpDown)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.saturationNumericUpDown)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.hueNumericUpDown)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.valueTrackBar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.saturationTrackBar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.hueTrackBar)).BeginInit();
            this.SuspendLayout();
            // 
            // colorDisplayLabel
            // 
            this.colorDisplayLabel.BackColor = System.Drawing.Color.Black;
            this.colorDisplayLabel.ForeColor = System.Drawing.Color.Transparent;
            this.colorDisplayLabel.Location = new System.Drawing.Point(44, 193);
            this.colorDisplayLabel.Name = "colorDisplayLabel";
            this.colorDisplayLabel.Size = new System.Drawing.Size(50, 50);
            this.colorDisplayLabel.TabIndex = 24;
            this.colorDisplayLabel.Text = "  ";
            // 
            // valueNumericUpDown
            // 
            this.valueNumericUpDown.Location = new System.Drawing.Point(378, 147);
            this.valueNumericUpDown.Name = "valueNumericUpDown";
            this.valueNumericUpDown.Size = new System.Drawing.Size(92, 25);
            this.valueNumericUpDown.TabIndex = 23;
            this.valueNumericUpDown.ValueChanged += new System.EventHandler(this.valueNumericUpDown_ValueChanged);
            // 
            // saturationNumericUpDown
            // 
            this.saturationNumericUpDown.Location = new System.Drawing.Point(378, 80);
            this.saturationNumericUpDown.Name = "saturationNumericUpDown";
            this.saturationNumericUpDown.Size = new System.Drawing.Size(92, 25);
            this.saturationNumericUpDown.TabIndex = 22;
            this.saturationNumericUpDown.ValueChanged += new System.EventHandler(this.saturationNumericUpDown_ValueChanged);
            // 
            // hueNumericUpDown
            // 
            this.hueNumericUpDown.Location = new System.Drawing.Point(378, 9);
            this.hueNumericUpDown.Maximum = new decimal(new int[] {
            360,
            0,
            0,
            0});
            this.hueNumericUpDown.Name = "hueNumericUpDown";
            this.hueNumericUpDown.Size = new System.Drawing.Size(92, 25);
            this.hueNumericUpDown.TabIndex = 21;
            this.hueNumericUpDown.ValueChanged += new System.EventHandler(this.hueNumericUpDown_ValueChanged);
            // 
            // valueTrackBar
            // 
            this.valueTrackBar.Location = new System.Drawing.Point(100, 149);
            this.valueTrackBar.Maximum = 100;
            this.valueTrackBar.Name = "valueTrackBar";
            this.valueTrackBar.Size = new System.Drawing.Size(268, 56);
            this.valueTrackBar.TabIndex = 20;
            this.valueTrackBar.ValueChanged += new System.EventHandler(this.valueTrackBar_ValueChanged);
            // 
            // saturationTrackBar
            // 
            this.saturationTrackBar.Location = new System.Drawing.Point(100, 73);
            this.saturationTrackBar.Maximum = 100;
            this.saturationTrackBar.Name = "saturationTrackBar";
            this.saturationTrackBar.Size = new System.Drawing.Size(268, 56);
            this.saturationTrackBar.TabIndex = 19;
            this.saturationTrackBar.ValueChanged += new System.EventHandler(this.saturationTrackBar_ValueChanged);
            // 
            // hueTrackBar
            // 
            this.hueTrackBar.Location = new System.Drawing.Point(100, 11);
            this.hueTrackBar.Maximum = 360;
            this.hueTrackBar.Name = "hueTrackBar";
            this.hueTrackBar.Size = new System.Drawing.Size(268, 56);
            this.hueTrackBar.TabIndex = 18;
            this.hueTrackBar.ValueChanged += new System.EventHandler(this.hueTrackBar_ValueChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(12, 149);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(47, 15);
            this.label3.TabIndex = 17;
            this.label3.Text = "Value";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 82);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(87, 15);
            this.label2.TabIndex = 16;
            this.label2.Text = "Saturation";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 11);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(31, 15);
            this.label1.TabIndex = 15;
            this.label1.Text = "Hue";
            // 
            // HSVLiveViewForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(482, 253);
            this.Controls.Add(this.colorDisplayLabel);
            this.Controls.Add(this.valueNumericUpDown);
            this.Controls.Add(this.saturationNumericUpDown);
            this.Controls.Add(this.hueNumericUpDown);
            this.Controls.Add(this.valueTrackBar);
            this.Controls.Add(this.saturationTrackBar);
            this.Controls.Add(this.hueTrackBar);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MaximumSize = new System.Drawing.Size(500, 300);
            this.MinimumSize = new System.Drawing.Size(500, 300);
            this.Name = "HSVLiveViewForm";
            this.Text = "实时显示HSV简单渲染 - 轻GIS";
            this.TopMost = true;
            ((System.ComponentModel.ISupportInitialize)(this.valueNumericUpDown)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.saturationNumericUpDown)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.hueNumericUpDown)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.valueTrackBar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.saturationTrackBar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.hueTrackBar)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label colorDisplayLabel;
        private System.Windows.Forms.NumericUpDown valueNumericUpDown;
        private System.Windows.Forms.NumericUpDown saturationNumericUpDown;
        private System.Windows.Forms.NumericUpDown hueNumericUpDown;
        private System.Windows.Forms.TrackBar valueTrackBar;
        private System.Windows.Forms.TrackBar saturationTrackBar;
        private System.Windows.Forms.TrackBar hueTrackBar;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
    }
}