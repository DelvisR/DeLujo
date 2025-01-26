namespace Caja.Interfaces
{
    partial class GenerarQR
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(GenerarQR));
            this.labelControl2 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl1 = new DevExpress.XtraEditors.LabelControl();
            this.urlText = new DevExpress.XtraEditors.TextEdit();
            this.CajaLookUpEdit = new DevExpress.XtraEditors.LookUpEdit();
            this.cajaBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.QRPpictureBox = new System.Windows.Forms.PictureBox();
            this.ExportxtraSaveFileDialog = new DevExpress.XtraEditors.XtraSaveFileDialog(this.components);
            this.ExportButton = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.urlText.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.CajaLookUpEdit.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cajaBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.QRPpictureBox)).BeginInit();
            this.SuspendLayout();
            // 
            // labelControl2
            // 
            this.labelControl2.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.labelControl2.Appearance.Font = new System.Drawing.Font("Tahoma", 13F);
            this.labelControl2.Appearance.ForeColor = System.Drawing.Color.Black;
            this.labelControl2.Appearance.Options.UseBackColor = true;
            this.labelControl2.Appearance.Options.UseFont = true;
            this.labelControl2.Appearance.Options.UseForeColor = true;
            this.labelControl2.Location = new System.Drawing.Point(30, 30);
            this.labelControl2.LookAndFeel.SkinName = "High Contrast";
            this.labelControl2.LookAndFeel.UseDefaultLookAndFeel = false;
            this.labelControl2.Margin = new System.Windows.Forms.Padding(4);
            this.labelControl2.Name = "labelControl2";
            this.labelControl2.Size = new System.Drawing.Size(51, 27);
            this.labelControl2.TabIndex = 42;
            this.labelControl2.Text = "Caja:";
            // 
            // labelControl1
            // 
            this.labelControl1.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.labelControl1.Appearance.Font = new System.Drawing.Font("Tahoma", 13F);
            this.labelControl1.Appearance.ForeColor = System.Drawing.Color.Black;
            this.labelControl1.Appearance.Options.UseBackColor = true;
            this.labelControl1.Appearance.Options.UseFont = true;
            this.labelControl1.Appearance.Options.UseForeColor = true;
            this.labelControl1.Location = new System.Drawing.Point(30, 106);
            this.labelControl1.LookAndFeel.SkinName = "High Contrast";
            this.labelControl1.LookAndFeel.UseDefaultLookAndFeel = false;
            this.labelControl1.Margin = new System.Windows.Forms.Padding(4);
            this.labelControl1.Name = "labelControl1";
            this.labelControl1.Size = new System.Drawing.Size(35, 27);
            this.labelControl1.TabIndex = 46;
            this.labelControl1.Text = "Url:";
            // 
            // urlText
            // 
            this.urlText.EditValue = "https://localhost";
            this.urlText.Location = new System.Drawing.Point(94, 106);
            this.urlText.Name = "urlText";
            this.urlText.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 13F);
            this.urlText.Properties.Appearance.Options.UseFont = true;
            this.urlText.Size = new System.Drawing.Size(335, 34);
            this.urlText.TabIndex = 47;
            this.urlText.EditValueChanged += new System.EventHandler(this.urlText_EditValueChanged);
            // 
            // CajaLookUpEdit
            // 
            this.CajaLookUpEdit.Location = new System.Drawing.Point(94, 27);
            this.CajaLookUpEdit.Name = "CajaLookUpEdit";
            this.CajaLookUpEdit.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 13F);
            this.CajaLookUpEdit.Properties.Appearance.Options.UseFont = true;
            this.CajaLookUpEdit.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.CajaLookUpEdit.Properties.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] {
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Descripcion", "")});
            this.CajaLookUpEdit.Properties.DataSource = this.cajaBindingSource;
            this.CajaLookUpEdit.Properties.DisplayMember = "Descripcion";
            this.CajaLookUpEdit.Properties.NullText = "";
            this.CajaLookUpEdit.Properties.ValueMember = "CajaId";
            this.CajaLookUpEdit.Size = new System.Drawing.Size(335, 34);
            this.CajaLookUpEdit.TabIndex = 0;
            this.CajaLookUpEdit.EditValueChanged += new System.EventHandler(this.CajaLookUpEdit_EditValueChanged);
            // 
            // cajaBindingSource
            // 
            this.cajaBindingSource.DataSource = typeof(CajaComun.Datos.Caja);
            // 
            // QRPpictureBox
            // 
            this.QRPpictureBox.InitialImage = null;
            this.QRPpictureBox.Location = new System.Drawing.Point(463, 30);
            this.QRPpictureBox.Name = "QRPpictureBox";
            this.QRPpictureBox.Size = new System.Drawing.Size(230, 230);
            this.QRPpictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.QRPpictureBox.TabIndex = 45;
            this.QRPpictureBox.TabStop = false;
            // 
            // ExportxtraSaveFileDialog
            // 
            this.ExportxtraSaveFileDialog.DefaultExt = "png";
            this.ExportxtraSaveFileDialog.Title = "Salvar como...";
            // 
            // ExportButton
            // 
            this.ExportButton.Appearance.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            this.ExportButton.Appearance.Options.UseFont = true;
            this.ExportButton.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("simpleButton1.ImageOptions.Image")));
            this.ExportButton.Location = new System.Drawing.Point(94, 215);
            this.ExportButton.Name = "ExportButton";
            this.ExportButton.Size = new System.Drawing.Size(335, 45);
            this.ExportButton.TabIndex = 48;
            this.ExportButton.Text = "Exportar QR a disco";
            this.ExportButton.Click += new System.EventHandler(this.ExportButton_Click);
            // 
            // GenerarQR
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(726, 305);
            this.Controls.Add(this.ExportButton);
            this.Controls.Add(this.urlText);
            this.Controls.Add(this.labelControl1);
            this.Controls.Add(this.CajaLookUpEdit);
            this.Controls.Add(this.QRPpictureBox);
            this.Controls.Add(this.labelControl2);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "GenerarQR";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Generar QR";
            ((System.ComponentModel.ISupportInitialize)(this.urlText.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.CajaLookUpEdit.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cajaBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.QRPpictureBox)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private DevExpress.XtraEditors.LabelControl labelControl2;
        private System.Windows.Forms.PictureBox QRPpictureBox;
        private DevExpress.XtraEditors.LookUpEdit CajaLookUpEdit;
        private System.Windows.Forms.BindingSource cajaBindingSource;
        private DevExpress.XtraEditors.LabelControl labelControl1;
        private DevExpress.XtraEditors.TextEdit urlText;
        private DevExpress.XtraEditors.XtraSaveFileDialog ExportxtraSaveFileDialog;
        private DevExpress.XtraEditors.SimpleButton ExportButton;
    }
}