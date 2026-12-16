
namespace GISDevolopClassWork01
{
    partial class AttributeTableForm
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
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.queryToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.selectByAttributeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.featureAttributeDataGridView = new System.Windows.Forms.DataGridView();
            this.objectLayersComboBox = new System.Windows.Forms.ComboBox();
            this.objectLayersLabel = new System.Windows.Forms.Label();
            this.menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.featureAttributeDataGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.queryToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1135, 28);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // queryToolStripMenuItem
            // 
            this.queryToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.selectByAttributeToolStripMenuItem});
            this.queryToolStripMenuItem.Name = "queryToolStripMenuItem";
            this.queryToolStripMenuItem.Size = new System.Drawing.Size(53, 24);
            this.queryToolStripMenuItem.Text = "查询";
            // 
            // selectByAttributeToolStripMenuItem
            // 
            this.selectByAttributeToolStripMenuItem.Name = "selectByAttributeToolStripMenuItem";
            this.selectByAttributeToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.selectByAttributeToolStripMenuItem.Text = "按属性选择";
            this.selectByAttributeToolStripMenuItem.Click += new System.EventHandler(this.selectByAttributeToolStripMenuItem_Click);
            // 
            // featureAttributeDataGridView
            // 
            this.featureAttributeDataGridView.AllowUserToAddRows = false;
            this.featureAttributeDataGridView.AllowUserToDeleteRows = false;
            this.featureAttributeDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.featureAttributeDataGridView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.featureAttributeDataGridView.Location = new System.Drawing.Point(0, 28);
            this.featureAttributeDataGridView.Name = "featureAttributeDataGridView";
            this.featureAttributeDataGridView.ReadOnly = true;
            this.featureAttributeDataGridView.RowHeadersWidth = 51;
            this.featureAttributeDataGridView.RowTemplate.Height = 27;
            this.featureAttributeDataGridView.Size = new System.Drawing.Size(1135, 567);
            this.featureAttributeDataGridView.TabIndex = 1;
            // 
            // objectLayersComboBox
            // 
            this.objectLayersComboBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.objectLayersComboBox.FormattingEnabled = true;
            this.objectLayersComboBox.Location = new System.Drawing.Point(947, 2);
            this.objectLayersComboBox.Name = "objectLayersComboBox";
            this.objectLayersComboBox.Size = new System.Drawing.Size(180, 23);
            this.objectLayersComboBox.TabIndex = 2;
            this.objectLayersComboBox.SelectedIndexChanged += new System.EventHandler(this.objectLayersComboBox_SelectedIndexChanged);
            // 
            // objectLayersLabel
            // 
            this.objectLayersLabel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.objectLayersLabel.AutoSize = true;
            this.objectLayersLabel.Location = new System.Drawing.Point(827, 5);
            this.objectLayersLabel.Name = "objectLayersLabel";
            this.objectLayersLabel.Size = new System.Drawing.Size(112, 15);
            this.objectLayersLabel.TabIndex = 3;
            this.objectLayersLabel.Text = "当前显示图层：";
            // 
            // AttributeTableForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1135, 595);
            this.Controls.Add(this.objectLayersLabel);
            this.Controls.Add(this.objectLayersComboBox);
            this.Controls.Add(this.featureAttributeDataGridView);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "AttributeTableForm";
            this.Text = "属性表 - 轻GIS";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.AttributeTableForm_FormClosed);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.featureAttributeDataGridView)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.DataGridView featureAttributeDataGridView;
        private System.Windows.Forms.ToolStripMenuItem queryToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem selectByAttributeToolStripMenuItem;
        private System.Windows.Forms.ComboBox objectLayersComboBox;
        private System.Windows.Forms.Label objectLayersLabel;
    }
}