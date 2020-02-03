using Caja.Controles;
using CajaComun.Datos;

namespace Caja.Interfaces
{
    partial class AreaProductosConformados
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
            this.AreaProductosConformadosBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.AreaProductosConformadosGridControl = new Caja.Controles.CajaGridControl();
            this.AreaProductosConformadosGridView = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colArea = new DevExpress.XtraGrid.Columns.GridColumn();
            this.ArearepositoryItemLookUpEdit = new DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit();
            this.AreaBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.colAreaSolicitud = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colProducto = new DevExpress.XtraGrid.Columns.GridColumn();
            this.ProductorepositoryItemSearchLookUpEdit = new RepositoryItemDLSearchLookUpEdit();
            this.ProductoBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.ProductosRepositoryItemSearchLookUpEditView = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colCodigo1 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colNombre2 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colPrecioCosto1 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colDescripcion = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colCajas = new DevExpress.XtraGrid.Columns.GridColumn();
            this.CajasRepositoryItemCheckedComboBoxEdit = new DevExpress.XtraEditors.Repository.RepositoryItemCheckedComboBoxEdit();
            this.cajaBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.radPanel4 = new Telerik.WinControls.UI.RadPanel();
            this.ImprimirExcelButton = new Telerik.WinControls.UI.RadButton();
            ((System.ComponentModel.ISupportInitialize)(this.AreaProductosConformadosBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.AreaProductosConformadosGridControl)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.AreaProductosConformadosGridView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ArearepositoryItemLookUpEdit)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.AreaBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ProductorepositoryItemSearchLookUpEdit)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ProductoBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ProductosRepositoryItemSearchLookUpEditView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.CajasRepositoryItemCheckedComboBoxEdit)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cajaBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radPanel4)).BeginInit();
            this.radPanel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ImprimirExcelButton)).BeginInit();
            this.SuspendLayout();
            // 
            // AreaProductosConformadosBindingSource
            // 
            this.AreaProductosConformadosBindingSource.DataSource = typeof(ProductoArea);
            // 
            // AreaProductosConformadosGridControl
            // 
            this.AreaProductosConformadosGridControl.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.AreaProductosConformadosGridControl.DataSource = this.AreaProductosConformadosBindingSource;
            this.AreaProductosConformadosGridControl.DContext = null;
            this.AreaProductosConformadosGridControl.Location = new System.Drawing.Point(0, 50);
            this.AreaProductosConformadosGridControl.MainView = this.AreaProductosConformadosGridView;
            this.AreaProductosConformadosGridControl.MostrarBotonEliminarEnViews = "AreaProductosConformadosGridView";
            this.AreaProductosConformadosGridControl.Name = "AreaProductosConformadosGridControl";
            this.AreaProductosConformadosGridControl.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] {
            this.ArearepositoryItemLookUpEdit,
            this.ProductorepositoryItemSearchLookUpEdit,
            this.CajasRepositoryItemCheckedComboBoxEdit});
            this.AreaProductosConformadosGridControl.ShowOnlyPredefinedDetails = true;
            this.AreaProductosConformadosGridControl.Size = new System.Drawing.Size(1020, 432);
            this.AreaProductosConformadosGridControl.TabIndex = 1;
            this.AreaProductosConformadosGridControl.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.AreaProductosConformadosGridView});
            // 
            // AreaProductosConformadosGridView
            // 
            this.AreaProductosConformadosGridView.Appearance.ColumnFilterButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.AreaProductosConformadosGridView.Appearance.ColumnFilterButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.AreaProductosConformadosGridView.Appearance.ColumnFilterButton.ForeColor = System.Drawing.Color.Black;
            this.AreaProductosConformadosGridView.Appearance.ColumnFilterButton.Options.UseBackColor = true;
            this.AreaProductosConformadosGridView.Appearance.ColumnFilterButton.Options.UseBorderColor = true;
            this.AreaProductosConformadosGridView.Appearance.ColumnFilterButton.Options.UseForeColor = true;
            this.AreaProductosConformadosGridView.Appearance.ColumnFilterButtonActive.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(240)))), ((int)(((byte)(163)))));
            this.AreaProductosConformadosGridView.Appearance.ColumnFilterButtonActive.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(240)))), ((int)(((byte)(163)))));
            this.AreaProductosConformadosGridView.Appearance.ColumnFilterButtonActive.ForeColor = System.Drawing.Color.Black;
            this.AreaProductosConformadosGridView.Appearance.ColumnFilterButtonActive.Options.UseBackColor = true;
            this.AreaProductosConformadosGridView.Appearance.ColumnFilterButtonActive.Options.UseBorderColor = true;
            this.AreaProductosConformadosGridView.Appearance.ColumnFilterButtonActive.Options.UseForeColor = true;
            this.AreaProductosConformadosGridView.Appearance.Empty.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.AreaProductosConformadosGridView.Appearance.Empty.BackColor2 = System.Drawing.Color.White;
            this.AreaProductosConformadosGridView.Appearance.Empty.Options.UseBackColor = true;
            this.AreaProductosConformadosGridView.Appearance.EvenRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(173)))));
            this.AreaProductosConformadosGridView.Appearance.EvenRow.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(173)))));
            this.AreaProductosConformadosGridView.Appearance.EvenRow.ForeColor = System.Drawing.Color.Black;
            this.AreaProductosConformadosGridView.Appearance.EvenRow.Options.UseBackColor = true;
            this.AreaProductosConformadosGridView.Appearance.EvenRow.Options.UseBorderColor = true;
            this.AreaProductosConformadosGridView.Appearance.EvenRow.Options.UseForeColor = true;
            this.AreaProductosConformadosGridView.Appearance.FilterCloseButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.AreaProductosConformadosGridView.Appearance.FilterCloseButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.AreaProductosConformadosGridView.Appearance.FilterCloseButton.ForeColor = System.Drawing.Color.Black;
            this.AreaProductosConformadosGridView.Appearance.FilterCloseButton.Options.UseBackColor = true;
            this.AreaProductosConformadosGridView.Appearance.FilterCloseButton.Options.UseBorderColor = true;
            this.AreaProductosConformadosGridView.Appearance.FilterCloseButton.Options.UseForeColor = true;
            this.AreaProductosConformadosGridView.Appearance.FilterPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.AreaProductosConformadosGridView.Appearance.FilterPanel.BackColor2 = System.Drawing.Color.White;
            this.AreaProductosConformadosGridView.Appearance.FilterPanel.Font = new System.Drawing.Font("Tahoma", 10F);
            this.AreaProductosConformadosGridView.Appearance.FilterPanel.ForeColor = System.Drawing.Color.Black;
            this.AreaProductosConformadosGridView.Appearance.FilterPanel.Options.UseBackColor = true;
            this.AreaProductosConformadosGridView.Appearance.FilterPanel.Options.UseFont = true;
            this.AreaProductosConformadosGridView.Appearance.FilterPanel.Options.UseForeColor = true;
            this.AreaProductosConformadosGridView.Appearance.FixedLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(159)))), ((int)(((byte)(69)))));
            this.AreaProductosConformadosGridView.Appearance.FixedLine.Options.UseBackColor = true;
            this.AreaProductosConformadosGridView.Appearance.FocusedCell.BackColor = System.Drawing.Color.White;
            this.AreaProductosConformadosGridView.Appearance.FocusedCell.ForeColor = System.Drawing.Color.Black;
            this.AreaProductosConformadosGridView.Appearance.FocusedCell.Options.UseBackColor = true;
            this.AreaProductosConformadosGridView.Appearance.FocusedCell.Options.UseForeColor = true;
            this.AreaProductosConformadosGridView.Appearance.FocusedRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(129)))), ((int)(((byte)(152)))), ((int)(((byte)(49)))));
            this.AreaProductosConformadosGridView.Appearance.FocusedRow.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(144)))), ((int)(((byte)(167)))), ((int)(((byte)(62)))));
            this.AreaProductosConformadosGridView.Appearance.FocusedRow.Font = new System.Drawing.Font("Tahoma", 12F);
            this.AreaProductosConformadosGridView.Appearance.FocusedRow.ForeColor = System.Drawing.Color.White;
            this.AreaProductosConformadosGridView.Appearance.FocusedRow.Options.UseBackColor = true;
            this.AreaProductosConformadosGridView.Appearance.FocusedRow.Options.UseBorderColor = true;
            this.AreaProductosConformadosGridView.Appearance.FocusedRow.Options.UseFont = true;
            this.AreaProductosConformadosGridView.Appearance.FocusedRow.Options.UseForeColor = true;
            this.AreaProductosConformadosGridView.Appearance.FooterPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.AreaProductosConformadosGridView.Appearance.FooterPanel.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.AreaProductosConformadosGridView.Appearance.FooterPanel.Font = new System.Drawing.Font("Tahoma", 10F);
            this.AreaProductosConformadosGridView.Appearance.FooterPanel.ForeColor = System.Drawing.Color.Black;
            this.AreaProductosConformadosGridView.Appearance.FooterPanel.Options.UseBackColor = true;
            this.AreaProductosConformadosGridView.Appearance.FooterPanel.Options.UseBorderColor = true;
            this.AreaProductosConformadosGridView.Appearance.FooterPanel.Options.UseFont = true;
            this.AreaProductosConformadosGridView.Appearance.FooterPanel.Options.UseForeColor = true;
            this.AreaProductosConformadosGridView.Appearance.GroupButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.AreaProductosConformadosGridView.Appearance.GroupButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.AreaProductosConformadosGridView.Appearance.GroupButton.ForeColor = System.Drawing.Color.Black;
            this.AreaProductosConformadosGridView.Appearance.GroupButton.Options.UseBackColor = true;
            this.AreaProductosConformadosGridView.Appearance.GroupButton.Options.UseBorderColor = true;
            this.AreaProductosConformadosGridView.Appearance.GroupButton.Options.UseForeColor = true;
            this.AreaProductosConformadosGridView.Appearance.GroupFooter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.AreaProductosConformadosGridView.Appearance.GroupFooter.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.AreaProductosConformadosGridView.Appearance.GroupFooter.Font = new System.Drawing.Font("Tahoma", 10F);
            this.AreaProductosConformadosGridView.Appearance.GroupFooter.ForeColor = System.Drawing.Color.Black;
            this.AreaProductosConformadosGridView.Appearance.GroupFooter.Options.UseBackColor = true;
            this.AreaProductosConformadosGridView.Appearance.GroupFooter.Options.UseBorderColor = true;
            this.AreaProductosConformadosGridView.Appearance.GroupFooter.Options.UseFont = true;
            this.AreaProductosConformadosGridView.Appearance.GroupFooter.Options.UseForeColor = true;
            this.AreaProductosConformadosGridView.Appearance.GroupPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.AreaProductosConformadosGridView.Appearance.GroupPanel.BackColor2 = System.Drawing.Color.White;
            this.AreaProductosConformadosGridView.Appearance.GroupPanel.Font = new System.Drawing.Font("Tahoma", 10F);
            this.AreaProductosConformadosGridView.Appearance.GroupPanel.ForeColor = System.Drawing.Color.Black;
            this.AreaProductosConformadosGridView.Appearance.GroupPanel.Options.UseBackColor = true;
            this.AreaProductosConformadosGridView.Appearance.GroupPanel.Options.UseFont = true;
            this.AreaProductosConformadosGridView.Appearance.GroupPanel.Options.UseForeColor = true;
            this.AreaProductosConformadosGridView.Appearance.GroupRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.AreaProductosConformadosGridView.Appearance.GroupRow.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.AreaProductosConformadosGridView.Appearance.GroupRow.Font = new System.Drawing.Font("Tahoma", 10F);
            this.AreaProductosConformadosGridView.Appearance.GroupRow.ForeColor = System.Drawing.Color.Black;
            this.AreaProductosConformadosGridView.Appearance.GroupRow.Options.UseBackColor = true;
            this.AreaProductosConformadosGridView.Appearance.GroupRow.Options.UseBorderColor = true;
            this.AreaProductosConformadosGridView.Appearance.GroupRow.Options.UseFont = true;
            this.AreaProductosConformadosGridView.Appearance.GroupRow.Options.UseForeColor = true;
            this.AreaProductosConformadosGridView.Appearance.HeaderPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(214)))), ((int)(((byte)(115)))));
            this.AreaProductosConformadosGridView.Appearance.HeaderPanel.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(214)))), ((int)(((byte)(115)))));
            this.AreaProductosConformadosGridView.Appearance.HeaderPanel.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold);
            this.AreaProductosConformadosGridView.Appearance.HeaderPanel.ForeColor = System.Drawing.Color.Black;
            this.AreaProductosConformadosGridView.Appearance.HeaderPanel.Options.UseBackColor = true;
            this.AreaProductosConformadosGridView.Appearance.HeaderPanel.Options.UseBorderColor = true;
            this.AreaProductosConformadosGridView.Appearance.HeaderPanel.Options.UseFont = true;
            this.AreaProductosConformadosGridView.Appearance.HeaderPanel.Options.UseForeColor = true;
            this.AreaProductosConformadosGridView.Appearance.HideSelectionRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(176)))), ((int)(((byte)(84)))));
            this.AreaProductosConformadosGridView.Appearance.HideSelectionRow.ForeColor = System.Drawing.Color.White;
            this.AreaProductosConformadosGridView.Appearance.HideSelectionRow.Options.UseBackColor = true;
            this.AreaProductosConformadosGridView.Appearance.HideSelectionRow.Options.UseForeColor = true;
            this.AreaProductosConformadosGridView.Appearance.HorzLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.AreaProductosConformadosGridView.Appearance.HorzLine.Options.UseBackColor = true;
            this.AreaProductosConformadosGridView.Appearance.OddRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(240)))), ((int)(((byte)(163)))));
            this.AreaProductosConformadosGridView.Appearance.OddRow.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(240)))), ((int)(((byte)(163)))));
            this.AreaProductosConformadosGridView.Appearance.OddRow.ForeColor = System.Drawing.Color.Black;
            this.AreaProductosConformadosGridView.Appearance.OddRow.Options.UseBackColor = true;
            this.AreaProductosConformadosGridView.Appearance.OddRow.Options.UseBorderColor = true;
            this.AreaProductosConformadosGridView.Appearance.OddRow.Options.UseForeColor = true;
            this.AreaProductosConformadosGridView.Appearance.Preview.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(255)))), ((int)(((byte)(220)))));
            this.AreaProductosConformadosGridView.Appearance.Preview.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(255)))), ((int)(((byte)(220)))));
            this.AreaProductosConformadosGridView.Appearance.Preview.Font = new System.Drawing.Font("Verdana", 7.5F);
            this.AreaProductosConformadosGridView.Appearance.Preview.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(157)))), ((int)(((byte)(177)))), ((int)(((byte)(90)))));
            this.AreaProductosConformadosGridView.Appearance.Preview.Options.UseBackColor = true;
            this.AreaProductosConformadosGridView.Appearance.Preview.Options.UseBorderColor = true;
            this.AreaProductosConformadosGridView.Appearance.Preview.Options.UseFont = true;
            this.AreaProductosConformadosGridView.Appearance.Preview.Options.UseForeColor = true;
            this.AreaProductosConformadosGridView.Appearance.Row.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(173)))));
            this.AreaProductosConformadosGridView.Appearance.Row.Font = new System.Drawing.Font("Tahoma", 12F);
            this.AreaProductosConformadosGridView.Appearance.Row.ForeColor = System.Drawing.Color.Black;
            this.AreaProductosConformadosGridView.Appearance.Row.Options.UseBackColor = true;
            this.AreaProductosConformadosGridView.Appearance.Row.Options.UseFont = true;
            this.AreaProductosConformadosGridView.Appearance.Row.Options.UseForeColor = true;
            this.AreaProductosConformadosGridView.Appearance.RowSeparator.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.AreaProductosConformadosGridView.Appearance.RowSeparator.BackColor2 = System.Drawing.Color.White;
            this.AreaProductosConformadosGridView.Appearance.RowSeparator.Options.UseBackColor = true;
            this.AreaProductosConformadosGridView.Appearance.SelectedRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(144)))), ((int)(((byte)(167)))), ((int)(((byte)(62)))));
            this.AreaProductosConformadosGridView.Appearance.SelectedRow.Options.UseBackColor = true;
            this.AreaProductosConformadosGridView.Appearance.TopNewRow.BackColor = System.Drawing.Color.White;
            this.AreaProductosConformadosGridView.Appearance.TopNewRow.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Italic);
            this.AreaProductosConformadosGridView.Appearance.TopNewRow.Options.UseBackColor = true;
            this.AreaProductosConformadosGridView.Appearance.TopNewRow.Options.UseFont = true;
            this.AreaProductosConformadosGridView.Appearance.VertLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.AreaProductosConformadosGridView.Appearance.VertLine.Options.UseBackColor = true;
            this.AreaProductosConformadosGridView.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colArea,
            this.colAreaSolicitud,
            this.colProducto,
            this.colDescripcion,
            this.colCajas});
            this.AreaProductosConformadosGridView.GridControl = this.AreaProductosConformadosGridControl;
            this.AreaProductosConformadosGridView.Name = "AreaProductosConformadosGridView";
            this.AreaProductosConformadosGridView.OptionsBehavior.AllowDeleteRows = DevExpress.Utils.DefaultBoolean.False;
            this.AreaProductosConformadosGridView.OptionsCustomization.AllowQuickHideColumns = false;
            this.AreaProductosConformadosGridView.OptionsDetail.EnableMasterViewMode = false;
            this.AreaProductosConformadosGridView.OptionsNavigation.AutoFocusNewRow = true;
            this.AreaProductosConformadosGridView.OptionsNavigation.EnterMoveNextColumn = true;
            this.AreaProductosConformadosGridView.OptionsView.EnableAppearanceEvenRow = true;
            this.AreaProductosConformadosGridView.OptionsView.EnableAppearanceOddRow = true;
            this.AreaProductosConformadosGridView.OptionsView.NewItemRowPosition = DevExpress.XtraGrid.Views.Grid.NewItemRowPosition.Top;
            this.AreaProductosConformadosGridView.OptionsView.RowAutoHeight = true;
            this.AreaProductosConformadosGridView.SortInfo.AddRange(new DevExpress.XtraGrid.Columns.GridColumnSortInfo[] {
            new DevExpress.XtraGrid.Columns.GridColumnSortInfo(this.colProducto, DevExpress.Data.ColumnSortOrder.Ascending)});
            this.AreaProductosConformadosGridView.ShownEditor += new System.EventHandler(this.AreaProductosConformadosGridView_ShownEditor);
            this.AreaProductosConformadosGridView.ValidateRow += new DevExpress.XtraGrid.Views.Base.ValidateRowEventHandler(this.AreaProductosConformadosGridView_ValidateRow);
            this.AreaProductosConformadosGridView.RowUpdated += new DevExpress.XtraGrid.Views.Base.RowObjectEventHandler(this.AreaProductosConformadosGridView_RowUpdated);
            this.AreaProductosConformadosGridView.CustomUnboundColumnData += new DevExpress.XtraGrid.Views.Base.CustomColumnDataEventHandler(this.AreaProductosConformadosGridView_CustomUnboundColumnData);
            // 
            // colArea
            // 
            this.colArea.Caption = "Área";
            this.colArea.ColumnEdit = this.ArearepositoryItemLookUpEdit;
            this.colArea.FieldName = "AreaId";
            this.colArea.Name = "colArea";
            this.colArea.ToolTip = "Área al que le mueve el inventario";
            this.colArea.Visible = true;
            this.colArea.VisibleIndex = 0;
            this.colArea.Width = 170;
            // 
            // ArearepositoryItemLookUpEdit
            // 
            this.ArearepositoryItemLookUpEdit.AppearanceDropDown.Font = new System.Drawing.Font("Tahoma", 12F);
            this.ArearepositoryItemLookUpEdit.AppearanceDropDown.Options.UseFont = true;
            this.ArearepositoryItemLookUpEdit.AppearanceDropDownHeader.Font = new System.Drawing.Font("Tahoma", 12F);
            this.ArearepositoryItemLookUpEdit.AppearanceDropDownHeader.Options.UseFont = true;
            this.ArearepositoryItemLookUpEdit.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup;
            this.ArearepositoryItemLookUpEdit.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.ArearepositoryItemLookUpEdit.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] {
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("NombreArea", "Nombre Area", 73, DevExpress.Utils.FormatType.None, "", true, DevExpress.Utils.HorzAlignment.Near, DevExpress.Data.ColumnSortOrder.Ascending)});
            this.ArearepositoryItemLookUpEdit.DataSource = this.AreaBindingSource;
            this.ArearepositoryItemLookUpEdit.DisplayMember = "NombreArea";
            this.ArearepositoryItemLookUpEdit.Name = "ArearepositoryItemLookUpEdit";
            this.ArearepositoryItemLookUpEdit.NullText = "";
            this.ArearepositoryItemLookUpEdit.ShowHeader = false;
            this.ArearepositoryItemLookUpEdit.ValueMember = "AreaId";
            this.ArearepositoryItemLookUpEdit.EditValueChanged += new System.EventHandler(this.ArearepositoryItemLookUpEdit_EditValueChanged);
            // 
            // AreaBindingSource
            // 
            this.AreaBindingSource.DataSource = typeof(CajaComun.Datos.Area);
            // 
            // colAreaSolicitud
            // 
            this.colAreaSolicitud.Caption = "Área Solicitud";
            this.colAreaSolicitud.ColumnEdit = this.ArearepositoryItemLookUpEdit;
            this.colAreaSolicitud.FieldName = "AreaSolicitudId";
            this.colAreaSolicitud.Name = "colAreaSolicitud";
            this.colAreaSolicitud.ToolTip = "Área al que se le realiza la Solicitud del Producto";
            this.colAreaSolicitud.Visible = true;
            this.colAreaSolicitud.VisibleIndex = 1;
            this.colAreaSolicitud.Width = 155;
            // 
            // colProducto
            // 
            this.colProducto.Caption = "Producto";
            this.colProducto.ColumnEdit = this.ProductorepositoryItemSearchLookUpEdit;
            this.colProducto.FieldName = "ProductoId";
            this.colProducto.MaxWidth = 250;
            this.colProducto.Name = "colProducto";
            this.colProducto.SortMode = DevExpress.XtraGrid.ColumnSortMode.DisplayText;
            this.colProducto.ToolTip = "Producto Compuesto";
            this.colProducto.Visible = true;
            this.colProducto.VisibleIndex = 2;
            this.colProducto.Width = 141;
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
            this.ProductoBindingSource.DataSource = typeof(Producto);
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
            // colDescripcion
            // 
            this.colDescripcion.Caption = "Nombre";
            this.colDescripcion.FieldName = "Producto.Nombre";
            this.colDescripcion.Name = "colDescripcion";
            this.colDescripcion.OptionsColumn.AllowEdit = false;
            this.colDescripcion.OptionsColumn.TabStop = false;
            this.colDescripcion.Visible = true;
            this.colDescripcion.VisibleIndex = 3;
            this.colDescripcion.Width = 251;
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
            this.colCajas.VisibleIndex = 4;
            this.colCajas.Width = 105;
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
            // radPanel4
            // 
            this.radPanel4.Controls.Add(this.ImprimirExcelButton);
            this.radPanel4.Dock = System.Windows.Forms.DockStyle.Top;
            this.radPanel4.Location = new System.Drawing.Point(0, 0);
            this.radPanel4.Name = "radPanel4";
            this.radPanel4.Size = new System.Drawing.Size(1020, 44);
            this.radPanel4.TabIndex = 7;
            // 
            // ImprimirExcelButton
            // 
            this.ImprimirExcelButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.ImprimirExcelButton.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ImprimirExcelButton.Image = global::Caja.Properties.Resources.print_24x24;
            this.ImprimirExcelButton.Location = new System.Drawing.Point(929, 3);
            this.ImprimirExcelButton.Name = "ImprimirExcelButton";
            this.ImprimirExcelButton.Size = new System.Drawing.Size(88, 37);
            this.ImprimirExcelButton.TabIndex = 22;
            this.ImprimirExcelButton.Tag = "CategoriaProductogridControl";
            this.ImprimirExcelButton.Text = "Imprimir";
            this.ImprimirExcelButton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.ImprimirExcelButton.Click += new System.EventHandler(this.ImprimirExcelButton_Click);
            // 
            // AreaProductosConformados
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1020, 477);
            this.Controls.Add(this.radPanel4);
            this.Controls.Add(this.AreaProductosConformadosGridControl);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "AreaProductosConformados";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Productos Conformados por Áreas";
            this.Load += new System.EventHandler(this.AreaProductosConformados_Load);
            ((System.ComponentModel.ISupportInitialize)(this.AreaProductosConformadosBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.AreaProductosConformadosGridControl)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.AreaProductosConformadosGridView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ArearepositoryItemLookUpEdit)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.AreaBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ProductorepositoryItemSearchLookUpEdit)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ProductoBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ProductosRepositoryItemSearchLookUpEditView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.CajasRepositoryItemCheckedComboBoxEdit)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cajaBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radPanel4)).EndInit();
            this.radPanel4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.ImprimirExcelButton)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.BindingSource AreaProductosConformadosBindingSource;
        private CajaGridControl AreaProductosConformadosGridControl;
        private DevExpress.XtraGrid.Views.Grid.GridView AreaProductosConformadosGridView;
        private DevExpress.XtraGrid.Columns.GridColumn colArea;
        private DevExpress.XtraGrid.Columns.GridColumn colProducto;
        private System.Windows.Forms.BindingSource AreaBindingSource;
        private System.Windows.Forms.BindingSource ProductoBindingSource;
        private DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit ArearepositoryItemLookUpEdit;
        private RepositoryItemDLSearchLookUpEdit ProductorepositoryItemSearchLookUpEdit;
        private DevExpress.XtraGrid.Views.Grid.GridView ProductosRepositoryItemSearchLookUpEditView;
        private DevExpress.XtraGrid.Columns.GridColumn colCodigo1;
        private DevExpress.XtraGrid.Columns.GridColumn colNombre2;
        private DevExpress.XtraGrid.Columns.GridColumn colPrecioCosto1;
        private DevExpress.XtraGrid.Columns.GridColumn colDescripcion;
        private Telerik.WinControls.UI.RadPanel radPanel4;
        private Telerik.WinControls.UI.RadButton ImprimirExcelButton;
        private DevExpress.XtraGrid.Columns.GridColumn colCajas;
        private DevExpress.XtraEditors.Repository.RepositoryItemCheckedComboBoxEdit CajasRepositoryItemCheckedComboBoxEdit;
        private System.Windows.Forms.BindingSource cajaBindingSource;
        private DevExpress.XtraGrid.Columns.GridColumn colAreaSolicitud;
    }
}