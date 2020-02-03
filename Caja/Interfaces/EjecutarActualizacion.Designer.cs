namespace Caja.Interfaces
{
    partial class EjecutarActualizacion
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
            DevExpress.Utils.SerializableAppearanceObject serializableAppearanceObject1 = new DevExpress.Utils.SerializableAppearanceObject();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(EjecutarActualizacion));
            this.EncriptaradButton = new Telerik.WinControls.UI.RadButton();
            this.FicherotextBox = new System.Windows.Forms.TextBox();
            this.labelControl1 = new DevExpress.XtraEditors.LabelControl();
            this.ActualizacionGridControl = new DevExpress.XtraGrid.GridControl();
            this.RestauraBindingSource = new System.Windows.Forms.BindingSource();
            this.RestauraGridView = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colNoActualizacion = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colFichero = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colDescripcion = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repositoryItemButtonEdit1 = new DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit();
            this.ExaminarButton = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.EncriptaradButton)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ActualizacionGridControl)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.RestauraBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.RestauraGridView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemButtonEdit1)).BeginInit();
            this.SuspendLayout();
            // 
            // EncriptaradButton
            // 
            this.EncriptaradButton.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.EncriptaradButton.Image = global::Caja.Properties.Resources.ok;
            this.EncriptaradButton.Location = new System.Drawing.Point(773, 3);
            this.EncriptaradButton.Name = "EncriptaradButton";
            this.EncriptaradButton.Size = new System.Drawing.Size(102, 34);
            this.EncriptaradButton.TabIndex = 2;
            this.EncriptaradButton.Tag = "";
            this.EncriptaradButton.Text = "&Ejecutar";
            this.EncriptaradButton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.EncriptaradButton.Click += new System.EventHandler(this.EncriptaradButton_Click);
            // 
            // FicherotextBox
            // 
            this.FicherotextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FicherotextBox.Location = new System.Drawing.Point(204, 8);
            this.FicherotextBox.Name = "FicherotextBox";
            this.FicherotextBox.Size = new System.Drawing.Size(454, 26);
            this.FicherotextBox.TabIndex = 0;
            // 
            // labelControl1
            // 
            this.labelControl1.Appearance.BackColor = System.Drawing.Color.Transparent;
            this.labelControl1.Appearance.Font = new System.Drawing.Font("Tahoma", 13F);
            this.labelControl1.Appearance.ForeColor = System.Drawing.Color.Black;
            this.labelControl1.Location = new System.Drawing.Point(12, 10);
            this.labelControl1.LookAndFeel.SkinName = "High Contrast";
            this.labelControl1.LookAndFeel.UseDefaultLookAndFeel = false;
            this.labelControl1.Name = "labelControl1";
            this.labelControl1.Size = new System.Drawing.Size(186, 21);
            this.labelControl1.TabIndex = 33;
            this.labelControl1.Text = "Fichero de Actualización:";
            // 
            // ActualizacionGridControl
            // 
            this.ActualizacionGridControl.DataSource = this.RestauraBindingSource;
            this.ActualizacionGridControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ActualizacionGridControl.Location = new System.Drawing.Point(0, 0);
            this.ActualizacionGridControl.MainView = this.RestauraGridView;
            this.ActualizacionGridControl.Name = "ActualizacionGridControl";
            this.ActualizacionGridControl.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] {
            this.repositoryItemButtonEdit1});
            this.ActualizacionGridControl.ShowOnlyPredefinedDetails = true;
            this.ActualizacionGridControl.Size = new System.Drawing.Size(1275, 505);
            this.ActualizacionGridControl.TabIndex = 3;
            this.ActualizacionGridControl.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.RestauraGridView});
            // 
            // RestauraBindingSource
            // 
            this.RestauraBindingSource.AllowNew = false;
            this.RestauraBindingSource.Sort = "";
            // 
            // RestauraGridView
            // 
            this.RestauraGridView.Appearance.ColumnFilterButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.RestauraGridView.Appearance.ColumnFilterButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.RestauraGridView.Appearance.ColumnFilterButton.ForeColor = System.Drawing.Color.Black;
            this.RestauraGridView.Appearance.ColumnFilterButton.Options.UseBackColor = true;
            this.RestauraGridView.Appearance.ColumnFilterButton.Options.UseBorderColor = true;
            this.RestauraGridView.Appearance.ColumnFilterButton.Options.UseForeColor = true;
            this.RestauraGridView.Appearance.ColumnFilterButtonActive.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(240)))), ((int)(((byte)(163)))));
            this.RestauraGridView.Appearance.ColumnFilterButtonActive.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(240)))), ((int)(((byte)(163)))));
            this.RestauraGridView.Appearance.ColumnFilterButtonActive.ForeColor = System.Drawing.Color.Black;
            this.RestauraGridView.Appearance.ColumnFilterButtonActive.Options.UseBackColor = true;
            this.RestauraGridView.Appearance.ColumnFilterButtonActive.Options.UseBorderColor = true;
            this.RestauraGridView.Appearance.ColumnFilterButtonActive.Options.UseForeColor = true;
            this.RestauraGridView.Appearance.Empty.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.RestauraGridView.Appearance.Empty.BackColor2 = System.Drawing.Color.White;
            this.RestauraGridView.Appearance.Empty.Options.UseBackColor = true;
            this.RestauraGridView.Appearance.EvenRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(173)))));
            this.RestauraGridView.Appearance.EvenRow.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(173)))));
            this.RestauraGridView.Appearance.EvenRow.ForeColor = System.Drawing.Color.Black;
            this.RestauraGridView.Appearance.EvenRow.Options.UseBackColor = true;
            this.RestauraGridView.Appearance.EvenRow.Options.UseBorderColor = true;
            this.RestauraGridView.Appearance.EvenRow.Options.UseForeColor = true;
            this.RestauraGridView.Appearance.FilterCloseButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.RestauraGridView.Appearance.FilterCloseButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.RestauraGridView.Appearance.FilterCloseButton.ForeColor = System.Drawing.Color.Black;
            this.RestauraGridView.Appearance.FilterCloseButton.Options.UseBackColor = true;
            this.RestauraGridView.Appearance.FilterCloseButton.Options.UseBorderColor = true;
            this.RestauraGridView.Appearance.FilterCloseButton.Options.UseForeColor = true;
            this.RestauraGridView.Appearance.FilterPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.RestauraGridView.Appearance.FilterPanel.BackColor2 = System.Drawing.Color.White;
            this.RestauraGridView.Appearance.FilterPanel.Font = new System.Drawing.Font("Tahoma", 10F);
            this.RestauraGridView.Appearance.FilterPanel.ForeColor = System.Drawing.Color.Black;
            this.RestauraGridView.Appearance.FilterPanel.Options.UseBackColor = true;
            this.RestauraGridView.Appearance.FilterPanel.Options.UseFont = true;
            this.RestauraGridView.Appearance.FilterPanel.Options.UseForeColor = true;
            this.RestauraGridView.Appearance.FixedLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(159)))), ((int)(((byte)(69)))));
            this.RestauraGridView.Appearance.FixedLine.Options.UseBackColor = true;
            this.RestauraGridView.Appearance.FocusedCell.BackColor = System.Drawing.Color.White;
            this.RestauraGridView.Appearance.FocusedCell.ForeColor = System.Drawing.Color.Black;
            this.RestauraGridView.Appearance.FocusedCell.Options.UseBackColor = true;
            this.RestauraGridView.Appearance.FocusedCell.Options.UseForeColor = true;
            this.RestauraGridView.Appearance.FocusedRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(129)))), ((int)(((byte)(152)))), ((int)(((byte)(49)))));
            this.RestauraGridView.Appearance.FocusedRow.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(144)))), ((int)(((byte)(167)))), ((int)(((byte)(62)))));
            this.RestauraGridView.Appearance.FocusedRow.Font = new System.Drawing.Font("Tahoma", 12F);
            this.RestauraGridView.Appearance.FocusedRow.ForeColor = System.Drawing.Color.White;
            this.RestauraGridView.Appearance.FocusedRow.Options.UseBackColor = true;
            this.RestauraGridView.Appearance.FocusedRow.Options.UseBorderColor = true;
            this.RestauraGridView.Appearance.FocusedRow.Options.UseFont = true;
            this.RestauraGridView.Appearance.FocusedRow.Options.UseForeColor = true;
            this.RestauraGridView.Appearance.FooterPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.RestauraGridView.Appearance.FooterPanel.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.RestauraGridView.Appearance.FooterPanel.Font = new System.Drawing.Font("Tahoma", 10F);
            this.RestauraGridView.Appearance.FooterPanel.ForeColor = System.Drawing.Color.Black;
            this.RestauraGridView.Appearance.FooterPanel.Options.UseBackColor = true;
            this.RestauraGridView.Appearance.FooterPanel.Options.UseBorderColor = true;
            this.RestauraGridView.Appearance.FooterPanel.Options.UseFont = true;
            this.RestauraGridView.Appearance.FooterPanel.Options.UseForeColor = true;
            this.RestauraGridView.Appearance.GroupButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.RestauraGridView.Appearance.GroupButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.RestauraGridView.Appearance.GroupButton.ForeColor = System.Drawing.Color.Black;
            this.RestauraGridView.Appearance.GroupButton.Options.UseBackColor = true;
            this.RestauraGridView.Appearance.GroupButton.Options.UseBorderColor = true;
            this.RestauraGridView.Appearance.GroupButton.Options.UseForeColor = true;
            this.RestauraGridView.Appearance.GroupFooter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.RestauraGridView.Appearance.GroupFooter.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.RestauraGridView.Appearance.GroupFooter.Font = new System.Drawing.Font("Tahoma", 10F);
            this.RestauraGridView.Appearance.GroupFooter.ForeColor = System.Drawing.Color.Black;
            this.RestauraGridView.Appearance.GroupFooter.Options.UseBackColor = true;
            this.RestauraGridView.Appearance.GroupFooter.Options.UseBorderColor = true;
            this.RestauraGridView.Appearance.GroupFooter.Options.UseFont = true;
            this.RestauraGridView.Appearance.GroupFooter.Options.UseForeColor = true;
            this.RestauraGridView.Appearance.GroupPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.RestauraGridView.Appearance.GroupPanel.BackColor2 = System.Drawing.Color.White;
            this.RestauraGridView.Appearance.GroupPanel.Font = new System.Drawing.Font("Tahoma", 10F);
            this.RestauraGridView.Appearance.GroupPanel.ForeColor = System.Drawing.Color.Black;
            this.RestauraGridView.Appearance.GroupPanel.Options.UseBackColor = true;
            this.RestauraGridView.Appearance.GroupPanel.Options.UseFont = true;
            this.RestauraGridView.Appearance.GroupPanel.Options.UseForeColor = true;
            this.RestauraGridView.Appearance.GroupRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.RestauraGridView.Appearance.GroupRow.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.RestauraGridView.Appearance.GroupRow.Font = new System.Drawing.Font("Tahoma", 10F);
            this.RestauraGridView.Appearance.GroupRow.ForeColor = System.Drawing.Color.Black;
            this.RestauraGridView.Appearance.GroupRow.Options.UseBackColor = true;
            this.RestauraGridView.Appearance.GroupRow.Options.UseBorderColor = true;
            this.RestauraGridView.Appearance.GroupRow.Options.UseFont = true;
            this.RestauraGridView.Appearance.GroupRow.Options.UseForeColor = true;
            this.RestauraGridView.Appearance.HeaderPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(214)))), ((int)(((byte)(115)))));
            this.RestauraGridView.Appearance.HeaderPanel.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(214)))), ((int)(((byte)(115)))));
            this.RestauraGridView.Appearance.HeaderPanel.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold);
            this.RestauraGridView.Appearance.HeaderPanel.ForeColor = System.Drawing.Color.Black;
            this.RestauraGridView.Appearance.HeaderPanel.Options.UseBackColor = true;
            this.RestauraGridView.Appearance.HeaderPanel.Options.UseBorderColor = true;
            this.RestauraGridView.Appearance.HeaderPanel.Options.UseFont = true;
            this.RestauraGridView.Appearance.HeaderPanel.Options.UseForeColor = true;
            this.RestauraGridView.Appearance.HideSelectionRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(176)))), ((int)(((byte)(84)))));
            this.RestauraGridView.Appearance.HideSelectionRow.ForeColor = System.Drawing.Color.White;
            this.RestauraGridView.Appearance.HideSelectionRow.Options.UseBackColor = true;
            this.RestauraGridView.Appearance.HideSelectionRow.Options.UseForeColor = true;
            this.RestauraGridView.Appearance.HorzLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.RestauraGridView.Appearance.HorzLine.Options.UseBackColor = true;
            this.RestauraGridView.Appearance.OddRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(240)))), ((int)(((byte)(163)))));
            this.RestauraGridView.Appearance.OddRow.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(240)))), ((int)(((byte)(163)))));
            this.RestauraGridView.Appearance.OddRow.ForeColor = System.Drawing.Color.Black;
            this.RestauraGridView.Appearance.OddRow.Options.UseBackColor = true;
            this.RestauraGridView.Appearance.OddRow.Options.UseBorderColor = true;
            this.RestauraGridView.Appearance.OddRow.Options.UseForeColor = true;
            this.RestauraGridView.Appearance.Preview.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(255)))), ((int)(((byte)(220)))));
            this.RestauraGridView.Appearance.Preview.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(255)))), ((int)(((byte)(220)))));
            this.RestauraGridView.Appearance.Preview.Font = new System.Drawing.Font("Verdana", 7.5F);
            this.RestauraGridView.Appearance.Preview.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(157)))), ((int)(((byte)(177)))), ((int)(((byte)(90)))));
            this.RestauraGridView.Appearance.Preview.Options.UseBackColor = true;
            this.RestauraGridView.Appearance.Preview.Options.UseBorderColor = true;
            this.RestauraGridView.Appearance.Preview.Options.UseFont = true;
            this.RestauraGridView.Appearance.Preview.Options.UseForeColor = true;
            this.RestauraGridView.Appearance.Row.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.RestauraGridView.Appearance.Row.Font = new System.Drawing.Font("Tahoma", 12F);
            this.RestauraGridView.Appearance.Row.ForeColor = System.Drawing.Color.Black;
            this.RestauraGridView.Appearance.Row.Options.UseBackColor = true;
            this.RestauraGridView.Appearance.Row.Options.UseFont = true;
            this.RestauraGridView.Appearance.Row.Options.UseForeColor = true;
            this.RestauraGridView.Appearance.RowSeparator.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.RestauraGridView.Appearance.RowSeparator.BackColor2 = System.Drawing.Color.White;
            this.RestauraGridView.Appearance.RowSeparator.Options.UseBackColor = true;
            this.RestauraGridView.Appearance.SelectedRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(144)))), ((int)(((byte)(167)))), ((int)(((byte)(62)))));
            this.RestauraGridView.Appearance.SelectedRow.Options.UseBackColor = true;
            this.RestauraGridView.Appearance.TopNewRow.BackColor = System.Drawing.Color.White;
            this.RestauraGridView.Appearance.TopNewRow.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Italic);
            this.RestauraGridView.Appearance.TopNewRow.Options.UseBackColor = true;
            this.RestauraGridView.Appearance.TopNewRow.Options.UseFont = true;
            this.RestauraGridView.Appearance.VertLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.RestauraGridView.Appearance.VertLine.Options.UseBackColor = true;
            this.RestauraGridView.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colNoActualizacion,
            this.colFichero,
            this.colDescripcion});
            this.RestauraGridView.GridControl = this.ActualizacionGridControl;
            this.RestauraGridView.Name = "RestauraGridView";
            this.RestauraGridView.OptionsBehavior.AllowAddRows = DevExpress.Utils.DefaultBoolean.False;
            this.RestauraGridView.OptionsBehavior.AllowDeleteRows = DevExpress.Utils.DefaultBoolean.False;
            this.RestauraGridView.OptionsBehavior.AutoSelectAllInEditor = false;
            this.RestauraGridView.OptionsBehavior.AutoUpdateTotalSummary = false;
            this.RestauraGridView.OptionsBehavior.Editable = false;
            this.RestauraGridView.OptionsBehavior.ReadOnly = true;
            this.RestauraGridView.OptionsCustomization.AllowColumnMoving = false;
            this.RestauraGridView.OptionsCustomization.AllowGroup = false;
            this.RestauraGridView.OptionsCustomization.AllowQuickHideColumns = false;
            this.RestauraGridView.OptionsDetail.AllowOnlyOneMasterRowExpanded = true;
            this.RestauraGridView.OptionsDetail.EnableDetailToolTip = true;
            this.RestauraGridView.OptionsDetail.ShowDetailTabs = false;
            this.RestauraGridView.OptionsLayout.Columns.AddNewColumns = false;
            this.RestauraGridView.OptionsLayout.Columns.RemoveOldColumns = false;
            this.RestauraGridView.OptionsNavigation.AutoMoveRowFocus = false;
            this.RestauraGridView.OptionsSelection.InvertSelection = true;
            this.RestauraGridView.OptionsView.EnableAppearanceEvenRow = true;
            this.RestauraGridView.OptionsView.EnableAppearanceOddRow = true;
            this.RestauraGridView.OptionsView.RowAutoHeight = true;
            this.RestauraGridView.OptionsView.ShowGroupPanel = false;
            this.RestauraGridView.OptionsView.ShowViewCaption = true;
            this.RestauraGridView.ViewCaption = " ";
            this.RestauraGridView.ViewCaptionHeight = 40;
            // 
            // colNoActualizacion
            // 
            this.colNoActualizacion.AppearanceCell.Options.UseTextOptions = true;
            this.colNoActualizacion.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colNoActualizacion.AppearanceHeader.Options.UseTextOptions = true;
            this.colNoActualizacion.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colNoActualizacion.Caption = "No. Actualización";
            this.colNoActualizacion.FieldName = "NumeroActualizacion";
            this.colNoActualizacion.Name = "colNoActualizacion";
            this.colNoActualizacion.OptionsColumn.AllowEdit = false;
            this.colNoActualizacion.OptionsColumn.AllowSize = false;
            this.colNoActualizacion.ToolTip = "Consecutivo de Actualización";
            this.colNoActualizacion.Visible = true;
            this.colNoActualizacion.VisibleIndex = 0;
            this.colNoActualizacion.Width = 149;
            // 
            // colFichero
            // 
            this.colFichero.AppearanceHeader.Options.UseTextOptions = true;
            this.colFichero.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colFichero.Caption = "Fichero de Actualización";
            this.colFichero.FieldName = "NombreFicheroActualizacion";
            this.colFichero.Name = "colFichero";
            this.colFichero.OptionsColumn.AllowEdit = false;
            this.colFichero.ToolTip = "Nombre del Fichero Origen de la Actualización";
            this.colFichero.Visible = true;
            this.colFichero.VisibleIndex = 1;
            this.colFichero.Width = 240;
            // 
            // colDescripcion
            // 
            this.colDescripcion.AppearanceHeader.Options.UseTextOptions = true;
            this.colDescripcion.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colDescripcion.Caption = "Descripción";
            this.colDescripcion.FieldName = "Descripcion";
            this.colDescripcion.Name = "colDescripcion";
            this.colDescripcion.OptionsColumn.AllowEdit = false;
            this.colDescripcion.OptionsColumn.ShowInExpressionEditor = false;
            this.colDescripcion.ToolTip = "Descripción de la Actualización";
            this.colDescripcion.Visible = true;
            this.colDescripcion.VisibleIndex = 2;
            this.colDescripcion.Width = 647;
            // 
            // repositoryItemButtonEdit1
            // 
            this.repositoryItemButtonEdit1.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.repositoryItemButtonEdit1.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Glyph, "", -1, true, true, false, DevExpress.XtraEditors.ImageLocation.MiddleCenter, global::Caja.Properties.Resources.Restaura_32x32, new DevExpress.Utils.KeyShortcut(System.Windows.Forms.Keys.None), serializableAppearanceObject1, "Efectuar Restaura", null, null, true)});
            this.repositoryItemButtonEdit1.Name = "repositoryItemButtonEdit1";
            this.repositoryItemButtonEdit1.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.HideTextEditor;
            this.repositoryItemButtonEdit1.ValidateOnEnterKey = true;
            // 
            // ExaminarButton
            // 
            this.ExaminarButton.Image = global::Caja.Properties.Resources.Open_24x24;
            this.ExaminarButton.ImageLocation = DevExpress.XtraEditors.ImageLocation.MiddleCenter;
            this.ExaminarButton.Location = new System.Drawing.Point(664, 3);
            this.ExaminarButton.LookAndFeel.SkinName = "Summer 2008";
            this.ExaminarButton.LookAndFeel.UseDefaultLookAndFeel = false;
            this.ExaminarButton.Name = "ExaminarButton";
            this.ExaminarButton.Size = new System.Drawing.Size(54, 34);
            this.ExaminarButton.TabIndex = 1;
            this.ExaminarButton.ToolTip = "Buscar fichero en disco";
            this.ExaminarButton.Click += new System.EventHandler(this.ExaminarButton_Click);
            // 
            // EjecutarActualizacion
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1275, 505);
            this.Controls.Add(this.EncriptaradButton);
            this.Controls.Add(this.ExaminarButton);
            this.Controls.Add(this.FicherotextBox);
            this.Controls.Add(this.labelControl1);
            this.Controls.Add(this.ActualizacionGridControl);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "EjecutarActualizacion";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "EjecutarActualizacion";
            this.Load += new System.EventHandler(this.EjecutarActualizacion_Load);
            ((System.ComponentModel.ISupportInitialize)(this.EncriptaradButton)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ActualizacionGridControl)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.RestauraBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.RestauraGridView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemButtonEdit1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Telerik.WinControls.UI.RadButton EncriptaradButton;
        private System.Windows.Forms.TextBox FicherotextBox;
        private DevExpress.XtraEditors.LabelControl labelControl1;
        private DevExpress.XtraGrid.GridControl ActualizacionGridControl;
        private DevExpress.XtraGrid.Views.Grid.GridView RestauraGridView;
        private DevExpress.XtraGrid.Columns.GridColumn colNoActualizacion;
        private DevExpress.XtraGrid.Columns.GridColumn colFichero;
        private DevExpress.XtraGrid.Columns.GridColumn colDescripcion;
        private DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit repositoryItemButtonEdit1;
        private System.Windows.Forms.BindingSource RestauraBindingSource;
        private DevExpress.XtraEditors.SimpleButton ExaminarButton;
    }
}