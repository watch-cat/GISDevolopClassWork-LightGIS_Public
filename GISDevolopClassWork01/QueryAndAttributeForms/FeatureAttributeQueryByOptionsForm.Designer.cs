
namespace GISDevolopClassWork01
{
    partial class FeatureAttributeQueryByOptionsForm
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
            this.objectLayersComboBox = new System.Windows.Forms.ComboBox();
            this.label11 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.attributeSelectComboBox = new System.Windows.Forms.ComboBox();
            this.valueSelectComboBox = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.featureAttributeDataGridView = new System.Windows.Forms.DataGridView();
            this.queryButton = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.featureAttributeDataGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // objectLayersComboBox
            // 
            this.objectLayersComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.objectLayersComboBox.FormattingEnabled = true;
            this.objectLayersComboBox.Location = new System.Drawing.Point(101, 10);
            this.objectLayersComboBox.Name = "objectLayersComboBox";
            this.objectLayersComboBox.Size = new System.Drawing.Size(221, 23);
            this.objectLayersComboBox.TabIndex = 27;
            this.objectLayersComboBox.SelectedIndexChanged += new System.EventHandler(this.objectLayersComboBox_SelectedIndexChanged);
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(9, 12);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(82, 15);
            this.label11.TabIndex = 26;
            this.label11.Text = "目标图层：";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(9, 53);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(90, 15);
            this.label1.TabIndex = 28;
            this.label1.Text = "字段/属性：";
            // 
            // attributeSelectComboBox
            // 
            this.attributeSelectComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.attributeSelectComboBox.FormattingEnabled = true;
            this.attributeSelectComboBox.Location = new System.Drawing.Point(101, 51);
            this.attributeSelectComboBox.Margin = new System.Windows.Forms.Padding(2);
            this.attributeSelectComboBox.Name = "attributeSelectComboBox";
            this.attributeSelectComboBox.Size = new System.Drawing.Size(221, 23);
            this.attributeSelectComboBox.TabIndex = 29;
            this.attributeSelectComboBox.SelectedIndexChanged += new System.EventHandler(this.attributeSelectComboBox_SelectedIndexChanged);
            this.attributeSelectComboBox.DataSourceChanged += new System.EventHandler(this.attributeSelectComboBox_DataSourceChanged);
            // 
            // valueSelectComboBox
            // 
            this.valueSelectComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.valueSelectComboBox.FormattingEnabled = true;
            this.valueSelectComboBox.Location = new System.Drawing.Point(402, 51);
            this.valueSelectComboBox.Margin = new System.Windows.Forms.Padding(2);
            this.valueSelectComboBox.Name = "valueSelectComboBox";
            this.valueSelectComboBox.Size = new System.Drawing.Size(221, 23);
            this.valueSelectComboBox.TabIndex = 31;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(334, 53);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(67, 15);
            this.label2.TabIndex = 30;
            this.label2.Text = "值筛选：";
            // 
            // featureAttributeDataGridView
            // 
            this.featureAttributeDataGridView.AllowUserToAddRows = false;
            this.featureAttributeDataGridView.AllowUserToDeleteRows = false;
            this.featureAttributeDataGridView.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.featureAttributeDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.featureAttributeDataGridView.Location = new System.Drawing.Point(8, 82);
            this.featureAttributeDataGridView.Margin = new System.Windows.Forms.Padding(2);
            this.featureAttributeDataGridView.Name = "featureAttributeDataGridView";
            this.featureAttributeDataGridView.ReadOnly = true;
            this.featureAttributeDataGridView.RowHeadersWidth = 82;
            this.featureAttributeDataGridView.RowTemplate.Height = 37;
            this.featureAttributeDataGridView.Size = new System.Drawing.Size(713, 356);
            this.featureAttributeDataGridView.TabIndex = 32;
            // 
            // queryButton
            // 
            this.queryButton.Location = new System.Drawing.Point(647, 47);
            this.queryButton.Margin = new System.Windows.Forms.Padding(2);
            this.queryButton.Name = "queryButton";
            this.queryButton.Size = new System.Drawing.Size(71, 27);
            this.queryButton.TabIndex = 33;
            this.queryButton.Text = "查询";
            this.queryButton.UseVisualStyleBackColor = true;
            this.queryButton.Click += new System.EventHandler(this.queryButton_Click);
            // 
            // FeatureAttributeQueryByOptionsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(729, 446);
            this.Controls.Add(this.queryButton);
            this.Controls.Add(this.featureAttributeDataGridView);
            this.Controls.Add(this.valueSelectComboBox);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.attributeSelectComboBox);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.objectLayersComboBox);
            this.Controls.Add(this.label11);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "FeatureAttributeQueryByOptionsForm";
            this.Text = "属性查询（选项） - 轻GIS";
            ((System.ComponentModel.ISupportInitialize)(this.featureAttributeDataGridView)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox objectLayersComboBox;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox attributeSelectComboBox;
        private System.Windows.Forms.ComboBox valueSelectComboBox;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridView featureAttributeDataGridView;
        private System.Windows.Forms.Button queryButton;
    }
}