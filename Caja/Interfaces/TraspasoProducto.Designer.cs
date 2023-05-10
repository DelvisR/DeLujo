using Caja.Controles;
using CajaComun.Datos;

namespace Caja.Interfaces
    {
    partial class TraspasoProducto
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
            DevExpress.XtraEditors.Controls.EditorButtonImageOptions editorButtonImageOptions1 = new DevExpress.XtraEditors.Controls.EditorButtonImageOptions();
            DevExpress.Utils.SerializableAppearanceObject serializableAppearanceObject1 = new DevExpress.Utils.SerializableAppearanceObject();
            DevExpress.Utils.SerializableAppearanceObject serializableAppearanceObject2 = new DevExpress.Utils.SerializableAppearanceObject();
            DevExpress.Utils.SerializableAppearanceObject serializableAppearanceObject3 = new DevExpress.Utils.SerializableAppearanceObject();
            DevExpress.Utils.SerializableAppearanceObject serializableAppearanceObject4 = new DevExpress.Utils.SerializableAppearanceObject();
            DevExpress.XtraGrid.GridLevelNode gridLevelNode1 = new DevExpress.XtraGrid.GridLevelNode();
            this.DetallegridView = new DevExpress.XtraGrid.Views.BandedGrid.AdvBandedGridView();
            this.gridBand1 = new DevExpress.XtraGrid.Views.BandedGrid.GridBand();
            this.colProducto = new DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn();
            this.ProductoItemSearchLookUpEdit = new Caja.Controles.RepositoryItemDLSearchLookUpEdit();
            this.productoBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.Producto = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colCodigo1 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colNombre1 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colUnidadMedida = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colPrecioCosto2 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colPrecioVenta1 = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colProductoDestino = new DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn();
            this.gridBand3 = new DevExpress.XtraGrid.Views.BandedGrid.GridBand();
            this.colDescripicion = new DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn();
            this.colDescripcionDestino = new DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn();
            this.gridBand4 = new DevExpress.XtraGrid.Views.BandedGrid.GridBand();
            this.colUM = new DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn();
            this.colUMDestino = new DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn();
            this.gridBand5 = new DevExpress.XtraGrid.Views.BandedGrid.GridBand();
            this.colPrecioCosto = new DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn();
            this.colPrecioCostoDestino = new DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn();
            this.gridBand2 = new DevExpress.XtraGrid.Views.BandedGrid.GridBand();
            this.colCantidad = new DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn();
            this.Decimal15_5RepositoryItemCalcEdit = new DevExpress.XtraEditors.Repository.RepositoryItemCalcEdit();
            this.colCantidadDestino = new DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn();
            this.gridBand6 = new DevExpress.XtraGrid.Views.BandedGrid.GridBand();
            this.colImporteCosto = new DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn();
            this.colArea = new DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn();
            this.colImporteCostoDestino = new DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn();
            this.gridBand7 = new DevExpress.XtraGrid.Views.BandedGrid.GridBand();
            this.colBorrar = new DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn();
            this.BorrarRepositoryItemButtonEdit = new DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit();
            this.colAreaSolicitud = new DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn();
            this.colFechaCreado1 = new DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn();
            this.colCosto = new DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn();
            this.colCostoAnterior = new DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn();
            this.MovimientoGridControl = new Caja.Controles.CajaGridControl();
            this.movimientoBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.MovGridView = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colNoMovimiento = new DevExpress.XtraGrid.Columns.GridColumn();
            this.Len50RepositoryItemTextEdit = new DevExpress.XtraEditors.Repository.RepositoryItemTextEdit();
            this.colMovimiento = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colDocumento = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colEnvia = new DevExpress.XtraGrid.Columns.GridColumn();
            this.EnviaRecibeRepositoryItemLookUpEdit = new DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit();
            this.areaBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.colRecibe = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colFecha = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colNota = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colTurnoId = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colMovimientoId = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colFechaCreado = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colCaja = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colTotal = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colEstadoRegistro = new DevExpress.XtraGrid.Columns.GridColumn();
            this.EnumeradoEstadobindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.roundRectShapeForm = new Telerik.WinControls.RoundRectShape(this.components);
            this.radPanel4 = new Telerik.WinControls.UI.RadPanel();
            this.ConfirmarButton = new Telerik.WinControls.UI.RadButton();
            ((System.ComponentModel.ISupportInitialize)(this.DetallegridView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ProductoItemSearchLookUpEdit)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.productoBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Producto)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Decimal15_5RepositoryItemCalcEdit)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.BorrarRepositoryItemButtonEdit)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.MovimientoGridControl)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.movimientoBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.MovGridView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Len50RepositoryItemTextEdit)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.EnviaRecibeRepositoryItemLookUpEdit)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.areaBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.EnumeradoEstadobindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.radPanel4)).BeginInit();
            this.radPanel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ConfirmarButton)).BeginInit();
            this.SuspendLayout();
            // 
            // DetallegridView
            // 
            this.DetallegridView.Appearance.BandPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.DetallegridView.Appearance.BandPanel.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.DetallegridView.Appearance.BandPanel.Font = new System.Drawing.Font("Tahoma", 12F);
            this.DetallegridView.Appearance.BandPanel.ForeColor = System.Drawing.Color.Black;
            this.DetallegridView.Appearance.BandPanel.Options.UseBackColor = true;
            this.DetallegridView.Appearance.BandPanel.Options.UseBorderColor = true;
            this.DetallegridView.Appearance.BandPanel.Options.UseFont = true;
            this.DetallegridView.Appearance.BandPanel.Options.UseForeColor = true;
            this.DetallegridView.Appearance.BandPanelBackground.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.DetallegridView.Appearance.BandPanelBackground.BackColor2 = System.Drawing.Color.White;
            this.DetallegridView.Appearance.BandPanelBackground.BorderColor = System.Drawing.Color.White;
            this.DetallegridView.Appearance.BandPanelBackground.Options.UseBackColor = true;
            this.DetallegridView.Appearance.BandPanelBackground.Options.UseBorderColor = true;
            this.DetallegridView.Appearance.ColumnFilterButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.DetallegridView.Appearance.ColumnFilterButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.DetallegridView.Appearance.ColumnFilterButton.ForeColor = System.Drawing.Color.Black;
            this.DetallegridView.Appearance.ColumnFilterButton.Options.UseBackColor = true;
            this.DetallegridView.Appearance.ColumnFilterButton.Options.UseBorderColor = true;
            this.DetallegridView.Appearance.ColumnFilterButton.Options.UseForeColor = true;
            this.DetallegridView.Appearance.ColumnFilterButtonActive.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(240)))), ((int)(((byte)(163)))));
            this.DetallegridView.Appearance.ColumnFilterButtonActive.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(240)))), ((int)(((byte)(163)))));
            this.DetallegridView.Appearance.ColumnFilterButtonActive.ForeColor = System.Drawing.Color.Black;
            this.DetallegridView.Appearance.ColumnFilterButtonActive.Options.UseBackColor = true;
            this.DetallegridView.Appearance.ColumnFilterButtonActive.Options.UseBorderColor = true;
            this.DetallegridView.Appearance.ColumnFilterButtonActive.Options.UseForeColor = true;
            this.DetallegridView.Appearance.Empty.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.DetallegridView.Appearance.Empty.BackColor2 = System.Drawing.Color.White;
            this.DetallegridView.Appearance.Empty.Options.UseBackColor = true;
            this.DetallegridView.Appearance.EvenRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(173)))));
            this.DetallegridView.Appearance.EvenRow.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(173)))));
            this.DetallegridView.Appearance.EvenRow.ForeColor = System.Drawing.Color.Black;
            this.DetallegridView.Appearance.EvenRow.Options.UseBackColor = true;
            this.DetallegridView.Appearance.EvenRow.Options.UseBorderColor = true;
            this.DetallegridView.Appearance.EvenRow.Options.UseForeColor = true;
            this.DetallegridView.Appearance.FilterCloseButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.DetallegridView.Appearance.FilterCloseButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.DetallegridView.Appearance.FilterCloseButton.ForeColor = System.Drawing.Color.Black;
            this.DetallegridView.Appearance.FilterCloseButton.Options.UseBackColor = true;
            this.DetallegridView.Appearance.FilterCloseButton.Options.UseBorderColor = true;
            this.DetallegridView.Appearance.FilterCloseButton.Options.UseForeColor = true;
            this.DetallegridView.Appearance.FilterPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.DetallegridView.Appearance.FilterPanel.BackColor2 = System.Drawing.Color.White;
            this.DetallegridView.Appearance.FilterPanel.ForeColor = System.Drawing.Color.Black;
            this.DetallegridView.Appearance.FilterPanel.Options.UseBackColor = true;
            this.DetallegridView.Appearance.FilterPanel.Options.UseForeColor = true;
            this.DetallegridView.Appearance.FixedLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(159)))), ((int)(((byte)(69)))));
            this.DetallegridView.Appearance.FixedLine.Options.UseBackColor = true;
            this.DetallegridView.Appearance.FocusedCell.BackColor = System.Drawing.Color.White;
            this.DetallegridView.Appearance.FocusedCell.ForeColor = System.Drawing.Color.Black;
            this.DetallegridView.Appearance.FocusedCell.Options.UseBackColor = true;
            this.DetallegridView.Appearance.FocusedCell.Options.UseForeColor = true;
            this.DetallegridView.Appearance.FocusedRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(129)))), ((int)(((byte)(152)))), ((int)(((byte)(49)))));
            this.DetallegridView.Appearance.FocusedRow.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(144)))), ((int)(((byte)(167)))), ((int)(((byte)(62)))));
            this.DetallegridView.Appearance.FocusedRow.Font = new System.Drawing.Font("Tahoma", 12F);
            this.DetallegridView.Appearance.FocusedRow.ForeColor = System.Drawing.Color.White;
            this.DetallegridView.Appearance.FocusedRow.Options.UseBackColor = true;
            this.DetallegridView.Appearance.FocusedRow.Options.UseBorderColor = true;
            this.DetallegridView.Appearance.FocusedRow.Options.UseFont = true;
            this.DetallegridView.Appearance.FocusedRow.Options.UseForeColor = true;
            this.DetallegridView.Appearance.FooterPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.DetallegridView.Appearance.FooterPanel.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.DetallegridView.Appearance.FooterPanel.ForeColor = System.Drawing.Color.Black;
            this.DetallegridView.Appearance.FooterPanel.Options.UseBackColor = true;
            this.DetallegridView.Appearance.FooterPanel.Options.UseBorderColor = true;
            this.DetallegridView.Appearance.FooterPanel.Options.UseForeColor = true;
            this.DetallegridView.Appearance.GroupButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.DetallegridView.Appearance.GroupButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.DetallegridView.Appearance.GroupButton.ForeColor = System.Drawing.Color.Black;
            this.DetallegridView.Appearance.GroupButton.Options.UseBackColor = true;
            this.DetallegridView.Appearance.GroupButton.Options.UseBorderColor = true;
            this.DetallegridView.Appearance.GroupButton.Options.UseForeColor = true;
            this.DetallegridView.Appearance.GroupFooter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.DetallegridView.Appearance.GroupFooter.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.DetallegridView.Appearance.GroupFooter.ForeColor = System.Drawing.Color.Black;
            this.DetallegridView.Appearance.GroupFooter.Options.UseBackColor = true;
            this.DetallegridView.Appearance.GroupFooter.Options.UseBorderColor = true;
            this.DetallegridView.Appearance.GroupFooter.Options.UseForeColor = true;
            this.DetallegridView.Appearance.GroupPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.DetallegridView.Appearance.GroupPanel.BackColor2 = System.Drawing.Color.White;
            this.DetallegridView.Appearance.GroupPanel.ForeColor = System.Drawing.Color.Black;
            this.DetallegridView.Appearance.GroupPanel.Options.UseBackColor = true;
            this.DetallegridView.Appearance.GroupPanel.Options.UseForeColor = true;
            this.DetallegridView.Appearance.GroupRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.DetallegridView.Appearance.GroupRow.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.DetallegridView.Appearance.GroupRow.ForeColor = System.Drawing.Color.Black;
            this.DetallegridView.Appearance.GroupRow.Options.UseBackColor = true;
            this.DetallegridView.Appearance.GroupRow.Options.UseBorderColor = true;
            this.DetallegridView.Appearance.GroupRow.Options.UseForeColor = true;
            this.DetallegridView.Appearance.HeaderPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(214)))), ((int)(((byte)(115)))));
            this.DetallegridView.Appearance.HeaderPanel.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(214)))), ((int)(((byte)(115)))));
            this.DetallegridView.Appearance.HeaderPanel.Font = new System.Drawing.Font("Tahoma", 12F);
            this.DetallegridView.Appearance.HeaderPanel.ForeColor = System.Drawing.Color.Black;
            this.DetallegridView.Appearance.HeaderPanel.Options.UseBackColor = true;
            this.DetallegridView.Appearance.HeaderPanel.Options.UseBorderColor = true;
            this.DetallegridView.Appearance.HeaderPanel.Options.UseFont = true;
            this.DetallegridView.Appearance.HeaderPanel.Options.UseForeColor = true;
            this.DetallegridView.Appearance.HeaderPanelBackground.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.DetallegridView.Appearance.HeaderPanelBackground.BackColor2 = System.Drawing.Color.White;
            this.DetallegridView.Appearance.HeaderPanelBackground.Options.UseBackColor = true;
            this.DetallegridView.Appearance.HideSelectionRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(176)))), ((int)(((byte)(84)))));
            this.DetallegridView.Appearance.HideSelectionRow.ForeColor = System.Drawing.Color.White;
            this.DetallegridView.Appearance.HideSelectionRow.Options.UseBackColor = true;
            this.DetallegridView.Appearance.HideSelectionRow.Options.UseForeColor = true;
            this.DetallegridView.Appearance.HorzLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.DetallegridView.Appearance.HorzLine.Options.UseBackColor = true;
            this.DetallegridView.Appearance.OddRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(240)))), ((int)(((byte)(163)))));
            this.DetallegridView.Appearance.OddRow.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(240)))), ((int)(((byte)(163)))));
            this.DetallegridView.Appearance.OddRow.ForeColor = System.Drawing.Color.Black;
            this.DetallegridView.Appearance.OddRow.Options.UseBackColor = true;
            this.DetallegridView.Appearance.OddRow.Options.UseBorderColor = true;
            this.DetallegridView.Appearance.OddRow.Options.UseForeColor = true;
            this.DetallegridView.Appearance.Preview.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(255)))), ((int)(((byte)(220)))));
            this.DetallegridView.Appearance.Preview.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(255)))), ((int)(((byte)(220)))));
            this.DetallegridView.Appearance.Preview.Font = new System.Drawing.Font("Verdana", 7.5F);
            this.DetallegridView.Appearance.Preview.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(157)))), ((int)(((byte)(177)))), ((int)(((byte)(90)))));
            this.DetallegridView.Appearance.Preview.Options.UseBackColor = true;
            this.DetallegridView.Appearance.Preview.Options.UseBorderColor = true;
            this.DetallegridView.Appearance.Preview.Options.UseFont = true;
            this.DetallegridView.Appearance.Preview.Options.UseForeColor = true;
            this.DetallegridView.Appearance.Row.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(173)))));
            this.DetallegridView.Appearance.Row.Font = new System.Drawing.Font("Tahoma", 12F);
            this.DetallegridView.Appearance.Row.ForeColor = System.Drawing.Color.Black;
            this.DetallegridView.Appearance.Row.Options.UseBackColor = true;
            this.DetallegridView.Appearance.Row.Options.UseFont = true;
            this.DetallegridView.Appearance.Row.Options.UseForeColor = true;
            this.DetallegridView.Appearance.RowSeparator.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.DetallegridView.Appearance.RowSeparator.BackColor2 = System.Drawing.Color.White;
            this.DetallegridView.Appearance.RowSeparator.Options.UseBackColor = true;
            this.DetallegridView.Appearance.SelectedRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(144)))), ((int)(((byte)(167)))), ((int)(((byte)(62)))));
            this.DetallegridView.Appearance.SelectedRow.Options.UseBackColor = true;
            this.DetallegridView.Appearance.TopNewRow.BackColor = System.Drawing.Color.White;
            this.DetallegridView.Appearance.TopNewRow.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Italic);
            this.DetallegridView.Appearance.TopNewRow.Options.UseBackColor = true;
            this.DetallegridView.Appearance.TopNewRow.Options.UseFont = true;
            this.DetallegridView.Appearance.VertLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.DetallegridView.Appearance.VertLine.Options.UseBackColor = true;
            this.DetallegridView.Bands.AddRange(new DevExpress.XtraGrid.Views.BandedGrid.GridBand[] {
            this.gridBand1,
            this.gridBand3,
            this.gridBand4,
            this.gridBand5,
            this.gridBand2,
            this.gridBand6,
            this.gridBand7});
            this.DetallegridView.Columns.AddRange(new DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn[] {
            this.colProducto,
            this.colProductoDestino,
            this.colDescripicion,
            this.colDescripcionDestino,
            this.colUM,
            this.colUMDestino,
            this.colPrecioCosto,
            this.colPrecioCostoDestino,
            this.colCantidad,
            this.colCantidadDestino,
            this.colImporteCosto,
            this.colImporteCostoDestino,
            this.colArea,
            this.colAreaSolicitud,
            this.colFechaCreado1,
            this.colBorrar,
            this.colCosto,
            this.colCostoAnterior});
            this.DetallegridView.DetailHeight = 431;
            this.DetallegridView.GridControl = this.MovimientoGridControl;
            this.DetallegridView.Name = "DetallegridView";
            this.DetallegridView.NewItemRowText = "Agregar Producto";
            this.DetallegridView.OptionsBehavior.AllowAddRows = DevExpress.Utils.DefaultBoolean.True;
            this.DetallegridView.OptionsBehavior.AllowDeleteRows = DevExpress.Utils.DefaultBoolean.True;
            this.DetallegridView.OptionsCustomization.AllowBandMoving = false;
            this.DetallegridView.OptionsCustomization.AllowGroup = false;
            this.DetallegridView.OptionsCustomization.AllowQuickHideColumns = false;
            this.DetallegridView.OptionsMenu.EnableColumnMenu = false;
            this.DetallegridView.OptionsNavigation.EnterMoveNextColumn = true;
            this.DetallegridView.OptionsSelection.InvertSelection = true;
            this.DetallegridView.OptionsView.ColumnAutoWidth = true;
            this.DetallegridView.OptionsView.EnableAppearanceEvenRow = true;
            this.DetallegridView.OptionsView.EnableAppearanceOddRow = true;
            this.DetallegridView.OptionsView.NewItemRowPosition = DevExpress.XtraGrid.Views.Grid.NewItemRowPosition.Top;
            this.DetallegridView.OptionsView.ShowButtonMode = DevExpress.XtraGrid.Views.Base.ShowButtonModeEnum.ShowOnlyInEditor;
            this.DetallegridView.OptionsView.ShowColumnHeaders = false;
            this.DetallegridView.OptionsView.ShowGroupPanel = false;
            this.DetallegridView.RowSeparatorHeight = 1;
            this.DetallegridView.SortInfo.AddRange(new DevExpress.XtraGrid.Columns.GridColumnSortInfo[] {
            new DevExpress.XtraGrid.Columns.GridColumnSortInfo(this.colFechaCreado1, DevExpress.Data.ColumnSortOrder.Descending)});
            this.DetallegridView.InitNewRow += new DevExpress.XtraGrid.Views.Grid.InitNewRowEventHandler(this.DetallegridView_InitNewRow);
            this.DetallegridView.ShownEditor += new System.EventHandler(this.DetallegridView_ShownEditor);
            this.DetallegridView.ValidateRow += new DevExpress.XtraGrid.Views.Base.ValidateRowEventHandler(this.DetallegridView_ValidateRow);
            this.DetallegridView.ValidatingEditor += new DevExpress.XtraEditors.Controls.BaseContainerValidateEditorEventHandler(this.DetallegridView_ValidatingEditor);
            // 
            // gridBand1
            // 
            this.gridBand1.AppearanceHeader.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold);
            this.gridBand1.AppearanceHeader.Options.UseFont = true;
            this.gridBand1.Caption = "Producto Orígen/Destino";
            this.gridBand1.Columns.Add(this.colProducto);
            this.gridBand1.Columns.Add(this.colProductoDestino);
            this.gridBand1.MinWidth = 13;
            this.gridBand1.Name = "gridBand1";
            this.gridBand1.OptionsBand.FixedWidth = true;
            this.gridBand1.OptionsBand.ShowInCustomizationForm = false;
            this.gridBand1.ToolTip = "Producto que se envía/recibe";
            this.gridBand1.VisibleIndex = 0;
            this.gridBand1.Width = 249;
            // 
            // colProducto
            // 
            this.colProducto.AppearanceHeader.Font = new System.Drawing.Font("Tahoma", 12F);
            this.colProducto.AppearanceHeader.Options.UseFont = true;
            this.colProducto.Caption = "Orígen";
            this.colProducto.ColumnEdit = this.ProductoItemSearchLookUpEdit;
            this.colProducto.FieldName = "ProductoId";
            this.colProducto.MinWidth = 27;
            this.colProducto.Name = "colProducto";
            this.colProducto.Visible = true;
            this.colProducto.Width = 249;
            // 
            // ProductoItemSearchLookUpEdit
            // 
            this.ProductoItemSearchLookUpEdit.AppearanceDropDown.Font = new System.Drawing.Font("Tahoma", 12F);
            this.ProductoItemSearchLookUpEdit.AppearanceDropDown.Options.UseFont = true;
            this.ProductoItemSearchLookUpEdit.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup;
            this.ProductoItemSearchLookUpEdit.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.ProductoItemSearchLookUpEdit.DataSource = this.productoBindingSource;
            this.ProductoItemSearchLookUpEdit.DisplayMember = "Codigo";
            this.ProductoItemSearchLookUpEdit.Name = "ProductoItemSearchLookUpEdit";
            this.ProductoItemSearchLookUpEdit.NullText = "";
            this.ProductoItemSearchLookUpEdit.PopupView = this.Producto;
            this.ProductoItemSearchLookUpEdit.ShowFooter = false;
            this.ProductoItemSearchLookUpEdit.ValueMember = "ProductoId";
            this.ProductoItemSearchLookUpEdit.EditValueChanged += new System.EventHandler(this.ProductoItemSearchLookUpEdit_EditValueChanged);
            // 
            // productoBindingSource
            // 
            this.productoBindingSource.DataSource = typeof(CajaComun.Datos.Producto);
            // 
            // Producto
            // 
            this.Producto.Appearance.FilterPanel.Font = new System.Drawing.Font("Tahoma", 12F);
            this.Producto.Appearance.FilterPanel.Options.UseFont = true;
            this.Producto.Appearance.FocusedRow.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Producto.Appearance.FocusedRow.Options.UseFont = true;
            this.Producto.Appearance.FooterPanel.Font = new System.Drawing.Font("Tahoma", 12F);
            this.Producto.Appearance.FooterPanel.Options.UseFont = true;
            this.Producto.Appearance.HeaderPanel.Font = new System.Drawing.Font("Tahoma", 12F);
            this.Producto.Appearance.HeaderPanel.Options.UseFont = true;
            this.Producto.Appearance.Row.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Producto.Appearance.Row.Options.UseFont = true;
            this.Producto.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colCodigo1,
            this.colNombre1,
            this.colUnidadMedida,
            this.colPrecioCosto2,
            this.colPrecioVenta1});
            this.Producto.DetailHeight = 431;
            this.Producto.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
            this.Producto.Name = "Producto";
            this.Producto.OptionsBehavior.AutoUpdateTotalSummary = false;
            this.Producto.OptionsNavigation.UseTabKey = false;
            this.Producto.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.Producto.OptionsSelection.InvertSelection = true;
            this.Producto.OptionsView.ShowGroupPanel = false;
            this.Producto.PreviewFieldName = "Nombre";
            // 
            // colCodigo1
            // 
            this.colCodigo1.FieldName = "Codigo";
            this.colCodigo1.MinWidth = 27;
            this.colCodigo1.Name = "colCodigo1";
            this.colCodigo1.Visible = true;
            this.colCodigo1.VisibleIndex = 0;
            this.colCodigo1.Width = 100;
            // 
            // colNombre1
            // 
            this.colNombre1.FieldName = "Nombre";
            this.colNombre1.MinWidth = 27;
            this.colNombre1.Name = "colNombre1";
            this.colNombre1.Visible = true;
            this.colNombre1.VisibleIndex = 1;
            this.colNombre1.Width = 100;
            // 
            // colUnidadMedida
            // 
            this.colUnidadMedida.AppearanceCell.Options.UseTextOptions = true;
            this.colUnidadMedida.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colUnidadMedida.AppearanceHeader.Options.UseTextOptions = true;
            this.colUnidadMedida.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colUnidadMedida.Caption = "U/M";
            this.colUnidadMedida.FieldName = "UnidadMedida.Abreviatura";
            this.colUnidadMedida.MinWidth = 27;
            this.colUnidadMedida.Name = "colUnidadMedida";
            this.colUnidadMedida.Visible = true;
            this.colUnidadMedida.VisibleIndex = 2;
            this.colUnidadMedida.Width = 100;
            // 
            // colPrecioCosto2
            // 
            this.colPrecioCosto2.FieldName = "PrecioCosto";
            this.colPrecioCosto2.MinWidth = 27;
            this.colPrecioCosto2.Name = "colPrecioCosto2";
            this.colPrecioCosto2.Visible = true;
            this.colPrecioCosto2.VisibleIndex = 3;
            this.colPrecioCosto2.Width = 100;
            // 
            // colPrecioVenta1
            // 
            this.colPrecioVenta1.FieldName = "PrecioVenta";
            this.colPrecioVenta1.MinWidth = 27;
            this.colPrecioVenta1.Name = "colPrecioVenta1";
            this.colPrecioVenta1.Visible = true;
            this.colPrecioVenta1.VisibleIndex = 4;
            this.colPrecioVenta1.Width = 100;
            // 
            // colProductoDestino
            // 
            this.colProductoDestino.AppearanceHeader.Font = new System.Drawing.Font("Tahoma", 12F);
            this.colProductoDestino.AppearanceHeader.Options.UseFont = true;
            this.colProductoDestino.Caption = "Destino";
            this.colProductoDestino.ColumnEdit = this.ProductoItemSearchLookUpEdit;
            this.colProductoDestino.FieldName = "ProductoDestinoId";
            this.colProductoDestino.MinWidth = 27;
            this.colProductoDestino.Name = "colProductoDestino";
            this.colProductoDestino.RowIndex = 1;
            this.colProductoDestino.Visible = true;
            this.colProductoDestino.Width = 249;
            // 
            // gridBand3
            // 
            this.gridBand3.AppearanceHeader.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold);
            this.gridBand3.AppearanceHeader.Options.UseFont = true;
            this.gridBand3.Caption = "Descripción";
            this.gridBand3.Columns.Add(this.colDescripicion);
            this.gridBand3.Columns.Add(this.colDescripcionDestino);
            this.gridBand3.MinWidth = 13;
            this.gridBand3.Name = "gridBand3";
            this.gridBand3.OptionsBand.ShowInCustomizationForm = false;
            this.gridBand3.ToolTip = "Nombre del Producto";
            this.gridBand3.VisibleIndex = 1;
            this.gridBand3.Width = 807;
            // 
            // colDescripicion
            // 
            this.colDescripicion.Caption = "Descripción";
            this.colDescripicion.FieldName = "Producto.Nombre";
            this.colDescripicion.MinWidth = 27;
            this.colDescripicion.Name = "colDescripicion";
            this.colDescripicion.OptionsColumn.AllowEdit = false;
            this.colDescripicion.OptionsColumn.AllowFocus = false;
            this.colDescripicion.OptionsColumn.ReadOnly = true;
            this.colDescripicion.OptionsColumn.TabStop = false;
            this.colDescripicion.Visible = true;
            this.colDescripicion.Width = 807;
            // 
            // colDescripcionDestino
            // 
            this.colDescripcionDestino.Caption = "Descripción Destino";
            this.colDescripcionDestino.FieldName = "ProductoDestino.Nombre";
            this.colDescripcionDestino.MinWidth = 27;
            this.colDescripcionDestino.Name = "colDescripcionDestino";
            this.colDescripcionDestino.OptionsColumn.AllowEdit = false;
            this.colDescripcionDestino.OptionsColumn.AllowFocus = false;
            this.colDescripcionDestino.OptionsColumn.ReadOnly = true;
            this.colDescripcionDestino.OptionsColumn.TabStop = false;
            this.colDescripcionDestino.RowIndex = 1;
            this.colDescripcionDestino.Visible = true;
            this.colDescripcionDestino.Width = 807;
            // 
            // gridBand4
            // 
            this.gridBand4.AppearanceHeader.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold);
            this.gridBand4.AppearanceHeader.Options.UseFont = true;
            this.gridBand4.AppearanceHeader.Options.UseTextOptions = true;
            this.gridBand4.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.gridBand4.Caption = "U/M";
            this.gridBand4.Columns.Add(this.colUM);
            this.gridBand4.Columns.Add(this.colUMDestino);
            this.gridBand4.MinWidth = 13;
            this.gridBand4.Name = "gridBand4";
            this.gridBand4.OptionsBand.ShowInCustomizationForm = false;
            this.gridBand4.ToolTip = "Unidad de Medida";
            this.gridBand4.VisibleIndex = 2;
            this.gridBand4.Width = 85;
            // 
            // colUM
            // 
            this.colUM.AppearanceCell.Options.UseTextOptions = true;
            this.colUM.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colUM.AppearanceHeader.Options.UseTextOptions = true;
            this.colUM.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colUM.Caption = "U/M";
            this.colUM.FieldName = "Producto.UnidadMedida.Abreviatura";
            this.colUM.MinWidth = 27;
            this.colUM.Name = "colUM";
            this.colUM.OptionsColumn.AllowEdit = false;
            this.colUM.OptionsColumn.AllowFocus = false;
            this.colUM.OptionsColumn.ReadOnly = true;
            this.colUM.OptionsColumn.TabStop = false;
            this.colUM.Visible = true;
            this.colUM.Width = 85;
            // 
            // colUMDestino
            // 
            this.colUMDestino.AppearanceCell.Options.UseTextOptions = true;
            this.colUMDestino.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colUMDestino.AppearanceHeader.Options.UseTextOptions = true;
            this.colUMDestino.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colUMDestino.Caption = "U/M Destino";
            this.colUMDestino.FieldName = "ProductoDestino.UnidadMedida.Abreviatura";
            this.colUMDestino.MinWidth = 27;
            this.colUMDestino.Name = "colUMDestino";
            this.colUMDestino.OptionsColumn.AllowEdit = false;
            this.colUMDestino.OptionsColumn.AllowFocus = false;
            this.colUMDestino.OptionsColumn.ReadOnly = true;
            this.colUMDestino.OptionsColumn.TabStop = false;
            this.colUMDestino.RowIndex = 1;
            this.colUMDestino.Visible = true;
            this.colUMDestino.Width = 85;
            // 
            // gridBand5
            // 
            this.gridBand5.AppearanceHeader.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold);
            this.gridBand5.AppearanceHeader.Options.UseFont = true;
            this.gridBand5.AppearanceHeader.Options.UseTextOptions = true;
            this.gridBand5.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.gridBand5.Caption = "Costo";
            this.gridBand5.Columns.Add(this.colPrecioCosto);
            this.gridBand5.Columns.Add(this.colPrecioCostoDestino);
            this.gridBand5.MinWidth = 13;
            this.gridBand5.Name = "gridBand5";
            this.gridBand5.OptionsBand.FixedWidth = true;
            this.gridBand5.OptionsBand.ShowInCustomizationForm = false;
            this.gridBand5.ToolTip = "Precio de Costo";
            this.gridBand5.VisibleIndex = 3;
            this.gridBand5.Width = 155;
            // 
            // colPrecioCosto
            // 
            this.colPrecioCosto.AppearanceHeader.Font = new System.Drawing.Font("Tahoma", 12F);
            this.colPrecioCosto.AppearanceHeader.Options.UseFont = true;
            this.colPrecioCosto.AppearanceHeader.Options.UseTextOptions = true;
            this.colPrecioCosto.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colPrecioCosto.Caption = "Costo";
            this.colPrecioCosto.FieldName = "Producto.PrecioCosto";
            this.colPrecioCosto.MinWidth = 27;
            this.colPrecioCosto.Name = "colPrecioCosto";
            this.colPrecioCosto.OptionsColumn.AllowEdit = false;
            this.colPrecioCosto.OptionsColumn.AllowFocus = false;
            this.colPrecioCosto.OptionsColumn.ReadOnly = true;
            this.colPrecioCosto.OptionsColumn.TabStop = false;
            this.colPrecioCosto.Visible = true;
            this.colPrecioCosto.Width = 155;
            // 
            // colPrecioCostoDestino
            // 
            this.colPrecioCostoDestino.AppearanceHeader.Options.UseTextOptions = true;
            this.colPrecioCostoDestino.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colPrecioCostoDestino.Caption = "Costo Destino";
            this.colPrecioCostoDestino.FieldName = "ProductoDestino.PrecioCosto";
            this.colPrecioCostoDestino.MinWidth = 27;
            this.colPrecioCostoDestino.Name = "colPrecioCostoDestino";
            this.colPrecioCostoDestino.OptionsColumn.AllowEdit = false;
            this.colPrecioCostoDestino.OptionsColumn.AllowFocus = false;
            this.colPrecioCostoDestino.OptionsColumn.ReadOnly = true;
            this.colPrecioCostoDestino.OptionsColumn.TabStop = false;
            this.colPrecioCostoDestino.RowIndex = 1;
            this.colPrecioCostoDestino.Visible = true;
            this.colPrecioCostoDestino.Width = 155;
            // 
            // gridBand2
            // 
            this.gridBand2.AppearanceHeader.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold);
            this.gridBand2.AppearanceHeader.Options.UseFont = true;
            this.gridBand2.AppearanceHeader.Options.UseTextOptions = true;
            this.gridBand2.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.gridBand2.Caption = "Cantidad";
            this.gridBand2.Columns.Add(this.colCantidad);
            this.gridBand2.Columns.Add(this.colCantidadDestino);
            this.gridBand2.MinWidth = 13;
            this.gridBand2.Name = "gridBand2";
            this.gridBand2.OptionsBand.FixedWidth = true;
            this.gridBand2.OptionsBand.ShowInCustomizationForm = false;
            this.gridBand2.ToolTip = "Cantidad a mover";
            this.gridBand2.VisibleIndex = 4;
            this.gridBand2.Width = 157;
            // 
            // colCantidad
            // 
            this.colCantidad.AppearanceHeader.Font = new System.Drawing.Font("Tahoma", 12F);
            this.colCantidad.AppearanceHeader.Options.UseFont = true;
            this.colCantidad.AppearanceHeader.Options.UseTextOptions = true;
            this.colCantidad.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colCantidad.Caption = "Cantidad";
            this.colCantidad.ColumnEdit = this.Decimal15_5RepositoryItemCalcEdit;
            this.colCantidad.DisplayFormat.FormatString = "n5";
            this.colCantidad.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colCantidad.FieldName = "CantidadProducto";
            this.colCantidad.MinWidth = 27;
            this.colCantidad.Name = "colCantidad";
            this.colCantidad.ToolTip = "Cantidad del producto a mover";
            this.colCantidad.Visible = true;
            this.colCantidad.Width = 157;
            // 
            // Decimal15_5RepositoryItemCalcEdit
            // 
            this.Decimal15_5RepositoryItemCalcEdit.AutoHeight = false;
            this.Decimal15_5RepositoryItemCalcEdit.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.Decimal15_5RepositoryItemCalcEdit.Mask.BeepOnError = true;
            this.Decimal15_5RepositoryItemCalcEdit.Mask.EditMask = "\\d{0,10}(\\.\\d{1,5})?";
            this.Decimal15_5RepositoryItemCalcEdit.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.RegEx;
            this.Decimal15_5RepositoryItemCalcEdit.Mask.ShowPlaceHolders = false;
            this.Decimal15_5RepositoryItemCalcEdit.Name = "Decimal15_5RepositoryItemCalcEdit";
            this.Decimal15_5RepositoryItemCalcEdit.EditValueChanged += new System.EventHandler(this.Decimal15_5RepositoryItemCalcEdit_EditValueChanged);
            // 
            // colCantidadDestino
            // 
            this.colCantidadDestino.AppearanceHeader.Font = new System.Drawing.Font("Tahoma", 12F);
            this.colCantidadDestino.AppearanceHeader.Options.UseFont = true;
            this.colCantidadDestino.Caption = "Cantidad Destino";
            this.colCantidadDestino.ColumnEdit = this.Decimal15_5RepositoryItemCalcEdit;
            this.colCantidadDestino.DisplayFormat.FormatString = "n5";
            this.colCantidadDestino.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colCantidadDestino.FieldName = "CantidadProductoDestino";
            this.colCantidadDestino.MinWidth = 27;
            this.colCantidadDestino.Name = "colCantidadDestino";
            this.colCantidadDestino.RowIndex = 1;
            this.colCantidadDestino.Visible = true;
            this.colCantidadDestino.Width = 157;
            // 
            // gridBand6
            // 
            this.gridBand6.AppearanceHeader.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold);
            this.gridBand6.AppearanceHeader.Options.UseFont = true;
            this.gridBand6.AppearanceHeader.Options.UseTextOptions = true;
            this.gridBand6.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.gridBand6.Caption = "Importe";
            this.gridBand6.Columns.Add(this.colImporteCosto);
            this.gridBand6.Columns.Add(this.colArea);
            this.gridBand6.Columns.Add(this.colImporteCostoDestino);
            this.gridBand6.MinWidth = 13;
            this.gridBand6.Name = "gridBand6";
            this.gridBand6.OptionsBand.FixedWidth = true;
            this.gridBand6.OptionsBand.ShowInCustomizationForm = false;
            this.gridBand6.ToolTip = "Importe al Costo";
            this.gridBand6.VisibleIndex = 5;
            this.gridBand6.Width = 179;
            // 
            // colImporteCosto
            // 
            this.colImporteCosto.AppearanceHeader.Options.UseTextOptions = true;
            this.colImporteCosto.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colImporteCosto.Caption = "Imp Costo";
            this.colImporteCosto.DisplayFormat.FormatString = "#,###,###,##0.00000;-#,###,###,##0.00000;0.00000";
            this.colImporteCosto.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colImporteCosto.FieldName = "colImporteCosto";
            this.colImporteCosto.MinWidth = 27;
            this.colImporteCosto.Name = "colImporteCosto";
            this.colImporteCosto.OptionsColumn.AllowEdit = false;
            this.colImporteCosto.OptionsColumn.AllowFocus = false;
            this.colImporteCosto.OptionsColumn.ReadOnly = true;
            this.colImporteCosto.OptionsColumn.TabStop = false;
            this.colImporteCosto.ToolTip = "Importe Costo del producto orígen";
            this.colImporteCosto.UnboundExpression = "[CantidadProducto] * [Producto].[PrecioCosto]";
            this.colImporteCosto.UnboundType = DevExpress.Data.UnboundColumnType.Decimal;
            this.colImporteCosto.Visible = true;
            this.colImporteCosto.Width = 179;
            // 
            // colArea
            // 
            this.colArea.Caption = "Area";
            this.colArea.FieldName = "AreaId";
            this.colArea.MinWidth = 27;
            this.colArea.Name = "colArea";
            this.colArea.OptionsColumn.AllowShowHide = false;
            this.colArea.Width = 100;
            // 
            // colImporteCostoDestino
            // 
            this.colImporteCostoDestino.AppearanceHeader.Options.UseTextOptions = true;
            this.colImporteCostoDestino.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colImporteCostoDestino.Caption = "Imp Costo Destino";
            this.colImporteCostoDestino.DisplayFormat.FormatString = "#,###,###,##0.00000;-#,###,###,##0.00000;0.00000";
            this.colImporteCostoDestino.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colImporteCostoDestino.FieldName = "colImporteCostoDestino";
            this.colImporteCostoDestino.MinWidth = 27;
            this.colImporteCostoDestino.Name = "colImporteCostoDestino";
            this.colImporteCostoDestino.OptionsColumn.AllowEdit = false;
            this.colImporteCostoDestino.OptionsColumn.AllowFocus = false;
            this.colImporteCostoDestino.OptionsColumn.ReadOnly = true;
            this.colImporteCostoDestino.OptionsColumn.TabStop = false;
            this.colImporteCostoDestino.RowIndex = 1;
            this.colImporteCostoDestino.ToolTip = "Importe Costo del producto destino";
            this.colImporteCostoDestino.UnboundExpression = "[CantidadProducto] * [ProductoDestino].[PrecioCosto]";
            this.colImporteCostoDestino.UnboundType = DevExpress.Data.UnboundColumnType.Decimal;
            this.colImporteCostoDestino.Visible = true;
            this.colImporteCostoDestino.Width = 179;
            // 
            // gridBand7
            // 
            this.gridBand7.Caption = " ";
            this.gridBand7.Columns.Add(this.colBorrar);
            this.gridBand7.MinWidth = 13;
            this.gridBand7.Name = "gridBand7";
            this.gridBand7.OptionsBand.AllowSize = false;
            this.gridBand7.OptionsBand.FixedWidth = true;
            this.gridBand7.OptionsBand.ShowInCustomizationForm = false;
            this.gridBand7.VisibleIndex = 6;
            this.gridBand7.Width = 40;
            // 
            // colBorrar
            // 
            this.colBorrar.AutoFillDown = true;
            this.colBorrar.Caption = " ";
            this.colBorrar.ColumnEdit = this.BorrarRepositoryItemButtonEdit;
            this.colBorrar.MinWidth = 27;
            this.colBorrar.Name = "colBorrar";
            this.colBorrar.OptionsColumn.AllowGroup = DevExpress.Utils.DefaultBoolean.True;
            this.colBorrar.OptionsColumn.AllowMove = false;
            this.colBorrar.OptionsColumn.AllowShowHide = false;
            this.colBorrar.OptionsColumn.AllowSize = false;
            this.colBorrar.OptionsColumn.AllowSort = DevExpress.Utils.DefaultBoolean.False;
            this.colBorrar.OptionsColumn.FixedWidth = true;
            this.colBorrar.OptionsColumn.ShowCaption = false;
            this.colBorrar.OptionsColumn.ShowInCustomizationForm = false;
            this.colBorrar.OptionsColumn.ShowInExpressionEditor = false;
            this.colBorrar.OptionsColumn.TabStop = false;
            this.colBorrar.OptionsFilter.AllowAutoFilter = false;
            this.colBorrar.OptionsFilter.AllowFilter = false;
            this.colBorrar.Visible = true;
            this.colBorrar.Width = 40;
            // 
            // BorrarRepositoryItemButtonEdit
            // 
            editorButtonImageOptions1.Image = global::Caja.Properties.Resources.Borrar16x16;
            this.BorrarRepositoryItemButtonEdit.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Glyph, "", -1, true, true, false, editorButtonImageOptions1, new DevExpress.Utils.KeyShortcut(System.Windows.Forms.Keys.None), serializableAppearanceObject1, serializableAppearanceObject2, serializableAppearanceObject3, serializableAppearanceObject4, "Borrar Renglón", null, null, DevExpress.Utils.ToolTipAnchor.Default)});
            this.BorrarRepositoryItemButtonEdit.Name = "BorrarRepositoryItemButtonEdit";
            this.BorrarRepositoryItemButtonEdit.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.HideTextEditor;
            this.BorrarRepositoryItemButtonEdit.Click += new System.EventHandler(this.BorrarRepositoryItemButtonEdit_Click);
            // 
            // colAreaSolicitud
            // 
            this.colAreaSolicitud.Caption = "AreaSolicitud";
            this.colAreaSolicitud.FieldName = "AreaSolicitudId";
            this.colAreaSolicitud.MinWidth = 27;
            this.colAreaSolicitud.Name = "colAreaSolicitud";
            this.colAreaSolicitud.OptionsColumn.AllowShowHide = false;
            this.colAreaSolicitud.Width = 100;
            // 
            // colFechaCreado1
            // 
            this.colFechaCreado1.FieldName = "FechaCreado";
            this.colFechaCreado1.MinWidth = 27;
            this.colFechaCreado1.Name = "colFechaCreado1";
            this.colFechaCreado1.OptionsColumn.AllowShowHide = false;
            this.colFechaCreado1.Width = 200;
            // 
            // colCosto
            // 
            this.colCosto.FieldName = "PrecioCosto";
            this.colCosto.MinWidth = 27;
            this.colCosto.Name = "colCosto";
            this.colCosto.Width = 100;
            // 
            // colCostoAnterior
            // 
            this.colCostoAnterior.FieldName = "PrecioCostoAnterior";
            this.colCostoAnterior.MinWidth = 27;
            this.colCostoAnterior.Name = "colCostoAnterior";
            this.colCostoAnterior.Width = 100;
            // 
            // MovimientoGridControl
            // 
            this.MovimientoGridControl.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.MovimientoGridControl.Cursor = System.Windows.Forms.Cursors.Default;
            this.MovimientoGridControl.DataSource = this.movimientoBindingSource;
            this.MovimientoGridControl.DContext = null;
            this.MovimientoGridControl.EmbeddedNavigator.Margin = new System.Windows.Forms.Padding(4);
            gridLevelNode1.LevelTemplate = this.DetallegridView;
            gridLevelNode1.RelationName = "MovimientoDetalle";
            this.MovimientoGridControl.LevelTree.Nodes.AddRange(new DevExpress.XtraGrid.GridLevelNode[] {
            gridLevelNode1});
            this.MovimientoGridControl.Location = new System.Drawing.Point(0, 63);
            this.MovimientoGridControl.MainView = this.MovGridView;
            this.MovimientoGridControl.Margin = new System.Windows.Forms.Padding(4);
            this.MovimientoGridControl.MostrarBotonEliminarEnViews = "MovGridView,DetallegridView";
            this.MovimientoGridControl.MostrarBotonImprimirEnViews = "MovGridView";
            this.MovimientoGridControl.Name = "MovimientoGridControl";
            this.MovimientoGridControl.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] {
            this.ProductoItemSearchLookUpEdit,
            this.Decimal15_5RepositoryItemCalcEdit,
            this.EnviaRecibeRepositoryItemLookUpEdit,
            this.BorrarRepositoryItemButtonEdit,
            this.Len50RepositoryItemTextEdit});
            this.MovimientoGridControl.ShowOnlyPredefinedDetails = true;
            this.MovimientoGridControl.Size = new System.Drawing.Size(1196, 520);
            this.MovimientoGridControl.TabIndex = 3;
            this.MovimientoGridControl.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.MovGridView,
            this.DetallegridView});
            this.MovimientoGridControl.RowPrinting += new Caja.Controles.CajaGridControl.PrintingEventHandler(this.MovimientoGridControl_RowPrinting);
            // 
            // movimientoBindingSource
            // 
            this.movimientoBindingSource.DataSource = typeof(CajaComun.Datos.Movimiento);
            // 
            // MovGridView
            // 
            this.MovGridView.Appearance.ColumnFilterButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(82)))), ((int)(((byte)(139)))), ((int)(((byte)(48)))));
            this.MovGridView.Appearance.ColumnFilterButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(82)))), ((int)(((byte)(139)))), ((int)(((byte)(48)))));
            this.MovGridView.Appearance.ColumnFilterButton.ForeColor = System.Drawing.Color.White;
            this.MovGridView.Appearance.ColumnFilterButton.Options.UseBackColor = true;
            this.MovGridView.Appearance.ColumnFilterButton.Options.UseBorderColor = true;
            this.MovGridView.Appearance.ColumnFilterButton.Options.UseForeColor = true;
            this.MovGridView.Appearance.ColumnFilterButtonActive.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(98)))), ((int)(((byte)(166)))), ((int)(((byte)(57)))));
            this.MovGridView.Appearance.ColumnFilterButtonActive.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(98)))), ((int)(((byte)(166)))), ((int)(((byte)(57)))));
            this.MovGridView.Appearance.ColumnFilterButtonActive.ForeColor = System.Drawing.Color.White;
            this.MovGridView.Appearance.ColumnFilterButtonActive.Options.UseBackColor = true;
            this.MovGridView.Appearance.ColumnFilterButtonActive.Options.UseBorderColor = true;
            this.MovGridView.Appearance.ColumnFilterButtonActive.Options.UseForeColor = true;
            this.MovGridView.Appearance.Empty.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(231)))), ((int)(((byte)(177)))));
            this.MovGridView.Appearance.Empty.BackColor2 = System.Drawing.Color.White;
            this.MovGridView.Appearance.Empty.Options.UseBackColor = true;
            this.MovGridView.Appearance.EvenRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(231)))), ((int)(((byte)(177)))));
            this.MovGridView.Appearance.EvenRow.ForeColor = System.Drawing.Color.Black;
            this.MovGridView.Appearance.EvenRow.Options.UseBackColor = true;
            this.MovGridView.Appearance.EvenRow.Options.UseForeColor = true;
            this.MovGridView.Appearance.FilterCloseButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(82)))), ((int)(((byte)(139)))), ((int)(((byte)(48)))));
            this.MovGridView.Appearance.FilterCloseButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(82)))), ((int)(((byte)(139)))), ((int)(((byte)(48)))));
            this.MovGridView.Appearance.FilterCloseButton.ForeColor = System.Drawing.Color.White;
            this.MovGridView.Appearance.FilterCloseButton.Options.UseBackColor = true;
            this.MovGridView.Appearance.FilterCloseButton.Options.UseBorderColor = true;
            this.MovGridView.Appearance.FilterCloseButton.Options.UseForeColor = true;
            this.MovGridView.Appearance.FilterPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(231)))), ((int)(((byte)(177)))));
            this.MovGridView.Appearance.FilterPanel.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(231)))), ((int)(((byte)(177)))));
            this.MovGridView.Appearance.FilterPanel.ForeColor = System.Drawing.Color.Black;
            this.MovGridView.Appearance.FilterPanel.Options.UseBackColor = true;
            this.MovGridView.Appearance.FilterPanel.Options.UseBorderColor = true;
            this.MovGridView.Appearance.FilterPanel.Options.UseForeColor = true;
            this.MovGridView.Appearance.FixedLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(98)))), ((int)(((byte)(166)))), ((int)(((byte)(37)))));
            this.MovGridView.Appearance.FixedLine.Options.UseBackColor = true;
            this.MovGridView.Appearance.FocusedCell.BackColor = System.Drawing.Color.White;
            this.MovGridView.Appearance.FocusedCell.ForeColor = System.Drawing.Color.Black;
            this.MovGridView.Appearance.FocusedCell.Options.UseBackColor = true;
            this.MovGridView.Appearance.FocusedCell.Options.UseForeColor = true;
            this.MovGridView.Appearance.FocusedRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(82)))), ((int)(((byte)(114)))), ((int)(((byte)(50)))));
            this.MovGridView.Appearance.FocusedRow.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(82)))), ((int)(((byte)(114)))), ((int)(((byte)(50)))));
            this.MovGridView.Appearance.FocusedRow.Font = new System.Drawing.Font("Tahoma", 12F);
            this.MovGridView.Appearance.FocusedRow.ForeColor = System.Drawing.Color.White;
            this.MovGridView.Appearance.FocusedRow.Options.UseBackColor = true;
            this.MovGridView.Appearance.FocusedRow.Options.UseBorderColor = true;
            this.MovGridView.Appearance.FocusedRow.Options.UseFont = true;
            this.MovGridView.Appearance.FocusedRow.Options.UseForeColor = true;
            this.MovGridView.Appearance.FooterPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(82)))), ((int)(((byte)(139)))), ((int)(((byte)(48)))));
            this.MovGridView.Appearance.FooterPanel.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(82)))), ((int)(((byte)(139)))), ((int)(((byte)(48)))));
            this.MovGridView.Appearance.FooterPanel.ForeColor = System.Drawing.Color.White;
            this.MovGridView.Appearance.FooterPanel.Options.UseBackColor = true;
            this.MovGridView.Appearance.FooterPanel.Options.UseBorderColor = true;
            this.MovGridView.Appearance.FooterPanel.Options.UseForeColor = true;
            this.MovGridView.Appearance.GroupButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(82)))), ((int)(((byte)(139)))), ((int)(((byte)(48)))));
            this.MovGridView.Appearance.GroupButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(82)))), ((int)(((byte)(139)))), ((int)(((byte)(48)))));
            this.MovGridView.Appearance.GroupButton.ForeColor = System.Drawing.Color.White;
            this.MovGridView.Appearance.GroupButton.Options.UseBackColor = true;
            this.MovGridView.Appearance.GroupButton.Options.UseBorderColor = true;
            this.MovGridView.Appearance.GroupButton.Options.UseForeColor = true;
            this.MovGridView.Appearance.GroupFooter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(193)))), ((int)(((byte)(55)))));
            this.MovGridView.Appearance.GroupFooter.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(193)))), ((int)(((byte)(55)))));
            this.MovGridView.Appearance.GroupFooter.Options.UseBackColor = true;
            this.MovGridView.Appearance.GroupFooter.Options.UseBorderColor = true;
            this.MovGridView.Appearance.GroupPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(231)))), ((int)(((byte)(177)))));
            this.MovGridView.Appearance.GroupPanel.BackColor2 = System.Drawing.Color.White;
            this.MovGridView.Appearance.GroupPanel.ForeColor = System.Drawing.Color.Black;
            this.MovGridView.Appearance.GroupPanel.Options.UseBackColor = true;
            this.MovGridView.Appearance.GroupPanel.Options.UseForeColor = true;
            this.MovGridView.Appearance.GroupRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(193)))), ((int)(((byte)(55)))));
            this.MovGridView.Appearance.GroupRow.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(193)))), ((int)(((byte)(55)))));
            this.MovGridView.Appearance.GroupRow.ForeColor = System.Drawing.Color.White;
            this.MovGridView.Appearance.GroupRow.Options.UseBackColor = true;
            this.MovGridView.Appearance.GroupRow.Options.UseBorderColor = true;
            this.MovGridView.Appearance.GroupRow.Options.UseForeColor = true;
            this.MovGridView.Appearance.HeaderPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(98)))), ((int)(((byte)(166)))), ((int)(((byte)(57)))));
            this.MovGridView.Appearance.HeaderPanel.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(98)))), ((int)(((byte)(166)))), ((int)(((byte)(57)))));
            this.MovGridView.Appearance.HeaderPanel.Font = new System.Drawing.Font("Tahoma", 12F);
            this.MovGridView.Appearance.HeaderPanel.ForeColor = System.Drawing.Color.Black;
            this.MovGridView.Appearance.HeaderPanel.Options.UseBackColor = true;
            this.MovGridView.Appearance.HeaderPanel.Options.UseBorderColor = true;
            this.MovGridView.Appearance.HeaderPanel.Options.UseFont = true;
            this.MovGridView.Appearance.HeaderPanel.Options.UseForeColor = true;
            this.MovGridView.Appearance.HideSelectionRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(93)))), ((int)(((byte)(158)))), ((int)(((byte)(64)))));
            this.MovGridView.Appearance.HideSelectionRow.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(231)))), ((int)(((byte)(177)))));
            this.MovGridView.Appearance.HideSelectionRow.Options.UseBackColor = true;
            this.MovGridView.Appearance.HideSelectionRow.Options.UseForeColor = true;
            this.MovGridView.Appearance.HorzLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(98)))), ((int)(((byte)(166)))), ((int)(((byte)(37)))));
            this.MovGridView.Appearance.HorzLine.Options.UseBackColor = true;
            this.MovGridView.Appearance.OddRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(247)))), ((int)(((byte)(230)))));
            this.MovGridView.Appearance.OddRow.ForeColor = System.Drawing.Color.Black;
            this.MovGridView.Appearance.OddRow.Options.UseBackColor = true;
            this.MovGridView.Appearance.OddRow.Options.UseForeColor = true;
            this.MovGridView.Appearance.Preview.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(253)))), ((int)(((byte)(246)))));
            this.MovGridView.Appearance.Preview.Font = new System.Drawing.Font("Verdana", 7.5F);
            this.MovGridView.Appearance.Preview.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(82)))), ((int)(((byte)(114)))), ((int)(((byte)(50)))));
            this.MovGridView.Appearance.Preview.Options.UseBackColor = true;
            this.MovGridView.Appearance.Preview.Options.UseFont = true;
            this.MovGridView.Appearance.Preview.Options.UseForeColor = true;
            this.MovGridView.Appearance.Row.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(247)))), ((int)(((byte)(230)))));
            this.MovGridView.Appearance.Row.Font = new System.Drawing.Font("Tahoma", 12F);
            this.MovGridView.Appearance.Row.ForeColor = System.Drawing.Color.Black;
            this.MovGridView.Appearance.Row.Options.UseBackColor = true;
            this.MovGridView.Appearance.Row.Options.UseFont = true;
            this.MovGridView.Appearance.Row.Options.UseForeColor = true;
            this.MovGridView.Appearance.RowSeparator.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(231)))), ((int)(((byte)(177)))));
            this.MovGridView.Appearance.RowSeparator.BackColor2 = System.Drawing.Color.White;
            this.MovGridView.Appearance.RowSeparator.Options.UseBackColor = true;
            this.MovGridView.Appearance.SelectedRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(139)))), ((int)(((byte)(41)))));
            this.MovGridView.Appearance.SelectedRow.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(139)))), ((int)(((byte)(41)))));
            this.MovGridView.Appearance.SelectedRow.ForeColor = System.Drawing.Color.White;
            this.MovGridView.Appearance.SelectedRow.Options.UseBackColor = true;
            this.MovGridView.Appearance.SelectedRow.Options.UseBorderColor = true;
            this.MovGridView.Appearance.SelectedRow.Options.UseForeColor = true;
            this.MovGridView.Appearance.TopNewRow.BackColor = System.Drawing.Color.White;
            this.MovGridView.Appearance.TopNewRow.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Italic);
            this.MovGridView.Appearance.TopNewRow.Options.UseBackColor = true;
            this.MovGridView.Appearance.TopNewRow.Options.UseFont = true;
            this.MovGridView.Appearance.VertLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(98)))), ((int)(((byte)(166)))), ((int)(((byte)(37)))));
            this.MovGridView.Appearance.VertLine.Options.UseBackColor = true;
            this.MovGridView.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colNoMovimiento,
            this.colMovimiento,
            this.colDocumento,
            this.colEnvia,
            this.colRecibe,
            this.colFecha,
            this.colNota,
            this.colTurnoId,
            this.colMovimientoId,
            this.colFechaCreado,
            this.colCaja,
            this.colTotal,
            this.colEstadoRegistro});
            this.MovGridView.DetailHeight = 431;
            this.MovGridView.GridControl = this.MovimientoGridControl;
            this.MovGridView.Name = "MovGridView";
            this.MovGridView.NewItemRowText = "Agregar Movimiento";
            this.MovGridView.OptionsBehavior.AllowAddRows = DevExpress.Utils.DefaultBoolean.True;
            this.MovGridView.OptionsBehavior.AllowDeleteRows = DevExpress.Utils.DefaultBoolean.True;
            this.MovGridView.OptionsCustomization.AllowQuickHideColumns = false;
            this.MovGridView.OptionsCustomization.AllowSort = false;
            this.MovGridView.OptionsDetail.AllowExpandEmptyDetails = true;
            this.MovGridView.OptionsDetail.AllowOnlyOneMasterRowExpanded = true;
            this.MovGridView.OptionsDetail.ShowDetailTabs = false;
            this.MovGridView.OptionsMenu.EnableColumnMenu = false;
            this.MovGridView.OptionsMenu.EnableFooterMenu = false;
            this.MovGridView.OptionsMenu.EnableGroupPanelMenu = false;
            this.MovGridView.OptionsNavigation.EnterMoveNextColumn = true;
            this.MovGridView.OptionsSelection.CheckBoxSelectorColumnWidth = 60;
            this.MovGridView.OptionsSelection.InvertSelection = true;
            this.MovGridView.OptionsSelection.MultiSelectMode = DevExpress.XtraGrid.Views.Grid.GridMultiSelectMode.CheckBoxRowSelect;
            this.MovGridView.OptionsSelection.ResetSelectionClickOutsideCheckboxSelector = true;
            this.MovGridView.OptionsSelection.ShowCheckBoxSelectorInColumnHeader = DevExpress.Utils.DefaultBoolean.True;
            this.MovGridView.OptionsSelection.ShowCheckBoxSelectorInGroupRow = DevExpress.Utils.DefaultBoolean.True;
            this.MovGridView.OptionsSelection.ShowCheckBoxSelectorInPrintExport = DevExpress.Utils.DefaultBoolean.True;
            this.MovGridView.OptionsView.EnableAppearanceEvenRow = true;
            this.MovGridView.OptionsView.EnableAppearanceOddRow = true;
            this.MovGridView.OptionsView.NewItemRowPosition = DevExpress.XtraGrid.Views.Grid.NewItemRowPosition.Top;
            this.MovGridView.OptionsView.RowAutoHeight = true;
            this.MovGridView.OptionsView.ShowButtonMode = DevExpress.XtraGrid.Views.Base.ShowButtonModeEnum.ShowOnlyInEditor;
            this.MovGridView.OptionsView.ShowGroupPanel = false;
            this.MovGridView.SortInfo.AddRange(new DevExpress.XtraGrid.Columns.GridColumnSortInfo[] {
            new DevExpress.XtraGrid.Columns.GridColumnSortInfo(this.colFechaCreado, DevExpress.Data.ColumnSortOrder.Descending)});
            this.MovGridView.SelectionChanged += new DevExpress.Data.SelectionChangedEventHandler(this.MovGridView_SelectionChanged);
            this.MovGridView.InitNewRow += new DevExpress.XtraGrid.Views.Grid.InitNewRowEventHandler(this.MovGridView_InitNewRow);
            this.MovGridView.BeforeLeaveRow += new DevExpress.XtraGrid.Views.Base.RowAllowEventHandler(this.MovGridView_BeforeLeaveRow);
            this.MovGridView.ValidateRow += new DevExpress.XtraGrid.Views.Base.ValidateRowEventHandler(this.MovGridView_ValidateRow);
            this.MovGridView.RowUpdated += new DevExpress.XtraGrid.Views.Base.RowObjectEventHandler(this.MovGridView_RowUpdated);
            this.MovGridView.CustomUnboundColumnData += new DevExpress.XtraGrid.Views.Base.CustomColumnDataEventHandler(this.MovGridViewOnCustomUnboundColumnData);
            // 
            // colNoMovimiento
            // 
            this.colNoMovimiento.AppearanceHeader.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold);
            this.colNoMovimiento.AppearanceHeader.Options.UseFont = true;
            this.colNoMovimiento.Caption = "No. Movimiento";
            this.colNoMovimiento.ColumnEdit = this.Len50RepositoryItemTextEdit;
            this.colNoMovimiento.FieldName = "NoMovimiento";
            this.colNoMovimiento.MinWidth = 27;
            this.colNoMovimiento.Name = "colNoMovimiento";
            this.colNoMovimiento.OptionsColumn.AllowEdit = false;
            this.colNoMovimiento.OptionsColumn.AllowFocus = false;
            this.colNoMovimiento.OptionsColumn.FixedWidth = true;
            this.colNoMovimiento.ToolTip = "Número del Movimiento";
            this.colNoMovimiento.Visible = true;
            this.colNoMovimiento.VisibleIndex = 0;
            this.colNoMovimiento.Width = 179;
            // 
            // Len50RepositoryItemTextEdit
            // 
            this.Len50RepositoryItemTextEdit.AutoHeight = false;
            this.Len50RepositoryItemTextEdit.MaxLength = 50;
            this.Len50RepositoryItemTextEdit.Name = "Len50RepositoryItemTextEdit";
            // 
            // colMovimiento
            // 
            this.colMovimiento.Caption = "Movimiento";
            this.colMovimiento.FieldName = "TipoMovimientoId";
            this.colMovimiento.MinWidth = 27;
            this.colMovimiento.Name = "colMovimiento";
            this.colMovimiento.ToolTip = "Tipo de Movimiento a realizar";
            this.colMovimiento.Width = 191;
            // 
            // colDocumento
            // 
            this.colDocumento.AppearanceHeader.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold);
            this.colDocumento.AppearanceHeader.Options.UseFont = true;
            this.colDocumento.Caption = "Documento";
            this.colDocumento.ColumnEdit = this.Len50RepositoryItemTextEdit;
            this.colDocumento.FieldName = "Documento";
            this.colDocumento.MinWidth = 27;
            this.colDocumento.Name = "colDocumento";
            this.colDocumento.Visible = true;
            this.colDocumento.VisibleIndex = 1;
            this.colDocumento.Width = 85;
            // 
            // colEnvia
            // 
            this.colEnvia.AppearanceHeader.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold);
            this.colEnvia.AppearanceHeader.Options.UseFont = true;
            this.colEnvia.Caption = "Envía";
            this.colEnvia.ColumnEdit = this.EnviaRecibeRepositoryItemLookUpEdit;
            this.colEnvia.FieldName = "EnviaId";
            this.colEnvia.MinWidth = 27;
            this.colEnvia.Name = "colEnvia";
            this.colEnvia.OptionsColumn.FixedWidth = true;
            this.colEnvia.ToolTip = "Área Orígen";
            this.colEnvia.Visible = true;
            this.colEnvia.VisibleIndex = 2;
            this.colEnvia.Width = 269;
            // 
            // EnviaRecibeRepositoryItemLookUpEdit
            // 
            this.EnviaRecibeRepositoryItemLookUpEdit.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFitResizePopup;
            this.EnviaRecibeRepositoryItemLookUpEdit.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.EnviaRecibeRepositoryItemLookUpEdit.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] {
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("NombreArea", "Nombre Area", 97, DevExpress.Utils.FormatType.None, "", true, DevExpress.Utils.HorzAlignment.Near, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default)});
            this.EnviaRecibeRepositoryItemLookUpEdit.DataSource = this.areaBindingSource;
            this.EnviaRecibeRepositoryItemLookUpEdit.DisplayMember = "NombreArea";
            this.EnviaRecibeRepositoryItemLookUpEdit.Name = "EnviaRecibeRepositoryItemLookUpEdit";
            this.EnviaRecibeRepositoryItemLookUpEdit.NullText = "";
            this.EnviaRecibeRepositoryItemLookUpEdit.ShowHeader = false;
            this.EnviaRecibeRepositoryItemLookUpEdit.ValueMember = "AreaId";
            this.EnviaRecibeRepositoryItemLookUpEdit.EditValueChanged += new System.EventHandler(this.EnviaRecibeRepositoryItemLookUpEdit_EditValueChanged);
            // 
            // areaBindingSource
            // 
            this.areaBindingSource.DataSource = typeof(CajaComun.Datos.Area);
            // 
            // colRecibe
            // 
            this.colRecibe.AppearanceHeader.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold);
            this.colRecibe.AppearanceHeader.Options.UseFont = true;
            this.colRecibe.Caption = "Recibe";
            this.colRecibe.ColumnEdit = this.EnviaRecibeRepositoryItemLookUpEdit;
            this.colRecibe.FieldName = "RecibeId";
            this.colRecibe.MinWidth = 27;
            this.colRecibe.Name = "colRecibe";
            this.colRecibe.OptionsColumn.FixedWidth = true;
            this.colRecibe.ToolTip = "Área que Recibe";
            this.colRecibe.Visible = true;
            this.colRecibe.VisibleIndex = 3;
            this.colRecibe.Width = 251;
            // 
            // colFecha
            // 
            this.colFecha.Caption = "Fecha Movimiento";
            this.colFecha.DisplayFormat.FormatString = "d";
            this.colFecha.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
            this.colFecha.FieldName = "FechaMovimiento";
            this.colFecha.MinWidth = 27;
            this.colFecha.Name = "colFecha";
            this.colFecha.OptionsColumn.AllowEdit = false;
            this.colFecha.OptionsColumn.AllowFocus = false;
            this.colFecha.OptionsColumn.ReadOnly = true;
            this.colFecha.ToolTip = "Fecha del Movimiento";
            this.colFecha.Width = 129;
            // 
            // colNota
            // 
            this.colNota.AppearanceHeader.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold);
            this.colNota.AppearanceHeader.Options.UseFont = true;
            this.colNota.Caption = "Nota";
            this.colNota.FieldName = "Notas";
            this.colNota.MinWidth = 27;
            this.colNota.Name = "colNota";
            this.colNota.ToolTip = "Nota del Movimiento";
            this.colNota.Visible = true;
            this.colNota.VisibleIndex = 4;
            this.colNota.Width = 334;
            // 
            // colTurnoId
            // 
            this.colTurnoId.Caption = "Turno";
            this.colTurnoId.FieldName = "TurnoId";
            this.colTurnoId.MinWidth = 27;
            this.colTurnoId.Name = "colTurnoId";
            this.colTurnoId.Width = 100;
            // 
            // colMovimientoId
            // 
            this.colMovimientoId.Caption = "MovimientoId";
            this.colMovimientoId.FieldName = "MovimientoId";
            this.colMovimientoId.MinWidth = 27;
            this.colMovimientoId.Name = "colMovimientoId";
            this.colMovimientoId.Width = 100;
            // 
            // colFechaCreado
            // 
            this.colFechaCreado.FieldName = "FechaCreado";
            this.colFechaCreado.MinWidth = 27;
            this.colFechaCreado.Name = "colFechaCreado";
            this.colFechaCreado.Width = 100;
            // 
            // colCaja
            // 
            this.colCaja.Caption = "Caja";
            this.colCaja.FieldName = "CajaId";
            this.colCaja.MinWidth = 27;
            this.colCaja.Name = "colCaja";
            this.colCaja.Width = 100;
            // 
            // colTotal
            // 
            this.colTotal.AppearanceHeader.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold);
            this.colTotal.AppearanceHeader.Options.UseFont = true;
            this.colTotal.AppearanceHeader.Options.UseTextOptions = true;
            this.colTotal.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colTotal.Caption = "Total";
            this.colTotal.DisplayFormat.FormatString = "c2";
            this.colTotal.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colTotal.FieldName = "colTotal";
            this.colTotal.MinWidth = 31;
            this.colTotal.Name = "colTotal";
            this.colTotal.OptionsColumn.AllowEdit = false;
            this.colTotal.OptionsColumn.AllowFocus = false;
            this.colTotal.OptionsColumn.AllowMove = false;
            this.colTotal.OptionsColumn.ReadOnly = true;
            this.colTotal.OptionsColumn.TabStop = false;
            this.colTotal.UnboundDataType = typeof(decimal);
            this.colTotal.Visible = true;
            this.colTotal.VisibleIndex = 5;
            this.colTotal.Width = 50;
            // 
            // colEstadoRegistro
            // 
            this.colEstadoRegistro.FieldName = "EstadoRegistro";
            this.colEstadoRegistro.MinWidth = 25;
            this.colEstadoRegistro.Name = "colEstadoRegistro";
            this.colEstadoRegistro.Width = 94;
            // 
            // EnumeradoEstadobindingSource
            // 
            this.EnumeradoEstadobindingSource.AllowNew = false;
            // 
            // radPanel4
            // 
            this.radPanel4.Controls.Add(this.ConfirmarButton);
            this.radPanel4.Dock = System.Windows.Forms.DockStyle.Top;
            this.radPanel4.Location = new System.Drawing.Point(0, 0);
            this.radPanel4.Margin = new System.Windows.Forms.Padding(94, 94, 94, 94);
            this.radPanel4.Name = "radPanel4";
            this.radPanel4.Size = new System.Drawing.Size(1196, 50);
            this.radPanel4.TabIndex = 0;
            // 
            // ConfirmarButton
            // 
            this.ConfirmarButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.ConfirmarButton.Enabled = false;
            this.ConfirmarButton.Font = new System.Drawing.Font("Impact", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ConfirmarButton.Image = global::Caja.Properties.Resources.ok;
            this.ConfirmarButton.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.ConfirmarButton.Location = new System.Drawing.Point(1019, 8);
            this.ConfirmarButton.Margin = new System.Windows.Forms.Padding(94, 94, 94, 94);
            this.ConfirmarButton.Name = "ConfirmarButton";
            // 
            // 
            // 
            this.ConfirmarButton.RootElement.ApplyShapeToControl = true;
            this.ConfirmarButton.Size = new System.Drawing.Size(168, 34);
            this.ConfirmarButton.TabIndex = 6;
            this.ConfirmarButton.Text = "&Confirmar";
            this.ConfirmarButton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.ConfirmarButton.ThemeName = "Breeze";
            this.ConfirmarButton.ToolTipTextNeeded += new Telerik.WinControls.ToolTipTextNeededEventHandler(this.ConfirmarButton_ToolTipTextNeeded);
            this.ConfirmarButton.Click += new System.EventHandler(this.ConfirmarButton_Click);
            ((Telerik.WinControls.UI.RadButtonElement)(this.ConfirmarButton.GetChildAt(0))).Image = global::Caja.Properties.Resources.ok;
            ((Telerik.WinControls.UI.RadButtonElement)(this.ConfirmarButton.GetChildAt(0))).TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            ((Telerik.WinControls.UI.RadButtonElement)(this.ConfirmarButton.GetChildAt(0))).ImageAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            ((Telerik.WinControls.UI.RadButtonElement)(this.ConfirmarButton.GetChildAt(0))).Text = "&Confirmar";
            ((Telerik.WinControls.UI.RadButtonElement)(this.ConfirmarButton.GetChildAt(0))).Font = new System.Drawing.Font("Impact", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            ((Telerik.WinControls.Primitives.BorderPrimitive)(this.ConfirmarButton.GetChildAt(0).GetChildAt(2))).Visibility = Telerik.WinControls.ElementVisibility.Hidden;
            // 
            // TraspasoProducto
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1196, 581);
            this.Controls.Add(this.radPanel4);
            this.Controls.Add(this.MovimientoGridControl);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "TraspasoProducto";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Traspaso de Productos";
            this.Load += new System.EventHandler(this.Movimiento_Load);
            ((System.ComponentModel.ISupportInitialize)(this.DetallegridView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ProductoItemSearchLookUpEdit)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.productoBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Producto)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Decimal15_5RepositoryItemCalcEdit)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.BorrarRepositoryItemButtonEdit)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.MovimientoGridControl)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.movimientoBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.MovGridView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Len50RepositoryItemTextEdit)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.EnviaRecibeRepositoryItemLookUpEdit)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.areaBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.EnumeradoEstadobindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radPanel4)).EndInit();
            this.radPanel4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.ConfirmarButton)).EndInit();
            this.ResumeLayout(false);

            }

        #endregion
        private Telerik.WinControls.RoundRectShape roundRectShapeForm;
        private System.Windows.Forms.BindingSource movimientoBindingSource;
        private System.Windows.Forms.BindingSource areaBindingSource;
        private System.Windows.Forms.BindingSource productoBindingSource;
        private System.Windows.Forms.BindingSource EnumeradoEstadobindingSource;
        private Controles.CajaGridControl MovimientoGridControl;
        private DevExpress.XtraGrid.Views.Grid.GridView MovGridView;
        private DevExpress.XtraGrid.Columns.GridColumn colNoMovimiento;
        private DevExpress.XtraGrid.Columns.GridColumn colMovimiento;
        private DevExpress.XtraGrid.Columns.GridColumn colFecha;
        private DevExpress.XtraGrid.Columns.GridColumn colNota;
        private RepositoryItemDLSearchLookUpEdit ProductoItemSearchLookUpEdit;
        private DevExpress.XtraGrid.Views.Grid.GridView Producto;
        private DevExpress.XtraGrid.Columns.GridColumn colTurnoId;
        private DevExpress.XtraGrid.Columns.GridColumn colMovimientoId;
        private DevExpress.XtraGrid.Columns.GridColumn colCodigo1;
        private DevExpress.XtraGrid.Columns.GridColumn colNombre1;
        private DevExpress.XtraGrid.Columns.GridColumn colUnidadMedida;
        private DevExpress.XtraGrid.Columns.GridColumn colPrecioCosto2;
        private DevExpress.XtraGrid.Columns.GridColumn colPrecioVenta1;
        private DevExpress.XtraGrid.Columns.GridColumn colDocumento;
        private Telerik.WinControls.UI.RadPanel radPanel4;
        private Telerik.WinControls.UI.RadButton ConfirmarButton;
        private DevExpress.XtraGrid.Columns.GridColumn colEnvia;
        private DevExpress.XtraGrid.Columns.GridColumn colRecibe;
        private DevExpress.XtraGrid.Columns.GridColumn colFechaCreado;
        private DevExpress.XtraEditors.Repository.RepositoryItemCalcEdit Decimal15_5RepositoryItemCalcEdit;
        private DevExpress.XtraGrid.Views.BandedGrid.AdvBandedGridView DetallegridView;
        private DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn colProducto;
        private DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn colProductoDestino;
        private DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn colDescripicion;
        private DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn colDescripcionDestino;
        private DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn colUM;
        private DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn colUMDestino;
        private DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn colPrecioCosto;
        private DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn colPrecioCostoDestino;
        private DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn colCantidad;
        private DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn colImporteCosto;
        private DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn colArea;
        private DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn colImporteCostoDestino;
        private DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn colFechaCreado1;
        private DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit EnviaRecibeRepositoryItemLookUpEdit;
        private DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn colAreaSolicitud;
        private DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn colBorrar;
        private DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit BorrarRepositoryItemButtonEdit;
        private DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn colCosto;
        private DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn colCostoAnterior;
        private DevExpress.XtraGrid.Columns.GridColumn colCaja;
        private DevExpress.XtraEditors.Repository.RepositoryItemTextEdit Len50RepositoryItemTextEdit;
        private DevExpress.XtraGrid.Views.BandedGrid.BandedGridColumn colCantidadDestino;
        private DevExpress.XtraGrid.Columns.GridColumn colTotal;
        private DevExpress.XtraGrid.Views.BandedGrid.GridBand gridBand1;
        private DevExpress.XtraGrid.Views.BandedGrid.GridBand gridBand3;
        private DevExpress.XtraGrid.Views.BandedGrid.GridBand gridBand4;
        private DevExpress.XtraGrid.Views.BandedGrid.GridBand gridBand5;
        private DevExpress.XtraGrid.Views.BandedGrid.GridBand gridBand2;
        private DevExpress.XtraGrid.Views.BandedGrid.GridBand gridBand6;
        private DevExpress.XtraGrid.Views.BandedGrid.GridBand gridBand7;
        private DevExpress.XtraGrid.Columns.GridColumn colEstadoRegistro;
    }
    }