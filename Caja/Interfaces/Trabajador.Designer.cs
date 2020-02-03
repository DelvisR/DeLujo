namespace Caja.Interfaces
{
    partial class Trabajador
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
            this.TrabajadoresGridControl = new Caja.Controles.CajaGridControl();
            this.TrabajadoresBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.TrabajadoresGridView = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colNombre = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repositoryItemTextEdit1 = new DevExpress.XtraEditors.Repository.RepositoryItemTextEdit();
            this.colApellido = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colIdentidad = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colCargo = new DevExpress.XtraGrid.Columns.GridColumn();
            this.CargoItemLookUpEdit = new DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit();
            this.CargobindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.colArea = new DevExpress.XtraGrid.Columns.GridColumn();
            this.AreaItemLookUpEdit = new DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit();
            this.AreabindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.colSalario = new DevExpress.XtraGrid.Columns.GridColumn();
            this.SalarioItemCalcEdit = new DevExpress.XtraEditors.Repository.RepositoryItemCalcEdit();
            this.colTipoPago = new DevExpress.XtraGrid.Columns.GridColumn();
            this.PagoSegunItemLookUpEdit = new DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit();
            this.PagoSegunbindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.colEstadoRegistro = new DevExpress.XtraGrid.Columns.GridColumn();
            this.EstadoItemLookUpEdit = new DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit();
            this.EnumeradoEstadobindingSource = new System.Windows.Forms.BindingSource(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.TrabajadoresGridControl)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.TrabajadoresBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.TrabajadoresGridView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemTextEdit1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.CargoItemLookUpEdit)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.CargobindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.AreaItemLookUpEdit)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.AreabindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.SalarioItemCalcEdit)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PagoSegunItemLookUpEdit)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PagoSegunbindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.EstadoItemLookUpEdit)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.EnumeradoEstadobindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // TrabajadoresGridControl
            // 
            this.TrabajadoresGridControl.DataSource = this.TrabajadoresBindingSource;
            this.TrabajadoresGridControl.DContext = null;
            this.TrabajadoresGridControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.TrabajadoresGridControl.Location = new System.Drawing.Point(0, 0);
            this.TrabajadoresGridControl.MainView = this.TrabajadoresGridView;
            this.TrabajadoresGridControl.MostrarBotonEliminarEnViews = "ClienteSuministradoresGridView";
            this.TrabajadoresGridControl.MostrarBotonImprimirEnViews = null;
            this.TrabajadoresGridControl.Name = "TrabajadoresGridControl";
            this.TrabajadoresGridControl.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] {
            this.repositoryItemTextEdit1,
            this.CargoItemLookUpEdit,
            this.AreaItemLookUpEdit,
            this.SalarioItemCalcEdit,
            this.EstadoItemLookUpEdit,
            this.PagoSegunItemLookUpEdit});
            this.TrabajadoresGridControl.ShowOnlyPredefinedDetails = true;
            this.TrabajadoresGridControl.Size = new System.Drawing.Size(1186, 261);
            this.TrabajadoresGridControl.TabIndex = 2;
            this.TrabajadoresGridControl.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.TrabajadoresGridView});
            // 
            // TrabajadoresBindingSource
            // 
            this.TrabajadoresBindingSource.DataSource = typeof(CajaComun.Datos.Trabajadores);
            // 
            // TrabajadoresGridView
            // 
            this.TrabajadoresGridView.Appearance.ColumnFilterButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.TrabajadoresGridView.Appearance.ColumnFilterButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.TrabajadoresGridView.Appearance.ColumnFilterButton.ForeColor = System.Drawing.Color.Black;
            this.TrabajadoresGridView.Appearance.ColumnFilterButton.Options.UseBackColor = true;
            this.TrabajadoresGridView.Appearance.ColumnFilterButton.Options.UseBorderColor = true;
            this.TrabajadoresGridView.Appearance.ColumnFilterButton.Options.UseForeColor = true;
            this.TrabajadoresGridView.Appearance.ColumnFilterButtonActive.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(240)))), ((int)(((byte)(163)))));
            this.TrabajadoresGridView.Appearance.ColumnFilterButtonActive.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(240)))), ((int)(((byte)(163)))));
            this.TrabajadoresGridView.Appearance.ColumnFilterButtonActive.ForeColor = System.Drawing.Color.Black;
            this.TrabajadoresGridView.Appearance.ColumnFilterButtonActive.Options.UseBackColor = true;
            this.TrabajadoresGridView.Appearance.ColumnFilterButtonActive.Options.UseBorderColor = true;
            this.TrabajadoresGridView.Appearance.ColumnFilterButtonActive.Options.UseForeColor = true;
            this.TrabajadoresGridView.Appearance.Empty.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.TrabajadoresGridView.Appearance.Empty.BackColor2 = System.Drawing.Color.White;
            this.TrabajadoresGridView.Appearance.Empty.Options.UseBackColor = true;
            this.TrabajadoresGridView.Appearance.EvenRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(173)))));
            this.TrabajadoresGridView.Appearance.EvenRow.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(173)))));
            this.TrabajadoresGridView.Appearance.EvenRow.ForeColor = System.Drawing.Color.Black;
            this.TrabajadoresGridView.Appearance.EvenRow.Options.UseBackColor = true;
            this.TrabajadoresGridView.Appearance.EvenRow.Options.UseBorderColor = true;
            this.TrabajadoresGridView.Appearance.EvenRow.Options.UseForeColor = true;
            this.TrabajadoresGridView.Appearance.FilterCloseButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.TrabajadoresGridView.Appearance.FilterCloseButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.TrabajadoresGridView.Appearance.FilterCloseButton.ForeColor = System.Drawing.Color.Black;
            this.TrabajadoresGridView.Appearance.FilterCloseButton.Options.UseBackColor = true;
            this.TrabajadoresGridView.Appearance.FilterCloseButton.Options.UseBorderColor = true;
            this.TrabajadoresGridView.Appearance.FilterCloseButton.Options.UseForeColor = true;
            this.TrabajadoresGridView.Appearance.FilterPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.TrabajadoresGridView.Appearance.FilterPanel.BackColor2 = System.Drawing.Color.White;
            this.TrabajadoresGridView.Appearance.FilterPanel.Font = new System.Drawing.Font("Tahoma", 10F);
            this.TrabajadoresGridView.Appearance.FilterPanel.ForeColor = System.Drawing.Color.Black;
            this.TrabajadoresGridView.Appearance.FilterPanel.Options.UseBackColor = true;
            this.TrabajadoresGridView.Appearance.FilterPanel.Options.UseFont = true;
            this.TrabajadoresGridView.Appearance.FilterPanel.Options.UseForeColor = true;
            this.TrabajadoresGridView.Appearance.FixedLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(159)))), ((int)(((byte)(69)))));
            this.TrabajadoresGridView.Appearance.FixedLine.Options.UseBackColor = true;
            this.TrabajadoresGridView.Appearance.FocusedCell.BackColor = System.Drawing.Color.White;
            this.TrabajadoresGridView.Appearance.FocusedCell.ForeColor = System.Drawing.Color.Black;
            this.TrabajadoresGridView.Appearance.FocusedCell.Options.UseBackColor = true;
            this.TrabajadoresGridView.Appearance.FocusedCell.Options.UseForeColor = true;
            this.TrabajadoresGridView.Appearance.FocusedRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(129)))), ((int)(((byte)(152)))), ((int)(((byte)(49)))));
            this.TrabajadoresGridView.Appearance.FocusedRow.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(144)))), ((int)(((byte)(167)))), ((int)(((byte)(62)))));
            this.TrabajadoresGridView.Appearance.FocusedRow.Font = new System.Drawing.Font("Tahoma", 12F);
            this.TrabajadoresGridView.Appearance.FocusedRow.ForeColor = System.Drawing.Color.White;
            this.TrabajadoresGridView.Appearance.FocusedRow.Options.UseBackColor = true;
            this.TrabajadoresGridView.Appearance.FocusedRow.Options.UseBorderColor = true;
            this.TrabajadoresGridView.Appearance.FocusedRow.Options.UseFont = true;
            this.TrabajadoresGridView.Appearance.FocusedRow.Options.UseForeColor = true;
            this.TrabajadoresGridView.Appearance.FooterPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.TrabajadoresGridView.Appearance.FooterPanel.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.TrabajadoresGridView.Appearance.FooterPanel.Font = new System.Drawing.Font("Tahoma", 10F);
            this.TrabajadoresGridView.Appearance.FooterPanel.ForeColor = System.Drawing.Color.Black;
            this.TrabajadoresGridView.Appearance.FooterPanel.Options.UseBackColor = true;
            this.TrabajadoresGridView.Appearance.FooterPanel.Options.UseBorderColor = true;
            this.TrabajadoresGridView.Appearance.FooterPanel.Options.UseFont = true;
            this.TrabajadoresGridView.Appearance.FooterPanel.Options.UseForeColor = true;
            this.TrabajadoresGridView.Appearance.GroupButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.TrabajadoresGridView.Appearance.GroupButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.TrabajadoresGridView.Appearance.GroupButton.ForeColor = System.Drawing.Color.Black;
            this.TrabajadoresGridView.Appearance.GroupButton.Options.UseBackColor = true;
            this.TrabajadoresGridView.Appearance.GroupButton.Options.UseBorderColor = true;
            this.TrabajadoresGridView.Appearance.GroupButton.Options.UseForeColor = true;
            this.TrabajadoresGridView.Appearance.GroupFooter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.TrabajadoresGridView.Appearance.GroupFooter.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.TrabajadoresGridView.Appearance.GroupFooter.Font = new System.Drawing.Font("Tahoma", 10F);
            this.TrabajadoresGridView.Appearance.GroupFooter.ForeColor = System.Drawing.Color.Black;
            this.TrabajadoresGridView.Appearance.GroupFooter.Options.UseBackColor = true;
            this.TrabajadoresGridView.Appearance.GroupFooter.Options.UseBorderColor = true;
            this.TrabajadoresGridView.Appearance.GroupFooter.Options.UseFont = true;
            this.TrabajadoresGridView.Appearance.GroupFooter.Options.UseForeColor = true;
            this.TrabajadoresGridView.Appearance.GroupPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.TrabajadoresGridView.Appearance.GroupPanel.BackColor2 = System.Drawing.Color.White;
            this.TrabajadoresGridView.Appearance.GroupPanel.Font = new System.Drawing.Font("Tahoma", 10F);
            this.TrabajadoresGridView.Appearance.GroupPanel.ForeColor = System.Drawing.Color.Black;
            this.TrabajadoresGridView.Appearance.GroupPanel.Options.UseBackColor = true;
            this.TrabajadoresGridView.Appearance.GroupPanel.Options.UseFont = true;
            this.TrabajadoresGridView.Appearance.GroupPanel.Options.UseForeColor = true;
            this.TrabajadoresGridView.Appearance.GroupRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.TrabajadoresGridView.Appearance.GroupRow.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.TrabajadoresGridView.Appearance.GroupRow.Font = new System.Drawing.Font("Tahoma", 10F);
            this.TrabajadoresGridView.Appearance.GroupRow.ForeColor = System.Drawing.Color.Black;
            this.TrabajadoresGridView.Appearance.GroupRow.Options.UseBackColor = true;
            this.TrabajadoresGridView.Appearance.GroupRow.Options.UseBorderColor = true;
            this.TrabajadoresGridView.Appearance.GroupRow.Options.UseFont = true;
            this.TrabajadoresGridView.Appearance.GroupRow.Options.UseForeColor = true;
            this.TrabajadoresGridView.Appearance.HeaderPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(214)))), ((int)(((byte)(115)))));
            this.TrabajadoresGridView.Appearance.HeaderPanel.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(214)))), ((int)(((byte)(115)))));
            this.TrabajadoresGridView.Appearance.HeaderPanel.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold);
            this.TrabajadoresGridView.Appearance.HeaderPanel.ForeColor = System.Drawing.Color.Black;
            this.TrabajadoresGridView.Appearance.HeaderPanel.Options.UseBackColor = true;
            this.TrabajadoresGridView.Appearance.HeaderPanel.Options.UseBorderColor = true;
            this.TrabajadoresGridView.Appearance.HeaderPanel.Options.UseFont = true;
            this.TrabajadoresGridView.Appearance.HeaderPanel.Options.UseForeColor = true;
            this.TrabajadoresGridView.Appearance.HideSelectionRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(176)))), ((int)(((byte)(84)))));
            this.TrabajadoresGridView.Appearance.HideSelectionRow.ForeColor = System.Drawing.Color.White;
            this.TrabajadoresGridView.Appearance.HideSelectionRow.Options.UseBackColor = true;
            this.TrabajadoresGridView.Appearance.HideSelectionRow.Options.UseForeColor = true;
            this.TrabajadoresGridView.Appearance.HorzLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.TrabajadoresGridView.Appearance.HorzLine.Options.UseBackColor = true;
            this.TrabajadoresGridView.Appearance.OddRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(240)))), ((int)(((byte)(163)))));
            this.TrabajadoresGridView.Appearance.OddRow.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(240)))), ((int)(((byte)(163)))));
            this.TrabajadoresGridView.Appearance.OddRow.ForeColor = System.Drawing.Color.Black;
            this.TrabajadoresGridView.Appearance.OddRow.Options.UseBackColor = true;
            this.TrabajadoresGridView.Appearance.OddRow.Options.UseBorderColor = true;
            this.TrabajadoresGridView.Appearance.OddRow.Options.UseForeColor = true;
            this.TrabajadoresGridView.Appearance.Preview.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(255)))), ((int)(((byte)(220)))));
            this.TrabajadoresGridView.Appearance.Preview.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(255)))), ((int)(((byte)(220)))));
            this.TrabajadoresGridView.Appearance.Preview.Font = new System.Drawing.Font("Verdana", 7.5F);
            this.TrabajadoresGridView.Appearance.Preview.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(157)))), ((int)(((byte)(177)))), ((int)(((byte)(90)))));
            this.TrabajadoresGridView.Appearance.Preview.Options.UseBackColor = true;
            this.TrabajadoresGridView.Appearance.Preview.Options.UseBorderColor = true;
            this.TrabajadoresGridView.Appearance.Preview.Options.UseFont = true;
            this.TrabajadoresGridView.Appearance.Preview.Options.UseForeColor = true;
            this.TrabajadoresGridView.Appearance.Row.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(173)))));
            this.TrabajadoresGridView.Appearance.Row.Font = new System.Drawing.Font("Tahoma", 12F);
            this.TrabajadoresGridView.Appearance.Row.ForeColor = System.Drawing.Color.Black;
            this.TrabajadoresGridView.Appearance.Row.Options.UseBackColor = true;
            this.TrabajadoresGridView.Appearance.Row.Options.UseFont = true;
            this.TrabajadoresGridView.Appearance.Row.Options.UseForeColor = true;
            this.TrabajadoresGridView.Appearance.RowSeparator.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.TrabajadoresGridView.Appearance.RowSeparator.BackColor2 = System.Drawing.Color.White;
            this.TrabajadoresGridView.Appearance.RowSeparator.Options.UseBackColor = true;
            this.TrabajadoresGridView.Appearance.SelectedRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(144)))), ((int)(((byte)(167)))), ((int)(((byte)(62)))));
            this.TrabajadoresGridView.Appearance.SelectedRow.Options.UseBackColor = true;
            this.TrabajadoresGridView.Appearance.TopNewRow.BackColor = System.Drawing.Color.White;
            this.TrabajadoresGridView.Appearance.TopNewRow.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Italic);
            this.TrabajadoresGridView.Appearance.TopNewRow.Options.UseBackColor = true;
            this.TrabajadoresGridView.Appearance.TopNewRow.Options.UseFont = true;
            this.TrabajadoresGridView.Appearance.VertLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.TrabajadoresGridView.Appearance.VertLine.Options.UseBackColor = true;
            this.TrabajadoresGridView.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colNombre,
            this.colApellido,
            this.colIdentidad,
            this.colCargo,
            this.colArea,
            this.colSalario,
            this.colTipoPago,
            this.colEstadoRegistro});
            this.TrabajadoresGridView.GridControl = this.TrabajadoresGridControl;
            this.TrabajadoresGridView.Name = "TrabajadoresGridView";
            this.TrabajadoresGridView.OptionsBehavior.AllowDeleteRows = DevExpress.Utils.DefaultBoolean.False;
            this.TrabajadoresGridView.OptionsCustomization.AllowGroup = false;
            this.TrabajadoresGridView.OptionsCustomization.AllowQuickHideColumns = false;
            this.TrabajadoresGridView.OptionsDetail.EnableMasterViewMode = false;
            this.TrabajadoresGridView.OptionsNavigation.AutoFocusNewRow = true;
            this.TrabajadoresGridView.OptionsNavigation.EnterMoveNextColumn = true;
            this.TrabajadoresGridView.OptionsView.EnableAppearanceEvenRow = true;
            this.TrabajadoresGridView.OptionsView.EnableAppearanceOddRow = true;
            this.TrabajadoresGridView.OptionsView.NewItemRowPosition = DevExpress.XtraGrid.Views.Grid.NewItemRowPosition.Bottom;
            this.TrabajadoresGridView.OptionsView.RowAutoHeight = true;
            this.TrabajadoresGridView.OptionsView.ShowGroupPanel = false;
            this.TrabajadoresGridView.InitNewRow += new DevExpress.XtraGrid.Views.Grid.InitNewRowEventHandler(this.TrabajadoresGridView_InitNewRow);
            // 
            // colNombre
            // 
            this.colNombre.ColumnEdit = this.repositoryItemTextEdit1;
            this.colNombre.FieldName = "Nombre";
            this.colNombre.Name = "colNombre";
            this.colNombre.ToolTip = "Nombre del Trabajador";
            this.colNombre.Visible = true;
            this.colNombre.VisibleIndex = 0;
            this.colNombre.Width = 158;
            // 
            // repositoryItemTextEdit1
            // 
            this.repositoryItemTextEdit1.MaxLength = 100;
            this.repositoryItemTextEdit1.Name = "repositoryItemTextEdit1";
            // 
            // colApellido
            // 
            this.colApellido.Caption = "Apellidos";
            this.colApellido.FieldName = "Apellido";
            this.colApellido.Name = "colApellido";
            this.colApellido.ToolTip = "Apellidos del Trabajador";
            this.colApellido.Visible = true;
            this.colApellido.VisibleIndex = 1;
            this.colApellido.Width = 87;
            // 
            // colIdentidad
            // 
            this.colIdentidad.Caption = "No. Identidad";
            this.colIdentidad.FieldName = "CarnetIDent";
            this.colIdentidad.Name = "colIdentidad";
            this.colIdentidad.Visible = true;
            this.colIdentidad.VisibleIndex = 2;
            this.colIdentidad.Width = 139;
            // 
            // colCargo
            // 
            this.colCargo.Caption = "Cargo";
            this.colCargo.ColumnEdit = this.CargoItemLookUpEdit;
            this.colCargo.FieldName = "CargoId";
            this.colCargo.MaxWidth = 250;
            this.colCargo.Name = "colCargo";
            this.colCargo.ToolTip = "Cargo del Trabajador";
            this.colCargo.Visible = true;
            this.colCargo.VisibleIndex = 3;
            this.colCargo.Width = 218;
            // 
            // CargoItemLookUpEdit
            // 
            this.CargoItemLookUpEdit.AppearanceDropDown.Font = new System.Drawing.Font("Tahoma", 12F);
            this.CargoItemLookUpEdit.AppearanceDropDown.Options.UseFont = true;
            this.CargoItemLookUpEdit.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup;
            this.CargoItemLookUpEdit.BestFitRowCount = 3;
            this.CargoItemLookUpEdit.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.CargoItemLookUpEdit.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] {
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("NombreCargo", "Cargo")});
            this.CargoItemLookUpEdit.DataSource = this.CargobindingSource;
            this.CargoItemLookUpEdit.DisplayMember = "NombreCargo";
            this.CargoItemLookUpEdit.DropDownRows = 6;
            this.CargoItemLookUpEdit.Name = "CargoItemLookUpEdit";
            this.CargoItemLookUpEdit.NullText = "";
            this.CargoItemLookUpEdit.PopupFormMinSize = new System.Drawing.Size(100, 0);
            this.CargoItemLookUpEdit.PopupSizeable = false;
            this.CargoItemLookUpEdit.ShowHeader = false;
            this.CargoItemLookUpEdit.ValueMember = "UsuarioCargoId";
            // 
            // CargobindingSource
            // 
            this.CargobindingSource.DataSource = typeof(CajaComun.Datos.UsuarioCargo);
            // 
            // colArea
            // 
            this.colArea.Caption = "Área";
            this.colArea.ColumnEdit = this.AreaItemLookUpEdit;
            this.colArea.FieldName = "AreaId";
            this.colArea.Name = "colArea";
            this.colArea.OptionsColumn.AllowSize = false;
            this.colArea.ToolTip = "Área a la que pertenece el trabajador para el pago";
            this.colArea.Visible = true;
            this.colArea.VisibleIndex = 4;
            this.colArea.Width = 158;
            // 
            // AreaItemLookUpEdit
            // 
            this.AreaItemLookUpEdit.AppearanceDropDown.Font = new System.Drawing.Font("Tahoma", 12F);
            this.AreaItemLookUpEdit.AppearanceDropDown.Options.UseFont = true;
            this.AreaItemLookUpEdit.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup;
            this.AreaItemLookUpEdit.BestFitRowCount = 3;
            this.AreaItemLookUpEdit.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.AreaItemLookUpEdit.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] {
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("NombreArea", "NombreArea")});
            this.AreaItemLookUpEdit.DataSource = this.AreabindingSource;
            this.AreaItemLookUpEdit.DisplayMember = "NombreArea";
            this.AreaItemLookUpEdit.DropDownRows = 6;
            this.AreaItemLookUpEdit.Name = "AreaItemLookUpEdit";
            this.AreaItemLookUpEdit.NullText = "";
            this.AreaItemLookUpEdit.PopupSizeable = false;
            this.AreaItemLookUpEdit.ShowHeader = false;
            this.AreaItemLookUpEdit.ValueMember = "AreaId";
            // 
            // AreabindingSource
            // 
            this.AreabindingSource.DataSource = typeof(CajaComun.Datos.Area);
            // 
            // colSalario
            // 
            this.colSalario.Caption = "Salario Mín";
            this.colSalario.ColumnEdit = this.SalarioItemCalcEdit;
            this.colSalario.FieldName = "SalarioMin";
            this.colSalario.Name = "colSalario";
            this.colSalario.ToolTip = "Salario mínimo a pagar, si se queda en cero se toma el valor seleccionado en el á" +
    "rea";
            this.colSalario.Visible = true;
            this.colSalario.VisibleIndex = 5;
            this.colSalario.Width = 117;
            // 
            // SalarioItemCalcEdit
            // 
            this.SalarioItemCalcEdit.AutoHeight = false;
            this.SalarioItemCalcEdit.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.SalarioItemCalcEdit.DisplayFormat.FormatString = "n2";
            this.SalarioItemCalcEdit.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.SalarioItemCalcEdit.Mask.BeepOnError = true;
            this.SalarioItemCalcEdit.Mask.EditMask = "\\d{0,10}(\\.\\d{1,5})?";
            this.SalarioItemCalcEdit.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.RegEx;
            this.SalarioItemCalcEdit.Mask.ShowPlaceHolders = false;
            this.SalarioItemCalcEdit.Name = "SalarioItemCalcEdit";
            this.SalarioItemCalcEdit.NullText = "0";
            // 
            // colTipoPago
            // 
            this.colTipoPago.Caption = "Pago según";
            this.colTipoPago.ColumnEdit = this.PagoSegunItemLookUpEdit;
            this.colTipoPago.FieldName = "PagoSegun";
            this.colTipoPago.Name = "colTipoPago";
            this.colTipoPago.ToolTip = "Pagar según la obtención de los ingresos";
            this.colTipoPago.Visible = true;
            this.colTipoPago.VisibleIndex = 6;
            this.colTipoPago.Width = 141;
            // 
            // PagoSegunItemLookUpEdit
            // 
            this.PagoSegunItemLookUpEdit.AutoHeight = false;
            this.PagoSegunItemLookUpEdit.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.PagoSegunItemLookUpEdit.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] {
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Value", "Valor")});
            this.PagoSegunItemLookUpEdit.DataSource = this.PagoSegunbindingSource;
            this.PagoSegunItemLookUpEdit.DisplayMember = "Value";
            this.PagoSegunItemLookUpEdit.Name = "PagoSegunItemLookUpEdit";
            this.PagoSegunItemLookUpEdit.NullText = "";
            this.PagoSegunItemLookUpEdit.ShowHeader = false;
            this.PagoSegunItemLookUpEdit.ValueMember = "Key";
            // 
            // colEstadoRegistro
            // 
            this.colEstadoRegistro.Caption = "Estado";
            this.colEstadoRegistro.ColumnEdit = this.EstadoItemLookUpEdit;
            this.colEstadoRegistro.FieldName = "EstadoRegistro";
            this.colEstadoRegistro.MaxWidth = 150;
            this.colEstadoRegistro.Name = "colEstadoRegistro";
            this.colEstadoRegistro.OptionsColumn.AllowSize = false;
            this.colEstadoRegistro.ToolTip = "Estado del Cliente o Suministrador";
            this.colEstadoRegistro.Visible = true;
            this.colEstadoRegistro.VisibleIndex = 7;
            this.colEstadoRegistro.Width = 150;
            // 
            // EstadoItemLookUpEdit
            // 
            this.EstadoItemLookUpEdit.AutoHeight = false;
            this.EstadoItemLookUpEdit.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.EstadoItemLookUpEdit.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] {
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Value", "Estado")});
            this.EstadoItemLookUpEdit.DataSource = this.EnumeradoEstadobindingSource;
            this.EstadoItemLookUpEdit.DisplayMember = "Value";
            this.EstadoItemLookUpEdit.Name = "EstadoItemLookUpEdit";
            this.EstadoItemLookUpEdit.NullText = "";
            this.EstadoItemLookUpEdit.PopupFormMinSize = new System.Drawing.Size(100, 0);
            this.EstadoItemLookUpEdit.PopupSizeable = false;
            this.EstadoItemLookUpEdit.ShowHeader = false;
            this.EstadoItemLookUpEdit.ValueMember = "Key";
            // 
            // Trabajador
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1186, 261);
            this.Controls.Add(this.TrabajadoresGridControl);
            this.Name = "Trabajador";
            this.Text = "Trabajador";
            this.Load += new System.EventHandler(this.Trabajador_Load);
            ((System.ComponentModel.ISupportInitialize)(this.TrabajadoresGridControl)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.TrabajadoresBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.TrabajadoresGridView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemTextEdit1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.CargoItemLookUpEdit)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.CargobindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.AreaItemLookUpEdit)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.AreabindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.SalarioItemCalcEdit)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PagoSegunItemLookUpEdit)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PagoSegunbindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.EstadoItemLookUpEdit)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.EnumeradoEstadobindingSource)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Controles.CajaGridControl TrabajadoresGridControl;
        private DevExpress.XtraGrid.Views.Grid.GridView TrabajadoresGridView;
        private DevExpress.XtraGrid.Columns.GridColumn colNombre;
        private DevExpress.XtraEditors.Repository.RepositoryItemTextEdit repositoryItemTextEdit1;
        private DevExpress.XtraGrid.Columns.GridColumn colCargo;
        private DevExpress.XtraGrid.Columns.GridColumn colArea;
        private DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit AreaItemLookUpEdit;
        private DevExpress.XtraGrid.Columns.GridColumn colEstadoRegistro;
        private DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit CargoItemLookUpEdit;
        private System.Windows.Forms.BindingSource TrabajadoresBindingSource;
        private System.Windows.Forms.BindingSource EnumeradoEstadobindingSource;
        private System.Windows.Forms.BindingSource CargobindingSource;
        private System.Windows.Forms.BindingSource AreabindingSource;
        private DevExpress.XtraGrid.Columns.GridColumn colApellido;
        private DevExpress.XtraGrid.Columns.GridColumn colIdentidad;
        private DevExpress.XtraGrid.Columns.GridColumn colSalario;
        private DevExpress.XtraEditors.Repository.RepositoryItemCalcEdit SalarioItemCalcEdit;
        private DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit EstadoItemLookUpEdit;
        private DevExpress.XtraGrid.Columns.GridColumn colTipoPago;
        private DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit PagoSegunItemLookUpEdit;
        private System.Windows.Forms.BindingSource PagoSegunbindingSource;
    }
}