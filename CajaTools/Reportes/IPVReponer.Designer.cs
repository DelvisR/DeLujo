using CajaComunWin.Controles;

namespace CajaTools.Reportes
{
    partial class IPVReponer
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(IPVReponer));
            DevExpress.Utils.SerializableAppearanceObject serializableAppearanceObject1 = new DevExpress.Utils.SerializableAppearanceObject();
            DevExpress.Utils.SerializableAppearanceObject serializableAppearanceObject2 = new DevExpress.Utils.SerializableAppearanceObject();
            DevExpress.Utils.SerializableAppearanceObject serializableAppearanceObject3 = new DevExpress.Utils.SerializableAppearanceObject();
            DevExpress.XtraPivotGrid.PivotGridStyleFormatCondition pivotGridStyleFormatCondition1 = new DevExpress.XtraPivotGrid.PivotGridStyleFormatCondition();
            DevExpress.XtraPivotGrid.PivotGridStyleFormatCondition pivotGridStyleFormatCondition2 = new DevExpress.XtraPivotGrid.PivotGridStyleFormatCondition();
            this.cantidadField = new DevExpress.XtraPivotGrid.PivotGridField();
            this.CajaPrintingSystem = new DevExpress.XtraPrinting.PrintingSystem();
            this.CajaPrintableComponentLink = new DevExpress.XtraPrinting.PrintableComponentLink();
            this.radPanel5 = new Telerik.WinControls.UI.RadPanel();
            this.ReponerButton = new Telerik.WinControls.UI.RadButton();
            this.IPVReponerLayoutMRUEdit = new CajaComunWin.Controles.LayoutMRUEdit();
            this.ImprimirExcelButton = new Telerik.WinControls.UI.RadButton();
            this.DLUtilIPVReponerPivotGridControl = new CajaComunWin.Controles.CajaPivotGridControl();
            this.fieldArea = new DevExpress.XtraPivotGrid.PivotGridField();
            this.fieldCategoria = new DevExpress.XtraPivotGrid.PivotGridField();
            this.fieldCodigo = new DevExpress.XtraPivotGrid.PivotGridField();
            this.pivotGridField1 = new DevExpress.XtraPivotGrid.PivotGridField();
            this.pivotGridField4 = new DevExpress.XtraPivotGrid.PivotGridField();
            this.pivotGridField5 = new DevExpress.XtraPivotGrid.PivotGridField();
            this.OrdenpivotGridField = new DevExpress.XtraPivotGrid.PivotGridField();
            this.movimientoField = new DevExpress.XtraPivotGrid.PivotGridField();
            this.ReponerBindingSource = new System.Windows.Forms.BindingSource();
            ((System.ComponentModel.ISupportInitialize)(this.CajaPrintingSystem)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radPanel5)).BeginInit();
            this.radPanel5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ReponerButton)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.IPVReponerLayoutMRUEdit.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ImprimirExcelButton)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.DLUtilIPVReponerPivotGridControl)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ReponerBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // cantidadField
            // 
            this.cantidadField.Area = DevExpress.XtraPivotGrid.PivotArea.DataArea;
            this.cantidadField.AreaIndex = 0;
            this.cantidadField.Caption = "Cantidad";
            this.cantidadField.CellFormat.FormatString = "0.00###;0.00###;\'\'";
            this.cantidadField.CellFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.cantidadField.FieldName = "Cantidad";
            this.cantidadField.GrandTotalCellFormat.FormatString = "0.00###;0.00###;\'\'";
            this.cantidadField.GrandTotalCellFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.cantidadField.Name = "cantidadField";
            this.cantidadField.Options.AllowSort = DevExpress.Utils.DefaultBoolean.True;
            this.cantidadField.Options.AllowSortBySummary = DevExpress.Utils.DefaultBoolean.True;
            this.cantidadField.TotalCellFormat.FormatString = "0.00###;0.00###;\'\'";
            this.cantidadField.TotalCellFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.cantidadField.TotalValueFormat.FormatString = "0.00###;0.00###;\'\'";
            this.cantidadField.TotalValueFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.cantidadField.ValueFormat.FormatString = "0.00###;0.00###;\'\'";
            this.cantidadField.ValueFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            // 
            // CajaPrintingSystem
            // 
            this.CajaPrintingSystem.Links.AddRange(new object[] {
            this.CajaPrintableComponentLink});
            // 
            // CajaPrintableComponentLink
            // 
            this.CajaPrintableComponentLink.PrintingSystemBase = this.CajaPrintingSystem;
            // 
            // radPanel5
            // 
            this.radPanel5.Controls.Add(this.ReponerButton);
            this.radPanel5.Controls.Add(this.IPVReponerLayoutMRUEdit);
            this.radPanel5.Controls.Add(this.ImprimirExcelButton);
            this.radPanel5.Dock = System.Windows.Forms.DockStyle.Top;
            this.radPanel5.Location = new System.Drawing.Point(0, 0);
            this.radPanel5.Name = "radPanel5";
            this.radPanel5.Size = new System.Drawing.Size(1041, 40);
            this.radPanel5.TabIndex = 11;
            // 
            // ReponerButton
            // 
            this.ReponerButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.ReponerButton.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ReponerButton.Image = ((System.Drawing.Image)(resources.GetObject("ReponerButton.Image")));
            this.ReponerButton.Location = new System.Drawing.Point(924, 4);
            this.ReponerButton.Name = "ReponerButton";
            this.ReponerButton.Size = new System.Drawing.Size(105, 31);
            this.ReponerButton.TabIndex = 8;
            this.ReponerButton.Tag = "";
            this.ReponerButton.Text = "&Reposición";
            this.ReponerButton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.ReponerButton.Click += new System.EventHandler(this.ReponerButton_Click);
            // 
            // IPVReponerLayoutMRUEdit
            // 
            this.IPVReponerLayoutMRUEdit.DContext = null;
            this.IPVReponerLayoutMRUEdit.EditValue = "";
            this.IPVReponerLayoutMRUEdit.Location = new System.Drawing.Point(7, 7);
            this.IPVReponerLayoutMRUEdit.Name = "IPVReponerLayoutMRUEdit";
            this.IPVReponerLayoutMRUEdit.PivotControl = null;
            this.IPVReponerLayoutMRUEdit.Properties.AllowMouseWheel = false;
            this.IPVReponerLayoutMRUEdit.Properties.AllowNullInput = DevExpress.Utils.DefaultBoolean.False;
            this.IPVReponerLayoutMRUEdit.Properties.Appearance.Font = new System.Drawing.Font("Arial", 11F);
            this.IPVReponerLayoutMRUEdit.Properties.Appearance.Options.UseFont = true;
            this.IPVReponerLayoutMRUEdit.Properties.AppearanceDropDown.Font = new System.Drawing.Font("Arial", 11F);
            this.IPVReponerLayoutMRUEdit.Properties.AppearanceDropDown.Options.UseFont = true;
            this.IPVReponerLayoutMRUEdit.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo, "", 20, true, true, false, DevExpress.XtraEditors.ImageLocation.MiddleCenter, null, new DevExpress.Utils.KeyShortcut(System.Windows.Forms.Keys.None), serializableAppearanceObject1, "", null, null, true),
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Redo, "reset", 18, true, true, true, DevExpress.XtraEditors.ImageLocation.MiddleCenter, null, new DevExpress.Utils.KeyShortcut((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.R)), serializableAppearanceObject2, "Restablecer diseño original (Ctrl+R)", null, null, true),
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.OK, "save", 18, true, true, false, DevExpress.XtraEditors.ImageLocation.MiddleCenter, null, new DevExpress.Utils.KeyShortcut((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.G)), serializableAppearanceObject3, "Guardar personalización (Ctrl+G)", null, null, true)});
            this.IPVReponerLayoutMRUEdit.Properties.CycleOnDblClick = false;
            this.IPVReponerLayoutMRUEdit.Properties.LookAndFeel.SkinName = "Office 2010 Blue";
            this.IPVReponerLayoutMRUEdit.Properties.LookAndFeel.UseDefaultLookAndFeel = false;
            this.IPVReponerLayoutMRUEdit.Properties.MaxLength = 50;
            this.IPVReponerLayoutMRUEdit.Properties.Sorted = true;
            this.IPVReponerLayoutMRUEdit.Size = new System.Drawing.Size(400, 24);
            this.IPVReponerLayoutMRUEdit.TabIndex = 5;
            this.IPVReponerLayoutMRUEdit.ToolTip = "Personalizaciones al diseño";
            // 
            // ImprimirExcelButton
            // 
            this.ImprimirExcelButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.ImprimirExcelButton.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ImprimirExcelButton.Image = ((System.Drawing.Image)(resources.GetObject("ImprimirExcelButton.Image")));
            this.ImprimirExcelButton.Location = new System.Drawing.Point(854, 4);
            this.ImprimirExcelButton.Name = "ImprimirExcelButton";
            this.ImprimirExcelButton.Size = new System.Drawing.Size(58, 31);
            this.ImprimirExcelButton.TabIndex = 6;
            this.ImprimirExcelButton.Tag = "";
            this.ImprimirExcelButton.Text = "&Ver";
            this.ImprimirExcelButton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.ImprimirExcelButton.Click += new System.EventHandler(this.ImprimirExcelButton_Click);
            // 
            // DLUtilIPVReponerPivotGridControl
            // 
            this.DLUtilIPVReponerPivotGridControl.Appearance.Cell.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.DLUtilIPVReponerPivotGridControl.Appearance.Cell.Options.UseFont = true;
            this.DLUtilIPVReponerPivotGridControl.Appearance.ColumnHeaderArea.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.DLUtilIPVReponerPivotGridControl.Appearance.ColumnHeaderArea.Options.UseFont = true;
            this.DLUtilIPVReponerPivotGridControl.Appearance.ColumnHeaderArea.Options.UseTextOptions = true;
            this.DLUtilIPVReponerPivotGridControl.Appearance.ColumnHeaderArea.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.DLUtilIPVReponerPivotGridControl.Appearance.CustomTotalCell.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.DLUtilIPVReponerPivotGridControl.Appearance.CustomTotalCell.Options.UseFont = true;
            this.DLUtilIPVReponerPivotGridControl.Appearance.DataHeaderArea.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.DLUtilIPVReponerPivotGridControl.Appearance.DataHeaderArea.Options.UseFont = true;
            this.DLUtilIPVReponerPivotGridControl.Appearance.DataHeaderArea.Options.UseTextOptions = true;
            this.DLUtilIPVReponerPivotGridControl.Appearance.DataHeaderArea.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.DLUtilIPVReponerPivotGridControl.Appearance.Empty.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.DLUtilIPVReponerPivotGridControl.Appearance.Empty.Options.UseFont = true;
            this.DLUtilIPVReponerPivotGridControl.Appearance.ExpandButton.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.DLUtilIPVReponerPivotGridControl.Appearance.ExpandButton.Options.UseFont = true;
            this.DLUtilIPVReponerPivotGridControl.Appearance.FieldHeader.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.DLUtilIPVReponerPivotGridControl.Appearance.FieldHeader.Options.UseFont = true;
            this.DLUtilIPVReponerPivotGridControl.Appearance.FieldHeader.Options.UseTextOptions = true;
            this.DLUtilIPVReponerPivotGridControl.Appearance.FieldHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.DLUtilIPVReponerPivotGridControl.Appearance.FieldValue.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.DLUtilIPVReponerPivotGridControl.Appearance.FieldValue.Options.UseFont = true;
            this.DLUtilIPVReponerPivotGridControl.Appearance.FieldValueGrandTotal.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.DLUtilIPVReponerPivotGridControl.Appearance.FieldValueGrandTotal.Options.UseFont = true;
            this.DLUtilIPVReponerPivotGridControl.Appearance.FieldValueGrandTotal.Options.UseTextOptions = true;
            this.DLUtilIPVReponerPivotGridControl.Appearance.FieldValueGrandTotal.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.DLUtilIPVReponerPivotGridControl.Appearance.FieldValueTotal.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.DLUtilIPVReponerPivotGridControl.Appearance.FieldValueTotal.Options.UseFont = true;
            this.DLUtilIPVReponerPivotGridControl.Appearance.FilterHeaderArea.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.DLUtilIPVReponerPivotGridControl.Appearance.FilterHeaderArea.Options.UseFont = true;
            this.DLUtilIPVReponerPivotGridControl.Appearance.FilterSeparator.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.DLUtilIPVReponerPivotGridControl.Appearance.FilterSeparator.Options.UseFont = true;
            this.DLUtilIPVReponerPivotGridControl.Appearance.FocusedCell.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.DLUtilIPVReponerPivotGridControl.Appearance.FocusedCell.Options.UseFont = true;
            this.DLUtilIPVReponerPivotGridControl.Appearance.GrandTotalCell.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.DLUtilIPVReponerPivotGridControl.Appearance.GrandTotalCell.Options.UseFont = true;
            this.DLUtilIPVReponerPivotGridControl.Appearance.HeaderArea.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.DLUtilIPVReponerPivotGridControl.Appearance.HeaderArea.Options.UseFont = true;
            this.DLUtilIPVReponerPivotGridControl.Appearance.HeaderArea.Options.UseTextOptions = true;
            this.DLUtilIPVReponerPivotGridControl.Appearance.HeaderArea.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.DLUtilIPVReponerPivotGridControl.Appearance.HeaderFilterButton.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.DLUtilIPVReponerPivotGridControl.Appearance.HeaderFilterButton.Options.UseFont = true;
            this.DLUtilIPVReponerPivotGridControl.Appearance.HeaderFilterButtonActive.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.DLUtilIPVReponerPivotGridControl.Appearance.HeaderFilterButtonActive.Options.UseFont = true;
            this.DLUtilIPVReponerPivotGridControl.Appearance.HeaderGroupLine.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.DLUtilIPVReponerPivotGridControl.Appearance.HeaderGroupLine.Options.UseFont = true;
            this.DLUtilIPVReponerPivotGridControl.Appearance.Lines.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.DLUtilIPVReponerPivotGridControl.Appearance.Lines.Options.UseFont = true;
            this.DLUtilIPVReponerPivotGridControl.Appearance.PrefilterPanel.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.DLUtilIPVReponerPivotGridControl.Appearance.PrefilterPanel.Options.UseFont = true;
            this.DLUtilIPVReponerPivotGridControl.Appearance.RowHeaderArea.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.DLUtilIPVReponerPivotGridControl.Appearance.RowHeaderArea.Options.UseFont = true;
            this.DLUtilIPVReponerPivotGridControl.Appearance.RowHeaderArea.Options.UseTextOptions = true;
            this.DLUtilIPVReponerPivotGridControl.Appearance.RowHeaderArea.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.DLUtilIPVReponerPivotGridControl.Appearance.SelectedCell.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.DLUtilIPVReponerPivotGridControl.Appearance.SelectedCell.Options.UseFont = true;
            this.DLUtilIPVReponerPivotGridControl.Appearance.TotalCell.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.DLUtilIPVReponerPivotGridControl.Appearance.TotalCell.Options.UseFont = true;
            this.DLUtilIPVReponerPivotGridControl.AppearancePrint.Cell.BackColor = System.Drawing.Color.Transparent;
            this.DLUtilIPVReponerPivotGridControl.AppearancePrint.Cell.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.DLUtilIPVReponerPivotGridControl.AppearancePrint.Cell.Options.UseBackColor = true;
            this.DLUtilIPVReponerPivotGridControl.AppearancePrint.Cell.Options.UseFont = true;
            this.DLUtilIPVReponerPivotGridControl.AppearancePrint.CustomTotalCell.BackColor = System.Drawing.Color.Transparent;
            this.DLUtilIPVReponerPivotGridControl.AppearancePrint.CustomTotalCell.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.DLUtilIPVReponerPivotGridControl.AppearancePrint.CustomTotalCell.Options.UseBackColor = true;
            this.DLUtilIPVReponerPivotGridControl.AppearancePrint.CustomTotalCell.Options.UseFont = true;
            this.DLUtilIPVReponerPivotGridControl.AppearancePrint.FieldHeader.BackColor = System.Drawing.Color.Transparent;
            this.DLUtilIPVReponerPivotGridControl.AppearancePrint.FieldHeader.Font = new System.Drawing.Font("Tahoma", 10.5F, System.Drawing.FontStyle.Bold);
            this.DLUtilIPVReponerPivotGridControl.AppearancePrint.FieldHeader.Options.UseBackColor = true;
            this.DLUtilIPVReponerPivotGridControl.AppearancePrint.FieldHeader.Options.UseFont = true;
            this.DLUtilIPVReponerPivotGridControl.AppearancePrint.FieldValue.BackColor = System.Drawing.Color.Transparent;
            this.DLUtilIPVReponerPivotGridControl.AppearancePrint.FieldValue.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.DLUtilIPVReponerPivotGridControl.AppearancePrint.FieldValue.Options.UseBackColor = true;
            this.DLUtilIPVReponerPivotGridControl.AppearancePrint.FieldValue.Options.UseFont = true;
            this.DLUtilIPVReponerPivotGridControl.AppearancePrint.FieldValueGrandTotal.BackColor = System.Drawing.Color.Transparent;
            this.DLUtilIPVReponerPivotGridControl.AppearancePrint.FieldValueGrandTotal.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.DLUtilIPVReponerPivotGridControl.AppearancePrint.FieldValueGrandTotal.Options.UseBackColor = true;
            this.DLUtilIPVReponerPivotGridControl.AppearancePrint.FieldValueGrandTotal.Options.UseFont = true;
            this.DLUtilIPVReponerPivotGridControl.AppearancePrint.FieldValueGrandTotal.Options.UseTextOptions = true;
            this.DLUtilIPVReponerPivotGridControl.AppearancePrint.FieldValueGrandTotal.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.DLUtilIPVReponerPivotGridControl.AppearancePrint.FieldValueTotal.BackColor = System.Drawing.Color.Transparent;
            this.DLUtilIPVReponerPivotGridControl.AppearancePrint.FieldValueTotal.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.DLUtilIPVReponerPivotGridControl.AppearancePrint.FieldValueTotal.Options.UseBackColor = true;
            this.DLUtilIPVReponerPivotGridControl.AppearancePrint.FieldValueTotal.Options.UseFont = true;
            this.DLUtilIPVReponerPivotGridControl.AppearancePrint.FilterSeparator.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.DLUtilIPVReponerPivotGridControl.AppearancePrint.FilterSeparator.Options.UseFont = true;
            this.DLUtilIPVReponerPivotGridControl.AppearancePrint.GrandTotalCell.BackColor = System.Drawing.Color.Transparent;
            this.DLUtilIPVReponerPivotGridControl.AppearancePrint.GrandTotalCell.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.DLUtilIPVReponerPivotGridControl.AppearancePrint.GrandTotalCell.Options.UseBackColor = true;
            this.DLUtilIPVReponerPivotGridControl.AppearancePrint.GrandTotalCell.Options.UseFont = true;
            this.DLUtilIPVReponerPivotGridControl.AppearancePrint.HeaderGroupLine.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.DLUtilIPVReponerPivotGridControl.AppearancePrint.HeaderGroupLine.Options.UseFont = true;
            this.DLUtilIPVReponerPivotGridControl.AppearancePrint.Lines.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.DLUtilIPVReponerPivotGridControl.AppearancePrint.Lines.Options.UseFont = true;
            this.DLUtilIPVReponerPivotGridControl.AppearancePrint.TotalCell.BackColor = System.Drawing.Color.Transparent;
            this.DLUtilIPVReponerPivotGridControl.AppearancePrint.TotalCell.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.DLUtilIPVReponerPivotGridControl.AppearancePrint.TotalCell.Options.UseBackColor = true;
            this.DLUtilIPVReponerPivotGridControl.AppearancePrint.TotalCell.Options.UseFont = true;
            this.DLUtilIPVReponerPivotGridControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.DLUtilIPVReponerPivotGridControl.Fields.AddRange(new DevExpress.XtraPivotGrid.PivotGridField[] {
            this.fieldArea,
            this.fieldCategoria,
            this.fieldCodigo,
            this.pivotGridField1,
            this.pivotGridField4,
            this.pivotGridField5,
            this.OrdenpivotGridField,
            this.movimientoField,
            this.cantidadField});
            pivotGridStyleFormatCondition1.Appearance.Font = new System.Drawing.Font("Tahoma", 10.5F);
            pivotGridStyleFormatCondition1.Appearance.ForeColor = System.Drawing.Color.Red;
            pivotGridStyleFormatCondition1.Appearance.Options.UseFont = true;
            pivotGridStyleFormatCondition1.Appearance.Options.UseForeColor = true;
            pivotGridStyleFormatCondition1.ApplyToCell = false;
            pivotGridStyleFormatCondition1.ApplyToCustomTotalCell = false;
            pivotGridStyleFormatCondition1.ApplyToTotalCell = false;
            pivotGridStyleFormatCondition1.Condition = DevExpress.XtraGrid.FormatConditionEnum.Less;
            pivotGridStyleFormatCondition1.Field = this.cantidadField;
            pivotGridStyleFormatCondition1.FieldName = "cantidadField";
            pivotGridStyleFormatCondition1.Value1 = new decimal(new int[] {
            0,
            0,
            0,
            0});
            pivotGridStyleFormatCondition2.Appearance.Font = new System.Drawing.Font("Tahoma", 10.5F);
            pivotGridStyleFormatCondition2.Appearance.ForeColor = System.Drawing.Color.Red;
            pivotGridStyleFormatCondition2.Appearance.Options.UseFont = true;
            pivotGridStyleFormatCondition2.Appearance.Options.UseForeColor = true;
            pivotGridStyleFormatCondition2.Condition = DevExpress.XtraGrid.FormatConditionEnum.Expression;
            pivotGridStyleFormatCondition2.Expression = "([Orden] == 0 And  [Cantidad]   <   0)  Or ([Orden] == 1 And  [Cantidad]    <   0" +
    ")  Or ([Orden] == 2 And  [Cantidad]   <  0) Or ([Orden] == 3 And  [Cantidad]   >" +
    "  0)";
            pivotGridStyleFormatCondition2.Field = this.cantidadField;
            pivotGridStyleFormatCondition2.FieldName = "cantidadField";
            this.DLUtilIPVReponerPivotGridControl.FormatConditions.AddRange(new DevExpress.XtraPivotGrid.PivotGridStyleFormatCondition[] {
            pivotGridStyleFormatCondition1,
            pivotGridStyleFormatCondition2});
            this.DLUtilIPVReponerPivotGridControl.Location = new System.Drawing.Point(0, 40);
            this.DLUtilIPVReponerPivotGridControl.LookAndFeel.SkinName = "Caramel";
            this.DLUtilIPVReponerPivotGridControl.LookAndFeel.UseDefaultLookAndFeel = false;
            this.DLUtilIPVReponerPivotGridControl.Margin = new System.Windows.Forms.Padding(4);
            this.DLUtilIPVReponerPivotGridControl.Name = "DLUtilIPVReponerPivotGridControl";
            this.DLUtilIPVReponerPivotGridControl.OptionsBehavior.HorizontalScrolling = DevExpress.XtraPivotGrid.PivotGridScrolling.Control;
            this.DLUtilIPVReponerPivotGridControl.OptionsCustomization.AllowHideFields = DevExpress.XtraPivotGrid.AllowHideFieldsType.Always;
            this.DLUtilIPVReponerPivotGridControl.OptionsPrint.PrintColumnHeaders = DevExpress.Utils.DefaultBoolean.False;
            this.DLUtilIPVReponerPivotGridControl.OptionsPrint.PrintDataHeaders = DevExpress.Utils.DefaultBoolean.False;
            this.DLUtilIPVReponerPivotGridControl.OptionsPrint.PrintFilterHeaders = DevExpress.Utils.DefaultBoolean.False;
            this.DLUtilIPVReponerPivotGridControl.OptionsPrint.PrintHeadersOnEveryPage = true;
            this.DLUtilIPVReponerPivotGridControl.OptionsPrint.PrintUnusedFilterFields = false;
            this.DLUtilIPVReponerPivotGridControl.OptionsPrint.UsePrintAppearance = true;
            this.DLUtilIPVReponerPivotGridControl.OptionsView.ShowRowGrandTotalHeader = false;
            this.DLUtilIPVReponerPivotGridControl.OptionsView.ShowRowGrandTotals = false;
            this.DLUtilIPVReponerPivotGridControl.OptionsView.ShowRowTotals = false;
            this.DLUtilIPVReponerPivotGridControl.Size = new System.Drawing.Size(1041, 383);
            this.DLUtilIPVReponerPivotGridControl.TabIndex = 23;
            // 
            // fieldArea
            // 
            this.fieldArea.Area = DevExpress.XtraPivotGrid.PivotArea.RowArea;
            this.fieldArea.AreaIndex = 0;
            this.fieldArea.Caption = "Área";
            this.fieldArea.FieldName = "Area";
            this.fieldArea.Name = "fieldArea";
            // 
            // fieldCategoria
            // 
            this.fieldCategoria.Area = DevExpress.XtraPivotGrid.PivotArea.RowArea;
            this.fieldCategoria.AreaIndex = 1;
            this.fieldCategoria.Caption = "Categoría";
            this.fieldCategoria.FieldName = "Categoria";
            this.fieldCategoria.Name = "fieldCategoria";
            // 
            // fieldCodigo
            // 
            this.fieldCodigo.Area = DevExpress.XtraPivotGrid.PivotArea.RowArea;
            this.fieldCodigo.AreaIndex = 2;
            this.fieldCodigo.Caption = "Código";
            this.fieldCodigo.FieldName = "Codigo";
            this.fieldCodigo.Name = "fieldCodigo";
            // 
            // pivotGridField1
            // 
            this.pivotGridField1.Area = DevExpress.XtraPivotGrid.PivotArea.RowArea;
            this.pivotGridField1.AreaIndex = 3;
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
            this.pivotGridField4.AreaIndex = 4;
            this.pivotGridField4.Caption = "U/M";
            this.pivotGridField4.FieldName = "UM";
            this.pivotGridField4.MinWidth = 60;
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
            this.pivotGridField5.CellFormat.FormatString = "0.00000";
            this.pivotGridField5.CellFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.pivotGridField5.FieldName = "PrecioCosto";
            this.pivotGridField5.GrandTotalCellFormat.FormatString = "0.00000";
            this.pivotGridField5.GrandTotalCellFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.pivotGridField5.Name = "pivotGridField5";
            this.pivotGridField5.SortOrder = DevExpress.XtraPivotGrid.PivotSortOrder.Descending;
            this.pivotGridField5.TotalCellFormat.FormatString = "0.00000";
            this.pivotGridField5.TotalCellFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.pivotGridField5.TotalsVisibility = DevExpress.XtraPivotGrid.PivotTotalsVisibility.None;
            this.pivotGridField5.TotalValueFormat.FormatString = "0.00000";
            this.pivotGridField5.TotalValueFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.pivotGridField5.ValueFormat.FormatString = "0.00000";
            this.pivotGridField5.ValueFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            // 
            // OrdenpivotGridField
            // 
            this.OrdenpivotGridField.AllowedAreas = DevExpress.XtraPivotGrid.PivotGridAllowedAreas.ColumnArea;
            this.OrdenpivotGridField.Area = DevExpress.XtraPivotGrid.PivotArea.ColumnArea;
            this.OrdenpivotGridField.AreaIndex = 0;
            this.OrdenpivotGridField.CellFormat.FormatString = "\'\'";
            this.OrdenpivotGridField.CellFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.OrdenpivotGridField.FieldName = "Orden";
            this.OrdenpivotGridField.GrandTotalCellFormat.FormatString = "\'\'";
            this.OrdenpivotGridField.GrandTotalCellFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.OrdenpivotGridField.MinWidth = 0;
            this.OrdenpivotGridField.Name = "OrdenpivotGridField";
            this.OrdenpivotGridField.Options.AllowFilter = DevExpress.Utils.DefaultBoolean.False;
            this.OrdenpivotGridField.Options.AllowFilterBySummary = DevExpress.Utils.DefaultBoolean.False;
            this.OrdenpivotGridField.Options.AllowSort = DevExpress.Utils.DefaultBoolean.False;
            this.OrdenpivotGridField.Options.AllowSortBySummary = DevExpress.Utils.DefaultBoolean.False;
            this.OrdenpivotGridField.Options.ShowCustomTotals = false;
            this.OrdenpivotGridField.Options.ShowGrandTotal = false;
            this.OrdenpivotGridField.Options.ShowInCustomizationForm = false;
            this.OrdenpivotGridField.Options.ShowInPrefilter = false;
            this.OrdenpivotGridField.Options.ShowTotals = false;
            this.OrdenpivotGridField.Options.ShowValues = false;
            this.OrdenpivotGridField.TotalCellFormat.FormatString = "\'\'";
            this.OrdenpivotGridField.TotalCellFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.OrdenpivotGridField.TotalValueFormat.FormatString = "\'\'";
            this.OrdenpivotGridField.TotalValueFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.OrdenpivotGridField.ValueFormat.FormatString = "\'\'";
            this.OrdenpivotGridField.ValueFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.OrdenpivotGridField.Width = 0;
            // 
            // movimientoField
            // 
            this.movimientoField.Appearance.Value.Options.UseTextOptions = true;
            this.movimientoField.Appearance.Value.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.movimientoField.Area = DevExpress.XtraPivotGrid.PivotArea.ColumnArea;
            this.movimientoField.AreaIndex = 1;
            this.movimientoField.Caption = "Movimientos";
            this.movimientoField.FieldName = "Movimiento";
            this.movimientoField.Name = "movimientoField";
            this.movimientoField.Options.AllowSort = DevExpress.Utils.DefaultBoolean.True;
            this.movimientoField.Options.AllowSortBySummary = DevExpress.Utils.DefaultBoolean.True;
            this.movimientoField.SortBySummaryInfo.Field = this.OrdenpivotGridField;
            // 
            // ReponerBindingSource
            // 
            this.ReponerBindingSource.DataSource = typeof(CajaTools.ReponerData);
            // 
            // IPVReponer
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1041, 423);
            this.Controls.Add(this.DLUtilIPVReponerPivotGridControl);
            this.Controls.Add(this.radPanel5);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MinimizeBox = false;
            this.Name = "IPVReponer";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "IPV Final";
            this.Activated += new System.EventHandler(this.IPVReponer_Activated);
            ((System.ComponentModel.ISupportInitialize)(this.CajaPrintingSystem)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radPanel5)).EndInit();
            this.radPanel5.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.ReponerButton)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.IPVReponerLayoutMRUEdit.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ImprimirExcelButton)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.DLUtilIPVReponerPivotGridControl)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ReponerBindingSource)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.BindingSource ReponerBindingSource;
        public DevExpress.XtraPrinting.PrintingSystem CajaPrintingSystem;
        private Telerik.WinControls.UI.RadPanel radPanel5;
        private CajaComunWin.Controles.LayoutMRUEdit IPVReponerLayoutMRUEdit;
        private Telerik.WinControls.UI.RadButton ImprimirExcelButton;
        private DevExpress.XtraPrinting.PrintableComponentLink CajaPrintableComponentLink;
        private CajaPivotGridControl DLUtilIPVReponerPivotGridControl;
        private DevExpress.XtraPivotGrid.PivotGridField fieldArea;
        private DevExpress.XtraPivotGrid.PivotGridField fieldCategoria;
        private DevExpress.XtraPivotGrid.PivotGridField fieldCodigo;
        private DevExpress.XtraPivotGrid.PivotGridField pivotGridField1;
        private DevExpress.XtraPivotGrid.PivotGridField pivotGridField4;
        private DevExpress.XtraPivotGrid.PivotGridField pivotGridField5;
        private DevExpress.XtraPivotGrid.PivotGridField OrdenpivotGridField;
        private DevExpress.XtraPivotGrid.PivotGridField movimientoField;
        private DevExpress.XtraPivotGrid.PivotGridField cantidadField;
        private Telerik.WinControls.UI.RadButton ReponerButton;
    }
}