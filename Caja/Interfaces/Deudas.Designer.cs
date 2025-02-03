namespace Caja.Interfaces
{
    partial class Deudas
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
            this.DeudasGridControl = new Caja.Controles.CajaGridControl();
            this.deudabindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.DeudaGridView = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colNoFactura = new DevExpress.XtraGrid.Columns.GridColumn();
            this.Len50 = new DevExpress.XtraEditors.Repository.RepositoryItemTextEdit();
            this.colFecha = new DevExpress.XtraGrid.Columns.GridColumn();
            this.FechaMovimientoRepositoryItemDateEdit = new DevExpress.XtraEditors.Repository.RepositoryItemDateEdit();
            this.colRecibe = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colTotal = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colPendiente = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colNota = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colMovimientoId = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colFechaCr = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colEstadoRegistro = new DevExpress.XtraGrid.Columns.GridColumn();
            this.TipoMovimientoItemLookUpEdit = new DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit();
            this.EnviaRecibeItemSearchLookUpEdit = new Caja.Controles.RepositoryItemDLSearchLookUpEdit();
            this.RecibegridView = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colEnviaRecibeCodigo = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colEditRecibe = new DevExpress.XtraGrid.Columns.GridColumn();
            this.ProductoItemSearchLookUpEdit = new Caja.Controles.RepositoryItemDLSearchLookUpEdit();
            this.Producto = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colCodigo1 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colNombre1 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colUnidadMedida = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colPrecioCosto2 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colPrecioVenta1 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colAreaInventario = new DevExpress.XtraGrid.Columns.GridColumn();
            this.Decimal13_5RepositoryItemCalcEdit = new DevExpress.XtraEditors.Repository.RepositoryItemCalcEdit();
            this.Decimal15_5RepositoryItemCalcEdit = new DevExpress.XtraEditors.Repository.RepositoryItemCalcEdit();
            this.Decimal10_2RepositoryItemCalcEdit = new DevExpress.XtraEditors.Repository.RepositoryItemCalcEdit();
            this.DetallegridView = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colProducto = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colProductoDestino = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colDescripcion = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colUM = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colPrecioCosto = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colPrecio = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colCantidad = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colCantInvFinal = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colImporteCosto = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colImporteVenta = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colPrecioCostoAnterior = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colAreaRebaja = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colArea = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colAreaSolicitud = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colFechaCreado1 = new DevExpress.XtraGrid.Columns.GridColumn();
            ((System.ComponentModel.ISupportInitialize)(this.DeudasGridControl)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.deudabindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.DeudaGridView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Len50)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.FechaMovimientoRepositoryItemDateEdit)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.FechaMovimientoRepositoryItemDateEdit.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.TipoMovimientoItemLookUpEdit)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.EnviaRecibeItemSearchLookUpEdit)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.RecibegridView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ProductoItemSearchLookUpEdit)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Producto)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Decimal13_5RepositoryItemCalcEdit)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Decimal15_5RepositoryItemCalcEdit)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Decimal10_2RepositoryItemCalcEdit)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.DetallegridView)).BeginInit();
            this.SuspendLayout();
            // 
            // DeudasGridControl
            // 
            this.DeudasGridControl.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.DeudasGridControl.Cursor = System.Windows.Forms.Cursors.Default;
            this.DeudasGridControl.DataSource = this.deudabindingSource;
            this.DeudasGridControl.DContext = null;
            this.DeudasGridControl.Location = new System.Drawing.Point(0, -1);
            this.DeudasGridControl.MainView = this.DeudaGridView;
            this.DeudasGridControl.MostrarBotonEliminarEnViews = null;
            this.DeudasGridControl.MostrarBotonImprimirEnViews = "MovGridView";
            this.DeudasGridControl.Name = "DeudasGridControl";
            this.DeudasGridControl.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] {
            this.TipoMovimientoItemLookUpEdit,
            this.EnviaRecibeItemSearchLookUpEdit,
            this.ProductoItemSearchLookUpEdit,
            this.Decimal13_5RepositoryItemCalcEdit,
            this.Decimal15_5RepositoryItemCalcEdit,
            this.Decimal10_2RepositoryItemCalcEdit,
            this.Len50,
            this.FechaMovimientoRepositoryItemDateEdit});
            this.DeudasGridControl.ShowOnlyPredefinedDetails = true;
            this.DeudasGridControl.Size = new System.Drawing.Size(1131, 183);
            this.DeudasGridControl.TabIndex = 4;
            this.DeudasGridControl.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.DeudaGridView,
            this.DetallegridView});
            // 
            // deudabindingSource
            // 
            this.deudabindingSource.DataSource = typeof(CajaComun.Datos.MovimientoDetalle);
            this.deudabindingSource.Filter = "";
            // 
            // DeudaGridView
            // 
            this.DeudaGridView.Appearance.ColumnFilterButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(200)))), ((int)(((byte)(169)))));
            this.DeudaGridView.Appearance.ColumnFilterButton.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(182)))), ((int)(((byte)(220)))), ((int)(((byte)(189)))));
            this.DeudaGridView.Appearance.ColumnFilterButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(200)))), ((int)(((byte)(169)))));
            this.DeudaGridView.Appearance.ColumnFilterButton.ForeColor = System.Drawing.Color.Gray;
            this.DeudaGridView.Appearance.ColumnFilterButton.Options.UseBackColor = true;
            this.DeudaGridView.Appearance.ColumnFilterButton.Options.UseBorderColor = true;
            this.DeudaGridView.Appearance.ColumnFilterButton.Options.UseForeColor = true;
            this.DeudaGridView.Appearance.ColumnFilterButtonActive.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(182)))), ((int)(((byte)(220)))), ((int)(((byte)(189)))));
            this.DeudaGridView.Appearance.ColumnFilterButtonActive.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(201)))), ((int)(((byte)(228)))), ((int)(((byte)(206)))));
            this.DeudaGridView.Appearance.ColumnFilterButtonActive.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(182)))), ((int)(((byte)(220)))), ((int)(((byte)(189)))));
            this.DeudaGridView.Appearance.ColumnFilterButtonActive.ForeColor = System.Drawing.Color.Blue;
            this.DeudaGridView.Appearance.ColumnFilterButtonActive.Options.UseBackColor = true;
            this.DeudaGridView.Appearance.ColumnFilterButtonActive.Options.UseBorderColor = true;
            this.DeudaGridView.Appearance.ColumnFilterButtonActive.Options.UseForeColor = true;
            this.DeudaGridView.Appearance.Empty.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(182)))), ((int)(((byte)(220)))), ((int)(((byte)(189)))));
            this.DeudaGridView.Appearance.Empty.Options.UseBackColor = true;
            this.DeudaGridView.Appearance.EvenRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(200)))), ((int)(((byte)(169)))));
            this.DeudaGridView.Appearance.EvenRow.BackColor2 = System.Drawing.Color.GhostWhite;
            this.DeudaGridView.Appearance.EvenRow.ForeColor = System.Drawing.Color.Black;
            this.DeudaGridView.Appearance.EvenRow.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.ForwardDiagonal;
            this.DeudaGridView.Appearance.EvenRow.Options.UseBackColor = true;
            this.DeudaGridView.Appearance.EvenRow.Options.UseForeColor = true;
            this.DeudaGridView.Appearance.FilterCloseButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(208)))), ((int)(((byte)(200)))));
            this.DeudaGridView.Appearance.FilterCloseButton.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(93)))), ((int)(((byte)(123)))), ((int)(((byte)(93)))));
            this.DeudaGridView.Appearance.FilterCloseButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(208)))), ((int)(((byte)(200)))));
            this.DeudaGridView.Appearance.FilterCloseButton.ForeColor = System.Drawing.Color.Black;
            this.DeudaGridView.Appearance.FilterCloseButton.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.ForwardDiagonal;
            this.DeudaGridView.Appearance.FilterCloseButton.Options.UseBackColor = true;
            this.DeudaGridView.Appearance.FilterCloseButton.Options.UseBorderColor = true;
            this.DeudaGridView.Appearance.FilterCloseButton.Options.UseForeColor = true;
            this.DeudaGridView.Appearance.FilterPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(3)))), ((int)(((byte)(33)))), ((int)(((byte)(3)))));
            this.DeudaGridView.Appearance.FilterPanel.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(208)))), ((int)(((byte)(200)))));
            this.DeudaGridView.Appearance.FilterPanel.Font = new System.Drawing.Font("Tahoma", 12F);
            this.DeudaGridView.Appearance.FilterPanel.ForeColor = System.Drawing.Color.White;
            this.DeudaGridView.Appearance.FilterPanel.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.ForwardDiagonal;
            this.DeudaGridView.Appearance.FilterPanel.Options.UseBackColor = true;
            this.DeudaGridView.Appearance.FilterPanel.Options.UseFont = true;
            this.DeudaGridView.Appearance.FilterPanel.Options.UseForeColor = true;
            this.DeudaGridView.Appearance.FixedLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(81)))), ((int)(((byte)(30)))));
            this.DeudaGridView.Appearance.FixedLine.Options.UseBackColor = true;
            this.DeudaGridView.Appearance.FocusedRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(89)))), ((int)(((byte)(151)))), ((int)(((byte)(100)))));
            this.DeudaGridView.Appearance.FocusedRow.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(201)))), ((int)(((byte)(150)))));
            this.DeudaGridView.Appearance.FocusedRow.Font = new System.Drawing.Font("Tahoma", 12F);
            this.DeudaGridView.Appearance.FocusedRow.ForeColor = System.Drawing.Color.White;
            this.DeudaGridView.Appearance.FocusedRow.Options.UseBackColor = true;
            this.DeudaGridView.Appearance.FocusedRow.Options.UseFont = true;
            this.DeudaGridView.Appearance.FocusedRow.Options.UseForeColor = true;
            this.DeudaGridView.Appearance.FooterPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(200)))), ((int)(((byte)(169)))));
            this.DeudaGridView.Appearance.FooterPanel.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(200)))), ((int)(((byte)(169)))));
            this.DeudaGridView.Appearance.FooterPanel.Font = new System.Drawing.Font("Tahoma", 12F);
            this.DeudaGridView.Appearance.FooterPanel.ForeColor = System.Drawing.Color.Black;
            this.DeudaGridView.Appearance.FooterPanel.Options.UseBackColor = true;
            this.DeudaGridView.Appearance.FooterPanel.Options.UseBorderColor = true;
            this.DeudaGridView.Appearance.FooterPanel.Options.UseFont = true;
            this.DeudaGridView.Appearance.FooterPanel.Options.UseForeColor = true;
            this.DeudaGridView.Appearance.GroupButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(200)))), ((int)(((byte)(169)))));
            this.DeudaGridView.Appearance.GroupButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(200)))), ((int)(((byte)(169)))));
            this.DeudaGridView.Appearance.GroupButton.ForeColor = System.Drawing.Color.Black;
            this.DeudaGridView.Appearance.GroupButton.Options.UseBackColor = true;
            this.DeudaGridView.Appearance.GroupButton.Options.UseBorderColor = true;
            this.DeudaGridView.Appearance.GroupButton.Options.UseForeColor = true;
            this.DeudaGridView.Appearance.GroupFooter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(172)))), ((int)(((byte)(210)))), ((int)(((byte)(179)))));
            this.DeudaGridView.Appearance.GroupFooter.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(172)))), ((int)(((byte)(210)))), ((int)(((byte)(179)))));
            this.DeudaGridView.Appearance.GroupFooter.Font = new System.Drawing.Font("Tahoma", 12F);
            this.DeudaGridView.Appearance.GroupFooter.ForeColor = System.Drawing.Color.Black;
            this.DeudaGridView.Appearance.GroupFooter.Options.UseBackColor = true;
            this.DeudaGridView.Appearance.GroupFooter.Options.UseBorderColor = true;
            this.DeudaGridView.Appearance.GroupFooter.Options.UseFont = true;
            this.DeudaGridView.Appearance.GroupFooter.Options.UseForeColor = true;
            this.DeudaGridView.Appearance.GroupPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(63)))), ((int)(((byte)(33)))));
            this.DeudaGridView.Appearance.GroupPanel.BackColor2 = System.Drawing.Color.White;
            this.DeudaGridView.Appearance.GroupPanel.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            this.DeudaGridView.Appearance.GroupPanel.ForeColor = System.Drawing.Color.White;
            this.DeudaGridView.Appearance.GroupPanel.Options.UseBackColor = true;
            this.DeudaGridView.Appearance.GroupPanel.Options.UseFont = true;
            this.DeudaGridView.Appearance.GroupPanel.Options.UseForeColor = true;
            this.DeudaGridView.Appearance.GroupRow.BackColor = System.Drawing.Color.LightBlue;
            this.DeudaGridView.Appearance.GroupRow.Font = new System.Drawing.Font("Tahoma", 13F);
            this.DeudaGridView.Appearance.GroupRow.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(227)))), ((int)(((byte)(211)))));
            this.DeudaGridView.Appearance.GroupRow.Options.UseBackColor = true;
            this.DeudaGridView.Appearance.GroupRow.Options.UseFont = true;
            this.DeudaGridView.Appearance.GroupRow.Options.UseForeColor = true;
            this.DeudaGridView.Appearance.HeaderPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(200)))), ((int)(((byte)(169)))));
            this.DeudaGridView.Appearance.HeaderPanel.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(200)))), ((int)(((byte)(169)))));
            this.DeudaGridView.Appearance.HeaderPanel.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold);
            this.DeudaGridView.Appearance.HeaderPanel.ForeColor = System.Drawing.Color.Black;
            this.DeudaGridView.Appearance.HeaderPanel.Options.UseBackColor = true;
            this.DeudaGridView.Appearance.HeaderPanel.Options.UseBorderColor = true;
            this.DeudaGridView.Appearance.HeaderPanel.Options.UseFont = true;
            this.DeudaGridView.Appearance.HeaderPanel.Options.UseForeColor = true;
            this.DeudaGridView.Appearance.HideSelectionRow.BackColor = System.Drawing.Color.Gray;
            this.DeudaGridView.Appearance.HideSelectionRow.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(208)))), ((int)(((byte)(200)))));
            this.DeudaGridView.Appearance.HideSelectionRow.Options.UseBackColor = true;
            this.DeudaGridView.Appearance.HideSelectionRow.Options.UseForeColor = true;
            this.DeudaGridView.Appearance.HorzLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(200)))), ((int)(((byte)(169)))));
            this.DeudaGridView.Appearance.HorzLine.Options.UseBackColor = true;
            this.DeudaGridView.Appearance.OddRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(227)))), ((int)(((byte)(211)))));
            this.DeudaGridView.Appearance.OddRow.BackColor2 = System.Drawing.Color.White;
            this.DeudaGridView.Appearance.OddRow.ForeColor = System.Drawing.Color.Black;
            this.DeudaGridView.Appearance.OddRow.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal;
            this.DeudaGridView.Appearance.OddRow.Options.UseBackColor = true;
            this.DeudaGridView.Appearance.OddRow.Options.UseForeColor = true;
            this.DeudaGridView.Appearance.Preview.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(255)))), ((int)(((byte)(229)))));
            this.DeudaGridView.Appearance.Preview.BackColor2 = System.Drawing.Color.White;
            this.DeudaGridView.Appearance.Preview.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(89)))), ((int)(((byte)(151)))), ((int)(((byte)(100)))));
            this.DeudaGridView.Appearance.Preview.Options.UseBackColor = true;
            this.DeudaGridView.Appearance.Preview.Options.UseForeColor = true;
            this.DeudaGridView.Appearance.Row.BackColor = System.Drawing.Color.White;
            this.DeudaGridView.Appearance.Row.Font = new System.Drawing.Font("Tahoma", 12F);
            this.DeudaGridView.Appearance.Row.ForeColor = System.Drawing.Color.Black;
            this.DeudaGridView.Appearance.Row.Options.UseBackColor = true;
            this.DeudaGridView.Appearance.Row.Options.UseFont = true;
            this.DeudaGridView.Appearance.Row.Options.UseForeColor = true;
            this.DeudaGridView.Appearance.RowSeparator.BackColor = System.Drawing.Color.White;
            this.DeudaGridView.Appearance.RowSeparator.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(182)))), ((int)(((byte)(220)))), ((int)(((byte)(189)))));
            this.DeudaGridView.Appearance.RowSeparator.Options.UseBackColor = true;
            this.DeudaGridView.Appearance.SelectedRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(99)))), ((int)(((byte)(161)))), ((int)(((byte)(110)))));
            this.DeudaGridView.Appearance.SelectedRow.ForeColor = System.Drawing.Color.White;
            this.DeudaGridView.Appearance.SelectedRow.Options.UseBackColor = true;
            this.DeudaGridView.Appearance.SelectedRow.Options.UseForeColor = true;
            this.DeudaGridView.Appearance.TopNewRow.Font = new System.Drawing.Font("Tahoma", 12F);
            this.DeudaGridView.Appearance.TopNewRow.Options.UseFont = true;
            this.DeudaGridView.Appearance.VertLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(200)))), ((int)(((byte)(169)))));
            this.DeudaGridView.Appearance.VertLine.Options.UseBackColor = true;
            this.DeudaGridView.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colNoFactura,
            this.colFecha,
            this.colRecibe,
            this.colTotal,
            this.colPendiente,
            this.colNota,
            this.colMovimientoId,
            this.colFechaCr,
            this.colEstadoRegistro});
            this.DeudaGridView.GridControl = this.DeudasGridControl;
            this.DeudaGridView.Name = "DeudaGridView";
            this.DeudaGridView.NewItemRowText = " ";
            this.DeudaGridView.OptionsBehavior.AllowAddRows = DevExpress.Utils.DefaultBoolean.False;
            this.DeudaGridView.OptionsBehavior.AllowDeleteRows = DevExpress.Utils.DefaultBoolean.False;
            this.DeudaGridView.OptionsCustomization.AllowQuickHideColumns = false;
            this.DeudaGridView.OptionsCustomization.AllowSort = false;
            this.DeudaGridView.OptionsDetail.ShowDetailTabs = false;
            this.DeudaGridView.OptionsMenu.EnableColumnMenu = false;
            this.DeudaGridView.OptionsMenu.EnableFooterMenu = false;
            this.DeudaGridView.OptionsMenu.EnableGroupPanelMenu = false;
            this.DeudaGridView.OptionsNavigation.EnterMoveNextColumn = true;
            this.DeudaGridView.OptionsSelection.CheckBoxSelectorColumnWidth = 45;
            this.DeudaGridView.OptionsSelection.InvertSelection = true;
            this.DeudaGridView.OptionsSelection.MultiSelectMode = DevExpress.XtraGrid.Views.Grid.GridMultiSelectMode.CheckBoxRowSelect;
            this.DeudaGridView.OptionsSelection.ResetSelectionClickOutsideCheckboxSelector = true;
            this.DeudaGridView.OptionsSelection.ShowCheckBoxSelectorInColumnHeader = DevExpress.Utils.DefaultBoolean.True;
            this.DeudaGridView.OptionsSelection.ShowCheckBoxSelectorInGroupRow = DevExpress.Utils.DefaultBoolean.True;
            this.DeudaGridView.OptionsSelection.ShowCheckBoxSelectorInPrintExport = DevExpress.Utils.DefaultBoolean.True;
            this.DeudaGridView.OptionsView.RowAutoHeight = true;
            this.DeudaGridView.OptionsView.ShowButtonMode = DevExpress.XtraGrid.Views.Base.ShowButtonModeEnum.ShowOnlyInEditor;
            this.DeudaGridView.OptionsView.ShowGroupPanel = false;
            this.DeudaGridView.SortInfo.AddRange(new DevExpress.XtraGrid.Columns.GridColumnSortInfo[] {
            new DevExpress.XtraGrid.Columns.GridColumnSortInfo(this.colFechaCr, DevExpress.Data.ColumnSortOrder.Descending)});
            // 
            // colNoFactura
            // 
            this.colNoFactura.Caption = "No. Documento";
            this.colNoFactura.ColumnEdit = this.Len50;
            this.colNoFactura.FieldName = "NoFactura";
            this.colNoFactura.Fixed = DevExpress.XtraGrid.Columns.FixedStyle.Left;
            this.colNoFactura.MinWidth = 200;
            this.colNoFactura.Name = "colNoFactura";
            this.colNoFactura.OptionsColumn.AllowEdit = false;
            this.colNoFactura.OptionsColumn.AllowFocus = false;
            this.colNoFactura.OptionsColumn.AllowMove = false;
            this.colNoFactura.OptionsColumn.FixedWidth = true;
            this.colNoFactura.ToolTip = "Número de Factura";
            this.colNoFactura.Visible = true;
            this.colNoFactura.VisibleIndex = 0;
            this.colNoFactura.Width = 103;
            // 
            // Len50
            // 
            this.Len50.MaxLength = 50;
            this.Len50.Name = "Len50";
            // 
            // colFecha
            // 
            this.colFecha.Caption = "Fecha";
            this.colFecha.ColumnEdit = this.FechaMovimientoRepositoryItemDateEdit;
            this.colFecha.DisplayFormat.FormatString = "d";
            this.colFecha.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.colFecha.FieldName = "FechaMovimiento";
            this.colFecha.Name = "colFecha";
            this.colFecha.ToolTip = "Fecha del Movimiento";
            this.colFecha.Visible = true;
            this.colFecha.VisibleIndex = 2;
            this.colFecha.Width = 80;
            // 
            // FechaMovimientoRepositoryItemDateEdit
            // 
            this.FechaMovimientoRepositoryItemDateEdit.AutoHeight = false;
            this.FechaMovimientoRepositoryItemDateEdit.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.FechaMovimientoRepositoryItemDateEdit.CalendarTimeProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.FechaMovimientoRepositoryItemDateEdit.Name = "FechaMovimientoRepositoryItemDateEdit";
            // 
            // colRecibe
            // 
            this.colRecibe.Caption = "Cliente";
            this.colRecibe.FieldName = "Nombre";
            this.colRecibe.Fixed = DevExpress.XtraGrid.Columns.FixedStyle.Left;
            this.colRecibe.MinWidth = 60;
            this.colRecibe.Name = "colRecibe";
            this.colRecibe.ToolTip = "Entidad de la deuda";
            this.colRecibe.Visible = true;
            this.colRecibe.VisibleIndex = 1;
            this.colRecibe.Width = 300;
            // 
            // colTotal
            // 
            this.colTotal.AppearanceHeader.Options.UseTextOptions = true;
            this.colTotal.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colTotal.Caption = "Importe";
            this.colTotal.DisplayFormat.FormatString = "c2";
            this.colTotal.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colTotal.FieldName = "Importe";
            this.colTotal.MinWidth = 31;
            this.colTotal.Name = "colTotal";
            this.colTotal.OptionsColumn.AllowEdit = false;
            this.colTotal.OptionsColumn.AllowMove = false;
            this.colTotal.OptionsColumn.ReadOnly = true;
            this.colTotal.OptionsColumn.TabStop = false;
            this.colTotal.UnboundDataType = typeof(decimal);
            this.colTotal.Visible = true;
            this.colTotal.VisibleIndex = 3;
            this.colTotal.Width = 150;
            // 
            // colPendiente
            // 
            this.colPendiente.AppearanceHeader.Options.UseTextOptions = true;
            this.colPendiente.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colPendiente.Caption = "Pediente";
            this.colPendiente.FieldName = "Cantidad";
            this.colPendiente.Name = "colPendiente";
            this.colPendiente.Visible = true;
            this.colPendiente.VisibleIndex = 4;
            this.colPendiente.Width = 150;
            // 
            // colNota
            // 
            this.colNota.Caption = "Nota";
            this.colNota.FieldName = "Notas";
            this.colNota.MinWidth = 150;
            this.colNota.Name = "colNota";
            this.colNota.ToolTip = "Nota del Movimiento";
            this.colNota.Visible = true;
            this.colNota.VisibleIndex = 5;
            this.colNota.Width = 354;
            // 
            // colMovimientoId
            // 
            this.colMovimientoId.Caption = "MovimientoId";
            this.colMovimientoId.FieldName = "MovimientoId";
            this.colMovimientoId.Name = "colMovimientoId";
            // 
            // colFechaCr
            // 
            this.colFechaCr.FieldName = "FechaCreado";
            this.colFechaCr.Name = "colFechaCr";
            // 
            // colEstadoRegistro
            // 
            this.colEstadoRegistro.Caption = "Estado";
            this.colEstadoRegistro.FieldName = "EstadoRegistro";
            this.colEstadoRegistro.Name = "colEstadoRegistro";
            // 
            // TipoMovimientoItemLookUpEdit
            // 
            this.TipoMovimientoItemLookUpEdit.AppearanceDropDown.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TipoMovimientoItemLookUpEdit.AppearanceDropDown.Options.UseFont = true;
            this.TipoMovimientoItemLookUpEdit.AppearanceDropDown.Options.UseTextOptions = true;
            this.TipoMovimientoItemLookUpEdit.AppearanceDropDown.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near;
            this.TipoMovimientoItemLookUpEdit.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup;
            this.TipoMovimientoItemLookUpEdit.BestFitRowCount = 6;
            this.TipoMovimientoItemLookUpEdit.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.TipoMovimientoItemLookUpEdit.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] {
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Nombre", "Tipo de Movimiento")});
            this.TipoMovimientoItemLookUpEdit.DisplayMember = "Nombre";
            this.TipoMovimientoItemLookUpEdit.Name = "TipoMovimientoItemLookUpEdit";
            this.TipoMovimientoItemLookUpEdit.NullText = "";
            this.TipoMovimientoItemLookUpEdit.ShowFooter = false;
            this.TipoMovimientoItemLookUpEdit.ShowHeader = false;
            this.TipoMovimientoItemLookUpEdit.ShowLines = false;
            this.TipoMovimientoItemLookUpEdit.ValueMember = "TipoMovimientoId";
            // 
            // EnviaRecibeItemSearchLookUpEdit
            // 
            this.EnviaRecibeItemSearchLookUpEdit.AppearanceDropDown.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.EnviaRecibeItemSearchLookUpEdit.AppearanceDropDown.Options.UseFont = true;
            this.EnviaRecibeItemSearchLookUpEdit.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFit;
            this.EnviaRecibeItemSearchLookUpEdit.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.EnviaRecibeItemSearchLookUpEdit.DisplayMember = "Nombre";
            this.EnviaRecibeItemSearchLookUpEdit.Name = "EnviaRecibeItemSearchLookUpEdit";
            this.EnviaRecibeItemSearchLookUpEdit.NullText = "";
            this.EnviaRecibeItemSearchLookUpEdit.PopupView = this.RecibegridView;
            this.EnviaRecibeItemSearchLookUpEdit.ShowFooter = false;
            this.EnviaRecibeItemSearchLookUpEdit.ValueMember = "Id";
            // 
            // RecibegridView
            // 
            this.RecibegridView.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colEnviaRecibeCodigo,
            this.colEditRecibe});
            this.RecibegridView.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
            this.RecibegridView.Name = "RecibegridView";
            this.RecibegridView.OptionsNavigation.UseTabKey = false;
            this.RecibegridView.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.RecibegridView.OptionsView.AllowHtmlDrawGroups = false;
            this.RecibegridView.OptionsView.RowAutoHeight = true;
            this.RecibegridView.OptionsView.ShowColumnHeaders = false;
            this.RecibegridView.OptionsView.ShowDetailButtons = false;
            this.RecibegridView.OptionsView.ShowGroupExpandCollapseButtons = false;
            this.RecibegridView.OptionsView.ShowGroupPanel = false;
            // 
            // colEnviaRecibeCodigo
            // 
            this.colEnviaRecibeCodigo.FieldName = "Codigo";
            this.colEnviaRecibeCodigo.Name = "colEnviaRecibeCodigo";
            this.colEnviaRecibeCodigo.Visible = true;
            this.colEnviaRecibeCodigo.VisibleIndex = 0;
            // 
            // colEditRecibe
            // 
            this.colEditRecibe.Caption = "Recibe";
            this.colEditRecibe.FieldName = "Nombre";
            this.colEditRecibe.Name = "colEditRecibe";
            this.colEditRecibe.Visible = true;
            this.colEditRecibe.VisibleIndex = 1;
            // 
            // ProductoItemSearchLookUpEdit
            // 
            this.ProductoItemSearchLookUpEdit.AppearanceDropDown.Font = new System.Drawing.Font("Tahoma", 12F);
            this.ProductoItemSearchLookUpEdit.AppearanceDropDown.Options.UseFont = true;
            this.ProductoItemSearchLookUpEdit.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup;
            this.ProductoItemSearchLookUpEdit.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.ProductoItemSearchLookUpEdit.DisplayMember = "Codigo";
            this.ProductoItemSearchLookUpEdit.Name = "ProductoItemSearchLookUpEdit";
            this.ProductoItemSearchLookUpEdit.NullText = "";
            this.ProductoItemSearchLookUpEdit.PopupView = this.Producto;
            this.ProductoItemSearchLookUpEdit.ShowFooter = false;
            this.ProductoItemSearchLookUpEdit.ValueMember = "ProductoId";
            // 
            // Producto
            // 
            this.Producto.Appearance.FilterPanel.Font = new System.Drawing.Font("Tahoma", 12F);
            this.Producto.Appearance.FilterPanel.Options.UseFont = true;
            this.Producto.Appearance.FocusedRow.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Producto.Appearance.FocusedRow.Options.UseFont = true;
            this.Producto.Appearance.FooterPanel.Font = new System.Drawing.Font("Tahoma", 12F);
            this.Producto.Appearance.FooterPanel.Options.UseFont = true;
            this.Producto.Appearance.HeaderPanel.Font = new System.Drawing.Font("Tahoma", 12F);
            this.Producto.Appearance.HeaderPanel.Options.UseFont = true;
            this.Producto.Appearance.Row.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Producto.Appearance.Row.Options.UseFont = true;
            this.Producto.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colCodigo1,
            this.colNombre1,
            this.colUnidadMedida,
            this.colPrecioCosto2,
            this.colPrecioVenta1,
            this.colAreaInventario});
            this.Producto.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
            this.Producto.Name = "Producto";
            this.Producto.OptionsBehavior.AutoUpdateTotalSummary = false;
            this.Producto.OptionsNavigation.UseTabKey = false;
            this.Producto.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.Producto.OptionsSelection.InvertSelection = true;
            this.Producto.OptionsView.ShowGroupPanel = false;
            this.Producto.PreviewFieldName = "Nombre";
            // 
            // colCodigo1
            // 
            this.colCodigo1.FieldName = "Codigo";
            this.colCodigo1.Name = "colCodigo1";
            this.colCodigo1.Visible = true;
            this.colCodigo1.VisibleIndex = 0;
            // 
            // colNombre1
            // 
            this.colNombre1.FieldName = "Nombre";
            this.colNombre1.Name = "colNombre1";
            this.colNombre1.Visible = true;
            this.colNombre1.VisibleIndex = 1;
            // 
            // colUnidadMedida
            // 
            this.colUnidadMedida.AppearanceCell.Options.UseTextOptions = true;
            this.colUnidadMedida.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colUnidadMedida.AppearanceHeader.Options.UseTextOptions = true;
            this.colUnidadMedida.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colUnidadMedida.Caption = "U/M";
            this.colUnidadMedida.FieldName = "UnidadMedida.Abreviatura";
            this.colUnidadMedida.Name = "colUnidadMedida";
            this.colUnidadMedida.Visible = true;
            this.colUnidadMedida.VisibleIndex = 2;
            // 
            // colPrecioCosto2
            // 
            this.colPrecioCosto2.FieldName = "PrecioCosto";
            this.colPrecioCosto2.Name = "colPrecioCosto2";
            this.colPrecioCosto2.Visible = true;
            this.colPrecioCosto2.VisibleIndex = 3;
            // 
            // colPrecioVenta1
            // 
            this.colPrecioVenta1.FieldName = "PrecioVenta";
            this.colPrecioVenta1.Name = "colPrecioVenta1";
            this.colPrecioVenta1.Visible = true;
            this.colPrecioVenta1.VisibleIndex = 4;
            // 
            // colAreaInventario
            // 
            this.colAreaInventario.Caption = "Área";
            this.colAreaInventario.FieldName = "Area.Abreviatura";
            this.colAreaInventario.Name = "colAreaInventario";
            this.colAreaInventario.Visible = true;
            this.colAreaInventario.VisibleIndex = 5;
            // 
            // Decimal13_5RepositoryItemCalcEdit
            // 
            this.Decimal13_5RepositoryItemCalcEdit.AutoHeight = false;
            this.Decimal13_5RepositoryItemCalcEdit.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.Decimal13_5RepositoryItemCalcEdit.Mask.BeepOnError = true;
            this.Decimal13_5RepositoryItemCalcEdit.Mask.EditMask = "\\d{0,8}(\\.\\d{1,5})?";
            this.Decimal13_5RepositoryItemCalcEdit.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.RegEx;
            this.Decimal13_5RepositoryItemCalcEdit.Mask.SaveLiteral = false;
            this.Decimal13_5RepositoryItemCalcEdit.Mask.ShowPlaceHolders = false;
            this.Decimal13_5RepositoryItemCalcEdit.Name = "Decimal13_5RepositoryItemCalcEdit";
            this.Decimal13_5RepositoryItemCalcEdit.Precision = 5;
            this.Decimal13_5RepositoryItemCalcEdit.ShowCloseButton = true;
            // 
            // Decimal15_5RepositoryItemCalcEdit
            // 
            this.Decimal15_5RepositoryItemCalcEdit.AutoHeight = false;
            this.Decimal15_5RepositoryItemCalcEdit.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.Decimal15_5RepositoryItemCalcEdit.Mask.BeepOnError = true;
            this.Decimal15_5RepositoryItemCalcEdit.Mask.EditMask = "\\d{0,10}(\\.\\d{1,5})?";
            this.Decimal15_5RepositoryItemCalcEdit.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.RegEx;
            this.Decimal15_5RepositoryItemCalcEdit.Mask.ShowPlaceHolders = false;
            this.Decimal15_5RepositoryItemCalcEdit.Name = "Decimal15_5RepositoryItemCalcEdit";
            // 
            // Decimal10_2RepositoryItemCalcEdit
            // 
            this.Decimal10_2RepositoryItemCalcEdit.AutoHeight = false;
            this.Decimal10_2RepositoryItemCalcEdit.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.Decimal10_2RepositoryItemCalcEdit.Mask.BeepOnError = true;
            this.Decimal10_2RepositoryItemCalcEdit.Mask.EditMask = "\\d{0,7}(\\.\\d{1,2})?";
            this.Decimal10_2RepositoryItemCalcEdit.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.RegEx;
            this.Decimal10_2RepositoryItemCalcEdit.Mask.ShowPlaceHolders = false;
            this.Decimal10_2RepositoryItemCalcEdit.Name = "Decimal10_2RepositoryItemCalcEdit";
            // 
            // DetallegridView
            // 
            this.DetallegridView.Appearance.FooterPanel.Font = new System.Drawing.Font("Tahoma", 12F);
            this.DetallegridView.Appearance.FooterPanel.Options.UseFont = true;
            this.DetallegridView.Appearance.HeaderPanel.Font = new System.Drawing.Font("Tahoma", 12F);
            this.DetallegridView.Appearance.HeaderPanel.Options.UseFont = true;
            this.DetallegridView.Appearance.Row.Font = new System.Drawing.Font("Tahoma", 12F);
            this.DetallegridView.Appearance.Row.Options.UseFont = true;
            this.DetallegridView.Appearance.TopNewRow.Font = new System.Drawing.Font("Tahoma", 12F);
            this.DetallegridView.Appearance.TopNewRow.Options.UseFont = true;
            this.DetallegridView.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colProducto,
            this.colProductoDestino,
            this.colDescripcion,
            this.colUM,
            this.colPrecioCosto,
            this.colPrecio,
            this.colCantidad,
            this.colCantInvFinal,
            this.colImporteCosto,
            this.colImporteVenta,
            this.colPrecioCostoAnterior,
            this.colAreaRebaja,
            this.colArea,
            this.colAreaSolicitud,
            this.colFechaCreado1});
            this.DetallegridView.GridControl = this.DeudasGridControl;
            this.DetallegridView.Name = "DetallegridView";
            this.DetallegridView.NewItemRowText = "Agregar Producto";
            this.DetallegridView.OptionsBehavior.AllowAddRows = DevExpress.Utils.DefaultBoolean.True;
            this.DetallegridView.OptionsBehavior.AllowDeleteRows = DevExpress.Utils.DefaultBoolean.True;
            this.DetallegridView.OptionsCustomization.AllowGroup = false;
            this.DetallegridView.OptionsNavigation.EnterMoveNextColumn = true;
            this.DetallegridView.OptionsSelection.InvertSelection = true;
            this.DetallegridView.OptionsView.EnableAppearanceEvenRow = true;
            this.DetallegridView.OptionsView.EnableAppearanceOddRow = true;
            this.DetallegridView.OptionsView.NewItemRowPosition = DevExpress.XtraGrid.Views.Grid.NewItemRowPosition.Top;
            this.DetallegridView.OptionsView.ShowButtonMode = DevExpress.XtraGrid.Views.Base.ShowButtonModeEnum.ShowOnlyInEditor;
            this.DetallegridView.OptionsView.ShowFooter = true;
            this.DetallegridView.OptionsView.ShowGroupPanel = false;
            this.DetallegridView.SortInfo.AddRange(new DevExpress.XtraGrid.Columns.GridColumnSortInfo[] {
            new DevExpress.XtraGrid.Columns.GridColumnSortInfo(this.colFechaCreado1, DevExpress.Data.ColumnSortOrder.Descending)});
            // 
            // colProducto
            // 
            this.colProducto.AppearanceHeader.Font = new System.Drawing.Font("Tahoma", 12F);
            this.colProducto.AppearanceHeader.Options.UseFont = true;
            this.colProducto.Caption = "Producto";
            this.colProducto.ColumnEdit = this.ProductoItemSearchLookUpEdit;
            this.colProducto.FieldName = "ProductoId";
            this.colProducto.Name = "colProducto";
            this.colProducto.Visible = true;
            this.colProducto.VisibleIndex = 0;
            // 
            // colProductoDestino
            // 
            this.colProductoDestino.Caption = "ProductoDestino";
            this.colProductoDestino.FieldName = "ProductoDestinoId";
            this.colProductoDestino.Name = "colProductoDestino";
            // 
            // colDescripcion
            // 
            this.colDescripcion.Caption = "Descripción";
            this.colDescripcion.FieldName = "Descripcion";
            this.colDescripcion.Name = "colDescripcion";
            this.colDescripcion.OptionsColumn.AllowEdit = false;
            this.colDescripcion.OptionsColumn.AllowFocus = false;
            this.colDescripcion.OptionsColumn.ReadOnly = true;
            this.colDescripcion.OptionsColumn.TabStop = false;
            this.colDescripcion.UnboundDataType = typeof(string);
            this.colDescripcion.Visible = true;
            this.colDescripcion.VisibleIndex = 1;
            // 
            // colUM
            // 
            this.colUM.AppearanceCell.Options.UseTextOptions = true;
            this.colUM.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colUM.AppearanceHeader.Options.UseTextOptions = true;
            this.colUM.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colUM.Caption = "U/M";
            this.colUM.FieldName = "UM";
            this.colUM.Name = "colUM";
            this.colUM.OptionsColumn.AllowEdit = false;
            this.colUM.OptionsColumn.AllowFocus = false;
            this.colUM.OptionsColumn.ReadOnly = true;
            this.colUM.OptionsColumn.TabStop = false;
            this.colUM.UnboundType = DevExpress.Data.UnboundColumnType.String;
            this.colUM.Visible = true;
            this.colUM.VisibleIndex = 2;
            // 
            // colPrecioCosto
            // 
            this.colPrecioCosto.AppearanceHeader.Font = new System.Drawing.Font("Tahoma", 12F);
            this.colPrecioCosto.AppearanceHeader.Options.UseFont = true;
            this.colPrecioCosto.AppearanceHeader.Options.UseTextOptions = true;
            this.colPrecioCosto.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colPrecioCosto.Caption = "Costo";
            this.colPrecioCosto.ColumnEdit = this.Decimal13_5RepositoryItemCalcEdit;
            this.colPrecioCosto.FieldName = "PrecioCosto";
            this.colPrecioCosto.Name = "colPrecioCosto";
            this.colPrecioCosto.Visible = true;
            this.colPrecioCosto.VisibleIndex = 3;
            // 
            // colPrecio
            // 
            this.colPrecio.AppearanceHeader.Font = new System.Drawing.Font("Tahoma", 12F);
            this.colPrecio.AppearanceHeader.Options.UseFont = true;
            this.colPrecio.AppearanceHeader.Options.UseTextOptions = true;
            this.colPrecio.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colPrecio.Caption = "Precio";
            this.colPrecio.ColumnEdit = this.Decimal10_2RepositoryItemCalcEdit;
            this.colPrecio.DisplayFormat.FormatString = "c2";
            this.colPrecio.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colPrecio.FieldName = "Precio";
            this.colPrecio.Name = "colPrecio";
            this.colPrecio.OptionsColumn.AllowEdit = false;
            this.colPrecio.OptionsColumn.AllowFocus = false;
            this.colPrecio.OptionsColumn.ReadOnly = true;
            this.colPrecio.Visible = true;
            this.colPrecio.VisibleIndex = 4;
            // 
            // colCantidad
            // 
            this.colCantidad.AppearanceHeader.Font = new System.Drawing.Font("Tahoma", 12F);
            this.colCantidad.AppearanceHeader.Options.UseFont = true;
            this.colCantidad.AppearanceHeader.Options.UseTextOptions = true;
            this.colCantidad.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colCantidad.Caption = "Cantidad";
            this.colCantidad.ColumnEdit = this.Decimal15_5RepositoryItemCalcEdit;
            this.colCantidad.DisplayFormat.FormatString = "n5";
            this.colCantidad.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colCantidad.FieldName = "CantidadProducto";
            this.colCantidad.Name = "colCantidad";
            this.colCantidad.ToolTip = "Cantidad del producto a mover";
            this.colCantidad.Visible = true;
            this.colCantidad.VisibleIndex = 5;
            // 
            // colCantInvFinal
            // 
            this.colCantInvFinal.AppearanceHeader.Font = new System.Drawing.Font("Tahoma", 12F);
            this.colCantInvFinal.AppearanceHeader.Options.UseFont = true;
            this.colCantInvFinal.AppearanceHeader.Options.UseTextOptions = true;
            this.colCantInvFinal.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colCantInvFinal.Caption = "Existencia";
            this.colCantInvFinal.DisplayFormat.FormatString = "n5";
            this.colCantInvFinal.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colCantInvFinal.FieldName = "CantidadInventario";
            this.colCantInvFinal.Name = "colCantInvFinal";
            this.colCantInvFinal.OptionsColumn.AllowEdit = false;
            this.colCantInvFinal.OptionsColumn.AllowFocus = false;
            this.colCantInvFinal.UnboundType = DevExpress.Data.UnboundColumnType.Decimal;
            this.colCantInvFinal.Visible = true;
            this.colCantInvFinal.VisibleIndex = 6;
            // 
            // colImporteCosto
            // 
            this.colImporteCosto.AppearanceHeader.Options.UseTextOptions = true;
            this.colImporteCosto.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colImporteCosto.Caption = "Imp Costo";
            this.colImporteCosto.DisplayFormat.FormatString = "c5";
            this.colImporteCosto.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colImporteCosto.FieldName = "colImporteCosto";
            this.colImporteCosto.GroupFormat.FormatString = " {0:c2}";
            this.colImporteCosto.GroupFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colImporteCosto.Name = "colImporteCosto";
            this.colImporteCosto.OptionsColumn.AllowEdit = false;
            this.colImporteCosto.OptionsColumn.AllowFocus = false;
            this.colImporteCosto.OptionsColumn.ReadOnly = true;
            this.colImporteCosto.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "colImporteCosto", "Total: {0:c2}")});
            this.colImporteCosto.ToolTip = "Importe al costo del producto seleccionado";
            this.colImporteCosto.UnboundExpression = "[CantidadProducto] * [PrecioCosto]";
            this.colImporteCosto.UnboundType = DevExpress.Data.UnboundColumnType.Decimal;
            this.colImporteCosto.Visible = true;
            this.colImporteCosto.VisibleIndex = 7;
            // 
            // colImporteVenta
            // 
            this.colImporteVenta.AppearanceHeader.Options.UseTextOptions = true;
            this.colImporteVenta.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colImporteVenta.Caption = "Imp Venta";
            this.colImporteVenta.DisplayFormat.FormatString = "c2";
            this.colImporteVenta.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colImporteVenta.FieldName = "colImporteVenta";
            this.colImporteVenta.Name = "colImporteVenta";
            this.colImporteVenta.OptionsColumn.AllowEdit = false;
            this.colImporteVenta.OptionsColumn.AllowFocus = false;
            this.colImporteVenta.OptionsColumn.ReadOnly = true;
            this.colImporteVenta.Summary.AddRange(new DevExpress.XtraGrid.GridSummaryItem[] {
            new DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Sum, "colImporteVenta", "Total:  {0:c2}")});
            this.colImporteVenta.ToolTip = "Importe a la venta del producto seleccionado";
            this.colImporteVenta.UnboundExpression = "[Precio] * [CantidadProducto]";
            this.colImporteVenta.UnboundType = DevExpress.Data.UnboundColumnType.Decimal;
            this.colImporteVenta.Visible = true;
            this.colImporteVenta.VisibleIndex = 8;
            // 
            // colPrecioCostoAnterior
            // 
            this.colPrecioCostoAnterior.Caption = "Precio Costo Anterior";
            this.colPrecioCostoAnterior.DisplayFormat.FormatString = " {0:c2}";
            this.colPrecioCostoAnterior.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colPrecioCostoAnterior.FieldName = "PrecioCostoAnterior";
            this.colPrecioCostoAnterior.Name = "colPrecioCostoAnterior";
            this.colPrecioCostoAnterior.OptionsColumn.AllowEdit = false;
            this.colPrecioCostoAnterior.OptionsColumn.AllowFocus = false;
            this.colPrecioCostoAnterior.OptionsColumn.ReadOnly = true;
            // 
            // colAreaRebaja
            // 
            this.colAreaRebaja.Caption = "Área";
            this.colAreaRebaja.FieldName = "AreaRebaja";
            this.colAreaRebaja.MinWidth = 25;
            this.colAreaRebaja.Name = "colAreaRebaja";
            this.colAreaRebaja.OptionsColumn.AllowEdit = false;
            this.colAreaRebaja.OptionsColumn.AllowFocus = false;
            this.colAreaRebaja.OptionsColumn.ReadOnly = true;
            this.colAreaRebaja.OptionsColumn.TabStop = false;
            this.colAreaRebaja.UnboundDataType = typeof(string);
            this.colAreaRebaja.Visible = true;
            this.colAreaRebaja.VisibleIndex = 9;
            this.colAreaRebaja.Width = 100;
            // 
            // colArea
            // 
            this.colArea.Caption = "Area";
            this.colArea.FieldName = "AreaId";
            this.colArea.Name = "colArea";
            this.colArea.OptionsColumn.AllowEdit = false;
            this.colArea.OptionsColumn.AllowFocus = false;
            // 
            // colAreaSolicitud
            // 
            this.colAreaSolicitud.Caption = "AreaSolicitud";
            this.colAreaSolicitud.FieldName = "AreaSolicitudId";
            this.colAreaSolicitud.Name = "colAreaSolicitud";
            // 
            // colFechaCreado1
            // 
            this.colFechaCreado1.FieldName = "FechaCreado";
            this.colFechaCreado1.Name = "colFechaCreado1";
            // 
            // Deudas
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1135, 395);
            this.Controls.Add(this.DeudasGridControl);
            this.Name = "Deudas";
            this.Text = "Deudas";
            this.Load += new System.EventHandler(this.Deudas_Load);
            ((System.ComponentModel.ISupportInitialize)(this.DeudasGridControl)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.deudabindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.DeudaGridView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Len50)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.FechaMovimientoRepositoryItemDateEdit.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.FechaMovimientoRepositoryItemDateEdit)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.TipoMovimientoItemLookUpEdit)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.EnviaRecibeItemSearchLookUpEdit)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.RecibegridView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ProductoItemSearchLookUpEdit)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Producto)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Decimal13_5RepositoryItemCalcEdit)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Decimal15_5RepositoryItemCalcEdit)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Decimal10_2RepositoryItemCalcEdit)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.DetallegridView)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Controles.CajaGridControl DeudasGridControl;
        private DevExpress.XtraGrid.Views.Grid.GridView DeudaGridView;
        private DevExpress.XtraGrid.Columns.GridColumn colNoFactura;
        private DevExpress.XtraEditors.Repository.RepositoryItemTextEdit Len50;
        private DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit TipoMovimientoItemLookUpEdit;
        private DevExpress.XtraGrid.Columns.GridColumn colFecha;
        private DevExpress.XtraEditors.Repository.RepositoryItemDateEdit FechaMovimientoRepositoryItemDateEdit;
        private Controles.RepositoryItemDLSearchLookUpEdit EnviaRecibeItemSearchLookUpEdit;
        private DevExpress.XtraGrid.Views.Grid.GridView RecibegridView;
        private DevExpress.XtraGrid.Columns.GridColumn colEnviaRecibeCodigo;
        private DevExpress.XtraGrid.Columns.GridColumn colEditRecibe;
        private DevExpress.XtraGrid.Columns.GridColumn colRecibe;
        private DevExpress.XtraGrid.Columns.GridColumn colNota;
        private DevExpress.XtraGrid.Columns.GridColumn colPendiente;
        private DevExpress.XtraGrid.Columns.GridColumn colMovimientoId;
        private DevExpress.XtraGrid.Columns.GridColumn colFechaCr;
        private DevExpress.XtraGrid.Columns.GridColumn colEstadoRegistro;
        private DevExpress.XtraGrid.Columns.GridColumn colTotal;
        private Controles.RepositoryItemDLSearchLookUpEdit ProductoItemSearchLookUpEdit;
        private DevExpress.XtraGrid.Views.Grid.GridView Producto;
        private DevExpress.XtraGrid.Columns.GridColumn colCodigo1;
        private DevExpress.XtraGrid.Columns.GridColumn colNombre1;
        private DevExpress.XtraGrid.Columns.GridColumn colUnidadMedida;
        private DevExpress.XtraGrid.Columns.GridColumn colPrecioCosto2;
        private DevExpress.XtraGrid.Columns.GridColumn colPrecioVenta1;
        private DevExpress.XtraGrid.Columns.GridColumn colAreaInventario;
        private DevExpress.XtraEditors.Repository.RepositoryItemCalcEdit Decimal13_5RepositoryItemCalcEdit;
        private DevExpress.XtraEditors.Repository.RepositoryItemCalcEdit Decimal15_5RepositoryItemCalcEdit;
        private DevExpress.XtraEditors.Repository.RepositoryItemCalcEdit Decimal10_2RepositoryItemCalcEdit;
        private DevExpress.XtraGrid.Views.Grid.GridView DetallegridView;
        private DevExpress.XtraGrid.Columns.GridColumn colProducto;
        private DevExpress.XtraGrid.Columns.GridColumn colProductoDestino;
        private DevExpress.XtraGrid.Columns.GridColumn colDescripcion;
        private DevExpress.XtraGrid.Columns.GridColumn colUM;
        private DevExpress.XtraGrid.Columns.GridColumn colPrecioCosto;
        private DevExpress.XtraGrid.Columns.GridColumn colPrecio;
        private DevExpress.XtraGrid.Columns.GridColumn colCantidad;
        private DevExpress.XtraGrid.Columns.GridColumn colCantInvFinal;
        private DevExpress.XtraGrid.Columns.GridColumn colImporteCosto;
        private DevExpress.XtraGrid.Columns.GridColumn colImporteVenta;
        private DevExpress.XtraGrid.Columns.GridColumn colPrecioCostoAnterior;
        private DevExpress.XtraGrid.Columns.GridColumn colAreaRebaja;
        private DevExpress.XtraGrid.Columns.GridColumn colArea;
        private DevExpress.XtraGrid.Columns.GridColumn colAreaSolicitud;
        private DevExpress.XtraGrid.Columns.GridColumn colFechaCreado1;
        private System.Windows.Forms.BindingSource deudabindingSource;
    }
}