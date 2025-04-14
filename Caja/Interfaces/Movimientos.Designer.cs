using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Caja.Controles;
using Caja.Herramientas;
using Caja.Properties;
using CajaComun.Datos;
using DevExpress.Data;
using DevExpress.Utils;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using Telerik.WinControls;
using Telerik.WinControls.Primitives;
using Telerik.WinControls.UI;
using MaskType = DevExpress.XtraEditors.Mask.MaskType;

namespace Caja.Interfaces
    {
    partial class Movimientos
        {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private IContainer components = null;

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
            DevExpress.XtraGrid.GridLevelNode gridLevelNode1 = new DevExpress.XtraGrid.GridLevelNode();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Movimientos));
            this.DetallegridView = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colProducto = new DevExpress.XtraGrid.Columns.GridColumn();
            this.ProductoItemSearchLookUpEdit = new Caja.Controles.RepositoryItemDLSearchLookUpEdit();
            this.productoBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.Producto = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colCodigo1 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colNombre1 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colUnidadMedida = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colPrecioCosto2 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colPrecioVenta1 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colAreaInventario = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colProductoDestino = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colDescripcion = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colUM = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colPrecioCosto = new DevExpress.XtraGrid.Columns.GridColumn();
            this.Decimal13_5RepositoryItemCalcEdit = new DevExpress.XtraEditors.Repository.RepositoryItemCalcEdit();
            this.colPrecio = new DevExpress.XtraGrid.Columns.GridColumn();
            this.Decimal10_2RepositoryItemCalcEdit = new DevExpress.XtraEditors.Repository.RepositoryItemCalcEdit();
            this.colCantidad = new DevExpress.XtraGrid.Columns.GridColumn();
            this.Decimal15_5RepositoryItemCalcEdit = new DevExpress.XtraEditors.Repository.RepositoryItemCalcEdit();
            this.colCantInvFinal = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colImporteCosto = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colImporteVenta = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colPrecioCostoAnterior = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colAreaRebaja = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colArea = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colAreaSolicitud = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colFechaCreado1 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.MovimientoGridControl = new Caja.Controles.CajaGridControl();
            this.movimientoBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.MovGridView = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colNoMovimiento = new DevExpress.XtraGrid.Columns.GridColumn();
            this.Len50RepositoryItemTextEdit = new DevExpress.XtraEditors.Repository.RepositoryItemTextEdit();
            this.colMovimiento = new DevExpress.XtraGrid.Columns.GridColumn();
            this.TipoMovimientoItemLookUpEdit = new DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit();
            this.tipoMovimientoBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.colFecha = new DevExpress.XtraGrid.Columns.GridColumn();
            this.FechaMovimientoRepositoryItemDateEdit = new DevExpress.XtraEditors.Repository.RepositoryItemDateEdit();
            this.colDocumento = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colEnvia = new DevExpress.XtraGrid.Columns.GridColumn();
            this.EnviaRecibeItemSearchLookUpEdit = new Caja.Controles.RepositoryItemDLSearchLookUpEdit();
            this.RecibegridView = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colEnviaRecibeCodigo = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colEditRecibe = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colRecibe = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colNota = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colTurnoId = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colMovimientoId = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colFechaCreado = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colEstadoRegistro = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colTotal = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colFechaModificado = new DevExpress.XtraGrid.Columns.GridColumn();
            this.DetalleFacturaRepositoryItemPopupContainerEdit = new DevExpress.XtraEditors.Repository.RepositoryItemPopupContainerEdit();
            this.detalleFacturaPopupContainer = new DevExpress.XtraEditors.PopupContainerControl();
            this.AceptarDetFactBtn = new DevExpress.XtraEditors.SimpleButton();
            this.labelControl3 = new DevExpress.XtraEditors.LabelControl();
            this.direccionFactura = new DevExpress.XtraEditors.TextEdit();
            this.labelControl2 = new DevExpress.XtraEditors.LabelControl();
            this.telefonoFactura = new DevExpress.XtraEditors.TextEdit();
            this.identificacionLabel = new DevExpress.XtraEditors.LabelControl();
            this.identificacionFactura = new DevExpress.XtraEditors.TextEdit();
            this.labelControl1 = new DevExpress.XtraEditors.LabelControl();
            this.clienteFactura = new DevExpress.XtraEditors.TextEdit();
            this.roundRectShapeForm = new Telerik.WinControls.RoundRectShape(this.components);
            this.behaviorManager1 = new DevExpress.Utils.Behaviors.BehaviorManager(this.components);
            this.panelControl1 = new DevExpress.XtraEditors.PanelControl();
            this.ConfirmarButton = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.DetallegridView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ProductoItemSearchLookUpEdit)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.productoBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Producto)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Decimal13_5RepositoryItemCalcEdit)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Decimal10_2RepositoryItemCalcEdit)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Decimal15_5RepositoryItemCalcEdit)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.MovimientoGridControl)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.movimientoBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.MovGridView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Len50RepositoryItemTextEdit)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.TipoMovimientoItemLookUpEdit)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tipoMovimientoBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.FechaMovimientoRepositoryItemDateEdit)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.FechaMovimientoRepositoryItemDateEdit.CalendarTimeProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.EnviaRecibeItemSearchLookUpEdit)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.RecibegridView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.DetalleFacturaRepositoryItemPopupContainerEdit)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.detalleFacturaPopupContainer)).BeginInit();
            this.detalleFacturaPopupContainer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.direccionFactura.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.telefonoFactura.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.identificacionFactura.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.clienteFactura.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.behaviorManager1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl1)).BeginInit();
            this.panelControl1.SuspendLayout();
            this.SuspendLayout();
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
            this.DetallegridView.GridControl = this.MovimientoGridControl;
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
            this.DetallegridView.InitNewRow += new DevExpress.XtraGrid.Views.Grid.InitNewRowEventHandler(this.DetallegridView_InitNewRow);
            this.DetallegridView.ShownEditor += new System.EventHandler(this.DetallegridView_ShownEditor);
            this.DetallegridView.ValidateRow += new DevExpress.XtraGrid.Views.Base.ValidateRowEventHandler(this.DetallegridView_ValidateRow);
            this.DetallegridView.RowUpdated += new DevExpress.XtraGrid.Views.Base.RowObjectEventHandler(this.DetallegridView_RowUpdated);
            this.DetallegridView.CustomUnboundColumnData += new DevExpress.XtraGrid.Views.Base.CustomColumnDataEventHandler(this.DetallegridView_CustomUnboundColumnData);
            this.DetallegridView.ValidatingEditor += new DevExpress.XtraEditors.Controls.BaseContainerValidateEditorEventHandler(this.DetallegridView_ValidatingEditor);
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
            // ProductoItemSearchLookUpEdit
            // 
            this.ProductoItemSearchLookUpEdit.AppearanceDropDown.Font = new System.Drawing.Font("Tahoma", 12F);
            this.ProductoItemSearchLookUpEdit.AppearanceDropDown.Options.UseFont = true;
            this.ProductoItemSearchLookUpEdit.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup;
            this.ProductoItemSearchLookUpEdit.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.ProductoItemSearchLookUpEdit.DataSource = this.productoBindingSource;
            this.ProductoItemSearchLookUpEdit.DisplayMember = "Codigo";
            this.ProductoItemSearchLookUpEdit.Name = "ProductoItemSearchLookUpEdit";
            this.ProductoItemSearchLookUpEdit.NullText = "";
            this.ProductoItemSearchLookUpEdit.PopupView = this.Producto;
            this.ProductoItemSearchLookUpEdit.ShowFooter = false;
            this.ProductoItemSearchLookUpEdit.ValueMember = "ProductoId";
            this.ProductoItemSearchLookUpEdit.EditValueChanged += new System.EventHandler(this.ProductoItemSearchLookUpEdit_EditValueChanged);
            // 
            // productoBindingSource
            // 
            this.productoBindingSource.DataSource = typeof(CajaComun.Datos.Producto);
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
            // MovimientoGridControl
            // 
            this.MovimientoGridControl.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.MovimientoGridControl.Cursor = System.Windows.Forms.Cursors.Default;
            this.MovimientoGridControl.DataSource = this.movimientoBindingSource;
            this.MovimientoGridControl.DContext = null;
            gridLevelNode1.LevelTemplate = this.DetallegridView;
            gridLevelNode1.RelationName = "MovimientoDetalle";
            this.MovimientoGridControl.LevelTree.Nodes.AddRange(new DevExpress.XtraGrid.GridLevelNode[] {
            gridLevelNode1});
            this.MovimientoGridControl.Location = new System.Drawing.Point(0, 45);
            this.MovimientoGridControl.MainView = this.MovGridView;
            this.MovimientoGridControl.MostrarBotonEliminarEnViews = "MovGridView,DetallegridView";
            this.MovimientoGridControl.MostrarBotonImprimirEnViews = "MovGridView";
            this.MovimientoGridControl.Name = "MovimientoGridControl";
            this.MovimientoGridControl.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] {
            this.TipoMovimientoItemLookUpEdit,
            this.EnviaRecibeItemSearchLookUpEdit,
            this.ProductoItemSearchLookUpEdit,
            this.Decimal13_5RepositoryItemCalcEdit,
            this.Decimal15_5RepositoryItemCalcEdit,
            this.Decimal10_2RepositoryItemCalcEdit,
            this.Len50RepositoryItemTextEdit,
            this.FechaMovimientoRepositoryItemDateEdit,
            this.DetalleFacturaRepositoryItemPopupContainerEdit});
            this.MovimientoGridControl.ShowOnlyPredefinedDetails = true;
            this.MovimientoGridControl.Size = new System.Drawing.Size(1596, 431);
            this.MovimientoGridControl.TabIndex = 3;
            this.MovimientoGridControl.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.MovGridView,
            this.DetallegridView});
            // 
            // movimientoBindingSource
            // 
            this.movimientoBindingSource.DataSource = typeof(CajaComun.Datos.Movimiento);
            // 
            // MovGridView
            // 
            this.MovGridView.Appearance.ColumnFilterButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(200)))), ((int)(((byte)(169)))));
            this.MovGridView.Appearance.ColumnFilterButton.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(182)))), ((int)(((byte)(220)))), ((int)(((byte)(189)))));
            this.MovGridView.Appearance.ColumnFilterButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(200)))), ((int)(((byte)(169)))));
            this.MovGridView.Appearance.ColumnFilterButton.ForeColor = System.Drawing.Color.Gray;
            this.MovGridView.Appearance.ColumnFilterButton.Options.UseBackColor = true;
            this.MovGridView.Appearance.ColumnFilterButton.Options.UseBorderColor = true;
            this.MovGridView.Appearance.ColumnFilterButton.Options.UseForeColor = true;
            this.MovGridView.Appearance.ColumnFilterButtonActive.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(182)))), ((int)(((byte)(220)))), ((int)(((byte)(189)))));
            this.MovGridView.Appearance.ColumnFilterButtonActive.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(201)))), ((int)(((byte)(228)))), ((int)(((byte)(206)))));
            this.MovGridView.Appearance.ColumnFilterButtonActive.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(182)))), ((int)(((byte)(220)))), ((int)(((byte)(189)))));
            this.MovGridView.Appearance.ColumnFilterButtonActive.ForeColor = System.Drawing.Color.Blue;
            this.MovGridView.Appearance.ColumnFilterButtonActive.Options.UseBackColor = true;
            this.MovGridView.Appearance.ColumnFilterButtonActive.Options.UseBorderColor = true;
            this.MovGridView.Appearance.ColumnFilterButtonActive.Options.UseForeColor = true;
            this.MovGridView.Appearance.Empty.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(182)))), ((int)(((byte)(220)))), ((int)(((byte)(189)))));
            this.MovGridView.Appearance.Empty.Options.UseBackColor = true;
            this.MovGridView.Appearance.EvenRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(200)))), ((int)(((byte)(169)))));
            this.MovGridView.Appearance.EvenRow.BackColor2 = System.Drawing.Color.GhostWhite;
            this.MovGridView.Appearance.EvenRow.ForeColor = System.Drawing.Color.Black;
            this.MovGridView.Appearance.EvenRow.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.ForwardDiagonal;
            this.MovGridView.Appearance.EvenRow.Options.UseBackColor = true;
            this.MovGridView.Appearance.EvenRow.Options.UseForeColor = true;
            this.MovGridView.Appearance.FilterCloseButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(208)))), ((int)(((byte)(200)))));
            this.MovGridView.Appearance.FilterCloseButton.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(93)))), ((int)(((byte)(123)))), ((int)(((byte)(93)))));
            this.MovGridView.Appearance.FilterCloseButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(208)))), ((int)(((byte)(200)))));
            this.MovGridView.Appearance.FilterCloseButton.ForeColor = System.Drawing.Color.Black;
            this.MovGridView.Appearance.FilterCloseButton.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.ForwardDiagonal;
            this.MovGridView.Appearance.FilterCloseButton.Options.UseBackColor = true;
            this.MovGridView.Appearance.FilterCloseButton.Options.UseBorderColor = true;
            this.MovGridView.Appearance.FilterCloseButton.Options.UseForeColor = true;
            this.MovGridView.Appearance.FilterPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(3)))), ((int)(((byte)(33)))), ((int)(((byte)(3)))));
            this.MovGridView.Appearance.FilterPanel.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(208)))), ((int)(((byte)(200)))));
            this.MovGridView.Appearance.FilterPanel.Font = new System.Drawing.Font("Tahoma", 12F);
            this.MovGridView.Appearance.FilterPanel.ForeColor = System.Drawing.Color.White;
            this.MovGridView.Appearance.FilterPanel.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.ForwardDiagonal;
            this.MovGridView.Appearance.FilterPanel.Options.UseBackColor = true;
            this.MovGridView.Appearance.FilterPanel.Options.UseFont = true;
            this.MovGridView.Appearance.FilterPanel.Options.UseForeColor = true;
            this.MovGridView.Appearance.FixedLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(81)))), ((int)(((byte)(30)))));
            this.MovGridView.Appearance.FixedLine.Options.UseBackColor = true;
            this.MovGridView.Appearance.FocusedRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(89)))), ((int)(((byte)(151)))), ((int)(((byte)(100)))));
            this.MovGridView.Appearance.FocusedRow.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(201)))), ((int)(((byte)(150)))));
            this.MovGridView.Appearance.FocusedRow.Font = new System.Drawing.Font("Tahoma", 12F);
            this.MovGridView.Appearance.FocusedRow.ForeColor = System.Drawing.Color.White;
            this.MovGridView.Appearance.FocusedRow.Options.UseBackColor = true;
            this.MovGridView.Appearance.FocusedRow.Options.UseFont = true;
            this.MovGridView.Appearance.FocusedRow.Options.UseForeColor = true;
            this.MovGridView.Appearance.FooterPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(200)))), ((int)(((byte)(169)))));
            this.MovGridView.Appearance.FooterPanel.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(200)))), ((int)(((byte)(169)))));
            this.MovGridView.Appearance.FooterPanel.Font = new System.Drawing.Font("Tahoma", 12F);
            this.MovGridView.Appearance.FooterPanel.ForeColor = System.Drawing.Color.Black;
            this.MovGridView.Appearance.FooterPanel.Options.UseBackColor = true;
            this.MovGridView.Appearance.FooterPanel.Options.UseBorderColor = true;
            this.MovGridView.Appearance.FooterPanel.Options.UseFont = true;
            this.MovGridView.Appearance.FooterPanel.Options.UseForeColor = true;
            this.MovGridView.Appearance.GroupButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(200)))), ((int)(((byte)(169)))));
            this.MovGridView.Appearance.GroupButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(200)))), ((int)(((byte)(169)))));
            this.MovGridView.Appearance.GroupButton.ForeColor = System.Drawing.Color.Black;
            this.MovGridView.Appearance.GroupButton.Options.UseBackColor = true;
            this.MovGridView.Appearance.GroupButton.Options.UseBorderColor = true;
            this.MovGridView.Appearance.GroupButton.Options.UseForeColor = true;
            this.MovGridView.Appearance.GroupFooter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(172)))), ((int)(((byte)(210)))), ((int)(((byte)(179)))));
            this.MovGridView.Appearance.GroupFooter.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(172)))), ((int)(((byte)(210)))), ((int)(((byte)(179)))));
            this.MovGridView.Appearance.GroupFooter.Font = new System.Drawing.Font("Tahoma", 12F);
            this.MovGridView.Appearance.GroupFooter.ForeColor = System.Drawing.Color.Black;
            this.MovGridView.Appearance.GroupFooter.Options.UseBackColor = true;
            this.MovGridView.Appearance.GroupFooter.Options.UseBorderColor = true;
            this.MovGridView.Appearance.GroupFooter.Options.UseFont = true;
            this.MovGridView.Appearance.GroupFooter.Options.UseForeColor = true;
            this.MovGridView.Appearance.GroupPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(63)))), ((int)(((byte)(33)))));
            this.MovGridView.Appearance.GroupPanel.BackColor2 = System.Drawing.Color.White;
            this.MovGridView.Appearance.GroupPanel.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            this.MovGridView.Appearance.GroupPanel.ForeColor = System.Drawing.Color.White;
            this.MovGridView.Appearance.GroupPanel.Options.UseBackColor = true;
            this.MovGridView.Appearance.GroupPanel.Options.UseFont = true;
            this.MovGridView.Appearance.GroupPanel.Options.UseForeColor = true;
            this.MovGridView.Appearance.GroupRow.BackColor = System.Drawing.Color.LightBlue;
            this.MovGridView.Appearance.GroupRow.Font = new System.Drawing.Font("Tahoma", 13F);
            this.MovGridView.Appearance.GroupRow.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(227)))), ((int)(((byte)(211)))));
            this.MovGridView.Appearance.GroupRow.Options.UseBackColor = true;
            this.MovGridView.Appearance.GroupRow.Options.UseFont = true;
            this.MovGridView.Appearance.GroupRow.Options.UseForeColor = true;
            this.MovGridView.Appearance.HeaderPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(200)))), ((int)(((byte)(169)))));
            this.MovGridView.Appearance.HeaderPanel.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(200)))), ((int)(((byte)(169)))));
            this.MovGridView.Appearance.HeaderPanel.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold);
            this.MovGridView.Appearance.HeaderPanel.ForeColor = System.Drawing.Color.Black;
            this.MovGridView.Appearance.HeaderPanel.Options.UseBackColor = true;
            this.MovGridView.Appearance.HeaderPanel.Options.UseBorderColor = true;
            this.MovGridView.Appearance.HeaderPanel.Options.UseFont = true;
            this.MovGridView.Appearance.HeaderPanel.Options.UseForeColor = true;
            this.MovGridView.Appearance.HideSelectionRow.BackColor = System.Drawing.Color.Gray;
            this.MovGridView.Appearance.HideSelectionRow.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(212)))), ((int)(((byte)(208)))), ((int)(((byte)(200)))));
            this.MovGridView.Appearance.HideSelectionRow.Options.UseBackColor = true;
            this.MovGridView.Appearance.HideSelectionRow.Options.UseForeColor = true;
            this.MovGridView.Appearance.HorzLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(200)))), ((int)(((byte)(169)))));
            this.MovGridView.Appearance.HorzLine.Options.UseBackColor = true;
            this.MovGridView.Appearance.OddRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(227)))), ((int)(((byte)(211)))));
            this.MovGridView.Appearance.OddRow.BackColor2 = System.Drawing.Color.White;
            this.MovGridView.Appearance.OddRow.ForeColor = System.Drawing.Color.Black;
            this.MovGridView.Appearance.OddRow.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal;
            this.MovGridView.Appearance.OddRow.Options.UseBackColor = true;
            this.MovGridView.Appearance.OddRow.Options.UseForeColor = true;
            this.MovGridView.Appearance.Preview.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(255)))), ((int)(((byte)(229)))));
            this.MovGridView.Appearance.Preview.BackColor2 = System.Drawing.Color.White;
            this.MovGridView.Appearance.Preview.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(89)))), ((int)(((byte)(151)))), ((int)(((byte)(100)))));
            this.MovGridView.Appearance.Preview.Options.UseBackColor = true;
            this.MovGridView.Appearance.Preview.Options.UseForeColor = true;
            this.MovGridView.Appearance.Row.BackColor = System.Drawing.Color.White;
            this.MovGridView.Appearance.Row.Font = new System.Drawing.Font("Tahoma", 12F);
            this.MovGridView.Appearance.Row.ForeColor = System.Drawing.Color.Black;
            this.MovGridView.Appearance.Row.Options.UseBackColor = true;
            this.MovGridView.Appearance.Row.Options.UseFont = true;
            this.MovGridView.Appearance.Row.Options.UseForeColor = true;
            this.MovGridView.Appearance.RowSeparator.BackColor = System.Drawing.Color.White;
            this.MovGridView.Appearance.RowSeparator.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(182)))), ((int)(((byte)(220)))), ((int)(((byte)(189)))));
            this.MovGridView.Appearance.RowSeparator.Options.UseBackColor = true;
            this.MovGridView.Appearance.SelectedRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(99)))), ((int)(((byte)(161)))), ((int)(((byte)(110)))));
            this.MovGridView.Appearance.SelectedRow.ForeColor = System.Drawing.Color.White;
            this.MovGridView.Appearance.SelectedRow.Options.UseBackColor = true;
            this.MovGridView.Appearance.SelectedRow.Options.UseForeColor = true;
            this.MovGridView.Appearance.TopNewRow.Font = new System.Drawing.Font("Tahoma", 12F);
            this.MovGridView.Appearance.TopNewRow.Options.UseFont = true;
            this.MovGridView.Appearance.VertLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(200)))), ((int)(((byte)(169)))));
            this.MovGridView.Appearance.VertLine.Options.UseBackColor = true;
            this.MovGridView.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colNoMovimiento,
            this.colMovimiento,
            this.colFecha,
            this.colDocumento,
            this.colEnvia,
            this.colRecibe,
            this.colNota,
            this.colTurnoId,
            this.colMovimientoId,
            this.colFechaCreado,
            this.colEstadoRegistro,
            this.colTotal,
            this.colFechaModificado});
            this.MovGridView.GridControl = this.MovimientoGridControl;
            this.MovGridView.Name = "MovGridView";
            this.MovGridView.NewItemRowText = "Agregar Movimiento";
            this.MovGridView.OptionsBehavior.AllowAddRows = DevExpress.Utils.DefaultBoolean.True;
            this.MovGridView.OptionsBehavior.AllowDeleteRows = DevExpress.Utils.DefaultBoolean.True;
            this.MovGridView.OptionsCustomization.AllowQuickHideColumns = false;
            this.MovGridView.OptionsCustomization.AllowSort = false;
            this.MovGridView.OptionsDetail.AllowExpandEmptyDetails = true;
            this.MovGridView.OptionsDetail.AllowOnlyOneMasterRowExpanded = true;
            this.MovGridView.OptionsDetail.ShowDetailTabs = false;
            this.MovGridView.OptionsMenu.EnableColumnMenu = false;
            this.MovGridView.OptionsMenu.EnableFooterMenu = false;
            this.MovGridView.OptionsMenu.EnableGroupPanelMenu = false;
            this.MovGridView.OptionsNavigation.EnterMoveNextColumn = true;
            this.MovGridView.OptionsSelection.CheckBoxSelectorColumnWidth = 45;
            this.MovGridView.OptionsSelection.InvertSelection = true;
            this.MovGridView.OptionsSelection.MultiSelectMode = DevExpress.XtraGrid.Views.Grid.GridMultiSelectMode.CheckBoxRowSelect;
            this.MovGridView.OptionsSelection.ResetSelectionClickOutsideCheckboxSelector = true;
            this.MovGridView.OptionsSelection.ShowCheckBoxSelectorInColumnHeader = DevExpress.Utils.DefaultBoolean.True;
            this.MovGridView.OptionsSelection.ShowCheckBoxSelectorInGroupRow = DevExpress.Utils.DefaultBoolean.True;
            this.MovGridView.OptionsSelection.ShowCheckBoxSelectorInPrintExport = DevExpress.Utils.DefaultBoolean.True;
            this.MovGridView.OptionsView.EnableAppearanceEvenRow = true;
            this.MovGridView.OptionsView.EnableAppearanceOddRow = true;
            this.MovGridView.OptionsView.NewItemRowPosition = DevExpress.XtraGrid.Views.Grid.NewItemRowPosition.Top;
            this.MovGridView.OptionsView.RowAutoHeight = true;
            this.MovGridView.OptionsView.ShowButtonMode = DevExpress.XtraGrid.Views.Base.ShowButtonModeEnum.ShowOnlyInEditor;
            this.MovGridView.OptionsView.ShowGroupPanel = false;
            this.MovGridView.SortInfo.AddRange(new DevExpress.XtraGrid.Columns.GridColumnSortInfo[] {
            new DevExpress.XtraGrid.Columns.GridColumnSortInfo(this.colFechaCreado, DevExpress.Data.ColumnSortOrder.Descending)});
            this.MovGridView.MasterRowExpanded += new DevExpress.XtraGrid.Views.Grid.CustomMasterRowEventHandler(this.MovGridView_MasterRowExpanded);
            this.MovGridView.CustomRowCellEditForEditing += new DevExpress.XtraGrid.Views.Grid.CustomRowCellEditEventHandler(this.MovGridView_CustomRowCellEditForEditing);
            this.MovGridView.SelectionChanged += new DevExpress.Data.SelectionChangedEventHandler(this.MovGridView_SelectionChanged);
            this.MovGridView.InitNewRow += new DevExpress.XtraGrid.Views.Grid.InitNewRowEventHandler(this.MovGridView_InitNewRow);
            this.MovGridView.ShownEditor += new System.EventHandler(this.MovGridView_ShownEditor);
            this.MovGridView.FocusedRowChanged += new DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventHandler(this.MovGridView_FocusedRowChanged);
            this.MovGridView.BeforeLeaveRow += new DevExpress.XtraGrid.Views.Base.RowAllowEventHandler(this.MovGridView_BeforeLeaveRow);
            this.MovGridView.ValidateRow += new DevExpress.XtraGrid.Views.Base.ValidateRowEventHandler(this.MovGridView_ValidateRow);
            this.MovGridView.RowUpdated += new DevExpress.XtraGrid.Views.Base.RowObjectEventHandler(this.MovGridView_RowUpdated);
            this.MovGridView.CustomUnboundColumnData += new DevExpress.XtraGrid.Views.Base.CustomColumnDataEventHandler(this.MovGridViewOnCustomUnboundColumnData);
            this.MovGridView.CustomColumnDisplayText += new DevExpress.XtraGrid.Views.Base.CustomColumnDisplayTextEventHandler(this.MovGridView_CustomColumnDisplayText);
            // 
            // colNoMovimiento
            // 
            this.colNoMovimiento.Caption = "No. ";
            this.colNoMovimiento.ColumnEdit = this.Len50RepositoryItemTextEdit;
            this.colNoMovimiento.FieldName = "NoMovimiento";
            this.colNoMovimiento.MinWidth = 90;
            this.colNoMovimiento.Name = "colNoMovimiento";
            this.colNoMovimiento.OptionsColumn.AllowEdit = false;
            this.colNoMovimiento.OptionsColumn.AllowFocus = false;
            this.colNoMovimiento.OptionsColumn.AllowMove = false;
            this.colNoMovimiento.OptionsColumn.FixedWidth = true;
            this.colNoMovimiento.ToolTip = "Número del Movimiento";
            this.colNoMovimiento.Visible = true;
            this.colNoMovimiento.VisibleIndex = 0;
            this.colNoMovimiento.Width = 103;
            // 
            // Len50RepositoryItemTextEdit
            // 
            this.Len50RepositoryItemTextEdit.AutoHeight = false;
            this.Len50RepositoryItemTextEdit.MaxLength = 50;
            this.Len50RepositoryItemTextEdit.Name = "Len50RepositoryItemTextEdit";
            // 
            // colMovimiento
            // 
            this.colMovimiento.Caption = "Movimiento";
            this.colMovimiento.ColumnEdit = this.TipoMovimientoItemLookUpEdit;
            this.colMovimiento.FieldName = "TipoMovimientoId";
            this.colMovimiento.MinWidth = 60;
            this.colMovimiento.Name = "colMovimiento";
            this.colMovimiento.ToolTip = "Tipo de Movimiento a realizar";
            this.colMovimiento.Visible = true;
            this.colMovimiento.VisibleIndex = 1;
            this.colMovimiento.Width = 200;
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
            this.TipoMovimientoItemLookUpEdit.DataSource = this.tipoMovimientoBindingSource;
            this.TipoMovimientoItemLookUpEdit.DisplayMember = "Nombre";
            this.TipoMovimientoItemLookUpEdit.Name = "TipoMovimientoItemLookUpEdit";
            this.TipoMovimientoItemLookUpEdit.NullText = "";
            this.TipoMovimientoItemLookUpEdit.ShowFooter = false;
            this.TipoMovimientoItemLookUpEdit.ShowHeader = false;
            this.TipoMovimientoItemLookUpEdit.ShowLines = false;
            this.TipoMovimientoItemLookUpEdit.ValueMember = "TipoMovimientoId";
            this.TipoMovimientoItemLookUpEdit.EditValueChanged += new System.EventHandler(this.TipoMovimientoItemLookUpEdit_EditValueChanged);
            // 
            // tipoMovimientoBindingSource
            // 
            this.tipoMovimientoBindingSource.DataSource = typeof(CajaComun.Datos.TipoMovimiento);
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
            this.colFecha.Width = 150;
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
            // colDocumento
            // 
            this.colDocumento.Caption = "Documento";
            this.colDocumento.ColumnEdit = this.Len50RepositoryItemTextEdit;
            this.colDocumento.FieldName = "Documento";
            this.colDocumento.MinWidth = 90;
            this.colDocumento.Name = "colDocumento";
            this.colDocumento.Visible = true;
            this.colDocumento.VisibleIndex = 3;
            this.colDocumento.Width = 135;
            // 
            // colEnvia
            // 
            this.colEnvia.Caption = "Envía";
            this.colEnvia.ColumnEdit = this.EnviaRecibeItemSearchLookUpEdit;
            this.colEnvia.FieldName = "EnviaId";
            this.colEnvia.MinWidth = 60;
            this.colEnvia.Name = "colEnvia";
            this.colEnvia.ToolTip = "Entidad que envía los productos";
            this.colEnvia.Visible = true;
            this.colEnvia.VisibleIndex = 4;
            this.colEnvia.Width = 167;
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
            this.EnviaRecibeItemSearchLookUpEdit.EditValueChanged += new System.EventHandler(this.EnviaRecibeItemSearchLookUpEdit_EditValueChanged);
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
            // colRecibe
            // 
            this.colRecibe.AppearanceCell.Options.UseTextOptions = true;
            this.colRecibe.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near;
            this.colRecibe.Caption = "Recibe";
            this.colRecibe.FieldName = "RecibeId";
            this.colRecibe.MinWidth = 60;
            this.colRecibe.Name = "colRecibe";
            this.colRecibe.ToolTip = "Entidad que recibe los productos";
            this.colRecibe.Visible = true;
            this.colRecibe.VisibleIndex = 5;
            this.colRecibe.Width = 167;
            // 
            // colNota
            // 
            this.colNota.Caption = "Nota";
            this.colNota.FieldName = "Notas";
            this.colNota.MinWidth = 150;
            this.colNota.Name = "colNota";
            this.colNota.ToolTip = "Nota del Movimiento";
            this.colNota.Visible = true;
            this.colNota.VisibleIndex = 6;
            this.colNota.Width = 534;
            // 
            // colTurnoId
            // 
            this.colTurnoId.Caption = "Turno";
            this.colTurnoId.FieldName = "TurnoId";
            this.colTurnoId.Name = "colTurnoId";
            // 
            // colMovimientoId
            // 
            this.colMovimientoId.Caption = "MovimientoId";
            this.colMovimientoId.FieldName = "MovimientoId";
            this.colMovimientoId.Name = "colMovimientoId";
            // 
            // colFechaCreado
            // 
            this.colFechaCreado.FieldName = "FechaCreado";
            this.colFechaCreado.Name = "colFechaCreado";
            // 
            // colEstadoRegistro
            // 
            this.colEstadoRegistro.Caption = "Estado";
            this.colEstadoRegistro.FieldName = "EstadoRegistro";
            this.colEstadoRegistro.Name = "colEstadoRegistro";
            // 
            // colTotal
            // 
            this.colTotal.AppearanceHeader.Options.UseTextOptions = true;
            this.colTotal.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colTotal.Caption = "Total";
            this.colTotal.DisplayFormat.FormatString = "c2";
            this.colTotal.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colTotal.FieldName = "colTotal";
            this.colTotal.MinWidth = 31;
            this.colTotal.Name = "colTotal";
            this.colTotal.OptionsColumn.AllowEdit = false;
            this.colTotal.OptionsColumn.AllowMove = false;
            this.colTotal.OptionsColumn.ReadOnly = true;
            this.colTotal.OptionsColumn.TabStop = false;
            this.colTotal.UnboundDataType = typeof(decimal);
            this.colTotal.Visible = true;
            this.colTotal.VisibleIndex = 7;
            // 
            // colFechaModificado
            // 
            this.colFechaModificado.FieldName = "FechaModificado";
            this.colFechaModificado.MinWidth = 25;
            this.colFechaModificado.Name = "colFechaModificado";
            this.colFechaModificado.Width = 94;
            // 
            // DetalleFacturaRepositoryItemPopupContainerEdit
            // 
            this.DetalleFacturaRepositoryItemPopupContainerEdit.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.DetalleFacturaRepositoryItemPopupContainerEdit.Name = "DetalleFacturaRepositoryItemPopupContainerEdit";
            this.DetalleFacturaRepositoryItemPopupContainerEdit.PopupControl = this.detalleFacturaPopupContainer;
            this.DetalleFacturaRepositoryItemPopupContainerEdit.ShowPopupCloseButton = false;
            this.DetalleFacturaRepositoryItemPopupContainerEdit.ValidateOnEnterKey = true;
            this.DetalleFacturaRepositoryItemPopupContainerEdit.QueryDisplayText += new DevExpress.XtraEditors.Controls.QueryDisplayTextEventHandler(this.DetalleFacturaRepositoryItemPopupContainerEdit_QueryDisplayText);
            this.DetalleFacturaRepositoryItemPopupContainerEdit.BeforePopup += new System.EventHandler(this.DetalleFacturaRepositoryItemPopupContainerEdit_BeforePopup);
            // 
            // detalleFacturaPopupContainer
            // 
            this.detalleFacturaPopupContainer.Controls.Add(this.AceptarDetFactBtn);
            this.detalleFacturaPopupContainer.Controls.Add(this.labelControl3);
            this.detalleFacturaPopupContainer.Controls.Add(this.direccionFactura);
            this.detalleFacturaPopupContainer.Controls.Add(this.labelControl2);
            this.detalleFacturaPopupContainer.Controls.Add(this.telefonoFactura);
            this.detalleFacturaPopupContainer.Controls.Add(this.identificacionLabel);
            this.detalleFacturaPopupContainer.Controls.Add(this.identificacionFactura);
            this.detalleFacturaPopupContainer.Controls.Add(this.labelControl1);
            this.detalleFacturaPopupContainer.Controls.Add(this.clienteFactura);
            this.detalleFacturaPopupContainer.Location = new System.Drawing.Point(188, 140);
            this.detalleFacturaPopupContainer.Name = "detalleFacturaPopupContainer";
            this.detalleFacturaPopupContainer.Size = new System.Drawing.Size(514, 296);
            this.detalleFacturaPopupContainer.TabIndex = 8;
            // 
            // AceptarDetFactBtn
            // 
            this.AceptarDetFactBtn.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AceptarDetFactBtn.Appearance.Options.UseFont = true;
            this.AceptarDetFactBtn.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("AceptarDetFactBtn.ImageOptions.Image")));
            this.AceptarDetFactBtn.Location = new System.Drawing.Point(195, 254);
            this.AceptarDetFactBtn.Name = "AceptarDetFactBtn";
            this.AceptarDetFactBtn.Size = new System.Drawing.Size(130, 39);
            this.AceptarDetFactBtn.TabIndex = 8;
            this.AceptarDetFactBtn.Text = "Aceptar";
            this.AceptarDetFactBtn.Click += new System.EventHandler(this.AceptarDetFactBtn_Click);
            // 
            // labelControl3
            // 
            this.labelControl3.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl3.Appearance.Options.UseFont = true;
            this.labelControl3.Location = new System.Drawing.Point(11, 173);
            this.labelControl3.Name = "labelControl3";
            this.labelControl3.Size = new System.Drawing.Size(102, 24);
            this.labelControl3.TabIndex = 7;
            this.labelControl3.Text = "Dirección:";
            // 
            // direccionFactura
            // 
            this.direccionFactura.EnterMoveNextControl = true;
            this.direccionFactura.Location = new System.Drawing.Point(11, 203);
            this.direccionFactura.Name = "direccionFactura";
            this.direccionFactura.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.direccionFactura.Properties.Appearance.Options.UseFont = true;
            this.direccionFactura.Properties.MaxLength = 500;
            this.direccionFactura.Properties.ValidateOnEnterKey = true;
            this.direccionFactura.Size = new System.Drawing.Size(490, 30);
            this.direccionFactura.TabIndex = 6;
            // 
            // labelControl2
            // 
            this.labelControl2.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl2.Appearance.Options.UseFont = true;
            this.labelControl2.Location = new System.Drawing.Point(275, 88);
            this.labelControl2.Name = "labelControl2";
            this.labelControl2.Size = new System.Drawing.Size(94, 24);
            this.labelControl2.TabIndex = 5;
            this.labelControl2.Text = "Teléfono:";
            // 
            // telefonoFactura
            // 
            this.telefonoFactura.EnterMoveNextControl = true;
            this.telefonoFactura.Location = new System.Drawing.Point(275, 118);
            this.telefonoFactura.Name = "telefonoFactura";
            this.telefonoFactura.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.telefonoFactura.Properties.Appearance.Options.UseFont = true;
            this.telefonoFactura.Properties.BeepOnError = true;
            this.telefonoFactura.Properties.MaskSettings.Set("MaskManagerType", typeof(DevExpress.Data.Mask.RegExpMaskManager));
            this.telefonoFactura.Properties.MaskSettings.Set("MaskManagerSignature", "isOptimistic=False");
            this.telefonoFactura.Properties.MaskSettings.Set("mask", "$|[0-9 ,]{8,20}");
            this.telefonoFactura.Properties.MaskSettings.Set("allowBlankInput", true);
            this.telefonoFactura.Properties.MaskSettings.Set("isAutoComplete", false);
            this.telefonoFactura.Properties.MaskSettings.Set("showPlaceholders", false);
            this.telefonoFactura.Properties.MaxLength = 20;
            this.telefonoFactura.Properties.ValidateOnEnterKey = true;
            this.telefonoFactura.Size = new System.Drawing.Size(226, 30);
            this.telefonoFactura.TabIndex = 4;
            // 
            // identificacionLabel
            // 
            this.identificacionLabel.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.identificacionLabel.Appearance.Options.UseFont = true;
            this.identificacionLabel.Location = new System.Drawing.Point(11, 88);
            this.identificacionLabel.Name = "identificacionLabel";
            this.identificacionLabel.Size = new System.Drawing.Size(148, 24);
            this.identificacionLabel.TabIndex = 3;
            this.identificacionLabel.Text = "Identificación:";
            // 
            // identificacionFactura
            // 
            this.identificacionFactura.EnterMoveNextControl = true;
            this.identificacionFactura.Location = new System.Drawing.Point(11, 118);
            this.identificacionFactura.Name = "identificacionFactura";
            this.identificacionFactura.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.identificacionFactura.Properties.Appearance.Options.UseFont = true;
            this.identificacionFactura.Properties.BeepOnError = true;
            this.identificacionFactura.Properties.MaskSettings.Set("MaskManagerType", typeof(DevExpress.Data.Mask.RegExpMaskManager));
            this.identificacionFactura.Properties.MaskSettings.Set("MaskManagerSignature", "isOptimistic=False");
            this.identificacionFactura.Properties.MaskSettings.Set("mask", resources.GetString("identificacionFactura.Properties.MaskSettings"));
            this.identificacionFactura.Properties.MaskSettings.Set("allowBlankInput", true);
            this.identificacionFactura.Properties.MaskSettings.Set("isAutoComplete", false);
            this.identificacionFactura.Properties.MaskSettings.Set("showPlaceholders", false);
            this.identificacionFactura.Properties.MaxLength = 11;
            this.identificacionFactura.Properties.ValidateOnEnterKey = true;
            this.identificacionFactura.Size = new System.Drawing.Size(226, 30);
            this.identificacionFactura.TabIndex = 2;
            // 
            // labelControl1
            // 
            this.labelControl1.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelControl1.Appearance.Options.UseFont = true;
            this.labelControl1.Location = new System.Drawing.Point(11, 9);
            this.labelControl1.Name = "labelControl1";
            this.labelControl1.Size = new System.Drawing.Size(87, 24);
            this.labelControl1.TabIndex = 1;
            this.labelControl1.Text = "Nombre:";
            // 
            // clienteFactura
            // 
            this.clienteFactura.EnterMoveNextControl = true;
            this.clienteFactura.Location = new System.Drawing.Point(11, 39);
            this.clienteFactura.Name = "clienteFactura";
            this.clienteFactura.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.clienteFactura.Properties.Appearance.Options.UseFont = true;
            this.clienteFactura.Properties.BeepOnError = true;
            this.clienteFactura.Properties.MaskSettings.Set("MaskManagerType", typeof(DevExpress.Data.Mask.RegExpMaskManager));
            this.clienteFactura.Properties.MaskSettings.Set("MaskManagerSignature", "isOptimistic=False");
            this.clienteFactura.Properties.MaskSettings.Set("mask", "[A-Za-zÁÉÍÓÚáéíóúÑñÜü\' .]{1,100}");
            this.clienteFactura.Properties.MaskSettings.Set("allowBlankInput", false);
            this.clienteFactura.Properties.MaskSettings.Set("isAutoComplete", false);
            this.clienteFactura.Properties.MaskSettings.Set("showPlaceholders", false);
            this.clienteFactura.Properties.MaxLength = 100;
            this.clienteFactura.Properties.ValidateOnEnterKey = true;
            this.clienteFactura.Size = new System.Drawing.Size(490, 30);
            this.clienteFactura.TabIndex = 0;
            this.clienteFactura.EditValueChanged += new System.EventHandler(this.clienteFactura_EditValueChanged);
            // 
            // panelControl1
            // 
            this.panelControl1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panelControl1.Controls.Add(this.ConfirmarButton);
            this.panelControl1.Location = new System.Drawing.Point(0, 0);
            this.panelControl1.Name = "panelControl1";
            this.panelControl1.Size = new System.Drawing.Size(1596, 44);
            this.panelControl1.TabIndex = 9;
            // 
            // ConfirmarButton
            // 
            this.ConfirmarButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.ConfirmarButton.Appearance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(182)))), ((int)(((byte)(220)))), ((int)(((byte)(189)))));
            this.ConfirmarButton.Appearance.BackColor2 = System.Drawing.Color.Transparent;
            this.ConfirmarButton.Appearance.Font = new System.Drawing.Font("Impact", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ConfirmarButton.Appearance.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(21)))), ((int)(((byte)(66)))), ((int)(((byte)(139)))));
            this.ConfirmarButton.Appearance.Options.UseBackColor = true;
            this.ConfirmarButton.Appearance.Options.UseFont = true;
            this.ConfirmarButton.Appearance.Options.UseForeColor = true;
            this.ConfirmarButton.Enabled = false;
            this.ConfirmarButton.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("ConfirmarButton.ImageOptions.Image")));
            this.ConfirmarButton.Location = new System.Drawing.Point(1439, 3);
            this.ConfirmarButton.Name = "ConfirmarButton";
            this.ConfirmarButton.Size = new System.Drawing.Size(151, 39);
            this.ConfirmarButton.TabIndex = 0;
            this.ConfirmarButton.Text = "&Confirmar";
            this.ConfirmarButton.ToolTip = "Confirma los Movimientos Realizados Sin Procesar";
            this.ConfirmarButton.Click += new System.EventHandler(this.ConfirmarButton_Click);
            // 
            // Movimientos
            // 
            this.ClientSize = new System.Drawing.Size(1596, 472);
            this.Controls.Add(this.panelControl1);
            this.Controls.Add(this.detalleFacturaPopupContainer);
            this.Controls.Add(this.MovimientoGridControl);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Movimientos";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Movimientos";
            this.Load += new System.EventHandler(this.Movimiento_Load);
            ((System.ComponentModel.ISupportInitialize)(this.DetallegridView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ProductoItemSearchLookUpEdit)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.productoBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Producto)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Decimal13_5RepositoryItemCalcEdit)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Decimal10_2RepositoryItemCalcEdit)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Decimal15_5RepositoryItemCalcEdit)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.MovimientoGridControl)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.movimientoBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.MovGridView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Len50RepositoryItemTextEdit)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.TipoMovimientoItemLookUpEdit)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tipoMovimientoBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.FechaMovimientoRepositoryItemDateEdit.CalendarTimeProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.FechaMovimientoRepositoryItemDateEdit)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.EnviaRecibeItemSearchLookUpEdit)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.RecibegridView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.DetalleFacturaRepositoryItemPopupContainerEdit)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.detalleFacturaPopupContainer)).EndInit();
            this.detalleFacturaPopupContainer.ResumeLayout(false);
            this.detalleFacturaPopupContainer.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.direccionFactura.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.telefonoFactura.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.identificacionFactura.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.clienteFactura.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.behaviorManager1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl1)).EndInit();
            this.panelControl1.ResumeLayout(false);
            this.ResumeLayout(false);

            }

        #endregion
        private RoundRectShape roundRectShapeForm;
        private BindingSource movimientoBindingSource;
        private BindingSource tipoMovimientoBindingSource;
        private CajaGridControl MovimientoGridControl;
        private GridView MovGridView;
        private GridColumn colNoMovimiento;
        private GridColumn colMovimiento;
        private RepositoryItemLookUpEdit TipoMovimientoItemLookUpEdit;
        private RepositoryItemDLSearchLookUpEdit EnviaRecibeItemSearchLookUpEdit;
        private GridView RecibegridView;
        private GridColumn colFecha;
        private GridColumn colNota;
        private GridView DetallegridView;
        private GridColumn colProducto;
        private RepositoryItemDLSearchLookUpEdit ProductoItemSearchLookUpEdit;
        private GridView Producto;
        private GridColumn colPrecioCosto;
        private GridColumn colPrecio;
        private GridColumn colCantidad;
        private GridColumn colCantInvFinal;
        private GridColumn colImporteCosto;
        private GridColumn colImporteVenta;
        private GridColumn colPrecioCostoAnterior;
        private GridColumn colArea;
        private GridColumn colEditRecibe;
        private GridColumn colTurnoId;
        private GridColumn colDescripcion;
        private GridColumn colMovimientoId;
        private GridColumn colCodigo1;
        private GridColumn colNombre1;
        private GridColumn colUnidadMedida;
        private GridColumn colPrecioCosto2;
        private GridColumn colPrecioVenta1;
        private GridColumn colDocumento;
        private GridColumn colEnvia;
        private GridColumn colRecibe;
        private GridColumn colFechaCreado;
        private RepositoryItemCalcEdit Decimal13_5RepositoryItemCalcEdit;
        private GridColumn colUM;
        private GridColumn colFechaCreado1;
        private RepositoryItemCalcEdit Decimal15_5RepositoryItemCalcEdit;
        private GridColumn colAreaSolicitud;
        private GridColumn colProductoDestino;
        private GridColumn colEnviaRecibeCodigo;
        private RepositoryItemCalcEdit Decimal10_2RepositoryItemCalcEdit;
        private RepositoryItemTextEdit Len50RepositoryItemTextEdit;
        private RepositoryItemDateEdit FechaMovimientoRepositoryItemDateEdit;
        private BindingSource productoBindingSource;
        private GridColumn colEstadoRegistro;
        private GridColumn colAreaInventario;
        private GridColumn colAreaRebaja;
        private GridColumn colTotal;
        private RepositoryItemPopupContainerEdit DetalleFacturaRepositoryItemPopupContainerEdit;
        private DevExpress.XtraEditors.PopupContainerControl detalleFacturaPopupContainer;
        private DevExpress.XtraEditors.LabelControl labelControl1;
        private DevExpress.XtraEditors.TextEdit clienteFactura;
        private DevExpress.XtraEditors.LabelControl labelControl2;
        private DevExpress.XtraEditors.TextEdit telefonoFactura;
        private DevExpress.XtraEditors.LabelControl identificacionLabel;
        private DevExpress.XtraEditors.TextEdit identificacionFactura;
        private DevExpress.XtraEditors.LabelControl labelControl3;
        private DevExpress.XtraEditors.TextEdit direccionFactura;
        private DevExpress.Utils.Behaviors.BehaviorManager behaviorManager1;
        private DevExpress.XtraEditors.SimpleButton AceptarDetFactBtn;
        private DevExpress.XtraEditors.PanelControl panelControl1;
        private DevExpress.XtraEditors.SimpleButton ConfirmarButton;
        private GridColumn colFechaModificado;
    }
    }