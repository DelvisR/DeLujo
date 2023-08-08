using Caja.Controles;

namespace Caja.Interfaces
{
    partial class Areas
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
            this.areasMedidaBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.EnumeradoEstadobindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.AreasgridControl = new Caja.Controles.CajaGridControl();
            this.AreasgridView = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colCodigo = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repositoryItemTextEdit3 = new DevExpress.XtraEditors.Repository.RepositoryItemTextEdit();
            this.colNombre = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repositoryItemTextEdit1 = new DevExpress.XtraEditors.Repository.RepositoryItemTextEdit();
            this.colAbreviatura = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repositoryItemTextEdit2 = new DevExpress.XtraEditors.Repository.RepositoryItemTextEdit();
            this.colTipoArea = new DevExpress.XtraGrid.Columns.GridColumn();
            this.TipoAreaSearchLookUpEdit = new Caja.Controles.RepositoryItemDLSearchLookUpEdit();
            this.TipAreabindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.repositoryItemSearchLookUpEdit1View = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.TipCodigo = new DevExpress.XtraGrid.Columns.GridColumn();
            this.TipNombre = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colPorcientoPago = new DevExpress.XtraGrid.Columns.GridColumn();
            this.PorPagoItemCalcEdit = new DevExpress.XtraEditors.Repository.RepositoryItemCalcEdit();
            this.colImpresora = new DevExpress.XtraGrid.Columns.GridColumn();
            this.ImpresoraRepositoryItemComboBox = new DevExpress.XtraEditors.Repository.RepositoryItemComboBox();
            this.colPapel = new DevExpress.XtraGrid.Columns.GridColumn();
            this.PapelRepositoryItemComboBox = new DevExpress.XtraEditors.Repository.RepositoryItemComboBox();
            this.colEsInterna = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colComun = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colEsAlmacen = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colImprimeVale = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colEstadoRegistro = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repositoryItemLookUpEdit1 = new DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit();
            this.tipoAreaBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.layoutControl1 = new DevExpress.XtraLayout.LayoutControl();
            this.layoutControlGroup1 = new DevExpress.XtraLayout.LayoutControlGroup();
            this.layoutControlItem1 = new DevExpress.XtraLayout.LayoutControlItem();
            this.printDocument1 = new System.Drawing.Printing.PrintDocument();
            ((System.ComponentModel.ISupportInitialize)(this.areasMedidaBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.EnumeradoEstadobindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.AreasgridControl)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.AreasgridView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemTextEdit3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemTextEdit1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemTextEdit2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.TipoAreaSearchLookUpEdit)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.TipAreabindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemSearchLookUpEdit1View)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PorPagoItemCalcEdit)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ImpresoraRepositoryItemComboBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PapelRepositoryItemComboBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemLookUpEdit1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tipoAreaBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl1)).BeginInit();
            this.layoutControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem1)).BeginInit();
            this.SuspendLayout();
            // 
            // areasMedidaBindingSource
            // 
            this.areasMedidaBindingSource.DataSource = typeof(CajaComun.Datos.Area);
            // 
            // AreasgridControl
            // 
            this.AreasgridControl.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.AreasgridControl.Cursor = System.Windows.Forms.Cursors.Default;
            this.AreasgridControl.DataSource = this.areasMedidaBindingSource;
            this.AreasgridControl.DContext = null;
            this.AreasgridControl.EmbeddedNavigator.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.AreasgridControl.Location = new System.Drawing.Point(3, 2);
            this.AreasgridControl.MainView = this.AreasgridView;
            this.AreasgridControl.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.AreasgridControl.MostrarBotonEliminarEnViews = "AreasgridView";
            this.AreasgridControl.MostrarBotonImprimirEnViews = null;
            this.AreasgridControl.Name = "AreasgridControl";
            this.AreasgridControl.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] {
            this.repositoryItemTextEdit1,
            this.repositoryItemTextEdit2,
            this.repositoryItemLookUpEdit1,
            this.ImpresoraRepositoryItemComboBox,
            this.PapelRepositoryItemComboBox,
            this.TipoAreaSearchLookUpEdit,
            this.PorPagoItemCalcEdit,
            this.repositoryItemTextEdit3});
            this.AreasgridControl.ShowOnlyPredefinedDetails = true;
            this.AreasgridControl.Size = new System.Drawing.Size(1354, 583);
            this.AreasgridControl.TabIndex = 1;
            this.AreasgridControl.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.AreasgridView});
            // 
            // AreasgridView
            // 
            this.AreasgridView.Appearance.ColumnFilterButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.AreasgridView.Appearance.ColumnFilterButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.AreasgridView.Appearance.ColumnFilterButton.ForeColor = System.Drawing.Color.Black;
            this.AreasgridView.Appearance.ColumnFilterButton.Options.UseBackColor = true;
            this.AreasgridView.Appearance.ColumnFilterButton.Options.UseBorderColor = true;
            this.AreasgridView.Appearance.ColumnFilterButton.Options.UseForeColor = true;
            this.AreasgridView.Appearance.ColumnFilterButtonActive.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(240)))), ((int)(((byte)(163)))));
            this.AreasgridView.Appearance.ColumnFilterButtonActive.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(240)))), ((int)(((byte)(163)))));
            this.AreasgridView.Appearance.ColumnFilterButtonActive.ForeColor = System.Drawing.Color.Black;
            this.AreasgridView.Appearance.ColumnFilterButtonActive.Options.UseBackColor = true;
            this.AreasgridView.Appearance.ColumnFilterButtonActive.Options.UseBorderColor = true;
            this.AreasgridView.Appearance.ColumnFilterButtonActive.Options.UseForeColor = true;
            this.AreasgridView.Appearance.Empty.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.AreasgridView.Appearance.Empty.BackColor2 = System.Drawing.Color.White;
            this.AreasgridView.Appearance.Empty.Options.UseBackColor = true;
            this.AreasgridView.Appearance.EvenRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(173)))));
            this.AreasgridView.Appearance.EvenRow.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(173)))));
            this.AreasgridView.Appearance.EvenRow.ForeColor = System.Drawing.Color.Black;
            this.AreasgridView.Appearance.EvenRow.Options.UseBackColor = true;
            this.AreasgridView.Appearance.EvenRow.Options.UseBorderColor = true;
            this.AreasgridView.Appearance.EvenRow.Options.UseForeColor = true;
            this.AreasgridView.Appearance.FilterCloseButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.AreasgridView.Appearance.FilterCloseButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.AreasgridView.Appearance.FilterCloseButton.ForeColor = System.Drawing.Color.Black;
            this.AreasgridView.Appearance.FilterCloseButton.Options.UseBackColor = true;
            this.AreasgridView.Appearance.FilterCloseButton.Options.UseBorderColor = true;
            this.AreasgridView.Appearance.FilterCloseButton.Options.UseForeColor = true;
            this.AreasgridView.Appearance.FilterPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.AreasgridView.Appearance.FilterPanel.BackColor2 = System.Drawing.Color.White;
            this.AreasgridView.Appearance.FilterPanel.Font = new System.Drawing.Font("Tahoma", 10F);
            this.AreasgridView.Appearance.FilterPanel.ForeColor = System.Drawing.Color.Black;
            this.AreasgridView.Appearance.FilterPanel.Options.UseBackColor = true;
            this.AreasgridView.Appearance.FilterPanel.Options.UseFont = true;
            this.AreasgridView.Appearance.FilterPanel.Options.UseForeColor = true;
            this.AreasgridView.Appearance.FixedLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(159)))), ((int)(((byte)(69)))));
            this.AreasgridView.Appearance.FixedLine.Options.UseBackColor = true;
            this.AreasgridView.Appearance.FocusedCell.BackColor = System.Drawing.Color.White;
            this.AreasgridView.Appearance.FocusedCell.ForeColor = System.Drawing.Color.Black;
            this.AreasgridView.Appearance.FocusedCell.Options.UseBackColor = true;
            this.AreasgridView.Appearance.FocusedCell.Options.UseForeColor = true;
            this.AreasgridView.Appearance.FocusedRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(129)))), ((int)(((byte)(152)))), ((int)(((byte)(49)))));
            this.AreasgridView.Appearance.FocusedRow.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(144)))), ((int)(((byte)(167)))), ((int)(((byte)(62)))));
            this.AreasgridView.Appearance.FocusedRow.Font = new System.Drawing.Font("Tahoma", 12F);
            this.AreasgridView.Appearance.FocusedRow.ForeColor = System.Drawing.Color.White;
            this.AreasgridView.Appearance.FocusedRow.Options.UseBackColor = true;
            this.AreasgridView.Appearance.FocusedRow.Options.UseBorderColor = true;
            this.AreasgridView.Appearance.FocusedRow.Options.UseFont = true;
            this.AreasgridView.Appearance.FocusedRow.Options.UseForeColor = true;
            this.AreasgridView.Appearance.FooterPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.AreasgridView.Appearance.FooterPanel.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.AreasgridView.Appearance.FooterPanel.Font = new System.Drawing.Font("Tahoma", 10F);
            this.AreasgridView.Appearance.FooterPanel.ForeColor = System.Drawing.Color.Black;
            this.AreasgridView.Appearance.FooterPanel.Options.UseBackColor = true;
            this.AreasgridView.Appearance.FooterPanel.Options.UseBorderColor = true;
            this.AreasgridView.Appearance.FooterPanel.Options.UseFont = true;
            this.AreasgridView.Appearance.FooterPanel.Options.UseForeColor = true;
            this.AreasgridView.Appearance.GroupButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.AreasgridView.Appearance.GroupButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.AreasgridView.Appearance.GroupButton.ForeColor = System.Drawing.Color.Black;
            this.AreasgridView.Appearance.GroupButton.Options.UseBackColor = true;
            this.AreasgridView.Appearance.GroupButton.Options.UseBorderColor = true;
            this.AreasgridView.Appearance.GroupButton.Options.UseForeColor = true;
            this.AreasgridView.Appearance.GroupFooter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.AreasgridView.Appearance.GroupFooter.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.AreasgridView.Appearance.GroupFooter.Font = new System.Drawing.Font("Tahoma", 10F);
            this.AreasgridView.Appearance.GroupFooter.ForeColor = System.Drawing.Color.Black;
            this.AreasgridView.Appearance.GroupFooter.Options.UseBackColor = true;
            this.AreasgridView.Appearance.GroupFooter.Options.UseBorderColor = true;
            this.AreasgridView.Appearance.GroupFooter.Options.UseFont = true;
            this.AreasgridView.Appearance.GroupFooter.Options.UseForeColor = true;
            this.AreasgridView.Appearance.GroupPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.AreasgridView.Appearance.GroupPanel.BackColor2 = System.Drawing.Color.White;
            this.AreasgridView.Appearance.GroupPanel.Font = new System.Drawing.Font("Tahoma", 10F);
            this.AreasgridView.Appearance.GroupPanel.ForeColor = System.Drawing.Color.Black;
            this.AreasgridView.Appearance.GroupPanel.Options.UseBackColor = true;
            this.AreasgridView.Appearance.GroupPanel.Options.UseFont = true;
            this.AreasgridView.Appearance.GroupPanel.Options.UseForeColor = true;
            this.AreasgridView.Appearance.GroupRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.AreasgridView.Appearance.GroupRow.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.AreasgridView.Appearance.GroupRow.Font = new System.Drawing.Font("Tahoma", 10F);
            this.AreasgridView.Appearance.GroupRow.ForeColor = System.Drawing.Color.Black;
            this.AreasgridView.Appearance.GroupRow.Options.UseBackColor = true;
            this.AreasgridView.Appearance.GroupRow.Options.UseBorderColor = true;
            this.AreasgridView.Appearance.GroupRow.Options.UseFont = true;
            this.AreasgridView.Appearance.GroupRow.Options.UseForeColor = true;
            this.AreasgridView.Appearance.HeaderPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(214)))), ((int)(((byte)(115)))));
            this.AreasgridView.Appearance.HeaderPanel.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(214)))), ((int)(((byte)(115)))));
            this.AreasgridView.Appearance.HeaderPanel.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold);
            this.AreasgridView.Appearance.HeaderPanel.ForeColor = System.Drawing.Color.Black;
            this.AreasgridView.Appearance.HeaderPanel.Options.UseBackColor = true;
            this.AreasgridView.Appearance.HeaderPanel.Options.UseBorderColor = true;
            this.AreasgridView.Appearance.HeaderPanel.Options.UseFont = true;
            this.AreasgridView.Appearance.HeaderPanel.Options.UseForeColor = true;
            this.AreasgridView.Appearance.HideSelectionRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(176)))), ((int)(((byte)(84)))));
            this.AreasgridView.Appearance.HideSelectionRow.ForeColor = System.Drawing.Color.White;
            this.AreasgridView.Appearance.HideSelectionRow.Options.UseBackColor = true;
            this.AreasgridView.Appearance.HideSelectionRow.Options.UseForeColor = true;
            this.AreasgridView.Appearance.HorzLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.AreasgridView.Appearance.HorzLine.Options.UseBackColor = true;
            this.AreasgridView.Appearance.OddRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(240)))), ((int)(((byte)(163)))));
            this.AreasgridView.Appearance.OddRow.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(240)))), ((int)(((byte)(163)))));
            this.AreasgridView.Appearance.OddRow.ForeColor = System.Drawing.Color.Black;
            this.AreasgridView.Appearance.OddRow.Options.UseBackColor = true;
            this.AreasgridView.Appearance.OddRow.Options.UseBorderColor = true;
            this.AreasgridView.Appearance.OddRow.Options.UseForeColor = true;
            this.AreasgridView.Appearance.Preview.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(255)))), ((int)(((byte)(220)))));
            this.AreasgridView.Appearance.Preview.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(255)))), ((int)(((byte)(220)))));
            this.AreasgridView.Appearance.Preview.Font = new System.Drawing.Font("Verdana", 7.5F);
            this.AreasgridView.Appearance.Preview.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(157)))), ((int)(((byte)(177)))), ((int)(((byte)(90)))));
            this.AreasgridView.Appearance.Preview.Options.UseBackColor = true;
            this.AreasgridView.Appearance.Preview.Options.UseBorderColor = true;
            this.AreasgridView.Appearance.Preview.Options.UseFont = true;
            this.AreasgridView.Appearance.Preview.Options.UseForeColor = true;
            this.AreasgridView.Appearance.Row.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(173)))));
            this.AreasgridView.Appearance.Row.Font = new System.Drawing.Font("Tahoma", 12F);
            this.AreasgridView.Appearance.Row.ForeColor = System.Drawing.Color.Black;
            this.AreasgridView.Appearance.Row.Options.UseBackColor = true;
            this.AreasgridView.Appearance.Row.Options.UseFont = true;
            this.AreasgridView.Appearance.Row.Options.UseForeColor = true;
            this.AreasgridView.Appearance.RowSeparator.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.AreasgridView.Appearance.RowSeparator.BackColor2 = System.Drawing.Color.White;
            this.AreasgridView.Appearance.RowSeparator.Options.UseBackColor = true;
            this.AreasgridView.Appearance.SelectedRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(144)))), ((int)(((byte)(167)))), ((int)(((byte)(62)))));
            this.AreasgridView.Appearance.SelectedRow.Options.UseBackColor = true;
            this.AreasgridView.Appearance.TopNewRow.BackColor = System.Drawing.Color.White;
            this.AreasgridView.Appearance.TopNewRow.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Italic);
            this.AreasgridView.Appearance.TopNewRow.Options.UseBackColor = true;
            this.AreasgridView.Appearance.TopNewRow.Options.UseFont = true;
            this.AreasgridView.Appearance.VertLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.AreasgridView.Appearance.VertLine.Options.UseBackColor = true;
            this.AreasgridView.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colCodigo,
            this.colNombre,
            this.colAbreviatura,
            this.colTipoArea,
            this.colPorcientoPago,
            this.colImpresora,
            this.colPapel,
            this.colEsInterna,
            this.colComun,
            this.colEsAlmacen,
            this.colImprimeVale,
            this.colEstadoRegistro});
            this.AreasgridView.DetailHeight = 431;
            this.AreasgridView.GridControl = this.AreasgridControl;
            this.AreasgridView.Name = "AreasgridView";
            this.AreasgridView.OptionsBehavior.AllowDeleteRows = DevExpress.Utils.DefaultBoolean.False;
            this.AreasgridView.OptionsCustomization.AllowGroup = false;
            this.AreasgridView.OptionsCustomization.AllowQuickHideColumns = false;
            this.AreasgridView.OptionsDetail.EnableMasterViewMode = false;
            this.AreasgridView.OptionsNavigation.AutoFocusNewRow = true;
            this.AreasgridView.OptionsNavigation.EnterMoveNextColumn = true;
            this.AreasgridView.OptionsView.EnableAppearanceEvenRow = true;
            this.AreasgridView.OptionsView.EnableAppearanceOddRow = true;
            this.AreasgridView.OptionsView.NewItemRowPosition = DevExpress.XtraGrid.Views.Grid.NewItemRowPosition.Bottom;
            this.AreasgridView.OptionsView.RowAutoHeight = true;
            this.AreasgridView.OptionsView.ShowGroupPanel = false;
            this.AreasgridView.SortInfo.AddRange(new DevExpress.XtraGrid.Columns.GridColumnSortInfo[] {
            new DevExpress.XtraGrid.Columns.GridColumnSortInfo(this.colCodigo, DevExpress.Data.ColumnSortOrder.Ascending)});
            this.AreasgridView.InitNewRow += new DevExpress.XtraGrid.Views.Grid.InitNewRowEventHandler(this.AreasgridView_InitNewRow);
            this.AreasgridView.ShownEditor += new System.EventHandler(this.AreasgridView_ShownEditor);
            this.AreasgridView.CellValueChanged += new DevExpress.XtraGrid.Views.Base.CellValueChangedEventHandler(this.AreasgridView_CellValueChanged);
            this.AreasgridView.ValidateRow += new DevExpress.XtraGrid.Views.Base.ValidateRowEventHandler(this.AreasgridView_ValidateRow);
            this.AreasgridView.ValidatingEditor += new DevExpress.XtraEditors.Controls.BaseContainerValidateEditorEventHandler(this.AreasgridView_ValidatingEditor);
            // 
            // colCodigo
            // 
            this.colCodigo.Caption = "Código";
            this.colCodigo.ColumnEdit = this.repositoryItemTextEdit3;
            this.colCodigo.FieldName = "Codigo";
            this.colCodigo.MinWidth = 27;
            this.colCodigo.Name = "colCodigo";
            this.colCodigo.Visible = true;
            this.colCodigo.VisibleIndex = 0;
            this.colCodigo.Width = 108;
            // 
            // repositoryItemTextEdit3
            // 
            this.repositoryItemTextEdit3.AutoHeight = false;
            this.repositoryItemTextEdit3.MaxLength = 10;
            this.repositoryItemTextEdit3.Name = "repositoryItemTextEdit3";
            // 
            // colNombre
            // 
            this.colNombre.Caption = "Área";
            this.colNombre.ColumnEdit = this.repositoryItemTextEdit1;
            this.colNombre.FieldName = "NombreArea";
            this.colNombre.MinWidth = 27;
            this.colNombre.Name = "colNombre";
            this.colNombre.ToolTip = "Nombre descriptivo del Área";
            this.colNombre.Visible = true;
            this.colNombre.VisibleIndex = 1;
            this.colNombre.Width = 167;
            // 
            // repositoryItemTextEdit1
            // 
            this.repositoryItemTextEdit1.MaxLength = 50;
            this.repositoryItemTextEdit1.Name = "repositoryItemTextEdit1";
            // 
            // colAbreviatura
            // 
            this.colAbreviatura.ColumnEdit = this.repositoryItemTextEdit2;
            this.colAbreviatura.FieldName = "Abreviatura";
            this.colAbreviatura.MaxWidth = 333;
            this.colAbreviatura.MinWidth = 27;
            this.colAbreviatura.Name = "colAbreviatura";
            this.colAbreviatura.ToolTip = "Pequeña abreviatura del nombre del área";
            this.colAbreviatura.Visible = true;
            this.colAbreviatura.VisibleIndex = 2;
            this.colAbreviatura.Width = 116;
            // 
            // repositoryItemTextEdit2
            // 
            this.repositoryItemTextEdit2.MaxLength = 20;
            this.repositoryItemTextEdit2.Name = "repositoryItemTextEdit2";
            // 
            // colTipoArea
            // 
            this.colTipoArea.Caption = "Tipo de Área";
            this.colTipoArea.ColumnEdit = this.TipoAreaSearchLookUpEdit;
            this.colTipoArea.FieldName = "TipoAreaId";
            this.colTipoArea.MinWidth = 27;
            this.colTipoArea.Name = "colTipoArea";
            this.colTipoArea.ToolTip = "Tipo de Área a que pertenece";
            this.colTipoArea.Visible = true;
            this.colTipoArea.VisibleIndex = 3;
            this.colTipoArea.Width = 93;
            // 
            // TipoAreaSearchLookUpEdit
            // 
            this.TipoAreaSearchLookUpEdit.AutoHeight = false;
            this.TipoAreaSearchLookUpEdit.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.TipoAreaSearchLookUpEdit.DataSource = this.TipAreabindingSource;
            this.TipoAreaSearchLookUpEdit.DisplayMember = "Codigo";
            this.TipoAreaSearchLookUpEdit.Name = "TipoAreaSearchLookUpEdit";
            this.TipoAreaSearchLookUpEdit.NullText = "";
            this.TipoAreaSearchLookUpEdit.PopupView = this.repositoryItemSearchLookUpEdit1View;
            this.TipoAreaSearchLookUpEdit.ShowFooter = false;
            this.TipoAreaSearchLookUpEdit.ValueMember = "TipoAreaId";
            // 
            // TipAreabindingSource
            // 
            this.TipAreabindingSource.DataSource = typeof(CajaComun.Datos.TipoArea);
            // 
            // repositoryItemSearchLookUpEdit1View
            // 
            this.repositoryItemSearchLookUpEdit1View.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.TipCodigo,
            this.TipNombre});
            this.repositoryItemSearchLookUpEdit1View.DetailHeight = 431;
            this.repositoryItemSearchLookUpEdit1View.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
            this.repositoryItemSearchLookUpEdit1View.Name = "repositoryItemSearchLookUpEdit1View";
            this.repositoryItemSearchLookUpEdit1View.OptionsBehavior.AllowAddRows = DevExpress.Utils.DefaultBoolean.False;
            this.repositoryItemSearchLookUpEdit1View.OptionsBehavior.AllowDeleteRows = DevExpress.Utils.DefaultBoolean.False;
            this.repositoryItemSearchLookUpEdit1View.OptionsBehavior.AutoUpdateTotalSummary = false;
            this.repositoryItemSearchLookUpEdit1View.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.repositoryItemSearchLookUpEdit1View.OptionsView.ShowGroupPanel = false;
            // 
            // TipCodigo
            // 
            this.TipCodigo.Caption = "Código";
            this.TipCodigo.FieldName = "Codigo";
            this.TipCodigo.MinWidth = 27;
            this.TipCodigo.Name = "TipCodigo";
            this.TipCodigo.Visible = true;
            this.TipCodigo.VisibleIndex = 0;
            this.TipCodigo.Width = 40;
            // 
            // TipNombre
            // 
            this.TipNombre.Caption = "Tipo Área";
            this.TipNombre.FieldName = "Descripcion";
            this.TipNombre.MinWidth = 27;
            this.TipNombre.Name = "TipNombre";
            this.TipNombre.Visible = true;
            this.TipNombre.VisibleIndex = 1;
            this.TipNombre.Width = 267;
            // 
            // colPorcientoPago
            // 
            this.colPorcientoPago.Caption = "% Sobre Precio";
            this.colPorcientoPago.ColumnEdit = this.PorPagoItemCalcEdit;
            this.colPorcientoPago.FieldName = "PorcientoPagar";
            this.colPorcientoPago.MinWidth = 27;
            this.colPorcientoPago.Name = "colPorcientoPago";
            this.colPorcientoPago.ToolTip = "Porciento de Incremento (o decremento, si es negativo) sobre el precio Oficial de" +
    " Venta";
            this.colPorcientoPago.Visible = true;
            this.colPorcientoPago.VisibleIndex = 4;
            this.colPorcientoPago.Width = 124;
            // 
            // PorPagoItemCalcEdit
            // 
            this.PorPagoItemCalcEdit.AutoHeight = false;
            this.PorPagoItemCalcEdit.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.PorPagoItemCalcEdit.Mask.BeepOnError = true;
            this.PorPagoItemCalcEdit.Mask.EditMask = "\\d{0,10}(\\.\\d{1,5})?";
            this.PorPagoItemCalcEdit.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.RegEx;
            this.PorPagoItemCalcEdit.Mask.ShowPlaceHolders = false;
            this.PorPagoItemCalcEdit.Name = "PorPagoItemCalcEdit";
            // 
            // colImpresora
            // 
            this.colImpresora.Caption = "Impresora";
            this.colImpresora.ColumnEdit = this.ImpresoraRepositoryItemComboBox;
            this.colImpresora.FieldName = "NombreImpresora";
            this.colImpresora.MinWidth = 27;
            this.colImpresora.Name = "colImpresora";
            this.colImpresora.Visible = true;
            this.colImpresora.VisibleIndex = 5;
            this.colImpresora.Width = 156;
            // 
            // ImpresoraRepositoryItemComboBox
            // 
            this.ImpresoraRepositoryItemComboBox.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.ImpresoraRepositoryItemComboBox.MaxLength = 50;
            this.ImpresoraRepositoryItemComboBox.Name = "ImpresoraRepositoryItemComboBox";
            // 
            // colPapel
            // 
            this.colPapel.Caption = "Tipo Papel";
            this.colPapel.ColumnEdit = this.PapelRepositoryItemComboBox;
            this.colPapel.FieldName = "TamanoPapel";
            this.colPapel.MinWidth = 27;
            this.colPapel.Name = "colPapel";
            this.colPapel.OptionsColumn.FixedWidth = true;
            this.colPapel.Width = 180;
            // 
            // PapelRepositoryItemComboBox
            // 
            this.PapelRepositoryItemComboBox.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.PapelRepositoryItemComboBox.MaxLength = 25;
            this.PapelRepositoryItemComboBox.Name = "PapelRepositoryItemComboBox";
            // 
            // colEsInterna
            // 
            this.colEsInterna.AppearanceHeader.Options.UseTextOptions = true;
            this.colEsInterna.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colEsInterna.Caption = "Interna";
            this.colEsInterna.FieldName = "EsInterna";
            this.colEsInterna.MinWidth = 27;
            this.colEsInterna.Name = "colEsInterna";
            this.colEsInterna.OptionsColumn.FixedWidth = true;
            this.colEsInterna.ToolTip = "¿Es un área Interna?";
            this.colEsInterna.Visible = true;
            this.colEsInterna.VisibleIndex = 6;
            this.colEsInterna.Width = 117;
            // 
            // colComun
            // 
            this.colComun.AppearanceHeader.Options.UseTextOptions = true;
            this.colComun.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colComun.Caption = "Común";
            this.colComun.FieldName = "Comun";
            this.colComun.MinWidth = 27;
            this.colComun.Name = "colComun";
            this.colComun.OptionsColumn.FixedWidth = true;
            this.colComun.ToolTip = "¿Es un área común a la que se le puede realizar pedidos de cualquier Caja? ";
            this.colComun.Visible = true;
            this.colComun.VisibleIndex = 7;
            this.colComun.Width = 108;
            // 
            // colEsAlmacen
            // 
            this.colEsAlmacen.AppearanceHeader.Options.UseTextOptions = true;
            this.colEsAlmacen.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colEsAlmacen.Caption = "Almacén";
            this.colEsAlmacen.FieldName = "EsAlmacen";
            this.colEsAlmacen.MinWidth = 27;
            this.colEsAlmacen.Name = "colEsAlmacen";
            this.colEsAlmacen.OptionsColumn.FixedWidth = true;
            this.colEsAlmacen.UnboundExpression = "¿Es un Almacén?";
            this.colEsAlmacen.Visible = true;
            this.colEsAlmacen.VisibleIndex = 8;
            this.colEsAlmacen.Width = 117;
            // 
            // colImprimeVale
            // 
            this.colImprimeVale.AppearanceHeader.Options.UseTextOptions = true;
            this.colImprimeVale.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colImprimeVale.Caption = "Imprime";
            this.colImprimeVale.FieldName = "ImprimeVale";
            this.colImprimeVale.MinWidth = 27;
            this.colImprimeVale.Name = "colImprimeVale";
            this.colImprimeVale.OptionsColumn.FixedWidth = true;
            this.colImprimeVale.ToolTip = "¿Imprime Vale de solicitudes de Productos?";
            this.colImprimeVale.Visible = true;
            this.colImprimeVale.VisibleIndex = 9;
            this.colImprimeVale.Width = 117;
            // 
            // colEstadoRegistro
            // 
            this.colEstadoRegistro.Caption = "Estado";
            this.colEstadoRegistro.ColumnEdit = this.repositoryItemLookUpEdit1;
            this.colEstadoRegistro.FieldName = "EstadoRegistro";
            this.colEstadoRegistro.MinWidth = 27;
            this.colEstadoRegistro.Name = "colEstadoRegistro";
            this.colEstadoRegistro.OptionsColumn.FixedWidth = true;
            this.colEstadoRegistro.ToolTip = "Estado del Área";
            this.colEstadoRegistro.Visible = true;
            this.colEstadoRegistro.VisibleIndex = 10;
            this.colEstadoRegistro.Width = 107;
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
            this.repositoryItemLookUpEdit1.PopupFormMinSize = new System.Drawing.Size(93, 0);
            this.repositoryItemLookUpEdit1.PopupSizeable = false;
            this.repositoryItemLookUpEdit1.ShowFooter = false;
            this.repositoryItemLookUpEdit1.ShowHeader = false;
            this.repositoryItemLookUpEdit1.ValueMember = "Key";
            // 
            // tipoAreaBindingSource
            // 
            this.tipoAreaBindingSource.DataSource = typeof(CajaComun.Datos.TipoArea);
            // 
            // layoutControl1
            // 
            this.layoutControl1.Controls.Add(this.AreasgridControl);
            this.layoutControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layoutControl1.Location = new System.Drawing.Point(0, 0);
            this.layoutControl1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.layoutControl1.Name = "layoutControl1";
            this.layoutControl1.Root = this.layoutControlGroup1;
            this.layoutControl1.Size = new System.Drawing.Size(1360, 587);
            this.layoutControl1.TabIndex = 2;
            this.layoutControl1.Text = "layoutControl1";
            // 
            // layoutControlGroup1
            // 
            this.layoutControlGroup1.CustomizationFormText = "layoutControlGroup1";
            this.layoutControlGroup1.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.True;
            this.layoutControlGroup1.GroupBordersVisible = false;
            this.layoutControlGroup1.Items.AddRange(new DevExpress.XtraLayout.BaseLayoutItem[] {
            this.layoutControlItem1});
            this.layoutControlGroup1.Name = "layoutControlGroup1";
            this.layoutControlGroup1.Padding = new DevExpress.XtraLayout.Utils.Padding(0, 0, 0, 0);
            this.layoutControlGroup1.Size = new System.Drawing.Size(1360, 587);
            this.layoutControlGroup1.TextVisible = false;
            // 
            // layoutControlItem1
            // 
            this.layoutControlItem1.Control = this.AreasgridControl;
            this.layoutControlItem1.ControlAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            this.layoutControlItem1.CustomizationFormText = "layoutControlItem1";
            this.layoutControlItem1.FillControlToClientArea = false;
            this.layoutControlItem1.Location = new System.Drawing.Point(0, 0);
            this.layoutControlItem1.MinSize = new System.Drawing.Size(32, 30);
            this.layoutControlItem1.Name = "layoutControlItem1";
            this.layoutControlItem1.Size = new System.Drawing.Size(1360, 587);
            this.layoutControlItem1.SizeConstraintsType = DevExpress.XtraLayout.SizeConstraintsType.Custom;
            this.layoutControlItem1.TextSize = new System.Drawing.Size(0, 0);
            this.layoutControlItem1.TextVisible = false;
            // 
            // Areas
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1360, 587);
            this.Controls.Add(this.layoutControl1);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Areas";
            this.Text = "Áreas o Departamentos";
            this.Load += new System.EventHandler(this.Areas_Load);
            ((System.ComponentModel.ISupportInitialize)(this.areasMedidaBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.EnumeradoEstadobindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.AreasgridControl)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.AreasgridView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemTextEdit3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemTextEdit1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemTextEdit2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.TipoAreaSearchLookUpEdit)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.TipAreabindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemSearchLookUpEdit1View)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PorPagoItemCalcEdit)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ImpresoraRepositoryItemComboBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PapelRepositoryItemComboBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemLookUpEdit1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tipoAreaBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControl1)).EndInit();
            this.layoutControl1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlGroup1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.layoutControlItem1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.BindingSource areasMedidaBindingSource;
        private System.Windows.Forms.BindingSource EnumeradoEstadobindingSource;
        private Caja.Controles.CajaGridControl AreasgridControl;
        private DevExpress.XtraGrid.Views.Grid.GridView AreasgridView;
        private DevExpress.XtraGrid.Columns.GridColumn colNombre;
        private DevExpress.XtraEditors.Repository.RepositoryItemTextEdit repositoryItemTextEdit1;
        private DevExpress.XtraGrid.Columns.GridColumn colAbreviatura;
        private DevExpress.XtraEditors.Repository.RepositoryItemTextEdit repositoryItemTextEdit2;
        private DevExpress.XtraGrid.Columns.GridColumn colEstadoRegistro;
        private DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit repositoryItemLookUpEdit1;
        private DevExpress.XtraLayout.LayoutControl layoutControl1;
        private DevExpress.XtraLayout.LayoutControlGroup layoutControlGroup1;
        private DevExpress.XtraLayout.LayoutControlItem layoutControlItem1;
        private DevExpress.XtraGrid.Columns.GridColumn colImpresora;
        private DevExpress.XtraEditors.Repository.RepositoryItemComboBox ImpresoraRepositoryItemComboBox;
        private DevExpress.XtraGrid.Columns.GridColumn colPapel;
        private DevExpress.XtraEditors.Repository.RepositoryItemComboBox PapelRepositoryItemComboBox;
        private DevExpress.XtraGrid.Columns.GridColumn colImprimeVale;
        private System.Drawing.Printing.PrintDocument printDocument1;
        private DevExpress.XtraGrid.Columns.GridColumn colEsInterna;
        private DevExpress.XtraGrid.Columns.GridColumn colComun;
        private DevExpress.XtraGrid.Columns.GridColumn colEsAlmacen;
        private DevExpress.XtraGrid.Columns.GridColumn colCodigo;
        private DevExpress.XtraGrid.Columns.GridColumn colTipoArea;
        private RepositoryItemDLSearchLookUpEdit TipoAreaSearchLookUpEdit;
        private System.Windows.Forms.BindingSource tipoAreaBindingSource;
        private DevExpress.XtraGrid.Views.Grid.GridView repositoryItemSearchLookUpEdit1View;
        private DevExpress.XtraGrid.Columns.GridColumn TipCodigo;
        private DevExpress.XtraGrid.Columns.GridColumn TipNombre;
        private System.Windows.Forms.BindingSource TipAreabindingSource;
        private DevExpress.XtraGrid.Columns.GridColumn colPorcientoPago;
        private DevExpress.XtraEditors.Repository.RepositoryItemCalcEdit PorPagoItemCalcEdit;
        private DevExpress.XtraEditors.Repository.RepositoryItemTextEdit repositoryItemTextEdit3;
    }
}