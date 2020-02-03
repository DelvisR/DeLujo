using CajaComun.Datos;

namespace Caja.Interfaces
{
    partial class rptPedidoMateriaPrima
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
            this.movimientoBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.gridBand15 = new DevExpress.XtraGrid.Views.BandedGrid.GridBand();
            this.cajaGridControl1 = new Caja.Controles.CajaGridControl();
            this.PedidogridView = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colCaja = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colArea = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colCodigo = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colDescripcion = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colUm = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colCantidadProducto = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colPrecioCosto = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colPrecio = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colImCosto = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colImpVenta = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colPorciento = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colCantidadPedido = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colImpCostoPedido = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colImpVentaPedido = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colProductoId = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colAreaId = new DevExpress.XtraGrid.Columns.GridColumn();
            this.PorcientoCalcEdit = new DevExpress.XtraEditors.Repository.RepositoryItemCalcEdit();
            this.radPanel1 = new Telerik.WinControls.UI.RadPanel();
            this.CerrarTurnoButton = new Telerik.WinControls.UI.RadButton();
            this.FiltrarButton = new Telerik.WinControls.UI.RadButton();
            this.radButton1 = new Telerik.WinControls.UI.RadButton();
            this.radLabel4 = new Telerik.WinControls.UI.RadLabel();
            this.FHastaradDateTimePicker = new Telerik.WinControls.UI.RadDateTimePicker();
            this.radLabel5 = new Telerik.WinControls.UI.RadLabel();
            this.FDesderadDateTimePicker = new Telerik.WinControls.UI.RadDateTimePicker();
            ((System.ComponentModel.ISupportInitialize)(this.movimientoBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cajaGridControl1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PedidogridView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PorcientoCalcEdit)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radPanel1)).BeginInit();
            this.radPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.CerrarTurnoButton)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.FiltrarButton)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radButton1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.FHastaradDateTimePicker)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.FDesderadDateTimePicker)).BeginInit();
            this.SuspendLayout();
            // 
            // movimientoBindingSource
            // 
            this.movimientoBindingSource.DataSource = typeof(CajaComun.Datos.PedidoDeMateriasPrimas);
            // 
            // gridBand15
            // 
            this.gridBand15.Caption = "gridBand15";
            this.gridBand15.Name = "gridBand15";
            this.gridBand15.VisibleIndex = -1;
            this.gridBand15.Width = 1725;
            // 
            // cajaGridControl1
            // 
            this.cajaGridControl1.DataSource = this.movimientoBindingSource;
            this.cajaGridControl1.DContext = null;
            this.cajaGridControl1.Location = new System.Drawing.Point(0, 39);
            this.cajaGridControl1.MainView = this.PedidogridView;
            this.cajaGridControl1.MostrarBotonEliminarEnViews = null;
            this.cajaGridControl1.MostrarBotonImprimirEnViews = null;
            this.cajaGridControl1.Name = "cajaGridControl1";
            this.cajaGridControl1.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] {
            this.PorcientoCalcEdit});
            this.cajaGridControl1.Size = new System.Drawing.Size(1197, 445);
            this.cajaGridControl1.TabIndex = 0;
            this.cajaGridControl1.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.PedidogridView});
            // 
            // PedidogridView
            // 
            this.PedidogridView.Appearance.ColumnFilterButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.PedidogridView.Appearance.ColumnFilterButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.PedidogridView.Appearance.ColumnFilterButton.ForeColor = System.Drawing.Color.Black;
            this.PedidogridView.Appearance.ColumnFilterButton.Options.UseBackColor = true;
            this.PedidogridView.Appearance.ColumnFilterButton.Options.UseBorderColor = true;
            this.PedidogridView.Appearance.ColumnFilterButton.Options.UseForeColor = true;
            this.PedidogridView.Appearance.ColumnFilterButtonActive.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(240)))), ((int)(((byte)(163)))));
            this.PedidogridView.Appearance.ColumnFilterButtonActive.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(240)))), ((int)(((byte)(163)))));
            this.PedidogridView.Appearance.ColumnFilterButtonActive.ForeColor = System.Drawing.Color.Black;
            this.PedidogridView.Appearance.ColumnFilterButtonActive.Options.UseBackColor = true;
            this.PedidogridView.Appearance.ColumnFilterButtonActive.Options.UseBorderColor = true;
            this.PedidogridView.Appearance.ColumnFilterButtonActive.Options.UseForeColor = true;
            this.PedidogridView.Appearance.Empty.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.PedidogridView.Appearance.Empty.BackColor2 = System.Drawing.Color.White;
            this.PedidogridView.Appearance.Empty.Options.UseBackColor = true;
            this.PedidogridView.Appearance.EvenRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(173)))));
            this.PedidogridView.Appearance.EvenRow.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(173)))));
            this.PedidogridView.Appearance.EvenRow.ForeColor = System.Drawing.Color.Black;
            this.PedidogridView.Appearance.EvenRow.Options.UseBackColor = true;
            this.PedidogridView.Appearance.EvenRow.Options.UseBorderColor = true;
            this.PedidogridView.Appearance.EvenRow.Options.UseForeColor = true;
            this.PedidogridView.Appearance.FilterCloseButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.PedidogridView.Appearance.FilterCloseButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.PedidogridView.Appearance.FilterCloseButton.ForeColor = System.Drawing.Color.Black;
            this.PedidogridView.Appearance.FilterCloseButton.Options.UseBackColor = true;
            this.PedidogridView.Appearance.FilterCloseButton.Options.UseBorderColor = true;
            this.PedidogridView.Appearance.FilterCloseButton.Options.UseForeColor = true;
            this.PedidogridView.Appearance.FilterPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.PedidogridView.Appearance.FilterPanel.BackColor2 = System.Drawing.Color.White;
            this.PedidogridView.Appearance.FilterPanel.ForeColor = System.Drawing.Color.Black;
            this.PedidogridView.Appearance.FilterPanel.Options.UseBackColor = true;
            this.PedidogridView.Appearance.FilterPanel.Options.UseForeColor = true;
            this.PedidogridView.Appearance.FixedLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(159)))), ((int)(((byte)(69)))));
            this.PedidogridView.Appearance.FixedLine.Options.UseBackColor = true;
            this.PedidogridView.Appearance.FocusedCell.BackColor = System.Drawing.Color.White;
            this.PedidogridView.Appearance.FocusedCell.ForeColor = System.Drawing.Color.Black;
            this.PedidogridView.Appearance.FocusedCell.Options.UseBackColor = true;
            this.PedidogridView.Appearance.FocusedCell.Options.UseForeColor = true;
            this.PedidogridView.Appearance.FocusedRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(129)))), ((int)(((byte)(152)))), ((int)(((byte)(49)))));
            this.PedidogridView.Appearance.FocusedRow.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(144)))), ((int)(((byte)(167)))), ((int)(((byte)(62)))));
            this.PedidogridView.Appearance.FocusedRow.Font = new System.Drawing.Font("Tahoma", 10F);
            this.PedidogridView.Appearance.FocusedRow.ForeColor = System.Drawing.Color.White;
            this.PedidogridView.Appearance.FocusedRow.Options.UseBackColor = true;
            this.PedidogridView.Appearance.FocusedRow.Options.UseBorderColor = true;
            this.PedidogridView.Appearance.FocusedRow.Options.UseFont = true;
            this.PedidogridView.Appearance.FocusedRow.Options.UseForeColor = true;
            this.PedidogridView.Appearance.FooterPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.PedidogridView.Appearance.FooterPanel.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.PedidogridView.Appearance.FooterPanel.ForeColor = System.Drawing.Color.Black;
            this.PedidogridView.Appearance.FooterPanel.Options.UseBackColor = true;
            this.PedidogridView.Appearance.FooterPanel.Options.UseBorderColor = true;
            this.PedidogridView.Appearance.FooterPanel.Options.UseForeColor = true;
            this.PedidogridView.Appearance.GroupButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.PedidogridView.Appearance.GroupButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.PedidogridView.Appearance.GroupButton.ForeColor = System.Drawing.Color.Black;
            this.PedidogridView.Appearance.GroupButton.Options.UseBackColor = true;
            this.PedidogridView.Appearance.GroupButton.Options.UseBorderColor = true;
            this.PedidogridView.Appearance.GroupButton.Options.UseForeColor = true;
            this.PedidogridView.Appearance.GroupFooter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.PedidogridView.Appearance.GroupFooter.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.PedidogridView.Appearance.GroupFooter.ForeColor = System.Drawing.Color.Black;
            this.PedidogridView.Appearance.GroupFooter.Options.UseBackColor = true;
            this.PedidogridView.Appearance.GroupFooter.Options.UseBorderColor = true;
            this.PedidogridView.Appearance.GroupFooter.Options.UseForeColor = true;
            this.PedidogridView.Appearance.GroupPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.PedidogridView.Appearance.GroupPanel.BackColor2 = System.Drawing.Color.White;
            this.PedidogridView.Appearance.GroupPanel.ForeColor = System.Drawing.Color.Black;
            this.PedidogridView.Appearance.GroupPanel.Options.UseBackColor = true;
            this.PedidogridView.Appearance.GroupPanel.Options.UseForeColor = true;
            this.PedidogridView.Appearance.GroupRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.PedidogridView.Appearance.GroupRow.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.PedidogridView.Appearance.GroupRow.ForeColor = System.Drawing.Color.Black;
            this.PedidogridView.Appearance.GroupRow.Options.UseBackColor = true;
            this.PedidogridView.Appearance.GroupRow.Options.UseBorderColor = true;
            this.PedidogridView.Appearance.GroupRow.Options.UseForeColor = true;
            this.PedidogridView.Appearance.HeaderPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(214)))), ((int)(((byte)(115)))));
            this.PedidogridView.Appearance.HeaderPanel.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(214)))), ((int)(((byte)(115)))));
            this.PedidogridView.Appearance.HeaderPanel.ForeColor = System.Drawing.Color.Black;
            this.PedidogridView.Appearance.HeaderPanel.Options.UseBackColor = true;
            this.PedidogridView.Appearance.HeaderPanel.Options.UseBorderColor = true;
            this.PedidogridView.Appearance.HeaderPanel.Options.UseForeColor = true;
            this.PedidogridView.Appearance.HideSelectionRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(176)))), ((int)(((byte)(84)))));
            this.PedidogridView.Appearance.HideSelectionRow.ForeColor = System.Drawing.Color.White;
            this.PedidogridView.Appearance.HideSelectionRow.Options.UseBackColor = true;
            this.PedidogridView.Appearance.HideSelectionRow.Options.UseForeColor = true;
            this.PedidogridView.Appearance.HorzLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.PedidogridView.Appearance.HorzLine.Options.UseBackColor = true;
            this.PedidogridView.Appearance.OddRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(240)))), ((int)(((byte)(163)))));
            this.PedidogridView.Appearance.OddRow.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(240)))), ((int)(((byte)(163)))));
            this.PedidogridView.Appearance.OddRow.ForeColor = System.Drawing.Color.Black;
            this.PedidogridView.Appearance.OddRow.Options.UseBackColor = true;
            this.PedidogridView.Appearance.OddRow.Options.UseBorderColor = true;
            this.PedidogridView.Appearance.OddRow.Options.UseForeColor = true;
            this.PedidogridView.Appearance.Preview.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(255)))), ((int)(((byte)(220)))));
            this.PedidogridView.Appearance.Preview.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(255)))), ((int)(((byte)(220)))));
            this.PedidogridView.Appearance.Preview.Font = new System.Drawing.Font("Verdana", 7.5F);
            this.PedidogridView.Appearance.Preview.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(157)))), ((int)(((byte)(177)))), ((int)(((byte)(90)))));
            this.PedidogridView.Appearance.Preview.Options.UseBackColor = true;
            this.PedidogridView.Appearance.Preview.Options.UseBorderColor = true;
            this.PedidogridView.Appearance.Preview.Options.UseFont = true;
            this.PedidogridView.Appearance.Preview.Options.UseForeColor = true;
            this.PedidogridView.Appearance.Row.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(173)))));
            this.PedidogridView.Appearance.Row.Font = new System.Drawing.Font("Tahoma", 10F);
            this.PedidogridView.Appearance.Row.ForeColor = System.Drawing.Color.Black;
            this.PedidogridView.Appearance.Row.Options.UseBackColor = true;
            this.PedidogridView.Appearance.Row.Options.UseFont = true;
            this.PedidogridView.Appearance.Row.Options.UseForeColor = true;
            this.PedidogridView.Appearance.RowSeparator.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.PedidogridView.Appearance.RowSeparator.BackColor2 = System.Drawing.Color.White;
            this.PedidogridView.Appearance.RowSeparator.Options.UseBackColor = true;
            this.PedidogridView.Appearance.SelectedRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(144)))), ((int)(((byte)(167)))), ((int)(((byte)(62)))));
            this.PedidogridView.Appearance.SelectedRow.Options.UseBackColor = true;
            this.PedidogridView.Appearance.TopNewRow.BackColor = System.Drawing.Color.White;
            this.PedidogridView.Appearance.TopNewRow.Options.UseBackColor = true;
            this.PedidogridView.Appearance.VertLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.PedidogridView.Appearance.VertLine.Options.UseBackColor = true;
            this.PedidogridView.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colCaja,
            this.colArea,
            this.colCodigo,
            this.colDescripcion,
            this.colUm,
            this.colCantidadProducto,
            this.colPrecioCosto,
            this.colPrecio,
            this.colImCosto,
            this.colImpVenta,
            this.colPorciento,
            this.colCantidadPedido,
            this.colImpCostoPedido,
            this.colImpVentaPedido,
            this.colProductoId,
            this.colAreaId});
            this.PedidogridView.GridControl = this.cajaGridControl1;
            this.PedidogridView.Name = "PedidogridView";
            this.PedidogridView.OptionsBehavior.AllowAddRows = DevExpress.Utils.DefaultBoolean.False;
            this.PedidogridView.OptionsBehavior.AllowDeleteRows = DevExpress.Utils.DefaultBoolean.False;
            this.PedidogridView.OptionsBehavior.KeepFocusedRowOnUpdate = false;
            this.PedidogridView.OptionsBehavior.SummariesIgnoreNullValues = true;
            this.PedidogridView.OptionsDetail.SmartDetailExpandButtonMode = DevExpress.XtraGrid.Views.Grid.DetailExpandButtonMode.AlwaysEnabled;
            this.PedidogridView.OptionsView.AllowCellMerge = true;
            this.PedidogridView.OptionsView.EnableAppearanceEvenRow = true;
            this.PedidogridView.OptionsView.EnableAppearanceOddRow = true;
            // 
            // colCaja
            // 
            this.colCaja.Caption = "Caja";
            this.colCaja.FieldName = "caja";
            this.colCaja.Name = "colCaja";
            this.colCaja.OptionsColumn.AllowEdit = false;
            this.colCaja.OptionsColumn.AllowFocus = false;
            this.colCaja.OptionsColumn.AllowMerge = DevExpress.Utils.DefaultBoolean.True;
            this.colCaja.Visible = true;
            this.colCaja.VisibleIndex = 0;
            // 
            // colArea
            // 
            this.colArea.Caption = "Área";
            this.colArea.FieldName = "area";
            this.colArea.Name = "colArea";
            this.colArea.OptionsColumn.AllowEdit = false;
            this.colArea.OptionsColumn.AllowFocus = false;
            this.colArea.OptionsColumn.AllowMerge = DevExpress.Utils.DefaultBoolean.True;
            this.colArea.Visible = true;
            this.colArea.VisibleIndex = 1;
            // 
            // colCodigo
            // 
            this.colCodigo.Caption = "Código";
            this.colCodigo.FieldName = "codigo";
            this.colCodigo.Name = "colCodigo";
            this.colCodigo.OptionsColumn.AllowEdit = false;
            this.colCodigo.OptionsColumn.AllowFocus = false;
            this.colCodigo.OptionsColumn.AllowMerge = DevExpress.Utils.DefaultBoolean.False;
            this.colCodigo.Visible = true;
            this.colCodigo.VisibleIndex = 2;
            // 
            // colDescripcion
            // 
            this.colDescripcion.Caption = "Descripción";
            this.colDescripcion.FieldName = "descripcion";
            this.colDescripcion.Name = "colDescripcion";
            this.colDescripcion.OptionsColumn.AllowEdit = false;
            this.colDescripcion.OptionsColumn.AllowFocus = false;
            this.colDescripcion.OptionsColumn.AllowMerge = DevExpress.Utils.DefaultBoolean.False;
            this.colDescripcion.Visible = true;
            this.colDescripcion.VisibleIndex = 3;
            // 
            // colUm
            // 
            this.colUm.Caption = "U/M";
            this.colUm.FieldName = "um";
            this.colUm.Name = "colUm";
            this.colUm.OptionsColumn.AllowEdit = false;
            this.colUm.OptionsColumn.AllowFocus = false;
            this.colUm.OptionsColumn.AllowMerge = DevExpress.Utils.DefaultBoolean.False;
            this.colUm.Visible = true;
            this.colUm.VisibleIndex = 4;
            // 
            // colCantidadProducto
            // 
            this.colCantidadProducto.Caption = "Cantidad";
            this.colCantidadProducto.DisplayFormat.FormatString = "n2";
            this.colCantidadProducto.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colCantidadProducto.FieldName = "CantidadProducto";
            this.colCantidadProducto.Name = "colCantidadProducto";
            this.colCantidadProducto.OptionsColumn.AllowEdit = false;
            this.colCantidadProducto.OptionsColumn.AllowFocus = false;
            this.colCantidadProducto.OptionsColumn.AllowMerge = DevExpress.Utils.DefaultBoolean.False;
            this.colCantidadProducto.UnboundType = DevExpress.Data.UnboundColumnType.Decimal;
            this.colCantidadProducto.Visible = true;
            this.colCantidadProducto.VisibleIndex = 5;
            // 
            // colPrecioCosto
            // 
            this.colPrecioCosto.Caption = "Pre Costo";
            this.colPrecioCosto.DisplayFormat.FormatString = "n2";
            this.colPrecioCosto.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colPrecioCosto.FieldName = "PrecioCosto";
            this.colPrecioCosto.Name = "colPrecioCosto";
            this.colPrecioCosto.OptionsColumn.AllowEdit = false;
            this.colPrecioCosto.OptionsColumn.AllowFocus = false;
            this.colPrecioCosto.OptionsColumn.AllowMerge = DevExpress.Utils.DefaultBoolean.False;
            this.colPrecioCosto.UnboundType = DevExpress.Data.UnboundColumnType.Decimal;
            this.colPrecioCosto.Visible = true;
            this.colPrecioCosto.VisibleIndex = 6;
            // 
            // colPrecio
            // 
            this.colPrecio.Caption = "Pre Venta";
            this.colPrecio.DisplayFormat.FormatString = "n2";
            this.colPrecio.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colPrecio.FieldName = "Precio";
            this.colPrecio.Name = "colPrecio";
            this.colPrecio.OptionsColumn.AllowEdit = false;
            this.colPrecio.OptionsColumn.AllowFocus = false;
            this.colPrecio.OptionsColumn.AllowMerge = DevExpress.Utils.DefaultBoolean.False;
            this.colPrecio.UnboundType = DevExpress.Data.UnboundColumnType.Decimal;
            this.colPrecio.Visible = true;
            this.colPrecio.VisibleIndex = 7;
            // 
            // colImCosto
            // 
            this.colImCosto.Caption = "Imp Costo";
            this.colImCosto.DisplayFormat.FormatString = "n2";
            this.colImCosto.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colImCosto.FieldName = "colImCosto";
            this.colImCosto.Name = "colImCosto";
            this.colImCosto.OptionsColumn.AllowEdit = false;
            this.colImCosto.OptionsColumn.AllowFocus = false;
            this.colImCosto.OptionsColumn.AllowMerge = DevExpress.Utils.DefaultBoolean.False;
            this.colImCosto.UnboundExpression = "[CantidadProducto] * [PrecioCosto]";
            this.colImCosto.UnboundType = DevExpress.Data.UnboundColumnType.Decimal;
            this.colImCosto.Visible = true;
            this.colImCosto.VisibleIndex = 8;
            // 
            // colImpVenta
            // 
            this.colImpVenta.Caption = "Imp Venta";
            this.colImpVenta.DisplayFormat.FormatString = "n2";
            this.colImpVenta.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colImpVenta.FieldName = "colImpVenta";
            this.colImpVenta.Name = "colImpVenta";
            this.colImpVenta.OptionsColumn.AllowEdit = false;
            this.colImpVenta.OptionsColumn.AllowFocus = false;
            this.colImpVenta.OptionsColumn.AllowMerge = DevExpress.Utils.DefaultBoolean.False;
            this.colImpVenta.UnboundExpression = "[CantidadProducto] * [Precio]";
            this.colImpVenta.UnboundType = DevExpress.Data.UnboundColumnType.Decimal;
            this.colImpVenta.Visible = true;
            this.colImpVenta.VisibleIndex = 9;
            // 
            // colPorciento
            // 
            this.colPorciento.Caption = "Porciento";
            this.colPorciento.DisplayFormat.FormatString = "n2";
            this.colPorciento.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colPorciento.FieldName = "Porciento";
            this.colPorciento.Name = "colPorciento";
            this.colPorciento.OptionsColumn.AllowMerge = DevExpress.Utils.DefaultBoolean.False;
            this.colPorciento.Visible = true;
            this.colPorciento.VisibleIndex = 10;
            // 
            // colCantidadPedido
            // 
            this.colCantidadPedido.Caption = "Cantidad Pedido";
            this.colCantidadPedido.DisplayFormat.FormatString = "n2";
            this.colCantidadPedido.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colCantidadPedido.FieldName = "CantidadPedido";
            this.colCantidadPedido.Name = "colCantidadPedido";
            this.colCantidadPedido.OptionsColumn.AllowMerge = DevExpress.Utils.DefaultBoolean.False;
            this.colCantidadPedido.UnboundExpression = "[CantidadProducto]* [Porciento]/100";
            this.colCantidadPedido.UnboundType = DevExpress.Data.UnboundColumnType.Decimal;
            this.colCantidadPedido.Visible = true;
            this.colCantidadPedido.VisibleIndex = 11;
            // 
            // colImpCostoPedido
            // 
            this.colImpCostoPedido.Caption = "Imp Costo Pedido";
            this.colImpCostoPedido.DisplayFormat.FormatString = "n2";
            this.colImpCostoPedido.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colImpCostoPedido.FieldName = "colImpCostoPedido";
            this.colImpCostoPedido.Name = "colImpCostoPedido";
            this.colImpCostoPedido.OptionsColumn.AllowEdit = false;
            this.colImpCostoPedido.OptionsColumn.AllowFocus = false;
            this.colImpCostoPedido.OptionsColumn.AllowMerge = DevExpress.Utils.DefaultBoolean.False;
            this.colImpCostoPedido.UnboundExpression = "([CantidadProducto]* [Porciento]/100)* [PrecioCosto]";
            this.colImpCostoPedido.UnboundType = DevExpress.Data.UnboundColumnType.Decimal;
            this.colImpCostoPedido.Visible = true;
            this.colImpCostoPedido.VisibleIndex = 12;
            // 
            // colImpVentaPedido
            // 
            this.colImpVentaPedido.Caption = "Imp Venta Pedido";
            this.colImpVentaPedido.DisplayFormat.FormatString = "n2";
            this.colImpVentaPedido.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colImpVentaPedido.FieldName = "colImpVentaPedido";
            this.colImpVentaPedido.Name = "colImpVentaPedido";
            this.colImpVentaPedido.OptionsColumn.AllowEdit = false;
            this.colImpVentaPedido.OptionsColumn.AllowFocus = false;
            this.colImpVentaPedido.OptionsColumn.AllowMerge = DevExpress.Utils.DefaultBoolean.False;
            this.colImpVentaPedido.UnboundExpression = "([CantidadProducto]* [Porciento]/100) * [Precio]";
            this.colImpVentaPedido.UnboundType = DevExpress.Data.UnboundColumnType.Decimal;
            this.colImpVentaPedido.Visible = true;
            this.colImpVentaPedido.VisibleIndex = 13;
            // 
            // colProductoId
            // 
            this.colProductoId.FieldName = "ProductoId";
            this.colProductoId.Name = "colProductoId";
            this.colProductoId.OptionsColumn.AllowMerge = DevExpress.Utils.DefaultBoolean.False;
            this.colProductoId.UnboundType = DevExpress.Data.UnboundColumnType.Integer;
            // 
            // colAreaId
            // 
            this.colAreaId.Caption = "AreaId";
            this.colAreaId.FieldName = "areaId";
            this.colAreaId.Name = "colAreaId";
            this.colAreaId.OptionsColumn.AllowMerge = DevExpress.Utils.DefaultBoolean.False;
            this.colAreaId.UnboundType = DevExpress.Data.UnboundColumnType.Integer;
            // 
            // PorcientoCalcEdit
            // 
            this.PorcientoCalcEdit.AutoHeight = false;
            this.PorcientoCalcEdit.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.PorcientoCalcEdit.DisplayFormat.FormatString = "n2";
            this.PorcientoCalcEdit.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.PorcientoCalcEdit.Name = "PorcientoCalcEdit";
            // 
            // radPanel1
            // 
            this.radPanel1.Controls.Add(this.CerrarTurnoButton);
            this.radPanel1.Controls.Add(this.FiltrarButton);
            this.radPanel1.Controls.Add(this.radButton1);
            this.radPanel1.Controls.Add(this.radLabel4);
            this.radPanel1.Controls.Add(this.FHastaradDateTimePicker);
            this.radPanel1.Controls.Add(this.radLabel5);
            this.radPanel1.Controls.Add(this.FDesderadDateTimePicker);
            this.radPanel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.radPanel1.Location = new System.Drawing.Point(0, 0);
            this.radPanel1.Name = "radPanel1";
            this.radPanel1.Size = new System.Drawing.Size(1197, 38);
            this.radPanel1.TabIndex = 9;
            // 
            // CerrarTurnoButton
            // 
            this.CerrarTurnoButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.CerrarTurnoButton.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CerrarTurnoButton.Image = global::Caja.Properties.Resources.impresoOk;
            this.CerrarTurnoButton.Location = new System.Drawing.Point(927, 3);
            this.CerrarTurnoButton.Name = "CerrarTurnoButton";
            this.CerrarTurnoButton.Size = new System.Drawing.Size(164, 31);
            this.CerrarTurnoButton.TabIndex = 24;
            this.CerrarTurnoButton.Tag = "CategoriaProductogridControl";
            this.CerrarTurnoButton.Text = "Imprimir Detallado";
            this.CerrarTurnoButton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.CerrarTurnoButton.Visible = false;
            this.CerrarTurnoButton.Click += new System.EventHandler(this.CerrarTurnoButton_Click);
            // 
            // FiltrarButton
            // 
            this.FiltrarButton.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FiltrarButton.Image = global::Caja.Properties.Resources.Filtrar_24x24;
            this.FiltrarButton.Location = new System.Drawing.Point(554, 3);
            this.FiltrarButton.Name = "FiltrarButton";
            this.FiltrarButton.Size = new System.Drawing.Size(88, 31);
            this.FiltrarButton.TabIndex = 2;
            this.FiltrarButton.Tag = "";
            this.FiltrarButton.Text = "&Filtrar";
            this.FiltrarButton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            // 
            // radButton1
            // 
            this.radButton1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.radButton1.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radButton1.Image = global::Caja.Properties.Resources.print_24x24;
            this.radButton1.Location = new System.Drawing.Point(1106, 3);
            this.radButton1.Name = "radButton1";
            this.radButton1.Size = new System.Drawing.Size(88, 31);
            this.radButton1.TabIndex = 3;
            this.radButton1.Tag = "";
            this.radButton1.Text = "&Imprimir";
            this.radButton1.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            // 
            // radLabel4
            // 
            this.radLabel4.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radLabel4.Location = new System.Drawing.Point(278, 6);
            this.radLabel4.Name = "radLabel4";
            this.radLabel4.Size = new System.Drawing.Size(52, 25);
            this.radLabel4.TabIndex = 20;
            this.radLabel4.Text = "Hasta:";
            // 
            // FHastaradDateTimePicker
            // 
            this.FHastaradDateTimePicker.Culture = new System.Globalization.CultureInfo("es-CO");
            this.FHastaradDateTimePicker.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FHastaradDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.FHastaradDateTimePicker.Location = new System.Drawing.Point(336, 6);
            this.FHastaradDateTimePicker.Name = "FHastaradDateTimePicker";
            this.FHastaradDateTimePicker.Size = new System.Drawing.Size(200, 27);
            this.FHastaradDateTimePicker.TabIndex = 1;
            this.FHastaradDateTimePicker.TabStop = false;
            this.FHastaradDateTimePicker.Text = "17/05/2013 12:06 a. m.";
            this.FHastaradDateTimePicker.Value = new System.DateTime(2013, 5, 17, 0, 6, 30, 727);
            // 
            // radLabel5
            // 
            this.radLabel5.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radLabel5.Location = new System.Drawing.Point(5, 6);
            this.radLabel5.Name = "radLabel5";
            this.radLabel5.Size = new System.Drawing.Size(57, 25);
            this.radLabel5.TabIndex = 18;
            this.radLabel5.Text = "Desde:";
            // 
            // FDesderadDateTimePicker
            // 
            this.FDesderadDateTimePicker.Culture = new System.Globalization.CultureInfo("es-CO");
            this.FDesderadDateTimePicker.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FDesderadDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.FDesderadDateTimePicker.Location = new System.Drawing.Point(62, 6);
            this.FDesderadDateTimePicker.Name = "FDesderadDateTimePicker";
            this.FDesderadDateTimePicker.Size = new System.Drawing.Size(200, 27);
            this.FDesderadDateTimePicker.TabIndex = 0;
            this.FDesderadDateTimePicker.TabStop = false;
            this.FDesderadDateTimePicker.Text = "17/05/2013 12:06 a. m.";
            this.FDesderadDateTimePicker.Value = new System.DateTime(2013, 5, 17, 0, 6, 30, 727);
            // 
            // rptPedidoMateriaPrima
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1197, 484);
            this.Controls.Add(this.radPanel1);
            this.Controls.Add(this.cajaGridControl1);
            this.Name = "rptPedidoMateriaPrima";
            this.Text = "Planificación de Pedidos de Materia Prima";
            this.Load += new System.EventHandler(this.rptPedidoMateriaPrima_Load);
            ((System.ComponentModel.ISupportInitialize)(this.movimientoBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cajaGridControl1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PedidogridView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PorcientoCalcEdit)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radPanel1)).EndInit();
            this.radPanel1.ResumeLayout(false);
            this.radPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.CerrarTurnoButton)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.FiltrarButton)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radButton1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.FHastaradDateTimePicker)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.FDesderadDateTimePicker)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.BindingSource movimientoBindingSource;
        private DevExpress.XtraGrid.Views.BandedGrid.GridBand gridBand15;
        private Controles.CajaGridControl cajaGridControl1;
        private DevExpress.XtraGrid.Views.Grid.GridView PedidogridView;
        private DevExpress.XtraGrid.Columns.GridColumn colCaja;
        private DevExpress.XtraGrid.Columns.GridColumn colArea;
        private DevExpress.XtraGrid.Columns.GridColumn colCodigo;
        private DevExpress.XtraGrid.Columns.GridColumn colDescripcion;
        private DevExpress.XtraGrid.Columns.GridColumn colUm;
        private DevExpress.XtraGrid.Columns.GridColumn colCantidadProducto;
        private DevExpress.XtraGrid.Columns.GridColumn colPrecioCosto;
        private DevExpress.XtraGrid.Columns.GridColumn colPrecio;
        private DevExpress.XtraGrid.Columns.GridColumn colImCosto;
        private DevExpress.XtraGrid.Columns.GridColumn colImpVenta;
        private DevExpress.XtraGrid.Columns.GridColumn colPorciento;
        private DevExpress.XtraGrid.Columns.GridColumn colCantidadPedido;
        private DevExpress.XtraGrid.Columns.GridColumn colImpCostoPedido;
        private DevExpress.XtraGrid.Columns.GridColumn colImpVentaPedido;
        private DevExpress.XtraGrid.Columns.GridColumn colProductoId;
        private DevExpress.XtraGrid.Columns.GridColumn colAreaId;
        private DevExpress.XtraEditors.Repository.RepositoryItemCalcEdit PorcientoCalcEdit;
        private Telerik.WinControls.UI.RadPanel radPanel1;
        private Telerik.WinControls.UI.RadButton CerrarTurnoButton;
        private Telerik.WinControls.UI.RadButton FiltrarButton;
        private Telerik.WinControls.UI.RadButton radButton1;
        private Telerik.WinControls.UI.RadLabel radLabel4;
        private Telerik.WinControls.UI.RadDateTimePicker FHastaradDateTimePicker;
        private Telerik.WinControls.UI.RadLabel radLabel5;
        private Telerik.WinControls.UI.RadDateTimePicker FDesderadDateTimePicker;
    }
}