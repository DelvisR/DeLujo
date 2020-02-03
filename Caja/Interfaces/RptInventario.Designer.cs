namespace Caja.Interfaces
    {
    partial class RptInventario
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
            DevExpress.XtraPivotGrid.PivotGridStyleFormatCondition pivotGridStyleFormatCondition1 = new DevExpress.XtraPivotGrid.PivotGridStyleFormatCondition();
            DevExpress.Utils.SerializableAppearanceObject serializableAppearanceObject1 = new DevExpress.Utils.SerializableAppearanceObject();
            DevExpress.Utils.SerializableAppearanceObject serializableAppearanceObject2 = new DevExpress.Utils.SerializableAppearanceObject();
            DevExpress.Utils.SerializableAppearanceObject serializableAppearanceObject3 = new DevExpress.Utils.SerializableAppearanceObject();
            this.fieldCantidad = new DevExpress.XtraPivotGrid.PivotGridField();
            this.radPanel4 = new Telerik.WinControls.UI.RadPanel();
            this.ImprimirExcelButton = new Telerik.WinControls.UI.RadButton();
            this.InventarioPivotGridControl = new DevExpress.XtraPivotGrid.PivotGridControl();
            this.fieldArea = new DevExpress.XtraPivotGrid.PivotGridField();
            this.CategoriaField = new DevExpress.XtraPivotGrid.PivotGridField();
            this.fieldCodigo = new DevExpress.XtraPivotGrid.PivotGridField();
            this.pivotGridField1 = new DevExpress.XtraPivotGrid.PivotGridField();
            this.pivotGridField4 = new DevExpress.XtraPivotGrid.PivotGridField();
            this.pivotGridField5 = new DevExpress.XtraPivotGrid.PivotGridField();
            this.fieldPrecioVenta = new DevExpress.XtraPivotGrid.PivotGridField();
            this.CantidadInicialField = new DevExpress.XtraPivotGrid.PivotGridField();
            this.strockMaxField = new DevExpress.XtraPivotGrid.PivotGridField();
            this.stockMinField = new DevExpress.XtraPivotGrid.PivotGridField();
            this.PuntoPedidoField = new DevExpress.XtraPivotGrid.PivotGridField();
            this.CantidadPedidoField = new DevExpress.XtraPivotGrid.PivotGridField();
            this.pivotGridField6 = new DevExpress.XtraPivotGrid.PivotGridField();
            this.pivotGridField2 = new DevExpress.XtraPivotGrid.PivotGridField();
            this.pivotGridField7 = new DevExpress.XtraPivotGrid.PivotGridField();
            this.pivotGridField3 = new DevExpress.XtraPivotGrid.PivotGridField();
            this.InventarioLayoutMRUEdit = new CajaComunWin.Controles.LayoutMRUEdit();
            ((System.ComponentModel.ISupportInitialize)(this.radPanel4)).BeginInit();
            this.radPanel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ImprimirExcelButton)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.InventarioPivotGridControl)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.InventarioLayoutMRUEdit.Properties)).BeginInit();
            this.SuspendLayout();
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
            this.fieldCantidad.Area = DevExpress.XtraPivotGrid.PivotArea.RowArea;
            this.fieldCantidad.AreaIndex = 4;
            this.fieldCantidad.Caption = "Cantidad";
            this.fieldCantidad.CellFormat.FormatString = "{0:#0.00}";
            this.fieldCantidad.CellFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.fieldCantidad.FieldName = "Cantidad";
            this.fieldCantidad.GrandTotalCellFormat.FormatString = "{0:#0.00}";
            this.fieldCantidad.GrandTotalCellFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.fieldCantidad.Name = "fieldCantidad";
            this.fieldCantidad.ValueFormat.FormatString = "{0:#0.00000}";
            this.fieldCantidad.ValueFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            // 
            // radPanel4
            // 
            this.radPanel4.Controls.Add(this.InventarioLayoutMRUEdit);
            this.radPanel4.Controls.Add(this.ImprimirExcelButton);
            this.radPanel4.Dock = System.Windows.Forms.DockStyle.Top;
            this.radPanel4.Location = new System.Drawing.Point(0, 0);
            this.radPanel4.Name = "radPanel4";
            this.radPanel4.Size = new System.Drawing.Size(1130, 38);
            this.radPanel4.TabIndex = 7;
            // 
            // ImprimirExcelButton
            // 
            this.ImprimirExcelButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.ImprimirExcelButton.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ImprimirExcelButton.Image = global::Caja.Properties.Resources.print_24x24;
            this.ImprimirExcelButton.Location = new System.Drawing.Point(1039, 3);
            this.ImprimirExcelButton.Name = "ImprimirExcelButton";
            this.ImprimirExcelButton.Size = new System.Drawing.Size(88, 31);
            this.ImprimirExcelButton.TabIndex = 22;
            this.ImprimirExcelButton.Tag = "CategoriaProductogridControl";
            this.ImprimirExcelButton.Text = "Imprimir";
            this.ImprimirExcelButton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.ImprimirExcelButton.Click += new System.EventHandler(this.ImprimirExcelButton_Click);
            // 
            // InventarioPivotGridControl
            // 
            this.InventarioPivotGridControl.Appearance.Cell.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.InventarioPivotGridControl.Appearance.Cell.Options.UseFont = true;
            this.InventarioPivotGridControl.Appearance.ColumnHeaderArea.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.InventarioPivotGridControl.Appearance.ColumnHeaderArea.Options.UseFont = true;
            this.InventarioPivotGridControl.Appearance.ColumnHeaderArea.Options.UseTextOptions = true;
            this.InventarioPivotGridControl.Appearance.ColumnHeaderArea.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.InventarioPivotGridControl.Appearance.CustomTotalCell.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.InventarioPivotGridControl.Appearance.CustomTotalCell.Options.UseFont = true;
            this.InventarioPivotGridControl.Appearance.DataHeaderArea.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.InventarioPivotGridControl.Appearance.DataHeaderArea.Options.UseFont = true;
            this.InventarioPivotGridControl.Appearance.DataHeaderArea.Options.UseTextOptions = true;
            this.InventarioPivotGridControl.Appearance.DataHeaderArea.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.InventarioPivotGridControl.Appearance.Empty.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.InventarioPivotGridControl.Appearance.Empty.Options.UseFont = true;
            this.InventarioPivotGridControl.Appearance.ExpandButton.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.InventarioPivotGridControl.Appearance.ExpandButton.Options.UseFont = true;
            this.InventarioPivotGridControl.Appearance.FieldHeader.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.InventarioPivotGridControl.Appearance.FieldHeader.Options.UseFont = true;
            this.InventarioPivotGridControl.Appearance.FieldHeader.Options.UseTextOptions = true;
            this.InventarioPivotGridControl.Appearance.FieldHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.InventarioPivotGridControl.Appearance.FieldValue.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.InventarioPivotGridControl.Appearance.FieldValue.Options.UseFont = true;
            this.InventarioPivotGridControl.Appearance.FieldValueGrandTotal.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.InventarioPivotGridControl.Appearance.FieldValueGrandTotal.Options.UseFont = true;
            this.InventarioPivotGridControl.Appearance.FieldValueGrandTotal.Options.UseTextOptions = true;
            this.InventarioPivotGridControl.Appearance.FieldValueGrandTotal.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.InventarioPivotGridControl.Appearance.FieldValueTotal.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.InventarioPivotGridControl.Appearance.FieldValueTotal.Options.UseFont = true;
            this.InventarioPivotGridControl.Appearance.FilterHeaderArea.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.InventarioPivotGridControl.Appearance.FilterHeaderArea.Options.UseFont = true;
            this.InventarioPivotGridControl.Appearance.FilterSeparator.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.InventarioPivotGridControl.Appearance.FilterSeparator.Options.UseFont = true;
            this.InventarioPivotGridControl.Appearance.FocusedCell.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.InventarioPivotGridControl.Appearance.FocusedCell.Options.UseFont = true;
            this.InventarioPivotGridControl.Appearance.GrandTotalCell.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.InventarioPivotGridControl.Appearance.GrandTotalCell.Options.UseFont = true;
            this.InventarioPivotGridControl.Appearance.HeaderArea.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.InventarioPivotGridControl.Appearance.HeaderArea.Options.UseFont = true;
            this.InventarioPivotGridControl.Appearance.HeaderArea.Options.UseTextOptions = true;
            this.InventarioPivotGridControl.Appearance.HeaderArea.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.InventarioPivotGridControl.Appearance.HeaderFilterButton.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.InventarioPivotGridControl.Appearance.HeaderFilterButton.Options.UseFont = true;
            this.InventarioPivotGridControl.Appearance.HeaderFilterButtonActive.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.InventarioPivotGridControl.Appearance.HeaderFilterButtonActive.Options.UseFont = true;
            this.InventarioPivotGridControl.Appearance.HeaderGroupLine.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.InventarioPivotGridControl.Appearance.HeaderGroupLine.Options.UseFont = true;
            this.InventarioPivotGridControl.Appearance.Lines.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.InventarioPivotGridControl.Appearance.Lines.Options.UseFont = true;
            this.InventarioPivotGridControl.Appearance.PrefilterPanel.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.InventarioPivotGridControl.Appearance.PrefilterPanel.Options.UseFont = true;
            this.InventarioPivotGridControl.Appearance.RowHeaderArea.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.InventarioPivotGridControl.Appearance.RowHeaderArea.Options.UseFont = true;
            this.InventarioPivotGridControl.Appearance.RowHeaderArea.Options.UseTextOptions = true;
            this.InventarioPivotGridControl.Appearance.RowHeaderArea.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.InventarioPivotGridControl.Appearance.SelectedCell.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.InventarioPivotGridControl.Appearance.SelectedCell.Options.UseFont = true;
            this.InventarioPivotGridControl.Appearance.TotalCell.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.InventarioPivotGridControl.Appearance.TotalCell.Options.UseFont = true;
            this.InventarioPivotGridControl.AppearancePrint.Cell.BackColor = System.Drawing.Color.Transparent;
            this.InventarioPivotGridControl.AppearancePrint.Cell.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.InventarioPivotGridControl.AppearancePrint.Cell.Options.UseBackColor = true;
            this.InventarioPivotGridControl.AppearancePrint.Cell.Options.UseFont = true;
            this.InventarioPivotGridControl.AppearancePrint.CustomTotalCell.BackColor = System.Drawing.Color.Transparent;
            this.InventarioPivotGridControl.AppearancePrint.CustomTotalCell.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.InventarioPivotGridControl.AppearancePrint.CustomTotalCell.Options.UseBackColor = true;
            this.InventarioPivotGridControl.AppearancePrint.CustomTotalCell.Options.UseFont = true;
            this.InventarioPivotGridControl.AppearancePrint.FieldHeader.BackColor = System.Drawing.Color.Transparent;
            this.InventarioPivotGridControl.AppearancePrint.FieldHeader.Font = new System.Drawing.Font("Tahoma", 10.5F, System.Drawing.FontStyle.Bold);
            this.InventarioPivotGridControl.AppearancePrint.FieldHeader.Options.UseBackColor = true;
            this.InventarioPivotGridControl.AppearancePrint.FieldHeader.Options.UseFont = true;
            this.InventarioPivotGridControl.AppearancePrint.FieldValue.BackColor = System.Drawing.Color.Transparent;
            this.InventarioPivotGridControl.AppearancePrint.FieldValue.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.InventarioPivotGridControl.AppearancePrint.FieldValue.Options.UseBackColor = true;
            this.InventarioPivotGridControl.AppearancePrint.FieldValue.Options.UseFont = true;
            this.InventarioPivotGridControl.AppearancePrint.FieldValueGrandTotal.BackColor = System.Drawing.Color.Transparent;
            this.InventarioPivotGridControl.AppearancePrint.FieldValueGrandTotal.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.InventarioPivotGridControl.AppearancePrint.FieldValueGrandTotal.Options.UseBackColor = true;
            this.InventarioPivotGridControl.AppearancePrint.FieldValueGrandTotal.Options.UseFont = true;
            this.InventarioPivotGridControl.AppearancePrint.FieldValueGrandTotal.Options.UseTextOptions = true;
            this.InventarioPivotGridControl.AppearancePrint.FieldValueGrandTotal.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.InventarioPivotGridControl.AppearancePrint.FieldValueTotal.BackColor = System.Drawing.Color.Transparent;
            this.InventarioPivotGridControl.AppearancePrint.FieldValueTotal.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.InventarioPivotGridControl.AppearancePrint.FieldValueTotal.Options.UseBackColor = true;
            this.InventarioPivotGridControl.AppearancePrint.FieldValueTotal.Options.UseFont = true;
            this.InventarioPivotGridControl.AppearancePrint.FilterSeparator.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.InventarioPivotGridControl.AppearancePrint.FilterSeparator.Options.UseFont = true;
            this.InventarioPivotGridControl.AppearancePrint.GrandTotalCell.BackColor = System.Drawing.Color.Transparent;
            this.InventarioPivotGridControl.AppearancePrint.GrandTotalCell.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.InventarioPivotGridControl.AppearancePrint.GrandTotalCell.Options.UseBackColor = true;
            this.InventarioPivotGridControl.AppearancePrint.GrandTotalCell.Options.UseFont = true;
            this.InventarioPivotGridControl.AppearancePrint.HeaderGroupLine.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.InventarioPivotGridControl.AppearancePrint.HeaderGroupLine.Options.UseFont = true;
            this.InventarioPivotGridControl.AppearancePrint.Lines.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.InventarioPivotGridControl.AppearancePrint.Lines.Options.UseFont = true;
            this.InventarioPivotGridControl.AppearancePrint.TotalCell.BackColor = System.Drawing.Color.Transparent;
            this.InventarioPivotGridControl.AppearancePrint.TotalCell.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.InventarioPivotGridControl.AppearancePrint.TotalCell.Options.UseBackColor = true;
            this.InventarioPivotGridControl.AppearancePrint.TotalCell.Options.UseFont = true;
            this.InventarioPivotGridControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.InventarioPivotGridControl.Fields.AddRange(new DevExpress.XtraPivotGrid.PivotGridField[] {
            this.fieldArea,
            this.CategoriaField,
            this.fieldCodigo,
            this.pivotGridField1,
            this.pivotGridField4,
            this.fieldCantidad,
            this.pivotGridField5,
            this.fieldPrecioVenta,
            this.CantidadInicialField,
            this.strockMaxField,
            this.stockMinField,
            this.PuntoPedidoField,
            this.CantidadPedidoField,
            this.pivotGridField6,
            this.pivotGridField2,
            this.pivotGridField7,
            this.pivotGridField3});
            pivotGridStyleFormatCondition1.Appearance.BackColor = System.Drawing.Color.Red;
            pivotGridStyleFormatCondition1.Appearance.ForeColor = System.Drawing.Color.White;
            pivotGridStyleFormatCondition1.Appearance.Options.UseBackColor = true;
            pivotGridStyleFormatCondition1.Appearance.Options.UseForeColor = true;
            pivotGridStyleFormatCondition1.Condition = DevExpress.XtraGrid.FormatConditionEnum.Less;
            pivotGridStyleFormatCondition1.Field = this.fieldCantidad;
            pivotGridStyleFormatCondition1.FieldName = "fieldCantidad";
            pivotGridStyleFormatCondition1.Value1 = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.InventarioPivotGridControl.FormatConditions.AddRange(new DevExpress.XtraPivotGrid.PivotGridStyleFormatCondition[] {
            pivotGridStyleFormatCondition1});
            this.InventarioPivotGridControl.Location = new System.Drawing.Point(0, 38);
            this.InventarioPivotGridControl.LookAndFeel.SkinName = "Office 2007 Blue";
            this.InventarioPivotGridControl.LookAndFeel.UseDefaultLookAndFeel = false;
            this.InventarioPivotGridControl.Margin = new System.Windows.Forms.Padding(4);
            this.InventarioPivotGridControl.Name = "InventarioPivotGridControl";
            this.InventarioPivotGridControl.OptionsBehavior.HorizontalScrolling = DevExpress.XtraPivotGrid.PivotGridScrolling.Control;
            this.InventarioPivotGridControl.OptionsCustomization.AllowHideFields = DevExpress.XtraPivotGrid.AllowHideFieldsType.Always;
            this.InventarioPivotGridControl.OptionsPrint.PrintColumnHeaders = DevExpress.Utils.DefaultBoolean.False;
            this.InventarioPivotGridControl.OptionsPrint.PrintDataHeaders = DevExpress.Utils.DefaultBoolean.False;
            this.InventarioPivotGridControl.OptionsPrint.PrintFilterHeaders = DevExpress.Utils.DefaultBoolean.False;
            this.InventarioPivotGridControl.OptionsPrint.PrintHeadersOnEveryPage = true;
            this.InventarioPivotGridControl.OptionsPrint.PrintUnusedFilterFields = false;
            this.InventarioPivotGridControl.OptionsPrint.UsePrintAppearance = true;
            this.InventarioPivotGridControl.Size = new System.Drawing.Size(1130, 497);
            this.InventarioPivotGridControl.TabIndex = 9;
            this.InventarioPivotGridControl.PopupMenuShowing += new DevExpress.XtraPivotGrid.PopupMenuShowingEventHandler(this.InventarioPivotGridControl_PopupMenuShowing);
            // 
            // fieldArea
            // 
            this.fieldArea.Area = DevExpress.XtraPivotGrid.PivotArea.RowArea;
            this.fieldArea.AreaIndex = 0;
            this.fieldArea.Caption = "Área";
            this.fieldArea.FieldName = "NombreArea";
            this.fieldArea.Name = "fieldArea";
            // 
            // CategoriaField
            // 
            this.CategoriaField.AreaIndex = 1;
            this.CategoriaField.Caption = "Categoría";
            this.CategoriaField.FieldName = "Categoria";
            this.CategoriaField.Name = "CategoriaField";
            // 
            // fieldCodigo
            // 
            this.fieldCodigo.Area = DevExpress.XtraPivotGrid.PivotArea.RowArea;
            this.fieldCodigo.AreaIndex = 1;
            this.fieldCodigo.Caption = "Producto";
            this.fieldCodigo.FieldName = "Codigo";
            this.fieldCodigo.Name = "fieldCodigo";
            // 
            // pivotGridField1
            // 
            this.pivotGridField1.Area = DevExpress.XtraPivotGrid.PivotArea.RowArea;
            this.pivotGridField1.AreaIndex = 2;
            this.pivotGridField1.Caption = "Nombre";
            this.pivotGridField1.FieldName = "Nombre";
            this.pivotGridField1.Name = "pivotGridField1";
            // 
            // pivotGridField4
            // 
            this.pivotGridField4.Appearance.Header.Options.UseTextOptions = true;
            this.pivotGridField4.Appearance.Header.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.pivotGridField4.Appearance.Value.Options.UseTextOptions = true;
            this.pivotGridField4.Appearance.Value.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.pivotGridField4.Area = DevExpress.XtraPivotGrid.PivotArea.RowArea;
            this.pivotGridField4.AreaIndex = 3;
            this.pivotGridField4.Caption = "U/M";
            this.pivotGridField4.FieldName = "UM";
            this.pivotGridField4.Name = "pivotGridField4";
            this.pivotGridField4.Width = 60;
            // 
            // pivotGridField5
            // 
            this.pivotGridField5.Appearance.Header.Options.UseTextOptions = true;
            this.pivotGridField5.Appearance.Header.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.pivotGridField5.Appearance.Value.Options.UseTextOptions = true;
            this.pivotGridField5.Appearance.Value.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.pivotGridField5.Area = DevExpress.XtraPivotGrid.PivotArea.RowArea;
            this.pivotGridField5.AreaIndex = 5;
            this.pivotGridField5.Caption = "Costo";
            this.pivotGridField5.FieldName = "PrecioCosto";
            this.pivotGridField5.Name = "pivotGridField5";
            this.pivotGridField5.SortOrder = DevExpress.XtraPivotGrid.PivotSortOrder.Descending;
            this.pivotGridField5.ValueFormat.FormatString = "c5";
            this.pivotGridField5.ValueFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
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
            this.fieldPrecioVenta.Area = DevExpress.XtraPivotGrid.PivotArea.RowArea;
            this.fieldPrecioVenta.AreaIndex = 6;
            this.fieldPrecioVenta.Caption = "Precio";
            this.fieldPrecioVenta.FieldName = "PrecioVenta";
            this.fieldPrecioVenta.Name = "fieldPrecioVenta";
            this.fieldPrecioVenta.ValueFormat.FormatString = "c2";
            this.fieldPrecioVenta.ValueFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.fieldPrecioVenta.Width = 80;
            // 
            // CantidadInicialField
            // 
            this.CantidadInicialField.Appearance.Header.Options.UseTextOptions = true;
            this.CantidadInicialField.Appearance.Header.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.CantidadInicialField.Appearance.Value.Options.UseTextOptions = true;
            this.CantidadInicialField.Appearance.Value.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.CantidadInicialField.AreaIndex = 0;
            this.CantidadInicialField.Caption = "Cantidad Inicial";
            this.CantidadInicialField.FieldName = "CantidadInicial";
            this.CantidadInicialField.Name = "CantidadInicialField";
            // 
            // strockMaxField
            // 
            this.strockMaxField.Appearance.Header.Options.UseTextOptions = true;
            this.strockMaxField.Appearance.Header.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.strockMaxField.Appearance.Value.Options.UseTextOptions = true;
            this.strockMaxField.Appearance.Value.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.strockMaxField.Area = DevExpress.XtraPivotGrid.PivotArea.RowArea;
            this.strockMaxField.AreaIndex = 7;
            this.strockMaxField.Caption = "Stock Máx";
            this.strockMaxField.FieldName = "StockMax";
            this.strockMaxField.Name = "strockMaxField";
            this.strockMaxField.ValueFormat.FormatString = "c2";
            this.strockMaxField.ValueFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            // 
            // stockMinField
            // 
            this.stockMinField.Appearance.Header.Options.UseTextOptions = true;
            this.stockMinField.Appearance.Header.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.stockMinField.Appearance.Value.Options.UseTextOptions = true;
            this.stockMinField.Appearance.Value.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.stockMinField.Area = DevExpress.XtraPivotGrid.PivotArea.RowArea;
            this.stockMinField.AreaIndex = 8;
            this.stockMinField.Caption = "Stock Mín";
            this.stockMinField.FieldName = "StockMin";
            this.stockMinField.Name = "stockMinField";
            this.stockMinField.ValueFormat.FormatString = "c2";
            this.stockMinField.ValueFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            // 
            // PuntoPedidoField
            // 
            this.PuntoPedidoField.Appearance.Header.Options.UseTextOptions = true;
            this.PuntoPedidoField.Appearance.Header.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.PuntoPedidoField.Appearance.Value.Options.UseTextOptions = true;
            this.PuntoPedidoField.Appearance.Value.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.PuntoPedidoField.Area = DevExpress.XtraPivotGrid.PivotArea.RowArea;
            this.PuntoPedidoField.AreaIndex = 9;
            this.PuntoPedidoField.Caption = "Pto Pedido";
            this.PuntoPedidoField.FieldName = "PuntoPedido";
            this.PuntoPedidoField.Name = "PuntoPedidoField";
            this.PuntoPedidoField.ValueFormat.FormatString = "c2";
            this.PuntoPedidoField.ValueFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            // 
            // CantidadPedidoField
            // 
            this.CantidadPedidoField.Appearance.Header.Options.UseTextOptions = true;
            this.CantidadPedidoField.Appearance.Header.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.CantidadPedidoField.Appearance.Value.Options.UseTextOptions = true;
            this.CantidadPedidoField.Appearance.Value.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.CantidadPedidoField.Area = DevExpress.XtraPivotGrid.PivotArea.RowArea;
            this.CantidadPedidoField.AreaIndex = 10;
            this.CantidadPedidoField.Caption = "Máx Pedido";
            this.CantidadPedidoField.FieldName = "CantidadPedido";
            this.CantidadPedidoField.Name = "CantidadPedidoField";
            this.CantidadPedidoField.ValueFormat.FormatString = "c2";
            this.CantidadPedidoField.ValueFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            // 
            // pivotGridField6
            // 
            this.pivotGridField6.Appearance.CellGrandTotal.Options.UseTextOptions = true;
            this.pivotGridField6.Appearance.CellGrandTotal.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.pivotGridField6.Appearance.Header.Options.UseTextOptions = true;
            this.pivotGridField6.Appearance.Header.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.pivotGridField6.Appearance.Value.Options.UseTextOptions = true;
            this.pivotGridField6.Appearance.Value.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.pivotGridField6.Appearance.ValueTotal.Options.UseTextOptions = true;
            this.pivotGridField6.Appearance.ValueTotal.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.pivotGridField6.Area = DevExpress.XtraPivotGrid.PivotArea.DataArea;
            this.pivotGridField6.AreaIndex = 1;
            this.pivotGridField6.Caption = "Importe";
            this.pivotGridField6.Name = "pivotGridField6";
            this.pivotGridField6.TopValueType = DevExpress.XtraPivotGrid.PivotTopValueType.Sum;
            this.pivotGridField6.UnboundExpression = "[PrecioVenta]*[Cantidad]";
            this.pivotGridField6.UnboundFieldName = "pivotGridField6";
            this.pivotGridField6.UnboundType = DevExpress.Data.UnboundColumnType.Decimal;
            this.pivotGridField6.ValueFormat.FormatString = "c2";
            this.pivotGridField6.ValueFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            // 
            // pivotGridField2
            // 
            this.pivotGridField2.Appearance.Header.Options.UseTextOptions = true;
            this.pivotGridField2.Appearance.Header.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.pivotGridField2.Appearance.Value.Options.UseTextOptions = true;
            this.pivotGridField2.Appearance.Value.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.pivotGridField2.Area = DevExpress.XtraPivotGrid.PivotArea.DataArea;
            this.pivotGridField2.AreaIndex = 0;
            this.pivotGridField2.Caption = "Importe Costo";
            this.pivotGridField2.Name = "pivotGridField2";
            this.pivotGridField2.UnboundExpression = "[PrecioCosto]*[Cantidad]";
            this.pivotGridField2.UnboundFieldName = "pivotGridField2";
            this.pivotGridField2.UnboundType = DevExpress.Data.UnboundColumnType.Decimal;
            // 
            // pivotGridField7
            // 
            this.pivotGridField7.Appearance.Header.Options.UseTextOptions = true;
            this.pivotGridField7.Appearance.Header.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.pivotGridField7.Appearance.Value.Options.UseTextOptions = true;
            this.pivotGridField7.Appearance.Value.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.pivotGridField7.Area = DevExpress.XtraPivotGrid.PivotArea.DataArea;
            this.pivotGridField7.AreaIndex = 3;
            this.pivotGridField7.Caption = "Importe Pedido";
            this.pivotGridField7.Name = "pivotGridField7";
            this.pivotGridField7.UnboundExpression = "[PrecioCosto]*[CantidadPedido]";
            this.pivotGridField7.UnboundFieldName = "pivotGridField7";
            this.pivotGridField7.UnboundType = DevExpress.Data.UnboundColumnType.Decimal;
            // 
            // pivotGridField3
            // 
            this.pivotGridField3.Appearance.Header.Options.UseTextOptions = true;
            this.pivotGridField3.Appearance.Header.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.pivotGridField3.Appearance.Value.Options.UseTextOptions = true;
            this.pivotGridField3.Appearance.Value.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.pivotGridField3.Area = DevExpress.XtraPivotGrid.PivotArea.DataArea;
            this.pivotGridField3.AreaIndex = 2;
            this.pivotGridField3.Caption = "Importe Punto Pedido";
            this.pivotGridField3.Name = "pivotGridField3";
            this.pivotGridField3.UnboundExpression = "[PrecioCosto]*[PuntoPedido]";
            this.pivotGridField3.UnboundFieldName = "pivotGridField3";
            this.pivotGridField3.UnboundType = DevExpress.Data.UnboundColumnType.Decimal;
            // 
            // InventarioLayoutMRUEdit
            // 
            this.InventarioLayoutMRUEdit.DContext = null;
            this.InventarioLayoutMRUEdit.EditValue = "";
            this.InventarioLayoutMRUEdit.Location = new System.Drawing.Point(6, 7);
            this.InventarioLayoutMRUEdit.Name = "InventarioLayoutMRUEdit";
            this.InventarioLayoutMRUEdit.PivotControl = null;
            this.InventarioLayoutMRUEdit.Properties.AllowMouseWheel = false;
            this.InventarioLayoutMRUEdit.Properties.AllowNullInput = DevExpress.Utils.DefaultBoolean.False;
            this.InventarioLayoutMRUEdit.Properties.Appearance.Font = new System.Drawing.Font("Arial", 11F);
            this.InventarioLayoutMRUEdit.Properties.Appearance.Options.UseFont = true;
            this.InventarioLayoutMRUEdit.Properties.AppearanceDropDown.Font = new System.Drawing.Font("Arial", 11F);
            this.InventarioLayoutMRUEdit.Properties.AppearanceDropDown.Options.UseFont = true;
            this.InventarioLayoutMRUEdit.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo, "", 20, true, true, false, DevExpress.XtraEditors.ImageLocation.MiddleCenter, null, new DevExpress.Utils.KeyShortcut(System.Windows.Forms.Keys.None), serializableAppearanceObject1, "", null, null, true),
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Redo, "reset", 18, true, true, true, DevExpress.XtraEditors.ImageLocation.MiddleCenter, null, new DevExpress.Utils.KeyShortcut((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.R)), serializableAppearanceObject2, "Restablecer diseño original (Ctrl+R)", null, null, true),
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.OK, "save", 18, true, true, false, DevExpress.XtraEditors.ImageLocation.MiddleCenter, null, new DevExpress.Utils.KeyShortcut((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.G)), serializableAppearanceObject3, "Guardar personalización (Ctrl+G)", null, null, true)});
            this.InventarioLayoutMRUEdit.Properties.CycleOnDblClick = false;
            this.InventarioLayoutMRUEdit.Properties.LookAndFeel.SkinName = "Office 2010 Blue";
            this.InventarioLayoutMRUEdit.Properties.LookAndFeel.UseDefaultLookAndFeel = false;
            this.InventarioLayoutMRUEdit.Properties.MaxLength = 50;
            this.InventarioLayoutMRUEdit.Properties.Sorted = true;
            this.InventarioLayoutMRUEdit.Size = new System.Drawing.Size(481, 24);
            this.InventarioLayoutMRUEdit.TabIndex = 23;
            this.InventarioLayoutMRUEdit.ToolTip = "Personalizaciones al diseño";
            // 
            // RptInventario
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1130, 535);
            this.Controls.Add(this.InventarioPivotGridControl);
            this.Controls.Add(this.radPanel4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "RptInventario";
            this.Text = "Inventarios";
            this.Load += new System.EventHandler(this.RptInventario_Load);
            this.Shown += new System.EventHandler(this.RptInventario_Shown);
            ((System.ComponentModel.ISupportInitialize)(this.radPanel4)).EndInit();
            this.radPanel4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.ImprimirExcelButton)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.InventarioPivotGridControl)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.InventarioLayoutMRUEdit.Properties)).EndInit();
            this.ResumeLayout(false);

            }

        #endregion

        private Telerik.WinControls.UI.RadPanel radPanel4;
        private Telerik.WinControls.UI.RadButton ImprimirExcelButton;
        private DevExpress.XtraPivotGrid.PivotGridControl InventarioPivotGridControl;
        private DevExpress.XtraPivotGrid.PivotGridField fieldArea;
        private DevExpress.XtraPivotGrid.PivotGridField fieldCodigo;
        private DevExpress.XtraPivotGrid.PivotGridField pivotGridField1;
        private DevExpress.XtraPivotGrid.PivotGridField pivotGridField4;
        private DevExpress.XtraPivotGrid.PivotGridField pivotGridField5;
        private DevExpress.XtraPivotGrid.PivotGridField fieldCantidad;
        private DevExpress.XtraPivotGrid.PivotGridField fieldPrecioVenta;
        private DevExpress.XtraPivotGrid.PivotGridField pivotGridField6;
        private DevExpress.XtraPivotGrid.PivotGridField pivotGridField2;
        private DevExpress.XtraPivotGrid.PivotGridField CategoriaField;
        private DevExpress.XtraPivotGrid.PivotGridField CantidadInicialField;
        private DevExpress.XtraPivotGrid.PivotGridField strockMaxField;
        private DevExpress.XtraPivotGrid.PivotGridField stockMinField;
        private DevExpress.XtraPivotGrid.PivotGridField PuntoPedidoField;
        private DevExpress.XtraPivotGrid.PivotGridField CantidadPedidoField;
        private DevExpress.XtraPivotGrid.PivotGridField pivotGridField7;
        private DevExpress.XtraPivotGrid.PivotGridField pivotGridField3;
        private CajaComunWin.Controles.LayoutMRUEdit InventarioLayoutMRUEdit;
        }
    }