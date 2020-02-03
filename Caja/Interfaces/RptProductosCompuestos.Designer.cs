namespace Caja.Interfaces
    {
    partial class RptProductosCompuestos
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
            DevExpress.Utils.SerializableAppearanceObject serializableAppearanceObject1 = new DevExpress.Utils.SerializableAppearanceObject();
            DevExpress.Utils.SerializableAppearanceObject serializableAppearanceObject2 = new DevExpress.Utils.SerializableAppearanceObject();
            DevExpress.Utils.SerializableAppearanceObject serializableAppearanceObject3 = new DevExpress.Utils.SerializableAppearanceObject();
            this.radPanel4 = new Telerik.WinControls.UI.RadPanel();
            this.ImprimirExcelButton = new Telerik.WinControls.UI.RadButton();
            this.CategoriosProductosPivotGridControl = new DevExpress.XtraPivotGrid.PivotGridControl();
            this.productoConformadorBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.pivotGridField1 = new DevExpress.XtraPivotGrid.PivotGridField();
            this.pivotGridField2 = new DevExpress.XtraPivotGrid.PivotGridField();
            this.pivotGridField3 = new DevExpress.XtraPivotGrid.PivotGridField();
            this.pivotGridField4 = new DevExpress.XtraPivotGrid.PivotGridField();
            this.pivotGridField5 = new DevExpress.XtraPivotGrid.PivotGridField();
            this.pivotGridField7 = new DevExpress.XtraPivotGrid.PivotGridField();
            this.pivotGridField6 = new DevExpress.XtraPivotGrid.PivotGridField();
            this.ProdCompuestosLayoutMRUEdit = new CajaComunWin.Controles.LayoutMRUEdit();
            ((System.ComponentModel.ISupportInitialize)(this.radPanel4)).BeginInit();
            this.radPanel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ImprimirExcelButton)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.CategoriosProductosPivotGridControl)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.productoConformadorBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ProdCompuestosLayoutMRUEdit.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // radPanel4
            // 
            this.radPanel4.Controls.Add(this.ProdCompuestosLayoutMRUEdit);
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
            // CategoriosProductosPivotGridControl
            // 
            this.CategoriosProductosPivotGridControl.Appearance.Cell.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.CategoriosProductosPivotGridControl.Appearance.Cell.Options.UseFont = true;
            this.CategoriosProductosPivotGridControl.Appearance.ColumnHeaderArea.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.CategoriosProductosPivotGridControl.Appearance.ColumnHeaderArea.Options.UseFont = true;
            this.CategoriosProductosPivotGridControl.Appearance.ColumnHeaderArea.Options.UseTextOptions = true;
            this.CategoriosProductosPivotGridControl.Appearance.ColumnHeaderArea.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.CategoriosProductosPivotGridControl.Appearance.CustomTotalCell.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.CategoriosProductosPivotGridControl.Appearance.CustomTotalCell.Options.UseFont = true;
            this.CategoriosProductosPivotGridControl.Appearance.DataHeaderArea.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.CategoriosProductosPivotGridControl.Appearance.DataHeaderArea.Options.UseFont = true;
            this.CategoriosProductosPivotGridControl.Appearance.DataHeaderArea.Options.UseTextOptions = true;
            this.CategoriosProductosPivotGridControl.Appearance.DataHeaderArea.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.CategoriosProductosPivotGridControl.Appearance.Empty.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.CategoriosProductosPivotGridControl.Appearance.Empty.Options.UseFont = true;
            this.CategoriosProductosPivotGridControl.Appearance.ExpandButton.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.CategoriosProductosPivotGridControl.Appearance.ExpandButton.Options.UseFont = true;
            this.CategoriosProductosPivotGridControl.Appearance.FieldHeader.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.CategoriosProductosPivotGridControl.Appearance.FieldHeader.Options.UseFont = true;
            this.CategoriosProductosPivotGridControl.Appearance.FieldHeader.Options.UseTextOptions = true;
            this.CategoriosProductosPivotGridControl.Appearance.FieldHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.CategoriosProductosPivotGridControl.Appearance.FieldValue.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.CategoriosProductosPivotGridControl.Appearance.FieldValue.Options.UseFont = true;
            this.CategoriosProductosPivotGridControl.Appearance.FieldValueGrandTotal.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.CategoriosProductosPivotGridControl.Appearance.FieldValueGrandTotal.Options.UseFont = true;
            this.CategoriosProductosPivotGridControl.Appearance.FieldValueGrandTotal.Options.UseTextOptions = true;
            this.CategoriosProductosPivotGridControl.Appearance.FieldValueGrandTotal.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.CategoriosProductosPivotGridControl.Appearance.FieldValueTotal.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.CategoriosProductosPivotGridControl.Appearance.FieldValueTotal.Options.UseFont = true;
            this.CategoriosProductosPivotGridControl.Appearance.FilterHeaderArea.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.CategoriosProductosPivotGridControl.Appearance.FilterHeaderArea.Options.UseFont = true;
            this.CategoriosProductosPivotGridControl.Appearance.FilterSeparator.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.CategoriosProductosPivotGridControl.Appearance.FilterSeparator.Options.UseFont = true;
            this.CategoriosProductosPivotGridControl.Appearance.FocusedCell.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.CategoriosProductosPivotGridControl.Appearance.FocusedCell.Options.UseFont = true;
            this.CategoriosProductosPivotGridControl.Appearance.GrandTotalCell.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.CategoriosProductosPivotGridControl.Appearance.GrandTotalCell.Options.UseFont = true;
            this.CategoriosProductosPivotGridControl.Appearance.HeaderArea.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.CategoriosProductosPivotGridControl.Appearance.HeaderArea.Options.UseFont = true;
            this.CategoriosProductosPivotGridControl.Appearance.HeaderArea.Options.UseTextOptions = true;
            this.CategoriosProductosPivotGridControl.Appearance.HeaderArea.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.CategoriosProductosPivotGridControl.Appearance.HeaderFilterButton.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.CategoriosProductosPivotGridControl.Appearance.HeaderFilterButton.Options.UseFont = true;
            this.CategoriosProductosPivotGridControl.Appearance.HeaderFilterButtonActive.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.CategoriosProductosPivotGridControl.Appearance.HeaderFilterButtonActive.Options.UseFont = true;
            this.CategoriosProductosPivotGridControl.Appearance.HeaderGroupLine.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.CategoriosProductosPivotGridControl.Appearance.HeaderGroupLine.Options.UseFont = true;
            this.CategoriosProductosPivotGridControl.Appearance.Lines.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.CategoriosProductosPivotGridControl.Appearance.Lines.Options.UseFont = true;
            this.CategoriosProductosPivotGridControl.Appearance.PrefilterPanel.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.CategoriosProductosPivotGridControl.Appearance.PrefilterPanel.Options.UseFont = true;
            this.CategoriosProductosPivotGridControl.Appearance.RowHeaderArea.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.CategoriosProductosPivotGridControl.Appearance.RowHeaderArea.Options.UseFont = true;
            this.CategoriosProductosPivotGridControl.Appearance.RowHeaderArea.Options.UseTextOptions = true;
            this.CategoriosProductosPivotGridControl.Appearance.RowHeaderArea.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.CategoriosProductosPivotGridControl.Appearance.SelectedCell.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.CategoriosProductosPivotGridControl.Appearance.SelectedCell.Options.UseFont = true;
            this.CategoriosProductosPivotGridControl.Appearance.TotalCell.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.CategoriosProductosPivotGridControl.Appearance.TotalCell.Options.UseFont = true;
            this.CategoriosProductosPivotGridControl.AppearancePrint.Cell.BackColor = System.Drawing.Color.Transparent;
            this.CategoriosProductosPivotGridControl.AppearancePrint.Cell.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.CategoriosProductosPivotGridControl.AppearancePrint.Cell.Options.UseBackColor = true;
            this.CategoriosProductosPivotGridControl.AppearancePrint.Cell.Options.UseFont = true;
            this.CategoriosProductosPivotGridControl.AppearancePrint.CustomTotalCell.BackColor = System.Drawing.Color.Transparent;
            this.CategoriosProductosPivotGridControl.AppearancePrint.CustomTotalCell.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.CategoriosProductosPivotGridControl.AppearancePrint.CustomTotalCell.Options.UseBackColor = true;
            this.CategoriosProductosPivotGridControl.AppearancePrint.CustomTotalCell.Options.UseFont = true;
            this.CategoriosProductosPivotGridControl.AppearancePrint.FieldHeader.BackColor = System.Drawing.Color.Transparent;
            this.CategoriosProductosPivotGridControl.AppearancePrint.FieldHeader.Font = new System.Drawing.Font("Tahoma", 10.5F, System.Drawing.FontStyle.Bold);
            this.CategoriosProductosPivotGridControl.AppearancePrint.FieldHeader.Options.UseBackColor = true;
            this.CategoriosProductosPivotGridControl.AppearancePrint.FieldHeader.Options.UseFont = true;
            this.CategoriosProductosPivotGridControl.AppearancePrint.FieldValue.BackColor = System.Drawing.Color.Transparent;
            this.CategoriosProductosPivotGridControl.AppearancePrint.FieldValue.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.CategoriosProductosPivotGridControl.AppearancePrint.FieldValue.Options.UseBackColor = true;
            this.CategoriosProductosPivotGridControl.AppearancePrint.FieldValue.Options.UseFont = true;
            this.CategoriosProductosPivotGridControl.AppearancePrint.FieldValueGrandTotal.BackColor = System.Drawing.Color.Transparent;
            this.CategoriosProductosPivotGridControl.AppearancePrint.FieldValueGrandTotal.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.CategoriosProductosPivotGridControl.AppearancePrint.FieldValueGrandTotal.Options.UseBackColor = true;
            this.CategoriosProductosPivotGridControl.AppearancePrint.FieldValueGrandTotal.Options.UseFont = true;
            this.CategoriosProductosPivotGridControl.AppearancePrint.FieldValueGrandTotal.Options.UseTextOptions = true;
            this.CategoriosProductosPivotGridControl.AppearancePrint.FieldValueGrandTotal.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.CategoriosProductosPivotGridControl.AppearancePrint.FieldValueTotal.BackColor = System.Drawing.Color.Transparent;
            this.CategoriosProductosPivotGridControl.AppearancePrint.FieldValueTotal.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.CategoriosProductosPivotGridControl.AppearancePrint.FieldValueTotal.Options.UseBackColor = true;
            this.CategoriosProductosPivotGridControl.AppearancePrint.FieldValueTotal.Options.UseFont = true;
            this.CategoriosProductosPivotGridControl.AppearancePrint.FilterSeparator.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.CategoriosProductosPivotGridControl.AppearancePrint.FilterSeparator.Options.UseFont = true;
            this.CategoriosProductosPivotGridControl.AppearancePrint.GrandTotalCell.BackColor = System.Drawing.Color.Transparent;
            this.CategoriosProductosPivotGridControl.AppearancePrint.GrandTotalCell.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.CategoriosProductosPivotGridControl.AppearancePrint.GrandTotalCell.Options.UseBackColor = true;
            this.CategoriosProductosPivotGridControl.AppearancePrint.GrandTotalCell.Options.UseFont = true;
            this.CategoriosProductosPivotGridControl.AppearancePrint.HeaderGroupLine.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.CategoriosProductosPivotGridControl.AppearancePrint.HeaderGroupLine.Options.UseFont = true;
            this.CategoriosProductosPivotGridControl.AppearancePrint.Lines.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.CategoriosProductosPivotGridControl.AppearancePrint.Lines.Options.UseFont = true;
            this.CategoriosProductosPivotGridControl.AppearancePrint.TotalCell.BackColor = System.Drawing.Color.Transparent;
            this.CategoriosProductosPivotGridControl.AppearancePrint.TotalCell.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.CategoriosProductosPivotGridControl.AppearancePrint.TotalCell.Options.UseBackColor = true;
            this.CategoriosProductosPivotGridControl.AppearancePrint.TotalCell.Options.UseFont = true;
            this.CategoriosProductosPivotGridControl.DataSource = this.productoConformadorBindingSource;
            this.CategoriosProductosPivotGridControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.CategoriosProductosPivotGridControl.Fields.AddRange(new DevExpress.XtraPivotGrid.PivotGridField[] {
            this.pivotGridField1,
            this.pivotGridField2,
            this.pivotGridField3,
            this.pivotGridField4,
            this.pivotGridField5,
            this.pivotGridField7,
            this.pivotGridField6});
            this.CategoriosProductosPivotGridControl.Location = new System.Drawing.Point(0, 38);
            this.CategoriosProductosPivotGridControl.LookAndFeel.SkinName = "Office 2007 Blue";
            this.CategoriosProductosPivotGridControl.LookAndFeel.UseDefaultLookAndFeel = false;
            this.CategoriosProductosPivotGridControl.Margin = new System.Windows.Forms.Padding(4);
            this.CategoriosProductosPivotGridControl.Name = "CategoriosProductosPivotGridControl";
            this.CategoriosProductosPivotGridControl.OptionsCustomization.AllowHideFields = DevExpress.XtraPivotGrid.AllowHideFieldsType.Always;
            this.CategoriosProductosPivotGridControl.OptionsPrint.PrintColumnHeaders = DevExpress.Utils.DefaultBoolean.False;
            this.CategoriosProductosPivotGridControl.OptionsPrint.PrintDataHeaders = DevExpress.Utils.DefaultBoolean.False;
            this.CategoriosProductosPivotGridControl.OptionsPrint.PrintFilterHeaders = DevExpress.Utils.DefaultBoolean.False;
            this.CategoriosProductosPivotGridControl.OptionsPrint.PrintHeadersOnEveryPage = true;
            this.CategoriosProductosPivotGridControl.OptionsPrint.PrintUnusedFilterFields = false;
            this.CategoriosProductosPivotGridControl.OptionsPrint.UsePrintAppearance = true;
            this.CategoriosProductosPivotGridControl.OptionsView.ShowColumnGrandTotalHeader = false;
            this.CategoriosProductosPivotGridControl.OptionsView.ShowColumnGrandTotals = false;
            this.CategoriosProductosPivotGridControl.OptionsView.ShowColumnTotals = false;
            this.CategoriosProductosPivotGridControl.OptionsView.ShowCustomTotalsForSingleValues = true;
            this.CategoriosProductosPivotGridControl.OptionsView.ShowGrandTotalsForSingleValues = true;
            this.CategoriosProductosPivotGridControl.OptionsView.ShowRowGrandTotalHeader = false;
            this.CategoriosProductosPivotGridControl.OptionsView.ShowRowGrandTotals = false;
            this.CategoriosProductosPivotGridControl.OptionsView.ShowRowTotals = false;
            this.CategoriosProductosPivotGridControl.OptionsView.ShowTotalsForSingleValues = true;
            this.CategoriosProductosPivotGridControl.Size = new System.Drawing.Size(1130, 497);
            this.CategoriosProductosPivotGridControl.TabIndex = 9;
            this.CategoriosProductosPivotGridControl.PopupMenuShowing += new DevExpress.XtraPivotGrid.PopupMenuShowingEventHandler(this.CategoriosProductosPivotGridControl_PopupMenuShowing);
            // 
            // productoConformadorBindingSource
            // 
            this.productoConformadorBindingSource.DataSource = typeof(CajaComun.Datos.ProductoConformador);
            // 
            // pivotGridField1
            // 
            this.pivotGridField1.Area = DevExpress.XtraPivotGrid.PivotArea.RowArea;
            this.pivotGridField1.AreaIndex = 0;
            this.pivotGridField1.Caption = "Categoría";
            this.pivotGridField1.FieldName = "ProductoPadre.Categoria.Nombre";
            this.pivotGridField1.Name = "pivotGridField1";
            // 
            // pivotGridField2
            // 
            this.pivotGridField2.Area = DevExpress.XtraPivotGrid.PivotArea.RowArea;
            this.pivotGridField2.AreaIndex = 1;
            this.pivotGridField2.Caption = "Producto";
            this.pivotGridField2.FieldName = "ProductoPadre.Codigo";
            this.pivotGridField2.Name = "pivotGridField2";
            // 
            // pivotGridField3
            // 
            this.pivotGridField3.Area = DevExpress.XtraPivotGrid.PivotArea.RowArea;
            this.pivotGridField3.AreaIndex = 2;
            this.pivotGridField3.Caption = "Nombre Producto";
            this.pivotGridField3.FieldName = "ProductoPadre.Nombre";
            this.pivotGridField3.Name = "pivotGridField3";
            // 
            // pivotGridField4
            // 
            this.pivotGridField4.Area = DevExpress.XtraPivotGrid.PivotArea.RowArea;
            this.pivotGridField4.AreaIndex = 3;
            this.pivotGridField4.Caption = "Componente";
            this.pivotGridField4.FieldName = "ProductoPrimario.Codigo";
            this.pivotGridField4.Name = "pivotGridField4";
            // 
            // pivotGridField5
            // 
            this.pivotGridField5.Area = DevExpress.XtraPivotGrid.PivotArea.RowArea;
            this.pivotGridField5.AreaIndex = 4;
            this.pivotGridField5.Caption = "Nombre Componente";
            this.pivotGridField5.FieldName = "ProductoPrimario.Nombre";
            this.pivotGridField5.Name = "pivotGridField5";
            // 
            // pivotGridField7
            // 
            this.pivotGridField7.Area = DevExpress.XtraPivotGrid.PivotArea.RowArea;
            this.pivotGridField7.AreaIndex = 5;
            this.pivotGridField7.Caption = "UM";
            this.pivotGridField7.FieldName = "UnidadMedida.Abreviatura";
            this.pivotGridField7.Name = "pivotGridField7";
            // 
            // pivotGridField6
            // 
            this.pivotGridField6.Area = DevExpress.XtraPivotGrid.PivotArea.DataArea;
            this.pivotGridField6.AreaIndex = 0;
            this.pivotGridField6.Caption = "Cantidad";
            this.pivotGridField6.CellFormat.FormatString = "0.00";
            this.pivotGridField6.CellFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.pivotGridField6.FieldName = "Cantidad";
            this.pivotGridField6.Name = "pivotGridField6";
            this.pivotGridField6.TotalCellFormat.FormatString = "0.00";
            this.pivotGridField6.TotalCellFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.pivotGridField6.TotalValueFormat.FormatString = "0.00";
            this.pivotGridField6.TotalValueFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.pivotGridField6.ValueFormat.FormatString = "0.00";
            this.pivotGridField6.ValueFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            // 
            // ProdCompuestosLayoutMRUEdit
            // 
            this.ProdCompuestosLayoutMRUEdit.DContext = null;
            this.ProdCompuestosLayoutMRUEdit.EditValue = "";
            this.ProdCompuestosLayoutMRUEdit.Location = new System.Drawing.Point(8, 7);
            this.ProdCompuestosLayoutMRUEdit.Name = "ProdCompuestosLayoutMRUEdit";
            this.ProdCompuestosLayoutMRUEdit.PivotControl = null;
            this.ProdCompuestosLayoutMRUEdit.Properties.AllowMouseWheel = false;
            this.ProdCompuestosLayoutMRUEdit.Properties.AllowNullInput = DevExpress.Utils.DefaultBoolean.False;
            this.ProdCompuestosLayoutMRUEdit.Properties.Appearance.Font = new System.Drawing.Font("Arial", 11F);
            this.ProdCompuestosLayoutMRUEdit.Properties.Appearance.Options.UseFont = true;
            this.ProdCompuestosLayoutMRUEdit.Properties.AppearanceDropDown.Font = new System.Drawing.Font("Arial", 11F);
            this.ProdCompuestosLayoutMRUEdit.Properties.AppearanceDropDown.Options.UseFont = true;
            this.ProdCompuestosLayoutMRUEdit.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo, "", 20, true, true, false, DevExpress.XtraEditors.ImageLocation.MiddleCenter, null, new DevExpress.Utils.KeyShortcut(System.Windows.Forms.Keys.None), serializableAppearanceObject1, "", null, null, true),
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Redo, "reset", 18, true, true, true, DevExpress.XtraEditors.ImageLocation.MiddleCenter, null, new DevExpress.Utils.KeyShortcut((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.R)), serializableAppearanceObject2, "Restablecer diseño original (Ctrl+R)", null, null, true),
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.OK, "save", 18, true, true, false, DevExpress.XtraEditors.ImageLocation.MiddleCenter, null, new DevExpress.Utils.KeyShortcut((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.G)), serializableAppearanceObject3, "Guardar personalización (Ctrl+G)", null, null, true)});
            this.ProdCompuestosLayoutMRUEdit.Properties.CycleOnDblClick = false;
            this.ProdCompuestosLayoutMRUEdit.Properties.LookAndFeel.SkinName = "Office 2010 Blue";
            this.ProdCompuestosLayoutMRUEdit.Properties.LookAndFeel.UseDefaultLookAndFeel = false;
            this.ProdCompuestosLayoutMRUEdit.Properties.MaxLength = 50;
            this.ProdCompuestosLayoutMRUEdit.Properties.Sorted = true;
            this.ProdCompuestosLayoutMRUEdit.Size = new System.Drawing.Size(481, 24);
            this.ProdCompuestosLayoutMRUEdit.TabIndex = 24;
            this.ProdCompuestosLayoutMRUEdit.ToolTip = "Personalizaciones al diseño";
            // 
            // RptProductosCompuestos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1130, 535);
            this.Controls.Add(this.CategoriosProductosPivotGridControl);
            this.Controls.Add(this.radPanel4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "RptProductosCompuestos";
            this.Text = "Productos Compuestos";
            this.Load += new System.EventHandler(this.RptInventario_Load);
            this.Shown += new System.EventHandler(this.RptProductosCompuestos_Shown);
            ((System.ComponentModel.ISupportInitialize)(this.radPanel4)).EndInit();
            this.radPanel4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.ImprimirExcelButton)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.CategoriosProductosPivotGridControl)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.productoConformadorBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ProdCompuestosLayoutMRUEdit.Properties)).EndInit();
            this.ResumeLayout(false);

            }

        #endregion

        private Telerik.WinControls.UI.RadPanel radPanel4;
        private Telerik.WinControls.UI.RadButton ImprimirExcelButton;
        private DevExpress.XtraPivotGrid.PivotGridControl CategoriosProductosPivotGridControl;
        private System.Windows.Forms.BindingSource productoConformadorBindingSource;
        private DevExpress.XtraPivotGrid.PivotGridField pivotGridField1;
        private DevExpress.XtraPivotGrid.PivotGridField pivotGridField2;
        private DevExpress.XtraPivotGrid.PivotGridField pivotGridField3;
        private DevExpress.XtraPivotGrid.PivotGridField pivotGridField4;
        private DevExpress.XtraPivotGrid.PivotGridField pivotGridField5;
        private DevExpress.XtraPivotGrid.PivotGridField pivotGridField6;
        private DevExpress.XtraPivotGrid.PivotGridField pivotGridField7;
        private CajaComunWin.Controles.LayoutMRUEdit ProdCompuestosLayoutMRUEdit;
        }
    }