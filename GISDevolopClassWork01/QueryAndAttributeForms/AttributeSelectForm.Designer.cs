
namespace GISDevolopClassWork01
{
    partial class AttributeSelectForm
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
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.traditionalSelectTabPage = new System.Windows.Forms.TabPage();
            this.currentObjectLayerLabel = new System.Windows.Forms.Label();
            this.clearWhereClauseButton = new System.Windows.Forms.Button();
            this.queryButton = new System.Windows.Forms.Button();
            this.whereClauseTextBox = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.uniqueValueListBox = new System.Windows.Forms.ListBox();
            this.label3 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.symbolButton44 = new System.Windows.Forms.Button();
            this.symbolButton34 = new System.Windows.Forms.Button();
            this.symbolButton24 = new System.Windows.Forms.Button();
            this.symbolButton14 = new System.Windows.Forms.Button();
            this.symbolButton43 = new System.Windows.Forms.Button();
            this.symbolButton33 = new System.Windows.Forms.Button();
            this.symbolButton23 = new System.Windows.Forms.Button();
            this.symbolButton13 = new System.Windows.Forms.Button();
            this.symbolButton42 = new System.Windows.Forms.Button();
            this.symbolButton32 = new System.Windows.Forms.Button();
            this.symbolButton22 = new System.Windows.Forms.Button();
            this.symbolButton12 = new System.Windows.Forms.Button();
            this.symbolButton41 = new System.Windows.Forms.Button();
            this.bracketsSymbolButton = new System.Windows.Forms.Button();
            this.symbolButton21 = new System.Windows.Forms.Button();
            this.symbolButton11 = new System.Windows.Forms.Button();
            this.attributeSelectListBox = new System.Windows.Forms.ListBox();
            this.selectMethodComboBox = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.objectLayersComboBox = new System.Windows.Forms.ComboBox();
            this.label11 = new System.Windows.Forms.Label();
            this.newSelectTabPage = new System.Windows.Forms.TabPage();
            this.label1 = new System.Windows.Forms.Label();
            this.tabControl1.SuspendLayout();
            this.traditionalSelectTabPage.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.newSelectTabPage.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.traditionalSelectTabPage);
            this.tabControl1.Controls.Add(this.newSelectTabPage);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(0, 0);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(490, 558);
            this.tabControl1.TabIndex = 0;
            // 
            // traditionalSelectTabPage
            // 
            this.traditionalSelectTabPage.Controls.Add(this.currentObjectLayerLabel);
            this.traditionalSelectTabPage.Controls.Add(this.clearWhereClauseButton);
            this.traditionalSelectTabPage.Controls.Add(this.queryButton);
            this.traditionalSelectTabPage.Controls.Add(this.whereClauseTextBox);
            this.traditionalSelectTabPage.Controls.Add(this.label4);
            this.traditionalSelectTabPage.Controls.Add(this.uniqueValueListBox);
            this.traditionalSelectTabPage.Controls.Add(this.label3);
            this.traditionalSelectTabPage.Controls.Add(this.groupBox1);
            this.traditionalSelectTabPage.Controls.Add(this.attributeSelectListBox);
            this.traditionalSelectTabPage.Controls.Add(this.selectMethodComboBox);
            this.traditionalSelectTabPage.Controls.Add(this.label2);
            this.traditionalSelectTabPage.Controls.Add(this.objectLayersComboBox);
            this.traditionalSelectTabPage.Controls.Add(this.label11);
            this.traditionalSelectTabPage.Location = new System.Drawing.Point(4, 25);
            this.traditionalSelectTabPage.Name = "traditionalSelectTabPage";
            this.traditionalSelectTabPage.Padding = new System.Windows.Forms.Padding(3);
            this.traditionalSelectTabPage.Size = new System.Drawing.Size(482, 529);
            this.traditionalSelectTabPage.TabIndex = 0;
            this.traditionalSelectTabPage.Text = "经典模式";
            this.traditionalSelectTabPage.UseVisualStyleBackColor = true;
            // 
            // currentObjectLayerLabel
            // 
            this.currentObjectLayerLabel.AutoSize = true;
            this.currentObjectLayerLabel.Location = new System.Drawing.Point(158, 15);
            this.currentObjectLayerLabel.Name = "currentObjectLayerLabel";
            this.currentObjectLayerLabel.Size = new System.Drawing.Size(55, 15);
            this.currentObjectLayerLabel.TabIndex = 32;
            this.currentObjectLayerLabel.Text = "label5";
            // 
            // clearWhereClauseButton
            // 
            this.clearWhereClauseButton.Location = new System.Drawing.Point(11, 485);
            this.clearWhereClauseButton.Name = "clearWhereClauseButton";
            this.clearWhereClauseButton.Size = new System.Drawing.Size(95, 35);
            this.clearWhereClauseButton.TabIndex = 31;
            this.clearWhereClauseButton.Text = "清空";
            this.clearWhereClauseButton.UseVisualStyleBackColor = true;
            this.clearWhereClauseButton.Click += new System.EventHandler(this.clearWhereClauseButton_Click);
            // 
            // queryButton
            // 
            this.queryButton.Location = new System.Drawing.Point(386, 485);
            this.queryButton.Name = "queryButton";
            this.queryButton.Size = new System.Drawing.Size(88, 35);
            this.queryButton.TabIndex = 30;
            this.queryButton.Text = "查询";
            this.queryButton.UseVisualStyleBackColor = true;
            this.queryButton.Click += new System.EventHandler(this.queryButton_Click);
            // 
            // whereClauseTextBox
            // 
            this.whereClauseTextBox.Location = new System.Drawing.Point(8, 416);
            this.whereClauseTextBox.Multiline = true;
            this.whereClauseTextBox.Name = "whereClauseTextBox";
            this.whereClauseTextBox.Size = new System.Drawing.Size(466, 63);
            this.whereClauseTextBox.TabIndex = 29;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(8, 398);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(235, 15);
            this.label4.TabIndex = 28;
            this.label4.Text = "SELECT * FROM 目标图层 WHERE:";
            // 
            // uniqueValueListBox
            // 
            this.uniqueValueListBox.FormattingEnabled = true;
            this.uniqueValueListBox.ItemHeight = 15;
            this.uniqueValueListBox.Location = new System.Drawing.Point(261, 240);
            this.uniqueValueListBox.Name = "uniqueValueListBox";
            this.uniqueValueListBox.Size = new System.Drawing.Size(213, 154);
            this.uniqueValueListBox.TabIndex = 27;
            this.uniqueValueListBox.DoubleClick += new System.EventHandler(this.uniqueValueListBox_DoubleClick);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(261, 222);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(52, 15);
            this.label3.TabIndex = 26;
            this.label3.Text = "唯一值";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.symbolButton44);
            this.groupBox1.Controls.Add(this.symbolButton34);
            this.groupBox1.Controls.Add(this.symbolButton24);
            this.groupBox1.Controls.Add(this.symbolButton14);
            this.groupBox1.Controls.Add(this.symbolButton43);
            this.groupBox1.Controls.Add(this.symbolButton33);
            this.groupBox1.Controls.Add(this.symbolButton23);
            this.groupBox1.Controls.Add(this.symbolButton13);
            this.groupBox1.Controls.Add(this.symbolButton42);
            this.groupBox1.Controls.Add(this.symbolButton32);
            this.groupBox1.Controls.Add(this.symbolButton22);
            this.groupBox1.Controls.Add(this.symbolButton12);
            this.groupBox1.Controls.Add(this.symbolButton41);
            this.groupBox1.Controls.Add(this.bracketsSymbolButton);
            this.groupBox1.Controls.Add(this.symbolButton21);
            this.groupBox1.Controls.Add(this.symbolButton11);
            this.groupBox1.Location = new System.Drawing.Point(8, 222);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(247, 173);
            this.groupBox1.TabIndex = 25;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "快捷符号";
            // 
            // symbolButton44
            // 
            this.symbolButton44.Location = new System.Drawing.Point(193, 132);
            this.symbolButton44.Name = "symbolButton44";
            this.symbolButton44.Size = new System.Drawing.Size(45, 27);
            this.symbolButton44.TabIndex = 0;
            this.symbolButton44.Text = "NOT";
            this.symbolButton44.UseVisualStyleBackColor = true;
            this.symbolButton44.Click += new System.EventHandler(this.symbolButton_Click);
            // 
            // symbolButton34
            // 
            this.symbolButton34.Font = new System.Drawing.Font("宋体", 7F);
            this.symbolButton34.Location = new System.Drawing.Point(193, 96);
            this.symbolButton34.Name = "symbolButton34";
            this.symbolButton34.Size = new System.Drawing.Size(45, 27);
            this.symbolButton34.TabIndex = 0;
            this.symbolButton34.Text = "NULL";
            this.symbolButton34.UseVisualStyleBackColor = true;
            this.symbolButton34.Click += new System.EventHandler(this.symbolButton_Click);
            // 
            // symbolButton24
            // 
            this.symbolButton24.Location = new System.Drawing.Point(193, 60);
            this.symbolButton24.Name = "symbolButton24";
            this.symbolButton24.Size = new System.Drawing.Size(45, 27);
            this.symbolButton24.TabIndex = 0;
            this.symbolButton24.Text = "_";
            this.symbolButton24.UseVisualStyleBackColor = true;
            this.symbolButton24.Click += new System.EventHandler(this.symbolButton_Click);
            // 
            // symbolButton14
            // 
            this.symbolButton14.Location = new System.Drawing.Point(193, 24);
            this.symbolButton14.Name = "symbolButton14";
            this.symbolButton14.Size = new System.Drawing.Size(45, 27);
            this.symbolButton14.TabIndex = 0;
            this.symbolButton14.Text = "<>";
            this.symbolButton14.UseVisualStyleBackColor = true;
            this.symbolButton14.Click += new System.EventHandler(this.symbolButton_Click);
            // 
            // symbolButton43
            // 
            this.symbolButton43.Location = new System.Drawing.Point(132, 132);
            this.symbolButton43.Name = "symbolButton43";
            this.symbolButton43.Size = new System.Drawing.Size(45, 27);
            this.symbolButton43.TabIndex = 0;
            this.symbolButton43.Text = "OR";
            this.symbolButton43.UseVisualStyleBackColor = true;
            this.symbolButton43.Click += new System.EventHandler(this.symbolButton_Click);
            // 
            // symbolButton33
            // 
            this.symbolButton33.Location = new System.Drawing.Point(132, 96);
            this.symbolButton33.Name = "symbolButton33";
            this.symbolButton33.Size = new System.Drawing.Size(45, 27);
            this.symbolButton33.TabIndex = 0;
            this.symbolButton33.Text = "IN";
            this.symbolButton33.UseVisualStyleBackColor = true;
            this.symbolButton33.Click += new System.EventHandler(this.symbolButton_Click);
            // 
            // symbolButton23
            // 
            this.symbolButton23.Location = new System.Drawing.Point(132, 60);
            this.symbolButton23.Name = "symbolButton23";
            this.symbolButton23.Size = new System.Drawing.Size(45, 27);
            this.symbolButton23.TabIndex = 0;
            this.symbolButton23.Text = "%";
            this.symbolButton23.UseVisualStyleBackColor = true;
            this.symbolButton23.Click += new System.EventHandler(this.symbolButton_Click);
            // 
            // symbolButton13
            // 
            this.symbolButton13.Location = new System.Drawing.Point(132, 24);
            this.symbolButton13.Name = "symbolButton13";
            this.symbolButton13.Size = new System.Drawing.Size(45, 27);
            this.symbolButton13.TabIndex = 0;
            this.symbolButton13.Text = "<";
            this.symbolButton13.UseVisualStyleBackColor = true;
            this.symbolButton13.Click += new System.EventHandler(this.symbolButton_Click);
            // 
            // symbolButton42
            // 
            this.symbolButton42.Location = new System.Drawing.Point(71, 132);
            this.symbolButton42.Name = "symbolButton42";
            this.symbolButton42.Size = new System.Drawing.Size(45, 27);
            this.symbolButton42.TabIndex = 0;
            this.symbolButton42.Text = "AND";
            this.symbolButton42.UseVisualStyleBackColor = true;
            this.symbolButton42.Click += new System.EventHandler(this.symbolButton_Click);
            // 
            // symbolButton32
            // 
            this.symbolButton32.Location = new System.Drawing.Point(71, 96);
            this.symbolButton32.Name = "symbolButton32";
            this.symbolButton32.Size = new System.Drawing.Size(45, 27);
            this.symbolButton32.TabIndex = 0;
            this.symbolButton32.Text = "IS";
            this.symbolButton32.UseVisualStyleBackColor = true;
            this.symbolButton32.Click += new System.EventHandler(this.symbolButton_Click);
            // 
            // symbolButton22
            // 
            this.symbolButton22.Location = new System.Drawing.Point(71, 60);
            this.symbolButton22.Name = "symbolButton22";
            this.symbolButton22.Size = new System.Drawing.Size(45, 27);
            this.symbolButton22.TabIndex = 0;
            this.symbolButton22.Text = "<=";
            this.symbolButton22.UseVisualStyleBackColor = true;
            this.symbolButton22.Click += new System.EventHandler(this.symbolButton_Click);
            // 
            // symbolButton12
            // 
            this.symbolButton12.Location = new System.Drawing.Point(71, 24);
            this.symbolButton12.Name = "symbolButton12";
            this.symbolButton12.Size = new System.Drawing.Size(45, 27);
            this.symbolButton12.TabIndex = 0;
            this.symbolButton12.Text = ">";
            this.symbolButton12.UseVisualStyleBackColor = true;
            this.symbolButton12.Click += new System.EventHandler(this.symbolButton_Click);
            // 
            // symbolButton41
            // 
            this.symbolButton41.Font = new System.Drawing.Font("宋体", 7F);
            this.symbolButton41.Location = new System.Drawing.Point(10, 132);
            this.symbolButton41.Name = "symbolButton41";
            this.symbolButton41.Size = new System.Drawing.Size(45, 27);
            this.symbolButton41.TabIndex = 0;
            this.symbolButton41.Text = "LIKE";
            this.symbolButton41.UseVisualStyleBackColor = true;
            this.symbolButton41.Click += new System.EventHandler(this.symbolButton_Click);
            // 
            // bracketsSymbolButton
            // 
            this.bracketsSymbolButton.Location = new System.Drawing.Point(10, 96);
            this.bracketsSymbolButton.Name = "bracketsSymbolButton";
            this.bracketsSymbolButton.Size = new System.Drawing.Size(45, 27);
            this.bracketsSymbolButton.TabIndex = 0;
            this.bracketsSymbolButton.Text = "()";
            this.bracketsSymbolButton.UseVisualStyleBackColor = true;
            this.bracketsSymbolButton.Click += new System.EventHandler(this.bracketsSymbolButton_Click);
            // 
            // symbolButton21
            // 
            this.symbolButton21.Location = new System.Drawing.Point(10, 60);
            this.symbolButton21.Name = "symbolButton21";
            this.symbolButton21.Size = new System.Drawing.Size(45, 27);
            this.symbolButton21.TabIndex = 0;
            this.symbolButton21.Text = ">=";
            this.symbolButton21.UseVisualStyleBackColor = true;
            this.symbolButton21.Click += new System.EventHandler(this.symbolButton_Click);
            // 
            // symbolButton11
            // 
            this.symbolButton11.Location = new System.Drawing.Point(10, 24);
            this.symbolButton11.Name = "symbolButton11";
            this.symbolButton11.Size = new System.Drawing.Size(45, 27);
            this.symbolButton11.TabIndex = 0;
            this.symbolButton11.Text = "=";
            this.symbolButton11.UseVisualStyleBackColor = true;
            this.symbolButton11.Click += new System.EventHandler(this.symbolButton_Click);
            // 
            // attributeSelectListBox
            // 
            this.attributeSelectListBox.FormattingEnabled = true;
            this.attributeSelectListBox.ItemHeight = 15;
            this.attributeSelectListBox.Location = new System.Drawing.Point(8, 82);
            this.attributeSelectListBox.Name = "attributeSelectListBox";
            this.attributeSelectListBox.Size = new System.Drawing.Size(466, 124);
            this.attributeSelectListBox.TabIndex = 24;
            this.attributeSelectListBox.SelectedIndexChanged += new System.EventHandler(this.attributeSelectListBox_SelectedIndexChanged);
            this.attributeSelectListBox.DoubleClick += new System.EventHandler(this.attributeSelectListBox_DoubleClick);
            // 
            // selectMethodComboBox
            // 
            this.selectMethodComboBox.FormattingEnabled = true;
            this.selectMethodComboBox.Items.AddRange(new object[] {
            "创建新选择内容"});
            this.selectMethodComboBox.Location = new System.Drawing.Point(151, 46);
            this.selectMethodComboBox.Name = "selectMethodComboBox";
            this.selectMethodComboBox.Size = new System.Drawing.Size(156, 23);
            this.selectMethodComboBox.TabIndex = 23;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(8, 49);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(127, 15);
            this.label2.TabIndex = 22;
            this.label2.Text = "选择内容的方法：";
            // 
            // objectLayersComboBox
            // 
            this.objectLayersComboBox.FormattingEnabled = true;
            this.objectLayersComboBox.Location = new System.Drawing.Point(151, 12);
            this.objectLayersComboBox.Name = "objectLayersComboBox";
            this.objectLayersComboBox.Size = new System.Drawing.Size(156, 23);
            this.objectLayersComboBox.TabIndex = 21;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(8, 15);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(82, 15);
            this.label11.TabIndex = 20;
            this.label11.Text = "目标图层：";
            // 
            // newSelectTabPage
            // 
            this.newSelectTabPage.Controls.Add(this.label1);
            this.newSelectTabPage.Location = new System.Drawing.Point(4, 25);
            this.newSelectTabPage.Name = "newSelectTabPage";
            this.newSelectTabPage.Padding = new System.Windows.Forms.Padding(3);
            this.newSelectTabPage.Size = new System.Drawing.Size(482, 529);
            this.newSelectTabPage.TabIndex = 1;
            this.newSelectTabPage.Text = "全新体验";
            this.newSelectTabPage.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(206, 252);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(67, 15);
            this.label1.TabIndex = 0;
            this.label1.Text = "敬请期待";
            // 
            // AttributeSelectForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(490, 558);
            this.Controls.Add(this.tabControl1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "AttributeSelectForm";
            this.Text = "属性查询构建器 - 轻GIS";
            this.tabControl1.ResumeLayout(false);
            this.traditionalSelectTabPage.ResumeLayout(false);
            this.traditionalSelectTabPage.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.newSelectTabPage.ResumeLayout(false);
            this.newSelectTabPage.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage traditionalSelectTabPage;
        private System.Windows.Forms.TabPage newSelectTabPage;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox objectLayersComboBox;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.ListBox attributeSelectListBox;
        private System.Windows.Forms.ComboBox selectMethodComboBox;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ListBox uniqueValueListBox;
        private System.Windows.Forms.TextBox whereClauseTextBox;
        private System.Windows.Forms.Button clearWhereClauseButton;
        private System.Windows.Forms.Button queryButton;
        private System.Windows.Forms.Button symbolButton44;
        private System.Windows.Forms.Button symbolButton34;
        private System.Windows.Forms.Button symbolButton24;
        private System.Windows.Forms.Button symbolButton14;
        private System.Windows.Forms.Button symbolButton43;
        private System.Windows.Forms.Button symbolButton33;
        private System.Windows.Forms.Button symbolButton23;
        private System.Windows.Forms.Button symbolButton13;
        private System.Windows.Forms.Button symbolButton42;
        private System.Windows.Forms.Button symbolButton32;
        private System.Windows.Forms.Button symbolButton22;
        private System.Windows.Forms.Button symbolButton12;
        private System.Windows.Forms.Button symbolButton41;
        private System.Windows.Forms.Button bracketsSymbolButton;
        private System.Windows.Forms.Button symbolButton21;
        private System.Windows.Forms.Button symbolButton11;
        private System.Windows.Forms.Label currentObjectLayerLabel;
    }
}