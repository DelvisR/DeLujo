using Caja.Controles;
using CajaComun.Datos;

namespace Caja.Interfaces
{
    partial class Productos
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
            DevExpress.XtraGrid.GridLevelNode gridLevelNode2 = new DevExpress.XtraGrid.GridLevelNode();
            DevExpress.XtraEditors.Controls.EditorButtonImageOptions editorButtonImageOptions1 = new DevExpress.XtraEditors.Controls.EditorButtonImageOptions();
            DevExpress.Utils.SerializableAppearanceObject serializableAppearanceObject1 = new DevExpress.Utils.SerializableAppearanceObject();
            DevExpress.XtraEditors.Controls.EditorButtonImageOptions editorButtonImageOptions2 = new DevExpress.XtraEditors.Controls.EditorButtonImageOptions();
            DevExpress.Utils.SerializableAppearanceObject serializableAppearanceObject2 = new DevExpress.Utils.SerializableAppearanceObject();
            this.ProductogridView = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colCategoriaId = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colCodigo = new DevExpress.XtraGrid.Columns.GridColumn();
            this.CodigoRepositoryItemTextEdit = new DevExpress.XtraEditors.Repository.RepositoryItemTextEdit();
            this.colCodigoEAN = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colNombreProducto = new DevExpress.XtraGrid.Columns.GridColumn();
            this.Len50repositoryItemTextEdit = new DevExpress.XtraEditors.Repository.RepositoryItemTextEdit();
            this.colAbreviatura = new DevExpress.XtraGrid.Columns.GridColumn();
            this.Len25repositoryItemTextEdit = new DevExpress.XtraEditors.Repository.RepositoryItemTextEdit();
            this.colUnidadMedidaId = new DevExpress.XtraGrid.Columns.GridColumn();
            this.UMrepositoryItemLookUpEdit = new DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit();
            this.unidadMedidaBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.colPrecioCosto = new DevExpress.XtraGrid.Columns.GridColumn();
            this.CostoRrepositoryItemCalcEdit = new DevExpress.XtraEditors.Repository.RepositoryItemCalcEdit();
            this.colPrecioVenta = new DevExpress.XtraGrid.Columns.GridColumn();
            this.PrecioVentaRepositoryItemCalcEdit = new DevExpress.XtraEditors.Repository.RepositoryItemCalcEdit();
            this.colTopado = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repositoryItemCheckEdit1 = new DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit();
            this.colNoInventariado = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colParaLaVenta = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colMuestraTeclaCaliente = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colCostoxPeso = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colImagenProducto = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repositoryItemImageEdit1 = new DevExpress.XtraEditors.Repository.RepositoryItemImageEdit();
            this.gridColumnDescripcion = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repositoryItemMemoExEdit1 = new DevExpress.XtraEditors.Repository.RepositoryItemMemoExEdit();
            this.colEstadoRegistro1 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.EstadorepositoryItemLookUpEdit = new DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit();
            this.EnumeradoEstadobindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.CategoriaProductogridControl = new Caja.Controles.CajaGridControl();
            this.categoriaBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.CategoriagridView = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colCategoriaCategoriaId = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colNombre = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colDescripcion = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colImagen = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repositoryItemPictureEdit2 = new DevExpress.XtraEditors.Repository.RepositoryItemPictureEdit();
            this.colOrdenMenu = new DevExpress.XtraGrid.Columns.GridColumn();
            this.OrdenrepositoryItemSpinEdit = new DevExpress.XtraEditors.Repository.RepositoryItemSpinEdit();
            this.colEstadoRegistro = new DevExpress.XtraGrid.Columns.GridColumn();
            this.ArearepositoryItemLookUpEdit = new DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit();
            this.areaBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.ProductorepositoryItemSearchLookUpEdit = new Caja.Controles.RepositoryItemDLSearchLookUpEdit();
            this.productoBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.repositoryItemSearchLookUpEdit1View = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colCodigo1 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colNombre2 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colUM = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colPrecioCosto1 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.CantidadRepositoryItemCalcEdit = new DevExpress.XtraEditors.Repository.RepositoryItemCalcEdit();
            this.ComponentesgridView = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colProductoId = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colComponenteId1 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colNombreComponente = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colCosto = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colUnidadMedidaId2 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colCantidad2 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colImporte = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colEstado = new DevExpress.XtraGrid.Columns.GridColumn();
            this.gridView1 = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.ImprimirExcelButton = new Telerik.WinControls.UI.RadButton();
            this.FiltroSC = new DevExpress.XtraEditors.SearchControl();
            this.panelControl1 = new DevExpress.XtraEditors.PanelControl();
            ((System.ComponentModel.ISupportInitialize)(this.ProductogridView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.CodigoRepositoryItemTextEdit)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Len50repositoryItemTextEdit)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Len25repositoryItemTextEdit)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.UMrepositoryItemLookUpEdit)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.unidadMedidaBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.CostoRrepositoryItemCalcEdit)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PrecioVentaRepositoryItemCalcEdit)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemCheckEdit1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemImageEdit1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemMemoExEdit1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.EstadorepositoryItemLookUpEdit)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.EnumeradoEstadobindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.CategoriaProductogridControl)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.categoriaBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.CategoriagridView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemPictureEdit2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.OrdenrepositoryItemSpinEdit)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ArearepositoryItemLookUpEdit)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.areaBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ProductorepositoryItemSearchLookUpEdit)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.productoBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemSearchLookUpEdit1View)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.CantidadRepositoryItemCalcEdit)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ComponentesgridView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ImprimirExcelButton)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.FiltroSC.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl1)).BeginInit();
            this.panelControl1.SuspendLayout();
            this.SuspendLayout();
            // 
            // ProductogridView
            // 
            this.ProductogridView.Appearance.ColumnFilterButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(221)))), ((int)(((byte)(236)))), ((int)(((byte)(254)))));
            this.ProductogridView.Appearance.ColumnFilterButton.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(132)))), ((int)(((byte)(171)))), ((int)(((byte)(228)))));
            this.ProductogridView.Appearance.ColumnFilterButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(221)))), ((int)(((byte)(236)))), ((int)(((byte)(254)))));
            this.ProductogridView.Appearance.ColumnFilterButton.Font = new System.Drawing.Font("Tahoma", 10F);
            this.ProductogridView.Appearance.ColumnFilterButton.ForeColor = System.Drawing.Color.Black;
            this.ProductogridView.Appearance.ColumnFilterButton.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.ProductogridView.Appearance.ColumnFilterButton.Options.UseBackColor = true;
            this.ProductogridView.Appearance.ColumnFilterButton.Options.UseBorderColor = true;
            this.ProductogridView.Appearance.ColumnFilterButton.Options.UseFont = true;
            this.ProductogridView.Appearance.ColumnFilterButton.Options.UseForeColor = true;
            this.ProductogridView.Appearance.ColumnFilterButtonActive.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(251)))), ((int)(((byte)(255)))));
            this.ProductogridView.Appearance.ColumnFilterButtonActive.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(154)))), ((int)(((byte)(190)))), ((int)(((byte)(243)))));
            this.ProductogridView.Appearance.ColumnFilterButtonActive.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(251)))), ((int)(((byte)(255)))));
            this.ProductogridView.Appearance.ColumnFilterButtonActive.ForeColor = System.Drawing.Color.Black;
            this.ProductogridView.Appearance.ColumnFilterButtonActive.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.ProductogridView.Appearance.ColumnFilterButtonActive.Options.UseBackColor = true;
            this.ProductogridView.Appearance.ColumnFilterButtonActive.Options.UseBorderColor = true;
            this.ProductogridView.Appearance.ColumnFilterButtonActive.Options.UseForeColor = true;
            this.ProductogridView.Appearance.Empty.BackColor = System.Drawing.Color.White;
            this.ProductogridView.Appearance.Empty.Options.UseBackColor = true;
            this.ProductogridView.Appearance.EvenRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(242)))), ((int)(((byte)(254)))));
            this.ProductogridView.Appearance.EvenRow.ForeColor = System.Drawing.Color.Black;
            this.ProductogridView.Appearance.EvenRow.Options.UseBackColor = true;
            this.ProductogridView.Appearance.EvenRow.Options.UseForeColor = true;
            this.ProductogridView.Appearance.FilterCloseButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(221)))), ((int)(((byte)(236)))), ((int)(((byte)(254)))));
            this.ProductogridView.Appearance.FilterCloseButton.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(132)))), ((int)(((byte)(171)))), ((int)(((byte)(228)))));
            this.ProductogridView.Appearance.FilterCloseButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(221)))), ((int)(((byte)(236)))), ((int)(((byte)(254)))));
            this.ProductogridView.Appearance.FilterCloseButton.ForeColor = System.Drawing.Color.Black;
            this.ProductogridView.Appearance.FilterCloseButton.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.ProductogridView.Appearance.FilterCloseButton.Options.UseBackColor = true;
            this.ProductogridView.Appearance.FilterCloseButton.Options.UseBorderColor = true;
            this.ProductogridView.Appearance.FilterCloseButton.Options.UseForeColor = true;
            this.ProductogridView.Appearance.FilterPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(109)))), ((int)(((byte)(185)))));
            this.ProductogridView.Appearance.FilterPanel.Font = new System.Drawing.Font("Tahoma", 10F);
            this.ProductogridView.Appearance.FilterPanel.ForeColor = System.Drawing.Color.White;
            this.ProductogridView.Appearance.FilterPanel.Options.UseBackColor = true;
            this.ProductogridView.Appearance.FilterPanel.Options.UseFont = true;
            this.ProductogridView.Appearance.FilterPanel.Options.UseForeColor = true;
            this.ProductogridView.Appearance.FixedLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(59)))), ((int)(((byte)(97)))), ((int)(((byte)(156)))));
            this.ProductogridView.Appearance.FixedLine.Options.UseBackColor = true;
            this.ProductogridView.Appearance.FocusedCell.BackColor = System.Drawing.Color.White;
            this.ProductogridView.Appearance.FocusedCell.ForeColor = System.Drawing.Color.Black;
            this.ProductogridView.Appearance.FocusedCell.Options.UseBackColor = true;
            this.ProductogridView.Appearance.FocusedCell.Options.UseForeColor = true;
            this.ProductogridView.Appearance.FocusedRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(49)))), ((int)(((byte)(106)))), ((int)(((byte)(197)))));
            this.ProductogridView.Appearance.FocusedRow.Font = new System.Drawing.Font("Tahoma", 12F);
            this.ProductogridView.Appearance.FocusedRow.ForeColor = System.Drawing.Color.White;
            this.ProductogridView.Appearance.FocusedRow.Options.UseBackColor = true;
            this.ProductogridView.Appearance.FocusedRow.Options.UseFont = true;
            this.ProductogridView.Appearance.FocusedRow.Options.UseForeColor = true;
            this.ProductogridView.Appearance.FooterPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(221)))), ((int)(((byte)(236)))), ((int)(((byte)(254)))));
            this.ProductogridView.Appearance.FooterPanel.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(132)))), ((int)(((byte)(171)))), ((int)(((byte)(228)))));
            this.ProductogridView.Appearance.FooterPanel.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(221)))), ((int)(((byte)(236)))), ((int)(((byte)(254)))));
            this.ProductogridView.Appearance.FooterPanel.Font = new System.Drawing.Font("Tahoma", 12F);
            this.ProductogridView.Appearance.FooterPanel.ForeColor = System.Drawing.Color.Black;
            this.ProductogridView.Appearance.FooterPanel.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.ProductogridView.Appearance.FooterPanel.Options.UseBackColor = true;
            this.ProductogridView.Appearance.FooterPanel.Options.UseBorderColor = true;
            this.ProductogridView.Appearance.FooterPanel.Options.UseFont = true;
            this.ProductogridView.Appearance.FooterPanel.Options.UseForeColor = true;
            this.ProductogridView.Appearance.GroupButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(193)))), ((int)(((byte)(216)))), ((int)(((byte)(247)))));
            this.ProductogridView.Appearance.GroupButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(193)))), ((int)(((byte)(216)))), ((int)(((byte)(247)))));
            this.ProductogridView.Appearance.GroupButton.ForeColor = System.Drawing.Color.Black;
            this.ProductogridView.Appearance.GroupButton.Options.UseBackColor = true;
            this.ProductogridView.Appearance.GroupButton.Options.UseBorderColor = true;
            this.ProductogridView.Appearance.GroupButton.Options.UseForeColor = true;
            this.ProductogridView.Appearance.GroupFooter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(193)))), ((int)(((byte)(216)))), ((int)(((byte)(247)))));
            this.ProductogridView.Appearance.GroupFooter.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(193)))), ((int)(((byte)(216)))), ((int)(((byte)(247)))));
            this.ProductogridView.Appearance.GroupFooter.Font = new System.Drawing.Font("Tahoma", 12F);
            this.ProductogridView.Appearance.GroupFooter.ForeColor = System.Drawing.Color.Black;
            this.ProductogridView.Appearance.GroupFooter.Options.UseBackColor = true;
            this.ProductogridView.Appearance.GroupFooter.Options.UseBorderColor = true;
            this.ProductogridView.Appearance.GroupFooter.Options.UseFont = true;
            this.ProductogridView.Appearance.GroupFooter.Options.UseForeColor = true;
            this.ProductogridView.Appearance.GroupPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(109)))), ((int)(((byte)(185)))));
            this.ProductogridView.Appearance.GroupPanel.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Italic);
            this.ProductogridView.Appearance.GroupPanel.ForeColor = System.Drawing.Color.Black;
            this.ProductogridView.Appearance.GroupPanel.Options.UseBackColor = true;
            this.ProductogridView.Appearance.GroupPanel.Options.UseFont = true;
            this.ProductogridView.Appearance.GroupPanel.Options.UseForeColor = true;
            this.ProductogridView.Appearance.GroupRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(193)))), ((int)(((byte)(216)))), ((int)(((byte)(247)))));
            this.ProductogridView.Appearance.GroupRow.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(193)))), ((int)(((byte)(216)))), ((int)(((byte)(247)))));
            this.ProductogridView.Appearance.GroupRow.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold);
            this.ProductogridView.Appearance.GroupRow.ForeColor = System.Drawing.Color.Black;
            this.ProductogridView.Appearance.GroupRow.Options.UseBackColor = true;
            this.ProductogridView.Appearance.GroupRow.Options.UseBorderColor = true;
            this.ProductogridView.Appearance.GroupRow.Options.UseFont = true;
            this.ProductogridView.Appearance.GroupRow.Options.UseForeColor = true;
            this.ProductogridView.Appearance.HeaderPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(221)))), ((int)(((byte)(236)))), ((int)(((byte)(254)))));
            this.ProductogridView.Appearance.HeaderPanel.BackColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(132)))), ((int)(((byte)(171)))), ((int)(((byte)(228)))));
            this.ProductogridView.Appearance.HeaderPanel.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(221)))), ((int)(((byte)(236)))), ((int)(((byte)(254)))));
            this.ProductogridView.Appearance.HeaderPanel.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold);
            this.ProductogridView.Appearance.HeaderPanel.ForeColor = System.Drawing.Color.Black;
            this.ProductogridView.Appearance.HeaderPanel.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.ProductogridView.Appearance.HeaderPanel.Options.UseBackColor = true;
            this.ProductogridView.Appearance.HeaderPanel.Options.UseBorderColor = true;
            this.ProductogridView.Appearance.HeaderPanel.Options.UseFont = true;
            this.ProductogridView.Appearance.HeaderPanel.Options.UseForeColor = true;
            this.ProductogridView.Appearance.HideSelectionRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(106)))), ((int)(((byte)(153)))), ((int)(((byte)(228)))));
            this.ProductogridView.Appearance.HideSelectionRow.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(224)))), ((int)(((byte)(251)))));
            this.ProductogridView.Appearance.HideSelectionRow.Options.UseBackColor = true;
            this.ProductogridView.Appearance.HideSelectionRow.Options.UseForeColor = true;
            this.ProductogridView.Appearance.HorzLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(99)))), ((int)(((byte)(127)))), ((int)(((byte)(196)))));
            this.ProductogridView.Appearance.HorzLine.Options.UseBackColor = true;
            this.ProductogridView.Appearance.OddRow.BackColor = System.Drawing.Color.White;
            this.ProductogridView.Appearance.OddRow.ForeColor = System.Drawing.Color.Black;
            this.ProductogridView.Appearance.OddRow.Options.UseBackColor = true;
            this.ProductogridView.Appearance.OddRow.Options.UseForeColor = true;
            this.ProductogridView.Appearance.Preview.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(252)))), ((int)(((byte)(255)))));
            this.ProductogridView.Appearance.Preview.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(88)))), ((int)(((byte)(129)))), ((int)(((byte)(185)))));
            this.ProductogridView.Appearance.Preview.Options.UseBackColor = true;
            this.ProductogridView.Appearance.Preview.Options.UseForeColor = true;
            this.ProductogridView.Appearance.Row.BackColor = System.Drawing.Color.White;
            this.ProductogridView.Appearance.Row.Font = new System.Drawing.Font("Tahoma", 12F);
            this.ProductogridView.Appearance.Row.ForeColor = System.Drawing.Color.Black;
            this.ProductogridView.Appearance.Row.Options.UseBackColor = true;
            this.ProductogridView.Appearance.Row.Options.UseFont = true;
            this.ProductogridView.Appearance.Row.Options.UseForeColor = true;
            this.ProductogridView.Appearance.RowSeparator.BackColor = System.Drawing.Color.White;
            this.ProductogridView.Appearance.RowSeparator.Options.UseBackColor = true;
            this.ProductogridView.Appearance.SelectedRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(69)))), ((int)(((byte)(126)))), ((int)(((byte)(217)))));
            this.ProductogridView.Appearance.SelectedRow.ForeColor = System.Drawing.Color.White;
            this.ProductogridView.Appearance.SelectedRow.Options.UseBackColor = true;
            this.ProductogridView.Appearance.SelectedRow.Options.UseForeColor = true;
            this.ProductogridView.Appearance.TopNewRow.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Italic);
            this.ProductogridView.Appearance.TopNewRow.Options.UseFont = true;
            this.ProductogridView.Appearance.VertLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(99)))), ((int)(((byte)(127)))), ((int)(((byte)(196)))));
            this.ProductogridView.Appearance.VertLine.Options.UseBackColor = true;
            this.ProductogridView.ColumnPanelRowHeight = 77;
            this.ProductogridView.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colCategoriaId,
            this.colCodigo,
            this.colCodigoEAN,
            this.colNombreProducto,
            this.colAbreviatura,
            this.colUnidadMedidaId,
            this.colPrecioCosto,
            this.colPrecioVenta,
            this.colTopado,
            this.colNoInventariado,
            this.colParaLaVenta,
            this.colMuestraTeclaCaliente,
            this.colCostoxPeso,
            this.colImagenProducto,
            this.gridColumnDescripcion,
            this.colEstadoRegistro1});
            this.ProductogridView.DetailHeight = 539;
            this.ProductogridView.GridControl = this.CategoriaProductogridControl;
            this.ProductogridView.Name = "ProductogridView";
            this.ProductogridView.OptionsCustomization.AllowQuickHideColumns = false;
            this.ProductogridView.OptionsDetail.AllowExpandEmptyDetails = true;
            this.ProductogridView.OptionsDetail.AllowOnlyOneMasterRowExpanded = true;
            this.ProductogridView.OptionsDetail.EnableDetailToolTip = true;
            this.ProductogridView.OptionsDetail.ShowDetailTabs = false;
            this.ProductogridView.OptionsNavigation.AutoFocusNewRow = true;
            this.ProductogridView.OptionsNavigation.EnterMoveNextColumn = true;
            this.ProductogridView.OptionsPrint.ExpandAllDetails = true;
            this.ProductogridView.OptionsPrint.PrintDetails = true;
            this.ProductogridView.OptionsView.EnableAppearanceEvenRow = true;
            this.ProductogridView.OptionsView.EnableAppearanceOddRow = true;
            this.ProductogridView.OptionsView.NewItemRowPosition = DevExpress.XtraGrid.Views.Grid.NewItemRowPosition.Top;
            this.ProductogridView.OptionsView.RowAutoHeight = true;
            this.ProductogridView.OptionsView.ShowFilterPanelMode = DevExpress.XtraGrid.Views.Base.ShowFilterPanelMode.Never;
            this.ProductogridView.MasterRowExpanded += new DevExpress.XtraGrid.Views.Grid.CustomMasterRowEventHandler(this.ProductogridView_MasterRowExpanded);
            this.ProductogridView.ShowingEditor += new System.ComponentModel.CancelEventHandler(this.ProductogridView_ShowingEditor);
            this.ProductogridView.InitNewRow += new DevExpress.XtraGrid.Views.Grid.InitNewRowEventHandler(this.gridView_InitNewRow);
            this.ProductogridView.CellValueChanged += new DevExpress.XtraGrid.Views.Base.CellValueChangedEventHandler(this.ProductogridView_CellValueChanged);
            this.ProductogridView.ValidateRow += new DevExpress.XtraGrid.Views.Base.ValidateRowEventHandler(this.ProductogridView_ValidateRow);
            this.ProductogridView.MouseDown += new System.Windows.Forms.MouseEventHandler(this.gridView_MouseDown);
            this.ProductogridView.MouseMove += new System.Windows.Forms.MouseEventHandler(this.gridView_MouseMove);
            this.ProductogridView.ValidatingEditor += new DevExpress.XtraEditors.Controls.BaseContainerValidateEditorEventHandler(this.ProductogridView_ValidatingEditor);
            // 
            // colCategoriaId
            // 
            this.colCategoriaId.FieldName = "CategoriaId";
            this.colCategoriaId.MinWidth = 34;
            this.colCategoriaId.Name = "colCategoriaId";
            this.colCategoriaId.Width = 125;
            // 
            // colCodigo
            // 
            this.colCodigo.Caption = "Código";
            this.colCodigo.ColumnEdit = this.CodigoRepositoryItemTextEdit;
            this.colCodigo.FieldName = "Codigo";
            this.colCodigo.Fixed = DevExpress.XtraGrid.Columns.FixedStyle.Left;
            this.colCodigo.MinWidth = 34;
            this.colCodigo.Name = "colCodigo";
            this.colCodigo.OptionsColumn.AllowGroup = DevExpress.Utils.DefaultBoolean.False;
            this.colCodigo.OptionsColumn.ReadOnly = true;
            this.colCodigo.ToolTip = "Código interno del producto";
            this.colCodigo.Visible = true;
            this.colCodigo.VisibleIndex = 0;
            // 
            // CodigoRepositoryItemTextEdit
            // 
            this.CodigoRepositoryItemTextEdit.Mask.EditMask = "\\d+";
            this.CodigoRepositoryItemTextEdit.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.RegEx;
            this.CodigoRepositoryItemTextEdit.MaskSettings.Set("MaskManagerType", typeof(DevExpress.Data.Mask.RegExpMaskManager));
            this.CodigoRepositoryItemTextEdit.MaskSettings.Set("allowBlankInput", true);
            this.CodigoRepositoryItemTextEdit.MaskSettings.Set("mask", "\\d+");
            this.CodigoRepositoryItemTextEdit.MaxLength = 25;
            this.CodigoRepositoryItemTextEdit.Name = "CodigoRepositoryItemTextEdit";
            // 
            // colCodigoEAN
            // 
            this.colCodigoEAN.Caption = "EAN";
            this.colCodigoEAN.ColumnEdit = this.CodigoRepositoryItemTextEdit;
            this.colCodigoEAN.FieldName = "CodigoEAN";
            this.colCodigoEAN.MinWidth = 25;
            this.colCodigoEAN.Name = "CodigoEAN";
            this.colCodigoEAN.OptionsColumn.AllowGroup = DevExpress.Utils.DefaultBoolean.False;
            this.colCodigoEAN.ToolTip = "Código EAN del producto";
            this.colCodigoEAN.Visible = true;
            this.colCodigoEAN.VisibleIndex = 1;
            this.colCodigoEAN.Width = 94;
            // 
            // colNombreProducto
            // 
            this.colNombreProducto.ColumnEdit = this.Len50repositoryItemTextEdit;
            this.colNombreProducto.FieldName = "Nombre";
            this.colNombreProducto.MinWidth = 34;
            this.colNombreProducto.Name = "colNombreProducto";
            this.colNombreProducto.OptionsColumn.AllowGroup = DevExpress.Utils.DefaultBoolean.False;
            this.colNombreProducto.ToolTip = "Nombre identificativo del producto";
            this.colNombreProducto.Visible = true;
            this.colNombreProducto.VisibleIndex = 2;
            this.colNombreProducto.Width = 68;
            // 
            // Len50repositoryItemTextEdit
            // 
            this.Len50repositoryItemTextEdit.MaxLength = 50;
            this.Len50repositoryItemTextEdit.Name = "Len50repositoryItemTextEdit";
            // 
            // colAbreviatura
            // 
            this.colAbreviatura.ColumnEdit = this.Len25repositoryItemTextEdit;
            this.colAbreviatura.FieldName = "Abreviatura";
            this.colAbreviatura.MinWidth = 34;
            this.colAbreviatura.Name = "colAbreviatura";
            this.colAbreviatura.OptionsColumn.AllowGroup = DevExpress.Utils.DefaultBoolean.False;
            this.colAbreviatura.ToolTip = "Nombre corto del producto para mostrar en las impresiones de los vales";
            this.colAbreviatura.Visible = true;
            this.colAbreviatura.VisibleIndex = 3;
            this.colAbreviatura.Width = 68;
            // 
            // Len25repositoryItemTextEdit
            // 
            this.Len25repositoryItemTextEdit.AutoHeight = false;
            this.Len25repositoryItemTextEdit.MaxLength = 25;
            this.Len25repositoryItemTextEdit.Name = "Len25repositoryItemTextEdit";
            // 
            // colUnidadMedidaId
            // 
            this.colUnidadMedidaId.AppearanceCell.Options.UseTextOptions = true;
            this.colUnidadMedidaId.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colUnidadMedidaId.AppearanceHeader.Options.UseTextOptions = true;
            this.colUnidadMedidaId.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colUnidadMedidaId.Caption = "U/M";
            this.colUnidadMedidaId.ColumnEdit = this.UMrepositoryItemLookUpEdit;
            this.colUnidadMedidaId.FieldName = "UnidadMedidaId";
            this.colUnidadMedidaId.MinWidth = 34;
            this.colUnidadMedidaId.Name = "colUnidadMedidaId";
            this.colUnidadMedidaId.ToolTip = "Unidad de Medida del producto";
            this.colUnidadMedidaId.Visible = true;
            this.colUnidadMedidaId.VisibleIndex = 4;
            this.colUnidadMedidaId.Width = 68;
            // 
            // UMrepositoryItemLookUpEdit
            // 
            this.UMrepositoryItemLookUpEdit.AppearanceDropDown.Font = new System.Drawing.Font("Tahoma", 11F);
            this.UMrepositoryItemLookUpEdit.AppearanceDropDown.Options.UseFont = true;
            this.UMrepositoryItemLookUpEdit.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup;
            this.UMrepositoryItemLookUpEdit.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.UMrepositoryItemLookUpEdit.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] {
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Nombre", "Nombre", 79, DevExpress.Utils.FormatType.None, "", true, DevExpress.Utils.HorzAlignment.Near, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default),
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Abreviatura", "Abreviatura", 111, DevExpress.Utils.FormatType.None, "", true, DevExpress.Utils.HorzAlignment.Near, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default)});
            this.UMrepositoryItemLookUpEdit.DataSource = this.unidadMedidaBindingSource;
            this.UMrepositoryItemLookUpEdit.DisplayMember = "Abreviatura";
            this.UMrepositoryItemLookUpEdit.Name = "UMrepositoryItemLookUpEdit";
            this.UMrepositoryItemLookUpEdit.NullText = "";
            this.UMrepositoryItemLookUpEdit.ValueMember = "UnidadMedidaId";
            this.UMrepositoryItemLookUpEdit.EditValueChanged += new System.EventHandler(this.UMrepositoryItemLookUpEdit_EditValueChanged);
            // 
            // unidadMedidaBindingSource
            // 
            this.unidadMedidaBindingSource.DataSource = typeof(CajaComun.Datos.UnidadMedida);
            // 
            // colPrecioCosto
            // 
            this.colPrecioCosto.AppearanceHeader.Options.UseTextOptions = true;
            this.colPrecioCosto.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colPrecioCosto.Caption = "Costo";
            this.colPrecioCosto.ColumnEdit = this.CostoRrepositoryItemCalcEdit;
            this.colPrecioCosto.DisplayFormat.FormatString = "0.00000";
            this.colPrecioCosto.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colPrecioCosto.FieldName = "PrecioCosto";
            this.colPrecioCosto.MinWidth = 34;
            this.colPrecioCosto.Name = "colPrecioCosto";
            this.colPrecioCosto.ToolTip = "Precio de Costo";
            this.colPrecioCosto.Visible = true;
            this.colPrecioCosto.VisibleIndex = 5;
            this.colPrecioCosto.Width = 68;
            // 
            // CostoRrepositoryItemCalcEdit
            // 
            this.CostoRrepositoryItemCalcEdit.AllowNullInput = DevExpress.Utils.DefaultBoolean.False;
            this.CostoRrepositoryItemCalcEdit.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.CostoRrepositoryItemCalcEdit.Mask.BeepOnError = true;
            this.CostoRrepositoryItemCalcEdit.Mask.EditMask = "\\d{0,8}(\\.\\d{1,5})?";
            this.CostoRrepositoryItemCalcEdit.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.RegEx;
            this.CostoRrepositoryItemCalcEdit.Mask.ShowPlaceHolders = false;
            this.CostoRrepositoryItemCalcEdit.MaskSettings.Set("MaskManagerType", typeof(DevExpress.Data.Mask.RegExpMaskManager));
            this.CostoRrepositoryItemCalcEdit.MaskSettings.Set("allowBlankInput", true);
            this.CostoRrepositoryItemCalcEdit.MaskSettings.Set("mask", "\\d{0,8}(\\.\\d{1,5})?");
            this.CostoRrepositoryItemCalcEdit.MaskSettings.Set("showPlaceholders", false);
            this.CostoRrepositoryItemCalcEdit.Name = "CostoRrepositoryItemCalcEdit";
            this.CostoRrepositoryItemCalcEdit.Precision = 5;
            this.CostoRrepositoryItemCalcEdit.ShowCloseButton = true;
            // 
            // colPrecioVenta
            // 
            this.colPrecioVenta.AppearanceHeader.Options.UseTextOptions = true;
            this.colPrecioVenta.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colPrecioVenta.AppearanceHeader.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.colPrecioVenta.Caption = "Precio Venta";
            this.colPrecioVenta.ColumnEdit = this.PrecioVentaRepositoryItemCalcEdit;
            this.colPrecioVenta.DisplayFormat.FormatString = "0.00";
            this.colPrecioVenta.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colPrecioVenta.FieldName = "PrecioVenta";
            this.colPrecioVenta.MinWidth = 34;
            this.colPrecioVenta.Name = "colPrecioVenta";
            this.colPrecioVenta.ToolTip = "Precio de Venta";
            this.colPrecioVenta.Visible = true;
            this.colPrecioVenta.VisibleIndex = 6;
            this.colPrecioVenta.Width = 62;
            // 
            // PrecioVentaRepositoryItemCalcEdit
            // 
            this.PrecioVentaRepositoryItemCalcEdit.AllowNullInput = DevExpress.Utils.DefaultBoolean.False;
            this.PrecioVentaRepositoryItemCalcEdit.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.PrecioVentaRepositoryItemCalcEdit.Mask.BeepOnError = true;
            this.PrecioVentaRepositoryItemCalcEdit.Mask.EditMask = "\\d{0,8}(\\.[0-9][0,5]?)?";
            this.PrecioVentaRepositoryItemCalcEdit.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.RegEx;
            this.PrecioVentaRepositoryItemCalcEdit.Mask.ShowPlaceHolders = false;
            this.PrecioVentaRepositoryItemCalcEdit.MaskSettings.Set("MaskManagerType", typeof(DevExpress.Data.Mask.RegExpMaskManager));
            this.PrecioVentaRepositoryItemCalcEdit.MaskSettings.Set("allowBlankInput", true);
            this.PrecioVentaRepositoryItemCalcEdit.MaskSettings.Set("mask", "\\d{0,8}(\\.[0-9][0,5]?)?");
            this.PrecioVentaRepositoryItemCalcEdit.MaskSettings.Set("showPlaceholders", false);
            this.PrecioVentaRepositoryItemCalcEdit.Name = "PrecioVentaRepositoryItemCalcEdit";
            this.PrecioVentaRepositoryItemCalcEdit.Precision = 2;
            this.PrecioVentaRepositoryItemCalcEdit.ShowCloseButton = true;
            // 
            // colTopado
            // 
            this.colTopado.AppearanceCell.Options.UseTextOptions = true;
            this.colTopado.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colTopado.AppearanceHeader.Options.UseTextOptions = true;
            this.colTopado.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colTopado.Caption = "Topado";
            this.colTopado.ColumnEdit = this.repositoryItemCheckEdit1;
            this.colTopado.FieldName = "Topado";
            this.colTopado.MinWidth = 31;
            this.colTopado.Name = "colTopado";
            this.colTopado.OptionsColumn.FixedWidth = true;
            this.colTopado.ToolTip = "Si el Precio es Tope (Está topado)";
            this.colTopado.Visible = true;
            this.colTopado.VisibleIndex = 7;
            this.colTopado.Width = 96;
            // 
            // repositoryItemCheckEdit1
            // 
            this.repositoryItemCheckEdit1.Caption = "Check";
            this.repositoryItemCheckEdit1.Name = "repositoryItemCheckEdit1";
            // 
            // colNoInventariado
            // 
            this.colNoInventariado.AppearanceCell.Options.UseTextOptions = true;
            this.colNoInventariado.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colNoInventariado.AppearanceHeader.Options.UseTextOptions = true;
            this.colNoInventariado.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colNoInventariado.AppearanceHeader.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.colNoInventariado.Caption = "No Inventariado";
            this.colNoInventariado.ColumnEdit = this.repositoryItemCheckEdit1;
            this.colNoInventariado.FieldName = "NoInventariado";
            this.colNoInventariado.MinWidth = 34;
            this.colNoInventariado.Name = "colNoInventariado";
            this.colNoInventariado.OptionsColumn.FixedWidth = true;
            this.colNoInventariado.ToolTip = "Si el producto es No Inventariado";
            this.colNoInventariado.Visible = true;
            this.colNoInventariado.VisibleIndex = 8;
            this.colNoInventariado.Width = 150;
            // 
            // colParaLaVenta
            // 
            this.colParaLaVenta.AppearanceCell.Options.UseTextOptions = true;
            this.colParaLaVenta.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colParaLaVenta.AppearanceHeader.Options.UseTextOptions = true;
            this.colParaLaVenta.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colParaLaVenta.AppearanceHeader.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.colParaLaVenta.Caption = "Para la Venta";
            this.colParaLaVenta.FieldName = "ParaLaVenta";
            this.colParaLaVenta.MinWidth = 34;
            this.colParaLaVenta.Name = "colParaLaVenta";
            this.colParaLaVenta.OptionsColumn.FixedWidth = true;
            this.colParaLaVenta.ToolTip = "Si este producto es seleccionable para venderlo. Ej. un ingrediente no es para la" +
    " venta, sino para confeccionar un producto final para la venta";
            this.colParaLaVenta.Visible = true;
            this.colParaLaVenta.VisibleIndex = 9;
            this.colParaLaVenta.Width = 114;
            // 
            // colMuestraTeclaCaliente
            // 
            this.colMuestraTeclaCaliente.AppearanceCell.Options.UseTextOptions = true;
            this.colMuestraTeclaCaliente.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colMuestraTeclaCaliente.AppearanceHeader.Options.UseTextOptions = true;
            this.colMuestraTeclaCaliente.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colMuestraTeclaCaliente.AppearanceHeader.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.colMuestraTeclaCaliente.Caption = "Acceso Rápido";
            this.colMuestraTeclaCaliente.FieldName = "MuestraTeclaCaliente";
            this.colMuestraTeclaCaliente.MinWidth = 34;
            this.colMuestraTeclaCaliente.Name = "colMuestraTeclaCaliente";
            this.colMuestraTeclaCaliente.OptionsColumn.FixedWidth = true;
            this.colMuestraTeclaCaliente.ToolTip = "Si el producto es para la venta y desea incluirlo en las teclas de acceso rápido " +
    "(Tecla caliente)";
            this.colMuestraTeclaCaliente.Visible = true;
            this.colMuestraTeclaCaliente.VisibleIndex = 10;
            this.colMuestraTeclaCaliente.Width = 103;
            // 
            // colCostoxPeso
            // 
            this.colCostoxPeso.AppearanceCell.Options.UseTextOptions = true;
            this.colCostoxPeso.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colCostoxPeso.AppearanceHeader.Options.UseTextOptions = true;
            this.colCostoxPeso.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colCostoxPeso.AppearanceHeader.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            this.colCostoxPeso.Caption = "Indice Operac.";
            this.colCostoxPeso.DisplayFormat.FormatString = "0.00";
            this.colCostoxPeso.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colCostoxPeso.FieldName = "colCostoxPeso";
            this.colCostoxPeso.MinWidth = 34;
            this.colCostoxPeso.Name = "colCostoxPeso";
            this.colCostoxPeso.OptionsColumn.AllowFocus = false;
            this.colCostoxPeso.OptionsColumn.FixedWidth = true;
            this.colCostoxPeso.ToolTip = "Índice Operacional";
            this.colCostoxPeso.UnboundExpression = "Iif([PrecioVenta]=0, 0  ,[PrecioCosto]/[PrecioVenta] )";
            this.colCostoxPeso.UnboundType = DevExpress.Data.UnboundColumnType.Decimal;
            this.colCostoxPeso.Visible = true;
            this.colCostoxPeso.VisibleIndex = 11;
            this.colCostoxPeso.Width = 125;
            // 
            // colImagenProducto
            // 
            this.colImagenProducto.AppearanceCell.Options.UseTextOptions = true;
            this.colImagenProducto.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colImagenProducto.AppearanceHeader.Options.UseTextOptions = true;
            this.colImagenProducto.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colImagenProducto.Caption = "Imágen";
            this.colImagenProducto.ColumnEdit = this.repositoryItemImageEdit1;
            this.colImagenProducto.FieldName = "Imagen";
            this.colImagenProducto.MaxWidth = 200;
            this.colImagenProducto.MinWidth = 34;
            this.colImagenProducto.Name = "colImagenProducto";
            this.colImagenProducto.ToolTip = "Imágen del producto. No debe ser mayor de 2000 x 2000 pixels";
            this.colImagenProducto.Visible = true;
            this.colImagenProducto.VisibleIndex = 12;
            this.colImagenProducto.Width = 56;
            // 
            // repositoryItemImageEdit1
            // 
            this.repositoryItemImageEdit1.AutoHeight = false;
            this.repositoryItemImageEdit1.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.repositoryItemImageEdit1.Name = "repositoryItemImageEdit1";
            this.repositoryItemImageEdit1.PictureStoreMode = DevExpress.XtraEditors.Controls.PictureStoreMode.ByteArray;
            this.repositoryItemImageEdit1.SizeMode = DevExpress.XtraEditors.Controls.PictureSizeMode.Zoom;
            // 
            // gridColumnDescripcion
            // 
            this.gridColumnDescripcion.Caption = "Descripción";
            this.gridColumnDescripcion.ColumnEdit = this.repositoryItemMemoExEdit1;
            this.gridColumnDescripcion.FieldName = "Descripcion";
            this.gridColumnDescripcion.MinWidth = 25;
            this.gridColumnDescripcion.Name = "gridColumnDescripcion";
            this.gridColumnDescripcion.Visible = true;
            this.gridColumnDescripcion.VisibleIndex = 13;
            this.gridColumnDescripcion.Width = 41;
            // 
            // repositoryItemMemoExEdit1
            // 
            this.repositoryItemMemoExEdit1.AutoHeight = false;
            this.repositoryItemMemoExEdit1.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.repositoryItemMemoExEdit1.Name = "repositoryItemMemoExEdit1";
            // 
            // colEstadoRegistro1
            // 
            this.colEstadoRegistro1.Caption = "Estado";
            this.colEstadoRegistro1.ColumnEdit = this.EstadorepositoryItemLookUpEdit;
            this.colEstadoRegistro1.FieldName = "EstadoRegistro";
            this.colEstadoRegistro1.MaxWidth = 166;
            this.colEstadoRegistro1.MinWidth = 34;
            this.colEstadoRegistro1.Name = "colEstadoRegistro1";
            this.colEstadoRegistro1.ToolTip = "Estado del producto";
            this.colEstadoRegistro1.Visible = true;
            this.colEstadoRegistro1.VisibleIndex = 14;
            this.colEstadoRegistro1.Width = 64;
            // 
            // EstadorepositoryItemLookUpEdit
            // 
            this.EstadorepositoryItemLookUpEdit.AppearanceDropDown.Font = new System.Drawing.Font("Tahoma", 12F);
            this.EstadorepositoryItemLookUpEdit.AppearanceDropDown.Options.UseFont = true;
            this.EstadorepositoryItemLookUpEdit.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFit;
            this.EstadorepositoryItemLookUpEdit.BestFitRowCount = 3;
            this.EstadorepositoryItemLookUpEdit.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.EstadorepositoryItemLookUpEdit.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] {
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Value", "Valor", 34, DevExpress.Utils.FormatType.None, "", true, DevExpress.Utils.HorzAlignment.Default, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default)});
            this.EstadorepositoryItemLookUpEdit.DataSource = this.EnumeradoEstadobindingSource;
            this.EstadorepositoryItemLookUpEdit.DisplayMember = "Value";
            this.EstadorepositoryItemLookUpEdit.DropDownRows = 3;
            this.EstadorepositoryItemLookUpEdit.Name = "EstadorepositoryItemLookUpEdit";
            this.EstadorepositoryItemLookUpEdit.NullText = "";
            this.EstadorepositoryItemLookUpEdit.PopupFormMinSize = new System.Drawing.Size(166, 0);
            this.EstadorepositoryItemLookUpEdit.PopupSizeable = false;
            this.EstadorepositoryItemLookUpEdit.ShowHeader = false;
            this.EstadorepositoryItemLookUpEdit.ValueMember = "Key";
            // 
            // CategoriaProductogridControl
            // 
            this.CategoriaProductogridControl.AllowDrop = true;
            this.CategoriaProductogridControl.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.CategoriaProductogridControl.Cursor = System.Windows.Forms.Cursors.Default;
            this.CategoriaProductogridControl.DataSource = this.categoriaBindingSource;
            this.CategoriaProductogridControl.DContext = null;
            this.CategoriaProductogridControl.EmbeddedNavigator.Appearance.BackColor = System.Drawing.SystemColors.Control;
            this.CategoriaProductogridControl.EmbeddedNavigator.Appearance.Options.UseBackColor = true;
            this.CategoriaProductogridControl.EmbeddedNavigator.Margin = new System.Windows.Forms.Padding(5);
            gridLevelNode1.LevelTemplate = this.ProductogridView;
            gridLevelNode2.LevelTemplate = this.ComponentesgridView;
            gridLevelNode2.RelationName = "Componentes";
            gridLevelNode1.Nodes.AddRange(new DevExpress.XtraGrid.GridLevelNode[] {
            gridLevelNode2});
            gridLevelNode1.RelationName = "Producto";
            this.CategoriaProductogridControl.LevelTree.Nodes.AddRange(new DevExpress.XtraGrid.GridLevelNode[] {
            gridLevelNode1});
            this.CategoriaProductogridControl.Location = new System.Drawing.Point(-1, 59);
            this.CategoriaProductogridControl.MainView = this.CategoriagridView;
            this.CategoriaProductogridControl.Margin = new System.Windows.Forms.Padding(5);
            this.CategoriaProductogridControl.MostrarBotonEliminarEnViews = "CategoriagridView,ProductogridView,ComponentesgridView";
            this.CategoriaProductogridControl.MostrarBotonImprimirEnViews = null;
            this.CategoriaProductogridControl.Name = "CategoriaProductogridControl";
            this.CategoriaProductogridControl.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] {
            this.CodigoRepositoryItemTextEdit,
            this.repositoryItemPictureEdit2,
            this.OrdenrepositoryItemSpinEdit,
            this.EstadorepositoryItemLookUpEdit,
            this.Len50repositoryItemTextEdit,
            this.UMrepositoryItemLookUpEdit,
            this.ArearepositoryItemLookUpEdit,
            this.CostoRrepositoryItemCalcEdit,
            this.ProductorepositoryItemSearchLookUpEdit,
            this.Len25repositoryItemTextEdit,
            this.PrecioVentaRepositoryItemCalcEdit,
            this.CantidadRepositoryItemCalcEdit,
            this.repositoryItemCheckEdit1,
            this.repositoryItemImageEdit1,
            this.repositoryItemMemoExEdit1});
            this.CategoriaProductogridControl.ShowOnlyPredefinedDetails = true;
            this.CategoriaProductogridControl.Size = new System.Drawing.Size(1190, 537);
            this.CategoriaProductogridControl.TabIndex = 4;
            this.CategoriaProductogridControl.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.CategoriagridView,
            this.ComponentesgridView,
            this.gridView1,
            this.ProductogridView});
            this.CategoriaProductogridControl.BeforeRowDeleting += new Caja.Controles.CajaGridControl.DeletingEventHandler(this.CategoriaProductogridControl_BeforeRowDeleting);
            this.CategoriaProductogridControl.AfterRowDeleted += new Caja.Controles.CajaGridControl.DeletedEventHandler(this.CategoriaProductogridControl_OnDeleted);
            this.CategoriaProductogridControl.DragDrop += new System.Windows.Forms.DragEventHandler(this.gridControl_DragDrop);
            this.CategoriaProductogridControl.DragOver += new System.Windows.Forms.DragEventHandler(this.gridControl_DragOver);
            // 
            // categoriaBindingSource
            // 
            this.categoriaBindingSource.DataSource = typeof(CajaComun.Datos.Categoria);
            // 
            // CategoriagridView
            // 
            this.CategoriagridView.Appearance.ColumnFilterButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(202)))), ((int)(((byte)(221)))), ((int)(((byte)(208)))));
            this.CategoriagridView.Appearance.ColumnFilterButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(202)))), ((int)(((byte)(221)))), ((int)(((byte)(208)))));
            this.CategoriagridView.Appearance.ColumnFilterButton.ForeColor = System.Drawing.Color.Black;
            this.CategoriagridView.Appearance.ColumnFilterButton.Options.UseBackColor = true;
            this.CategoriagridView.Appearance.ColumnFilterButton.Options.UseBorderColor = true;
            this.CategoriagridView.Appearance.ColumnFilterButton.Options.UseForeColor = true;
            this.CategoriagridView.Appearance.ColumnFilterButtonActive.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(211)))), ((int)(((byte)(226)))), ((int)(((byte)(216)))));
            this.CategoriagridView.Appearance.ColumnFilterButtonActive.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(211)))), ((int)(((byte)(226)))), ((int)(((byte)(216)))));
            this.CategoriagridView.Appearance.ColumnFilterButtonActive.ForeColor = System.Drawing.Color.Black;
            this.CategoriagridView.Appearance.ColumnFilterButtonActive.Options.UseBackColor = true;
            this.CategoriagridView.Appearance.ColumnFilterButtonActive.Options.UseBorderColor = true;
            this.CategoriagridView.Appearance.ColumnFilterButtonActive.Options.UseForeColor = true;
            this.CategoriagridView.Appearance.Empty.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(244)))), ((int)(((byte)(236)))));
            this.CategoriagridView.Appearance.Empty.BackColor2 = System.Drawing.Color.White;
            this.CategoriagridView.Appearance.Empty.Options.UseBackColor = true;
            this.CategoriagridView.Appearance.EvenRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(221)))), ((int)(((byte)(227)))), ((int)(((byte)(245)))));
            this.CategoriagridView.Appearance.EvenRow.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(221)))), ((int)(((byte)(227)))), ((int)(((byte)(245)))));
            this.CategoriagridView.Appearance.EvenRow.ForeColor = System.Drawing.Color.Black;
            this.CategoriagridView.Appearance.EvenRow.Options.UseBackColor = true;
            this.CategoriagridView.Appearance.EvenRow.Options.UseBorderColor = true;
            this.CategoriagridView.Appearance.EvenRow.Options.UseForeColor = true;
            this.CategoriagridView.Appearance.FilterCloseButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(202)))), ((int)(((byte)(221)))), ((int)(((byte)(208)))));
            this.CategoriagridView.Appearance.FilterCloseButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(202)))), ((int)(((byte)(221)))), ((int)(((byte)(208)))));
            this.CategoriagridView.Appearance.FilterCloseButton.ForeColor = System.Drawing.Color.Black;
            this.CategoriagridView.Appearance.FilterCloseButton.Options.UseBackColor = true;
            this.CategoriagridView.Appearance.FilterCloseButton.Options.UseBorderColor = true;
            this.CategoriagridView.Appearance.FilterCloseButton.Options.UseForeColor = true;
            this.CategoriagridView.Appearance.FilterPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(244)))), ((int)(((byte)(236)))));
            this.CategoriagridView.Appearance.FilterPanel.BackColor2 = System.Drawing.Color.White;
            this.CategoriagridView.Appearance.FilterPanel.Font = new System.Drawing.Font("Tahoma", 10F);
            this.CategoriagridView.Appearance.FilterPanel.ForeColor = System.Drawing.Color.Black;
            this.CategoriagridView.Appearance.FilterPanel.Options.UseBackColor = true;
            this.CategoriagridView.Appearance.FilterPanel.Options.UseFont = true;
            this.CategoriagridView.Appearance.FilterPanel.Options.UseForeColor = true;
            this.CategoriagridView.Appearance.FixedLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(117)))), ((int)(((byte)(136)))), ((int)(((byte)(122)))));
            this.CategoriagridView.Appearance.FixedLine.Options.UseBackColor = true;
            this.CategoriagridView.Appearance.FocusedCell.BackColor = System.Drawing.Color.White;
            this.CategoriagridView.Appearance.FocusedCell.ForeColor = System.Drawing.Color.Black;
            this.CategoriagridView.Appearance.FocusedCell.Options.UseBackColor = true;
            this.CategoriagridView.Appearance.FocusedCell.Options.UseForeColor = true;
            this.CategoriagridView.Appearance.FocusedRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(129)))), ((int)(((byte)(171)))), ((int)(((byte)(177)))));
            this.CategoriagridView.Appearance.FocusedRow.Font = new System.Drawing.Font("Tahoma", 12F);
            this.CategoriagridView.Appearance.FocusedRow.ForeColor = System.Drawing.Color.White;
            this.CategoriagridView.Appearance.FocusedRow.Options.UseBackColor = true;
            this.CategoriagridView.Appearance.FocusedRow.Options.UseFont = true;
            this.CategoriagridView.Appearance.FocusedRow.Options.UseForeColor = true;
            this.CategoriagridView.Appearance.FooterPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(202)))), ((int)(((byte)(221)))), ((int)(((byte)(208)))));
            this.CategoriagridView.Appearance.FooterPanel.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(202)))), ((int)(((byte)(221)))), ((int)(((byte)(208)))));
            this.CategoriagridView.Appearance.FooterPanel.Font = new System.Drawing.Font("Tahoma", 10F);
            this.CategoriagridView.Appearance.FooterPanel.ForeColor = System.Drawing.Color.Black;
            this.CategoriagridView.Appearance.FooterPanel.Options.UseBackColor = true;
            this.CategoriagridView.Appearance.FooterPanel.Options.UseBorderColor = true;
            this.CategoriagridView.Appearance.FooterPanel.Options.UseFont = true;
            this.CategoriagridView.Appearance.FooterPanel.Options.UseForeColor = true;
            this.CategoriagridView.Appearance.GroupButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(178)))), ((int)(((byte)(209)))), ((int)(((byte)(188)))));
            this.CategoriagridView.Appearance.GroupButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(178)))), ((int)(((byte)(209)))), ((int)(((byte)(188)))));
            this.CategoriagridView.Appearance.GroupButton.Options.UseBackColor = true;
            this.CategoriagridView.Appearance.GroupButton.Options.UseBorderColor = true;
            this.CategoriagridView.Appearance.GroupFooter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(215)))), ((int)(((byte)(234)))), ((int)(((byte)(221)))));
            this.CategoriagridView.Appearance.GroupFooter.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(215)))), ((int)(((byte)(234)))), ((int)(((byte)(221)))));
            this.CategoriagridView.Appearance.GroupFooter.Font = new System.Drawing.Font("Tahoma", 10F);
            this.CategoriagridView.Appearance.GroupFooter.ForeColor = System.Drawing.Color.Black;
            this.CategoriagridView.Appearance.GroupFooter.Options.UseBackColor = true;
            this.CategoriagridView.Appearance.GroupFooter.Options.UseBorderColor = true;
            this.CategoriagridView.Appearance.GroupFooter.Options.UseFont = true;
            this.CategoriagridView.Appearance.GroupFooter.Options.UseForeColor = true;
            this.CategoriagridView.Appearance.GroupPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(244)))), ((int)(((byte)(236)))));
            this.CategoriagridView.Appearance.GroupPanel.BackColor2 = System.Drawing.Color.White;
            this.CategoriagridView.Appearance.GroupPanel.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Italic);
            this.CategoriagridView.Appearance.GroupPanel.ForeColor = System.Drawing.Color.Black;
            this.CategoriagridView.Appearance.GroupPanel.Options.UseBackColor = true;
            this.CategoriagridView.Appearance.GroupPanel.Options.UseFont = true;
            this.CategoriagridView.Appearance.GroupPanel.Options.UseForeColor = true;
            this.CategoriagridView.Appearance.GroupRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(215)))), ((int)(((byte)(234)))), ((int)(((byte)(221)))));
            this.CategoriagridView.Appearance.GroupRow.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(215)))), ((int)(((byte)(234)))), ((int)(((byte)(221)))));
            this.CategoriagridView.Appearance.GroupRow.Font = new System.Drawing.Font("Tahoma", 12F);
            this.CategoriagridView.Appearance.GroupRow.ForeColor = System.Drawing.Color.Black;
            this.CategoriagridView.Appearance.GroupRow.Options.UseBackColor = true;
            this.CategoriagridView.Appearance.GroupRow.Options.UseBorderColor = true;
            this.CategoriagridView.Appearance.GroupRow.Options.UseFont = true;
            this.CategoriagridView.Appearance.GroupRow.Options.UseForeColor = true;
            this.CategoriagridView.Appearance.HeaderPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(211)))), ((int)(((byte)(226)))), ((int)(((byte)(216)))));
            this.CategoriagridView.Appearance.HeaderPanel.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(211)))), ((int)(((byte)(226)))), ((int)(((byte)(216)))));
            this.CategoriagridView.Appearance.HeaderPanel.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold);
            this.CategoriagridView.Appearance.HeaderPanel.ForeColor = System.Drawing.Color.Black;
            this.CategoriagridView.Appearance.HeaderPanel.Options.UseBackColor = true;
            this.CategoriagridView.Appearance.HeaderPanel.Options.UseBorderColor = true;
            this.CategoriagridView.Appearance.HeaderPanel.Options.UseFont = true;
            this.CategoriagridView.Appearance.HeaderPanel.Options.UseForeColor = true;
            this.CategoriagridView.Appearance.HideSelectionRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(186)))), ((int)(((byte)(211)))), ((int)(((byte)(215)))));
            this.CategoriagridView.Appearance.HideSelectionRow.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(104)))), ((int)(((byte)(130)))), ((int)(((byte)(134)))));
            this.CategoriagridView.Appearance.HideSelectionRow.Options.UseBackColor = true;
            this.CategoriagridView.Appearance.HideSelectionRow.Options.UseForeColor = true;
            this.CategoriagridView.Appearance.HorzLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(172)))), ((int)(((byte)(197)))), ((int)(((byte)(180)))));
            this.CategoriagridView.Appearance.HorzLine.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(117)))), ((int)(((byte)(136)))), ((int)(((byte)(122)))));
            this.CategoriagridView.Appearance.HorzLine.Options.UseBackColor = true;
            this.CategoriagridView.Appearance.HorzLine.Options.UseBorderColor = true;
            this.CategoriagridView.Appearance.OddRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(244)))), ((int)(((byte)(236)))));
            this.CategoriagridView.Appearance.OddRow.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(244)))), ((int)(((byte)(236)))));
            this.CategoriagridView.Appearance.OddRow.ForeColor = System.Drawing.Color.Black;
            this.CategoriagridView.Appearance.OddRow.Options.UseBackColor = true;
            this.CategoriagridView.Appearance.OddRow.Options.UseBorderColor = true;
            this.CategoriagridView.Appearance.OddRow.Options.UseForeColor = true;
            this.CategoriagridView.Appearance.Preview.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(250)))), ((int)(((byte)(240)))));
            this.CategoriagridView.Appearance.Preview.Font = new System.Drawing.Font("Verdana", 7.5F);
            this.CategoriagridView.Appearance.Preview.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(104)))), ((int)(((byte)(130)))), ((int)(((byte)(134)))));
            this.CategoriagridView.Appearance.Preview.Options.UseBackColor = true;
            this.CategoriagridView.Appearance.Preview.Options.UseFont = true;
            this.CategoriagridView.Appearance.Preview.Options.UseForeColor = true;
            this.CategoriagridView.Appearance.Row.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(244)))), ((int)(((byte)(236)))));
            this.CategoriagridView.Appearance.Row.Font = new System.Drawing.Font("Tahoma", 12F);
            this.CategoriagridView.Appearance.Row.ForeColor = System.Drawing.Color.Black;
            this.CategoriagridView.Appearance.Row.Options.UseBackColor = true;
            this.CategoriagridView.Appearance.Row.Options.UseFont = true;
            this.CategoriagridView.Appearance.Row.Options.UseForeColor = true;
            this.CategoriagridView.Appearance.RowSeparator.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(244)))), ((int)(((byte)(236)))));
            this.CategoriagridView.Appearance.RowSeparator.BackColor2 = System.Drawing.Color.White;
            this.CategoriagridView.Appearance.RowSeparator.Options.UseBackColor = true;
            this.CategoriagridView.Appearance.SelectedRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(159)))), ((int)(((byte)(201)))), ((int)(((byte)(207)))));
            this.CategoriagridView.Appearance.SelectedRow.ForeColor = System.Drawing.Color.Black;
            this.CategoriagridView.Appearance.SelectedRow.Options.UseBackColor = true;
            this.CategoriagridView.Appearance.SelectedRow.Options.UseForeColor = true;
            this.CategoriagridView.Appearance.TopNewRow.BackColor = System.Drawing.Color.White;
            this.CategoriagridView.Appearance.TopNewRow.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Italic);
            this.CategoriagridView.Appearance.TopNewRow.Options.UseBackColor = true;
            this.CategoriagridView.Appearance.TopNewRow.Options.UseFont = true;
            this.CategoriagridView.Appearance.VertLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(172)))), ((int)(((byte)(197)))), ((int)(((byte)(180)))));
            this.CategoriagridView.Appearance.VertLine.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(117)))), ((int)(((byte)(136)))), ((int)(((byte)(122)))));
            this.CategoriagridView.Appearance.VertLine.Options.UseBackColor = true;
            this.CategoriagridView.Appearance.VertLine.Options.UseBorderColor = true;
            this.CategoriagridView.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colCategoriaCategoriaId,
            this.colNombre,
            this.colDescripcion,
            this.colImagen,
            this.colOrdenMenu,
            this.colEstadoRegistro});
            this.CategoriagridView.DetailHeight = 539;
            this.CategoriagridView.GridControl = this.CategoriaProductogridControl;
            this.CategoriagridView.Name = "CategoriagridView";
            this.CategoriagridView.OptionsCustomization.AllowQuickHideColumns = false;
            this.CategoriagridView.OptionsDetail.AllowExpandEmptyDetails = true;
            this.CategoriagridView.OptionsDetail.EnableDetailToolTip = true;
            this.CategoriagridView.OptionsDetail.ShowDetailTabs = false;
            this.CategoriagridView.OptionsNavigation.AutoFocusNewRow = true;
            this.CategoriagridView.OptionsNavigation.EnterMoveNextColumn = true;
            this.CategoriagridView.OptionsPrint.ExpandAllDetails = true;
            this.CategoriagridView.OptionsPrint.PrintDetails = true;
            this.CategoriagridView.OptionsPrint.PrintPreview = true;
            this.CategoriagridView.OptionsView.EnableAppearanceEvenRow = true;
            this.CategoriagridView.OptionsView.EnableAppearanceOddRow = true;
            this.CategoriagridView.OptionsView.NewItemRowPosition = DevExpress.XtraGrid.Views.Grid.NewItemRowPosition.Bottom;
            this.CategoriagridView.OptionsView.ShowFilterPanelMode = DevExpress.XtraGrid.Views.Base.ShowFilterPanelMode.Never;
            this.CategoriagridView.OptionsView.ShowGroupPanel = false;
            this.CategoriagridView.RowHeight = 115;
            this.CategoriagridView.SortInfo.AddRange(new DevExpress.XtraGrid.Columns.GridColumnSortInfo[] {
            new DevExpress.XtraGrid.Columns.GridColumnSortInfo(this.colOrdenMenu, DevExpress.Data.ColumnSortOrder.Ascending)});
            this.CategoriagridView.MasterRowExpanded += new DevExpress.XtraGrid.Views.Grid.CustomMasterRowEventHandler(this.CategoriagridView_MasterRowExpanded);
            this.CategoriagridView.CalcRowHeight += new DevExpress.XtraGrid.Views.Grid.RowHeightEventHandler(this.GridView_CalcRowHeight);
            this.CategoriagridView.InitNewRow += new DevExpress.XtraGrid.Views.Grid.InitNewRowEventHandler(this.gridView_InitNewRow);
            this.CategoriagridView.ValidateRow += new DevExpress.XtraGrid.Views.Base.ValidateRowEventHandler(this.CategoriagridView_ValidateRow);
            this.CategoriagridView.CustomRowFilter += new DevExpress.XtraGrid.Views.Base.RowFilterEventHandler(this.CategoriagridView_CustomRowFilter);
            this.CategoriagridView.ValidatingEditor += new DevExpress.XtraEditors.Controls.BaseContainerValidateEditorEventHandler(this.GridView_ValidatingEditor);
            // 
            // colCategoriaCategoriaId
            // 
            this.colCategoriaCategoriaId.FieldName = "CategoriaId";
            this.colCategoriaCategoriaId.MinWidth = 34;
            this.colCategoriaCategoriaId.Name = "colCategoriaCategoriaId";
            this.colCategoriaCategoriaId.Width = 125;
            // 
            // colNombre
            // 
            this.colNombre.ColumnEdit = this.Len25repositoryItemTextEdit;
            this.colNombre.FieldName = "Nombre";
            this.colNombre.MinWidth = 34;
            this.colNombre.Name = "colNombre";
            this.colNombre.ToolTip = "Nombre de la Categoría";
            this.colNombre.Visible = true;
            this.colNombre.VisibleIndex = 0;
            this.colNombre.Width = 125;
            // 
            // colDescripcion
            // 
            this.colDescripcion.Caption = "Descripción";
            this.colDescripcion.FieldName = "Descripcion";
            this.colDescripcion.MinWidth = 34;
            this.colDescripcion.Name = "colDescripcion";
            this.colDescripcion.ToolTip = "Breve descripción por lo que está compuesta dicha categoría";
            this.colDescripcion.Visible = true;
            this.colDescripcion.VisibleIndex = 1;
            this.colDescripcion.Width = 125;
            // 
            // colImagen
            // 
            this.colImagen.AppearanceCell.Options.UseTextOptions = true;
            this.colImagen.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colImagen.AppearanceHeader.Options.UseTextOptions = true;
            this.colImagen.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colImagen.Caption = "Imágen";
            this.colImagen.ColumnEdit = this.repositoryItemPictureEdit2;
            this.colImagen.FieldName = "Imagen";
            this.colImagen.MaxWidth = 200;
            this.colImagen.MinWidth = 34;
            this.colImagen.Name = "colImagen";
            this.colImagen.ToolTip = "Imágen de la categoría. No debe ser mayor de 240 x 150 pixels";
            this.colImagen.Visible = true;
            this.colImagen.VisibleIndex = 2;
            this.colImagen.Width = 125;
            // 
            // repositoryItemPictureEdit2
            // 
            this.repositoryItemPictureEdit2.Name = "repositoryItemPictureEdit2";
            this.repositoryItemPictureEdit2.PictureStoreMode = DevExpress.XtraEditors.Controls.PictureStoreMode.ByteArray;
            this.repositoryItemPictureEdit2.SizeMode = DevExpress.XtraEditors.Controls.PictureSizeMode.Stretch;
            // 
            // colOrdenMenu
            // 
            this.colOrdenMenu.AppearanceCell.Options.UseTextOptions = true;
            this.colOrdenMenu.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colOrdenMenu.AppearanceHeader.Options.UseTextOptions = true;
            this.colOrdenMenu.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colOrdenMenu.Caption = "Orden";
            this.colOrdenMenu.ColumnEdit = this.OrdenrepositoryItemSpinEdit;
            this.colOrdenMenu.FieldName = "OrdenMenu";
            this.colOrdenMenu.MaxWidth = 166;
            this.colOrdenMenu.MinWidth = 34;
            this.colOrdenMenu.Name = "colOrdenMenu";
            this.colOrdenMenu.OptionsColumn.AllowGroup = DevExpress.Utils.DefaultBoolean.False;
            this.colOrdenMenu.ToolTip = "Orden en que se muestran las categorías para los informes y para las Teclas Calie" +
    "ntes";
            this.colOrdenMenu.Visible = true;
            this.colOrdenMenu.VisibleIndex = 3;
            this.colOrdenMenu.Width = 59;
            // 
            // OrdenrepositoryItemSpinEdit
            // 
            this.OrdenrepositoryItemSpinEdit.AllowNullInput = DevExpress.Utils.DefaultBoolean.False;
            this.OrdenrepositoryItemSpinEdit.AutoHeight = false;
            this.OrdenrepositoryItemSpinEdit.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton()});
            this.OrdenrepositoryItemSpinEdit.IsFloatValue = false;
            this.OrdenrepositoryItemSpinEdit.Mask.BeepOnError = true;
            this.OrdenrepositoryItemSpinEdit.Mask.EditMask = "([1-9]|[1-9][0-9]|[1-9][0-9][0-9])";
            this.OrdenrepositoryItemSpinEdit.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.RegEx;
            this.OrdenrepositoryItemSpinEdit.MaskSettings.Set("MaskManagerType", typeof(DevExpress.Data.Mask.RegExpMaskManager));
            this.OrdenrepositoryItemSpinEdit.MaskSettings.Set("allowBlankInput", true);
            this.OrdenrepositoryItemSpinEdit.MaskSettings.Set("mask", "([1-9]|[1-9][0-9]|[1-9][0-9][0-9])");
            this.OrdenrepositoryItemSpinEdit.MaxLength = 3;
            this.OrdenrepositoryItemSpinEdit.MaxValue = new decimal(new int[] {
            100,
            0,
            0,
            0});
            this.OrdenrepositoryItemSpinEdit.MinValue = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.OrdenrepositoryItemSpinEdit.Name = "OrdenrepositoryItemSpinEdit";
            // 
            // colEstadoRegistro
            // 
            this.colEstadoRegistro.Caption = "Estado";
            this.colEstadoRegistro.ColumnEdit = this.EstadorepositoryItemLookUpEdit;
            this.colEstadoRegistro.FieldName = "EstadoRegistro";
            this.colEstadoRegistro.MaxWidth = 166;
            this.colEstadoRegistro.MinWidth = 34;
            this.colEstadoRegistro.Name = "colEstadoRegistro";
            this.colEstadoRegistro.ToolTip = "Estado de la Categoría";
            this.colEstadoRegistro.Visible = true;
            this.colEstadoRegistro.VisibleIndex = 4;
            this.colEstadoRegistro.Width = 125;
            // 
            // ArearepositoryItemLookUpEdit
            // 
            this.ArearepositoryItemLookUpEdit.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFit;
            this.ArearepositoryItemLookUpEdit.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.ArearepositoryItemLookUpEdit.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] {
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("NombreArea", "Nombre Area", 121, DevExpress.Utils.FormatType.None, "", true, DevExpress.Utils.HorzAlignment.Near, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default)});
            this.ArearepositoryItemLookUpEdit.DataSource = this.areaBindingSource;
            this.ArearepositoryItemLookUpEdit.DisplayMember = "NombreArea";
            this.ArearepositoryItemLookUpEdit.Name = "ArearepositoryItemLookUpEdit";
            this.ArearepositoryItemLookUpEdit.ShowHeader = false;
            this.ArearepositoryItemLookUpEdit.ValueMember = "AreaId";
            // 
            // areaBindingSource
            // 
            this.areaBindingSource.DataSource = typeof(CajaComun.Datos.Area);
            // 
            // ProductorepositoryItemSearchLookUpEdit
            // 
            this.ProductorepositoryItemSearchLookUpEdit.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup;
            this.ProductorepositoryItemSearchLookUpEdit.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.ProductorepositoryItemSearchLookUpEdit.DataSource = this.productoBindingSource;
            this.ProductorepositoryItemSearchLookUpEdit.DisplayMember = "Codigo";
            this.ProductorepositoryItemSearchLookUpEdit.Name = "ProductorepositoryItemSearchLookUpEdit";
            this.ProductorepositoryItemSearchLookUpEdit.NullText = "";
            this.ProductorepositoryItemSearchLookUpEdit.PopupView = this.repositoryItemSearchLookUpEdit1View;
            this.ProductorepositoryItemSearchLookUpEdit.ValueMember = "ProductoId";
            this.ProductorepositoryItemSearchLookUpEdit.EditValueChanged += new System.EventHandler(this.ProductorepositoryItemSearchLookUpEdit_EditValueChanged);
            // 
            // productoBindingSource
            // 
            this.productoBindingSource.DataSource = typeof(CajaComun.Datos.Producto);
            // 
            // repositoryItemSearchLookUpEdit1View
            // 
            this.repositoryItemSearchLookUpEdit1View.Appearance.FilterPanel.Font = new System.Drawing.Font("Tahoma", 11F);
            this.repositoryItemSearchLookUpEdit1View.Appearance.FilterPanel.Options.UseFont = true;
            this.repositoryItemSearchLookUpEdit1View.Appearance.FocusedRow.Font = new System.Drawing.Font("Tahoma", 11F);
            this.repositoryItemSearchLookUpEdit1View.Appearance.FocusedRow.Options.UseFont = true;
            this.repositoryItemSearchLookUpEdit1View.Appearance.FooterPanel.Font = new System.Drawing.Font("Tahoma", 11F);
            this.repositoryItemSearchLookUpEdit1View.Appearance.FooterPanel.Options.UseFont = true;
            this.repositoryItemSearchLookUpEdit1View.Appearance.GroupPanel.Font = new System.Drawing.Font("Tahoma", 11F);
            this.repositoryItemSearchLookUpEdit1View.Appearance.GroupPanel.Options.UseFont = true;
            this.repositoryItemSearchLookUpEdit1View.Appearance.HeaderPanel.Font = new System.Drawing.Font("Tahoma", 11F, System.Drawing.FontStyle.Bold);
            this.repositoryItemSearchLookUpEdit1View.Appearance.HeaderPanel.Options.UseFont = true;
            this.repositoryItemSearchLookUpEdit1View.Appearance.Row.Font = new System.Drawing.Font("Tahoma", 11F);
            this.repositoryItemSearchLookUpEdit1View.Appearance.Row.Options.UseFont = true;
            this.repositoryItemSearchLookUpEdit1View.Appearance.TopNewRow.Font = new System.Drawing.Font("Tahoma", 11F);
            this.repositoryItemSearchLookUpEdit1View.Appearance.TopNewRow.Options.UseFont = true;
            this.repositoryItemSearchLookUpEdit1View.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colCodigo1,
            this.colNombre2,
            this.colUM,
            this.colPrecioCosto1});
            this.repositoryItemSearchLookUpEdit1View.DetailHeight = 539;
            this.repositoryItemSearchLookUpEdit1View.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
            this.repositoryItemSearchLookUpEdit1View.Name = "repositoryItemSearchLookUpEdit1View";
            this.repositoryItemSearchLookUpEdit1View.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.repositoryItemSearchLookUpEdit1View.OptionsView.ShowGroupPanel = false;
            // 
            // colCodigo1
            // 
            this.colCodigo1.Caption = "Código";
            this.colCodigo1.FieldName = "Codigo";
            this.colCodigo1.MinWidth = 34;
            this.colCodigo1.Name = "colCodigo1";
            this.colCodigo1.Visible = true;
            this.colCodigo1.VisibleIndex = 0;
            this.colCodigo1.Width = 125;
            // 
            // colNombre2
            // 
            this.colNombre2.FieldName = "Nombre";
            this.colNombre2.MinWidth = 34;
            this.colNombre2.Name = "colNombre2";
            this.colNombre2.Visible = true;
            this.colNombre2.VisibleIndex = 1;
            this.colNombre2.Width = 125;
            // 
            // colUM
            // 
            this.colUM.AppearanceCell.Options.UseTextOptions = true;
            this.colUM.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colUM.AppearanceHeader.Options.UseTextOptions = true;
            this.colUM.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colUM.Caption = "U/M";
            this.colUM.FieldName = "UnidadMedida.Abreviatura";
            this.colUM.MinWidth = 34;
            this.colUM.Name = "colUM";
            this.colUM.Visible = true;
            this.colUM.VisibleIndex = 2;
            this.colUM.Width = 125;
            // 
            // colPrecioCosto1
            // 
            this.colPrecioCosto1.Caption = "Costo";
            this.colPrecioCosto1.FieldName = "PrecioCosto";
            this.colPrecioCosto1.MinWidth = 34;
            this.colPrecioCosto1.Name = "colPrecioCosto1";
            this.colPrecioCosto1.Visible = true;
            this.colPrecioCosto1.VisibleIndex = 3;
            this.colPrecioCosto1.Width = 125;
            // 
            // CantidadRepositoryItemCalcEdit
            // 
            this.CantidadRepositoryItemCalcEdit.AllowNullInput = DevExpress.Utils.DefaultBoolean.False;
            this.CantidadRepositoryItemCalcEdit.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.CantidadRepositoryItemCalcEdit.Mask.BeepOnError = true;
            this.CantidadRepositoryItemCalcEdit.Mask.EditMask = "\\d{0,10}(\\.\\d{1,5})?";
            this.CantidadRepositoryItemCalcEdit.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.RegEx;
            this.CantidadRepositoryItemCalcEdit.Mask.ShowPlaceHolders = false;
            this.CantidadRepositoryItemCalcEdit.MaskSettings.Set("MaskManagerType", typeof(DevExpress.Data.Mask.RegExpMaskManager));
            this.CantidadRepositoryItemCalcEdit.MaskSettings.Set("allowBlankInput", true);
            this.CantidadRepositoryItemCalcEdit.MaskSettings.Set("mask", "\\d{0,10}(\\.\\d{1,5})?");
            this.CantidadRepositoryItemCalcEdit.MaskSettings.Set("showPlaceholders", false);
            this.CantidadRepositoryItemCalcEdit.Name = "CantidadRepositoryItemCalcEdit";
            this.CantidadRepositoryItemCalcEdit.Precision = 5;
            this.CantidadRepositoryItemCalcEdit.ShowCloseButton = true;
            // 
            // ComponentesgridView
            // 
            this.ComponentesgridView.Appearance.ColumnFilterButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.ComponentesgridView.Appearance.ColumnFilterButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.ComponentesgridView.Appearance.ColumnFilterButton.ForeColor = System.Drawing.Color.Black;
            this.ComponentesgridView.Appearance.ColumnFilterButton.Options.UseBackColor = true;
            this.ComponentesgridView.Appearance.ColumnFilterButton.Options.UseBorderColor = true;
            this.ComponentesgridView.Appearance.ColumnFilterButton.Options.UseForeColor = true;
            this.ComponentesgridView.Appearance.ColumnFilterButtonActive.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(240)))), ((int)(((byte)(163)))));
            this.ComponentesgridView.Appearance.ColumnFilterButtonActive.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(240)))), ((int)(((byte)(163)))));
            this.ComponentesgridView.Appearance.ColumnFilterButtonActive.ForeColor = System.Drawing.Color.Black;
            this.ComponentesgridView.Appearance.ColumnFilterButtonActive.Options.UseBackColor = true;
            this.ComponentesgridView.Appearance.ColumnFilterButtonActive.Options.UseBorderColor = true;
            this.ComponentesgridView.Appearance.ColumnFilterButtonActive.Options.UseForeColor = true;
            this.ComponentesgridView.Appearance.Empty.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.ComponentesgridView.Appearance.Empty.BackColor2 = System.Drawing.Color.White;
            this.ComponentesgridView.Appearance.Empty.Options.UseBackColor = true;
            this.ComponentesgridView.Appearance.EvenRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(173)))));
            this.ComponentesgridView.Appearance.EvenRow.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(173)))));
            this.ComponentesgridView.Appearance.EvenRow.ForeColor = System.Drawing.Color.Black;
            this.ComponentesgridView.Appearance.EvenRow.Options.UseBackColor = true;
            this.ComponentesgridView.Appearance.EvenRow.Options.UseBorderColor = true;
            this.ComponentesgridView.Appearance.EvenRow.Options.UseForeColor = true;
            this.ComponentesgridView.Appearance.FilterCloseButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.ComponentesgridView.Appearance.FilterCloseButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.ComponentesgridView.Appearance.FilterCloseButton.ForeColor = System.Drawing.Color.Black;
            this.ComponentesgridView.Appearance.FilterCloseButton.Options.UseBackColor = true;
            this.ComponentesgridView.Appearance.FilterCloseButton.Options.UseBorderColor = true;
            this.ComponentesgridView.Appearance.FilterCloseButton.Options.UseForeColor = true;
            this.ComponentesgridView.Appearance.FilterPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.ComponentesgridView.Appearance.FilterPanel.BackColor2 = System.Drawing.Color.White;
            this.ComponentesgridView.Appearance.FilterPanel.Font = new System.Drawing.Font("Tahoma", 10F);
            this.ComponentesgridView.Appearance.FilterPanel.ForeColor = System.Drawing.Color.Black;
            this.ComponentesgridView.Appearance.FilterPanel.Options.UseBackColor = true;
            this.ComponentesgridView.Appearance.FilterPanel.Options.UseFont = true;
            this.ComponentesgridView.Appearance.FilterPanel.Options.UseForeColor = true;
            this.ComponentesgridView.Appearance.FixedLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(159)))), ((int)(((byte)(69)))));
            this.ComponentesgridView.Appearance.FixedLine.Options.UseBackColor = true;
            this.ComponentesgridView.Appearance.FocusedCell.BackColor = System.Drawing.Color.White;
            this.ComponentesgridView.Appearance.FocusedCell.ForeColor = System.Drawing.Color.Black;
            this.ComponentesgridView.Appearance.FocusedCell.Options.UseBackColor = true;
            this.ComponentesgridView.Appearance.FocusedCell.Options.UseForeColor = true;
            this.ComponentesgridView.Appearance.FocusedRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(129)))), ((int)(((byte)(152)))), ((int)(((byte)(49)))));
            this.ComponentesgridView.Appearance.FocusedRow.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(144)))), ((int)(((byte)(167)))), ((int)(((byte)(62)))));
            this.ComponentesgridView.Appearance.FocusedRow.Font = new System.Drawing.Font("Tahoma", 12F);
            this.ComponentesgridView.Appearance.FocusedRow.ForeColor = System.Drawing.Color.White;
            this.ComponentesgridView.Appearance.FocusedRow.Options.UseBackColor = true;
            this.ComponentesgridView.Appearance.FocusedRow.Options.UseBorderColor = true;
            this.ComponentesgridView.Appearance.FocusedRow.Options.UseFont = true;
            this.ComponentesgridView.Appearance.FocusedRow.Options.UseForeColor = true;
            this.ComponentesgridView.Appearance.FooterPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.ComponentesgridView.Appearance.FooterPanel.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.ComponentesgridView.Appearance.FooterPanel.Font = new System.Drawing.Font("Tahoma", 10F);
            this.ComponentesgridView.Appearance.FooterPanel.ForeColor = System.Drawing.Color.Black;
            this.ComponentesgridView.Appearance.FooterPanel.Options.UseBackColor = true;
            this.ComponentesgridView.Appearance.FooterPanel.Options.UseBorderColor = true;
            this.ComponentesgridView.Appearance.FooterPanel.Options.UseFont = true;
            this.ComponentesgridView.Appearance.FooterPanel.Options.UseForeColor = true;
            this.ComponentesgridView.Appearance.GroupButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.ComponentesgridView.Appearance.GroupButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.ComponentesgridView.Appearance.GroupButton.ForeColor = System.Drawing.Color.Black;
            this.ComponentesgridView.Appearance.GroupButton.Options.UseBackColor = true;
            this.ComponentesgridView.Appearance.GroupButton.Options.UseBorderColor = true;
            this.ComponentesgridView.Appearance.GroupButton.Options.UseForeColor = true;
            this.ComponentesgridView.Appearance.GroupFooter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.ComponentesgridView.Appearance.GroupFooter.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.ComponentesgridView.Appearance.GroupFooter.ForeColor = System.Drawing.Color.Black;
            this.ComponentesgridView.Appearance.GroupFooter.Options.UseBackColor = true;
            this.ComponentesgridView.Appearance.GroupFooter.Options.UseBorderColor = true;
            this.ComponentesgridView.Appearance.GroupFooter.Options.UseForeColor = true;
            this.ComponentesgridView.Appearance.GroupPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.ComponentesgridView.Appearance.GroupPanel.BackColor2 = System.Drawing.Color.White;
            this.ComponentesgridView.Appearance.GroupPanel.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Italic);
            this.ComponentesgridView.Appearance.GroupPanel.ForeColor = System.Drawing.Color.Black;
            this.ComponentesgridView.Appearance.GroupPanel.Options.UseBackColor = true;
            this.ComponentesgridView.Appearance.GroupPanel.Options.UseFont = true;
            this.ComponentesgridView.Appearance.GroupPanel.Options.UseForeColor = true;
            this.ComponentesgridView.Appearance.GroupRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.ComponentesgridView.Appearance.GroupRow.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.ComponentesgridView.Appearance.GroupRow.Font = new System.Drawing.Font("Tahoma", 12F);
            this.ComponentesgridView.Appearance.GroupRow.ForeColor = System.Drawing.Color.Black;
            this.ComponentesgridView.Appearance.GroupRow.Options.UseBackColor = true;
            this.ComponentesgridView.Appearance.GroupRow.Options.UseBorderColor = true;
            this.ComponentesgridView.Appearance.GroupRow.Options.UseFont = true;
            this.ComponentesgridView.Appearance.GroupRow.Options.UseForeColor = true;
            this.ComponentesgridView.Appearance.HeaderPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(214)))), ((int)(((byte)(115)))));
            this.ComponentesgridView.Appearance.HeaderPanel.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(214)))), ((int)(((byte)(115)))));
            this.ComponentesgridView.Appearance.HeaderPanel.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold);
            this.ComponentesgridView.Appearance.HeaderPanel.ForeColor = System.Drawing.Color.Black;
            this.ComponentesgridView.Appearance.HeaderPanel.Options.UseBackColor = true;
            this.ComponentesgridView.Appearance.HeaderPanel.Options.UseBorderColor = true;
            this.ComponentesgridView.Appearance.HeaderPanel.Options.UseFont = true;
            this.ComponentesgridView.Appearance.HeaderPanel.Options.UseForeColor = true;
            this.ComponentesgridView.Appearance.HideSelectionRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(176)))), ((int)(((byte)(84)))));
            this.ComponentesgridView.Appearance.HideSelectionRow.ForeColor = System.Drawing.Color.White;
            this.ComponentesgridView.Appearance.HideSelectionRow.Options.UseBackColor = true;
            this.ComponentesgridView.Appearance.HideSelectionRow.Options.UseForeColor = true;
            this.ComponentesgridView.Appearance.HorzLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.ComponentesgridView.Appearance.HorzLine.Options.UseBackColor = true;
            this.ComponentesgridView.Appearance.OddRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(240)))), ((int)(((byte)(163)))));
            this.ComponentesgridView.Appearance.OddRow.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(240)))), ((int)(((byte)(163)))));
            this.ComponentesgridView.Appearance.OddRow.ForeColor = System.Drawing.Color.Black;
            this.ComponentesgridView.Appearance.OddRow.Options.UseBackColor = true;
            this.ComponentesgridView.Appearance.OddRow.Options.UseBorderColor = true;
            this.ComponentesgridView.Appearance.OddRow.Options.UseForeColor = true;
            this.ComponentesgridView.Appearance.Preview.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(255)))), ((int)(((byte)(220)))));
            this.ComponentesgridView.Appearance.Preview.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(255)))), ((int)(((byte)(220)))));
            this.ComponentesgridView.Appearance.Preview.Font = new System.Drawing.Font("Verdana", 7.5F);
            this.ComponentesgridView.Appearance.Preview.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(157)))), ((int)(((byte)(177)))), ((int)(((byte)(90)))));
            this.ComponentesgridView.Appearance.Preview.Options.UseBackColor = true;
            this.ComponentesgridView.Appearance.Preview.Options.UseBorderColor = true;
            this.ComponentesgridView.Appearance.Preview.Options.UseFont = true;
            this.ComponentesgridView.Appearance.Preview.Options.UseForeColor = true;
            this.ComponentesgridView.Appearance.Row.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(173)))));
            this.ComponentesgridView.Appearance.Row.Font = new System.Drawing.Font("Tahoma", 12F);
            this.ComponentesgridView.Appearance.Row.ForeColor = System.Drawing.Color.Black;
            this.ComponentesgridView.Appearance.Row.Options.UseBackColor = true;
            this.ComponentesgridView.Appearance.Row.Options.UseFont = true;
            this.ComponentesgridView.Appearance.Row.Options.UseForeColor = true;
            this.ComponentesgridView.Appearance.RowSeparator.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.ComponentesgridView.Appearance.RowSeparator.BackColor2 = System.Drawing.Color.White;
            this.ComponentesgridView.Appearance.RowSeparator.Options.UseBackColor = true;
            this.ComponentesgridView.Appearance.SelectedRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(144)))), ((int)(((byte)(167)))), ((int)(((byte)(62)))));
            this.ComponentesgridView.Appearance.SelectedRow.Options.UseBackColor = true;
            this.ComponentesgridView.Appearance.TopNewRow.BackColor = System.Drawing.Color.White;
            this.ComponentesgridView.Appearance.TopNewRow.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Italic);
            this.ComponentesgridView.Appearance.TopNewRow.Options.UseBackColor = true;
            this.ComponentesgridView.Appearance.TopNewRow.Options.UseFont = true;
            this.ComponentesgridView.Appearance.VertLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.ComponentesgridView.Appearance.VertLine.Options.UseBackColor = true;
            this.ComponentesgridView.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colProductoId,
            this.colComponenteId1,
            this.colNombreComponente,
            this.colCosto,
            this.colUnidadMedidaId2,
            this.colCantidad2,
            this.colImporte,
            this.colEstado});
            this.ComponentesgridView.DetailHeight = 539;
            this.ComponentesgridView.GridControl = this.CategoriaProductogridControl;
            this.ComponentesgridView.Name = "ComponentesgridView";
            this.ComponentesgridView.OptionsCustomization.AllowGroup = false;
            this.ComponentesgridView.OptionsCustomization.AllowQuickHideColumns = false;
            this.ComponentesgridView.OptionsNavigation.AutoFocusNewRow = true;
            this.ComponentesgridView.OptionsNavigation.EnterMoveNextColumn = true;
            this.ComponentesgridView.OptionsPrint.PrintHeader = false;
            this.ComponentesgridView.OptionsView.EnableAppearanceEvenRow = true;
            this.ComponentesgridView.OptionsView.EnableAppearanceOddRow = true;
            this.ComponentesgridView.OptionsView.NewItemRowPosition = DevExpress.XtraGrid.Views.Grid.NewItemRowPosition.Bottom;
            this.ComponentesgridView.OptionsView.RowAutoHeight = true;
            this.ComponentesgridView.OptionsView.ShowFilterPanelMode = DevExpress.XtraGrid.Views.Base.ShowFilterPanelMode.Never;
            this.ComponentesgridView.OptionsView.ShowGroupPanel = false;
            this.ComponentesgridView.InitNewRow += new DevExpress.XtraGrid.Views.Grid.InitNewRowEventHandler(this.gridView_InitNewRow);
            this.ComponentesgridView.ShownEditor += new System.EventHandler(this.ComponentesgridView_ShownEditor);
            this.ComponentesgridView.ValidateRow += new DevExpress.XtraGrid.Views.Base.ValidateRowEventHandler(this.ComponentesgridView_ValidateRow);
            // 
            // colProductoId
            // 
            this.colProductoId.FieldName = "ProductoId";
            this.colProductoId.MinWidth = 34;
            this.colProductoId.Name = "colProductoId";
            this.colProductoId.Width = 125;
            // 
            // colComponenteId1
            // 
            this.colComponenteId1.Caption = "Componente";
            this.colComponenteId1.ColumnEdit = this.ProductorepositoryItemSearchLookUpEdit;
            this.colComponenteId1.FieldName = "ComponenteId";
            this.colComponenteId1.MinWidth = 34;
            this.colComponenteId1.Name = "colComponenteId1";
            this.colComponenteId1.Visible = true;
            this.colComponenteId1.VisibleIndex = 0;
            this.colComponenteId1.Width = 325;
            // 
            // colNombreComponente
            // 
            this.colNombreComponente.Caption = "Nombre";
            this.colNombreComponente.FieldName = "ProductoPrimario.Nombre";
            this.colNombreComponente.MinWidth = 34;
            this.colNombreComponente.Name = "colNombreComponente";
            this.colNombreComponente.OptionsColumn.AllowEdit = false;
            this.colNombreComponente.OptionsColumn.AllowFocus = false;
            this.colNombreComponente.OptionsColumn.TabStop = false;
            this.colNombreComponente.Visible = true;
            this.colNombreComponente.VisibleIndex = 1;
            this.colNombreComponente.Width = 789;
            // 
            // colCosto
            // 
            this.colCosto.AppearanceHeader.Options.UseTextOptions = true;
            this.colCosto.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colCosto.Caption = "Costo";
            this.colCosto.DisplayFormat.FormatString = "#,###,###,##0.00000";
            this.colCosto.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colCosto.FieldName = "ProductoPrimario.PrecioCosto";
            this.colCosto.MinWidth = 34;
            this.colCosto.Name = "colCosto";
            this.colCosto.OptionsColumn.AllowEdit = false;
            this.colCosto.OptionsColumn.AllowFocus = false;
            this.colCosto.OptionsColumn.TabStop = false;
            this.colCosto.ToolTip = "Precio de Costo del Producto";
            this.colCosto.Visible = true;
            this.colCosto.VisibleIndex = 2;
            this.colCosto.Width = 176;
            // 
            // colUnidadMedidaId2
            // 
            this.colUnidadMedidaId2.AppearanceCell.Options.UseTextOptions = true;
            this.colUnidadMedidaId2.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colUnidadMedidaId2.AppearanceHeader.Options.UseTextOptions = true;
            this.colUnidadMedidaId2.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colUnidadMedidaId2.Caption = "U/M";
            this.colUnidadMedidaId2.ColumnEdit = this.UMrepositoryItemLookUpEdit;
            this.colUnidadMedidaId2.FieldName = "UnidadMedidaId";
            this.colUnidadMedidaId2.MinWidth = 34;
            this.colUnidadMedidaId2.Name = "colUnidadMedidaId2";
            this.colUnidadMedidaId2.Visible = true;
            this.colUnidadMedidaId2.VisibleIndex = 3;
            this.colUnidadMedidaId2.Width = 135;
            // 
            // colCantidad2
            // 
            this.colCantidad2.AppearanceHeader.Options.UseTextOptions = true;
            this.colCantidad2.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colCantidad2.ColumnEdit = this.CantidadRepositoryItemCalcEdit;
            this.colCantidad2.DisplayFormat.FormatString = "0.00000";
            this.colCantidad2.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colCantidad2.FieldName = "Cantidad";
            this.colCantidad2.MinWidth = 34;
            this.colCantidad2.Name = "colCantidad2";
            this.colCantidad2.Visible = true;
            this.colCantidad2.VisibleIndex = 4;
            this.colCantidad2.Width = 394;
            // 
            // colImporte
            // 
            this.colImporte.AppearanceHeader.Options.UseTextOptions = true;
            this.colImporte.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colImporte.Caption = "Importe";
            this.colImporte.DisplayFormat.FormatString = "n5";
            this.colImporte.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colImporte.FieldName = "colImporte";
            this.colImporte.MinWidth = 31;
            this.colImporte.Name = "colImporte";
            this.colImporte.OptionsColumn.AllowEdit = false;
            this.colImporte.OptionsColumn.AllowFocus = false;
            this.colImporte.OptionsColumn.ReadOnly = true;
            this.colImporte.OptionsColumn.TabStop = false;
            this.colImporte.UnboundDataType = typeof(decimal);
            this.colImporte.UnboundExpression = "[Cantidad] * [ProductoPrimario.PrecioCosto]";
            this.colImporte.Visible = true;
            this.colImporte.VisibleIndex = 5;
            this.colImporte.Width = 125;
            // 
            // colEstado
            // 
            this.colEstado.AppearanceCell.Options.UseTextOptions = true;
            this.colEstado.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colEstado.AppearanceHeader.Options.UseTextOptions = true;
            this.colEstado.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colEstado.Caption = "Estado";
            this.colEstado.ColumnEdit = this.EstadorepositoryItemLookUpEdit;
            this.colEstado.FieldName = "ProductoPrimario.EstadoRegistro";
            this.colEstado.MinWidth = 34;
            this.colEstado.Name = "colEstado";
            this.colEstado.OptionsColumn.AllowEdit = false;
            this.colEstado.OptionsColumn.AllowFocus = false;
            this.colEstado.OptionsColumn.TabStop = false;
            this.colEstado.Visible = true;
            this.colEstado.VisibleIndex = 6;
            this.colEstado.Width = 174;
            // 
            // gridView1
            // 
            this.gridView1.GridControl = this.CategoriaProductogridControl;
            this.gridView1.Name = "gridView1";
            // 
            // ImprimirExcelButton
            // 
            this.ImprimirExcelButton.Dock = System.Windows.Forms.DockStyle.Right;
            this.ImprimirExcelButton.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ImprimirExcelButton.Image = global::Caja.Properties.Resources.print_24x24;
            this.ImprimirExcelButton.Location = new System.Drawing.Point(1005, 2);
            this.ImprimirExcelButton.Margin = new System.Windows.Forms.Padding(5250, 5250, 5250, 5250);
            this.ImprimirExcelButton.MaximumSize = new System.Drawing.Size(2195, 858);
            this.ImprimirExcelButton.Name = "ImprimirExcelButton";
            // 
            // 
            // 
            this.ImprimirExcelButton.RootElement.MaxSize = new System.Drawing.Size(2195, 858);
            this.ImprimirExcelButton.Size = new System.Drawing.Size(182, 47);
            this.ImprimirExcelButton.TabIndex = 5;
            this.ImprimirExcelButton.Tag = "CategoriaProductogridControl";
            this.ImprimirExcelButton.Text = "Imprimir";
            this.ImprimirExcelButton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.ImprimirExcelButton.Click += new System.EventHandler(this.ImprimirExcelButton_Click);
            // 
            // FiltroSC
            // 
            this.FiltroSC.Location = new System.Drawing.Point(12, 11);
            this.FiltroSC.Margin = new System.Windows.Forms.Padding(185);
            this.FiltroSC.Name = "FiltroSC";
            this.FiltroSC.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 12F);
            this.FiltroSC.Properties.Appearance.Options.UseFont = true;
            this.FiltroSC.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Repository.ClearButton("", 20, true, true, editorButtonImageOptions1, false, new DevExpress.Utils.KeyShortcut(System.Windows.Forms.Keys.None), serializableAppearanceObject1, "", null, null, true),
            new DevExpress.XtraEditors.Repository.SearchButton("", 20, true, true, editorButtonImageOptions2, false, new DevExpress.Utils.KeyShortcut(System.Windows.Forms.Keys.None), serializableAppearanceObject2, "", null, null, true)});
            this.FiltroSC.Properties.NullValuePrompt = "Teclee parte del Código o Nombre del Producto para filtrar...";
            this.FiltroSC.Size = new System.Drawing.Size(701, 30);
            this.FiltroSC.TabIndex = 1;
            this.FiltroSC.ToolTip = "Buscar producto por Código o Nombre";
            this.FiltroSC.Validated += new System.EventHandler(this.FiltroSC_Validated);
            // 
            // panelControl1
            // 
            this.panelControl1.Controls.Add(this.FiltroSC);
            this.panelControl1.Controls.Add(this.ImprimirExcelButton);
            this.panelControl1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelControl1.Location = new System.Drawing.Point(0, 0);
            this.panelControl1.Name = "panelControl1";
            this.panelControl1.Size = new System.Drawing.Size(1189, 51);
            this.panelControl1.TabIndex = 6;
            // 
            // Productos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1189, 595);
            this.Controls.Add(this.panelControl1);
            this.Controls.Add(this.CategoriaProductogridControl);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Productos";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Productos";
            this.Load += new System.EventHandler(this.Productos_Load);
            ((System.ComponentModel.ISupportInitialize)(this.ProductogridView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.CodigoRepositoryItemTextEdit)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Len50repositoryItemTextEdit)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Len25repositoryItemTextEdit)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.UMrepositoryItemLookUpEdit)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.unidadMedidaBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.CostoRrepositoryItemCalcEdit)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PrecioVentaRepositoryItemCalcEdit)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemCheckEdit1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemImageEdit1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemMemoExEdit1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.EstadorepositoryItemLookUpEdit)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.EnumeradoEstadobindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.CategoriaProductogridControl)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.categoriaBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.CategoriagridView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemPictureEdit2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.OrdenrepositoryItemSpinEdit)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ArearepositoryItemLookUpEdit)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.areaBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ProductorepositoryItemSearchLookUpEdit)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.productoBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemSearchLookUpEdit1View)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.CantidadRepositoryItemCalcEdit)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ComponentesgridView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ImprimirExcelButton)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.FiltroSC.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl1)).EndInit();
            this.panelControl1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.BindingSource EnumeradoEstadobindingSource;
        private System.Windows.Forms.BindingSource categoriaBindingSource;
        private System.Windows.Forms.BindingSource unidadMedidaBindingSource;
        private System.Windows.Forms.BindingSource productoBindingSource;
        private System.Windows.Forms.BindingSource areaBindingSource;
        private Telerik.WinControls.UI.RadButton ImprimirExcelButton;
        private DevExpress.XtraEditors.SearchControl FiltroSC;
        private CajaGridControl CategoriaProductogridControl;
        private DevExpress.XtraGrid.Views.Grid.GridView ProductogridView;
        private DevExpress.XtraGrid.Columns.GridColumn colCategoriaId;
        private DevExpress.XtraGrid.Columns.GridColumn colCodigo;
        private DevExpress.XtraEditors.Repository.RepositoryItemTextEdit CodigoRepositoryItemTextEdit;
        private DevExpress.XtraGrid.Columns.GridColumn colNombreProducto;
        private DevExpress.XtraEditors.Repository.RepositoryItemTextEdit Len50repositoryItemTextEdit;
        private DevExpress.XtraGrid.Columns.GridColumn colAbreviatura;
        private DevExpress.XtraEditors.Repository.RepositoryItemTextEdit Len25repositoryItemTextEdit;
        private DevExpress.XtraGrid.Columns.GridColumn colUnidadMedidaId;
        private DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit UMrepositoryItemLookUpEdit;
        private DevExpress.XtraGrid.Columns.GridColumn colPrecioCosto;
        private DevExpress.XtraEditors.Repository.RepositoryItemCalcEdit CostoRrepositoryItemCalcEdit;
        private DevExpress.XtraGrid.Columns.GridColumn colPrecioVenta;
        private DevExpress.XtraEditors.Repository.RepositoryItemCalcEdit PrecioVentaRepositoryItemCalcEdit;
        private DevExpress.XtraGrid.Columns.GridColumn colTopado;
        private DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit repositoryItemCheckEdit1;
        private DevExpress.XtraGrid.Columns.GridColumn colNoInventariado;
        private DevExpress.XtraGrid.Columns.GridColumn colParaLaVenta;
        private DevExpress.XtraGrid.Columns.GridColumn colMuestraTeclaCaliente;
        private DevExpress.XtraGrid.Columns.GridColumn colCostoxPeso;
        private DevExpress.XtraGrid.Columns.GridColumn colEstadoRegistro1;
        private DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit EstadorepositoryItemLookUpEdit;
        private DevExpress.XtraGrid.Views.Grid.GridView ComponentesgridView;
        private DevExpress.XtraGrid.Columns.GridColumn colProductoId;
        private DevExpress.XtraGrid.Columns.GridColumn colComponenteId1;
        private RepositoryItemDLSearchLookUpEdit ProductorepositoryItemSearchLookUpEdit;
        private DevExpress.XtraGrid.Views.Grid.GridView repositoryItemSearchLookUpEdit1View;
        private DevExpress.XtraGrid.Columns.GridColumn colCodigo1;
        private DevExpress.XtraGrid.Columns.GridColumn colNombre2;
        private DevExpress.XtraGrid.Columns.GridColumn colUM;
        private DevExpress.XtraGrid.Columns.GridColumn colPrecioCosto1;
        private DevExpress.XtraGrid.Columns.GridColumn colNombreComponente;
        private DevExpress.XtraGrid.Columns.GridColumn colCosto;
        private DevExpress.XtraGrid.Columns.GridColumn colUnidadMedidaId2;
        private DevExpress.XtraGrid.Columns.GridColumn colCantidad2;
        private DevExpress.XtraEditors.Repository.RepositoryItemCalcEdit CantidadRepositoryItemCalcEdit;
        private DevExpress.XtraGrid.Columns.GridColumn colImporte;
        private DevExpress.XtraGrid.Columns.GridColumn colEstado;
        private DevExpress.XtraGrid.Views.Grid.GridView CategoriagridView;
        private DevExpress.XtraGrid.Columns.GridColumn colCategoriaCategoriaId;
        private DevExpress.XtraGrid.Columns.GridColumn colNombre;
        private DevExpress.XtraGrid.Columns.GridColumn colDescripcion;
        private DevExpress.XtraGrid.Columns.GridColumn colImagen;
        private DevExpress.XtraEditors.Repository.RepositoryItemPictureEdit repositoryItemPictureEdit2;
        private DevExpress.XtraGrid.Columns.GridColumn colOrdenMenu;
        private DevExpress.XtraEditors.Repository.RepositoryItemSpinEdit OrdenrepositoryItemSpinEdit;
        private DevExpress.XtraGrid.Columns.GridColumn colEstadoRegistro;
        private DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit ArearepositoryItemLookUpEdit;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView1;
        private DevExpress.XtraEditors.PanelControl panelControl1;
        private DevExpress.XtraGrid.Columns.GridColumn colImagenProducto;
        private DevExpress.XtraEditors.Repository.RepositoryItemImageEdit repositoryItemImageEdit1;
        private DevExpress.XtraGrid.Columns.GridColumn gridColumnDescripcion;
        private DevExpress.XtraEditors.Repository.RepositoryItemMemoExEdit repositoryItemMemoExEdit1;
        private DevExpress.XtraGrid.Columns.GridColumn colCodigoEAN;
    }
}