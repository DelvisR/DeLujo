namespace Caja.Interfaces
{
    partial class UsuarioCargo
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
            this.CargoGridControl = new Caja.Controles.CajaGridControl();
            this.UsuarioCargoBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.UsuarioCargoGridView = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colCodigo = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colNombre = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colEstadoRegistro = new DevExpress.XtraGrid.Columns.GridColumn();
            this.EstadoItemLookUpEdit = new DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit();
            this.EnumeradoEstadobindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.repositoryItemTextEdit1 = new DevExpress.XtraEditors.Repository.RepositoryItemTextEdit();
            this.repositoryItemTextEdit2 = new DevExpress.XtraEditors.Repository.RepositoryItemTextEdit();
            this.repositoryItemLookUpEdit2 = new DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit();
            ((System.ComponentModel.ISupportInitialize)(this.CargoGridControl)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.UsuarioCargoBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.UsuarioCargoGridView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.EstadoItemLookUpEdit)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.EnumeradoEstadobindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemTextEdit1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemTextEdit2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemLookUpEdit2)).BeginInit();
            this.SuspendLayout();
            // 
            // CargoGridControl
            // 
            this.CargoGridControl.DataSource = this.UsuarioCargoBindingSource;
            this.CargoGridControl.DContext = null;
            this.CargoGridControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.CargoGridControl.Location = new System.Drawing.Point(0, 0);
            this.CargoGridControl.MainView = this.UsuarioCargoGridView;
            this.CargoGridControl.MostrarBotonEliminarEnViews = "ClienteSuministradoresGridView";
            this.CargoGridControl.MostrarBotonImprimirEnViews = null;
            this.CargoGridControl.Name = "CargoGridControl";
            this.CargoGridControl.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] {
            this.repositoryItemTextEdit1,
            this.repositoryItemTextEdit2,
            this.EstadoItemLookUpEdit,
            this.repositoryItemLookUpEdit2});
            this.CargoGridControl.ShowOnlyPredefinedDetails = true;
            this.CargoGridControl.Size = new System.Drawing.Size(579, 261);
            this.CargoGridControl.TabIndex = 2;
            this.CargoGridControl.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.UsuarioCargoGridView});
            // 
            // UsuarioCargoBindingSource
            // 
            this.UsuarioCargoBindingSource.DataSource = typeof(CajaComun.Datos.UsuarioCargo);
            // 
            // UsuarioCargoGridView
            // 
            this.UsuarioCargoGridView.Appearance.ColumnFilterButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.UsuarioCargoGridView.Appearance.ColumnFilterButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.UsuarioCargoGridView.Appearance.ColumnFilterButton.ForeColor = System.Drawing.Color.Black;
            this.UsuarioCargoGridView.Appearance.ColumnFilterButton.Options.UseBackColor = true;
            this.UsuarioCargoGridView.Appearance.ColumnFilterButton.Options.UseBorderColor = true;
            this.UsuarioCargoGridView.Appearance.ColumnFilterButton.Options.UseForeColor = true;
            this.UsuarioCargoGridView.Appearance.ColumnFilterButtonActive.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(240)))), ((int)(((byte)(163)))));
            this.UsuarioCargoGridView.Appearance.ColumnFilterButtonActive.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(240)))), ((int)(((byte)(163)))));
            this.UsuarioCargoGridView.Appearance.ColumnFilterButtonActive.ForeColor = System.Drawing.Color.Black;
            this.UsuarioCargoGridView.Appearance.ColumnFilterButtonActive.Options.UseBackColor = true;
            this.UsuarioCargoGridView.Appearance.ColumnFilterButtonActive.Options.UseBorderColor = true;
            this.UsuarioCargoGridView.Appearance.ColumnFilterButtonActive.Options.UseForeColor = true;
            this.UsuarioCargoGridView.Appearance.Empty.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.UsuarioCargoGridView.Appearance.Empty.BackColor2 = System.Drawing.Color.White;
            this.UsuarioCargoGridView.Appearance.Empty.Options.UseBackColor = true;
            this.UsuarioCargoGridView.Appearance.EvenRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(173)))));
            this.UsuarioCargoGridView.Appearance.EvenRow.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(173)))));
            this.UsuarioCargoGridView.Appearance.EvenRow.ForeColor = System.Drawing.Color.Black;
            this.UsuarioCargoGridView.Appearance.EvenRow.Options.UseBackColor = true;
            this.UsuarioCargoGridView.Appearance.EvenRow.Options.UseBorderColor = true;
            this.UsuarioCargoGridView.Appearance.EvenRow.Options.UseForeColor = true;
            this.UsuarioCargoGridView.Appearance.FilterCloseButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.UsuarioCargoGridView.Appearance.FilterCloseButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.UsuarioCargoGridView.Appearance.FilterCloseButton.ForeColor = System.Drawing.Color.Black;
            this.UsuarioCargoGridView.Appearance.FilterCloseButton.Options.UseBackColor = true;
            this.UsuarioCargoGridView.Appearance.FilterCloseButton.Options.UseBorderColor = true;
            this.UsuarioCargoGridView.Appearance.FilterCloseButton.Options.UseForeColor = true;
            this.UsuarioCargoGridView.Appearance.FilterPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.UsuarioCargoGridView.Appearance.FilterPanel.BackColor2 = System.Drawing.Color.White;
            this.UsuarioCargoGridView.Appearance.FilterPanel.Font = new System.Drawing.Font("Tahoma", 10F);
            this.UsuarioCargoGridView.Appearance.FilterPanel.ForeColor = System.Drawing.Color.Black;
            this.UsuarioCargoGridView.Appearance.FilterPanel.Options.UseBackColor = true;
            this.UsuarioCargoGridView.Appearance.FilterPanel.Options.UseFont = true;
            this.UsuarioCargoGridView.Appearance.FilterPanel.Options.UseForeColor = true;
            this.UsuarioCargoGridView.Appearance.FixedLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(159)))), ((int)(((byte)(69)))));
            this.UsuarioCargoGridView.Appearance.FixedLine.Options.UseBackColor = true;
            this.UsuarioCargoGridView.Appearance.FocusedCell.BackColor = System.Drawing.Color.White;
            this.UsuarioCargoGridView.Appearance.FocusedCell.ForeColor = System.Drawing.Color.Black;
            this.UsuarioCargoGridView.Appearance.FocusedCell.Options.UseBackColor = true;
            this.UsuarioCargoGridView.Appearance.FocusedCell.Options.UseForeColor = true;
            this.UsuarioCargoGridView.Appearance.FocusedRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(129)))), ((int)(((byte)(152)))), ((int)(((byte)(49)))));
            this.UsuarioCargoGridView.Appearance.FocusedRow.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(144)))), ((int)(((byte)(167)))), ((int)(((byte)(62)))));
            this.UsuarioCargoGridView.Appearance.FocusedRow.Font = new System.Drawing.Font("Tahoma", 12F);
            this.UsuarioCargoGridView.Appearance.FocusedRow.ForeColor = System.Drawing.Color.White;
            this.UsuarioCargoGridView.Appearance.FocusedRow.Options.UseBackColor = true;
            this.UsuarioCargoGridView.Appearance.FocusedRow.Options.UseBorderColor = true;
            this.UsuarioCargoGridView.Appearance.FocusedRow.Options.UseFont = true;
            this.UsuarioCargoGridView.Appearance.FocusedRow.Options.UseForeColor = true;
            this.UsuarioCargoGridView.Appearance.FooterPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.UsuarioCargoGridView.Appearance.FooterPanel.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.UsuarioCargoGridView.Appearance.FooterPanel.Font = new System.Drawing.Font("Tahoma", 10F);
            this.UsuarioCargoGridView.Appearance.FooterPanel.ForeColor = System.Drawing.Color.Black;
            this.UsuarioCargoGridView.Appearance.FooterPanel.Options.UseBackColor = true;
            this.UsuarioCargoGridView.Appearance.FooterPanel.Options.UseBorderColor = true;
            this.UsuarioCargoGridView.Appearance.FooterPanel.Options.UseFont = true;
            this.UsuarioCargoGridView.Appearance.FooterPanel.Options.UseForeColor = true;
            this.UsuarioCargoGridView.Appearance.GroupButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.UsuarioCargoGridView.Appearance.GroupButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.UsuarioCargoGridView.Appearance.GroupButton.ForeColor = System.Drawing.Color.Black;
            this.UsuarioCargoGridView.Appearance.GroupButton.Options.UseBackColor = true;
            this.UsuarioCargoGridView.Appearance.GroupButton.Options.UseBorderColor = true;
            this.UsuarioCargoGridView.Appearance.GroupButton.Options.UseForeColor = true;
            this.UsuarioCargoGridView.Appearance.GroupFooter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.UsuarioCargoGridView.Appearance.GroupFooter.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.UsuarioCargoGridView.Appearance.GroupFooter.Font = new System.Drawing.Font("Tahoma", 10F);
            this.UsuarioCargoGridView.Appearance.GroupFooter.ForeColor = System.Drawing.Color.Black;
            this.UsuarioCargoGridView.Appearance.GroupFooter.Options.UseBackColor = true;
            this.UsuarioCargoGridView.Appearance.GroupFooter.Options.UseBorderColor = true;
            this.UsuarioCargoGridView.Appearance.GroupFooter.Options.UseFont = true;
            this.UsuarioCargoGridView.Appearance.GroupFooter.Options.UseForeColor = true;
            this.UsuarioCargoGridView.Appearance.GroupPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.UsuarioCargoGridView.Appearance.GroupPanel.BackColor2 = System.Drawing.Color.White;
            this.UsuarioCargoGridView.Appearance.GroupPanel.Font = new System.Drawing.Font("Tahoma", 10F);
            this.UsuarioCargoGridView.Appearance.GroupPanel.ForeColor = System.Drawing.Color.Black;
            this.UsuarioCargoGridView.Appearance.GroupPanel.Options.UseBackColor = true;
            this.UsuarioCargoGridView.Appearance.GroupPanel.Options.UseFont = true;
            this.UsuarioCargoGridView.Appearance.GroupPanel.Options.UseForeColor = true;
            this.UsuarioCargoGridView.Appearance.GroupRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.UsuarioCargoGridView.Appearance.GroupRow.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.UsuarioCargoGridView.Appearance.GroupRow.Font = new System.Drawing.Font("Tahoma", 10F);
            this.UsuarioCargoGridView.Appearance.GroupRow.ForeColor = System.Drawing.Color.Black;
            this.UsuarioCargoGridView.Appearance.GroupRow.Options.UseBackColor = true;
            this.UsuarioCargoGridView.Appearance.GroupRow.Options.UseBorderColor = true;
            this.UsuarioCargoGridView.Appearance.GroupRow.Options.UseFont = true;
            this.UsuarioCargoGridView.Appearance.GroupRow.Options.UseForeColor = true;
            this.UsuarioCargoGridView.Appearance.HeaderPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(214)))), ((int)(((byte)(115)))));
            this.UsuarioCargoGridView.Appearance.HeaderPanel.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(214)))), ((int)(((byte)(115)))));
            this.UsuarioCargoGridView.Appearance.HeaderPanel.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold);
            this.UsuarioCargoGridView.Appearance.HeaderPanel.ForeColor = System.Drawing.Color.Black;
            this.UsuarioCargoGridView.Appearance.HeaderPanel.Options.UseBackColor = true;
            this.UsuarioCargoGridView.Appearance.HeaderPanel.Options.UseBorderColor = true;
            this.UsuarioCargoGridView.Appearance.HeaderPanel.Options.UseFont = true;
            this.UsuarioCargoGridView.Appearance.HeaderPanel.Options.UseForeColor = true;
            this.UsuarioCargoGridView.Appearance.HideSelectionRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(176)))), ((int)(((byte)(84)))));
            this.UsuarioCargoGridView.Appearance.HideSelectionRow.ForeColor = System.Drawing.Color.White;
            this.UsuarioCargoGridView.Appearance.HideSelectionRow.Options.UseBackColor = true;
            this.UsuarioCargoGridView.Appearance.HideSelectionRow.Options.UseForeColor = true;
            this.UsuarioCargoGridView.Appearance.HorzLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.UsuarioCargoGridView.Appearance.HorzLine.Options.UseBackColor = true;
            this.UsuarioCargoGridView.Appearance.OddRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(240)))), ((int)(((byte)(163)))));
            this.UsuarioCargoGridView.Appearance.OddRow.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(240)))), ((int)(((byte)(163)))));
            this.UsuarioCargoGridView.Appearance.OddRow.ForeColor = System.Drawing.Color.Black;
            this.UsuarioCargoGridView.Appearance.OddRow.Options.UseBackColor = true;
            this.UsuarioCargoGridView.Appearance.OddRow.Options.UseBorderColor = true;
            this.UsuarioCargoGridView.Appearance.OddRow.Options.UseForeColor = true;
            this.UsuarioCargoGridView.Appearance.Preview.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(255)))), ((int)(((byte)(220)))));
            this.UsuarioCargoGridView.Appearance.Preview.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(255)))), ((int)(((byte)(220)))));
            this.UsuarioCargoGridView.Appearance.Preview.Font = new System.Drawing.Font("Verdana", 7.5F);
            this.UsuarioCargoGridView.Appearance.Preview.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(157)))), ((int)(((byte)(177)))), ((int)(((byte)(90)))));
            this.UsuarioCargoGridView.Appearance.Preview.Options.UseBackColor = true;
            this.UsuarioCargoGridView.Appearance.Preview.Options.UseBorderColor = true;
            this.UsuarioCargoGridView.Appearance.Preview.Options.UseFont = true;
            this.UsuarioCargoGridView.Appearance.Preview.Options.UseForeColor = true;
            this.UsuarioCargoGridView.Appearance.Row.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(173)))));
            this.UsuarioCargoGridView.Appearance.Row.Font = new System.Drawing.Font("Tahoma", 12F);
            this.UsuarioCargoGridView.Appearance.Row.ForeColor = System.Drawing.Color.Black;
            this.UsuarioCargoGridView.Appearance.Row.Options.UseBackColor = true;
            this.UsuarioCargoGridView.Appearance.Row.Options.UseFont = true;
            this.UsuarioCargoGridView.Appearance.Row.Options.UseForeColor = true;
            this.UsuarioCargoGridView.Appearance.RowSeparator.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.UsuarioCargoGridView.Appearance.RowSeparator.BackColor2 = System.Drawing.Color.White;
            this.UsuarioCargoGridView.Appearance.RowSeparator.Options.UseBackColor = true;
            this.UsuarioCargoGridView.Appearance.SelectedRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(144)))), ((int)(((byte)(167)))), ((int)(((byte)(62)))));
            this.UsuarioCargoGridView.Appearance.SelectedRow.Options.UseBackColor = true;
            this.UsuarioCargoGridView.Appearance.TopNewRow.BackColor = System.Drawing.Color.White;
            this.UsuarioCargoGridView.Appearance.TopNewRow.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Italic);
            this.UsuarioCargoGridView.Appearance.TopNewRow.Options.UseBackColor = true;
            this.UsuarioCargoGridView.Appearance.TopNewRow.Options.UseFont = true;
            this.UsuarioCargoGridView.Appearance.VertLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.UsuarioCargoGridView.Appearance.VertLine.Options.UseBackColor = true;
            this.UsuarioCargoGridView.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colCodigo,
            this.colNombre,
            this.colEstadoRegistro});
            this.UsuarioCargoGridView.GridControl = this.CargoGridControl;
            this.UsuarioCargoGridView.Name = "UsuarioCargoGridView";
            this.UsuarioCargoGridView.OptionsBehavior.AllowDeleteRows = DevExpress.Utils.DefaultBoolean.False;
            this.UsuarioCargoGridView.OptionsCustomization.AllowGroup = false;
            this.UsuarioCargoGridView.OptionsCustomization.AllowQuickHideColumns = false;
            this.UsuarioCargoGridView.OptionsDetail.EnableMasterViewMode = false;
            this.UsuarioCargoGridView.OptionsNavigation.AutoFocusNewRow = true;
            this.UsuarioCargoGridView.OptionsNavigation.EnterMoveNextColumn = true;
            this.UsuarioCargoGridView.OptionsView.EnableAppearanceEvenRow = true;
            this.UsuarioCargoGridView.OptionsView.EnableAppearanceOddRow = true;
            this.UsuarioCargoGridView.OptionsView.NewItemRowPosition = DevExpress.XtraGrid.Views.Grid.NewItemRowPosition.Bottom;
            this.UsuarioCargoGridView.OptionsView.RowAutoHeight = true;
            this.UsuarioCargoGridView.OptionsView.ShowGroupPanel = false;
            this.UsuarioCargoGridView.InitNewRow += new DevExpress.XtraGrid.Views.Grid.InitNewRowEventHandler(this.UsuarioCargoGridView_InitNewRow);
            this.UsuarioCargoGridView.ValidateRow += new DevExpress.XtraGrid.Views.Base.ValidateRowEventHandler(this.UsuarioCargoGridView_ValidateRow);
            // 
            // colCodigo
            // 
            this.colCodigo.Caption = "Código";
            this.colCodigo.FieldName = "Codigo";
            this.colCodigo.MaxWidth = 250;
            this.colCodigo.Name = "colCodigo";
            this.colCodigo.ToolTip = "Código del Cargo";
            this.colCodigo.Visible = true;
            this.colCodigo.VisibleIndex = 0;
            this.colCodigo.Width = 250;
            // 
            // colNombre
            // 
            this.colNombre.FieldName = "NombreCargo";
            this.colNombre.Name = "colNombre";
            this.colNombre.ToolTip = "Nombre del Cargo";
            this.colNombre.Visible = true;
            this.colNombre.VisibleIndex = 1;
            this.colNombre.Width = 579;
            // 
            // colEstadoRegistro
            // 
            this.colEstadoRegistro.Caption = "Estado";
            this.colEstadoRegistro.ColumnEdit = this.EstadoItemLookUpEdit;
            this.colEstadoRegistro.FieldName = "EstadoRegistro";
            this.colEstadoRegistro.MaxWidth = 150;
            this.colEstadoRegistro.Name = "colEstadoRegistro";
            this.colEstadoRegistro.OptionsColumn.AllowSize = false;
            this.colEstadoRegistro.ToolTip = "Estado del Cargo";
            this.colEstadoRegistro.Visible = true;
            this.colEstadoRegistro.VisibleIndex = 2;
            this.colEstadoRegistro.Width = 136;
            // 
            // EstadoItemLookUpEdit
            // 
            this.EstadoItemLookUpEdit.AppearanceDropDown.Font = new System.Drawing.Font("Tahoma", 12F);
            this.EstadoItemLookUpEdit.AppearanceDropDown.Options.UseFont = true;
            this.EstadoItemLookUpEdit.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup;
            this.EstadoItemLookUpEdit.BestFitRowCount = 3;
            this.EstadoItemLookUpEdit.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.EstadoItemLookUpEdit.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] {
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Value", "Valor")});
            this.EstadoItemLookUpEdit.DataSource = this.EnumeradoEstadobindingSource;
            this.EstadoItemLookUpEdit.DisplayMember = "Value";
            this.EstadoItemLookUpEdit.DropDownRows = 3;
            this.EstadoItemLookUpEdit.Name = "EstadoItemLookUpEdit";
            this.EstadoItemLookUpEdit.NullText = "";
            this.EstadoItemLookUpEdit.PopupFormMinSize = new System.Drawing.Size(100, 0);
            this.EstadoItemLookUpEdit.PopupSizeable = false;
            this.EstadoItemLookUpEdit.ShowHeader = false;
            this.EstadoItemLookUpEdit.ValueMember = "Key";
            // 
            // repositoryItemTextEdit1
            // 
            this.repositoryItemTextEdit1.MaxLength = 100;
            this.repositoryItemTextEdit1.Name = "repositoryItemTextEdit1";
            // 
            // repositoryItemTextEdit2
            // 
            this.repositoryItemTextEdit2.MaxLength = 20;
            this.repositoryItemTextEdit2.Name = "repositoryItemTextEdit2";
            // 
            // repositoryItemLookUpEdit2
            // 
            this.repositoryItemLookUpEdit2.AppearanceDropDown.Font = new System.Drawing.Font("Tahoma", 12F);
            this.repositoryItemLookUpEdit2.AppearanceDropDown.Options.UseFont = true;
            this.repositoryItemLookUpEdit2.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup;
            this.repositoryItemLookUpEdit2.BestFitRowCount = 3;
            this.repositoryItemLookUpEdit2.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.repositoryItemLookUpEdit2.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] {
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Value", "Valor")});
            this.repositoryItemLookUpEdit2.DisplayMember = "Value";
            this.repositoryItemLookUpEdit2.DropDownRows = 3;
            this.repositoryItemLookUpEdit2.Name = "repositoryItemLookUpEdit2";
            this.repositoryItemLookUpEdit2.NullText = "";
            this.repositoryItemLookUpEdit2.PopupSizeable = false;
            this.repositoryItemLookUpEdit2.ShowHeader = false;
            this.repositoryItemLookUpEdit2.ValueMember = "Key";
            // 
            // UsuarioCargo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(579, 261);
            this.Controls.Add(this.CargoGridControl);
            this.Name = "UsuarioCargo";
            this.Text = "UsuarioCargo";
            this.Load += new System.EventHandler(this.UsuarioCargo_Load);
            ((System.ComponentModel.ISupportInitialize)(this.CargoGridControl)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.UsuarioCargoBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.UsuarioCargoGridView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.EstadoItemLookUpEdit)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.EnumeradoEstadobindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemTextEdit1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemTextEdit2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemLookUpEdit2)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Controles.CajaGridControl CargoGridControl;
        private DevExpress.XtraGrid.Views.Grid.GridView UsuarioCargoGridView;
        private DevExpress.XtraGrid.Columns.GridColumn colNombre;
        private DevExpress.XtraEditors.Repository.RepositoryItemTextEdit repositoryItemTextEdit1;
        private DevExpress.XtraGrid.Columns.GridColumn colCodigo;
        private DevExpress.XtraEditors.Repository.RepositoryItemTextEdit repositoryItemTextEdit2;
        private DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit repositoryItemLookUpEdit2;
        private DevExpress.XtraGrid.Columns.GridColumn colEstadoRegistro;
        private DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit EstadoItemLookUpEdit;
        private System.Windows.Forms.BindingSource UsuarioCargoBindingSource;
        private System.Windows.Forms.BindingSource EnumeradoEstadobindingSource;
    }
}