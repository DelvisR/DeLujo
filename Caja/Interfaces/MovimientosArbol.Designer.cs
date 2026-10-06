using Caja.Controles;

namespace Caja.Interfaces
{
    partial class MovimientosArbol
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
            DevExpress.XtraTreeList.StyleFormatConditions.StyleFormatCondition styleFormatCondition1 = new DevExpress.XtraTreeList.StyleFormatConditions.StyleFormatCondition();
            this.colCantidad = new DevExpress.XtraTreeList.Columns.TreeListColumn();
            this.MovimientoTreeList = new Caja.Controles.DLTreeList();
            this.colTurno = new DevExpress.XtraTreeList.Columns.TreeListColumn();
            this.colCaja = new DevExpress.XtraTreeList.Columns.TreeListColumn();
            this.colTipoMovimiento = new DevExpress.XtraTreeList.Columns.TreeListColumn();
            this.colOperacion = new DevExpress.XtraTreeList.Columns.TreeListColumn();
            this.colMovimientoId = new DevExpress.XtraTreeList.Columns.TreeListColumn();
            this.colNoMovimiento = new DevExpress.XtraTreeList.Columns.TreeListColumn();
            this.repositoryItemHyperLinkEdit1 = new DevExpress.XtraEditors.Repository.RepositoryItemHyperLinkEdit();
            this.colNoVale = new DevExpress.XtraTreeList.Columns.TreeListColumn();
            this.colDocumento = new DevExpress.XtraTreeList.Columns.TreeListColumn();
            this.colEnvia = new DevExpress.XtraTreeList.Columns.TreeListColumn();
            this.colRecibe = new DevExpress.XtraTreeList.Columns.TreeListColumn();
            this.colFechaMovimiento = new DevExpress.XtraTreeList.Columns.TreeListColumn();
            this.colCategoria = new DevExpress.XtraTreeList.Columns.TreeListColumn();
            this.colProducto = new DevExpress.XtraTreeList.Columns.TreeListColumn();
            this.colNombre = new DevExpress.XtraTreeList.Columns.TreeListColumn();
            this.colUM = new DevExpress.XtraTreeList.Columns.TreeListColumn();
            this.colCosto = new DevExpress.XtraTreeList.Columns.TreeListColumn();
            this.colPrecio = new DevExpress.XtraTreeList.Columns.TreeListColumn();
            this.colEstado = new DevExpress.XtraTreeList.Columns.TreeListColumn();
            this.repositoryItemLookUpEdit1 = new DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit();
            this.EnumeradoEstadobindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.movItemBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.Len20RepositoryItemTextEdit = new DevExpress.XtraEditors.Repository.RepositoryItemTextEdit();
            this.repositoryItemTextEdit2 = new DevExpress.XtraEditors.Repository.RepositoryItemTextEdit();
            this.repositoryItemSpinEdit1 = new DevExpress.XtraEditors.Repository.RepositoryItemSpinEdit();
            this.repositoryItemImageEdit1 = new DevExpress.XtraEditors.Repository.RepositoryItemImageEdit();
            this.radPanel4 = new Telerik.WinControls.UI.RadPanel();
            this.FiltrarButton = new Telerik.WinControls.UI.RadButton();
            this.ImprimirExcelButton = new Telerik.WinControls.UI.RadButton();
            this.radLabel4 = new Telerik.WinControls.UI.RadLabel();
            this.FHastaradDateTimePicker = new Telerik.WinControls.UI.RadDateTimePicker();
            this.radLabel5 = new Telerik.WinControls.UI.RadLabel();
            this.FDesderadDateTimePicker = new Telerik.WinControls.UI.RadDateTimePicker();
            ((System.ComponentModel.ISupportInitialize)(this.MovimientoTreeList)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemHyperLinkEdit1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemLookUpEdit1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.EnumeradoEstadobindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.movItemBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Len20RepositoryItemTextEdit)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemTextEdit2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemSpinEdit1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemImageEdit1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radPanel4)).BeginInit();
            this.radPanel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.FiltrarButton)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ImprimirExcelButton)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.FHastaradDateTimePicker)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.FDesderadDateTimePicker)).BeginInit();
            this.SuspendLayout();
            // 
            // colCantidad
            // 
            this.colCantidad.AllNodesSummary = true;
            this.colCantidad.AppearanceHeader.Options.UseTextOptions = true;
            this.colCantidad.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colCantidad.FieldName = "Cantidad";
            this.colCantidad.Format.FormatString = "#,###,###,##0.00000";
            this.colCantidad.Format.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colCantidad.Name = "colCantidad";
            this.colCantidad.SummaryFooter = DevExpress.XtraTreeList.SummaryItemType.Custom;
            this.colCantidad.SummaryFooterStrFormat = "{0: #,###,###,##0.00000}";
            this.colCantidad.Visible = true;
            this.colCantidad.VisibleIndex = 14;
            this.colCantidad.Width = 74;
            // 
            // MovimientoTreeList
            // 
            this.MovimientoTreeList.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.MovimientoTreeList.Appearance.CustomizationFormHint.Font = new System.Drawing.Font("Tahoma", 12F);
            this.MovimientoTreeList.Appearance.CustomizationFormHint.Options.UseFont = true;
            this.MovimientoTreeList.Appearance.Empty.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(244)))), ((int)(((byte)(236)))));
            this.MovimientoTreeList.Appearance.Empty.BackColor2 = System.Drawing.Color.White;
            this.MovimientoTreeList.Appearance.Empty.Font = new System.Drawing.Font("Tahoma", 12F);
            this.MovimientoTreeList.Appearance.Empty.Options.UseBackColor = true;
            this.MovimientoTreeList.Appearance.Empty.Options.UseFont = true;
            this.MovimientoTreeList.Appearance.EvenRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(221)))), ((int)(((byte)(227)))), ((int)(((byte)(245)))));
            this.MovimientoTreeList.Appearance.EvenRow.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(221)))), ((int)(((byte)(227)))), ((int)(((byte)(245)))));
            this.MovimientoTreeList.Appearance.EvenRow.Font = new System.Drawing.Font("Tahoma", 12F);
            this.MovimientoTreeList.Appearance.EvenRow.ForeColor = System.Drawing.Color.Black;
            this.MovimientoTreeList.Appearance.EvenRow.Options.UseBackColor = true;
            this.MovimientoTreeList.Appearance.EvenRow.Options.UseBorderColor = true;
            this.MovimientoTreeList.Appearance.EvenRow.Options.UseFont = true;
            this.MovimientoTreeList.Appearance.EvenRow.Options.UseForeColor = true;
            this.MovimientoTreeList.Appearance.FilterPanel.Font = new System.Drawing.Font("Tahoma", 12F);
            this.MovimientoTreeList.Appearance.FilterPanel.Options.UseFont = true;
            this.MovimientoTreeList.Appearance.FixedLine.Font = new System.Drawing.Font("Tahoma", 12F);
            this.MovimientoTreeList.Appearance.FixedLine.Options.UseFont = true;
            this.MovimientoTreeList.Appearance.FocusedCell.BackColor = System.Drawing.Color.White;
            this.MovimientoTreeList.Appearance.FocusedCell.Font = new System.Drawing.Font("Tahoma", 12F);
            this.MovimientoTreeList.Appearance.FocusedCell.ForeColor = System.Drawing.Color.Black;
            this.MovimientoTreeList.Appearance.FocusedCell.Options.UseBackColor = true;
            this.MovimientoTreeList.Appearance.FocusedCell.Options.UseFont = true;
            this.MovimientoTreeList.Appearance.FocusedCell.Options.UseForeColor = true;
            this.MovimientoTreeList.Appearance.FocusedRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(129)))), ((int)(((byte)(171)))), ((int)(((byte)(177)))));
            this.MovimientoTreeList.Appearance.FocusedRow.Font = new System.Drawing.Font("Tahoma", 12F);
            this.MovimientoTreeList.Appearance.FocusedRow.ForeColor = System.Drawing.Color.White;
            this.MovimientoTreeList.Appearance.FocusedRow.Options.UseBackColor = true;
            this.MovimientoTreeList.Appearance.FocusedRow.Options.UseFont = true;
            this.MovimientoTreeList.Appearance.FocusedRow.Options.UseForeColor = true;
            this.MovimientoTreeList.Appearance.FooterPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(202)))), ((int)(((byte)(221)))), ((int)(((byte)(208)))));
            this.MovimientoTreeList.Appearance.FooterPanel.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(202)))), ((int)(((byte)(221)))), ((int)(((byte)(208)))));
            this.MovimientoTreeList.Appearance.FooterPanel.Font = new System.Drawing.Font("Tahoma", 12F);
            this.MovimientoTreeList.Appearance.FooterPanel.ForeColor = System.Drawing.Color.Black;
            this.MovimientoTreeList.Appearance.FooterPanel.Options.UseBackColor = true;
            this.MovimientoTreeList.Appearance.FooterPanel.Options.UseBorderColor = true;
            this.MovimientoTreeList.Appearance.FooterPanel.Options.UseFont = true;
            this.MovimientoTreeList.Appearance.FooterPanel.Options.UseForeColor = true;
            this.MovimientoTreeList.Appearance.GroupButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(178)))), ((int)(((byte)(209)))), ((int)(((byte)(188)))));
            this.MovimientoTreeList.Appearance.GroupButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(178)))), ((int)(((byte)(209)))), ((int)(((byte)(188)))));
            this.MovimientoTreeList.Appearance.GroupButton.Font = new System.Drawing.Font("Tahoma", 12F);
            this.MovimientoTreeList.Appearance.GroupButton.Options.UseBackColor = true;
            this.MovimientoTreeList.Appearance.GroupButton.Options.UseBorderColor = true;
            this.MovimientoTreeList.Appearance.GroupButton.Options.UseFont = true;
            this.MovimientoTreeList.Appearance.GroupFooter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(215)))), ((int)(((byte)(234)))), ((int)(((byte)(221)))));
            this.MovimientoTreeList.Appearance.GroupFooter.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(215)))), ((int)(((byte)(234)))), ((int)(((byte)(221)))));
            this.MovimientoTreeList.Appearance.GroupFooter.Font = new System.Drawing.Font("Tahoma", 12F);
            this.MovimientoTreeList.Appearance.GroupFooter.ForeColor = System.Drawing.Color.Black;
            this.MovimientoTreeList.Appearance.GroupFooter.Options.UseBackColor = true;
            this.MovimientoTreeList.Appearance.GroupFooter.Options.UseBorderColor = true;
            this.MovimientoTreeList.Appearance.GroupFooter.Options.UseFont = true;
            this.MovimientoTreeList.Appearance.GroupFooter.Options.UseForeColor = true;
            this.MovimientoTreeList.Appearance.HeaderPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(211)))), ((int)(((byte)(226)))), ((int)(((byte)(216)))));
            this.MovimientoTreeList.Appearance.HeaderPanel.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(211)))), ((int)(((byte)(226)))), ((int)(((byte)(216)))));
            this.MovimientoTreeList.Appearance.HeaderPanel.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold);
            this.MovimientoTreeList.Appearance.HeaderPanel.ForeColor = System.Drawing.Color.Black;
            this.MovimientoTreeList.Appearance.HeaderPanel.Options.UseBackColor = true;
            this.MovimientoTreeList.Appearance.HeaderPanel.Options.UseBorderColor = true;
            this.MovimientoTreeList.Appearance.HeaderPanel.Options.UseFont = true;
            this.MovimientoTreeList.Appearance.HeaderPanel.Options.UseForeColor = true;
            this.MovimientoTreeList.Appearance.HideSelectionRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(186)))), ((int)(((byte)(211)))), ((int)(((byte)(215)))));
            this.MovimientoTreeList.Appearance.HideSelectionRow.Font = new System.Drawing.Font("Tahoma", 12F);
            this.MovimientoTreeList.Appearance.HideSelectionRow.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(104)))), ((int)(((byte)(130)))), ((int)(((byte)(134)))));
            this.MovimientoTreeList.Appearance.HideSelectionRow.Options.UseBackColor = true;
            this.MovimientoTreeList.Appearance.HideSelectionRow.Options.UseFont = true;
            this.MovimientoTreeList.Appearance.HideSelectionRow.Options.UseForeColor = true;
            this.MovimientoTreeList.Appearance.HorzLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(172)))), ((int)(((byte)(197)))), ((int)(((byte)(180)))));
            this.MovimientoTreeList.Appearance.HorzLine.Font = new System.Drawing.Font("Tahoma", 12F);
            this.MovimientoTreeList.Appearance.HorzLine.Options.UseBackColor = true;
            this.MovimientoTreeList.Appearance.HorzLine.Options.UseFont = true;
            this.MovimientoTreeList.Appearance.OddRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(244)))), ((int)(((byte)(236)))));
            this.MovimientoTreeList.Appearance.OddRow.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(244)))), ((int)(((byte)(236)))));
            this.MovimientoTreeList.Appearance.OddRow.Font = new System.Drawing.Font("Tahoma", 12F);
            this.MovimientoTreeList.Appearance.OddRow.ForeColor = System.Drawing.Color.Black;
            this.MovimientoTreeList.Appearance.OddRow.Options.UseBackColor = true;
            this.MovimientoTreeList.Appearance.OddRow.Options.UseBorderColor = true;
            this.MovimientoTreeList.Appearance.OddRow.Options.UseFont = true;
            this.MovimientoTreeList.Appearance.OddRow.Options.UseForeColor = true;
            this.MovimientoTreeList.Appearance.Preview.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(250)))), ((int)(((byte)(240)))));
            this.MovimientoTreeList.Appearance.Preview.Font = new System.Drawing.Font("Verdana", 7.5F);
            this.MovimientoTreeList.Appearance.Preview.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(104)))), ((int)(((byte)(130)))), ((int)(((byte)(134)))));
            this.MovimientoTreeList.Appearance.Preview.Options.UseBackColor = true;
            this.MovimientoTreeList.Appearance.Preview.Options.UseFont = true;
            this.MovimientoTreeList.Appearance.Preview.Options.UseForeColor = true;
            this.MovimientoTreeList.Appearance.Row.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(244)))), ((int)(((byte)(236)))));
            this.MovimientoTreeList.Appearance.Row.Font = new System.Drawing.Font("Tahoma", 12F);
            this.MovimientoTreeList.Appearance.Row.ForeColor = System.Drawing.Color.Black;
            this.MovimientoTreeList.Appearance.Row.Options.UseBackColor = true;
            this.MovimientoTreeList.Appearance.Row.Options.UseFont = true;
            this.MovimientoTreeList.Appearance.Row.Options.UseForeColor = true;
            this.MovimientoTreeList.Appearance.SelectedRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(159)))), ((int)(((byte)(201)))), ((int)(((byte)(207)))));
            this.MovimientoTreeList.Appearance.SelectedRow.Font = new System.Drawing.Font("Tahoma", 12F);
            this.MovimientoTreeList.Appearance.SelectedRow.ForeColor = System.Drawing.Color.Black;
            this.MovimientoTreeList.Appearance.SelectedRow.Options.UseBackColor = true;
            this.MovimientoTreeList.Appearance.SelectedRow.Options.UseFont = true;
            this.MovimientoTreeList.Appearance.SelectedRow.Options.UseForeColor = true;
            this.MovimientoTreeList.Appearance.TreeLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(117)))), ((int)(((byte)(136)))), ((int)(((byte)(122)))));
            this.MovimientoTreeList.Appearance.TreeLine.ForeColor = System.Drawing.Color.Black;
            this.MovimientoTreeList.Appearance.TreeLine.Options.UseBackColor = true;
            this.MovimientoTreeList.Appearance.TreeLine.Options.UseForeColor = true;
            this.MovimientoTreeList.Appearance.VertLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(172)))), ((int)(((byte)(197)))), ((int)(((byte)(180)))));
            this.MovimientoTreeList.Appearance.VertLine.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(117)))), ((int)(((byte)(136)))), ((int)(((byte)(122)))));
            this.MovimientoTreeList.Appearance.VertLine.Options.UseBackColor = true;
            this.MovimientoTreeList.Appearance.VertLine.Options.UseBorderColor = true;
            this.MovimientoTreeList.AppearancePrint.HeaderPanel.BackColor = System.Drawing.Color.Transparent;
            this.MovimientoTreeList.AppearancePrint.HeaderPanel.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold);
            this.MovimientoTreeList.AppearancePrint.HeaderPanel.Options.UseBackColor = true;
            this.MovimientoTreeList.AppearancePrint.HeaderPanel.Options.UseFont = true;
            this.MovimientoTreeList.BestFitVisibleOnly = true;
            this.MovimientoTreeList.Columns.AddRange(new DevExpress.XtraTreeList.Columns.TreeListColumn[] {
            this.colTurno,
            this.colCaja,
            this.colTipoMovimiento,
            this.colOperacion,
            this.colMovimientoId,
            this.colNoMovimiento,
            this.colNoVale,
            this.colDocumento,
            this.colEnvia,
            this.colRecibe,
            this.colFechaMovimiento,
            this.colCategoria,
            this.colProducto,
            this.colNombre,
            this.colUM,
            this.colCantidad,
            this.colCosto,
            this.colPrecio,
            this.colEstado});
            this.MovimientoTreeList.DataSource = this.movItemBindingSource;
            styleFormatCondition1.Appearance.BackColor = System.Drawing.Color.Red;
            styleFormatCondition1.Appearance.ForeColor = System.Drawing.Color.White;
            styleFormatCondition1.Appearance.Options.UseBackColor = true;
            styleFormatCondition1.Appearance.Options.UseForeColor = true;
            styleFormatCondition1.Column = this.colCantidad;
            styleFormatCondition1.Condition = DevExpress.XtraGrid.FormatConditionEnum.Less;
            styleFormatCondition1.Value1 = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.MovimientoTreeList.FormatConditions.AddRange(new DevExpress.XtraTreeList.StyleFormatConditions.StyleFormatCondition[] {
            styleFormatCondition1});
            this.MovimientoTreeList.KeyFieldName = "Id";
            this.MovimientoTreeList.Location = new System.Drawing.Point(0, 37);
            this.MovimientoTreeList.Name = "MovimientoTreeList";
            this.MovimientoTreeList.OptionsBehavior.AllowIncrementalSearch = true;
            this.MovimientoTreeList.OptionsBehavior.Editable = false;
            this.MovimientoTreeList.OptionsBehavior.EnableFiltering = true;
            this.MovimientoTreeList.OptionsNavigation.EnterMovesNextColumn = true;
            this.MovimientoTreeList.OptionsBehavior.ExpandNodesOnIncrementalSearch = true;
            this.MovimientoTreeList.OptionsBehavior.PopulateServiceColumns = true;
            this.MovimientoTreeList.OptionsNavigation.UseTabKey = true;
            this.MovimientoTreeList.OptionsFilter.FilterMode = DevExpress.XtraTreeList.FilterMode.Smart;
            this.MovimientoTreeList.OptionsFilter.ShowAllValuesInFilterPopup = true;
            this.MovimientoTreeList.OptionsFind.AllowFindPanel = true;
            this.MovimientoTreeList.OptionsLayout.AddNewColumns = false;
            this.MovimientoTreeList.OptionsMenu.EnableFooterMenu = false;
            this.MovimientoTreeList.OptionsPrint.PrintAllNodes = true;
            this.MovimientoTreeList.OptionsPrint.PrintPreview = true;
            this.MovimientoTreeList.OptionsPrint.PrintReportFooter = false;
            this.MovimientoTreeList.OptionsView.AutoWidth = false;
            this.MovimientoTreeList.OptionsView.EnableAppearanceEvenRow = true;
            this.MovimientoTreeList.OptionsView.EnableAppearanceOddRow = true;
            this.MovimientoTreeList.OptionsView.ShowIndicator = false;
            this.MovimientoTreeList.OptionsView.ShowSummaryFooter = true;
            this.MovimientoTreeList.ParentFieldName = "PadreId";
            this.MovimientoTreeList.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] {
            this.repositoryItemLookUpEdit1,
            this.repositoryItemHyperLinkEdit1});
            this.MovimientoTreeList.Size = new System.Drawing.Size(1047, 327);
            this.MovimientoTreeList.TabIndex = 0;
            this.MovimientoTreeList.TreeLineStyle = DevExpress.XtraTreeList.LineStyle.Solid;
            this.MovimientoTreeList.GetCustomSummaryValue += new DevExpress.XtraTreeList.GetCustomSummaryValueEventHandler(this.MovimientoTreeList_GetCustomSummaryValue);
            this.MovimientoTreeList.PopupMenuShowing += new DevExpress.XtraTreeList.PopupMenuShowingEventHandler(this.MovimientoTreeList_PopupMenuShowing);
            this.MovimientoTreeList.Click += new System.EventHandler(this.MovimientoTreeList_Click);
            // 
            // colTurno
            // 
            this.colTurno.Caption = "Turno";
            this.colTurno.FieldName = "Turno";
            this.colTurno.Name = "colTurno";
            this.colTurno.Visible = true;
            this.colTurno.VisibleIndex = 0;
            // 
            // colCaja
            // 
            this.colCaja.Caption = "Caja";
            this.colCaja.FieldName = "Caja";
            this.colCaja.Name = "colCaja";
            this.colCaja.Visible = true;
            this.colCaja.VisibleIndex = 1;
            // 
            // colTipoMovimiento
            // 
            this.colTipoMovimiento.FieldName = "TipoMovimiento";
            this.colTipoMovimiento.Name = "colTipoMovimiento";
            this.colTipoMovimiento.Visible = true;
            this.colTipoMovimiento.VisibleIndex = 2;
            this.colTipoMovimiento.Width = 73;
            // 
            // colOperacion
            // 
            this.colOperacion.Caption = "Operación";
            this.colOperacion.FieldName = "Operacion";
            this.colOperacion.Name = "colOperacion";
            this.colOperacion.Visible = true;
            this.colOperacion.VisibleIndex = 3;
            this.colOperacion.Width = 73;
            // 
            // colMovimientoId
            // 
            this.colMovimientoId.FieldName = "MovimientoId";
            this.colMovimientoId.Name = "colMovimientoId";
            // 
            // colNoMovimiento
            // 
            this.colNoMovimiento.ColumnEdit = this.repositoryItemHyperLinkEdit1;
            this.colNoMovimiento.FieldName = "NoMovimiento";
            this.colNoMovimiento.Name = "colNoMovimiento";
            this.colNoMovimiento.Visible = true;
            this.colNoMovimiento.VisibleIndex = 4;
            this.colNoMovimiento.Width = 73;
            // 
            // repositoryItemHyperLinkEdit1
            // 
            this.repositoryItemHyperLinkEdit1.AutoHeight = false;
            this.repositoryItemHyperLinkEdit1.Name = "repositoryItemHyperLinkEdit1";
            // 
            // colNoVale
            // 
            this.colNoVale.FieldName = "NoVale";
            this.colNoVale.Name = "colNoVale";
            this.colNoVale.Visible = true;
            this.colNoVale.VisibleIndex = 5;
            // 
            // colDocumento
            // 
            this.colDocumento.FieldName = "Documento";
            this.colDocumento.Name = "colDocumento";
            this.colDocumento.Visible = true;
            this.colDocumento.VisibleIndex = 7;
            // 
            // colEnvia
            // 
            this.colEnvia.Caption = "Envía";
            this.colEnvia.FieldName = "Envia";
            this.colEnvia.Name = "colEnvia";
            this.colEnvia.Visible = true;
            this.colEnvia.VisibleIndex = 6;
            this.colEnvia.Width = 73;
            // 
            // colRecibe
            // 
            this.colRecibe.Caption = "Recibe";
            this.colRecibe.FieldName = "Recibe";
            this.colRecibe.Name = "colRecibe";
            this.colRecibe.Visible = true;
            this.colRecibe.VisibleIndex = 8;
            // 
            // colFechaMovimiento
            // 
            this.colFechaMovimiento.AppearanceCell.Options.UseTextOptions = true;
            this.colFechaMovimiento.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colFechaMovimiento.AppearanceHeader.Options.UseTextOptions = true;
            this.colFechaMovimiento.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colFechaMovimiento.Caption = "Fecha";
            this.colFechaMovimiento.FieldName = "FechaMovimiento";
            this.colFechaMovimiento.Format.FormatString = "dd/MM/yyyy h:mm t";
            this.colFechaMovimiento.Format.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.colFechaMovimiento.Name = "colFechaMovimiento";
            this.colFechaMovimiento.Visible = true;
            this.colFechaMovimiento.VisibleIndex = 9;
            this.colFechaMovimiento.Width = 73;
            // 
            // colCategoria
            // 
            this.colCategoria.Caption = "Categoría";
            this.colCategoria.FieldName = "Categoria";
            this.colCategoria.Name = "colCategoria";
            this.colCategoria.ToolTip = "Categoría del Producto";
            this.colCategoria.Visible = true;
            this.colCategoria.VisibleIndex = 10;
            this.colCategoria.Width = 74;
            // 
            // colProducto
            // 
            this.colProducto.FieldName = "Producto";
            this.colProducto.Name = "colProducto";
            this.colProducto.Visible = true;
            this.colProducto.VisibleIndex = 11;
            this.colProducto.Width = 74;
            // 
            // colNombre
            // 
            this.colNombre.FieldName = "Nombre";
            this.colNombre.Name = "colNombre";
            this.colNombre.Visible = true;
            this.colNombre.VisibleIndex = 12;
            this.colNombre.Width = 74;
            // 
            // colUM
            // 
            this.colUM.AppearanceCell.Options.UseTextOptions = true;
            this.colUM.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colUM.AppearanceHeader.Options.UseTextOptions = true;
            this.colUM.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colUM.FieldName = "UM";
            this.colUM.Name = "colUM";
            this.colUM.Visible = true;
            this.colUM.VisibleIndex = 13;
            this.colUM.Width = 74;
            // 
            // colCosto
            // 
            this.colCosto.AppearanceHeader.Options.UseTextOptions = true;
            this.colCosto.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colCosto.FieldName = "Costo";
            this.colCosto.Format.FormatString = "#,###,###,##0.00000";
            this.colCosto.Format.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colCosto.Name = "colCosto";
            this.colCosto.Visible = true;
            this.colCosto.VisibleIndex = 15;
            this.colCosto.Width = 74;
            // 
            // colPrecio
            // 
            this.colPrecio.AppearanceHeader.Options.UseTextOptions = true;
            this.colPrecio.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colPrecio.FieldName = "Precio";
            this.colPrecio.Format.FormatString = "#,###,###,##0.00";
            this.colPrecio.Format.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colPrecio.Name = "colPrecio";
            this.colPrecio.Visible = true;
            this.colPrecio.VisibleIndex = 16;
            this.colPrecio.Width = 74;
            // 
            // colEstado
            // 
            this.colEstado.AppearanceCell.Options.UseTextOptions = true;
            this.colEstado.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colEstado.AppearanceHeader.Options.UseTextOptions = true;
            this.colEstado.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colEstado.Caption = "Estado";
            this.colEstado.ColumnEdit = this.repositoryItemLookUpEdit1;
            this.colEstado.FieldName = "EstadoRegistro";
            this.colEstado.Name = "colEstado";
            this.colEstado.Visible = true;
            this.colEstado.VisibleIndex = 17;
            // 
            // repositoryItemLookUpEdit1
            // 
            this.repositoryItemLookUpEdit1.AutoHeight = false;
            this.repositoryItemLookUpEdit1.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] {
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Value", "Valor")});
            this.repositoryItemLookUpEdit1.DataSource = this.EnumeradoEstadobindingSource;
            this.repositoryItemLookUpEdit1.DisplayMember = "Value";
            this.repositoryItemLookUpEdit1.Name = "repositoryItemLookUpEdit1";
            this.repositoryItemLookUpEdit1.NullText = "";
            this.repositoryItemLookUpEdit1.ValueMember = "Key";
            // 
            // movItemBindingSource
            // 
            this.movItemBindingSource.DataSource = typeof(CajaComun.Datos.MovimientoDetalleReal);
            // 
            // Len20RepositoryItemTextEdit
            // 
            this.Len20RepositoryItemTextEdit.AutoHeight = false;
            this.Len20RepositoryItemTextEdit.MaxLength = 20;
            this.Len20RepositoryItemTextEdit.Name = "Len20RepositoryItemTextEdit";
            // 
            // repositoryItemTextEdit2
            // 
            this.repositoryItemTextEdit2.AutoHeight = false;
            this.repositoryItemTextEdit2.MaxLength = 100;
            this.repositoryItemTextEdit2.Name = "repositoryItemTextEdit2";
            // 
            // repositoryItemSpinEdit1
            // 
            this.repositoryItemSpinEdit1.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton()});
            this.repositoryItemSpinEdit1.MaxValue = new decimal(new int[] {
            100,
            0,
            0,
            0});
            this.repositoryItemSpinEdit1.MinValue = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.repositoryItemSpinEdit1.Name = "repositoryItemSpinEdit1";
            // 
            // repositoryItemImageEdit1
            // 
            this.repositoryItemImageEdit1.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.repositoryItemImageEdit1.Name = "repositoryItemImageEdit1";
            // 
            // radPanel4
            // 
            this.radPanel4.Controls.Add(this.FiltrarButton);
            this.radPanel4.Controls.Add(this.ImprimirExcelButton);
            this.radPanel4.Controls.Add(this.radLabel4);
            this.radPanel4.Controls.Add(this.FHastaradDateTimePicker);
            this.radPanel4.Controls.Add(this.radLabel5);
            this.radPanel4.Controls.Add(this.FDesderadDateTimePicker);
            this.radPanel4.Dock = System.Windows.Forms.DockStyle.Top;
            this.radPanel4.Location = new System.Drawing.Point(0, 0);
            this.radPanel4.Name = "radPanel4";
            this.radPanel4.Size = new System.Drawing.Size(1047, 38);
            this.radPanel4.TabIndex = 8;
            // 
            // FiltrarButton
            // 
            this.FiltrarButton.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FiltrarButton.Image = global::Caja.Properties.Resources.Filtrar_24x24;
            this.FiltrarButton.Location = new System.Drawing.Point(485, 3);
            this.FiltrarButton.Name = "FiltrarButton";
            this.FiltrarButton.Size = new System.Drawing.Size(88, 31);
            this.FiltrarButton.TabIndex = 2;
            this.FiltrarButton.Tag = "";
            this.FiltrarButton.Text = "&Filtrar";
            this.FiltrarButton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.FiltrarButton.ToolTipTextNeeded += new Telerik.WinControls.ToolTipTextNeededEventHandler(this.Button_ToolTipTextNeeded);
            this.FiltrarButton.Click += new System.EventHandler(this.FiltrarButton_Click);
            // 
            // ImprimirExcelButton
            // 
            this.ImprimirExcelButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.ImprimirExcelButton.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ImprimirExcelButton.Image = global::Caja.Properties.Resources.print_24x24;
            this.ImprimirExcelButton.Location = new System.Drawing.Point(956, 3);
            this.ImprimirExcelButton.Name = "ImprimirExcelButton";
            this.ImprimirExcelButton.Size = new System.Drawing.Size(88, 31);
            this.ImprimirExcelButton.TabIndex = 3;
            this.ImprimirExcelButton.Tag = "";
            this.ImprimirExcelButton.Text = "&Imprimir";
            this.ImprimirExcelButton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.ImprimirExcelButton.ToolTipTextNeeded += new Telerik.WinControls.ToolTipTextNeededEventHandler(this.Button_ToolTipTextNeeded);
            this.ImprimirExcelButton.Click += new System.EventHandler(this.ImprimirExcelButton_Click);
            // 
            // radLabel4
            // 
            this.radLabel4.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.radLabel4.Location = new System.Drawing.Point(244, 6);
            this.radLabel4.Name = "radLabel4";
            this.radLabel4.Size = new System.Drawing.Size(52, 25);
            this.radLabel4.TabIndex = 20;
            this.radLabel4.Text = "Hasta:";
            // 
            // FHastaradDateTimePicker
            // 
            this.FHastaradDateTimePicker.Culture = new System.Globalization.CultureInfo("es-CO");
            this.FHastaradDateTimePicker.CustomFormat = "dd/MM/yyyy h:mm t";
            this.FHastaradDateTimePicker.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FHastaradDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.FHastaradDateTimePicker.Location = new System.Drawing.Point(302, 6);
            this.FHastaradDateTimePicker.Name = "FHastaradDateTimePicker";
            this.FHastaradDateTimePicker.Size = new System.Drawing.Size(167, 27);
            this.FHastaradDateTimePicker.TabIndex = 1;
            this.FHastaradDateTimePicker.TabStop = false;
            this.FHastaradDateTimePicker.Text = "17/05/2013 12:06 a";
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
            this.FDesderadDateTimePicker.CustomFormat = "dd/MM/yyyy h:mm t";
            this.FDesderadDateTimePicker.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FDesderadDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.FDesderadDateTimePicker.Location = new System.Drawing.Point(63, 6);
            this.FDesderadDateTimePicker.Name = "FDesderadDateTimePicker";
            this.FDesderadDateTimePicker.Size = new System.Drawing.Size(167, 27);
            this.FDesderadDateTimePicker.TabIndex = 0;
            this.FDesderadDateTimePicker.TabStop = false;
            this.FDesderadDateTimePicker.Text = "17/05/2013 12:06 a";
            this.FDesderadDateTimePicker.Value = new System.DateTime(2013, 5, 17, 0, 6, 30, 727);
            // 
            // MovimientosArbol
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1047, 364);
            this.Controls.Add(this.radPanel4);
            this.Controls.Add(this.MovimientoTreeList);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "MovimientosArbol";
            this.Text = "Movimientos";
            this.Load += new System.EventHandler(this.MovimientosArbol_Load);
            ((System.ComponentModel.ISupportInitialize)(this.MovimientoTreeList)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemHyperLinkEdit1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemLookUpEdit1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.EnumeradoEstadobindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.movItemBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Len20RepositoryItemTextEdit)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemTextEdit2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemSpinEdit1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemImageEdit1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radPanel4)).EndInit();
            this.radPanel4.ResumeLayout(false);
            this.radPanel4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.FiltrarButton)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ImprimirExcelButton)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.FHastaradDateTimePicker)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radLabel5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.FDesderadDateTimePicker)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private DLTreeList MovimientoTreeList;
        private DevExpress.XtraEditors.Repository.RepositoryItemTextEdit Len20RepositoryItemTextEdit;
        private DevExpress.XtraEditors.Repository.RepositoryItemTextEdit repositoryItemTextEdit2;
        private DevExpress.XtraEditors.Repository.RepositoryItemSpinEdit repositoryItemSpinEdit1;
        private DevExpress.XtraEditors.Repository.RepositoryItemImageEdit repositoryItemImageEdit1;
        private Telerik.WinControls.UI.RadPanel radPanel4;
        private Telerik.WinControls.UI.RadButton ImprimirExcelButton;
        private Telerik.WinControls.UI.RadLabel radLabel4;
        private Telerik.WinControls.UI.RadDateTimePicker FHastaradDateTimePicker;
        private Telerik.WinControls.UI.RadLabel radLabel5;
        private Telerik.WinControls.UI.RadDateTimePicker FDesderadDateTimePicker;
        private System.Windows.Forms.BindingSource movItemBindingSource;
        private DevExpress.XtraTreeList.Columns.TreeListColumn colTipoMovimiento;
        private DevExpress.XtraTreeList.Columns.TreeListColumn colOperacion;
        private DevExpress.XtraTreeList.Columns.TreeListColumn colNoMovimiento;
        private DevExpress.XtraTreeList.Columns.TreeListColumn colEnvia;
        private DevExpress.XtraTreeList.Columns.TreeListColumn colFechaMovimiento;
        private DevExpress.XtraTreeList.Columns.TreeListColumn colCategoria;
        private DevExpress.XtraTreeList.Columns.TreeListColumn colProducto;
        private DevExpress.XtraTreeList.Columns.TreeListColumn colNombre;
        private DevExpress.XtraTreeList.Columns.TreeListColumn colUM;
        private DevExpress.XtraTreeList.Columns.TreeListColumn colCantidad;
        private DevExpress.XtraTreeList.Columns.TreeListColumn colCosto;
        private DevExpress.XtraTreeList.Columns.TreeListColumn colPrecio;
        private DevExpress.XtraTreeList.Columns.TreeListColumn colTurno;
        private DevExpress.XtraTreeList.Columns.TreeListColumn colCaja;
        private DevExpress.XtraTreeList.Columns.TreeListColumn colEstado;
        private DevExpress.XtraTreeList.Columns.TreeListColumn colMovimientoId;
        private Telerik.WinControls.UI.RadButton FiltrarButton;
        private DevExpress.XtraTreeList.Columns.TreeListColumn colNoVale;
        private System.Windows.Forms.BindingSource EnumeradoEstadobindingSource;
        private DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit repositoryItemLookUpEdit1;
        private DevExpress.XtraTreeList.Columns.TreeListColumn colRecibe;
        private DevExpress.XtraTreeList.Columns.TreeListColumn colDocumento;
        private DevExpress.XtraEditors.Repository.RepositoryItemHyperLinkEdit repositoryItemHyperLinkEdit1;
    }
}