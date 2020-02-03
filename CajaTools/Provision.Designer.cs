using CajaComunWin.Controles;

namespace CajaTools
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Provision));
            DevExpress.Utils.SerializableAppearanceObject serializableAppearanceObject1 = new DevExpress.Utils.SerializableAppearanceObject();
            DevExpress.Utils.SerializableAppearanceObject serializableAppearanceObject2 = new DevExpress.Utils.SerializableAppearanceObject();
            DevExpress.Utils.SerializableAppearanceObject serializableAppearanceObject3 = new DevExpress.Utils.SerializableAppearanceObject();
            this.radPanel5 = new Telerik.WinControls.UI.RadPanel();
            this.ImprimirValesButton = new Telerik.WinControls.UI.RadButton();
            this.IPVRadButton = new Telerik.WinControls.UI.RadButton();
            this.GenerarButton = new Telerik.WinControls.UI.RadButton();
            this.TurnoLabel = new Telerik.WinControls.UI.RadLabel();
            this.TurnoRadDropDownList = new Telerik.WinControls.UI.RadDropDownList();
            this.FiltrarButton = new Telerik.WinControls.UI.RadButton();
            this.ImprimirExcelButton = new Telerik.WinControls.UI.RadButton();
            this.CajaPrintingSystem = new DevExpress.XtraPrinting.PrintingSystem(this.components);
            this.MovimientoDetalleBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.AprovisionLayoutMRUEdit = new CajaComunWin.Controles.LayoutMRUEdit();
            this.DLUtilPivotGridControl = new CajaComunWin.Controles.CajaPivotGridControl();
            this.fieldCajaDescripcion = new DevExpress.XtraPivotGrid.PivotGridField();
            this.fieldAreaNombreArea = new DevExpress.XtraPivotGrid.PivotGridField();
            this.fieldProductoCategoriaNombre = new DevExpress.XtraPivotGrid.PivotGridField();
            this.fieldProductoCodigo = new DevExpress.XtraPivotGrid.PivotGridField();
            this.fieldProductoNombre = new DevExpress.XtraPivotGrid.PivotGridField();
            this.fieldProductoUnidadMedidaAbreviatura = new DevExpress.XtraPivotGrid.PivotGridField();
            this.fieldCantidad = new DevExpress.XtraPivotGrid.PivotGridField();
            this.fieldImporte = new DevExpress.XtraPivotGrid.PivotGridField();
            this.fieldPorciento = new DevExpress.XtraPivotGrid.PivotGridField();
            this.repositoryItemSpinEdit1 = new DevExpress.XtraEditors.Repository.RepositoryItemSpinEdit();
            this.fieldAjuste = new DevExpress.XtraPivotGrid.PivotGridField();
            this.fieldNuevaCantidad = new DevExpress.XtraPivotGrid.PivotGridField();
            this.fieldImporteVentaProvisionado = new DevExpress.XtraPivotGrid.PivotGridField();
            this.fieldPrecioCosto = new DevExpress.XtraPivotGrid.PivotGridField();
            this.fieldPrecioVenta = new DevExpress.XtraPivotGrid.PivotGridField();
            this.fieldImporteCosto = new DevExpress.XtraPivotGrid.PivotGridField();
            this.CajaPrintableComponentLink = new DevExpress.XtraPrinting.PrintableComponentLink(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.radPanel5)).BeginInit();
            this.radPanel5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ImprimirValesButton)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.IPVRadButton)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.GenerarButton)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.TurnoLabel)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.TurnoRadDropDownList)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.FiltrarButton)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ImprimirExcelButton)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.CajaPrintingSystem)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.MovimientoDetalleBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.AprovisionLayoutMRUEdit.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.DLUtilPivotGridControl)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemSpinEdit1)).BeginInit();
            this.SuspendLayout();
            // 
            // radPanel5
            // 
            this.radPanel5.Controls.Add(this.ImprimirValesButton);
            this.radPanel5.Controls.Add(this.IPVRadButton);
            this.radPanel5.Controls.Add(this.GenerarButton);
            this.radPanel5.Controls.Add(this.TurnoLabel);
            this.radPanel5.Controls.Add(this.TurnoRadDropDownList);
            this.radPanel5.Controls.Add(this.AprovisionLayoutMRUEdit);
            this.radPanel5.Controls.Add(this.FiltrarButton);
            this.radPanel5.Controls.Add(this.ImprimirExcelButton);
            this.radPanel5.Dock = System.Windows.Forms.DockStyle.Top;
            this.radPanel5.Location = new System.Drawing.Point(0, 0);
            this.radPanel5.Name = "radPanel5";
            this.radPanel5.Size = new System.Drawing.Size(1235, 40);
            this.radPanel5.TabIndex = 10;
            // 
            // ImprimirValesButton
            // 
            this.ImprimirValesButton.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ImprimirValesButton.Image = global::CajaTools.Properties.Resources.print_24x24;
            this.ImprimirValesButton.Location = new System.Drawing.Point(673, 5);
            this.ImprimirValesButton.Name = "ImprimirValesButton";
            this.ImprimirValesButton.Size = new System.Drawing.Size(106, 31);
            this.ImprimirValesButton.TabIndex = 34;
            this.ImprimirValesButton.Tag = "";
            this.ImprimirValesButton.Text = "Im&primir";
            this.ImprimirValesButton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.ImprimirValesButton.ToolTipTextNeeded += new Telerik.WinControls.ToolTipTextNeededEventHandler(this.Button_ToolTipTextNeeded);
            this.ImprimirValesButton.Click += new System.EventHandler(this.ImprimirValesButton_Click);
            ((Telerik.WinControls.UI.RadButtonElement)(this.ImprimirValesButton.GetChildAt(0))).Image = global::CajaTools.Properties.Resources.print_24x24;
            ((Telerik.WinControls.UI.RadButtonElement)(this.ImprimirValesButton.GetChildAt(0))).TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            ((Telerik.WinControls.UI.RadButtonElement)(this.ImprimirValesButton.GetChildAt(0))).Text = "Im&primir";
            // 
            // IPVRadButton
            // 
            this.IPVRadButton.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.IPVRadButton.Image = ((System.Drawing.Image)(resources.GetObject("IPVRadButton.Image")));
            this.IPVRadButton.Location = new System.Drawing.Point(459, 4);
            this.IPVRadButton.Name = "IPVRadButton";
            this.IPVRadButton.Size = new System.Drawing.Size(88, 31);
            this.IPVRadButton.TabIndex = 33;
            this.IPVRadButton.Tag = "";
            this.IPVRadButton.Text = "&IPV";
            this.IPVRadButton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.IPVRadButton.ToolTipTextNeeded += new Telerik.WinControls.ToolTipTextNeededEventHandler(this.Button_ToolTipTextNeeded);
            this.IPVRadButton.Click += new System.EventHandler(this.IPVRadButton_Click);
            // 
            // GenerarButton
            // 
            this.GenerarButton.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.GenerarButton.Image = ((System.Drawing.Image)(resources.GetObject("GenerarButton.Image")));
            this.GenerarButton.Location = new System.Drawing.Point(555, 4);
            this.GenerarButton.Name = "GenerarButton";
            this.GenerarButton.Size = new System.Drawing.Size(106, 31);
            this.GenerarButton.TabIndex = 32;
            this.GenerarButton.Tag = "";
            this.GenerarButton.Text = "&Confirmar";
            this.GenerarButton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.GenerarButton.ToolTipTextNeeded += new Telerik.WinControls.ToolTipTextNeededEventHandler(this.Button_ToolTipTextNeeded);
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
            this.TurnoRadDropDownList.Size = new System.Drawing.Size(290, 27);
            this.TurnoRadDropDownList.TabIndex = 0;
            this.TurnoRadDropDownList.ThemeName = "ControlDefault";
            ((Telerik.WinControls.UI.RadDropDownListElement)(this.TurnoRadDropDownList.GetChildAt(0))).DropDownStyle = Telerik.WinControls.RadDropDownStyle.DropDownList;
            ((Telerik.WinControls.UI.RadDropDownListElement)(this.TurnoRadDropDownList.GetChildAt(0))).AutoSizeMode = Telerik.WinControls.RadAutoSizeMode.WrapAroundChildren;
            // 
            // FiltrarButton
            // 
            this.FiltrarButton.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FiltrarButton.Image = ((System.Drawing.Image)(resources.GetObject("FiltrarButton.Image")));
            this.FiltrarButton.Location = new System.Drawing.Point(361, 4);
            this.FiltrarButton.Name = "FiltrarButton";
            this.FiltrarButton.Size = new System.Drawing.Size(88, 31);
            this.FiltrarButton.TabIndex = 3;
            this.FiltrarButton.Tag = "";
            this.FiltrarButton.Text = "&Obtener";
            this.FiltrarButton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.FiltrarButton.ToolTipTextNeeded += new Telerik.WinControls.ToolTipTextNeededEventHandler(this.Button_ToolTipTextNeeded);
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
            this.ImprimirExcelButton.ToolTipTextNeeded += new Telerik.WinControls.ToolTipTextNeededEventHandler(this.Button_ToolTipTextNeeded);
            this.ImprimirExcelButton.Click += new System.EventHandler(this.ImprimirExcelButton_Click);
            // 
            // CajaPrintingSystem
            // 
            this.CajaPrintingSystem.Links.AddRange(new object[] {
            this.CajaPrintableComponentLink});
            // 
            // MovimientoDetalleBindingSource
            // 
            this.MovimientoDetalleBindingSource.AllowNew = false;
            this.MovimientoDetalleBindingSource.DataSource = typeof(CajaComun.Datos.Provision);
            // 
            // AprovisionLayoutMRUEdit
            // 
            this.AprovisionLayoutMRUEdit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.AprovisionLayoutMRUEdit.DContext = null;
            this.AprovisionLayoutMRUEdit.EditValue = "";
            this.AprovisionLayoutMRUEdit.Location = new System.Drawing.Point(842, 8);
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
            this.AprovisionLayoutMRUEdit.Size = new System.Drawing.Size(313, 24);
            this.AprovisionLayoutMRUEdit.TabIndex = 5;
            this.AprovisionLayoutMRUEdit.ToolTip = "Personalizaciones al diseño";
            // 
            // DLUtilPivotGridControl
            // 
            this.DLUtilPivotGridControl.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.DLUtilPivotGridControl.Appearance.Cell.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.DLUtilPivotGridControl.Appearance.Cell.Options.UseFont = true;
            this.DLUtilPivotGridControl.Appearance.ColumnHeaderArea.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.DLUtilPivotGridControl.Appearance.ColumnHeaderArea.Options.UseFont = true;
            this.DLUtilPivotGridControl.Appearance.ColumnHeaderArea.Options.UseTextOptions = true;
            this.DLUtilPivotGridControl.Appearance.ColumnHeaderArea.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.DLUtilPivotGridControl.Appearance.CustomTotalCell.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.DLUtilPivotGridControl.Appearance.CustomTotalCell.Options.UseFont = true;
            this.DLUtilPivotGridControl.Appearance.DataHeaderArea.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.DLUtilPivotGridControl.Appearance.DataHeaderArea.Options.UseFont = true;
            this.DLUtilPivotGridControl.Appearance.DataHeaderArea.Options.UseTextOptions = true;
            this.DLUtilPivotGridControl.Appearance.DataHeaderArea.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.DLUtilPivotGridControl.Appearance.Empty.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.DLUtilPivotGridControl.Appearance.Empty.Options.UseFont = true;
            this.DLUtilPivotGridControl.Appearance.ExpandButton.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.DLUtilPivotGridControl.Appearance.ExpandButton.Options.UseFont = true;
            this.DLUtilPivotGridControl.Appearance.FieldHeader.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.DLUtilPivotGridControl.Appearance.FieldHeader.Options.UseFont = true;
            this.DLUtilPivotGridControl.Appearance.FieldHeader.Options.UseTextOptions = true;
            this.DLUtilPivotGridControl.Appearance.FieldHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.DLUtilPivotGridControl.Appearance.FieldValue.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.DLUtilPivotGridControl.Appearance.FieldValue.Options.UseFont = true;
            this.DLUtilPivotGridControl.Appearance.FieldValueGrandTotal.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.DLUtilPivotGridControl.Appearance.FieldValueGrandTotal.Options.UseFont = true;
            this.DLUtilPivotGridControl.Appearance.FieldValueGrandTotal.Options.UseTextOptions = true;
            this.DLUtilPivotGridControl.Appearance.FieldValueGrandTotal.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.DLUtilPivotGridControl.Appearance.FieldValueTotal.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.DLUtilPivotGridControl.Appearance.FieldValueTotal.Options.UseFont = true;
            this.DLUtilPivotGridControl.Appearance.FilterHeaderArea.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.DLUtilPivotGridControl.Appearance.FilterHeaderArea.Options.UseFont = true;
            this.DLUtilPivotGridControl.Appearance.FilterSeparator.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.DLUtilPivotGridControl.Appearance.FilterSeparator.Options.UseFont = true;
            this.DLUtilPivotGridControl.Appearance.FocusedCell.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.DLUtilPivotGridControl.Appearance.FocusedCell.Options.UseFont = true;
            this.DLUtilPivotGridControl.Appearance.GrandTotalCell.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.DLUtilPivotGridControl.Appearance.GrandTotalCell.Options.UseFont = true;
            this.DLUtilPivotGridControl.Appearance.HeaderArea.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.DLUtilPivotGridControl.Appearance.HeaderArea.Options.UseFont = true;
            this.DLUtilPivotGridControl.Appearance.HeaderArea.Options.UseTextOptions = true;
            this.DLUtilPivotGridControl.Appearance.HeaderArea.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.DLUtilPivotGridControl.Appearance.HeaderFilterButton.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.DLUtilPivotGridControl.Appearance.HeaderFilterButton.Options.UseFont = true;
            this.DLUtilPivotGridControl.Appearance.HeaderFilterButtonActive.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.DLUtilPivotGridControl.Appearance.HeaderFilterButtonActive.Options.UseFont = true;
            this.DLUtilPivotGridControl.Appearance.HeaderGroupLine.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.DLUtilPivotGridControl.Appearance.HeaderGroupLine.Options.UseFont = true;
            this.DLUtilPivotGridControl.Appearance.Lines.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.DLUtilPivotGridControl.Appearance.Lines.Options.UseFont = true;
            this.DLUtilPivotGridControl.Appearance.PrefilterPanel.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.DLUtilPivotGridControl.Appearance.PrefilterPanel.Options.UseFont = true;
            this.DLUtilPivotGridControl.Appearance.RowHeaderArea.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.DLUtilPivotGridControl.Appearance.RowHeaderArea.Options.UseFont = true;
            this.DLUtilPivotGridControl.Appearance.RowHeaderArea.Options.UseTextOptions = true;
            this.DLUtilPivotGridControl.Appearance.RowHeaderArea.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.DLUtilPivotGridControl.Appearance.SelectedCell.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.DLUtilPivotGridControl.Appearance.SelectedCell.Options.UseFont = true;
            this.DLUtilPivotGridControl.Appearance.TotalCell.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.DLUtilPivotGridControl.Appearance.TotalCell.Options.UseFont = true;
            this.DLUtilPivotGridControl.AppearancePrint.Cell.BackColor = System.Drawing.Color.Transparent;
            this.DLUtilPivotGridControl.AppearancePrint.Cell.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.DLUtilPivotGridControl.AppearancePrint.Cell.Options.UseBackColor = true;
            this.DLUtilPivotGridControl.AppearancePrint.Cell.Options.UseFont = true;
            this.DLUtilPivotGridControl.AppearancePrint.CustomTotalCell.BackColor = System.Drawing.Color.Transparent;
            this.DLUtilPivotGridControl.AppearancePrint.CustomTotalCell.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.DLUtilPivotGridControl.AppearancePrint.CustomTotalCell.Options.UseBackColor = true;
            this.DLUtilPivotGridControl.AppearancePrint.CustomTotalCell.Options.UseFont = true;
            this.DLUtilPivotGridControl.AppearancePrint.FieldHeader.BackColor = System.Drawing.Color.Transparent;
            this.DLUtilPivotGridControl.AppearancePrint.FieldHeader.Font = new System.Drawing.Font("Tahoma", 10.5F, System.Drawing.FontStyle.Bold);
            this.DLUtilPivotGridControl.AppearancePrint.FieldHeader.Options.UseBackColor = true;
            this.DLUtilPivotGridControl.AppearancePrint.FieldHeader.Options.UseFont = true;
            this.DLUtilPivotGridControl.AppearancePrint.FieldValue.BackColor = System.Drawing.Color.Transparent;
            this.DLUtilPivotGridControl.AppearancePrint.FieldValue.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.DLUtilPivotGridControl.AppearancePrint.FieldValue.Options.UseBackColor = true;
            this.DLUtilPivotGridControl.AppearancePrint.FieldValue.Options.UseFont = true;
            this.DLUtilPivotGridControl.AppearancePrint.FieldValueGrandTotal.BackColor = System.Drawing.Color.Transparent;
            this.DLUtilPivotGridControl.AppearancePrint.FieldValueGrandTotal.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.DLUtilPivotGridControl.AppearancePrint.FieldValueGrandTotal.Options.UseBackColor = true;
            this.DLUtilPivotGridControl.AppearancePrint.FieldValueGrandTotal.Options.UseFont = true;
            this.DLUtilPivotGridControl.AppearancePrint.FieldValueGrandTotal.Options.UseTextOptions = true;
            this.DLUtilPivotGridControl.AppearancePrint.FieldValueGrandTotal.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.DLUtilPivotGridControl.AppearancePrint.FieldValueTotal.BackColor = System.Drawing.Color.Transparent;
            this.DLUtilPivotGridControl.AppearancePrint.FieldValueTotal.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.DLUtilPivotGridControl.AppearancePrint.FieldValueTotal.Options.UseBackColor = true;
            this.DLUtilPivotGridControl.AppearancePrint.FieldValueTotal.Options.UseFont = true;
            this.DLUtilPivotGridControl.AppearancePrint.FilterSeparator.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.DLUtilPivotGridControl.AppearancePrint.FilterSeparator.Options.UseFont = true;
            this.DLUtilPivotGridControl.AppearancePrint.GrandTotalCell.BackColor = System.Drawing.Color.Transparent;
            this.DLUtilPivotGridControl.AppearancePrint.GrandTotalCell.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.DLUtilPivotGridControl.AppearancePrint.GrandTotalCell.Options.UseBackColor = true;
            this.DLUtilPivotGridControl.AppearancePrint.GrandTotalCell.Options.UseFont = true;
            this.DLUtilPivotGridControl.AppearancePrint.HeaderGroupLine.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.DLUtilPivotGridControl.AppearancePrint.HeaderGroupLine.Options.UseFont = true;
            this.DLUtilPivotGridControl.AppearancePrint.Lines.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.DLUtilPivotGridControl.AppearancePrint.Lines.Options.UseFont = true;
            this.DLUtilPivotGridControl.AppearancePrint.TotalCell.BackColor = System.Drawing.Color.Transparent;
            this.DLUtilPivotGridControl.AppearancePrint.TotalCell.Font = new System.Drawing.Font("Tahoma", 10.5F);
            this.DLUtilPivotGridControl.AppearancePrint.TotalCell.Options.UseBackColor = true;
            this.DLUtilPivotGridControl.AppearancePrint.TotalCell.Options.UseFont = true;
            this.DLUtilPivotGridControl.DataSource = this.MovimientoDetalleBindingSource;
            this.DLUtilPivotGridControl.Fields.AddRange(new DevExpress.XtraPivotGrid.PivotGridField[] {
            this.fieldCajaDescripcion,
            this.fieldAreaNombreArea,
            this.fieldProductoCategoriaNombre,
            this.fieldProductoCodigo,
            this.fieldProductoNombre,
            this.fieldProductoUnidadMedidaAbreviatura,
            this.fieldCantidad,
            this.fieldImporte,
            this.fieldPorciento,
            this.fieldAjuste,
            this.fieldNuevaCantidad,
            this.fieldImporteVentaProvisionado,
            this.fieldPrecioCosto,
            this.fieldPrecioVenta,
            this.fieldImporteCosto});
            this.DLUtilPivotGridControl.Location = new System.Drawing.Point(0, 42);
            this.DLUtilPivotGridControl.LookAndFeel.SkinName = "Office 2007 Blue";
            this.DLUtilPivotGridControl.LookAndFeel.UseDefaultLookAndFeel = false;
            this.DLUtilPivotGridControl.Margin = new System.Windows.Forms.Padding(4);
            this.DLUtilPivotGridControl.Name = "DLUtilPivotGridControl";
            this.DLUtilPivotGridControl.OptionsBehavior.ApplyBestFitOnFieldDragging = true;
            this.DLUtilPivotGridControl.OptionsBehavior.HorizontalScrolling = DevExpress.XtraPivotGrid.PivotGridScrolling.Control;
            this.DLUtilPivotGridControl.OptionsCustomization.AllowFilterInCustomizationForm = true;
            this.DLUtilPivotGridControl.OptionsCustomization.AllowHideFields = DevExpress.XtraPivotGrid.AllowHideFieldsType.Always;
            this.DLUtilPivotGridControl.OptionsData.AutoExpandGroups = DevExpress.Utils.DefaultBoolean.False;
            this.DLUtilPivotGridControl.OptionsPrint.PrintColumnHeaders = DevExpress.Utils.DefaultBoolean.False;
            this.DLUtilPivotGridControl.OptionsPrint.PrintDataHeaders = DevExpress.Utils.DefaultBoolean.False;
            this.DLUtilPivotGridControl.OptionsPrint.PrintFilterHeaders = DevExpress.Utils.DefaultBoolean.False;
            this.DLUtilPivotGridControl.OptionsPrint.PrintHeadersOnEveryPage = true;
            this.DLUtilPivotGridControl.OptionsPrint.PrintUnusedFilterFields = false;
            this.DLUtilPivotGridControl.OptionsPrint.UsePrintAppearance = true;
            this.DLUtilPivotGridControl.OptionsView.RowTotalsLocation = DevExpress.XtraPivotGrid.PivotRowTotalsLocation.Near;
            this.DLUtilPivotGridControl.OptionsView.ShowColumnTotals = false;
            this.DLUtilPivotGridControl.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] {
            this.repositoryItemSpinEdit1});
            this.DLUtilPivotGridControl.Size = new System.Drawing.Size(1235, 510);
            this.DLUtilPivotGridControl.TabIndex = 8;
            this.DLUtilPivotGridControl.EditValueChanged += new DevExpress.XtraPivotGrid.EditValueChangedEventHandler(this.ProvisionPivotGridControl_EditValueChanged);
            this.DLUtilPivotGridControl.ShowingEditor += new System.EventHandler<DevExpress.XtraPivotGrid.CancelPivotCellEditEventArgs>(this.DLUtilPivotGridControl_ShowingEditor);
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
            // fieldAreaNombreArea
            // 
            this.fieldAreaNombreArea.Area = DevExpress.XtraPivotGrid.PivotArea.RowArea;
            this.fieldAreaNombreArea.AreaIndex = 2;
            this.fieldAreaNombreArea.Caption = "Área";
            this.fieldAreaNombreArea.FieldName = "Area.NombreArea";
            this.fieldAreaNombreArea.Name = "fieldAreaNombreArea";
            this.fieldAreaNombreArea.Width = 64;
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
            // fieldProductoCodigo
            // 
            this.fieldProductoCodigo.AreaIndex = 0;
            this.fieldProductoCodigo.Caption = "Producto";
            this.fieldProductoCodigo.FieldName = "Producto.Codigo";
            this.fieldProductoCodigo.Name = "fieldProductoCodigo";
            // 
            // fieldProductoNombre
            // 
            this.fieldProductoNombre.Area = DevExpress.XtraPivotGrid.PivotArea.RowArea;
            this.fieldProductoNombre.AreaIndex = 3;
            this.fieldProductoNombre.Caption = "Nombre";
            this.fieldProductoNombre.FieldName = "Producto.Nombre";
            this.fieldProductoNombre.Name = "fieldProductoNombre";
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
            // fieldPorciento
            // 
            this.fieldPorciento.Area = DevExpress.XtraPivotGrid.PivotArea.DataArea;
            this.fieldPorciento.AreaIndex = 2;
            this.fieldPorciento.Caption = "Reducir (%)";
            this.fieldPorciento.FieldEdit = this.repositoryItemSpinEdit1;
            this.fieldPorciento.FieldName = "Porciento";
            this.fieldPorciento.GrandTotalCellFormat.FormatString = "{0:#0.00}";
            this.fieldPorciento.GrandTotalCellFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.fieldPorciento.Name = "fieldPorciento";
            this.fieldPorciento.SummaryType = DevExpress.Data.PivotGrid.PivotSummaryType.Average;
            this.fieldPorciento.ValueFormat.FormatString = "{0:#0.00}";
            this.fieldPorciento.ValueFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.fieldPorciento.Width = 94;
            // 
            // repositoryItemSpinEdit1
            // 
            this.repositoryItemSpinEdit1.AutoHeight = false;
            this.repositoryItemSpinEdit1.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.repositoryItemSpinEdit1.DisplayFormat.FormatString = "{0:#0.00}";
            this.repositoryItemSpinEdit1.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.repositoryItemSpinEdit1.MaxValue = new decimal(new int[] {
            100,
            0,
            0,
            0});
            this.repositoryItemSpinEdit1.Name = "repositoryItemSpinEdit1";
            // 
            // fieldAjuste
            // 
            this.fieldAjuste.Area = DevExpress.XtraPivotGrid.PivotArea.DataArea;
            this.fieldAjuste.AreaIndex = 3;
            this.fieldAjuste.Caption = "Reducir";
            this.fieldAjuste.FieldEdit = this.repositoryItemSpinEdit1;
            this.fieldAjuste.FieldName = "Ajuste";
            this.fieldAjuste.GrandTotalCellFormat.FormatString = "{0:#0.00}";
            this.fieldAjuste.GrandTotalCellFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.fieldAjuste.Name = "fieldAjuste";
            this.fieldAjuste.ValueFormat.FormatString = "{0:#0.00}";
            this.fieldAjuste.ValueFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.fieldAjuste.Width = 82;
            // 
            // fieldNuevaCantidad
            // 
            this.fieldNuevaCantidad.Area = DevExpress.XtraPivotGrid.PivotArea.DataArea;
            this.fieldNuevaCantidad.AreaIndex = 4;
            this.fieldNuevaCantidad.Caption = "Cantidad Final";
            this.fieldNuevaCantidad.GrandTotalCellFormat.FormatString = "{0:#0.00}";
            this.fieldNuevaCantidad.GrandTotalCellFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.fieldNuevaCantidad.Name = "fieldNuevaCantidad";
            this.fieldNuevaCantidad.UnboundExpression = "[Cantidad]-[Ajuste]";
            this.fieldNuevaCantidad.UnboundFieldName = "fieldNuevaCantidad";
            this.fieldNuevaCantidad.UnboundType = DevExpress.Data.UnboundColumnType.Decimal;
            this.fieldNuevaCantidad.ValueFormat.FormatString = "{0:#0.00}";
            this.fieldNuevaCantidad.ValueFormat.FormatType = DevExpress.Utils.FormatType.Custom;
            this.fieldNuevaCantidad.Width = 107;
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
            // CajaPrintableComponentLink
            // 
            this.CajaPrintableComponentLink.PrintingSystemBase = this.CajaPrintingSystem;
            // 
            // Provision
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1235, 552);
            this.Controls.Add(this.radPanel5);
            this.Controls.Add(this.DLUtilPivotGridControl);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Name = "Provision";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Aprovisionar";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Activated += new System.EventHandler(this.Provision_Activated);
            ((System.ComponentModel.ISupportInitialize)(this.radPanel5)).EndInit();
            this.radPanel5.ResumeLayout(false);
            this.radPanel5.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ImprimirValesButton)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.IPVRadButton)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.GenerarButton)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.TurnoLabel)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.TurnoRadDropDownList)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.FiltrarButton)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ImprimirExcelButton)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.CajaPrintingSystem)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.MovimientoDetalleBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.AprovisionLayoutMRUEdit.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.DLUtilPivotGridControl)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemSpinEdit1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.BindingSource MovimientoDetalleBindingSource;
        private DevExpress.XtraPivotGrid.PivotGridField fieldImporteCosto;
        private DevExpress.XtraPivotGrid.PivotGridField fieldPrecioVenta;
        private DevExpress.XtraPivotGrid.PivotGridField fieldPrecioCosto;
        private DevExpress.XtraPivotGrid.PivotGridField fieldImporteVentaProvisionado;
        private DevExpress.XtraPivotGrid.PivotGridField fieldNuevaCantidad;
        private DevExpress.XtraPivotGrid.PivotGridField fieldAjuste;
        private DevExpress.XtraPivotGrid.PivotGridField fieldPorciento;
        private DevExpress.XtraPivotGrid.PivotGridField fieldImporte;
        private DevExpress.XtraPivotGrid.PivotGridField fieldCantidad;
        private DevExpress.XtraPivotGrid.PivotGridField fieldProductoUnidadMedidaAbreviatura;
        private DevExpress.XtraPivotGrid.PivotGridField fieldProductoNombre;
        private DevExpress.XtraPivotGrid.PivotGridField fieldProductoCodigo;
        private DevExpress.XtraPivotGrid.PivotGridField fieldProductoCategoriaNombre;
        private DevExpress.XtraPivotGrid.PivotGridField fieldAreaNombreArea;
        private DevExpress.XtraPivotGrid.PivotGridField fieldCajaDescripcion;
        private CajaPivotGridControl DLUtilPivotGridControl;
        private Telerik.WinControls.UI.RadPanel radPanel5;
        private Telerik.WinControls.UI.RadButton GenerarButton;
        private Telerik.WinControls.UI.RadLabel TurnoLabel;
        public  Telerik.WinControls.UI.RadDropDownList TurnoRadDropDownList;
        private CajaComunWin.Controles.LayoutMRUEdit AprovisionLayoutMRUEdit;
        private Telerik.WinControls.UI.RadButton FiltrarButton;
        private Telerik.WinControls.UI.RadButton ImprimirExcelButton;
        public DevExpress.XtraPrinting.PrintingSystem CajaPrintingSystem;
        private DevExpress.XtraPrinting.PrintableComponentLink CajaPrintableComponentLink;
        private DevExpress.XtraEditors.Repository.RepositoryItemSpinEdit repositoryItemSpinEdit1;
        private Telerik.WinControls.UI.RadButton IPVRadButton;
        private Telerik.WinControls.UI.RadButton ImprimirValesButton;
    }
}