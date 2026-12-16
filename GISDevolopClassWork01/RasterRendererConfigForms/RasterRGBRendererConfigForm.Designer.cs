
namespace GISDevolopClassWork01
{
    partial class RasterRGBRendererConfigForm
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
            this.redMappingComboBox = new System.Windows.Forms.ComboBox();
            this.greenMappingComboBox = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.blueMappingComboBox = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.cancelButton = new System.Windows.Forms.Button();
            this.confirmButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // objectLayersComboBox
            // 
            this.objectLayersComboBox.FormattingEnabled = true;
            this.objectLayersComboBox.Location = new System.Drawing.Point(113, 11);
            this.objectLayersComboBox.Name = "objectLayersComboBox";
            this.objectLayersComboBox.Size = new System.Drawing.Size(156, 23);
            this.objectLayersComboBox.TabIndex = 19;
            this.objectLayersComboBox.SelectedIndexChanged += new System.EventHandler(this.objectLayersComboBox_SelectedIndexChanged);
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(9, 14);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(82, 15);
            this.label11.TabIndex = 18;
            this.label11.Text = "目标图层：";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(110, 76);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(76, 15);
            this.label1.TabIndex = 20;
            this.label1.Text = "Red映射：";
            // 
            // redMappingComboBox
            // 
            this.redMappingComboBox.FormattingEnabled = true;
            this.redMappingComboBox.Location = new System.Drawing.Point(214, 74);
            this.redMappingComboBox.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.redMappingComboBox.Name = "redMappingComboBox";
            this.redMappingComboBox.Size = new System.Drawing.Size(156, 23);
            this.redMappingComboBox.TabIndex = 21;
            // 
            // greenMappingComboBox
            // 
            this.greenMappingComboBox.FormattingEnabled = true;
            this.greenMappingComboBox.Location = new System.Drawing.Point(214, 116);
            this.greenMappingComboBox.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.greenMappingComboBox.Name = "greenMappingComboBox";
            this.greenMappingComboBox.Size = new System.Drawing.Size(156, 23);
            this.greenMappingComboBox.TabIndex = 23;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(110, 118);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(92, 15);
            this.label2.TabIndex = 22;
            this.label2.Text = "Green映射：";
            // 
            // blueMappingComboBox
            // 
            this.blueMappingComboBox.FormattingEnabled = true;
            this.blueMappingComboBox.Location = new System.Drawing.Point(214, 161);
            this.blueMappingComboBox.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.blueMappingComboBox.Name = "blueMappingComboBox";
            this.blueMappingComboBox.Size = new System.Drawing.Size(156, 23);
            this.blueMappingComboBox.TabIndex = 25;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(110, 163);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(84, 15);
            this.label3.TabIndex = 24;
            this.label3.Text = "Blue映射：";
            // 
            // cancelButton
            // 
            this.cancelButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.cancelButton.Location = new System.Drawing.Point(369, 250);
            this.cancelButton.Name = "cancelButton";
            this.cancelButton.Size = new System.Drawing.Size(92, 32);
            this.cancelButton.TabIndex = 27;
            this.cancelButton.Text = "取消";
            this.cancelButton.UseVisualStyleBackColor = true;
            // 
            // confirmButton
            // 
            this.confirmButton.Location = new System.Drawing.Point(249, 250);
            this.confirmButton.Name = "confirmButton";
            this.confirmButton.Size = new System.Drawing.Size(94, 32);
            this.confirmButton.TabIndex = 26;
            this.confirmButton.Text = "确定";
            this.confirmButton.UseVisualStyleBackColor = true;
            this.confirmButton.Click += new System.EventHandler(this.confirmButton_Click);
            // 
            // RasterRGBRendererConfigForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(482, 291);
            this.Controls.Add(this.cancelButton);
            this.Controls.Add(this.confirmButton);
            this.Controls.Add(this.blueMappingComboBox);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.greenMappingComboBox);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.redMappingComboBox);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.objectLayersComboBox);
            this.Controls.Add(this.label11);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.MaximizeBox = false;
            this.Name = "RasterRGBRendererConfigForm";
            this.Text = "栅格RGB波段映射 - 轻GIS";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox objectLayersComboBox;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox redMappingComboBox;
        private System.Windows.Forms.ComboBox greenMappingComboBox;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox blueMappingComboBox;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button cancelButton;
        private System.Windows.Forms.Button confirmButton;
    }
}