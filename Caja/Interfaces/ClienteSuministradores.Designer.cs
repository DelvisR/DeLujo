using Caja.Controles;

namespace Caja.Interfaces
{
    partial class ClienteSuministradores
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
            this.ClienteSuministradoresBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.EnumeradoEstadobindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.ClienteSuministradoresGridControl = new Caja.Controles.CajaGridControl();
            this.ClienteSuministradoresGridView = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colCodigo = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repositoryItemTextEdit10 = new DevExpress.XtraEditors.Repository.RepositoryItemTextEdit();
            this.colNombre = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repositoryItemTextEdit100 = new DevExpress.XtraEditors.Repository.RepositoryItemTextEdit();
            this.colDireccion = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repositoryItemTextEdit500 = new DevExpress.XtraEditors.Repository.RepositoryItemTextEdit();
            this.colIdentificacion = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repositoryItemTextEdit20 = new DevExpress.XtraEditors.Repository.RepositoryItemTextEdit();
            this.colTipoClienteSuministrador = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repositoryItemLookUpEdit2 = new DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit();
            this.EnumeradoTipoClientesuministradorBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.colTelefono = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repositoryItemTextEdit15 = new DevExpress.XtraEditors.Repository.RepositoryItemTextEdit();
            this.colEstadoRegistro = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repositoryItemLookUpEdit1 = new DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit();
            this.colFechaCreado = new DevExpress.XtraGrid.Columns.GridColumn();
            ((System.ComponentModel.ISupportInitialize)(this.ClienteSuministradoresBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.EnumeradoEstadobindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ClienteSuministradoresGridControl)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ClienteSuministradoresGridView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemTextEdit10)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemTextEdit100)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemTextEdit500)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemTextEdit20)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemLookUpEdit2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.EnumeradoTipoClientesuministradorBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemTextEdit15)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemLookUpEdit1)).BeginInit();
            this.SuspendLayout();
            // 
            // ClienteSuministradoresBindingSource
            // 
            this.ClienteSuministradoresBindingSource.DataSource = typeof(CajaComun.Datos.ClienteSuministrador);
            // 
            // ClienteSuministradoresGridControl
            // 
            this.ClienteSuministradoresGridControl.Cursor = System.Windows.Forms.Cursors.Default;
            this.ClienteSuministradoresGridControl.DataSource = this.ClienteSuministradoresBindingSource;
            this.ClienteSuministradoresGridControl.DContext = null;
            this.ClienteSuministradoresGridControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ClienteSuministradoresGridControl.EmbeddedNavigator.Margin = new System.Windows.Forms.Padding(4);
            this.ClienteSuministradoresGridControl.Location = new System.Drawing.Point(0, 0);
            this.ClienteSuministradoresGridControl.MainView = this.ClienteSuministradoresGridView;
            this.ClienteSuministradoresGridControl.Margin = new System.Windows.Forms.Padding(4);
            this.ClienteSuministradoresGridControl.MostrarBotonEliminarEnViews = "ClienteSuministradoresGridView";
            this.ClienteSuministradoresGridControl.MostrarBotonImprimirEnViews = null;
            this.ClienteSuministradoresGridControl.Name = "ClienteSuministradoresGridControl";
            this.ClienteSuministradoresGridControl.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] {
            this.repositoryItemTextEdit100,
            this.repositoryItemTextEdit20,
            this.repositoryItemLookUpEdit1,
            this.repositoryItemLookUpEdit2,
            this.repositoryItemTextEdit10,
            this.repositoryItemTextEdit500,
            this.repositoryItemTextEdit15});
            this.ClienteSuministradoresGridControl.ShowOnlyPredefinedDetails = true;
            this.ClienteSuministradoresGridControl.Size = new System.Drawing.Size(1360, 587);
            this.ClienteSuministradoresGridControl.TabIndex = 1;
            this.ClienteSuministradoresGridControl.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.ClienteSuministradoresGridView});
            // 
            // ClienteSuministradoresGridView
            // 
            this.ClienteSuministradoresGridView.Appearance.ColumnFilterButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.ClienteSuministradoresGridView.Appearance.ColumnFilterButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.ClienteSuministradoresGridView.Appearance.ColumnFilterButton.ForeColor = System.Drawing.Color.Black;
            this.ClienteSuministradoresGridView.Appearance.ColumnFilterButton.Options.UseBackColor = true;
            this.ClienteSuministradoresGridView.Appearance.ColumnFilterButton.Options.UseBorderColor = true;
            this.ClienteSuministradoresGridView.Appearance.ColumnFilterButton.Options.UseForeColor = true;
            this.ClienteSuministradoresGridView.Appearance.ColumnFilterButtonActive.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(240)))), ((int)(((byte)(163)))));
            this.ClienteSuministradoresGridView.Appearance.ColumnFilterButtonActive.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(240)))), ((int)(((byte)(163)))));
            this.ClienteSuministradoresGridView.Appearance.ColumnFilterButtonActive.ForeColor = System.Drawing.Color.Black;
            this.ClienteSuministradoresGridView.Appearance.ColumnFilterButtonActive.Options.UseBackColor = true;
            this.ClienteSuministradoresGridView.Appearance.ColumnFilterButtonActive.Options.UseBorderColor = true;
            this.ClienteSuministradoresGridView.Appearance.ColumnFilterButtonActive.Options.UseForeColor = true;
            this.ClienteSuministradoresGridView.Appearance.Empty.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.ClienteSuministradoresGridView.Appearance.Empty.BackColor2 = System.Drawing.Color.White;
            this.ClienteSuministradoresGridView.Appearance.Empty.Options.UseBackColor = true;
            this.ClienteSuministradoresGridView.Appearance.EvenRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(173)))));
            this.ClienteSuministradoresGridView.Appearance.EvenRow.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(173)))));
            this.ClienteSuministradoresGridView.Appearance.EvenRow.ForeColor = System.Drawing.Color.Black;
            this.ClienteSuministradoresGridView.Appearance.EvenRow.Options.UseBackColor = true;
            this.ClienteSuministradoresGridView.Appearance.EvenRow.Options.UseBorderColor = true;
            this.ClienteSuministradoresGridView.Appearance.EvenRow.Options.UseForeColor = true;
            this.ClienteSuministradoresGridView.Appearance.FilterCloseButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.ClienteSuministradoresGridView.Appearance.FilterCloseButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.ClienteSuministradoresGridView.Appearance.FilterCloseButton.ForeColor = System.Drawing.Color.Black;
            this.ClienteSuministradoresGridView.Appearance.FilterCloseButton.Options.UseBackColor = true;
            this.ClienteSuministradoresGridView.Appearance.FilterCloseButton.Options.UseBorderColor = true;
            this.ClienteSuministradoresGridView.Appearance.FilterCloseButton.Options.UseForeColor = true;
            this.ClienteSuministradoresGridView.Appearance.FilterPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.ClienteSuministradoresGridView.Appearance.FilterPanel.BackColor2 = System.Drawing.Color.White;
            this.ClienteSuministradoresGridView.Appearance.FilterPanel.Font = new System.Drawing.Font("Tahoma", 10F);
            this.ClienteSuministradoresGridView.Appearance.FilterPanel.ForeColor = System.Drawing.Color.Black;
            this.ClienteSuministradoresGridView.Appearance.FilterPanel.Options.UseBackColor = true;
            this.ClienteSuministradoresGridView.Appearance.FilterPanel.Options.UseFont = true;
            this.ClienteSuministradoresGridView.Appearance.FilterPanel.Options.UseForeColor = true;
            this.ClienteSuministradoresGridView.Appearance.FixedLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(159)))), ((int)(((byte)(69)))));
            this.ClienteSuministradoresGridView.Appearance.FixedLine.Options.UseBackColor = true;
            this.ClienteSuministradoresGridView.Appearance.FocusedCell.BackColor = System.Drawing.Color.White;
            this.ClienteSuministradoresGridView.Appearance.FocusedCell.ForeColor = System.Drawing.Color.Black;
            this.ClienteSuministradoresGridView.Appearance.FocusedCell.Options.UseBackColor = true;
            this.ClienteSuministradoresGridView.Appearance.FocusedCell.Options.UseForeColor = true;
            this.ClienteSuministradoresGridView.Appearance.FocusedRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(129)))), ((int)(((byte)(152)))), ((int)(((byte)(49)))));
            this.ClienteSuministradoresGridView.Appearance.FocusedRow.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(144)))), ((int)(((byte)(167)))), ((int)(((byte)(62)))));
            this.ClienteSuministradoresGridView.Appearance.FocusedRow.Font = new System.Drawing.Font("Tahoma", 12F);
            this.ClienteSuministradoresGridView.Appearance.FocusedRow.ForeColor = System.Drawing.Color.White;
            this.ClienteSuministradoresGridView.Appearance.FocusedRow.Options.UseBackColor = true;
            this.ClienteSuministradoresGridView.Appearance.FocusedRow.Options.UseBorderColor = true;
            this.ClienteSuministradoresGridView.Appearance.FocusedRow.Options.UseFont = true;
            this.ClienteSuministradoresGridView.Appearance.FocusedRow.Options.UseForeColor = true;
            this.ClienteSuministradoresGridView.Appearance.FooterPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.ClienteSuministradoresGridView.Appearance.FooterPanel.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.ClienteSuministradoresGridView.Appearance.FooterPanel.Font = new System.Drawing.Font("Tahoma", 10F);
            this.ClienteSuministradoresGridView.Appearance.FooterPanel.ForeColor = System.Drawing.Color.Black;
            this.ClienteSuministradoresGridView.Appearance.FooterPanel.Options.UseBackColor = true;
            this.ClienteSuministradoresGridView.Appearance.FooterPanel.Options.UseBorderColor = true;
            this.ClienteSuministradoresGridView.Appearance.FooterPanel.Options.UseFont = true;
            this.ClienteSuministradoresGridView.Appearance.FooterPanel.Options.UseForeColor = true;
            this.ClienteSuministradoresGridView.Appearance.GroupButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.ClienteSuministradoresGridView.Appearance.GroupButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.ClienteSuministradoresGridView.Appearance.GroupButton.ForeColor = System.Drawing.Color.Black;
            this.ClienteSuministradoresGridView.Appearance.GroupButton.Options.UseBackColor = true;
            this.ClienteSuministradoresGridView.Appearance.GroupButton.Options.UseBorderColor = true;
            this.ClienteSuministradoresGridView.Appearance.GroupButton.Options.UseForeColor = true;
            this.ClienteSuministradoresGridView.Appearance.GroupFooter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.ClienteSuministradoresGridView.Appearance.GroupFooter.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.ClienteSuministradoresGridView.Appearance.GroupFooter.Font = new System.Drawing.Font("Tahoma", 10F);
            this.ClienteSuministradoresGridView.Appearance.GroupFooter.ForeColor = System.Drawing.Color.Black;
            this.ClienteSuministradoresGridView.Appearance.GroupFooter.Options.UseBackColor = true;
            this.ClienteSuministradoresGridView.Appearance.GroupFooter.Options.UseBorderColor = true;
            this.ClienteSuministradoresGridView.Appearance.GroupFooter.Options.UseFont = true;
            this.ClienteSuministradoresGridView.Appearance.GroupFooter.Options.UseForeColor = true;
            this.ClienteSuministradoresGridView.Appearance.GroupPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.ClienteSuministradoresGridView.Appearance.GroupPanel.BackColor2 = System.Drawing.Color.White;
            this.ClienteSuministradoresGridView.Appearance.GroupPanel.Font = new System.Drawing.Font("Tahoma", 10F);
            this.ClienteSuministradoresGridView.Appearance.GroupPanel.ForeColor = System.Drawing.Color.Black;
            this.ClienteSuministradoresGridView.Appearance.GroupPanel.Options.UseBackColor = true;
            this.ClienteSuministradoresGridView.Appearance.GroupPanel.Options.UseFont = true;
            this.ClienteSuministradoresGridView.Appearance.GroupPanel.Options.UseForeColor = true;
            this.ClienteSuministradoresGridView.Appearance.GroupRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.ClienteSuministradoresGridView.Appearance.GroupRow.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.ClienteSuministradoresGridView.Appearance.GroupRow.Font = new System.Drawing.Font("Tahoma", 10F);
            this.ClienteSuministradoresGridView.Appearance.GroupRow.ForeColor = System.Drawing.Color.Black;
            this.ClienteSuministradoresGridView.Appearance.GroupRow.Options.UseBackColor = true;
            this.ClienteSuministradoresGridView.Appearance.GroupRow.Options.UseBorderColor = true;
            this.ClienteSuministradoresGridView.Appearance.GroupRow.Options.UseFont = true;
            this.ClienteSuministradoresGridView.Appearance.GroupRow.Options.UseForeColor = true;
            this.ClienteSuministradoresGridView.Appearance.HeaderPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(214)))), ((int)(((byte)(115)))));
            this.ClienteSuministradoresGridView.Appearance.HeaderPanel.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(214)))), ((int)(((byte)(115)))));
            this.ClienteSuministradoresGridView.Appearance.HeaderPanel.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold);
            this.ClienteSuministradoresGridView.Appearance.HeaderPanel.ForeColor = System.Drawing.Color.Black;
            this.ClienteSuministradoresGridView.Appearance.HeaderPanel.Options.UseBackColor = true;
            this.ClienteSuministradoresGridView.Appearance.HeaderPanel.Options.UseBorderColor = true;
            this.ClienteSuministradoresGridView.Appearance.HeaderPanel.Options.UseFont = true;
            this.ClienteSuministradoresGridView.Appearance.HeaderPanel.Options.UseForeColor = true;
            this.ClienteSuministradoresGridView.Appearance.HideSelectionRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(176)))), ((int)(((byte)(84)))));
            this.ClienteSuministradoresGridView.Appearance.HideSelectionRow.ForeColor = System.Drawing.Color.White;
            this.ClienteSuministradoresGridView.Appearance.HideSelectionRow.Options.UseBackColor = true;
            this.ClienteSuministradoresGridView.Appearance.HideSelectionRow.Options.UseForeColor = true;
            this.ClienteSuministradoresGridView.Appearance.HorzLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.ClienteSuministradoresGridView.Appearance.HorzLine.Options.UseBackColor = true;
            this.ClienteSuministradoresGridView.Appearance.OddRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(240)))), ((int)(((byte)(163)))));
            this.ClienteSuministradoresGridView.Appearance.OddRow.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(240)))), ((int)(((byte)(163)))));
            this.ClienteSuministradoresGridView.Appearance.OddRow.ForeColor = System.Drawing.Color.Black;
            this.ClienteSuministradoresGridView.Appearance.OddRow.Options.UseBackColor = true;
            this.ClienteSuministradoresGridView.Appearance.OddRow.Options.UseBorderColor = true;
            this.ClienteSuministradoresGridView.Appearance.OddRow.Options.UseForeColor = true;
            this.ClienteSuministradoresGridView.Appearance.Preview.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(255)))), ((int)(((byte)(220)))));
            this.ClienteSuministradoresGridView.Appearance.Preview.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(255)))), ((int)(((byte)(220)))));
            this.ClienteSuministradoresGridView.Appearance.Preview.Font = new System.Drawing.Font("Verdana", 7.5F);
            this.ClienteSuministradoresGridView.Appearance.Preview.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(157)))), ((int)(((byte)(177)))), ((int)(((byte)(90)))));
            this.ClienteSuministradoresGridView.Appearance.Preview.Options.UseBackColor = true;
            this.ClienteSuministradoresGridView.Appearance.Preview.Options.UseBorderColor = true;
            this.ClienteSuministradoresGridView.Appearance.Preview.Options.UseFont = true;
            this.ClienteSuministradoresGridView.Appearance.Preview.Options.UseForeColor = true;
            this.ClienteSuministradoresGridView.Appearance.Row.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(173)))));
            this.ClienteSuministradoresGridView.Appearance.Row.Font = new System.Drawing.Font("Tahoma", 12F);
            this.ClienteSuministradoresGridView.Appearance.Row.ForeColor = System.Drawing.Color.Black;
            this.ClienteSuministradoresGridView.Appearance.Row.Options.UseBackColor = true;
            this.ClienteSuministradoresGridView.Appearance.Row.Options.UseFont = true;
            this.ClienteSuministradoresGridView.Appearance.Row.Options.UseForeColor = true;
            this.ClienteSuministradoresGridView.Appearance.RowSeparator.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.ClienteSuministradoresGridView.Appearance.RowSeparator.BackColor2 = System.Drawing.Color.White;
            this.ClienteSuministradoresGridView.Appearance.RowSeparator.Options.UseBackColor = true;
            this.ClienteSuministradoresGridView.Appearance.SelectedRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(144)))), ((int)(((byte)(167)))), ((int)(((byte)(62)))));
            this.ClienteSuministradoresGridView.Appearance.SelectedRow.Options.UseBackColor = true;
            this.ClienteSuministradoresGridView.Appearance.TopNewRow.BackColor = System.Drawing.Color.White;
            this.ClienteSuministradoresGridView.Appearance.TopNewRow.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Italic);
            this.ClienteSuministradoresGridView.Appearance.TopNewRow.Options.UseBackColor = true;
            this.ClienteSuministradoresGridView.Appearance.TopNewRow.Options.UseFont = true;
            this.ClienteSuministradoresGridView.Appearance.VertLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.ClienteSuministradoresGridView.Appearance.VertLine.Options.UseBackColor = true;
            this.ClienteSuministradoresGridView.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colCodigo,
            this.colNombre,
            this.colDireccion,
            this.colIdentificacion,
            this.colTipoClienteSuministrador,
            this.colTelefono,
            this.colEstadoRegistro,
            this.colFechaCreado});
            this.ClienteSuministradoresGridView.DetailHeight = 431;
            this.ClienteSuministradoresGridView.GridControl = this.ClienteSuministradoresGridControl;
            this.ClienteSuministradoresGridView.Name = "ClienteSuministradoresGridView";
            this.ClienteSuministradoresGridView.OptionsBehavior.AllowDeleteRows = DevExpress.Utils.DefaultBoolean.False;
            this.ClienteSuministradoresGridView.OptionsCustomization.AllowGroup = false;
            this.ClienteSuministradoresGridView.OptionsCustomization.AllowQuickHideColumns = false;
            this.ClienteSuministradoresGridView.OptionsDetail.EnableMasterViewMode = false;
            this.ClienteSuministradoresGridView.OptionsNavigation.AutoFocusNewRow = true;
            this.ClienteSuministradoresGridView.OptionsNavigation.EnterMoveNextColumn = true;
            this.ClienteSuministradoresGridView.OptionsView.EnableAppearanceEvenRow = true;
            this.ClienteSuministradoresGridView.OptionsView.EnableAppearanceOddRow = true;
            this.ClienteSuministradoresGridView.OptionsView.NewItemRowPosition = DevExpress.XtraGrid.Views.Grid.NewItemRowPosition.Top;
            this.ClienteSuministradoresGridView.OptionsView.RowAutoHeight = true;
            this.ClienteSuministradoresGridView.OptionsView.ShowGroupPanel = false;
            this.ClienteSuministradoresGridView.SortInfo.AddRange(new DevExpress.XtraGrid.Columns.GridColumnSortInfo[] {
            new DevExpress.XtraGrid.Columns.GridColumnSortInfo(this.colFechaCreado, DevExpress.Data.ColumnSortOrder.Descending)});
            this.ClienteSuministradoresGridView.InitNewRow += new DevExpress.XtraGrid.Views.Grid.InitNewRowEventHandler(this.CSgridView_InitNewRow);
            this.ClienteSuministradoresGridView.ValidateRow += new DevExpress.XtraGrid.Views.Base.ValidateRowEventHandler(this.CSgridView_ValidateRow);
            this.ClienteSuministradoresGridView.ValidatingEditor += new DevExpress.XtraEditors.Controls.BaseContainerValidateEditorEventHandler(this.ClienteSuministradoresGridView_ValidatingEditor);
            // 
            // colCodigo
            // 
            this.colCodigo.Caption = "Código";
            this.colCodigo.ColumnEdit = this.repositoryItemTextEdit10;
            this.colCodigo.FieldName = "Codigo";
            this.colCodigo.MinWidth = 27;
            this.colCodigo.Name = "colCodigo";
            this.colCodigo.Visible = true;
            this.colCodigo.VisibleIndex = 0;
            this.colCodigo.Width = 109;
            // 
            // repositoryItemTextEdit10
            // 
            this.repositoryItemTextEdit10.AutoHeight = false;
            this.repositoryItemTextEdit10.MaxLength = 10;
            this.repositoryItemTextEdit10.Name = "repositoryItemTextEdit10";
            // 
            // colNombre
            // 
            this.colNombre.ColumnEdit = this.repositoryItemTextEdit100;
            this.colNombre.FieldName = "Nombre";
            this.colNombre.MinWidth = 27;
            this.colNombre.Name = "colNombre";
            this.colNombre.ToolTip = "Nombre y Apellidos";
            this.colNombre.Visible = true;
            this.colNombre.VisibleIndex = 1;
            this.colNombre.Width = 433;
            // 
            // repositoryItemTextEdit100
            // 
            this.repositoryItemTextEdit100.MaxLength = 100;
            this.repositoryItemTextEdit100.Name = "repositoryItemTextEdit100";
            // 
            // colDireccion
            // 
            this.colDireccion.Caption = "Dirección";
            this.colDireccion.ColumnEdit = this.repositoryItemTextEdit500;
            this.colDireccion.FieldName = "Direccion";
            this.colDireccion.MinWidth = 25;
            this.colDireccion.Name = "colDireccion";
            this.colDireccion.Visible = true;
            this.colDireccion.VisibleIndex = 5;
            this.colDireccion.Width = 433;
            // 
            // repositoryItemTextEdit500
            // 
            this.repositoryItemTextEdit500.AutoHeight = false;
            this.repositoryItemTextEdit500.MaxLength = 500;
            this.repositoryItemTextEdit500.Name = "repositoryItemTextEdit500";
            // 
            // colIdentificacion
            // 
            this.colIdentificacion.Caption = "Identificación";
            this.colIdentificacion.ColumnEdit = this.repositoryItemTextEdit20;
            this.colIdentificacion.FieldName = "Identificacion";
            this.colIdentificacion.MaxWidth = 333;
            this.colIdentificacion.MinWidth = 27;
            this.colIdentificacion.Name = "colIdentificacion";
            this.colIdentificacion.ToolTip = "Identificación del Cliente o Suministrador (CI)";
            this.colIdentificacion.Visible = true;
            this.colIdentificacion.VisibleIndex = 2;
            this.colIdentificacion.Width = 234;
            // 
            // repositoryItemTextEdit20
            // 
            this.repositoryItemTextEdit20.MaxLength = 20;
            this.repositoryItemTextEdit20.Name = "repositoryItemTextEdit20";
            // 
            // colTipoClienteSuministrador
            // 
            this.colTipoClienteSuministrador.Caption = "Tipo";
            this.colTipoClienteSuministrador.ColumnEdit = this.repositoryItemLookUpEdit2;
            this.colTipoClienteSuministrador.FieldName = "Tipo";
            this.colTipoClienteSuministrador.MinWidth = 27;
            this.colTipoClienteSuministrador.Name = "colTipoClienteSuministrador";
            this.colTipoClienteSuministrador.OptionsColumn.AllowSize = false;
            this.colTipoClienteSuministrador.Visible = true;
            this.colTipoClienteSuministrador.VisibleIndex = 3;
            this.colTipoClienteSuministrador.Width = 183;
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
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Value", "Valor", 27, DevExpress.Utils.FormatType.None, "", true, DevExpress.Utils.HorzAlignment.Default, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default)});
            this.repositoryItemLookUpEdit2.DataSource = this.EnumeradoTipoClientesuministradorBindingSource;
            this.repositoryItemLookUpEdit2.DisplayMember = "Value";
            this.repositoryItemLookUpEdit2.DropDownRows = 3;
            this.repositoryItemLookUpEdit2.Name = "repositoryItemLookUpEdit2";
            this.repositoryItemLookUpEdit2.NullText = "";
            this.repositoryItemLookUpEdit2.PopupSizeable = false;
            this.repositoryItemLookUpEdit2.ShowHeader = false;
            this.repositoryItemLookUpEdit2.ValueMember = "Key";
            // 
            // colTelefono
            // 
            this.colTelefono.Caption = "Teléfono";
            this.colTelefono.ColumnEdit = this.repositoryItemTextEdit15;
            this.colTelefono.FieldName = "Telefono";
            this.colTelefono.MinWidth = 25;
            this.colTelefono.Name = "colTelefono";
            this.colTelefono.Visible = true;
            this.colTelefono.VisibleIndex = 4;
            this.colTelefono.Width = 156;
            // 
            // repositoryItemTextEdit15
            // 
            this.repositoryItemTextEdit15.AutoHeight = false;
            this.repositoryItemTextEdit15.MaxLength = 15;
            this.repositoryItemTextEdit15.Name = "repositoryItemTextEdit15";
            // 
            // colEstadoRegistro
            // 
            this.colEstadoRegistro.Caption = "Estado";
            this.colEstadoRegistro.ColumnEdit = this.repositoryItemLookUpEdit1;
            this.colEstadoRegistro.FieldName = "EstadoRegistro";
            this.colEstadoRegistro.MaxWidth = 200;
            this.colEstadoRegistro.MinWidth = 27;
            this.colEstadoRegistro.Name = "colEstadoRegistro";
            this.colEstadoRegistro.OptionsColumn.AllowSize = false;
            this.colEstadoRegistro.ToolTip = "Estado del Cliente o Suministrador";
            this.colEstadoRegistro.Visible = true;
            this.colEstadoRegistro.VisibleIndex = 6;
            this.colEstadoRegistro.Width = 92;
            // 
            // repositoryItemLookUpEdit1
            // 
            this.repositoryItemLookUpEdit1.AppearanceDropDown.Font = new System.Drawing.Font("Tahoma", 12F);
            this.repositoryItemLookUpEdit1.AppearanceDropDown.Options.UseFont = true;
            this.repositoryItemLookUpEdit1.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup;
            this.repositoryItemLookUpEdit1.BestFitRowCount = 3;
            this.repositoryItemLookUpEdit1.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.repositoryItemLookUpEdit1.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] {
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Value", "Valor", 27, DevExpress.Utils.FormatType.None, "", true, DevExpress.Utils.HorzAlignment.Default, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default)});
            this.repositoryItemLookUpEdit1.DataSource = this.EnumeradoEstadobindingSource;
            this.repositoryItemLookUpEdit1.DisplayMember = "Value";
            this.repositoryItemLookUpEdit1.DropDownRows = 3;
            this.repositoryItemLookUpEdit1.Name = "repositoryItemLookUpEdit1";
            this.repositoryItemLookUpEdit1.NullText = "";
            this.repositoryItemLookUpEdit1.PopupFormMinSize = new System.Drawing.Size(133, 0);
            this.repositoryItemLookUpEdit1.PopupSizeable = false;
            this.repositoryItemLookUpEdit1.ShowHeader = false;
            this.repositoryItemLookUpEdit1.ValueMember = "Key";
            // 
            // colFechaCreado
            // 
            this.colFechaCreado.FieldName = "FechaCreado";
            this.colFechaCreado.MinWidth = 25;
            this.colFechaCreado.Name = "colFechaCreado";
            this.colFechaCreado.Width = 94;
            // 
            // ClienteSuministradores
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1360, 587);
            this.Controls.Add(this.ClienteSuministradoresGridControl);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ClienteSuministradores";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Clientes y/o Suministrdores";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.ClienteSuministradores_FormClosing);
            this.Load += new System.EventHandler(this.ClienteSuministradores_Load);
            ((System.ComponentModel.ISupportInitialize)(this.ClienteSuministradoresBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.EnumeradoEstadobindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ClienteSuministradoresGridControl)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ClienteSuministradoresGridView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemTextEdit10)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemTextEdit100)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemTextEdit500)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemTextEdit20)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemLookUpEdit2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.EnumeradoTipoClientesuministradorBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemTextEdit15)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemLookUpEdit1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.BindingSource ClienteSuministradoresBindingSource;
        private System.Windows.Forms.BindingSource EnumeradoEstadobindingSource;
        private CajaGridControl ClienteSuministradoresGridControl;
        private DevExpress.XtraGrid.Views.Grid.GridView ClienteSuministradoresGridView;
        private DevExpress.XtraGrid.Columns.GridColumn colNombre;
        private DevExpress.XtraEditors.Repository.RepositoryItemTextEdit repositoryItemTextEdit100;
        private DevExpress.XtraGrid.Columns.GridColumn colIdentificacion;
        private DevExpress.XtraEditors.Repository.RepositoryItemTextEdit repositoryItemTextEdit20;
        private DevExpress.XtraGrid.Columns.GridColumn colEstadoRegistro;
        private DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit repositoryItemLookUpEdit1;
        private System.Windows.Forms.BindingSource EnumeradoTipoClientesuministradorBindingSource;
        private DevExpress.XtraGrid.Columns.GridColumn colTipoClienteSuministrador;
        private DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit repositoryItemLookUpEdit2;
        private DevExpress.XtraGrid.Columns.GridColumn colCodigo;
        private DevExpress.XtraEditors.Repository.RepositoryItemTextEdit repositoryItemTextEdit10;
        private DevExpress.XtraGrid.Columns.GridColumn colDireccion;
        private DevExpress.XtraEditors.Repository.RepositoryItemTextEdit repositoryItemTextEdit500;
        private DevExpress.XtraGrid.Columns.GridColumn colTelefono;
        private DevExpress.XtraEditors.Repository.RepositoryItemTextEdit repositoryItemTextEdit15;
        private DevExpress.XtraGrid.Columns.GridColumn colFechaCreado;
    }
}