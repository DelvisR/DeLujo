namespace Caja.Interfaces
{
    partial class Importar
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Importar));
            DevExpress.XtraEditors.Controls.EditorButtonImageOptions editorButtonImageOptions2 = new DevExpress.XtraEditors.Controls.EditorButtonImageOptions();
            DevExpress.Utils.SerializableAppearanceObject serializableAppearanceObject5 = new DevExpress.Utils.SerializableAppearanceObject();
            DevExpress.Utils.SerializableAppearanceObject serializableAppearanceObject6 = new DevExpress.Utils.SerializableAppearanceObject();
            DevExpress.Utils.SerializableAppearanceObject serializableAppearanceObject7 = new DevExpress.Utils.SerializableAppearanceObject();
            DevExpress.Utils.SerializableAppearanceObject serializableAppearanceObject8 = new DevExpress.Utils.SerializableAppearanceObject();
            this.labelControl2 = new DevExpress.XtraEditors.LabelControl();
            this.ExportarRadButton = new Telerik.WinControls.UI.RadButton();
            this.TipoComboBoxEdit = new DevExpress.XtraEditors.ComboBoxEdit();
            this.ImportarxtraOpenFileDialog = new DevExpress.XtraEditors.XtraOpenFileDialog(this.components);
            this.PathButtonEdit = new DevExpress.XtraEditors.ButtonEdit();
            this.labelControl1 = new DevExpress.XtraEditors.LabelControl();
            this.MovsCheckedComboBoxEdit = new DevExpress.XtraEditors.CheckedComboBoxEdit();
            this.MovsLabel = new DevExpress.XtraEditors.LabelControl();
            ((System.ComponentModel.ISupportInitialize)(this.ExportarRadButton)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.TipoComboBoxEdit.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PathButtonEdit.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.MovsCheckedComboBoxEdit.Properties)).BeginInit();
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
            this.labelControl2.Size = new System.Drawing.Size(93, 27);
            this.labelControl2.TabIndex = 42;
            this.labelControl2.Text = "Importar:";
            // 
            // ExportarRadButton
            // 
            this.ExportarRadButton.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ExportarRadButton.Image = ((System.Drawing.Image)(resources.GetObject("ExportarRadButton.Image")));
            this.ExportarRadButton.Location = new System.Drawing.Point(186, 199);
            this.ExportarRadButton.Margin = new System.Windows.Forms.Padding(24, 24, 24, 24);
            this.ExportarRadButton.Name = "ExportarRadButton";
            this.ExportarRadButton.Size = new System.Drawing.Size(140, 45);
            this.ExportarRadButton.TabIndex = 43;
            this.ExportarRadButton.Tag = "";
            this.ExportarRadButton.Text = "&Importar";
            this.ExportarRadButton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.ExportarRadButton.Click += new System.EventHandler(this.ExportarRadButton_Click);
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
            // PathButtonEdit
            // 
            this.PathButtonEdit.Location = new System.Drawing.Point(127, 86);
            this.PathButtonEdit.Name = "PathButtonEdit";
            this.PathButtonEdit.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 13F);
            this.PathButtonEdit.Properties.Appearance.Options.UseFont = true;
            editorButtonImageOptions2.Image = ((System.Drawing.Image)(resources.GetObject("editorButtonImageOptions2.Image")));
            this.PathButtonEdit.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Glyph, "Buscar archivo", -1, true, true, false, editorButtonImageOptions2, new DevExpress.Utils.KeyShortcut(System.Windows.Forms.Keys.None), serializableAppearanceObject5, serializableAppearanceObject6, serializableAppearanceObject7, serializableAppearanceObject8, "Clic para examinar", null, null, DevExpress.Utils.ToolTipAnchor.Default)});
            this.PathButtonEdit.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
            this.PathButtonEdit.Size = new System.Drawing.Size(307, 42);
            this.PathButtonEdit.TabIndex = 45;
            this.PathButtonEdit.ButtonClick += new DevExpress.XtraEditors.Controls.ButtonPressedEventHandler(this.PathButtonEdit_ButtonClick);
            this.PathButtonEdit.Click += new System.EventHandler(this.PathButtonEdit_Click);
            // 
            // labelControl1
            // 
            this.labelControl1.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.labelControl1.Appearance.Font = new System.Drawing.Font("Tahoma", 13F);
            this.labelControl1.Appearance.ForeColor = System.Drawing.Color.Black;
            this.labelControl1.Appearance.Options.UseBackColor = true;
            this.labelControl1.Appearance.Options.UseFont = true;
            this.labelControl1.Appearance.Options.UseForeColor = true;
            this.labelControl1.Location = new System.Drawing.Point(30, 93);
            this.labelControl1.LookAndFeel.SkinName = "High Contrast";
            this.labelControl1.LookAndFeel.UseDefaultLookAndFeel = false;
            this.labelControl1.Margin = new System.Windows.Forms.Padding(4);
            this.labelControl1.Name = "labelControl1";
            this.labelControl1.Size = new System.Drawing.Size(79, 27);
            this.labelControl1.TabIndex = 46;
            this.labelControl1.Text = "Archivo:";
            // 
            // MovsCheckedComboBoxEdit
            // 
            this.MovsCheckedComboBoxEdit.EditValue = "";
            this.MovsCheckedComboBoxEdit.Location = new System.Drawing.Point(127, 152);
            this.MovsCheckedComboBoxEdit.Name = "MovsCheckedComboBoxEdit";
            this.MovsCheckedComboBoxEdit.Properties.AllowMultiSelect = true;
            this.MovsCheckedComboBoxEdit.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 13F);
            this.MovsCheckedComboBoxEdit.Properties.Appearance.Options.UseFont = true;
            this.MovsCheckedComboBoxEdit.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.MovsCheckedComboBoxEdit.Properties.DisplayMember = "Descripcion";
            this.MovsCheckedComboBoxEdit.Properties.SelectAllItemVisible = false;
            this.MovsCheckedComboBoxEdit.Properties.ValueMember = "Id";
            this.MovsCheckedComboBoxEdit.Size = new System.Drawing.Size(307, 34);
            this.MovsCheckedComboBoxEdit.TabIndex = 48;
            this.MovsCheckedComboBoxEdit.Visible = false;
            // 
            // MovsLabel
            // 
            this.MovsLabel.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.MovsLabel.Appearance.Font = new System.Drawing.Font("Tahoma", 13F);
            this.MovsLabel.Appearance.ForeColor = System.Drawing.Color.Black;
            this.MovsLabel.Appearance.Options.UseBackColor = true;
            this.MovsLabel.Appearance.Options.UseFont = true;
            this.MovsLabel.Appearance.Options.UseForeColor = true;
            this.MovsLabel.Location = new System.Drawing.Point(30, 151);
            this.MovsLabel.LookAndFeel.SkinName = "High Contrast";
            this.MovsLabel.LookAndFeel.UseDefaultLookAndFeel = false;
            this.MovsLabel.Margin = new System.Windows.Forms.Padding(4);
            this.MovsLabel.Name = "MovsLabel";
            this.MovsLabel.Size = new System.Drawing.Size(80, 27);
            this.MovsLabel.TabIndex = 47;
            this.MovsLabel.Text = "Transfs:";
            this.MovsLabel.Visible = false;
            // 
            // Importar
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(465, 258);
            this.Controls.Add(this.MovsCheckedComboBoxEdit);
            this.Controls.Add(this.MovsLabel);
            this.Controls.Add(this.labelControl1);
            this.Controls.Add(this.PathButtonEdit);
            this.Controls.Add(this.TipoComboBoxEdit);
            this.Controls.Add(this.ExportarRadButton);
            this.Controls.Add(this.labelControl2);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Importar";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Importar Elementos";
            ((System.ComponentModel.ISupportInitialize)(this.ExportarRadButton)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.TipoComboBoxEdit.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PathButtonEdit.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.MovsCheckedComboBoxEdit.Properties)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private DevExpress.XtraEditors.LabelControl labelControl2;
        private Telerik.WinControls.UI.RadButton ExportarRadButton;
        private DevExpress.XtraEditors.ComboBoxEdit TipoComboBoxEdit;
        private DevExpress.XtraEditors.XtraOpenFileDialog ImportarxtraOpenFileDialog;
        private DevExpress.XtraEditors.ButtonEdit PathButtonEdit;
        private DevExpress.XtraEditors.LabelControl labelControl1;
        private DevExpress.XtraEditors.CheckedComboBoxEdit MovsCheckedComboBoxEdit;
        private DevExpress.XtraEditors.LabelControl MovsLabel;
    }
}