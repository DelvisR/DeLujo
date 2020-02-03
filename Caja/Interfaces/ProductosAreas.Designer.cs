using Caja.Controles;
using CajaComun.Datos;

namespace Caja.Interfaces
{
    partial class ProductosAreas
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
            DevExpress.XtraGrid.GridLevelNode gridLevelNode1 = new DevExpress.XtraGrid.GridLevelNode();
            this.ProductoConformadosGridView = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colAreaSolicitud = new DevExpress.XtraGrid.Columns.GridColumn();
            this.AreaRepositoryItemLookUpEdit = new DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit();
            this.AreaBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.colProductoId = new DevExpress.XtraGrid.Columns.GridColumn();
            this.ProductorepositoryItemSearchLookUpEdit = new Caja.Controles.RepositoryItemDLSearchLookUpEdit();
            this.ProductoBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.ProductosRepositoryItemSearchLookUpEditView = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colCodigo1 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colNombre2 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colPrecioCosto1 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.ColDescripc = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colEntidadProducto = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colCajas = new DevExpress.XtraGrid.Columns.GridColumn();
            this.CajasRepositoryItemCheckedComboBoxEdit = new DevExpress.XtraEditors.Repository.RepositoryItemCheckedComboBoxEdit();
            this.cajaBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.AreaProductosConformadosGridControl = new Caja.Controles.CajaGridControl();
            this.AreaGridView = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colArea = new DevExpress.XtraGrid.Columns.GridColumn();
            this.radPanel4 = new Telerik.WinControls.UI.RadPanel();
            this.ImprimirExcelButton = new Telerik.WinControls.UI.RadButton();
            this.colAreaId = new DevExpress.XtraGrid.Columns.GridColumn();
            ((System.ComponentModel.ISupportInitialize)(this.ProductoConformadosGridView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.AreaRepositoryItemLookUpEdit)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.AreaBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ProductorepositoryItemSearchLookUpEdit)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ProductoBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ProductosRepositoryItemSearchLookUpEditView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.CajasRepositoryItemCheckedComboBoxEdit)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cajaBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.AreaProductosConformadosGridControl)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.AreaGridView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radPanel4)).BeginInit();
            this.radPanel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ImprimirExcelButton)).BeginInit();
            this.SuspendLayout();
            // 
            // ProductoConformadosGridView
            // 
            this.ProductoConformadosGridView.Appearance.ColumnFilterButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(247)))), ((int)(((byte)(222)))));
            this.ProductoConformadosGridView.Appearance.ColumnFilterButton.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(184)))), ((int)(((byte)(199)))), ((int)(((byte)(146)))));
            this.ProductoConformadosGridView.Appearance.ColumnFilterButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(247)))), ((int)(((byte)(222)))));
            this.ProductoConformadosGridView.Appearance.ColumnFilterButton.ForeColor = System.Drawing.Color.Black;
            this.ProductoConformadosGridView.Appearance.ColumnFilterButton.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.ProductoConformadosGridView.Appearance.ColumnFilterButton.Options.UseBackColor = true;
            this.ProductoConformadosGridView.Appearance.ColumnFilterButton.Options.UseBorderColor = true;
            this.ProductoConformadosGridView.Appearance.ColumnFilterButton.Options.UseForeColor = true;
            this.ProductoConformadosGridView.Appearance.ColumnFilterButtonActive.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(255)))), ((int)(((byte)(244)))));
            this.ProductoConformadosGridView.Appearance.ColumnFilterButtonActive.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(213)))), ((int)(((byte)(222)))), ((int)(((byte)(183)))));
            this.ProductoConformadosGridView.Appearance.ColumnFilterButtonActive.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(255)))), ((int)(((byte)(244)))));
            this.ProductoConformadosGridView.Appearance.ColumnFilterButtonActive.ForeColor = System.Drawing.Color.Black;
            this.ProductoConformadosGridView.Appearance.ColumnFilterButtonActive.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.ProductoConformadosGridView.Appearance.ColumnFilterButtonActive.Options.UseBackColor = true;
            this.ProductoConformadosGridView.Appearance.ColumnFilterButtonActive.Options.UseBorderColor = true;
            this.ProductoConformadosGridView.Appearance.ColumnFilterButtonActive.Options.UseForeColor = true;
            this.ProductoConformadosGridView.Appearance.Empty.BackColor = System.Drawing.Color.White;
            this.ProductoConformadosGridView.Appearance.Empty.Options.UseBackColor = true;
            this.ProductoConformadosGridView.Appearance.EvenRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(247)))), ((int)(((byte)(222)))));
            this.ProductoConformadosGridView.Appearance.EvenRow.ForeColor = System.Drawing.Color.Black;
            this.ProductoConformadosGridView.Appearance.EvenRow.Options.UseBackColor = true;
            this.ProductoConformadosGridView.Appearance.EvenRow.Options.UseForeColor = true;
            this.ProductoConformadosGridView.Appearance.FilterCloseButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(247)))), ((int)(((byte)(222)))));
            this.ProductoConformadosGridView.Appearance.FilterCloseButton.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(184)))), ((int)(((byte)(199)))), ((int)(((byte)(146)))));
            this.ProductoConformadosGridView.Appearance.FilterCloseButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(247)))), ((int)(((byte)(222)))));
            this.ProductoConformadosGridView.Appearance.FilterCloseButton.ForeColor = System.Drawing.Color.Black;
            this.ProductoConformadosGridView.Appearance.FilterCloseButton.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.ProductoConformadosGridView.Appearance.FilterCloseButton.Options.UseBackColor = true;
            this.ProductoConformadosGridView.Appearance.FilterCloseButton.Options.UseBorderColor = true;
            this.ProductoConformadosGridView.Appearance.FilterCloseButton.Options.UseForeColor = true;
            this.ProductoConformadosGridView.Appearance.FilterPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(158)))), ((int)(((byte)(126)))));
            this.ProductoConformadosGridView.Appearance.FilterPanel.Font = new System.Drawing.Font("Tahoma", 12F);
            this.ProductoConformadosGridView.Appearance.FilterPanel.ForeColor = System.Drawing.Color.White;
            this.ProductoConformadosGridView.Appearance.FilterPanel.Options.UseBackColor = true;
            this.ProductoConformadosGridView.Appearance.FilterPanel.Options.UseFont = true;
            this.ProductoConformadosGridView.Appearance.FilterPanel.Options.UseForeColor = true;
            this.ProductoConformadosGridView.Appearance.FixedLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(128)))), ((int)(((byte)(88)))));
            this.ProductoConformadosGridView.Appearance.FixedLine.Options.UseBackColor = true;
            this.ProductoConformadosGridView.Appearance.FocusedCell.BackColor = System.Drawing.Color.White;
            this.ProductoConformadosGridView.Appearance.FocusedCell.ForeColor = System.Drawing.Color.Black;
            this.ProductoConformadosGridView.Appearance.FocusedCell.Options.UseBackColor = true;
            this.ProductoConformadosGridView.Appearance.FocusedCell.Options.UseForeColor = true;
            this.ProductoConformadosGridView.Appearance.FocusedRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(147)))), ((int)(((byte)(160)))), ((int)(((byte)(112)))));
            this.ProductoConformadosGridView.Appearance.FocusedRow.Font = new System.Drawing.Font("Tahoma", 12F);
            this.ProductoConformadosGridView.Appearance.FocusedRow.ForeColor = System.Drawing.Color.White;
            this.ProductoConformadosGridView.Appearance.FocusedRow.Options.UseBackColor = true;
            this.ProductoConformadosGridView.Appearance.FocusedRow.Options.UseFont = true;
            this.ProductoConformadosGridView.Appearance.FocusedRow.Options.UseForeColor = true;
            this.ProductoConformadosGridView.Appearance.FooterPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(247)))), ((int)(((byte)(222)))));
            this.ProductoConformadosGridView.Appearance.FooterPanel.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(184)))), ((int)(((byte)(199)))), ((int)(((byte)(146)))));
            this.ProductoConformadosGridView.Appearance.FooterPanel.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(247)))), ((int)(((byte)(222)))));
            this.ProductoConformadosGridView.Appearance.FooterPanel.Font = new System.Drawing.Font("Tahoma", 12F);
            this.ProductoConformadosGridView.Appearance.FooterPanel.ForeColor = System.Drawing.Color.Black;
            this.ProductoConformadosGridView.Appearance.FooterPanel.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.ProductoConformadosGridView.Appearance.FooterPanel.Options.UseBackColor = true;
            this.ProductoConformadosGridView.Appearance.FooterPanel.Options.UseBorderColor = true;
            this.ProductoConformadosGridView.Appearance.FooterPanel.Options.UseFont = true;
            this.ProductoConformadosGridView.Appearance.FooterPanel.Options.UseForeColor = true;
            this.ProductoConformadosGridView.Appearance.GroupButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(230)))), ((int)(((byte)(195)))));
            this.ProductoConformadosGridView.Appearance.GroupButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(230)))), ((int)(((byte)(195)))));
            this.ProductoConformadosGridView.Appearance.GroupButton.ForeColor = System.Drawing.Color.Black;
            this.ProductoConformadosGridView.Appearance.GroupButton.Options.UseBackColor = true;
            this.ProductoConformadosGridView.Appearance.GroupButton.Options.UseBorderColor = true;
            this.ProductoConformadosGridView.Appearance.GroupButton.Options.UseForeColor = true;
            this.ProductoConformadosGridView.Appearance.GroupFooter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(230)))), ((int)(((byte)(195)))));
            this.ProductoConformadosGridView.Appearance.GroupFooter.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(230)))), ((int)(((byte)(195)))));
            this.ProductoConformadosGridView.Appearance.GroupFooter.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Bold);
            this.ProductoConformadosGridView.Appearance.GroupFooter.ForeColor = System.Drawing.Color.Black;
            this.ProductoConformadosGridView.Appearance.GroupFooter.Options.UseBackColor = true;
            this.ProductoConformadosGridView.Appearance.GroupFooter.Options.UseBorderColor = true;
            this.ProductoConformadosGridView.Appearance.GroupFooter.Options.UseFont = true;
            this.ProductoConformadosGridView.Appearance.GroupFooter.Options.UseForeColor = true;
            this.ProductoConformadosGridView.Appearance.GroupPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(158)))), ((int)(((byte)(126)))));
            this.ProductoConformadosGridView.Appearance.GroupPanel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(247)))), ((int)(((byte)(222)))));
            this.ProductoConformadosGridView.Appearance.GroupPanel.Options.UseBackColor = true;
            this.ProductoConformadosGridView.Appearance.GroupPanel.Options.UseForeColor = true;
            this.ProductoConformadosGridView.Appearance.GroupRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(230)))), ((int)(((byte)(195)))));
            this.ProductoConformadosGridView.Appearance.GroupRow.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(230)))), ((int)(((byte)(195)))));
            this.ProductoConformadosGridView.Appearance.GroupRow.Font = new System.Drawing.Font("Tahoma", 8F, System.Drawing.FontStyle.Bold);
            this.ProductoConformadosGridView.Appearance.GroupRow.ForeColor = System.Drawing.Color.Black;
            this.ProductoConformadosGridView.Appearance.GroupRow.Options.UseBackColor = true;
            this.ProductoConformadosGridView.Appearance.GroupRow.Options.UseBorderColor = true;
            this.ProductoConformadosGridView.Appearance.GroupRow.Options.UseFont = true;
            this.ProductoConformadosGridView.Appearance.GroupRow.Options.UseForeColor = true;
            this.ProductoConformadosGridView.Appearance.HeaderPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(247)))), ((int)(((byte)(222)))));
            this.ProductoConformadosGridView.Appearance.HeaderPanel.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(184)))), ((int)(((byte)(199)))), ((int)(((byte)(146)))));
            this.ProductoConformadosGridView.Appearance.HeaderPanel.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(247)))), ((int)(((byte)(222)))));
            this.ProductoConformadosGridView.Appearance.HeaderPanel.Font = new System.Drawing.Font("Tahoma", 12F);
            this.ProductoConformadosGridView.Appearance.HeaderPanel.ForeColor = System.Drawing.Color.Black;
            this.ProductoConformadosGridView.Appearance.HeaderPanel.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.ProductoConformadosGridView.Appearance.HeaderPanel.Options.UseBackColor = true;
            this.ProductoConformadosGridView.Appearance.HeaderPanel.Options.UseBorderColor = true;
            this.ProductoConformadosGridView.Appearance.HeaderPanel.Options.UseFont = true;
            this.ProductoConformadosGridView.Appearance.HeaderPanel.Options.UseForeColor = true;
            this.ProductoConformadosGridView.Appearance.HideSelectionRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(197)))), ((int)(((byte)(207)))), ((int)(((byte)(170)))));
            this.ProductoConformadosGridView.Appearance.HideSelectionRow.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(147)))), ((int)(((byte)(160)))), ((int)(((byte)(112)))));
            this.ProductoConformadosGridView.Appearance.HideSelectionRow.Options.UseBackColor = true;
            this.ProductoConformadosGridView.Appearance.HideSelectionRow.Options.UseForeColor = true;
            this.ProductoConformadosGridView.Appearance.HorzLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(136)))), ((int)(((byte)(168)))), ((int)(((byte)(128)))));
            this.ProductoConformadosGridView.Appearance.HorzLine.Options.UseBackColor = true;
            this.ProductoConformadosGridView.Appearance.Preview.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(253)))), ((int)(((byte)(247)))));
            this.ProductoConformadosGridView.Appearance.Preview.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(147)))), ((int)(((byte)(160)))), ((int)(((byte)(112)))));
            this.ProductoConformadosGridView.Appearance.Preview.Options.UseBackColor = true;
            this.ProductoConformadosGridView.Appearance.Preview.Options.UseForeColor = true;
            this.ProductoConformadosGridView.Appearance.Row.BackColor = System.Drawing.Color.White;
            this.ProductoConformadosGridView.Appearance.Row.Font = new System.Drawing.Font("Tahoma", 12F);
            this.ProductoConformadosGridView.Appearance.Row.ForeColor = System.Drawing.Color.Black;
            this.ProductoConformadosGridView.Appearance.Row.Options.UseBackColor = true;
            this.ProductoConformadosGridView.Appearance.Row.Options.UseFont = true;
            this.ProductoConformadosGridView.Appearance.Row.Options.UseForeColor = true;
            this.ProductoConformadosGridView.Appearance.RowSeparator.BackColor = System.Drawing.Color.White;
            this.ProductoConformadosGridView.Appearance.RowSeparator.Options.UseBackColor = true;
            this.ProductoConformadosGridView.Appearance.SelectedRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(166)))), ((int)(((byte)(178)))), ((int)(((byte)(133)))));
            this.ProductoConformadosGridView.Appearance.SelectedRow.ForeColor = System.Drawing.Color.White;
            this.ProductoConformadosGridView.Appearance.SelectedRow.Options.UseBackColor = true;
            this.ProductoConformadosGridView.Appearance.SelectedRow.Options.UseForeColor = true;
            this.ProductoConformadosGridView.Appearance.TopNewRow.BackColor = System.Drawing.Color.White;
            this.ProductoConformadosGridView.Appearance.TopNewRow.Font = new System.Drawing.Font("Tahoma", 12F);
            this.ProductoConformadosGridView.Appearance.TopNewRow.Options.UseBackColor = true;
            this.ProductoConformadosGridView.Appearance.TopNewRow.Options.UseFont = true;
            this.ProductoConformadosGridView.Appearance.VertLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(136)))), ((int)(((byte)(160)))), ((int)(((byte)(188)))));
            this.ProductoConformadosGridView.Appearance.VertLine.Options.UseBackColor = true;
            this.ProductoConformadosGridView.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colAreaId,
            this.colAreaSolicitud,
            this.colProductoId,
            this.ColDescripc,
            this.colEntidadProducto,
            this.colCajas});
            this.ProductoConformadosGridView.GridControl = this.AreaProductosConformadosGridControl;
            this.ProductoConformadosGridView.Name = "ProductoConformadosGridView";
            this.ProductoConformadosGridView.OptionsCustomization.AllowGroup = false;
            this.ProductoConformadosGridView.OptionsView.EnableAppearanceEvenRow = true;
            this.ProductoConformadosGridView.OptionsView.NewItemRowPosition = DevExpress.XtraGrid.Views.Grid.NewItemRowPosition.Top;
            this.ProductoConformadosGridView.OptionsView.ShowGroupPanel = false;
            this.ProductoConformadosGridView.SortInfo.AddRange(new DevExpress.XtraGrid.Columns.GridColumnSortInfo[] {
            new DevExpress.XtraGrid.Columns.GridColumnSortInfo(this.colProductoId, DevExpress.Data.ColumnSortOrder.Ascending)});
            this.ProductoConformadosGridView.InitNewRow += new DevExpress.XtraGrid.Views.Grid.InitNewRowEventHandler(this.ProductoConformadosGridView_InitNewRow);
            this.ProductoConformadosGridView.ShownEditor += new System.EventHandler(this.ProductoConformadosGridView_ShownEditor);
            this.ProductoConformadosGridView.ValidateRow += new DevExpress.XtraGrid.Views.Base.ValidateRowEventHandler(this.AreaProductosConformadosGridView_ValidateRow);
            this.ProductoConformadosGridView.RowUpdated += new DevExpress.XtraGrid.Views.Base.RowObjectEventHandler(this.ProductoConformadosGridView_RowUpdated);
            this.ProductoConformadosGridView.CustomUnboundColumnData += new DevExpress.XtraGrid.Views.Base.CustomColumnDataEventHandler(this.ProductoConformadosGridView_CustomUnboundColumnData);
            // 
            // colAreaSolicitud
            // 
            this.colAreaSolicitud.Caption = "Área Solicitud";
            this.colAreaSolicitud.ColumnEdit = this.AreaRepositoryItemLookUpEdit;
            this.colAreaSolicitud.FieldName = "AreaSolicitudId";
            this.colAreaSolicitud.Name = "colAreaSolicitud";
            this.colAreaSolicitud.ToolTip = "Área a la que se le realiza la solicitud del producto";
            this.colAreaSolicitud.Visible = true;
            this.colAreaSolicitud.VisibleIndex = 0;
            this.colAreaSolicitud.Width = 150;
            // 
            // AreaRepositoryItemLookUpEdit
            // 
            this.AreaRepositoryItemLookUpEdit.AppearanceDropDown.Font = new System.Drawing.Font("Tahoma", 12F);
            this.AreaRepositoryItemLookUpEdit.AppearanceDropDown.Options.UseFont = true;
            this.AreaRepositoryItemLookUpEdit.AppearanceDropDownHeader.Font = new System.Drawing.Font("Tahoma", 12F);
            this.AreaRepositoryItemLookUpEdit.AppearanceDropDownHeader.Options.UseFont = true;
            this.AreaRepositoryItemLookUpEdit.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup;
            this.AreaRepositoryItemLookUpEdit.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.AreaRepositoryItemLookUpEdit.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] {
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("NombreArea", "Nombre Área", 5, DevExpress.Utils.FormatType.None, "", true, DevExpress.Utils.HorzAlignment.Near)});
            this.AreaRepositoryItemLookUpEdit.DataSource = this.AreaBindingSource;
            this.AreaRepositoryItemLookUpEdit.DisplayMember = "NombreArea";
            this.AreaRepositoryItemLookUpEdit.Name = "AreaRepositoryItemLookUpEdit";
            this.AreaRepositoryItemLookUpEdit.NullText = "";
            this.AreaRepositoryItemLookUpEdit.ShowHeader = false;
            this.AreaRepositoryItemLookUpEdit.ValueMember = "AreaId";
            this.AreaRepositoryItemLookUpEdit.EditValueChanged += new System.EventHandler(this.AreaRepositoryItemLookUpEdit_EditValueChanged);
            // 
            // AreaBindingSource
            // 
            this.AreaBindingSource.DataSource = typeof(CajaComun.Datos.Area);
            // 
            // colProductoId
            // 
            this.colProductoId.Caption = "Producto";
            this.colProductoId.ColumnEdit = this.ProductorepositoryItemSearchLookUpEdit;
            this.colProductoId.FieldName = "ProductoId";
            this.colProductoId.Name = "colProductoId";
            this.colProductoId.SortMode = DevExpress.XtraGrid.ColumnSortMode.DisplayText;
            this.colProductoId.ToolTip = "Producto Compuesto";
            this.colProductoId.Visible = true;
            this.colProductoId.VisibleIndex = 1;
            this.colProductoId.Width = 209;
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
            this.colPrecioCosto1});
            this.ProductosRepositoryItemSearchLookUpEditView.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
            this.ProductosRepositoryItemSearchLookUpEditView.Name = "ProductosRepositoryItemSearchLookUpEditView";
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
            this.colCodigo1.Width = 303;
            // 
            // colNombre2
            // 
            this.colNombre2.FieldName = "Nombre";
            this.colNombre2.Name = "colNombre2";
            this.colNombre2.Visible = true;
            this.colNombre2.VisibleIndex = 1;
            this.colNombre2.Width = 697;
            // 
            // colPrecioCosto1
            // 
            this.colPrecioCosto1.Caption = "Costo";
            this.colPrecioCosto1.FieldName = "PrecioCosto";
            this.colPrecioCosto1.Name = "colPrecioCosto1";
            this.colPrecioCosto1.Visible = true;
            this.colPrecioCosto1.VisibleIndex = 2;
            this.colPrecioCosto1.Width = 164;
            // 
            // ColDescripc
            // 
            this.ColDescripc.Caption = "Nombre";
            this.ColDescripc.FieldName = "Producto.Nombre";
            this.ColDescripc.Name = "ColDescripc";
            this.ColDescripc.OptionsColumn.AllowEdit = false;
            this.ColDescripc.OptionsColumn.TabStop = false;
            this.ColDescripc.Visible = true;
            this.ColDescripc.VisibleIndex = 2;
            this.ColDescripc.Width = 463;
            // 
            // colEntidadProducto
            // 
            this.colEntidadProducto.FieldName = "Producto";
            this.colEntidadProducto.Name = "colEntidadProducto";
            // 
            // colCajas
            // 
            this.colCajas.Caption = "Limitar a Caja(s)";
            this.colCajas.ColumnEdit = this.CajasRepositoryItemCheckedComboBoxEdit;
            this.colCajas.FieldName = "Cajas";
            this.colCajas.Name = "colCajas";
            this.colCajas.ToolTip = "Cajas a los que estará limitada la venta de este producto";
            this.colCajas.UnboundType = DevExpress.Data.UnboundColumnType.String;
            this.colCajas.Visible = true;
            this.colCajas.VisibleIndex = 3;
            // 
            // CajasRepositoryItemCheckedComboBoxEdit
            // 
            this.CajasRepositoryItemCheckedComboBoxEdit.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.CajasRepositoryItemCheckedComboBoxEdit.DataSource = this.cajaBindingSource;
            this.CajasRepositoryItemCheckedComboBoxEdit.DisplayMember = "Descripcion";
            this.CajasRepositoryItemCheckedComboBoxEdit.Name = "CajasRepositoryItemCheckedComboBoxEdit";
            this.CajasRepositoryItemCheckedComboBoxEdit.SelectAllItemVisible = false;
            this.CajasRepositoryItemCheckedComboBoxEdit.ShowButtons = false;
            this.CajasRepositoryItemCheckedComboBoxEdit.ValueMember = "CajaId";
            // 
            // cajaBindingSource
            // 
            this.cajaBindingSource.DataSource = typeof(CajaComun.Datos.Caja);
            // 
            // AreaProductosConformadosGridControl
            // 
            this.AreaProductosConformadosGridControl.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.AreaProductosConformadosGridControl.Cursor = System.Windows.Forms.Cursors.Default;
            this.AreaProductosConformadosGridControl.DataSource = this.AreaBindingSource;
            this.AreaProductosConformadosGridControl.DContext = null;
            gridLevelNode1.LevelTemplate = this.ProductoConformadosGridView;
            gridLevelNode1.RelationName = "ProductoArea";
            this.AreaProductosConformadosGridControl.LevelTree.Nodes.AddRange(new DevExpress.XtraGrid.GridLevelNode[] {
            gridLevelNode1});
            this.AreaProductosConformadosGridControl.Location = new System.Drawing.Point(0, 46);
            this.AreaProductosConformadosGridControl.MainView = this.AreaGridView;
            this.AreaProductosConformadosGridControl.MostrarBotonEliminarEnViews = "ProductoConformadosGridView";
            this.AreaProductosConformadosGridControl.MostrarBotonImprimirEnViews = null;
            this.AreaProductosConformadosGridControl.Name = "AreaProductosConformadosGridControl";
            this.AreaProductosConformadosGridControl.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] {
            this.ProductorepositoryItemSearchLookUpEdit,
            this.AreaRepositoryItemLookUpEdit,
            this.CajasRepositoryItemCheckedComboBoxEdit});
            this.AreaProductosConformadosGridControl.ShowOnlyPredefinedDetails = true;
            this.AreaProductosConformadosGridControl.Size = new System.Drawing.Size(1091, 430);
            this.AreaProductosConformadosGridControl.TabIndex = 1;
            this.AreaProductosConformadosGridControl.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.AreaGridView,
            this.ProductoConformadosGridView});
            // 
            // AreaGridView
            // 
            this.AreaGridView.Appearance.ColumnFilterButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.AreaGridView.Appearance.ColumnFilterButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.AreaGridView.Appearance.ColumnFilterButton.ForeColor = System.Drawing.Color.Black;
            this.AreaGridView.Appearance.ColumnFilterButton.Options.UseBackColor = true;
            this.AreaGridView.Appearance.ColumnFilterButton.Options.UseBorderColor = true;
            this.AreaGridView.Appearance.ColumnFilterButton.Options.UseForeColor = true;
            this.AreaGridView.Appearance.ColumnFilterButtonActive.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(240)))), ((int)(((byte)(163)))));
            this.AreaGridView.Appearance.ColumnFilterButtonActive.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(240)))), ((int)(((byte)(163)))));
            this.AreaGridView.Appearance.ColumnFilterButtonActive.ForeColor = System.Drawing.Color.Black;
            this.AreaGridView.Appearance.ColumnFilterButtonActive.Options.UseBackColor = true;
            this.AreaGridView.Appearance.ColumnFilterButtonActive.Options.UseBorderColor = true;
            this.AreaGridView.Appearance.ColumnFilterButtonActive.Options.UseForeColor = true;
            this.AreaGridView.Appearance.Empty.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.AreaGridView.Appearance.Empty.BackColor2 = System.Drawing.Color.White;
            this.AreaGridView.Appearance.Empty.Options.UseBackColor = true;
            this.AreaGridView.Appearance.EvenRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(173)))));
            this.AreaGridView.Appearance.EvenRow.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(173)))));
            this.AreaGridView.Appearance.EvenRow.ForeColor = System.Drawing.Color.Black;
            this.AreaGridView.Appearance.EvenRow.Options.UseBackColor = true;
            this.AreaGridView.Appearance.EvenRow.Options.UseBorderColor = true;
            this.AreaGridView.Appearance.EvenRow.Options.UseForeColor = true;
            this.AreaGridView.Appearance.FilterCloseButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.AreaGridView.Appearance.FilterCloseButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.AreaGridView.Appearance.FilterCloseButton.ForeColor = System.Drawing.Color.Black;
            this.AreaGridView.Appearance.FilterCloseButton.Options.UseBackColor = true;
            this.AreaGridView.Appearance.FilterCloseButton.Options.UseBorderColor = true;
            this.AreaGridView.Appearance.FilterCloseButton.Options.UseForeColor = true;
            this.AreaGridView.Appearance.FilterPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.AreaGridView.Appearance.FilterPanel.BackColor2 = System.Drawing.Color.White;
            this.AreaGridView.Appearance.FilterPanel.Font = new System.Drawing.Font("Tahoma", 10F);
            this.AreaGridView.Appearance.FilterPanel.ForeColor = System.Drawing.Color.Black;
            this.AreaGridView.Appearance.FilterPanel.Options.UseBackColor = true;
            this.AreaGridView.Appearance.FilterPanel.Options.UseFont = true;
            this.AreaGridView.Appearance.FilterPanel.Options.UseForeColor = true;
            this.AreaGridView.Appearance.FixedLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(159)))), ((int)(((byte)(69)))));
            this.AreaGridView.Appearance.FixedLine.Options.UseBackColor = true;
            this.AreaGridView.Appearance.FocusedCell.BackColor = System.Drawing.Color.White;
            this.AreaGridView.Appearance.FocusedCell.ForeColor = System.Drawing.Color.Black;
            this.AreaGridView.Appearance.FocusedCell.Options.UseBackColor = true;
            this.AreaGridView.Appearance.FocusedCell.Options.UseForeColor = true;
            this.AreaGridView.Appearance.FocusedRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(129)))), ((int)(((byte)(152)))), ((int)(((byte)(49)))));
            this.AreaGridView.Appearance.FocusedRow.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(144)))), ((int)(((byte)(167)))), ((int)(((byte)(62)))));
            this.AreaGridView.Appearance.FocusedRow.Font = new System.Drawing.Font("Tahoma", 12F);
            this.AreaGridView.Appearance.FocusedRow.ForeColor = System.Drawing.Color.White;
            this.AreaGridView.Appearance.FocusedRow.Options.UseBackColor = true;
            this.AreaGridView.Appearance.FocusedRow.Options.UseBorderColor = true;
            this.AreaGridView.Appearance.FocusedRow.Options.UseFont = true;
            this.AreaGridView.Appearance.FocusedRow.Options.UseForeColor = true;
            this.AreaGridView.Appearance.FooterPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.AreaGridView.Appearance.FooterPanel.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.AreaGridView.Appearance.FooterPanel.Font = new System.Drawing.Font("Tahoma", 10F);
            this.AreaGridView.Appearance.FooterPanel.ForeColor = System.Drawing.Color.Black;
            this.AreaGridView.Appearance.FooterPanel.Options.UseBackColor = true;
            this.AreaGridView.Appearance.FooterPanel.Options.UseBorderColor = true;
            this.AreaGridView.Appearance.FooterPanel.Options.UseFont = true;
            this.AreaGridView.Appearance.FooterPanel.Options.UseForeColor = true;
            this.AreaGridView.Appearance.GroupButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.AreaGridView.Appearance.GroupButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.AreaGridView.Appearance.GroupButton.ForeColor = System.Drawing.Color.Black;
            this.AreaGridView.Appearance.GroupButton.Options.UseBackColor = true;
            this.AreaGridView.Appearance.GroupButton.Options.UseBorderColor = true;
            this.AreaGridView.Appearance.GroupButton.Options.UseForeColor = true;
            this.AreaGridView.Appearance.GroupFooter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.AreaGridView.Appearance.GroupFooter.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.AreaGridView.Appearance.GroupFooter.Font = new System.Drawing.Font("Tahoma", 10F);
            this.AreaGridView.Appearance.GroupFooter.ForeColor = System.Drawing.Color.Black;
            this.AreaGridView.Appearance.GroupFooter.Options.UseBackColor = true;
            this.AreaGridView.Appearance.GroupFooter.Options.UseBorderColor = true;
            this.AreaGridView.Appearance.GroupFooter.Options.UseFont = true;
            this.AreaGridView.Appearance.GroupFooter.Options.UseForeColor = true;
            this.AreaGridView.Appearance.GroupPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.AreaGridView.Appearance.GroupPanel.BackColor2 = System.Drawing.Color.White;
            this.AreaGridView.Appearance.GroupPanel.Font = new System.Drawing.Font("Tahoma", 10F);
            this.AreaGridView.Appearance.GroupPanel.ForeColor = System.Drawing.Color.Black;
            this.AreaGridView.Appearance.GroupPanel.Options.UseBackColor = true;
            this.AreaGridView.Appearance.GroupPanel.Options.UseFont = true;
            this.AreaGridView.Appearance.GroupPanel.Options.UseForeColor = true;
            this.AreaGridView.Appearance.GroupRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.AreaGridView.Appearance.GroupRow.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.AreaGridView.Appearance.GroupRow.Font = new System.Drawing.Font("Tahoma", 10F);
            this.AreaGridView.Appearance.GroupRow.ForeColor = System.Drawing.Color.Black;
            this.AreaGridView.Appearance.GroupRow.Options.UseBackColor = true;
            this.AreaGridView.Appearance.GroupRow.Options.UseBorderColor = true;
            this.AreaGridView.Appearance.GroupRow.Options.UseFont = true;
            this.AreaGridView.Appearance.GroupRow.Options.UseForeColor = true;
            this.AreaGridView.Appearance.HeaderPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(214)))), ((int)(((byte)(115)))));
            this.AreaGridView.Appearance.HeaderPanel.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(214)))), ((int)(((byte)(115)))));
            this.AreaGridView.Appearance.HeaderPanel.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold);
            this.AreaGridView.Appearance.HeaderPanel.ForeColor = System.Drawing.Color.Black;
            this.AreaGridView.Appearance.HeaderPanel.Options.UseBackColor = true;
            this.AreaGridView.Appearance.HeaderPanel.Options.UseBorderColor = true;
            this.AreaGridView.Appearance.HeaderPanel.Options.UseFont = true;
            this.AreaGridView.Appearance.HeaderPanel.Options.UseForeColor = true;
            this.AreaGridView.Appearance.HideSelectionRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(176)))), ((int)(((byte)(84)))));
            this.AreaGridView.Appearance.HideSelectionRow.ForeColor = System.Drawing.Color.White;
            this.AreaGridView.Appearance.HideSelectionRow.Options.UseBackColor = true;
            this.AreaGridView.Appearance.HideSelectionRow.Options.UseForeColor = true;
            this.AreaGridView.Appearance.HorzLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.AreaGridView.Appearance.HorzLine.Options.UseBackColor = true;
            this.AreaGridView.Appearance.OddRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(240)))), ((int)(((byte)(163)))));
            this.AreaGridView.Appearance.OddRow.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(240)))), ((int)(((byte)(163)))));
            this.AreaGridView.Appearance.OddRow.ForeColor = System.Drawing.Color.Black;
            this.AreaGridView.Appearance.OddRow.Options.UseBackColor = true;
            this.AreaGridView.Appearance.OddRow.Options.UseBorderColor = true;
            this.AreaGridView.Appearance.OddRow.Options.UseForeColor = true;
            this.AreaGridView.Appearance.Preview.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(255)))), ((int)(((byte)(220)))));
            this.AreaGridView.Appearance.Preview.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(255)))), ((int)(((byte)(220)))));
            this.AreaGridView.Appearance.Preview.Font = new System.Drawing.Font("Verdana", 7.5F);
            this.AreaGridView.Appearance.Preview.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(157)))), ((int)(((byte)(177)))), ((int)(((byte)(90)))));
            this.AreaGridView.Appearance.Preview.Options.UseBackColor = true;
            this.AreaGridView.Appearance.Preview.Options.UseBorderColor = true;
            this.AreaGridView.Appearance.Preview.Options.UseFont = true;
            this.AreaGridView.Appearance.Preview.Options.UseForeColor = true;
            this.AreaGridView.Appearance.Row.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(173)))));
            this.AreaGridView.Appearance.Row.Font = new System.Drawing.Font("Tahoma", 12F);
            this.AreaGridView.Appearance.Row.ForeColor = System.Drawing.Color.Black;
            this.AreaGridView.Appearance.Row.Options.UseBackColor = true;
            this.AreaGridView.Appearance.Row.Options.UseFont = true;
            this.AreaGridView.Appearance.Row.Options.UseForeColor = true;
            this.AreaGridView.Appearance.RowSeparator.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.AreaGridView.Appearance.RowSeparator.BackColor2 = System.Drawing.Color.White;
            this.AreaGridView.Appearance.RowSeparator.Options.UseBackColor = true;
            this.AreaGridView.Appearance.SelectedRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(144)))), ((int)(((byte)(167)))), ((int)(((byte)(62)))));
            this.AreaGridView.Appearance.SelectedRow.Options.UseBackColor = true;
            this.AreaGridView.Appearance.TopNewRow.BackColor = System.Drawing.Color.White;
            this.AreaGridView.Appearance.TopNewRow.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Italic);
            this.AreaGridView.Appearance.TopNewRow.Options.UseBackColor = true;
            this.AreaGridView.Appearance.TopNewRow.Options.UseFont = true;
            this.AreaGridView.Appearance.VertLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.AreaGridView.Appearance.VertLine.Options.UseBackColor = true;
            this.AreaGridView.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colArea});
            this.AreaGridView.GridControl = this.AreaProductosConformadosGridControl;
            this.AreaGridView.Name = "AreaGridView";
            this.AreaGridView.OptionsBehavior.AllowDeleteRows = DevExpress.Utils.DefaultBoolean.False;
            this.AreaGridView.OptionsBehavior.Editable = false;
            this.AreaGridView.OptionsCustomization.AllowGroup = false;
            this.AreaGridView.OptionsCustomization.AllowQuickHideColumns = false;
            this.AreaGridView.OptionsDetail.AllowExpandEmptyDetails = true;
            this.AreaGridView.OptionsDetail.ShowDetailTabs = false;
            this.AreaGridView.OptionsNavigation.AutoFocusNewRow = true;
            this.AreaGridView.OptionsNavigation.EnterMoveNextColumn = true;
            this.AreaGridView.OptionsView.EnableAppearanceEvenRow = true;
            this.AreaGridView.OptionsView.EnableAppearanceOddRow = true;
            this.AreaGridView.OptionsView.RowAutoHeight = true;
            this.AreaGridView.OptionsView.ShowGroupPanel = false;
            this.AreaGridView.SortInfo.AddRange(new DevExpress.XtraGrid.Columns.GridColumnSortInfo[] {
            new DevExpress.XtraGrid.Columns.GridColumnSortInfo(this.colArea, DevExpress.Data.ColumnSortOrder.Ascending)});
            // 
            // colArea
            // 
            this.colArea.Caption = "Área";
            this.colArea.FieldName = "NombreArea";
            this.colArea.Name = "colArea";
            this.colArea.ToolTip = "Área al que pertenece";
            this.colArea.Visible = true;
            this.colArea.VisibleIndex = 0;
            this.colArea.Width = 307;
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
            // colAreaId
            // 
            this.colAreaId.Caption = "gridColumn1";
            this.colAreaId.FieldName = "AreaId";
            this.colAreaId.Name = "colAreaId";
            // 
            // ProductosAreas
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1091, 477);
            this.Controls.Add(this.radPanel4);
            this.Controls.Add(this.AreaProductosConformadosGridControl);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ProductosAreas";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Productos Conformados por Áreas";
            this.Load += new System.EventHandler(this.AreaProductosConformados_Load);
            ((System.ComponentModel.ISupportInitialize)(this.ProductoConformadosGridView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.AreaRepositoryItemLookUpEdit)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.AreaBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ProductorepositoryItemSearchLookUpEdit)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ProductoBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ProductosRepositoryItemSearchLookUpEditView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.CajasRepositoryItemCheckedComboBoxEdit)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cajaBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.AreaProductosConformadosGridControl)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.AreaGridView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radPanel4)).EndInit();
            this.radPanel4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.ImprimirExcelButton)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private CajaGridControl AreaProductosConformadosGridControl;
        private DevExpress.XtraGrid.Views.Grid.GridView AreaGridView;
        private DevExpress.XtraGrid.Columns.GridColumn colArea;
        private System.Windows.Forms.BindingSource AreaBindingSource;
        private System.Windows.Forms.BindingSource ProductoBindingSource;
        private RepositoryItemDLSearchLookUpEdit ProductorepositoryItemSearchLookUpEdit;
        private DevExpress.XtraGrid.Views.Grid.GridView ProductosRepositoryItemSearchLookUpEditView;
        private DevExpress.XtraGrid.Columns.GridColumn colCodigo1;
        private DevExpress.XtraGrid.Columns.GridColumn colNombre2;
        private DevExpress.XtraGrid.Columns.GridColumn colPrecioCosto1;
        private Telerik.WinControls.UI.RadPanel radPanel4;
        private Telerik.WinControls.UI.RadButton ImprimirExcelButton;
        private DevExpress.XtraGrid.Views.Grid.GridView ProductoConformadosGridView;
        private DevExpress.XtraGrid.Columns.GridColumn colProductoId;
        private DevExpress.XtraGrid.Columns.GridColumn ColDescripc;
        private DevExpress.XtraGrid.Columns.GridColumn colEntidadProducto;
        private DevExpress.XtraGrid.Columns.GridColumn colAreaSolicitud;
        private DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit AreaRepositoryItemLookUpEdit;
        private DevExpress.XtraGrid.Columns.GridColumn colCajas;
        private DevExpress.XtraEditors.Repository.RepositoryItemCheckedComboBoxEdit CajasRepositoryItemCheckedComboBoxEdit;
        private System.Windows.Forms.BindingSource cajaBindingSource;
        private DevExpress.XtraGrid.Columns.GridColumn colAreaId;
    }
}