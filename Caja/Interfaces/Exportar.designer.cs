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
            this.TurnoLabel = new DevExpress.XtraEditors.LabelControl();
            this.TurnosCheckedComboBoxEdit = new DevExpress.XtraEditors.CheckedComboBoxEdit();
            this.TipoComboBoxEdit = new DevExpress.XtraEditors.ComboBoxEdit();
            this.ExportarRadButton = new Telerik.WinControls.UI.RadButton();
            this.ExportxtraFolderBrowserDialog = new DevExpress.XtraEditors.XtraFolderBrowserDialog(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.TurnosCheckedComboBoxEdit.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.TipoComboBoxEdit.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ExportarRadButton)).BeginInit();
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
            // TurnoLabel
            // 
            this.TurnoLabel.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.TurnoLabel.Appearance.Font = new System.Drawing.Font("Tahoma", 13F);
            this.TurnoLabel.Appearance.ForeColor = System.Drawing.Color.Black;
            this.TurnoLabel.Appearance.Options.UseBackColor = true;
            this.TurnoLabel.Appearance.Options.UseFont = true;
            this.TurnoLabel.Appearance.Options.UseForeColor = true;
            this.TurnoLabel.Location = new System.Drawing.Point(30, 83);
            this.TurnoLabel.LookAndFeel.SkinName = "High Contrast";
            this.TurnoLabel.LookAndFeel.UseDefaultLookAndFeel = false;
            this.TurnoLabel.Margin = new System.Windows.Forms.Padding(4);
            this.TurnoLabel.Name = "TurnoLabel";
            this.TurnoLabel.Size = new System.Drawing.Size(75, 27);
            this.TurnoLabel.TabIndex = 45;
            this.TurnoLabel.Text = "Turnos:";
            this.TurnoLabel.Visible = false;
            // 
            // TurnosCheckedComboBoxEdit
            // 
            this.TurnosCheckedComboBoxEdit.EditValue = "";
            this.TurnosCheckedComboBoxEdit.Location = new System.Drawing.Point(127, 84);
            this.TurnosCheckedComboBoxEdit.Name = "TurnosCheckedComboBoxEdit";
            this.TurnosCheckedComboBoxEdit.Properties.AllowMultiSelect = true;
            this.TurnosCheckedComboBoxEdit.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 13F);
            this.TurnosCheckedComboBoxEdit.Properties.Appearance.Options.UseFont = true;
            this.TurnosCheckedComboBoxEdit.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.TurnosCheckedComboBoxEdit.Properties.DataSource = typeof(CajaComun.Datos.Turno);
            this.TurnosCheckedComboBoxEdit.Properties.DisplayMember = "Descripcion";
            this.TurnosCheckedComboBoxEdit.Properties.SelectAllItemVisible = false;
            this.TurnosCheckedComboBoxEdit.Properties.ValueMember = "TurnoId";
            this.TurnosCheckedComboBoxEdit.Size = new System.Drawing.Size(307, 34);
            this.TurnosCheckedComboBoxEdit.TabIndex = 46;
            this.TurnosCheckedComboBoxEdit.Visible = false;
            // 
            // TipoComboBoxEdit
            // 
            this.TipoComboBoxEdit.EditValue = "Nomencladores";
            this.TipoComboBoxEdit.Location = new System.Drawing.Point(127, 27);
            this.TipoComboBoxEdit.Name = "TipoComboBoxEdit";
            this.TipoComboBoxEdit.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 13F);
            this.TipoComboBoxEdit.Properties.Appearance.Options.UseFont = true;
            this.TipoComboBoxEdit.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.TipoComboBoxEdit.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            this.TipoComboBoxEdit.Size = new System.Drawing.Size(307, 34);
            this.TipoComboBoxEdit.TabIndex = 44;
            this.TipoComboBoxEdit.SelectedIndexChanged += new System.EventHandler(this.TipoComboBoxEdit_SelectedIndexChanged);
            // 
            // ExportarRadButton
            // 
            this.ExportarRadButton.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ExportarRadButton.Image = ((System.Drawing.Image)(resources.GetObject("ExportarRadButton.Image")));
            this.ExportarRadButton.Location = new System.Drawing.Point(163, 140);
            this.ExportarRadButton.Margin = new System.Windows.Forms.Padding(19, 19, 19, 19);
            this.ExportarRadButton.Name = "ExportarRadButton";
            this.ExportarRadButton.Size = new System.Drawing.Size(139, 49);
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
            // Exportar
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(465, 209);
            this.Controls.Add(this.TurnosCheckedComboBoxEdit);
            this.Controls.Add(this.TurnoLabel);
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
            ((System.ComponentModel.ISupportInitialize)(this.TurnosCheckedComboBoxEdit.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.TipoComboBoxEdit.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ExportarRadButton)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private DevExpress.XtraEditors.LabelControl labelControl2;
        private Telerik.WinControls.UI.RadButton ExportarRadButton;
        private DevExpress.XtraEditors.ComboBoxEdit TipoComboBoxEdit;
        private DevExpress.XtraEditors.LabelControl TurnoLabel;
        private DevExpress.XtraEditors.CheckedComboBoxEdit TurnosCheckedComboBoxEdit;
        private DevExpress.XtraEditors.XtraFolderBrowserDialog ExportxtraFolderBrowserDialog;
    }
}