namespace Caja.Interfaces
{
    partial class EncriptarSql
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
            this.labelControl1 = new DevExpress.XtraEditors.LabelControl();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.FicherotextBox = new System.Windows.Forms.TextBox();
            this.EncriptaradButton = new Telerik.WinControls.UI.RadButton();
            this.ExaminarButton = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.EncriptaradButton)).BeginInit();
            this.SuspendLayout();
            // 
            // labelControl1
            // 
            this.labelControl1.Appearance.Font = new System.Drawing.Font("Tahoma", 13F);
            this.labelControl1.Appearance.ForeColor = System.Drawing.Color.Black;
            this.labelControl1.Location = new System.Drawing.Point(12, 26);
            this.labelControl1.LookAndFeel.SkinName = "High Contrast";
            this.labelControl1.LookAndFeel.UseDefaultLookAndFeel = false;
            this.labelControl1.Name = "labelControl1";
            this.labelControl1.Size = new System.Drawing.Size(94, 21);
            this.labelControl1.TabIndex = 29;
            this.labelControl1.Text = "Fichero SQL:";
            // 
            // FicherotextBox
            // 
            this.FicherotextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FicherotextBox.Location = new System.Drawing.Point(112, 25);
            this.FicherotextBox.Name = "FicherotextBox";
            this.FicherotextBox.Size = new System.Drawing.Size(315, 26);
            this.FicherotextBox.TabIndex = 31;
            // 
            // EncriptaradButton
            // 
            this.EncriptaradButton.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.EncriptaradButton.Image = global::Caja.Properties.Resources.ok;
            this.EncriptaradButton.Location = new System.Drawing.Point(185, 79);
            this.EncriptaradButton.Name = "EncriptaradButton";
            this.EncriptaradButton.Size = new System.Drawing.Size(141, 40);
            this.EncriptaradButton.TabIndex = 32;
            this.EncriptaradButton.Tag = "";
            this.EncriptaradButton.Text = "&Encriptar";
            this.EncriptaradButton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.EncriptaradButton.Click += new System.EventHandler(this.EncriptaradButton_Click);
            // 
            // ExaminarButton
            // 
            this.ExaminarButton.Image = global::Caja.Properties.Resources.Open_24x24;
            this.ExaminarButton.ImageLocation = DevExpress.XtraEditors.ImageLocation.MiddleCenter;
            this.ExaminarButton.Location = new System.Drawing.Point(433, 19);
            this.ExaminarButton.LookAndFeel.SkinName = "Summer 2008";
            this.ExaminarButton.LookAndFeel.UseDefaultLookAndFeel = false;
            this.ExaminarButton.Name = "ExaminarButton";
            this.ExaminarButton.Size = new System.Drawing.Size(54, 34);
            this.ExaminarButton.TabIndex = 2;
            this.ExaminarButton.ToolTip = "Buscar fichero en disco";
            this.ExaminarButton.Click += new System.EventHandler(this.ExaminarButton_Click);
            // 
            // EncriptarSql
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(500, 140);
            this.Controls.Add(this.ExaminarButton);
            this.Controls.Add(this.EncriptaradButton);
            this.Controls.Add(this.FicherotextBox);
            this.Controls.Add(this.labelControl1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "EncriptarSql";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "EncriptarSql";
            ((System.ComponentModel.ISupportInitialize)(this.EncriptaradButton)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private DevExpress.XtraEditors.LabelControl labelControl1;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.TextBox FicherotextBox;
        private Telerik.WinControls.UI.RadButton EncriptaradButton;
        private DevExpress.XtraEditors.SimpleButton ExaminarButton;

    }
}