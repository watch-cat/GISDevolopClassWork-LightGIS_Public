
namespace GISDevolopClassWork01
{
    partial class RGBSimpleRendererConfigForm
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
            this.colorDisplayLabel = new System.Windows.Forms.Label();
            this.setRGBColorButton = new System.Windows.Forms.Button();
            this.cancelButton = new System.Windows.Forms.Button();
            this.confirmButton = new System.Windows.Forms.Button();
            this.colorDialog = new System.Windows.Forms.ColorDialog();
            this.SuspendLayout();
            // 
            // objectLayersComboBox
            // 
            this.objectLayersComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.objectLayersComboBox.FormattingEnabled = true;
            this.objectLayersComboBox.Location = new System.Drawing.Point(116, 9);
            this.objectLayersComboBox.Name = "objectLayersComboBox";
            this.objectLayersComboBox.Size = new System.Drawing.Size(266, 23);
            this.objectLayersComboBox.TabIndex = 19;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(12, 12);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(82, 15);
            this.label11.TabIndex = 18;
            this.label11.Text = "目标图层：";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 74);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(52, 15);
            this.label1.TabIndex = 20;
            this.label1.Text = "颜色：";
            // 
            // colorDisplayLabel
            // 
            this.colorDisplayLabel.BackColor = System.Drawing.Color.Black;
            this.colorDisplayLabel.ForeColor = System.Drawing.Color.Transparent;
            this.colorDisplayLabel.Location = new System.Drawing.Point(135, 53);
            this.colorDisplayLabel.Name = "colorDisplayLabel";
            this.colorDisplayLabel.Size = new System.Drawing.Size(50, 50);
            this.colorDisplayLabel.TabIndex = 21;
            this.colorDisplayLabel.Text = "  ";
            // 
            // setRGBColorButton
            // 
            this.setRGBColorButton.Location = new System.Drawing.Point(225, 65);
            this.setRGBColorButton.Name = "setRGBColorButton";
            this.setRGBColorButton.Size = new System.Drawing.Size(88, 33);
            this.setRGBColorButton.TabIndex = 22;
            this.setRGBColorButton.Text = "设置颜色";
            this.setRGBColorButton.UseVisualStyleBackColor = true;
            this.setRGBColorButton.Click += new System.EventHandler(this.setRGBColorButton_Click);
            // 
            // cancelButton
            // 
            this.cancelButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.cancelButton.Location = new System.Drawing.Point(299, 131);
            this.cancelButton.Name = "cancelButton";
            this.cancelButton.Size = new System.Drawing.Size(92, 32);
            this.cancelButton.TabIndex = 24;
            this.cancelButton.Text = "取消";
            this.cancelButton.UseVisualStyleBackColor = true;
            this.cancelButton.Click += new System.EventHandler(this.cancelButton_Click);
            // 
            // confirmButton
            // 
            this.confirmButton.Location = new System.Drawing.Point(178, 131);
            this.confirmButton.Name = "confirmButton";
            this.confirmButton.Size = new System.Drawing.Size(94, 32);
            this.confirmButton.TabIndex = 23;
            this.confirmButton.Text = "确定";
            this.confirmButton.UseVisualStyleBackColor = true;
            this.confirmButton.Click += new System.EventHandler(this.confirmButton_Click);
            // 
            // RGBSimpleRendererConfigForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(399, 170);
            this.Controls.Add(this.cancelButton);
            this.Controls.Add(this.confirmButton);
            this.Controls.Add(this.setRGBColorButton);
            this.Controls.Add(this.colorDisplayLabel);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.objectLayersComboBox);
            this.Controls.Add(this.label11);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "RGBSimpleRendererConfigForm";
            this.Text = "RGB简单渲染 - 轻GIS";
            this.Shown += new System.EventHandler(this.RGBSimpleRendererConfigForm_Shown);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox objectLayersComboBox;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label colorDisplayLabel;
        private System.Windows.Forms.Button setRGBColorButton;
        private System.Windows.Forms.Button cancelButton;
        private System.Windows.Forms.Button confirmButton;
        private System.Windows.Forms.ColorDialog colorDialog;
    }
}