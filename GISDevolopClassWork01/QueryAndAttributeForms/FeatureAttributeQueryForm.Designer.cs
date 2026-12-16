
namespace GISDevolopClassWork01
{
    partial class FeatureAttributeQueryForm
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
            this.featureAttributeDataGridView = new System.Windows.Forms.DataGridView();
            this.objectLayersComboBox = new System.Windows.Forms.ComboBox();
            this.label11 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.queryWhereClause = new System.Windows.Forms.TextBox();
            this.queryButton = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.featureAttributeDataGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // featureAttributeDataGridView
            // 
            this.featureAttributeDataGridView.AllowUserToAddRows = false;
            this.featureAttributeDataGridView.AllowUserToDeleteRows = false;
            this.featureAttributeDataGridView.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.featureAttributeDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.featureAttributeDataGridView.Location = new System.Drawing.Point(8, 46);
            this.featureAttributeDataGridView.Margin = new System.Windows.Forms.Padding(2);
            this.featureAttributeDataGridView.Name = "featureAttributeDataGridView";
            this.featureAttributeDataGridView.ReadOnly = true;
            this.featureAttributeDataGridView.RowHeadersVisible = false;
            this.featureAttributeDataGridView.RowHeadersWidth = 82;
            this.featureAttributeDataGridView.RowTemplate.Height = 37;
            this.featureAttributeDataGridView.Size = new System.Drawing.Size(622, 326);
            this.featureAttributeDataGridView.TabIndex = 0;
            // 
            // objectLayersComboBox
            // 
            this.objectLayersComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.objectLayersComboBox.FormattingEnabled = true;
            this.objectLayersComboBox.Location = new System.Drawing.Point(101, 12);
            this.objectLayersComboBox.Name = "objectLayersComboBox";
            this.objectLayersComboBox.Size = new System.Drawing.Size(170, 23);
            this.objectLayersComboBox.TabIndex = 25;
            this.objectLayersComboBox.SelectedIndexChanged += new System.EventHandler(this.objectLayersComboBox_SelectedIndexChanged);
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(9, 14);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(82, 15);
            this.label11.TabIndex = 24;
            this.label11.Text = "目标图层：";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(285, 14);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(82, 15);
            this.label1.TabIndex = 26;
            this.label1.Text = "查询条件：";
            // 
            // queryWhereClause
            // 
            this.queryWhereClause.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.queryWhereClause.Location = new System.Drawing.Point(376, 12);
            this.queryWhereClause.Margin = new System.Windows.Forms.Padding(2);
            this.queryWhereClause.Name = "queryWhereClause";
            this.queryWhereClause.Size = new System.Drawing.Size(158, 25);
            this.queryWhereClause.TabIndex = 27;
            // 
            // queryButton
            // 
            this.queryButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.queryButton.Location = new System.Drawing.Point(549, 8);
            this.queryButton.Margin = new System.Windows.Forms.Padding(2);
            this.queryButton.Name = "queryButton";
            this.queryButton.Size = new System.Drawing.Size(75, 28);
            this.queryButton.TabIndex = 28;
            this.queryButton.Text = "查询";
            this.queryButton.UseVisualStyleBackColor = true;
            this.queryButton.Click += new System.EventHandler(this.queryButton_Click);
            // 
            // FeatureAttributeQueryForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(638, 379);
            this.Controls.Add(this.queryButton);
            this.Controls.Add(this.queryWhereClause);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.objectLayersComboBox);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.featureAttributeDataGridView);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.MinimumSize = new System.Drawing.Size(600, 400);
            this.Name = "FeatureAttributeQueryForm";
            this.Text = "属性查询（语句） - 轻GIS";
            ((System.ComponentModel.ISupportInitialize)(this.featureAttributeDataGridView)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView featureAttributeDataGridView;
        private System.Windows.Forms.ComboBox objectLayersComboBox;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox queryWhereClause;
        private System.Windows.Forms.Button queryButton;
    }
}