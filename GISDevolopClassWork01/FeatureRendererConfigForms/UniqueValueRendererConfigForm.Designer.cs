
namespace GISDevolopClassWork01
{
    partial class UniqueValueRendererConfigForm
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
            this.fieldNamesComboBox = new System.Windows.Forms.ComboBox();
            this.cancelButton = new System.Windows.Forms.Button();
            this.confirmButton = new System.Windows.Forms.Button();
            this.hsvRangeSelectGroupBox = new System.Windows.Forms.GroupBox();
            this.openDragDialogMaxValueButton = new System.Windows.Forms.Button();
            this.openDragDialogMinValueButton = new System.Windows.Forms.Button();
            this.maxValueNumericUpDown = new System.Windows.Forms.NumericUpDown();
            this.maxSaturationNumericUpDown = new System.Windows.Forms.NumericUpDown();
            this.endHueNumericUpDown = new System.Windows.Forms.NumericUpDown();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.minValueNumericUpDown = new System.Windows.Forms.NumericUpDown();
            this.minSaturationNumericUpDown = new System.Windows.Forms.NumericUpDown();
            this.startHueNumericUpDown = new System.Windows.Forms.NumericUpDown();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.symbolStyleComboBox = new System.Windows.Forms.ComboBox();
            this.label11 = new System.Windows.Forms.Label();
            this.objectLayersComboBox = new System.Windows.Forms.ComboBox();
            this.isHsvRangeCustomizeCheckBox = new System.Windows.Forms.CheckBox();
            this.hsvRangeSelectGroupBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.maxValueNumericUpDown)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.maxSaturationNumericUpDown)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.endHueNumericUpDown)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.minValueNumericUpDown)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.minSaturationNumericUpDown)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.startHueNumericUpDown)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(8, 46);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(97, 15);
            this.label1.TabIndex = 0;
            this.label1.Text = "基于的字段：";
            // 
            // fieldNamesComboBox
            // 
            this.fieldNamesComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.fieldNamesComboBox.FormattingEnabled = true;
            this.fieldNamesComboBox.Location = new System.Drawing.Point(111, 43);
            this.fieldNamesComboBox.Name = "fieldNamesComboBox";
            this.fieldNamesComboBox.Size = new System.Drawing.Size(156, 23);
            this.fieldNamesComboBox.TabIndex = 1;
            // 
            // cancelButton
            // 
            this.cancelButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.cancelButton.Location = new System.Drawing.Point(370, 308);
            this.cancelButton.Name = "cancelButton";
            this.cancelButton.Size = new System.Drawing.Size(92, 32);
            this.cancelButton.TabIndex = 12;
            this.cancelButton.Text = "取消";
            this.cancelButton.UseVisualStyleBackColor = true;
            // 
            // confirmButton
            // 
            this.confirmButton.Location = new System.Drawing.Point(249, 308);
            this.confirmButton.Name = "confirmButton";
            this.confirmButton.Size = new System.Drawing.Size(94, 32);
            this.confirmButton.TabIndex = 11;
            this.confirmButton.Text = "确定";
            this.confirmButton.UseVisualStyleBackColor = true;
            this.confirmButton.Click += new System.EventHandler(this.confirmButton_Click);
            // 
            // hsvRangeSelectGroupBox
            // 
            this.hsvRangeSelectGroupBox.Controls.Add(this.openDragDialogMaxValueButton);
            this.hsvRangeSelectGroupBox.Controls.Add(this.openDragDialogMinValueButton);
            this.hsvRangeSelectGroupBox.Controls.Add(this.maxValueNumericUpDown);
            this.hsvRangeSelectGroupBox.Controls.Add(this.maxSaturationNumericUpDown);
            this.hsvRangeSelectGroupBox.Controls.Add(this.endHueNumericUpDown);
            this.hsvRangeSelectGroupBox.Controls.Add(this.label7);
            this.hsvRangeSelectGroupBox.Controls.Add(this.label8);
            this.hsvRangeSelectGroupBox.Controls.Add(this.label9);
            this.hsvRangeSelectGroupBox.Controls.Add(this.minValueNumericUpDown);
            this.hsvRangeSelectGroupBox.Controls.Add(this.minSaturationNumericUpDown);
            this.hsvRangeSelectGroupBox.Controls.Add(this.startHueNumericUpDown);
            this.hsvRangeSelectGroupBox.Controls.Add(this.label6);
            this.hsvRangeSelectGroupBox.Controls.Add(this.label5);
            this.hsvRangeSelectGroupBox.Controls.Add(this.label4);
            this.hsvRangeSelectGroupBox.Controls.Add(this.label3);
            this.hsvRangeSelectGroupBox.Controls.Add(this.label2);
            this.hsvRangeSelectGroupBox.Location = new System.Drawing.Point(12, 140);
            this.hsvRangeSelectGroupBox.Name = "hsvRangeSelectGroupBox";
            this.hsvRangeSelectGroupBox.Size = new System.Drawing.Size(458, 162);
            this.hsvRangeSelectGroupBox.TabIndex = 13;
            this.hsvRangeSelectGroupBox.TabStop = false;
            this.hsvRangeSelectGroupBox.Text = "自定义色带HSV范围：";
            // 
            // openDragDialogMaxValueButton
            // 
            this.openDragDialogMaxValueButton.Font = new System.Drawing.Font("宋体", 7F);
            this.openDragDialogMaxValueButton.Location = new System.Drawing.Point(375, 21);
            this.openDragDialogMaxValueButton.Name = "openDragDialogMaxValueButton";
            this.openDragDialogMaxValueButton.Size = new System.Drawing.Size(75, 23);
            this.openDragDialogMaxValueButton.TabIndex = 15;
            this.openDragDialogMaxValueButton.Text = "拖动选择";
            this.openDragDialogMaxValueButton.UseVisualStyleBackColor = true;
            this.openDragDialogMaxValueButton.Click += new System.EventHandler(this.openDragDialogMaxValueButton_Click);
            // 
            // openDragDialogMinValueButton
            // 
            this.openDragDialogMinValueButton.Font = new System.Drawing.Font("宋体", 7F);
            this.openDragDialogMinValueButton.Location = new System.Drawing.Point(148, 21);
            this.openDragDialogMinValueButton.Name = "openDragDialogMinValueButton";
            this.openDragDialogMinValueButton.Size = new System.Drawing.Size(75, 23);
            this.openDragDialogMinValueButton.TabIndex = 14;
            this.openDragDialogMinValueButton.Text = "拖动选择";
            this.openDragDialogMinValueButton.UseVisualStyleBackColor = true;
            this.openDragDialogMinValueButton.Click += new System.EventHandler(this.openDragDialogMinValueButton_Click);
            // 
            // maxValueNumericUpDown
            // 
            this.maxValueNumericUpDown.Location = new System.Drawing.Point(327, 123);
            this.maxValueNumericUpDown.Name = "maxValueNumericUpDown";
            this.maxValueNumericUpDown.Size = new System.Drawing.Size(120, 25);
            this.maxValueNumericUpDown.TabIndex = 13;
            this.maxValueNumericUpDown.Value = new decimal(new int[] {
            100,
            0,
            0,
            0});
            // 
            // maxSaturationNumericUpDown
            // 
            this.maxSaturationNumericUpDown.Location = new System.Drawing.Point(327, 88);
            this.maxSaturationNumericUpDown.Name = "maxSaturationNumericUpDown";
            this.maxSaturationNumericUpDown.Size = new System.Drawing.Size(120, 25);
            this.maxSaturationNumericUpDown.TabIndex = 12;
            this.maxSaturationNumericUpDown.Value = new decimal(new int[] {
            100,
            0,
            0,
            0});
            // 
            // endHueNumericUpDown
            // 
            this.endHueNumericUpDown.Location = new System.Drawing.Point(327, 52);
            this.endHueNumericUpDown.Maximum = new decimal(new int[] {
            360,
            0,
            0,
            0});
            this.endHueNumericUpDown.Name = "endHueNumericUpDown";
            this.endHueNumericUpDown.Size = new System.Drawing.Size(120, 25);
            this.endHueNumericUpDown.TabIndex = 11;
            this.endHueNumericUpDown.Value = new decimal(new int[] {
            360,
            0,
            0,
            0});
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(234, 125);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(47, 15);
            this.label7.TabIndex = 10;
            this.label7.Text = "Value";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(234, 90);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(87, 15);
            this.label8.TabIndex = 9;
            this.label8.Text = "Saturation";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(234, 54);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(31, 15);
            this.label9.TabIndex = 8;
            this.label9.Text = "Hue";
            // 
            // minValueNumericUpDown
            // 
            this.minValueNumericUpDown.Location = new System.Drawing.Point(103, 123);
            this.minValueNumericUpDown.Name = "minValueNumericUpDown";
            this.minValueNumericUpDown.Size = new System.Drawing.Size(120, 25);
            this.minValueNumericUpDown.TabIndex = 7;
            // 
            // minSaturationNumericUpDown
            // 
            this.minSaturationNumericUpDown.Location = new System.Drawing.Point(103, 88);
            this.minSaturationNumericUpDown.Name = "minSaturationNumericUpDown";
            this.minSaturationNumericUpDown.Size = new System.Drawing.Size(120, 25);
            this.minSaturationNumericUpDown.TabIndex = 6;
            // 
            // startHueNumericUpDown
            // 
            this.startHueNumericUpDown.Location = new System.Drawing.Point(103, 52);
            this.startHueNumericUpDown.Maximum = new decimal(new int[] {
            360,
            0,
            0,
            0});
            this.startHueNumericUpDown.Name = "startHueNumericUpDown";
            this.startHueNumericUpDown.Size = new System.Drawing.Size(120, 25);
            this.startHueNumericUpDown.TabIndex = 5;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(10, 125);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(47, 15);
            this.label6.TabIndex = 4;
            this.label6.Text = "Value";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(10, 90);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(87, 15);
            this.label5.TabIndex = 3;
            this.label5.Text = "Saturation";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(10, 54);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(31, 15);
            this.label4.TabIndex = 2;
            this.label4.Text = "Hue";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(234, 25);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(52, 15);
            this.label3.TabIndex = 1;
            this.label3.Text = "最大：";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(7, 25);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(52, 15);
            this.label2.TabIndex = 0;
            this.label2.Text = "最小：";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(8, 83);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(82, 15);
            this.label10.TabIndex = 14;
            this.label10.Text = "符号样式：";
            // 
            // symbolStyleComboBox
            // 
            this.symbolStyleComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.symbolStyleComboBox.FormattingEnabled = true;
            this.symbolStyleComboBox.Location = new System.Drawing.Point(111, 80);
            this.symbolStyleComboBox.Name = "symbolStyleComboBox";
            this.symbolStyleComboBox.Size = new System.Drawing.Size(156, 23);
            this.symbolStyleComboBox.TabIndex = 15;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(8, 9);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(82, 15);
            this.label11.TabIndex = 16;
            this.label11.Text = "目标图层：";
            // 
            // objectLayersComboBox
            // 
            this.objectLayersComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.objectLayersComboBox.FormattingEnabled = true;
            this.objectLayersComboBox.Location = new System.Drawing.Point(112, 6);
            this.objectLayersComboBox.Name = "objectLayersComboBox";
            this.objectLayersComboBox.Size = new System.Drawing.Size(156, 23);
            this.objectLayersComboBox.TabIndex = 17;
            this.objectLayersComboBox.SelectedIndexChanged += new System.EventHandler(this.objectLayersComboBox_SelectedIndexChanged);
            // 
            // isHsvRangeCustomizeCheckBox
            // 
            this.isHsvRangeCustomizeCheckBox.AutoSize = true;
            this.isHsvRangeCustomizeCheckBox.Location = new System.Drawing.Point(11, 109);
            this.isHsvRangeCustomizeCheckBox.Name = "isHsvRangeCustomizeCheckBox";
            this.isHsvRangeCustomizeCheckBox.Size = new System.Drawing.Size(104, 19);
            this.isHsvRangeCustomizeCheckBox.TabIndex = 18;
            this.isHsvRangeCustomizeCheckBox.Text = "自定义色带";
            this.isHsvRangeCustomizeCheckBox.UseVisualStyleBackColor = true;
            this.isHsvRangeCustomizeCheckBox.CheckedChanged += new System.EventHandler(this.isHsvRangeCustomizeCheckBox_CheckedChanged);
            // 
            // UniqueValueRendererConfigForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(482, 353);
            this.Controls.Add(this.isHsvRangeCustomizeCheckBox);
            this.Controls.Add(this.objectLayersComboBox);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.symbolStyleComboBox);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.hsvRangeSelectGroupBox);
            this.Controls.Add(this.cancelButton);
            this.Controls.Add(this.confirmButton);
            this.Controls.Add(this.fieldNamesComboBox);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Name = "UniqueValueRendererConfigForm";
            this.Text = "唯一值渲染 - 轻GIS";
            this.hsvRangeSelectGroupBox.ResumeLayout(false);
            this.hsvRangeSelectGroupBox.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.maxValueNumericUpDown)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.maxSaturationNumericUpDown)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.endHueNumericUpDown)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.minValueNumericUpDown)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.minSaturationNumericUpDown)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.startHueNumericUpDown)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox fieldNamesComboBox;
        private System.Windows.Forms.Button cancelButton;
        private System.Windows.Forms.Button confirmButton;
        private System.Windows.Forms.GroupBox hsvRangeSelectGroupBox;
        private System.Windows.Forms.NumericUpDown maxValueNumericUpDown;
        private System.Windows.Forms.NumericUpDown maxSaturationNumericUpDown;
        private System.Windows.Forms.NumericUpDown endHueNumericUpDown;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.NumericUpDown minValueNumericUpDown;
        private System.Windows.Forms.NumericUpDown minSaturationNumericUpDown;
        private System.Windows.Forms.NumericUpDown startHueNumericUpDown;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button openDragDialogMaxValueButton;
        private System.Windows.Forms.Button openDragDialogMinValueButton;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.ComboBox symbolStyleComboBox;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.ComboBox objectLayersComboBox;
        private System.Windows.Forms.CheckBox isHsvRangeCustomizeCheckBox;
    }
}