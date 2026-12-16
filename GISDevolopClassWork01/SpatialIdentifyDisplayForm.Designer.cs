
namespace GISDevolopClassWork01
{
    partial class SpatialIdentifyDisplayForm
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.yPositionValueLabel = new System.Windows.Forms.Label();
            this.xPositionValueLabel = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.identifyRangeComboBox = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.resultAttributesDataGridView = new System.Windows.Forms.DataGridView();
            this.resultFeaturesListBox = new System.Windows.Forms.ListBox();
            this.resultFeatureNumLabel = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.resultAttributesDataGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.yPositionValueLabel);
            this.panel1.Controls.Add(this.xPositionValueLabel);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(12, 12);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(435, 39);
            this.panel1.TabIndex = 5;
            // 
            // yPositionValueLabel
            // 
            this.yPositionValueLabel.AutoSize = true;
            this.yPositionValueLabel.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.yPositionValueLabel.Location = new System.Drawing.Point(285, 12);
            this.yPositionValueLabel.Name = "yPositionValueLabel";
            this.yPositionValueLabel.Size = new System.Drawing.Size(121, 17);
            this.yPositionValueLabel.TabIndex = 9;
            this.yPositionValueLabel.Text = "yPositionValue";
            // 
            // xPositionValueLabel
            // 
            this.xPositionValueLabel.AutoSize = true;
            this.xPositionValueLabel.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.xPositionValueLabel.Location = new System.Drawing.Point(97, 12);
            this.xPositionValueLabel.Name = "xPositionValueLabel";
            this.xPositionValueLabel.Size = new System.Drawing.Size(121, 17);
            this.xPositionValueLabel.TabIndex = 8;
            this.xPositionValueLabel.Text = "xPositionValue";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(249, 12);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(30, 15);
            this.label3.TabIndex = 7;
            this.label3.Text = "Y：";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(61, 12);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(30, 15);
            this.label2.TabIndex = 6;
            this.label2.Text = "X：";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(3, 12);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(52, 15);
            this.label1.TabIndex = 5;
            this.label1.Text = "位置：";
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.identifyRangeComboBox);
            this.panel2.Controls.Add(this.label4);
            this.panel2.Location = new System.Drawing.Point(12, 57);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(435, 40);
            this.panel2.TabIndex = 6;
            // 
            // identifyRangeComboBox
            // 
            this.identifyRangeComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.identifyRangeComboBox.FormattingEnabled = true;
            this.identifyRangeComboBox.Items.AddRange(new object[] {
            "最顶部图层",
            "可见图层",
            "可选图层",
            "所有图层"});
            this.identifyRangeComboBox.Location = new System.Drawing.Point(97, 8);
            this.identifyRangeComboBox.Name = "identifyRangeComboBox";
            this.identifyRangeComboBox.Size = new System.Drawing.Size(309, 23);
            this.identifyRangeComboBox.TabIndex = 8;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(3, 11);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(82, 15);
            this.label4.TabIndex = 7;
            this.label4.Text = "识别范围：";
            // 
            // resultAttributesDataGridView
            // 
            this.resultAttributesDataGridView.AllowUserToAddRows = false;
            this.resultAttributesDataGridView.AllowUserToDeleteRows = false;
            this.resultAttributesDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.resultAttributesDataGridView.Location = new System.Drawing.Point(12, 173);
            this.resultAttributesDataGridView.Name = "resultAttributesDataGridView";
            this.resultAttributesDataGridView.ReadOnly = true;
            this.resultAttributesDataGridView.RowHeadersWidth = 51;
            this.resultAttributesDataGridView.RowTemplate.Height = 27;
            this.resultAttributesDataGridView.Size = new System.Drawing.Size(435, 300);
            this.resultAttributesDataGridView.TabIndex = 7;
            // 
            // resultFeaturesListBox
            // 
            this.resultFeaturesListBox.FormattingEnabled = true;
            this.resultFeaturesListBox.ItemHeight = 15;
            this.resultFeaturesListBox.Location = new System.Drawing.Point(12, 103);
            this.resultFeaturesListBox.Name = "resultFeaturesListBox";
            this.resultFeaturesListBox.Size = new System.Drawing.Size(435, 64);
            this.resultFeaturesListBox.TabIndex = 8;
            this.resultFeaturesListBox.SelectedIndexChanged += new System.EventHandler(this.resultFeaturesListBox_SelectedIndexChanged);
            // 
            // resultFeatureNumLabel
            // 
            this.resultFeatureNumLabel.AutoSize = true;
            this.resultFeatureNumLabel.Location = new System.Drawing.Point(12, 476);
            this.resultFeatureNumLabel.Name = "resultFeatureNumLabel";
            this.resultFeatureNumLabel.Size = new System.Drawing.Size(121, 15);
            this.resultFeatureNumLabel.TabIndex = 9;
            this.resultFeatureNumLabel.Text = "识别了 0 个要素";
            // 
            // SpatialIdentifyDisplayForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(459, 500);
            this.Controls.Add(this.resultFeatureNumLabel);
            this.Controls.Add(this.resultFeaturesListBox);
            this.Controls.Add(this.resultAttributesDataGridView);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "SpatialIdentifyDisplayForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "spatialIdentifyDisplayForm";
            this.TopMost = true;
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.resultAttributesDataGridView)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label yPositionValueLabel;
        private System.Windows.Forms.Label xPositionValueLabel;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.ComboBox identifyRangeComboBox;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DataGridView resultAttributesDataGridView;
        private System.Windows.Forms.ListBox resultFeaturesListBox;
        private System.Windows.Forms.Label resultFeatureNumLabel;
    }
}