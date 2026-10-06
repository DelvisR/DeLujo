namespace Caja.Interfaces
{
    partial class Exportar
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Exportar));
            this.labelControl2 = new DevExpress.XtraEditors.LabelControl();
            this.OpcionLabel = new DevExpress.XtraEditors.LabelControl();
            this.OpcionCheckedComboBoxEdit = new DevExpress.XtraEditors.CheckedComboBoxEdit();
            this.TipoComboBoxEdit = new DevExpress.XtraEditors.ComboBoxEdit();
            this.ExportarRadButton = new Telerik.WinControls.UI.RadButton();
            this.ExportxtraFolderBrowserDialog = new DevExpress.XtraEditors.XtraFolderBrowserDialog(this.components);
            this.CajaLookUpEdit = new DevExpress.XtraEditors.LookUpEdit();
            this.cajaLabel = new DevExpress.XtraEditors.LabelControl();
            this.VentaATelefonoCheckEdit = new DevExpress.XtraEditors.CheckEdit();
            this.ConInventarioTelefonoCheckEdit = new DevExpress.XtraEditors.CheckEdit();
            this.cajasBindingSource = new System.Windows.Forms.BindingSource(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.OpcionCheckedComboBoxEdit.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.TipoComboBoxEdit.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ExportarRadButton)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.CajaLookUpEdit.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.VentaATelefonoCheckEdit.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ConInventarioTelefonoCheckEdit.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cajasBindingSource)).BeginInit();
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
            this.labelControl2.Size = new System.Drawing.Size(90, 27);
            this.labelControl2.TabIndex = 42;
            this.labelControl2.Text = "Exportar:";
            // 
            // OpcionLabel
            // 
            this.OpcionLabel.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.OpcionLabel.Appearance.Font = new System.Drawing.Font("Tahoma", 13F);
            this.OpcionLabel.Appearance.ForeColor = System.Drawing.Color.Black;
            this.OpcionLabel.Appearance.Options.UseBackColor = true;
            this.OpcionLabel.Appearance.Options.UseFont = true;
            this.OpcionLabel.Appearance.Options.UseForeColor = true;
            this.OpcionLabel.Location = new System.Drawing.Point(29, 105);
            this.OpcionLabel.LookAndFeel.SkinName = "High Contrast";
            this.OpcionLabel.LookAndFeel.UseDefaultLookAndFeel = false;
            this.OpcionLabel.Margin = new System.Windows.Forms.Padding(4);
            this.OpcionLabel.Name = "OpcionLabel";
            this.OpcionLabel.Size = new System.Drawing.Size(80, 27);
            this.OpcionLabel.TabIndex = 45;
            this.OpcionLabel.Text = "Transfs:";
            this.OpcionLabel.Visible = false;
            // 
            // OpcionCheckedComboBoxEdit
            // 
            this.OpcionCheckedComboBoxEdit.EditValue = "";
            this.OpcionCheckedComboBoxEdit.Location = new System.Drawing.Point(149, 96);
            this.OpcionCheckedComboBoxEdit.Name = "OpcionCheckedComboBoxEdit";
            this.OpcionCheckedComboBoxEdit.Properties.AllowMultiSelect = true;
            this.OpcionCheckedComboBoxEdit.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 13F);
            this.OpcionCheckedComboBoxEdit.Properties.Appearance.Options.UseFont = true;
            this.OpcionCheckedComboBoxEdit.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.OpcionCheckedComboBoxEdit.Properties.DataSource = typeof(CajaComun.Datos.Turno);
            this.OpcionCheckedComboBoxEdit.Properties.DisplayMember = "Descripcion";
            this.OpcionCheckedComboBoxEdit.Properties.SelectAllItemVisible = false;
            this.OpcionCheckedComboBoxEdit.Properties.ValueMember = "Id";
            this.OpcionCheckedComboBoxEdit.Size = new System.Drawing.Size(418, 34);
            this.OpcionCheckedComboBoxEdit.TabIndex = 46;
            this.OpcionCheckedComboBoxEdit.Visible = false;
            // 
            // TipoComboBoxEdit
            // 
            this.TipoComboBoxEdit.EditValue = "Nomencladores";
            this.TipoComboBoxEdit.Location = new System.Drawing.Point(149, 27);
            this.TipoComboBoxEdit.Name = "TipoComboBoxEdit";
            this.TipoComboBoxEdit.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 13F);
            this.TipoComboBoxEdit.Properties.Appearance.Options.UseFont = true;
            this.TipoComboBoxEdit.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.TipoComboBoxEdit.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            this.TipoComboBoxEdit.Size = new System.Drawing.Size(418, 34);
            this.TipoComboBoxEdit.TabIndex = 44;
            this.TipoComboBoxEdit.SelectedIndexChanged += new System.EventHandler(this.TipoComboBoxEdit_SelectedIndexChanged);
            // 
            // ExportarRadButton
            // 
            this.ExportarRadButton.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ExportarRadButton.Image = ((System.Drawing.Image)(resources.GetObject("ExportarRadButton.Image")));
            this.ExportarRadButton.Location = new System.Drawing.Point(238, 190);
            this.ExportarRadButton.Margin = new System.Windows.Forms.Padding(881, 881, 881, 881);
            this.ExportarRadButton.Name = "ExportarRadButton";
            this.ExportarRadButton.Size = new System.Drawing.Size(155, 58);
            this.ExportarRadButton.TabIndex = 43;
            this.ExportarRadButton.Tag = "";
            this.ExportarRadButton.Text = "&Exportar";
            this.ExportarRadButton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.ExportarRadButton.Click += new System.EventHandler(this.ExportarRadButton_Click);
            // 
            // ExportxtraFolderBrowserDialog
            // 
            this.ExportxtraFolderBrowserDialog.Description = "Seleccione la carpeta donde desea salvar los datos exportados";
            this.ExportxtraFolderBrowserDialog.DialogStyle = DevExpress.Utils.CommonDialogs.FolderBrowserDialogStyle.Wide;
            this.ExportxtraFolderBrowserDialog.Title = "Carpeta para la Exportación";
            // 
            // CajaLookUpEdit
            // 
            this.CajaLookUpEdit.Location = new System.Drawing.Point(149, 96);
            this.CajaLookUpEdit.Name = "CajaLookUpEdit";
            this.CajaLookUpEdit.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 13F);
            this.CajaLookUpEdit.Properties.Appearance.Options.UseFont = true;
            this.CajaLookUpEdit.Properties.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup;
            this.CajaLookUpEdit.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.CajaLookUpEdit.Properties.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] {
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("NoCaja", "No Caja", 56, DevExpress.Utils.FormatType.None, "", true, DevExpress.Utils.HorzAlignment.Center, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default),
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Descripcion", "Descripcion", 76, DevExpress.Utils.FormatType.None, "", true, DevExpress.Utils.HorzAlignment.Near, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default),
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("NombreArea", "Área Principal", 75, DevExpress.Utils.FormatType.None, "", true, DevExpress.Utils.HorzAlignment.Near, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default)});
            this.CajaLookUpEdit.Properties.DataSource = this.cajasBindingSource;
            this.CajaLookUpEdit.Properties.DisplayMember = "Descripcion";
            this.CajaLookUpEdit.Properties.NullText = "";
            this.CajaLookUpEdit.Properties.ValueMember = "CajaId";
            this.CajaLookUpEdit.Size = new System.Drawing.Size(418, 34);
            this.CajaLookUpEdit.TabIndex = 47;
            this.CajaLookUpEdit.ToolTip = "Caja que contiene los productos";
            this.CajaLookUpEdit.Visible = false;
            // 
            // cajaLabel
            // 
            this.cajaLabel.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.cajaLabel.Appearance.Font = new System.Drawing.Font("Tahoma", 13F);
            this.cajaLabel.Appearance.ForeColor = System.Drawing.Color.Black;
            this.cajaLabel.Appearance.Options.UseBackColor = true;
            this.cajaLabel.Appearance.Options.UseFont = true;
            this.cajaLabel.Appearance.Options.UseForeColor = true;
            this.cajaLabel.Location = new System.Drawing.Point(31, 103);
            this.cajaLabel.LookAndFeel.SkinName = "High Contrast";
            this.cajaLabel.LookAndFeel.UseDefaultLookAndFeel = false;
            this.cajaLabel.Margin = new System.Windows.Forms.Padding(4);
            this.cajaLabel.Name = "cajaLabel";
            this.cajaLabel.Size = new System.Drawing.Size(51, 27);
            this.cajaLabel.TabIndex = 48;
            this.cajaLabel.Text = "Caja:";
            this.cajaLabel.Visible = false;
            // 
            // VentaATelefonoCheckEdit
            // 
            this.VentaATelefonoCheckEdit.Location = new System.Drawing.Point(29, 64);
            this.VentaATelefonoCheckEdit.Name = "VentaATelefonoCheckEdit";
            this.VentaATelefonoCheckEdit.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.VentaATelefonoCheckEdit.Properties.Appearance.Options.UseFont = true;
            this.VentaATelefonoCheckEdit.Properties.AutoHeight = false;
            this.VentaATelefonoCheckEdit.Properties.Caption = "Teléfono:";
            this.VentaATelefonoCheckEdit.Properties.GlyphAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.VentaATelefonoCheckEdit.Size = new System.Drawing.Size(137, 30);
            this.VentaATelefonoCheckEdit.TabIndex = 50;
            this.VentaATelefonoCheckEdit.Visible = false;
            this.VentaATelefonoCheckEdit.CheckedChanged += new System.EventHandler(this.VentaATelefonoCheckEdit_CheckedChanged);
            // 
            // ConInventarioTelefonoCheckEdit
            // 
            this.ConInventarioTelefonoCheckEdit.Location = new System.Drawing.Point(29, 64);
            this.ConInventarioTelefonoCheckEdit.Name = "ConInventarioTelefonoCheckEdit";
            this.ConInventarioTelefonoCheckEdit.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ConInventarioTelefonoCheckEdit.Properties.Appearance.Options.UseFont = true;
            this.ConInventarioTelefonoCheckEdit.Properties.AutoHeight = false;
            this.ConInventarioTelefonoCheckEdit.Properties.Caption = "Inventario:";
            this.ConInventarioTelefonoCheckEdit.Properties.GlyphAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.ConInventarioTelefonoCheckEdit.Size = new System.Drawing.Size(135, 32);
            this.ConInventarioTelefonoCheckEdit.TabIndex = 51;
            this.ConInventarioTelefonoCheckEdit.Visible = false;
            // 
            // cajasBindingSource
            // 
            this.cajasBindingSource.DataSource = typeof(CajaComun.Datos.Caja);
            // 
            // Exportar
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(598, 263);
            this.Controls.Add(this.ConInventarioTelefonoCheckEdit);
            this.Controls.Add(this.VentaATelefonoCheckEdit);
            this.Controls.Add(this.cajaLabel);
            this.Controls.Add(this.CajaLookUpEdit);
            this.Controls.Add(this.OpcionCheckedComboBoxEdit);
            this.Controls.Add(this.OpcionLabel);
            this.Controls.Add(this.TipoComboBoxEdit);
            this.Controls.Add(this.ExportarRadButton);
            this.Controls.Add(this.labelControl2);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Exportar";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Exportar Elementos";
            ((System.ComponentModel.ISupportInitialize)(this.OpcionCheckedComboBoxEdit.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.TipoComboBoxEdit.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ExportarRadButton)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.CajaLookUpEdit.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.VentaATelefonoCheckEdit.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ConInventarioTelefonoCheckEdit.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cajasBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private DevExpress.XtraEditors.LabelControl labelControl2;
        private Telerik.WinControls.UI.RadButton ExportarRadButton;
        private DevExpress.XtraEditors.ComboBoxEdit TipoComboBoxEdit;
        private DevExpress.XtraEditors.LabelControl OpcionLabel;
        private DevExpress.XtraEditors.CheckedComboBoxEdit OpcionCheckedComboBoxEdit;
        private DevExpress.XtraEditors.XtraFolderBrowserDialog ExportxtraFolderBrowserDialog;
        private System.Windows.Forms.BindingSource cajasBindingSource;
        private DevExpress.XtraEditors.LookUpEdit CajaLookUpEdit;
        private DevExpress.XtraEditors.LabelControl cajaLabel;
        private DevExpress.XtraEditors.CheckEdit VentaATelefonoCheckEdit;
        private DevExpress.XtraEditors.CheckEdit ConInventarioTelefonoCheckEdit;
    }
}