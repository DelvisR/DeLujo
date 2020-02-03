using System;

namespace Caja.Interfaces
{
    partial class Provision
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Provision));
            DevExpress.Utils.SerializableAppearanceObject serializableAppearanceObject1 = new DevExpress.Utils.SerializableAppearanceObject();
            DevExpress.Utils.SerializableAppearanceObject serializableAppearanceObject2 = new DevExpress.Utils.SerializableAppearanceObject();
            DevExpress.Utils.SerializableAppearanceObject serializableAppearanceObject3 = new DevExpress.Utils.SerializableAppearanceObject();
            this.fieldCalculo = new DevExpress.XtraPivotGrid.PivotGridField();
            this.fieldImporteCosto = new DevExpress.XtraPivotGrid.PivotGridField();
            this.fieldPrecioVenta = new DevExpress.XtraPivotGrid.PivotGridField();
            this.fieldPrecioCosto = new DevExpress.XtraPivotGrid.PivotGridField();
            this.fieldImporteVentaProvisionado = new DevExpress.XtraPivotGrid.PivotGridField();
            this.fieldNuevaCantidad = new DevExpress.XtraPivotGrid.PivotGridField();
            this.fieldIncremento = new DevExpress.XtraPivotGrid.PivotGridField();
            this.repositoryItemCalcEdit1 = new DevExpress.XtraEditors.Repository.RepositoryItemCalcEdit();
            this.fieldPorciento = new DevExpress.XtraPivotGrid.PivotGridField();
            this.fieldImporte = new DevExpress.XtraPivotGrid.PivotGridField();
            this.fieldCantidad = new DevExpress.XtraPivotGrid.PivotGridField();
            this.fieldProductoUnidadMedidaAbreviatura = new DevExpress.XtraPivotGrid.PivotGridField();
            this.fieldProductoNombre = new DevExpress.XtraPivotGrid.PivotGridField();
            this.fieldProductoCodigo = new DevExpress.XtraPivotGrid.PivotGridField();
            this.fieldProductoCategoriaNombre = new DevExpress.XtraPivotGrid.PivotGridField();
            this.fieldAreaNombreArea = new DevExpress.XtraPivotGrid.PivotGridField();
            this.fieldCajaDescripcion = new DevExpress.XtraPivotGrid.PivotGridField();
            this.ProvisionPivotGridControl = new DevExpress.XtraPivotGrid.PivotGridControl();
            this.MovimientoDetalleBindingSource = new System.Windows.Forms.BindingSource();
            this.radPanel5 = new Telerik.WinControls.UI.RadPanel();
            this.GenerarButton = new Telerik.WinControls.UI.RadButton();
            this.TurnoLabel = new Telerik.WinControls.UI.RadLabel();
            this.TurnoRadDropDownList = new Telerik.WinControls.UI.RadDropDownList();
            this.AprovisionLayoutMRUEdit = new CajaComunWin.Controles.LayoutMRUEdit();
            this.FiltrarButton = new Telerik.WinControls.UI.RadButton();
            this.ImprimirExcelButton = new Telerik.WinControls.UI.RadButton();
            this.radLabel6 = new Telerik.WinControls.UI.RadLabel();
            this.FHastaVtaDateTimePicker = new Telerik.WinControls.UI.RadDateTimePicker();
            this.radLabel7 = new Telerik.WinControls.UI.RadLabel();
            this.FDesdeVtasDateTimePicker = new Telerik.WinControls.UI.RadDateTimePicker();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemCalcEdit1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ProvisionPivotGridControl)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.MovimientoDetalleBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radPanel5)).BeginInit();
            this.radPanel5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.GenerarButton)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.TurnoLabel)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.TurnoRadDropDownList)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.AprovisionLayoutMRUEdit.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.FiltrarButton)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ImprimirExcelButton)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.FHastaVtaDateTimePicker)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel7)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.FDesdeVtasDateTimePicker)).BeginInit();
            this.SuspendLayout();
            // 
            // fieldCalculo
            // 
            this.fieldCalculo.Area = DevExpress.XtraPivotGrid.PivotArea.DataArea;
            this.fieldCalculo.AreaIndex = 6;
            this.fieldCalculo.Caption = "Cálculo";
            this.fieldCalculo.Name = "fieldCalculo";
            this.fieldCalculo.UnboundExpression = "[Cantidad]*[Porciento]/100";
            this.fieldCalculo.UnboundFieldName = "fieldCalculo";
            this.fieldCalculo.UnboundType = DevExpress.Data.UnboundColumnType.Decimal;
            this.fieldCalculo.Visible = false;
            // 
            // fieldImporteCosto
            // 
            this.fieldImporteCosto.AreaIndex = 4;
            this.fieldImporteCosto.Caption = "Importe Costo";
            this.fieldImporteCosto.Name = "fieldImporteCosto";
            this.fieldImporteCosto.RunningTotal = true;
            this.fieldImporteCosto.TopValueType = DevExpress.XtraPivotGrid.PivotTopValueType.Sum;
            this.fieldImporteCosto.UnboundExpression = "[PrecioCosto]*[Cantidad]";
            this.fieldImporteCosto.UnboundFieldName = "ImporteCosto";
            this.fieldImporteCosto.UnboundType = DevExpress.Data.UnboundColumnType.Decimal;
            // 
            // fieldPrecioVenta
            // 
            this.fieldPrecioVenta.Appearance.CellGrandTotal.Options.UseTextOptions = true;
            this.fieldPrecioVenta.Appearance.CellGrandTotal.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.fieldPrecioVenta.Appearance.Header.Options.UseTextOptions = true;
            this.fieldPrecioVenta.Appearance.Header.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.fieldPrecioVenta.Appearance.Value.Options.UseTextOptions = true;
            this.fieldPrecioVenta.Appearance.Value.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.fieldPrecioVenta.Appearance.ValueTotal.Options.UseTextOptions = true;
            this.fieldPrecioVenta.Appearance.ValueTotal.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.fieldPrecioVenta.AreaIndex = 3;
            this.fieldPrecioVenta.Caption = "Precio";
            this.fieldPrecioVenta.FieldName = "PrecioVenta";
            this.fieldPrecioVenta.Name = "fieldPrecioVenta";
            this.fieldPrecioVenta.ValueFormat.FormatString = "#,###,###,##0.00";
            this.fieldPrecioVenta.ValueFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            // 
            // fieldPrecioCosto
            // 
            this.fieldPrecioCosto.Appearance.Header.Options.UseTextOptions = true;
            this.fieldPrecioCosto.Appearance.Header.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.fieldPrecioCosto.Appearance.Value.Options.UseTextOptions = true;
            this.fieldPrecioCosto.Appearance.Value.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.fieldPrecioCosto.AreaIndex = 2;
            this.fieldPrecioCosto.Caption = "Costo";
            this.fieldPrecioCosto.FieldName = "PrecioCosto";
            this.fieldPrecioCosto.Name = "fieldPrecioCosto";
            this.fieldPrecioCosto.SortOrder = DevExpress.XtraPivotGrid.PivotSortOrder.Descending;
            this.fieldPrecioCosto.ValueFormat.FormatString = "###,###,##0.00000";
            this.fieldPrecioCosto.ValueFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            // 
            // fieldImporteVentaProvisionado
            // 
            this.fieldImporteVentaProvisionado.Area = DevExpress.XtraPivotGrid.PivotArea.DataArea;
            this.fieldImporteVentaProvisionado.AreaIndex = 5;
            this.fieldImporteVentaProvisionado.Caption = "Importe Venta Final";
            this.fieldImporteVentaProvisionado.Name = "fieldImporteVentaProvisionado";
            this.fieldImporteVentaProvisionado.UnboundExpression = "[PrecioVenta]*[fieldNuevaCantidad]";
            this.fieldImporteVentaProvisionado.UnboundFieldName = "fieldImporteVentaProvisionado";
            this.fieldImporteVentaProvisionado.UnboundType = DevExpress.Data.UnboundColumnType.Decimal;
            this.fieldImporteVentaProvisionado.ValueFormat.FormatString = "c2";
            this.fieldImporteVentaProvisionado.ValueFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.fieldImporteVentaProvisionado.Width = 173;
            // 
            // fieldNuevaCantidad
            // 
            this.fieldNuevaCantidad.Area = DevExpress.XtraPivotGrid.PivotArea.DataArea;
            this.fieldNuevaCantidad.AreaIndex = 4;
            this.fieldNuevaCantidad.Caption = "Cantidad Final";
            this.fieldNuevaCantidad.GrandTotalCellFormat.FormatString = "{0:#0.00}";
            this.fieldNuevaCantidad.GrandTotalCellFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.fieldNuevaCantidad.Name = "fieldNuevaCantidad";
            this.fieldNuevaCantidad.UnboundExpression = "[Cantidad]+[fieldIncremento]";
            this.fieldNuevaCantidad.UnboundFieldName = "fieldNuevaCantidad";
            this.fieldNuevaCantidad.UnboundType = DevExpress.Data.UnboundColumnType.Decimal;
            this.fieldNuevaCantidad.ValueFormat.FormatString = "{0:#0.00}";
            this.fieldNuevaCantidad.ValueFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.fieldNuevaCantidad.Width = 107;
            // 
            // fieldIncremento
            // 
            this.fieldIncremento.Area = DevExpress.XtraPivotGrid.PivotArea.DataArea;
            this.fieldIncremento.AreaIndex = 3;
            this.fieldIncremento.Caption = "Incremento";
            this.fieldIncremento.GrandTotalCellFormat.FormatString = "{0:#0.00}";
            this.fieldIncremento.Name = "fieldIncremento";
            this.fieldIncremento.UnboundExpression = "Iif([fieldCalculo]>0, Floor([fieldCalculo]) , Ceiling([fieldCalculo]) )";
            this.fieldIncremento.UnboundFieldName = "fieldIncremento";
            this.fieldIncremento.UnboundType = DevExpress.Data.UnboundColumnType.Integer;
            this.fieldIncremento.ValueFormat.FormatString = "{0:#0.00}";
            this.fieldIncremento.Width = 82;
            // 
            // repositoryItemCalcEdit1
            // 
            this.repositoryItemCalcEdit1.AutoHeight = false;
            this.repositoryItemCalcEdit1.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.repositoryItemCalcEdit1.MaxLength = 7;
            this.repositoryItemCalcEdit1.Name = "repositoryItemCalcEdit1";
            this.repositoryItemCalcEdit1.Precision = 0;
            // 
            // fieldPorciento
            // 
            this.fieldPorciento.Area = DevExpress.XtraPivotGrid.PivotArea.DataArea;
            this.fieldPorciento.AreaIndex = 2;
            this.fieldPorciento.Caption = "Provisión (%)";
            this.fieldPorciento.FieldEdit = this.repositoryItemCalcEdit1;
            this.fieldPorciento.FieldName = "Porciento";
            this.fieldPorciento.Name = "fieldPorciento";
            this.fieldPorciento.SummaryType = DevExpress.Data.PivotGrid.PivotSummaryType.Average;
            this.fieldPorciento.Width = 94;
            // 
            // fieldImporte
            // 
            this.fieldImporte.Appearance.CellGrandTotal.Options.UseTextOptions = true;
            this.fieldImporte.Appearance.CellGrandTotal.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.fieldImporte.Appearance.Header.Options.UseTextOptions = true;
            this.fieldImporte.Appearance.Header.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.fieldImporte.Appearance.Value.Options.UseTextOptions = true;
            this.fieldImporte.Appearance.Value.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.fieldImporte.Appearance.ValueTotal.Options.UseTextOptions = true;
            this.fieldImporte.Appearance.ValueTotal.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.fieldImporte.Area = DevExpress.XtraPivotGrid.PivotArea.DataArea;
            this.fieldImporte.AreaIndex = 1;
            this.fieldImporte.Caption = "Importe Venta";
            this.fieldImporte.Name = "fieldImporte";
            this.fieldImporte.RunningTotal = true;
            this.fieldImporte.TopValueType = DevExpress.XtraPivotGrid.PivotTopValueType.Sum;
            this.fieldImporte.UnboundExpression = "[PrecioVenta]*[Cantidad]";
            this.fieldImporte.UnboundFieldName = "fieldImporte";
            this.fieldImporte.UnboundType = DevExpress.Data.UnboundColumnType.Decimal;
            this.fieldImporte.ValueFormat.FormatString = "c2";
            this.fieldImporte.ValueFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.fieldImporte.Width = 98;
            // 
            // fieldCantidad
            // 
            this.fieldCantidad.Appearance.CellGrandTotal.Options.UseTextOptions = true;
            this.fieldCantidad.Appearance.CellGrandTotal.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.fieldCantidad.Appearance.Header.Options.UseTextOptions = true;
            this.fieldCantidad.Appearance.Header.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.fieldCantidad.Appearance.Value.Options.UseTextOptions = true;
            this.fieldCantidad.Appearance.Value.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.fieldCantidad.Appearance.ValueTotal.Options.UseTextOptions = true;
            this.fieldCantidad.Appearance.ValueTotal.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.fieldCantidad.Area = DevExpress.XtraPivotGrid.PivotArea.DataArea;
            this.fieldCantidad.AreaIndex = 0;
            this.fieldCantidad.Caption = "Cantidad";
            this.fieldCantidad.CellFormat.FormatString = "{0:#0.00}";
            this.fieldCantidad.CellFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.fieldCantidad.FieldName = "Cantidad";
            this.fieldCantidad.GrandTotalCellFormat.FormatString = "{0:#0.00}";
            this.fieldCantidad.GrandTotalCellFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.fieldCantidad.Name = "fieldCantidad";
            this.fieldCantidad.ValueFormat.FormatString = "{0:#0.00}";
            this.fieldCantidad.ValueFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            // 
            // fieldProductoUnidadMedidaAbreviatura
            // 
            this.fieldProductoUnidadMedidaAbreviatura.Appearance.Header.Options.UseTextOptions = true;
            this.fieldProductoUnidadMedidaAbreviatura.Appearance.Header.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.fieldProductoUnidadMedidaAbreviatura.Appearance.Value.Options.UseTextOptions = true;
            this.fieldProductoUnidadMedidaAbreviatura.Appearance.Value.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.fieldProductoUnidadMedidaAbreviatura.AreaIndex = 1;
            this.fieldProductoUnidadMedidaAbreviatura.Caption = "U/M";
            this.fieldProductoUnidadMedidaAbreviatura.FieldName = "Producto.UnidadMedida.Abreviatura";
            this.fieldProductoUnidadMedidaAbreviatura.Name = "fieldProductoUnidadMedidaAbreviatura";
            // 
            // fieldProductoNombre
            // 
            this.fieldProductoNombre.Area = DevExpress.XtraPivotGrid.PivotArea.RowArea;
            this.fieldProductoNombre.AreaIndex = 3;
            this.fieldProductoNombre.Caption = "Nombre";
            this.fieldProductoNombre.FieldName = "Producto.Nombre";
            this.fieldProductoNombre.Name = "fieldProductoNombre";
            // 
            // fieldProductoCodigo
            // 
            this.fieldProductoCodigo.AreaIndex = 0;
            this.fieldProductoCodigo.Caption = "Producto";
            this.fieldProductoCodigo.FieldName = "Producto.Codigo";
            this.fieldProductoCodigo.Name = "fieldProductoCodigo";
            // 
            // fieldProductoCategoriaNombre
            // 
            this.fieldProductoCategoriaNombre.Area = DevExpress.XtraPivotGrid.PivotArea.RowArea;
            this.fieldProductoCategoriaNombre.AreaIndex = 0;
            this.fieldProductoCategoriaNombre.Caption = "Categoría";
            this.fieldProductoCategoriaNombre.FieldName = "Producto.Categoria.Nombre";
            this.fieldProductoCategoriaNombre.Name = "fieldProductoCategoriaNombre";
            this.fieldProductoCategoriaNombre.Width = 98;
            // 
            // fieldAreaNombreArea
            // 
            this.fieldAreaNombreArea.Area = DevExpress.XtraPivotGrid.PivotArea.RowArea;
            this.fieldAreaNombreArea.AreaIndex = 2;
            this.fieldAreaNombreArea.Caption = "Área";
            this.fieldAreaNombreArea.FieldName = "Area.NombreArea";
            this.fieldAreaNombreArea.Name = "fieldAreaNombreArea";
            this.fieldAreaNombreArea.Width = 64;
            // 
            // fieldCajaDescripcion
            // 
            this.fieldCajaDescripcion.Area = DevExpress.XtraPivotGrid.PivotArea.RowArea;
            this.fieldCajaDescripcion.AreaIndex = 1;
            this.fieldCajaDescripcion.Caption = "Caja";
            this.fieldCajaDescripcion.FieldName = "Caja.Descripcion";
            this.fieldCajaDescripcion.Name = "fieldCajaDescripcion";
            this.fieldCajaDescripcion.Width = 82;
            // 
            // ProvisionPivotGridControl
            // 
            this.ProvisionPivotGridControl.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.ProvisionPivotGridControl.Appearance.Cell.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.ProvisionPivotGridControl.Appearance.Cell.Options.UseFont = true;
            this.ProvisionPivotGridControl.Appearance.ColumnHeaderArea.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.ProvisionPivotGridControl.Appearance.ColumnHeaderArea.Options.UseFont = true;
            this.ProvisionPivotGridControl.Appearance.ColumnHeaderArea.Options.UseTextOptions = true;
            this.ProvisionPivotGridControl.Appearance.ColumnHeaderArea.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.ProvisionPivotGridControl.Appearance.CustomTotalCell.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.ProvisionPivotGridControl.Appearance.CustomTotalCell.Options.UseFont = true;
            this.ProvisionPivotGridControl.Appearance.DataHeaderArea.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.ProvisionPivotGridControl.Appearance.DataHeaderArea.Options.UseFont = true;
            this.ProvisionPivotGridControl.Appearance.DataHeaderArea.Options.UseTextOptions = true;
            this.ProvisionPivotGridControl.Appearance.DataHeaderArea.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.ProvisionPivotGridControl.Appearance.Empty.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.ProvisionPivotGridControl.Appearance.Empty.Options.UseFont = true;
            this.ProvisionPivotGridControl.Appearance.ExpandButton.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.ProvisionPivotGridControl.Appearance.ExpandButton.Options.UseFont = true;
            this.ProvisionPivotGridControl.Appearance.FieldHeader.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.ProvisionPivotGridControl.Appearance.FieldHeader.Options.UseFont = true;
            this.ProvisionPivotGridControl.Appearance.FieldHeader.Options.UseTextOptions = true;
            this.ProvisionPivotGridControl.Appearance.FieldHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.ProvisionPivotGridControl.Appearance.FieldValue.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.ProvisionPivotGridControl.Appearance.FieldValue.Options.UseFont = true;
            this.ProvisionPivotGridControl.Appearance.FieldValueGrandTotal.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.ProvisionPivotGridControl.Appearance.FieldValueGrandTotal.Options.UseFont = true;
            this.ProvisionPivotGridControl.Appearance.FieldValueGrandTotal.Options.UseTextOptions = true;
            this.ProvisionPivotGridControl.Appearance.FieldValueGrandTotal.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.ProvisionPivotGridControl.Appearance.FieldValueTotal.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.ProvisionPivotGridControl.Appearance.FieldValueTotal.Options.UseFont = true;
            this.ProvisionPivotGridControl.Appearance.FilterHeaderArea.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.ProvisionPivotGridControl.Appearance.FilterHeaderArea.Options.UseFont = true;
            this.ProvisionPivotGridControl.Appearance.FilterSeparator.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.ProvisionPivotGridControl.Appearance.FilterSeparator.Options.UseFont = true;
            this.ProvisionPivotGridControl.Appearance.FocusedCell.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.ProvisionPivotGridControl.Appearance.FocusedCell.Options.UseFont = true;
            this.ProvisionPivotGridControl.Appearance.GrandTotalCell.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.ProvisionPivotGridControl.Appearance.GrandTotalCell.Options.UseFont = true;
            this.ProvisionPivotGridControl.Appearance.HeaderArea.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.ProvisionPivotGridControl.Appearance.HeaderArea.Options.UseFont = true;
            this.ProvisionPivotGridControl.Appearance.HeaderArea.Options.UseTextOptions = true;
            this.ProvisionPivotGridControl.Appearance.HeaderArea.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.ProvisionPivotGridControl.Appearance.HeaderFilterButton.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.ProvisionPivotGridControl.Appearance.HeaderFilterButton.Options.UseFont = true;
            this.ProvisionPivotGridControl.Appearance.HeaderFilterButtonActive.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.ProvisionPivotGridControl.Appearance.HeaderFilterButtonActive.Options.UseFont = true;
            this.ProvisionPivotGridControl.Appearance.HeaderGroupLine.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.ProvisionPivotGridControl.Appearance.HeaderGroupLine.Options.UseFont = true;
            this.ProvisionPivotGridControl.Appearance.Lines.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.ProvisionPivotGridControl.Appearance.Lines.Options.UseFont = true;
            this.ProvisionPivotGridControl.Appearance.PrefilterPanel.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.ProvisionPivotGridControl.Appearance.PrefilterPanel.Options.UseFont = true;
            this.ProvisionPivotGridControl.Appearance.RowHeaderArea.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.ProvisionPivotGridControl.Appearance.RowHeaderArea.Options.UseFont = true;
            this.ProvisionPivotGridControl.Appearance.RowHeaderArea.Options.UseTextOptions = true;
            this.ProvisionPivotGridControl.Appearance.RowHeaderArea.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.ProvisionPivotGridControl.Appearance.SelectedCell.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.ProvisionPivotGridControl.Appearance.SelectedCell.Options.UseFont = true;
            this.ProvisionPivotGridControl.Appearance.TotalCell.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.ProvisionPivotGridControl.Appearance.TotalCell.Options.UseFont = true;
            this.ProvisionPivotGridControl.AppearancePrint.Cell.BackColor = System.Drawing.Color.Transparent;
            this.ProvisionPivotGridControl.AppearancePrint.Cell.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.ProvisionPivotGridControl.AppearancePrint.Cell.Options.UseBackColor = true;
            this.ProvisionPivotGridControl.AppearancePrint.Cell.Options.UseFont = true;
            this.ProvisionPivotGridControl.AppearancePrint.CustomTotalCell.BackColor = System.Drawing.Color.Transparent;
            this.ProvisionPivotGridControl.AppearancePrint.CustomTotalCell.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.ProvisionPivotGridControl.AppearancePrint.CustomTotalCell.Options.UseBackColor = true;
            this.ProvisionPivotGridControl.AppearancePrint.CustomTotalCell.Options.UseFont = true;
            this.ProvisionPivotGridControl.AppearancePrint.FieldHeader.BackColor = System.Drawing.Color.Transparent;
            this.ProvisionPivotGridControl.AppearancePrint.FieldHeader.Font = new System.Drawing.Font("Tahoma", 10.5F, System.Drawing.FontStyle.Bold);
            this.ProvisionPivotGridControl.AppearancePrint.FieldHeader.Options.UseBackColor = true;
            this.ProvisionPivotGridControl.AppearancePrint.FieldHeader.Options.UseFont = true;
            this.ProvisionPivotGridControl.AppearancePrint.FieldValue.BackColor = System.Drawing.Color.Transparent;
            this.ProvisionPivotGridControl.AppearancePrint.FieldValue.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.ProvisionPivotGridControl.AppearancePrint.FieldValue.Options.UseBackColor = true;
            this.ProvisionPivotGridControl.AppearancePrint.FieldValue.Options.UseFont = true;
            this.ProvisionPivotGridControl.AppearancePrint.FieldValueGrandTotal.BackColor = System.Drawing.Color.Transparent;
            this.ProvisionPivotGridControl.AppearancePrint.FieldValueGrandTotal.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.ProvisionPivotGridControl.AppearancePrint.FieldValueGrandTotal.Options.UseBackColor = true;
            this.ProvisionPivotGridControl.AppearancePrint.FieldValueGrandTotal.Options.UseFont = true;
            this.ProvisionPivotGridControl.AppearancePrint.FieldValueGrandTotal.Options.UseTextOptions = true;
            this.ProvisionPivotGridControl.AppearancePrint.FieldValueGrandTotal.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.ProvisionPivotGridControl.AppearancePrint.FieldValueTotal.BackColor = System.Drawing.Color.Transparent;
            this.ProvisionPivotGridControl.AppearancePrint.FieldValueTotal.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.ProvisionPivotGridControl.AppearancePrint.FieldValueTotal.Options.UseBackColor = true;
            this.ProvisionPivotGridControl.AppearancePrint.FieldValueTotal.Options.UseFont = true;
            this.ProvisionPivotGridControl.AppearancePrint.FilterSeparator.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.ProvisionPivotGridControl.AppearancePrint.FilterSeparator.Options.UseFont = true;
            this.ProvisionPivotGridControl.AppearancePrint.GrandTotalCell.BackColor = System.Drawing.Color.Transparent;
            this.ProvisionPivotGridControl.AppearancePrint.GrandTotalCell.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.ProvisionPivotGridControl.AppearancePrint.GrandTotalCell.Options.UseBackColor = true;
            this.ProvisionPivotGridControl.AppearancePrint.GrandTotalCell.Options.UseFont = true;
            this.ProvisionPivotGridControl.AppearancePrint.HeaderGroupLine.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.ProvisionPivotGridControl.AppearancePrint.HeaderGroupLine.Options.UseFont = true;
            this.ProvisionPivotGridControl.AppearancePrint.Lines.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.ProvisionPivotGridControl.AppearancePrint.Lines.Options.UseFont = true;
            this.ProvisionPivotGridControl.AppearancePrint.TotalCell.BackColor = System.Drawing.Color.Transparent;
            this.ProvisionPivotGridControl.AppearancePrint.TotalCell.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.ProvisionPivotGridControl.AppearancePrint.TotalCell.Options.UseBackColor = true;
            this.ProvisionPivotGridControl.AppearancePrint.TotalCell.Options.UseFont = true;
            this.ProvisionPivotGridControl.DataSource = this.MovimientoDetalleBindingSource;
            this.ProvisionPivotGridControl.Fields.AddRange(new DevExpress.XtraPivotGrid.PivotGridField[] {
            this.fieldCajaDescripcion,
            this.fieldAreaNombreArea,
            this.fieldProductoCategoriaNombre,
            this.fieldProductoCodigo,
            this.fieldProductoNombre,
            this.fieldProductoUnidadMedidaAbreviatura,
            this.fieldCantidad,
            this.fieldImporte,
            this.fieldPorciento,
            this.fieldCalculo,
            this.fieldIncremento,
            this.fieldNuevaCantidad,
            this.fieldImporteVentaProvisionado,
            this.fieldPrecioCosto,
            this.fieldPrecioVenta,
            this.fieldImporteCosto});
            this.ProvisionPivotGridControl.Location = new System.Drawing.Point(0, 38);
            this.ProvisionPivotGridControl.LookAndFeel.SkinName = "Office 2007 Blue";
            this.ProvisionPivotGridControl.LookAndFeel.UseDefaultLookAndFeel = false;
            this.ProvisionPivotGridControl.Margin = new System.Windows.Forms.Padding(4);
            this.ProvisionPivotGridControl.Name = "ProvisionPivotGridControl";
            this.ProvisionPivotGridControl.OptionsBehavior.ApplyBestFitOnFieldDragging = true;
            this.ProvisionPivotGridControl.OptionsBehavior.HorizontalScrolling = DevExpress.XtraPivotGrid.PivotGridScrolling.Control;
            this.ProvisionPivotGridControl.OptionsCustomization.AllowHideFields = DevExpress.XtraPivotGrid.AllowHideFieldsType.Always;
            this.ProvisionPivotGridControl.OptionsData.AutoExpandGroups = DevExpress.Utils.DefaultBoolean.False;
            this.ProvisionPivotGridControl.OptionsPrint.PrintColumnHeaders = DevExpress.Utils.DefaultBoolean.False;
            this.ProvisionPivotGridControl.OptionsPrint.PrintDataHeaders = DevExpress.Utils.DefaultBoolean.False;
            this.ProvisionPivotGridControl.OptionsPrint.PrintFilterHeaders = DevExpress.Utils.DefaultBoolean.False;
            this.ProvisionPivotGridControl.OptionsPrint.PrintHeadersOnEveryPage = true;
            this.ProvisionPivotGridControl.OptionsPrint.PrintUnusedFilterFields = false;
            this.ProvisionPivotGridControl.OptionsPrint.UsePrintAppearance = true;
            this.ProvisionPivotGridControl.OptionsView.RowTotalsLocation = DevExpress.XtraPivotGrid.PivotRowTotalsLocation.Near;
            this.ProvisionPivotGridControl.OptionsView.ShowColumnTotals = false;
            this.ProvisionPivotGridControl.Size = new System.Drawing.Size(1233, 543);
            this.ProvisionPivotGridControl.TabIndex = 8;
            this.ProvisionPivotGridControl.PopupMenuShowing += new DevExpress.XtraPivotGrid.PopupMenuShowingEventHandler(this.ProvisionPivotGridControl_PopupMenuShowing);
            this.ProvisionPivotGridControl.EditValueChanged += new DevExpress.XtraPivotGrid.EditValueChangedEventHandler(this.ProvisionPivotGridControl_EditValueChanged);
            // 
            // MovimientoDetalleBindingSource
            // 
            this.MovimientoDetalleBindingSource.AllowNew = false;
            this.MovimientoDetalleBindingSource.DataSource = typeof(CajaComun.Datos.Provision);
            // 
            // radPanel5
            // 
            this.radPanel5.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.radPanel5.Controls.Add(this.GenerarButton);
            this.radPanel5.Controls.Add(this.TurnoLabel);
            this.radPanel5.Controls.Add(this.TurnoRadDropDownList);
            this.radPanel5.Controls.Add(this.AprovisionLayoutMRUEdit);
            this.radPanel5.Controls.Add(this.FiltrarButton);
            this.radPanel5.Controls.Add(this.ImprimirExcelButton);
            this.radPanel5.Controls.Add(this.radLabel6);
            this.radPanel5.Controls.Add(this.FHastaVtaDateTimePicker);
            this.radPanel5.Controls.Add(this.radLabel7);
            this.radPanel5.Controls.Add(this.FDesdeVtasDateTimePicker);
            this.radPanel5.Location = new System.Drawing.Point(0, 0);
            this.radPanel5.Name = "radPanel5";
            this.radPanel5.Size = new System.Drawing.Size(1233, 40);
            this.radPanel5.TabIndex = 10;
            // 
            // GenerarButton
            // 
            this.GenerarButton.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.GenerarButton.Image = ((System.Drawing.Image)(resources.GetObject("GenerarButton.Image")));
            this.GenerarButton.Location = new System.Drawing.Point(836, 4);
            this.GenerarButton.Name = "GenerarButton";
            this.GenerarButton.Size = new System.Drawing.Size(88, 31);
            this.GenerarButton.TabIndex = 32;
            this.GenerarButton.Tag = "";
            this.GenerarButton.Text = "&Generar";
            this.GenerarButton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.GenerarButton.Click += new System.EventHandler(this.GenerarButton_Click);
            // 
            // TurnoLabel
            // 
            this.TurnoLabel.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TurnoLabel.Location = new System.Drawing.Point(3, 6);
            this.TurnoLabel.Name = "TurnoLabel";
            this.TurnoLabel.Size = new System.Drawing.Size(54, 25);
            this.TurnoLabel.TabIndex = 31;
            this.TurnoLabel.Text = "Turno:";
            // 
            // TurnoRadDropDownList
            // 
            this.TurnoRadDropDownList.AutoSize = false;
            this.TurnoRadDropDownList.DropDownMinSize = new System.Drawing.Size(350, 0);
            this.TurnoRadDropDownList.DropDownSizingMode = ((Telerik.WinControls.UI.SizingMode)((Telerik.WinControls.UI.SizingMode.RightBottom | Telerik.WinControls.UI.SizingMode.UpDown)));
            this.TurnoRadDropDownList.DropDownStyle = Telerik.WinControls.RadDropDownStyle.DropDownList;
            this.TurnoRadDropDownList.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.TurnoRadDropDownList.Location = new System.Drawing.Point(58, 6);
            this.TurnoRadDropDownList.Name = "TurnoRadDropDownList";
            this.TurnoRadDropDownList.Size = new System.Drawing.Size(235, 27);
            this.TurnoRadDropDownList.TabIndex = 0;
            this.TurnoRadDropDownList.ThemeName = "ControlDefault";
            this.TurnoRadDropDownList.SelectedIndexChanged += new Telerik.WinControls.UI.Data.PositionChangedEventHandler(this.TurnoRadDropDownList_SelectedIndexChanged);
            ((Telerik.WinControls.UI.RadDropDownListElement)(this.TurnoRadDropDownList.GetChildAt(0))).DropDownStyle = Telerik.WinControls.RadDropDownStyle.DropDownList;
            ((Telerik.WinControls.UI.RadDropDownListElement)(this.TurnoRadDropDownList.GetChildAt(0))).AutoSizeMode = Telerik.WinControls.RadAutoSizeMode.WrapAroundChildren;
            // 
            // AprovisionLayoutMRUEdit
            // 
            this.AprovisionLayoutMRUEdit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.AprovisionLayoutMRUEdit.DContext = null;
            this.AprovisionLayoutMRUEdit.EditValue = "";
            this.AprovisionLayoutMRUEdit.Location = new System.Drawing.Point(933, 8);
            this.AprovisionLayoutMRUEdit.Name = "AprovisionLayoutMRUEdit";
            this.AprovisionLayoutMRUEdit.PivotControl = null;
            this.AprovisionLayoutMRUEdit.Properties.AllowMouseWheel = false;
            this.AprovisionLayoutMRUEdit.Properties.AllowNullInput = DevExpress.Utils.DefaultBoolean.False;
            this.AprovisionLayoutMRUEdit.Properties.Appearance.Font = new System.Drawing.Font("Arial", 11F);
            this.AprovisionLayoutMRUEdit.Properties.Appearance.Options.UseFont = true;
            this.AprovisionLayoutMRUEdit.Properties.AppearanceDropDown.Font = new System.Drawing.Font("Arial", 11F);
            this.AprovisionLayoutMRUEdit.Properties.AppearanceDropDown.Options.UseFont = true;
            this.AprovisionLayoutMRUEdit.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo, "", 20, true, true, false, DevExpress.XtraEditors.ImageLocation.MiddleCenter, null, new DevExpress.Utils.KeyShortcut(System.Windows.Forms.Keys.None), serializableAppearanceObject1, "", null, null, true),
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Redo, "reset", 18, true, true, true, DevExpress.XtraEditors.ImageLocation.MiddleCenter, null, new DevExpress.Utils.KeyShortcut((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.R)), serializableAppearanceObject2, "Restablecer diseño original (Ctrl+R)", null, null, true),
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.OK, "save", 18, true, true, false, DevExpress.XtraEditors.ImageLocation.MiddleCenter, null, new DevExpress.Utils.KeyShortcut((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.G)), serializableAppearanceObject3, "Guardar personalización (Ctrl+G)", null, null, true)});
            this.AprovisionLayoutMRUEdit.Properties.CycleOnDblClick = false;
            this.AprovisionLayoutMRUEdit.Properties.LookAndFeel.SkinName = "Office 2010 Blue";
            this.AprovisionLayoutMRUEdit.Properties.LookAndFeel.UseDefaultLookAndFeel = false;
            this.AprovisionLayoutMRUEdit.Properties.MaxLength = 50;
            this.AprovisionLayoutMRUEdit.Properties.Sorted = true;
            this.AprovisionLayoutMRUEdit.Size = new System.Drawing.Size(229, 24);
            this.AprovisionLayoutMRUEdit.TabIndex = 5;
            this.AprovisionLayoutMRUEdit.ToolTip = "Personalizaciones al diseño";
            // 
            // FiltrarButton
            // 
            this.FiltrarButton.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FiltrarButton.Image = ((System.Drawing.Image)(resources.GetObject("FiltrarButton.Image")));
            this.FiltrarButton.Location = new System.Drawing.Point(742, 4);
            this.FiltrarButton.Name = "FiltrarButton";
            this.FiltrarButton.Size = new System.Drawing.Size(88, 31);
            this.FiltrarButton.TabIndex = 3;
            this.FiltrarButton.Tag = "";
            this.FiltrarButton.Text = "&Obtener";
            this.FiltrarButton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.FiltrarButton.Click += new System.EventHandler(this.FiltrarButton_Click);
            // 
            // ImprimirExcelButton
            // 
            this.ImprimirExcelButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.ImprimirExcelButton.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ImprimirExcelButton.Image = ((System.Drawing.Image)(resources.GetObject("ImprimirExcelButton.Image")));
            this.ImprimirExcelButton.Location = new System.Drawing.Point(1168, 4);
            this.ImprimirExcelButton.Name = "ImprimirExcelButton";
            this.ImprimirExcelButton.Size = new System.Drawing.Size(58, 31);
            this.ImprimirExcelButton.TabIndex = 6;
            this.ImprimirExcelButton.Tag = "";
            this.ImprimirExcelButton.Text = "&Ver";
            this.ImprimirExcelButton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.ImprimirExcelButton.Click += new System.EventHandler(this.ImprimirExcelButton_Click);
            // 
            // radLabel6
            // 
            this.radLabel6.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radLabel6.Location = new System.Drawing.Point(521, 6);
            this.radLabel6.Name = "radLabel6";
            this.radLabel6.Size = new System.Drawing.Size(52, 25);
            this.radLabel6.TabIndex = 20;
            this.radLabel6.Text = "Hasta:";
            // 
            // FHastaVtaDateTimePicker
            // 
            this.FHastaVtaDateTimePicker.Culture = new System.Globalization.CultureInfo("es-MX");
            this.FHastaVtaDateTimePicker.CustomFormat = "dd/MM/yyyy h:mm t";
            this.FHastaVtaDateTimePicker.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FHastaVtaDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.FHastaVtaDateTimePicker.Location = new System.Drawing.Point(573, 6);
            this.FHastaVtaDateTimePicker.Name = "FHastaVtaDateTimePicker";
            this.FHastaVtaDateTimePicker.Size = new System.Drawing.Size(161, 27);
            this.FHastaVtaDateTimePicker.TabIndex = 2;
            this.FHastaVtaDateTimePicker.TabStop = false;
            this.FHastaVtaDateTimePicker.Text = "17/05/2013 12:06 a";
            this.FHastaVtaDateTimePicker.Value = new System.DateTime(2013, 5, 17, 0, 6, 30, 727);
            // 
            // radLabel7
            // 
            this.radLabel7.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radLabel7.Location = new System.Drawing.Point(299, 7);
            this.radLabel7.Name = "radLabel7";
            this.radLabel7.Size = new System.Drawing.Size(57, 25);
            this.radLabel7.TabIndex = 18;
            this.radLabel7.Text = "Desde:";
            // 
            // FDesdeVtasDateTimePicker
            // 
            this.FDesdeVtasDateTimePicker.Culture = new System.Globalization.CultureInfo("es-MX");
            this.FDesdeVtasDateTimePicker.CustomFormat = "dd/MM/yyyy h:mm t";
            this.FDesdeVtasDateTimePicker.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FDesdeVtasDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.FDesdeVtasDateTimePicker.Location = new System.Drawing.Point(356, 6);
            this.FDesdeVtasDateTimePicker.Name = "FDesdeVtasDateTimePicker";
            this.FDesdeVtasDateTimePicker.Size = new System.Drawing.Size(161, 27);
            this.FDesdeVtasDateTimePicker.TabIndex = 1;
            this.FDesdeVtasDateTimePicker.TabStop = false;
            this.FDesdeVtasDateTimePicker.Text = "17/05/2013 12:06 a";
            this.FDesdeVtasDateTimePicker.Value = new System.DateTime(2013, 5, 17, 0, 6, 30, 727);
            // 
            // Provision
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1235, 552);
            this.Controls.Add(this.radPanel5);
            this.Controls.Add(this.ProvisionPivotGridControl);
            this.MinimizeBox = false;
            this.Name = "Provision";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.Text = "Aprovisionar";
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemCalcEdit1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ProvisionPivotGridControl)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.MovimientoDetalleBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radPanel5)).EndInit();
            this.radPanel5.ResumeLayout(false);
            this.radPanel5.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.GenerarButton)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.TurnoLabel)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.TurnoRadDropDownList)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.AprovisionLayoutMRUEdit.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.FiltrarButton)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ImprimirExcelButton)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.FHastaVtaDateTimePicker)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel7)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.FDesdeVtasDateTimePicker)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.BindingSource MovimientoDetalleBindingSource;
        private DevExpress.XtraPivotGrid.PivotGridField fieldCalculo;
        private DevExpress.XtraPivotGrid.PivotGridField fieldImporteCosto;
        private DevExpress.XtraPivotGrid.PivotGridField fieldPrecioVenta;
        private DevExpress.XtraPivotGrid.PivotGridField fieldPrecioCosto;
        private DevExpress.XtraPivotGrid.PivotGridField fieldImporteVentaProvisionado;
        private DevExpress.XtraPivotGrid.PivotGridField fieldNuevaCantidad;
        private DevExpress.XtraPivotGrid.PivotGridField fieldIncremento;
        private DevExpress.XtraEditors.Repository.RepositoryItemCalcEdit repositoryItemCalcEdit1;
        private DevExpress.XtraPivotGrid.PivotGridField fieldPorciento;
        private DevExpress.XtraPivotGrid.PivotGridField fieldImporte;
        private DevExpress.XtraPivotGrid.PivotGridField fieldCantidad;
        private DevExpress.XtraPivotGrid.PivotGridField fieldProductoUnidadMedidaAbreviatura;
        private DevExpress.XtraPivotGrid.PivotGridField fieldProductoNombre;
        private DevExpress.XtraPivotGrid.PivotGridField fieldProductoCodigo;
        private DevExpress.XtraPivotGrid.PivotGridField fieldProductoCategoriaNombre;
        private DevExpress.XtraPivotGrid.PivotGridField fieldAreaNombreArea;
        private DevExpress.XtraPivotGrid.PivotGridField fieldCajaDescripcion;
        private DevExpress.XtraPivotGrid.PivotGridControl ProvisionPivotGridControl;
        private Telerik.WinControls.UI.RadPanel radPanel5;
        private Telerik.WinControls.UI.RadButton GenerarButton;
        private Telerik.WinControls.UI.RadLabel TurnoLabel;
        private Telerik.WinControls.UI.RadDropDownList TurnoRadDropDownList;
        private CajaComunWin.Controles.LayoutMRUEdit AprovisionLayoutMRUEdit;
        private Telerik.WinControls.UI.RadButton FiltrarButton;
        private Telerik.WinControls.UI.RadButton ImprimirExcelButton;
        private Telerik.WinControls.UI.RadLabel radLabel6;
        private Telerik.WinControls.UI.RadDateTimePicker FHastaVtaDateTimePicker;
        private Telerik.WinControls.UI.RadLabel radLabel7;
        private Telerik.WinControls.UI.RadDateTimePicker FDesdeVtasDateTimePicker;
    }
}