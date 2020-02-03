using Caja.Controles;
using CajaComun.Datos;

namespace Caja.Interfaces
{
    partial class Inventarios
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
            this.InventarioBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.InventarioGridControl = new Caja.Controles.CajaGridControl();
            this.InventarioGridView = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colArea = new DevExpress.XtraGrid.Columns.GridColumn();
            this._arearepositoryItemDlSearchLookUpEdit = new Caja.Controles.RepositoryItemDLSearchLookUpEdit();
            this.AreaBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.repositoryItemCajaSearchLookUpEdit1View = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colCodigo = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colAbreviatura = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colProducto = new DevExpress.XtraGrid.Columns.GridColumn();
            this.ProductorepositoryItemSearchLookUpEdit = new Caja.Controles.RepositoryItemDLSearchLookUpEdit();
            this.ProductoBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.ProductosRepositoryItemSearchLookUpEditView = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colCodigo1 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colNombre2 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colPrecioCosto1 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colPrecioVenta1 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colCategoria1 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colDescripcion = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colInicio = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repositoryItemCalcEdit1 = new DevExpress.XtraEditors.Repository.RepositoryItemCalcEdit();
            this.colProcesados = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colCantidad = new DevExpress.XtraGrid.Columns.GridColumn();
            this.radPanel4 = new Telerik.WinControls.UI.RadPanel();
            this.ImprimirExcelButton = new Telerik.WinControls.UI.RadButton();
            ((System.ComponentModel.ISupportInitialize)(this.InventarioBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.InventarioGridControl)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.InventarioGridView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this._arearepositoryItemDlSearchLookUpEdit)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.AreaBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemCajaSearchLookUpEdit1View)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ProductorepositoryItemSearchLookUpEdit)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ProductoBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ProductosRepositoryItemSearchLookUpEditView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemCalcEdit1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radPanel4)).BeginInit();
            this.radPanel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ImprimirExcelButton)).BeginInit();
            this.SuspendLayout();
            // 
            // InventarioBindingSource
            // 
            this.InventarioBindingSource.DataSource = typeof(CajaComun.Datos.Inventario);
            // 
            // InventarioGridControl
            // 
            this.InventarioGridControl.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.InventarioGridControl.DataSource = this.InventarioBindingSource;
            this.InventarioGridControl.DContext = null;
            this.InventarioGridControl.Location = new System.Drawing.Point(0, 50);
            this.InventarioGridControl.MainView = this.InventarioGridView;
            this.InventarioGridControl.MostrarBotonEliminarEnViews = "InventarioGridView";
            this.InventarioGridControl.MostrarBotonImprimirEnViews = null;
            this.InventarioGridControl.Name = "InventarioGridControl";
            this.InventarioGridControl.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] {
            this.ProductorepositoryItemSearchLookUpEdit,
            this.repositoryItemCalcEdit1,
            this._arearepositoryItemDlSearchLookUpEdit});
            this.InventarioGridControl.ShowOnlyPredefinedDetails = true;
            this.InventarioGridControl.Size = new System.Drawing.Size(1091, 432);
            this.InventarioGridControl.TabIndex = 1;
            this.InventarioGridControl.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.InventarioGridView});
            // 
            // InventarioGridView
            // 
            this.InventarioGridView.Appearance.ColumnFilterButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.InventarioGridView.Appearance.ColumnFilterButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.InventarioGridView.Appearance.ColumnFilterButton.ForeColor = System.Drawing.Color.Black;
            this.InventarioGridView.Appearance.ColumnFilterButton.Options.UseBackColor = true;
            this.InventarioGridView.Appearance.ColumnFilterButton.Options.UseBorderColor = true;
            this.InventarioGridView.Appearance.ColumnFilterButton.Options.UseForeColor = true;
            this.InventarioGridView.Appearance.ColumnFilterButtonActive.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(240)))), ((int)(((byte)(163)))));
            this.InventarioGridView.Appearance.ColumnFilterButtonActive.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(240)))), ((int)(((byte)(163)))));
            this.InventarioGridView.Appearance.ColumnFilterButtonActive.ForeColor = System.Drawing.Color.Black;
            this.InventarioGridView.Appearance.ColumnFilterButtonActive.Options.UseBackColor = true;
            this.InventarioGridView.Appearance.ColumnFilterButtonActive.Options.UseBorderColor = true;
            this.InventarioGridView.Appearance.ColumnFilterButtonActive.Options.UseForeColor = true;
            this.InventarioGridView.Appearance.Empty.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.InventarioGridView.Appearance.Empty.BackColor2 = System.Drawing.Color.White;
            this.InventarioGridView.Appearance.Empty.Options.UseBackColor = true;
            this.InventarioGridView.Appearance.EvenRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(173)))));
            this.InventarioGridView.Appearance.EvenRow.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(173)))));
            this.InventarioGridView.Appearance.EvenRow.ForeColor = System.Drawing.Color.Black;
            this.InventarioGridView.Appearance.EvenRow.Options.UseBackColor = true;
            this.InventarioGridView.Appearance.EvenRow.Options.UseBorderColor = true;
            this.InventarioGridView.Appearance.EvenRow.Options.UseForeColor = true;
            this.InventarioGridView.Appearance.FilterCloseButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.InventarioGridView.Appearance.FilterCloseButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.InventarioGridView.Appearance.FilterCloseButton.ForeColor = System.Drawing.Color.Black;
            this.InventarioGridView.Appearance.FilterCloseButton.Options.UseBackColor = true;
            this.InventarioGridView.Appearance.FilterCloseButton.Options.UseBorderColor = true;
            this.InventarioGridView.Appearance.FilterCloseButton.Options.UseForeColor = true;
            this.InventarioGridView.Appearance.FilterPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.InventarioGridView.Appearance.FilterPanel.BackColor2 = System.Drawing.Color.White;
            this.InventarioGridView.Appearance.FilterPanel.Font = new System.Drawing.Font("Tahoma", 10F);
            this.InventarioGridView.Appearance.FilterPanel.ForeColor = System.Drawing.Color.Black;
            this.InventarioGridView.Appearance.FilterPanel.Options.UseBackColor = true;
            this.InventarioGridView.Appearance.FilterPanel.Options.UseFont = true;
            this.InventarioGridView.Appearance.FilterPanel.Options.UseForeColor = true;
            this.InventarioGridView.Appearance.FixedLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(159)))), ((int)(((byte)(69)))));
            this.InventarioGridView.Appearance.FixedLine.Options.UseBackColor = true;
            this.InventarioGridView.Appearance.FocusedCell.BackColor = System.Drawing.Color.White;
            this.InventarioGridView.Appearance.FocusedCell.ForeColor = System.Drawing.Color.Black;
            this.InventarioGridView.Appearance.FocusedCell.Options.UseBackColor = true;
            this.InventarioGridView.Appearance.FocusedCell.Options.UseForeColor = true;
            this.InventarioGridView.Appearance.FocusedRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(129)))), ((int)(((byte)(152)))), ((int)(((byte)(49)))));
            this.InventarioGridView.Appearance.FocusedRow.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(144)))), ((int)(((byte)(167)))), ((int)(((byte)(62)))));
            this.InventarioGridView.Appearance.FocusedRow.Font = new System.Drawing.Font("Tahoma", 12F);
            this.InventarioGridView.Appearance.FocusedRow.ForeColor = System.Drawing.Color.White;
            this.InventarioGridView.Appearance.FocusedRow.Options.UseBackColor = true;
            this.InventarioGridView.Appearance.FocusedRow.Options.UseBorderColor = true;
            this.InventarioGridView.Appearance.FocusedRow.Options.UseFont = true;
            this.InventarioGridView.Appearance.FocusedRow.Options.UseForeColor = true;
            this.InventarioGridView.Appearance.FooterPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.InventarioGridView.Appearance.FooterPanel.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.InventarioGridView.Appearance.FooterPanel.Font = new System.Drawing.Font("Tahoma", 10F);
            this.InventarioGridView.Appearance.FooterPanel.ForeColor = System.Drawing.Color.Black;
            this.InventarioGridView.Appearance.FooterPanel.Options.UseBackColor = true;
            this.InventarioGridView.Appearance.FooterPanel.Options.UseBorderColor = true;
            this.InventarioGridView.Appearance.FooterPanel.Options.UseFont = true;
            this.InventarioGridView.Appearance.FooterPanel.Options.UseForeColor = true;
            this.InventarioGridView.Appearance.GroupButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.InventarioGridView.Appearance.GroupButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.InventarioGridView.Appearance.GroupButton.ForeColor = System.Drawing.Color.Black;
            this.InventarioGridView.Appearance.GroupButton.Options.UseBackColor = true;
            this.InventarioGridView.Appearance.GroupButton.Options.UseBorderColor = true;
            this.InventarioGridView.Appearance.GroupButton.Options.UseForeColor = true;
            this.InventarioGridView.Appearance.GroupFooter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.InventarioGridView.Appearance.GroupFooter.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.InventarioGridView.Appearance.GroupFooter.Font = new System.Drawing.Font("Tahoma", 10F);
            this.InventarioGridView.Appearance.GroupFooter.ForeColor = System.Drawing.Color.Black;
            this.InventarioGridView.Appearance.GroupFooter.Options.UseBackColor = true;
            this.InventarioGridView.Appearance.GroupFooter.Options.UseBorderColor = true;
            this.InventarioGridView.Appearance.GroupFooter.Options.UseFont = true;
            this.InventarioGridView.Appearance.GroupFooter.Options.UseForeColor = true;
            this.InventarioGridView.Appearance.GroupPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.InventarioGridView.Appearance.GroupPanel.BackColor2 = System.Drawing.Color.White;
            this.InventarioGridView.Appearance.GroupPanel.Font = new System.Drawing.Font("Tahoma", 10F);
            this.InventarioGridView.Appearance.GroupPanel.ForeColor = System.Drawing.Color.Black;
            this.InventarioGridView.Appearance.GroupPanel.Options.UseBackColor = true;
            this.InventarioGridView.Appearance.GroupPanel.Options.UseFont = true;
            this.InventarioGridView.Appearance.GroupPanel.Options.UseForeColor = true;
            this.InventarioGridView.Appearance.GroupRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.InventarioGridView.Appearance.GroupRow.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.InventarioGridView.Appearance.GroupRow.Font = new System.Drawing.Font("Tahoma", 10F);
            this.InventarioGridView.Appearance.GroupRow.ForeColor = System.Drawing.Color.Black;
            this.InventarioGridView.Appearance.GroupRow.Options.UseBackColor = true;
            this.InventarioGridView.Appearance.GroupRow.Options.UseBorderColor = true;
            this.InventarioGridView.Appearance.GroupRow.Options.UseFont = true;
            this.InventarioGridView.Appearance.GroupRow.Options.UseForeColor = true;
            this.InventarioGridView.Appearance.HeaderPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(214)))), ((int)(((byte)(115)))));
            this.InventarioGridView.Appearance.HeaderPanel.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(214)))), ((int)(((byte)(115)))));
            this.InventarioGridView.Appearance.HeaderPanel.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold);
            this.InventarioGridView.Appearance.HeaderPanel.ForeColor = System.Drawing.Color.Black;
            this.InventarioGridView.Appearance.HeaderPanel.Options.UseBackColor = true;
            this.InventarioGridView.Appearance.HeaderPanel.Options.UseBorderColor = true;
            this.InventarioGridView.Appearance.HeaderPanel.Options.UseFont = true;
            this.InventarioGridView.Appearance.HeaderPanel.Options.UseForeColor = true;
            this.InventarioGridView.Appearance.HideSelectionRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(176)))), ((int)(((byte)(84)))));
            this.InventarioGridView.Appearance.HideSelectionRow.ForeColor = System.Drawing.Color.White;
            this.InventarioGridView.Appearance.HideSelectionRow.Options.UseBackColor = true;
            this.InventarioGridView.Appearance.HideSelectionRow.Options.UseForeColor = true;
            this.InventarioGridView.Appearance.HorzLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.InventarioGridView.Appearance.HorzLine.Options.UseBackColor = true;
            this.InventarioGridView.Appearance.OddRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(240)))), ((int)(((byte)(163)))));
            this.InventarioGridView.Appearance.OddRow.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(240)))), ((int)(((byte)(163)))));
            this.InventarioGridView.Appearance.OddRow.ForeColor = System.Drawing.Color.Black;
            this.InventarioGridView.Appearance.OddRow.Options.UseBackColor = true;
            this.InventarioGridView.Appearance.OddRow.Options.UseBorderColor = true;
            this.InventarioGridView.Appearance.OddRow.Options.UseForeColor = true;
            this.InventarioGridView.Appearance.Preview.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(255)))), ((int)(((byte)(220)))));
            this.InventarioGridView.Appearance.Preview.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(255)))), ((int)(((byte)(220)))));
            this.InventarioGridView.Appearance.Preview.Font = new System.Drawing.Font("Verdana", 7.5F);
            this.InventarioGridView.Appearance.Preview.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(157)))), ((int)(((byte)(177)))), ((int)(((byte)(90)))));
            this.InventarioGridView.Appearance.Preview.Options.UseBackColor = true;
            this.InventarioGridView.Appearance.Preview.Options.UseBorderColor = true;
            this.InventarioGridView.Appearance.Preview.Options.UseFont = true;
            this.InventarioGridView.Appearance.Preview.Options.UseForeColor = true;
            this.InventarioGridView.Appearance.Row.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(173)))));
            this.InventarioGridView.Appearance.Row.Font = new System.Drawing.Font("Tahoma", 12F);
            this.InventarioGridView.Appearance.Row.ForeColor = System.Drawing.Color.Black;
            this.InventarioGridView.Appearance.Row.Options.UseBackColor = true;
            this.InventarioGridView.Appearance.Row.Options.UseFont = true;
            this.InventarioGridView.Appearance.Row.Options.UseForeColor = true;
            this.InventarioGridView.Appearance.RowSeparator.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.InventarioGridView.Appearance.RowSeparator.BackColor2 = System.Drawing.Color.White;
            this.InventarioGridView.Appearance.RowSeparator.Options.UseBackColor = true;
            this.InventarioGridView.Appearance.SelectedRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(144)))), ((int)(((byte)(167)))), ((int)(((byte)(62)))));
            this.InventarioGridView.Appearance.SelectedRow.Options.UseBackColor = true;
            this.InventarioGridView.Appearance.TopNewRow.BackColor = System.Drawing.Color.White;
            this.InventarioGridView.Appearance.TopNewRow.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Italic);
            this.InventarioGridView.Appearance.TopNewRow.Options.UseBackColor = true;
            this.InventarioGridView.Appearance.TopNewRow.Options.UseFont = true;
            this.InventarioGridView.Appearance.VertLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.InventarioGridView.Appearance.VertLine.Options.UseBackColor = true;
            this.InventarioGridView.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colArea,
            this.colProducto,
            this.colDescripcion,
            this.colInicio,
            this.colProcesados,
            this.colCantidad});
            this.InventarioGridView.GridControl = this.InventarioGridControl;
            this.InventarioGridView.Name = "InventarioGridView";
            this.InventarioGridView.OptionsBehavior.AllowDeleteRows = DevExpress.Utils.DefaultBoolean.False;
            this.InventarioGridView.OptionsCustomization.AllowQuickHideColumns = false;
            this.InventarioGridView.OptionsDetail.EnableMasterViewMode = false;
            this.InventarioGridView.OptionsNavigation.AutoFocusNewRow = true;
            this.InventarioGridView.OptionsNavigation.EnterMoveNextColumn = true;
            this.InventarioGridView.OptionsView.EnableAppearanceEvenRow = true;
            this.InventarioGridView.OptionsView.EnableAppearanceOddRow = true;
            this.InventarioGridView.OptionsView.NewItemRowPosition = DevExpress.XtraGrid.Views.Grid.NewItemRowPosition.Top;
            this.InventarioGridView.OptionsView.RowAutoHeight = true;
            this.InventarioGridView.SortInfo.AddRange(new DevExpress.XtraGrid.Columns.GridColumnSortInfo[] {
            new DevExpress.XtraGrid.Columns.GridColumnSortInfo(this.colArea, DevExpress.Data.ColumnSortOrder.Ascending)});
            this.InventarioGridView.ShownEditor += new System.EventHandler(this.InventarioGridView_ShownEditor);
            this.InventarioGridView.ValidateRow += new DevExpress.XtraGrid.Views.Base.ValidateRowEventHandler(this.AreaProductosConformadosGridView_ValidateRow);
            // 
            // colArea
            // 
            this.colArea.Caption = "Área";
            this.colArea.ColumnEdit = this._arearepositoryItemDlSearchLookUpEdit;
            this.colArea.FieldName = "AreaId";
            this.colArea.Name = "colArea";
            this.colArea.ToolTip = "Área al que pertenece";
            this.colArea.Visible = true;
            this.colArea.VisibleIndex = 0;
            this.colArea.Width = 201;
            // 
            // _arearepositoryItemDlSearchLookUpEdit
            // 
            this._arearepositoryItemDlSearchLookUpEdit.Appearance.Font = new System.Drawing.Font("Tahoma", 12F);
            this._arearepositoryItemDlSearchLookUpEdit.Appearance.Options.UseFont = true;
            this._arearepositoryItemDlSearchLookUpEdit.AppearanceDropDown.Font = new System.Drawing.Font("Tahoma", 12F);
            this._arearepositoryItemDlSearchLookUpEdit.AppearanceDropDown.Options.UseFont = true;
            this._arearepositoryItemDlSearchLookUpEdit.AppearanceFocused.Font = new System.Drawing.Font("Tahoma", 12F);
            this._arearepositoryItemDlSearchLookUpEdit.AppearanceFocused.Options.UseFont = true;
            this._arearepositoryItemDlSearchLookUpEdit.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup;
            this._arearepositoryItemDlSearchLookUpEdit.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this._arearepositoryItemDlSearchLookUpEdit.DataSource = this.AreaBindingSource;
            this._arearepositoryItemDlSearchLookUpEdit.DisplayMember = "NombreArea";
            this._arearepositoryItemDlSearchLookUpEdit.Name = "_arearepositoryItemDlSearchLookUpEdit";
            this._arearepositoryItemDlSearchLookUpEdit.NullText = "";
            this._arearepositoryItemDlSearchLookUpEdit.ValueMember = "AreaId";
            this._arearepositoryItemDlSearchLookUpEdit.View = this.repositoryItemCajaSearchLookUpEdit1View;
            this._arearepositoryItemDlSearchLookUpEdit.EditValueChanged += new System.EventHandler(this.ArearepositoryItemSearchLookUpEdit_EditValueChanged);
            // 
            // AreaBindingSource
            // 
            this.AreaBindingSource.DataSource = typeof(CajaComun.Datos.Area);
            // 
            // repositoryItemCajaSearchLookUpEdit1View
            // 
            this.repositoryItemCajaSearchLookUpEdit1View.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colCodigo,
            this.colAbreviatura});
            this.repositoryItemCajaSearchLookUpEdit1View.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
            this.repositoryItemCajaSearchLookUpEdit1View.Name = "repositoryItemCajaSearchLookUpEdit1View";
            this.repositoryItemCajaSearchLookUpEdit1View.OptionsNavigation.UseTabKey = false;
            this.repositoryItemCajaSearchLookUpEdit1View.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.repositoryItemCajaSearchLookUpEdit1View.OptionsView.ShowGroupPanel = false;
            // 
            // colCodigo
            // 
            this.colCodigo.FieldName = "Codigo";
            this.colCodigo.Name = "colCodigo";
            this.colCodigo.Visible = true;
            this.colCodigo.VisibleIndex = 0;
            this.colCodigo.Width = 63;
            // 
            // colAbreviatura
            // 
            this.colAbreviatura.FieldName = "Abreviatura";
            this.colAbreviatura.Name = "colAbreviatura";
            this.colAbreviatura.Visible = true;
            this.colAbreviatura.VisibleIndex = 1;
            this.colAbreviatura.Width = 1015;
            // 
            // colProducto
            // 
            this.colProducto.Caption = "Producto";
            this.colProducto.ColumnEdit = this.ProductorepositoryItemSearchLookUpEdit;
            this.colProducto.FieldName = "ProductoId";
            this.colProducto.MaxWidth = 250;
            this.colProducto.Name = "colProducto";
            this.colProducto.ToolTip = "Producto Compuesto";
            this.colProducto.Visible = true;
            this.colProducto.VisibleIndex = 1;
            this.colProducto.Width = 173;
            // 
            // ProductorepositoryItemSearchLookUpEdit
            // 
            this.ProductorepositoryItemSearchLookUpEdit.Appearance.Font = new System.Drawing.Font("Tahoma", 12F);
            this.ProductorepositoryItemSearchLookUpEdit.Appearance.Options.UseFont = true;
            this.ProductorepositoryItemSearchLookUpEdit.AppearanceDropDown.Font = new System.Drawing.Font("Tahoma", 12F);
            this.ProductorepositoryItemSearchLookUpEdit.AppearanceDropDown.Options.UseFont = true;
            this.ProductorepositoryItemSearchLookUpEdit.AppearanceFocused.Font = new System.Drawing.Font("Tahoma", 12F);
            this.ProductorepositoryItemSearchLookUpEdit.AppearanceFocused.Options.UseFont = true;
            this.ProductorepositoryItemSearchLookUpEdit.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup;
            this.ProductorepositoryItemSearchLookUpEdit.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.ProductorepositoryItemSearchLookUpEdit.DataSource = this.ProductoBindingSource;
            this.ProductorepositoryItemSearchLookUpEdit.DisplayMember = "Codigo";
            this.ProductorepositoryItemSearchLookUpEdit.Name = "ProductorepositoryItemSearchLookUpEdit";
            this.ProductorepositoryItemSearchLookUpEdit.NullText = "";
            this.ProductorepositoryItemSearchLookUpEdit.ValueMember = "ProductoId";
            this.ProductorepositoryItemSearchLookUpEdit.View = this.ProductosRepositoryItemSearchLookUpEditView;
            this.ProductorepositoryItemSearchLookUpEdit.EditValueChanged += new System.EventHandler(this.ProductorepositoryItemSearchLookUpEdit_EditValueChanged);
            // 
            // ProductoBindingSource
            // 
            this.ProductoBindingSource.DataSource = typeof(CajaComun.Datos.Producto);
            // 
            // ProductosRepositoryItemSearchLookUpEditView
            // 
            this.ProductosRepositoryItemSearchLookUpEditView.Appearance.ColumnFilterButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(247)))), ((int)(((byte)(222)))));
            this.ProductosRepositoryItemSearchLookUpEditView.Appearance.ColumnFilterButton.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(184)))), ((int)(((byte)(199)))), ((int)(((byte)(146)))));
            this.ProductosRepositoryItemSearchLookUpEditView.Appearance.ColumnFilterButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(247)))), ((int)(((byte)(222)))));
            this.ProductosRepositoryItemSearchLookUpEditView.Appearance.ColumnFilterButton.ForeColor = System.Drawing.Color.Black;
            this.ProductosRepositoryItemSearchLookUpEditView.Appearance.ColumnFilterButton.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.ProductosRepositoryItemSearchLookUpEditView.Appearance.ColumnFilterButton.Options.UseBackColor = true;
            this.ProductosRepositoryItemSearchLookUpEditView.Appearance.ColumnFilterButton.Options.UseBorderColor = true;
            this.ProductosRepositoryItemSearchLookUpEditView.Appearance.ColumnFilterButton.Options.UseForeColor = true;
            this.ProductosRepositoryItemSearchLookUpEditView.Appearance.ColumnFilterButtonActive.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(255)))), ((int)(((byte)(244)))));
            this.ProductosRepositoryItemSearchLookUpEditView.Appearance.ColumnFilterButtonActive.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(213)))), ((int)(((byte)(222)))), ((int)(((byte)(183)))));
            this.ProductosRepositoryItemSearchLookUpEditView.Appearance.ColumnFilterButtonActive.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(255)))), ((int)(((byte)(244)))));
            this.ProductosRepositoryItemSearchLookUpEditView.Appearance.ColumnFilterButtonActive.ForeColor = System.Drawing.Color.Black;
            this.ProductosRepositoryItemSearchLookUpEditView.Appearance.ColumnFilterButtonActive.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.ProductosRepositoryItemSearchLookUpEditView.Appearance.ColumnFilterButtonActive.Options.UseBackColor = true;
            this.ProductosRepositoryItemSearchLookUpEditView.Appearance.ColumnFilterButtonActive.Options.UseBorderColor = true;
            this.ProductosRepositoryItemSearchLookUpEditView.Appearance.ColumnFilterButtonActive.Options.UseForeColor = true;
            this.ProductosRepositoryItemSearchLookUpEditView.Appearance.Empty.BackColor = System.Drawing.Color.White;
            this.ProductosRepositoryItemSearchLookUpEditView.Appearance.Empty.Options.UseBackColor = true;
            this.ProductosRepositoryItemSearchLookUpEditView.Appearance.EvenRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(247)))), ((int)(((byte)(222)))));
            this.ProductosRepositoryItemSearchLookUpEditView.Appearance.EvenRow.ForeColor = System.Drawing.Color.Black;
            this.ProductosRepositoryItemSearchLookUpEditView.Appearance.EvenRow.Options.UseBackColor = true;
            this.ProductosRepositoryItemSearchLookUpEditView.Appearance.EvenRow.Options.UseForeColor = true;
            this.ProductosRepositoryItemSearchLookUpEditView.Appearance.FilterCloseButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(247)))), ((int)(((byte)(222)))));
            this.ProductosRepositoryItemSearchLookUpEditView.Appearance.FilterCloseButton.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(184)))), ((int)(((byte)(199)))), ((int)(((byte)(146)))));
            this.ProductosRepositoryItemSearchLookUpEditView.Appearance.FilterCloseButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(247)))), ((int)(((byte)(222)))));
            this.ProductosRepositoryItemSearchLookUpEditView.Appearance.FilterCloseButton.ForeColor = System.Drawing.Color.Black;
            this.ProductosRepositoryItemSearchLookUpEditView.Appearance.FilterCloseButton.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.ProductosRepositoryItemSearchLookUpEditView.Appearance.FilterCloseButton.Options.UseBackColor = true;
            this.ProductosRepositoryItemSearchLookUpEditView.Appearance.FilterCloseButton.Options.UseBorderColor = true;
            this.ProductosRepositoryItemSearchLookUpEditView.Appearance.FilterCloseButton.Options.UseForeColor = true;
            this.ProductosRepositoryItemSearchLookUpEditView.Appearance.FilterPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(158)))), ((int)(((byte)(126)))));
            this.ProductosRepositoryItemSearchLookUpEditView.Appearance.FilterPanel.ForeColor = System.Drawing.Color.White;
            this.ProductosRepositoryItemSearchLookUpEditView.Appearance.FilterPanel.Options.UseBackColor = true;
            this.ProductosRepositoryItemSearchLookUpEditView.Appearance.FilterPanel.Options.UseForeColor = true;
            this.ProductosRepositoryItemSearchLookUpEditView.Appearance.FixedLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(128)))), ((int)(((byte)(88)))));
            this.ProductosRepositoryItemSearchLookUpEditView.Appearance.FixedLine.Options.UseBackColor = true;
            this.ProductosRepositoryItemSearchLookUpEditView.Appearance.FocusedCell.BackColor = System.Drawing.Color.White;
            this.ProductosRepositoryItemSearchLookUpEditView.Appearance.FocusedCell.ForeColor = System.Drawing.Color.Black;
            this.ProductosRepositoryItemSearchLookUpEditView.Appearance.FocusedCell.Options.UseBackColor = true;
            this.ProductosRepositoryItemSearchLookUpEditView.Appearance.FocusedCell.Options.UseForeColor = true;
            this.ProductosRepositoryItemSearchLookUpEditView.Appearance.FocusedRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(147)))), ((int)(((byte)(160)))), ((int)(((byte)(112)))));
            this.ProductosRepositoryItemSearchLookUpEditView.Appearance.FocusedRow.Font = new System.Drawing.Font("Tahoma", 11F);
            this.ProductosRepositoryItemSearchLookUpEditView.Appearance.FocusedRow.ForeColor = System.Drawing.Color.White;
            this.ProductosRepositoryItemSearchLookUpEditView.Appearance.FocusedRow.Options.UseBackColor = true;
            this.ProductosRepositoryItemSearchLookUpEditView.Appearance.FocusedRow.Options.UseFont = true;
            this.ProductosRepositoryItemSearchLookUpEditView.Appearance.FocusedRow.Options.UseForeColor = true;
            this.ProductosRepositoryItemSearchLookUpEditView.Appearance.FooterPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(247)))), ((int)(((byte)(222)))));
            this.ProductosRepositoryItemSearchLookUpEditView.Appearance.FooterPanel.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(184)))), ((int)(((byte)(199)))), ((int)(((byte)(146)))));
            this.ProductosRepositoryItemSearchLookUpEditView.Appearance.FooterPanel.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(247)))), ((int)(((byte)(222)))));
            this.ProductosRepositoryItemSearchLookUpEditView.Appearance.FooterPanel.ForeColor = System.Drawing.Color.Black;
            this.ProductosRepositoryItemSearchLookUpEditView.Appearance.FooterPanel.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.ProductosRepositoryItemSearchLookUpEditView.Appearance.FooterPanel.Options.UseBackColor = true;
            this.ProductosRepositoryItemSearchLookUpEditView.Appearance.FooterPanel.Options.UseBorderColor = true;
            this.ProductosRepositoryItemSearchLookUpEditView.Appearance.FooterPanel.Options.UseForeColor = true;
            this.ProductosRepositoryItemSearchLookUpEditView.Appearance.GroupButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(230)))), ((int)(((byte)(195)))));
            this.ProductosRepositoryItemSearchLookUpEditView.Appearance.GroupButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(230)))), ((int)(((byte)(195)))));
            this.ProductosRepositoryItemSearchLookUpEditView.Appearance.GroupButton.ForeColor = System.Drawing.Color.Black;
            this.ProductosRepositoryItemSearchLookUpEditView.Appearance.GroupButton.Options.UseBackColor = true;
            this.ProductosRepositoryItemSearchLookUpEditView.Appearance.GroupButton.Options.UseBorderColor = true;
            this.ProductosRepositoryItemSearchLookUpEditView.Appearance.GroupButton.Options.UseForeColor = true;
            this.ProductosRepositoryItemSearchLookUpEditView.Appearance.GroupFooter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(230)))), ((int)(((byte)(195)))));
            this.ProductosRepositoryItemSearchLookUpEditView.Appearance.GroupFooter.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(230)))), ((int)(((byte)(195)))));
            this.ProductosRepositoryItemSearchLookUpEditView.Appearance.GroupFooter.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Bold);
            this.ProductosRepositoryItemSearchLookUpEditView.Appearance.GroupFooter.ForeColor = System.Drawing.Color.Black;
            this.ProductosRepositoryItemSearchLookUpEditView.Appearance.GroupFooter.Options.UseBackColor = true;
            this.ProductosRepositoryItemSearchLookUpEditView.Appearance.GroupFooter.Options.UseBorderColor = true;
            this.ProductosRepositoryItemSearchLookUpEditView.Appearance.GroupFooter.Options.UseFont = true;
            this.ProductosRepositoryItemSearchLookUpEditView.Appearance.GroupFooter.Options.UseForeColor = true;
            this.ProductosRepositoryItemSearchLookUpEditView.Appearance.GroupPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(158)))), ((int)(((byte)(126)))));
            this.ProductosRepositoryItemSearchLookUpEditView.Appearance.GroupPanel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(247)))), ((int)(((byte)(222)))));
            this.ProductosRepositoryItemSearchLookUpEditView.Appearance.GroupPanel.Options.UseBackColor = true;
            this.ProductosRepositoryItemSearchLookUpEditView.Appearance.GroupPanel.Options.UseForeColor = true;
            this.ProductosRepositoryItemSearchLookUpEditView.Appearance.GroupRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(230)))), ((int)(((byte)(195)))));
            this.ProductosRepositoryItemSearchLookUpEditView.Appearance.GroupRow.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(230)))), ((int)(((byte)(195)))));
            this.ProductosRepositoryItemSearchLookUpEditView.Appearance.GroupRow.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Bold);
            this.ProductosRepositoryItemSearchLookUpEditView.Appearance.GroupRow.ForeColor = System.Drawing.Color.Black;
            this.ProductosRepositoryItemSearchLookUpEditView.Appearance.GroupRow.Options.UseBackColor = true;
            this.ProductosRepositoryItemSearchLookUpEditView.Appearance.GroupRow.Options.UseBorderColor = true;
            this.ProductosRepositoryItemSearchLookUpEditView.Appearance.GroupRow.Options.UseFont = true;
            this.ProductosRepositoryItemSearchLookUpEditView.Appearance.GroupRow.Options.UseForeColor = true;
            this.ProductosRepositoryItemSearchLookUpEditView.Appearance.HeaderPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(247)))), ((int)(((byte)(222)))));
            this.ProductosRepositoryItemSearchLookUpEditView.Appearance.HeaderPanel.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(184)))), ((int)(((byte)(199)))), ((int)(((byte)(146)))));
            this.ProductosRepositoryItemSearchLookUpEditView.Appearance.HeaderPanel.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(247)))), ((int)(((byte)(222)))));
            this.ProductosRepositoryItemSearchLookUpEditView.Appearance.HeaderPanel.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Bold);
            this.ProductosRepositoryItemSearchLookUpEditView.Appearance.HeaderPanel.ForeColor = System.Drawing.Color.Black;
            this.ProductosRepositoryItemSearchLookUpEditView.Appearance.HeaderPanel.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.ProductosRepositoryItemSearchLookUpEditView.Appearance.HeaderPanel.Options.UseBackColor = true;
            this.ProductosRepositoryItemSearchLookUpEditView.Appearance.HeaderPanel.Options.UseBorderColor = true;
            this.ProductosRepositoryItemSearchLookUpEditView.Appearance.HeaderPanel.Options.UseFont = true;
            this.ProductosRepositoryItemSearchLookUpEditView.Appearance.HeaderPanel.Options.UseForeColor = true;
            this.ProductosRepositoryItemSearchLookUpEditView.Appearance.HideSelectionRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(197)))), ((int)(((byte)(207)))), ((int)(((byte)(170)))));
            this.ProductosRepositoryItemSearchLookUpEditView.Appearance.HideSelectionRow.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(147)))), ((int)(((byte)(160)))), ((int)(((byte)(112)))));
            this.ProductosRepositoryItemSearchLookUpEditView.Appearance.HideSelectionRow.Options.UseBackColor = true;
            this.ProductosRepositoryItemSearchLookUpEditView.Appearance.HideSelectionRow.Options.UseForeColor = true;
            this.ProductosRepositoryItemSearchLookUpEditView.Appearance.HorzLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(136)))), ((int)(((byte)(168)))), ((int)(((byte)(128)))));
            this.ProductosRepositoryItemSearchLookUpEditView.Appearance.HorzLine.Options.UseBackColor = true;
            this.ProductosRepositoryItemSearchLookUpEditView.Appearance.Preview.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(253)))), ((int)(((byte)(247)))));
            this.ProductosRepositoryItemSearchLookUpEditView.Appearance.Preview.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(147)))), ((int)(((byte)(160)))), ((int)(((byte)(112)))));
            this.ProductosRepositoryItemSearchLookUpEditView.Appearance.Preview.Options.UseBackColor = true;
            this.ProductosRepositoryItemSearchLookUpEditView.Appearance.Preview.Options.UseForeColor = true;
            this.ProductosRepositoryItemSearchLookUpEditView.Appearance.Row.BackColor = System.Drawing.Color.White;
            this.ProductosRepositoryItemSearchLookUpEditView.Appearance.Row.Font = new System.Drawing.Font("Tahoma", 11F);
            this.ProductosRepositoryItemSearchLookUpEditView.Appearance.Row.ForeColor = System.Drawing.Color.Black;
            this.ProductosRepositoryItemSearchLookUpEditView.Appearance.Row.Options.UseBackColor = true;
            this.ProductosRepositoryItemSearchLookUpEditView.Appearance.Row.Options.UseFont = true;
            this.ProductosRepositoryItemSearchLookUpEditView.Appearance.Row.Options.UseForeColor = true;
            this.ProductosRepositoryItemSearchLookUpEditView.Appearance.RowSeparator.BackColor = System.Drawing.Color.White;
            this.ProductosRepositoryItemSearchLookUpEditView.Appearance.RowSeparator.Options.UseBackColor = true;
            this.ProductosRepositoryItemSearchLookUpEditView.Appearance.SelectedRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(178)))), ((int)(((byte)(133)))));
            this.ProductosRepositoryItemSearchLookUpEditView.Appearance.SelectedRow.ForeColor = System.Drawing.Color.White;
            this.ProductosRepositoryItemSearchLookUpEditView.Appearance.SelectedRow.Options.UseBackColor = true;
            this.ProductosRepositoryItemSearchLookUpEditView.Appearance.SelectedRow.Options.UseForeColor = true;
            this.ProductosRepositoryItemSearchLookUpEditView.Appearance.TopNewRow.BackColor = System.Drawing.Color.White;
            this.ProductosRepositoryItemSearchLookUpEditView.Appearance.TopNewRow.Options.UseBackColor = true;
            this.ProductosRepositoryItemSearchLookUpEditView.Appearance.VertLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(136)))), ((int)(((byte)(160)))), ((int)(((byte)(188)))));
            this.ProductosRepositoryItemSearchLookUpEditView.Appearance.VertLine.Options.UseBackColor = true;
            this.ProductosRepositoryItemSearchLookUpEditView.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colCodigo1,
            this.colNombre2,
            this.colPrecioCosto1,
            this.colPrecioVenta1,
            this.colCategoria1});
            this.ProductosRepositoryItemSearchLookUpEditView.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
            this.ProductosRepositoryItemSearchLookUpEditView.Name = "ProductosRepositoryItemSearchLookUpEditView";
            this.ProductosRepositoryItemSearchLookUpEditView.OptionsNavigation.UseTabKey = false;
            this.ProductosRepositoryItemSearchLookUpEditView.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.ProductosRepositoryItemSearchLookUpEditView.OptionsView.EnableAppearanceEvenRow = true;
            this.ProductosRepositoryItemSearchLookUpEditView.OptionsView.ShowGroupPanel = false;
            // 
            // colCodigo1
            // 
            this.colCodigo1.Caption = "Código";
            this.colCodigo1.FieldName = "Codigo";
            this.colCodigo1.Name = "colCodigo1";
            this.colCodigo1.Visible = true;
            this.colCodigo1.VisibleIndex = 0;
            this.colCodigo1.Width = 185;
            // 
            // colNombre2
            // 
            this.colNombre2.FieldName = "Nombre";
            this.colNombre2.Name = "colNombre2";
            this.colNombre2.Visible = true;
            this.colNombre2.VisibleIndex = 1;
            this.colNombre2.Width = 458;
            // 
            // colPrecioCosto1
            // 
            this.colPrecioCosto1.Caption = "Costo";
            this.colPrecioCosto1.FieldName = "PrecioCosto";
            this.colPrecioCosto1.Name = "colPrecioCosto1";
            this.colPrecioCosto1.Visible = true;
            this.colPrecioCosto1.VisibleIndex = 2;
            this.colPrecioCosto1.Width = 157;
            // 
            // colPrecioVenta1
            // 
            this.colPrecioVenta1.Caption = "P. Venta";
            this.colPrecioVenta1.FieldName = "PrecioVenta";
            this.colPrecioVenta1.Name = "colPrecioVenta1";
            this.colPrecioVenta1.Visible = true;
            this.colPrecioVenta1.VisibleIndex = 3;
            this.colPrecioVenta1.Width = 134;
            // 
            // colCategoria1
            // 
            this.colCategoria1.Caption = "Categoría";
            this.colCategoria1.FieldName = "Categoria.Nombre";
            this.colCategoria1.Name = "colCategoria1";
            this.colCategoria1.Visible = true;
            this.colCategoria1.VisibleIndex = 4;
            this.colCategoria1.Width = 246;
            // 
            // colDescripcion
            // 
            this.colDescripcion.Caption = "Nombre";
            this.colDescripcion.FieldName = "Producto.Nombre";
            this.colDescripcion.Name = "colDescripcion";
            this.colDescripcion.OptionsColumn.AllowEdit = false;
            this.colDescripcion.OptionsColumn.TabStop = false;
            this.colDescripcion.Visible = true;
            this.colDescripcion.VisibleIndex = 2;
            this.colDescripcion.Width = 395;
            // 
            // colInicio
            // 
            this.colInicio.AppearanceHeader.Options.UseTextOptions = true;
            this.colInicio.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colInicio.Caption = "Inicio";
            this.colInicio.ColumnEdit = this.repositoryItemCalcEdit1;
            this.colInicio.DisplayFormat.FormatString = "#,###,###,##0.00000";
            this.colInicio.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colInicio.FieldName = "CantidadInicial";
            this.colInicio.Name = "colInicio";
            this.colInicio.Visible = true;
            this.colInicio.VisibleIndex = 3;
            this.colInicio.Width = 157;
            // 
            // repositoryItemCalcEdit1
            // 
            this.repositoryItemCalcEdit1.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.repositoryItemCalcEdit1.Mask.BeepOnError = true;
            this.repositoryItemCalcEdit1.Mask.EditMask = "\\d{0,10}(\\.\\d{1,5})?";
            this.repositoryItemCalcEdit1.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.RegEx;
            this.repositoryItemCalcEdit1.Mask.ShowPlaceHolders = false;
            this.repositoryItemCalcEdit1.Name = "repositoryItemCalcEdit1";
            this.repositoryItemCalcEdit1.Precision = 5;
            this.repositoryItemCalcEdit1.ShowCloseButton = true;
            // 
            // colProcesados
            // 
            this.colProcesados.AppearanceHeader.Options.UseTextOptions = true;
            this.colProcesados.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colProcesados.Caption = "Procesados";
            this.colProcesados.ColumnEdit = this.repositoryItemCalcEdit1;
            this.colProcesados.DisplayFormat.FormatString = "#,###,###,##0.00000";
            this.colProcesados.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colProcesados.FieldName = "CantidadRebajada";
            this.colProcesados.Name = "colProcesados";
            this.colProcesados.Visible = true;
            this.colProcesados.VisibleIndex = 4;
            this.colProcesados.Width = 126;
            // 
            // colCantidad
            // 
            this.colCantidad.AppearanceHeader.Options.UseTextOptions = true;
            this.colCantidad.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colCantidad.Caption = "Cantidad";
            this.colCantidad.ColumnEdit = this.repositoryItemCalcEdit1;
            this.colCantidad.DisplayFormat.FormatString = "#,###,###,##0.00000";
            this.colCantidad.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colCantidad.FieldName = "Cantidad";
            this.colCantidad.Name = "colCantidad";
            this.colCantidad.Visible = true;
            this.colCantidad.VisibleIndex = 5;
            this.colCantidad.Width = 128;
            // 
            // radPanel4
            // 
            this.radPanel4.Controls.Add(this.ImprimirExcelButton);
            this.radPanel4.Dock = System.Windows.Forms.DockStyle.Top;
            this.radPanel4.Location = new System.Drawing.Point(0, 0);
            this.radPanel4.Name = "radPanel4";
            this.radPanel4.Size = new System.Drawing.Size(1091, 44);
            this.radPanel4.TabIndex = 7;
            // 
            // ImprimirExcelButton
            // 
            this.ImprimirExcelButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.ImprimirExcelButton.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ImprimirExcelButton.Image = global::Caja.Properties.Resources.print_24x24;
            this.ImprimirExcelButton.Location = new System.Drawing.Point(1000, 3);
            this.ImprimirExcelButton.Name = "ImprimirExcelButton";
            this.ImprimirExcelButton.Size = new System.Drawing.Size(88, 37);
            this.ImprimirExcelButton.TabIndex = 22;
            this.ImprimirExcelButton.Tag = "CategoriaProductogridControl";
            this.ImprimirExcelButton.Text = "Imprimir";
            this.ImprimirExcelButton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.ImprimirExcelButton.Click += new System.EventHandler(this.ImprimirExcelButton_Click);
            // 
            // Inventarios
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1091, 477);
            this.Controls.Add(this.radPanel4);
            this.Controls.Add(this.InventarioGridControl);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Inventarios";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Inventarios Iniciales";
            this.Load += new System.EventHandler(this.AreaProductosConformados_Load);
            ((System.ComponentModel.ISupportInitialize)(this.InventarioBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.InventarioGridControl)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.InventarioGridView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this._arearepositoryItemDlSearchLookUpEdit)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.AreaBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemCajaSearchLookUpEdit1View)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ProductorepositoryItemSearchLookUpEdit)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ProductoBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ProductosRepositoryItemSearchLookUpEditView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemCalcEdit1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radPanel4)).EndInit();
            this.radPanel4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.ImprimirExcelButton)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.BindingSource InventarioBindingSource;
        private CajaGridControl InventarioGridControl;
        private DevExpress.XtraGrid.Views.Grid.GridView InventarioGridView;
        private DevExpress.XtraGrid.Columns.GridColumn colArea;
        private DevExpress.XtraGrid.Columns.GridColumn colProducto;
        private System.Windows.Forms.BindingSource AreaBindingSource;
        private System.Windows.Forms.BindingSource ProductoBindingSource;
        private RepositoryItemDLSearchLookUpEdit ProductorepositoryItemSearchLookUpEdit;
        private DevExpress.XtraGrid.Views.Grid.GridView ProductosRepositoryItemSearchLookUpEditView;
        private DevExpress.XtraGrid.Columns.GridColumn colCodigo1;
        private DevExpress.XtraGrid.Columns.GridColumn colNombre2;
        private DevExpress.XtraGrid.Columns.GridColumn colPrecioCosto1;
        private DevExpress.XtraGrid.Columns.GridColumn colDescripcion;
        private Telerik.WinControls.UI.RadPanel radPanel4;
        private Telerik.WinControls.UI.RadButton ImprimirExcelButton;
        private DevExpress.XtraGrid.Columns.GridColumn colInicio;
        private DevExpress.XtraGrid.Columns.GridColumn colCantidad;
        private DevExpress.XtraGrid.Columns.GridColumn colPrecioVenta1;
        private DevExpress.XtraGrid.Columns.GridColumn colCategoria1;
        private DevExpress.XtraEditors.Repository.RepositoryItemCalcEdit repositoryItemCalcEdit1;
        private DevExpress.XtraGrid.Columns.GridColumn colProcesados;
        private RepositoryItemDLSearchLookUpEdit _arearepositoryItemDlSearchLookUpEdit;
        private DevExpress.XtraGrid.Views.Grid.GridView repositoryItemCajaSearchLookUpEdit1View;
        private DevExpress.XtraGrid.Columns.GridColumn colCodigo;
        private DevExpress.XtraGrid.Columns.GridColumn colAbreviatura;
    }
}