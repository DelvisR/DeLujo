using Caja.Controles;
using CajaComun.Datos;

namespace Caja.Interfaces
{
    partial class CartaMenu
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CartaMenu));
            this.CartaMenuBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.CartaMenuGridControl = new Caja.Controles.CajaGridControl();
            this.CartaMenuGridView = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colCajaNombre = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colAreaNombre = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colAreaSolicitudNombre = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colProductoCategoria = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colProductoCodigo = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colProductoNombre = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colProductoNoInventariado = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colProductoCompuesto = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colTieneExistencia = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colMostrar = new DevExpress.XtraGrid.Columns.GridColumn();
            this.repositoryItemCheckEdit1 = new DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit();
            this.cajaBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.panelControl1 = new DevExpress.XtraEditors.PanelControl();
            this.ConfiguracionButton = new DevExpress.XtraEditors.SimpleButton();
            this.MenuSimpleButton = new DevExpress.XtraEditors.SimpleButton();
            this.separatorControl1 = new DevExpress.XtraEditors.SeparatorControl();
            this.PreciosSimpleButton = new DevExpress.XtraEditors.SimpleButton();
            this.GenerarButton = new DevExpress.XtraEditors.SimpleButton();
            this.CajaLookUpEdit = new DevExpress.XtraEditors.LookUpEdit();
            this.cajaLabel = new DevExpress.XtraEditors.LabelControl();
            ((System.ComponentModel.ISupportInitialize)(this.CartaMenuBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.CartaMenuGridControl)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.CartaMenuGridView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemCheckEdit1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cajaBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl1)).BeginInit();
            this.panelControl1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.separatorControl1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.CajaLookUpEdit.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // CartaMenuBindingSource
            // 
            this.CartaMenuBindingSource.DataSource = typeof(CajaComun.Datos.CartaMenu);
            // 
            // CartaMenuGridControl
            // 
            this.CartaMenuGridControl.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.CartaMenuGridControl.DataSource = this.CartaMenuBindingSource;
            this.CartaMenuGridControl.DContext = null;
            this.CartaMenuGridControl.EmbeddedNavigator.Margin = new System.Windows.Forms.Padding(4);
            this.CartaMenuGridControl.Location = new System.Drawing.Point(0, 56);
            this.CartaMenuGridControl.MainView = this.CartaMenuGridView;
            this.CartaMenuGridControl.Margin = new System.Windows.Forms.Padding(4);
            this.CartaMenuGridControl.MostrarBotonEliminarEnViews = null;
            this.CartaMenuGridControl.MostrarBotonImprimirEnViews = null;
            this.CartaMenuGridControl.Name = "CartaMenuGridControl";
            this.CartaMenuGridControl.RepositoryItems.AddRange(new DevExpress.XtraEditors.Repository.RepositoryItem[] {
            this.repositoryItemCheckEdit1});
            this.CartaMenuGridControl.ShowOnlyPredefinedDetails = true;
            this.CartaMenuGridControl.Size = new System.Drawing.Size(1337, 524);
            this.CartaMenuGridControl.TabIndex = 1;
            this.CartaMenuGridControl.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] {
            this.CartaMenuGridView});
            // 
            // CartaMenuGridView
            // 
            this.CartaMenuGridView.Appearance.ColumnFilterButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.CartaMenuGridView.Appearance.ColumnFilterButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.CartaMenuGridView.Appearance.ColumnFilterButton.ForeColor = System.Drawing.Color.Black;
            this.CartaMenuGridView.Appearance.ColumnFilterButton.Options.UseBackColor = true;
            this.CartaMenuGridView.Appearance.ColumnFilterButton.Options.UseBorderColor = true;
            this.CartaMenuGridView.Appearance.ColumnFilterButton.Options.UseForeColor = true;
            this.CartaMenuGridView.Appearance.ColumnFilterButtonActive.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(240)))), ((int)(((byte)(163)))));
            this.CartaMenuGridView.Appearance.ColumnFilterButtonActive.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(240)))), ((int)(((byte)(163)))));
            this.CartaMenuGridView.Appearance.ColumnFilterButtonActive.ForeColor = System.Drawing.Color.Black;
            this.CartaMenuGridView.Appearance.ColumnFilterButtonActive.Options.UseBackColor = true;
            this.CartaMenuGridView.Appearance.ColumnFilterButtonActive.Options.UseBorderColor = true;
            this.CartaMenuGridView.Appearance.ColumnFilterButtonActive.Options.UseForeColor = true;
            this.CartaMenuGridView.Appearance.Empty.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.CartaMenuGridView.Appearance.Empty.BackColor2 = System.Drawing.Color.White;
            this.CartaMenuGridView.Appearance.Empty.Options.UseBackColor = true;
            this.CartaMenuGridView.Appearance.EvenRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(173)))));
            this.CartaMenuGridView.Appearance.EvenRow.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(173)))));
            this.CartaMenuGridView.Appearance.EvenRow.ForeColor = System.Drawing.Color.Black;
            this.CartaMenuGridView.Appearance.EvenRow.Options.UseBackColor = true;
            this.CartaMenuGridView.Appearance.EvenRow.Options.UseBorderColor = true;
            this.CartaMenuGridView.Appearance.EvenRow.Options.UseForeColor = true;
            this.CartaMenuGridView.Appearance.FilterCloseButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.CartaMenuGridView.Appearance.FilterCloseButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.CartaMenuGridView.Appearance.FilterCloseButton.ForeColor = System.Drawing.Color.Black;
            this.CartaMenuGridView.Appearance.FilterCloseButton.Options.UseBackColor = true;
            this.CartaMenuGridView.Appearance.FilterCloseButton.Options.UseBorderColor = true;
            this.CartaMenuGridView.Appearance.FilterCloseButton.Options.UseForeColor = true;
            this.CartaMenuGridView.Appearance.FilterPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.CartaMenuGridView.Appearance.FilterPanel.BackColor2 = System.Drawing.Color.White;
            this.CartaMenuGridView.Appearance.FilterPanel.Font = new System.Drawing.Font("Tahoma", 10F);
            this.CartaMenuGridView.Appearance.FilterPanel.ForeColor = System.Drawing.Color.Black;
            this.CartaMenuGridView.Appearance.FilterPanel.Options.UseBackColor = true;
            this.CartaMenuGridView.Appearance.FilterPanel.Options.UseFont = true;
            this.CartaMenuGridView.Appearance.FilterPanel.Options.UseForeColor = true;
            this.CartaMenuGridView.Appearance.FixedLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(159)))), ((int)(((byte)(69)))));
            this.CartaMenuGridView.Appearance.FixedLine.Options.UseBackColor = true;
            this.CartaMenuGridView.Appearance.FocusedCell.BackColor = System.Drawing.Color.White;
            this.CartaMenuGridView.Appearance.FocusedCell.ForeColor = System.Drawing.Color.Black;
            this.CartaMenuGridView.Appearance.FocusedCell.Options.UseBackColor = true;
            this.CartaMenuGridView.Appearance.FocusedCell.Options.UseForeColor = true;
            this.CartaMenuGridView.Appearance.FocusedRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(129)))), ((int)(((byte)(152)))), ((int)(((byte)(49)))));
            this.CartaMenuGridView.Appearance.FocusedRow.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(144)))), ((int)(((byte)(167)))), ((int)(((byte)(62)))));
            this.CartaMenuGridView.Appearance.FocusedRow.Font = new System.Drawing.Font("Tahoma", 12F);
            this.CartaMenuGridView.Appearance.FocusedRow.ForeColor = System.Drawing.Color.White;
            this.CartaMenuGridView.Appearance.FocusedRow.Options.UseBackColor = true;
            this.CartaMenuGridView.Appearance.FocusedRow.Options.UseBorderColor = true;
            this.CartaMenuGridView.Appearance.FocusedRow.Options.UseFont = true;
            this.CartaMenuGridView.Appearance.FocusedRow.Options.UseForeColor = true;
            this.CartaMenuGridView.Appearance.FooterPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.CartaMenuGridView.Appearance.FooterPanel.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.CartaMenuGridView.Appearance.FooterPanel.Font = new System.Drawing.Font("Tahoma", 10F);
            this.CartaMenuGridView.Appearance.FooterPanel.ForeColor = System.Drawing.Color.Black;
            this.CartaMenuGridView.Appearance.FooterPanel.Options.UseBackColor = true;
            this.CartaMenuGridView.Appearance.FooterPanel.Options.UseBorderColor = true;
            this.CartaMenuGridView.Appearance.FooterPanel.Options.UseFont = true;
            this.CartaMenuGridView.Appearance.FooterPanel.Options.UseForeColor = true;
            this.CartaMenuGridView.Appearance.GroupButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.CartaMenuGridView.Appearance.GroupButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.CartaMenuGridView.Appearance.GroupButton.ForeColor = System.Drawing.Color.Black;
            this.CartaMenuGridView.Appearance.GroupButton.Options.UseBackColor = true;
            this.CartaMenuGridView.Appearance.GroupButton.Options.UseBorderColor = true;
            this.CartaMenuGridView.Appearance.GroupButton.Options.UseForeColor = true;
            this.CartaMenuGridView.Appearance.GroupFooter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.CartaMenuGridView.Appearance.GroupFooter.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.CartaMenuGridView.Appearance.GroupFooter.Font = new System.Drawing.Font("Tahoma", 10F);
            this.CartaMenuGridView.Appearance.GroupFooter.ForeColor = System.Drawing.Color.Black;
            this.CartaMenuGridView.Appearance.GroupFooter.Options.UseBackColor = true;
            this.CartaMenuGridView.Appearance.GroupFooter.Options.UseBorderColor = true;
            this.CartaMenuGridView.Appearance.GroupFooter.Options.UseFont = true;
            this.CartaMenuGridView.Appearance.GroupFooter.Options.UseForeColor = true;
            this.CartaMenuGridView.Appearance.GroupPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.CartaMenuGridView.Appearance.GroupPanel.BackColor2 = System.Drawing.Color.White;
            this.CartaMenuGridView.Appearance.GroupPanel.Font = new System.Drawing.Font("Tahoma", 10F);
            this.CartaMenuGridView.Appearance.GroupPanel.ForeColor = System.Drawing.Color.Black;
            this.CartaMenuGridView.Appearance.GroupPanel.Options.UseBackColor = true;
            this.CartaMenuGridView.Appearance.GroupPanel.Options.UseFont = true;
            this.CartaMenuGridView.Appearance.GroupPanel.Options.UseForeColor = true;
            this.CartaMenuGridView.Appearance.GroupRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.CartaMenuGridView.Appearance.GroupRow.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.CartaMenuGridView.Appearance.GroupRow.Font = new System.Drawing.Font("Tahoma", 10F);
            this.CartaMenuGridView.Appearance.GroupRow.ForeColor = System.Drawing.Color.Black;
            this.CartaMenuGridView.Appearance.GroupRow.Options.UseBackColor = true;
            this.CartaMenuGridView.Appearance.GroupRow.Options.UseBorderColor = true;
            this.CartaMenuGridView.Appearance.GroupRow.Options.UseFont = true;
            this.CartaMenuGridView.Appearance.GroupRow.Options.UseForeColor = true;
            this.CartaMenuGridView.Appearance.HeaderPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(214)))), ((int)(((byte)(115)))));
            this.CartaMenuGridView.Appearance.HeaderPanel.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(214)))), ((int)(((byte)(115)))));
            this.CartaMenuGridView.Appearance.HeaderPanel.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold);
            this.CartaMenuGridView.Appearance.HeaderPanel.ForeColor = System.Drawing.Color.Black;
            this.CartaMenuGridView.Appearance.HeaderPanel.Options.UseBackColor = true;
            this.CartaMenuGridView.Appearance.HeaderPanel.Options.UseBorderColor = true;
            this.CartaMenuGridView.Appearance.HeaderPanel.Options.UseFont = true;
            this.CartaMenuGridView.Appearance.HeaderPanel.Options.UseForeColor = true;
            this.CartaMenuGridView.Appearance.HideSelectionRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(176)))), ((int)(((byte)(84)))));
            this.CartaMenuGridView.Appearance.HideSelectionRow.ForeColor = System.Drawing.Color.White;
            this.CartaMenuGridView.Appearance.HideSelectionRow.Options.UseBackColor = true;
            this.CartaMenuGridView.Appearance.HideSelectionRow.Options.UseForeColor = true;
            this.CartaMenuGridView.Appearance.HorzLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.CartaMenuGridView.Appearance.HorzLine.Options.UseBackColor = true;
            this.CartaMenuGridView.Appearance.OddRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(240)))), ((int)(((byte)(163)))));
            this.CartaMenuGridView.Appearance.OddRow.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(223)))), ((int)(((byte)(240)))), ((int)(((byte)(163)))));
            this.CartaMenuGridView.Appearance.OddRow.ForeColor = System.Drawing.Color.Black;
            this.CartaMenuGridView.Appearance.OddRow.Options.UseBackColor = true;
            this.CartaMenuGridView.Appearance.OddRow.Options.UseBorderColor = true;
            this.CartaMenuGridView.Appearance.OddRow.Options.UseForeColor = true;
            this.CartaMenuGridView.Appearance.Preview.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(255)))), ((int)(((byte)(220)))));
            this.CartaMenuGridView.Appearance.Preview.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(252)))), ((int)(((byte)(255)))), ((int)(((byte)(220)))));
            this.CartaMenuGridView.Appearance.Preview.Font = new System.Drawing.Font("Verdana", 7.5F);
            this.CartaMenuGridView.Appearance.Preview.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(157)))), ((int)(((byte)(177)))), ((int)(((byte)(90)))));
            this.CartaMenuGridView.Appearance.Preview.Options.UseBackColor = true;
            this.CartaMenuGridView.Appearance.Preview.Options.UseBorderColor = true;
            this.CartaMenuGridView.Appearance.Preview.Options.UseFont = true;
            this.CartaMenuGridView.Appearance.Preview.Options.UseForeColor = true;
            this.CartaMenuGridView.Appearance.Row.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(173)))));
            this.CartaMenuGridView.Appearance.Row.Font = new System.Drawing.Font("Tahoma", 12F);
            this.CartaMenuGridView.Appearance.Row.ForeColor = System.Drawing.Color.Black;
            this.CartaMenuGridView.Appearance.Row.Options.UseBackColor = true;
            this.CartaMenuGridView.Appearance.Row.Options.UseFont = true;
            this.CartaMenuGridView.Appearance.Row.Options.UseForeColor = true;
            this.CartaMenuGridView.Appearance.RowSeparator.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(229)))), ((int)(((byte)(128)))));
            this.CartaMenuGridView.Appearance.RowSeparator.BackColor2 = System.Drawing.Color.White;
            this.CartaMenuGridView.Appearance.RowSeparator.Options.UseBackColor = true;
            this.CartaMenuGridView.Appearance.SelectedRow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(144)))), ((int)(((byte)(167)))), ((int)(((byte)(62)))));
            this.CartaMenuGridView.Appearance.SelectedRow.Options.UseBackColor = true;
            this.CartaMenuGridView.Appearance.TopNewRow.BackColor = System.Drawing.Color.White;
            this.CartaMenuGridView.Appearance.TopNewRow.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Italic);
            this.CartaMenuGridView.Appearance.TopNewRow.Options.UseBackColor = true;
            this.CartaMenuGridView.Appearance.TopNewRow.Options.UseFont = true;
            this.CartaMenuGridView.Appearance.VertLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(162)))), ((int)(((byte)(194)))), ((int)(((byte)(102)))));
            this.CartaMenuGridView.Appearance.VertLine.Options.UseBackColor = true;
            this.CartaMenuGridView.Columns.AddRange(new DevExpress.XtraGrid.Columns.GridColumn[] {
            this.colCajaNombre,
            this.colAreaNombre,
            this.colAreaSolicitudNombre,
            this.colProductoCategoria,
            this.colProductoCodigo,
            this.colProductoNombre,
            this.colProductoNoInventariado,
            this.colProductoCompuesto,
            this.colTieneExistencia,
            this.colMostrar});
            this.CartaMenuGridView.DetailHeight = 431;
            this.CartaMenuGridView.GridControl = this.CartaMenuGridControl;
            this.CartaMenuGridView.Name = "CartaMenuGridView";
            this.CartaMenuGridView.OptionsBehavior.AllowDeleteRows = DevExpress.Utils.DefaultBoolean.False;
            this.CartaMenuGridView.OptionsCustomization.AllowQuickHideColumns = false;
            this.CartaMenuGridView.OptionsDetail.EnableMasterViewMode = false;
            this.CartaMenuGridView.OptionsNavigation.AutoFocusNewRow = true;
            this.CartaMenuGridView.OptionsNavigation.EnterMoveNextColumn = true;
            this.CartaMenuGridView.OptionsView.EnableAppearanceEvenRow = true;
            this.CartaMenuGridView.OptionsView.EnableAppearanceOddRow = true;
            this.CartaMenuGridView.OptionsView.RowAutoHeight = true;
            this.CartaMenuGridView.SortInfo.AddRange(new DevExpress.XtraGrid.Columns.GridColumnSortInfo[] {
            new DevExpress.XtraGrid.Columns.GridColumnSortInfo(this.colAreaNombre, DevExpress.Data.ColumnSortOrder.Ascending)});
            // 
            // colCajaNombre
            // 
            this.colCajaNombre.AppearanceHeader.Options.UseTextOptions = true;
            this.colCajaNombre.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colCajaNombre.Caption = "Caja";
            this.colCajaNombre.FieldName = "Caja.Descripcion";
            this.colCajaNombre.MinWidth = 25;
            this.colCajaNombre.Name = "colCajaNombre";
            this.colCajaNombre.OptionsColumn.AllowEdit = false;
            this.colCajaNombre.OptionsColumn.ReadOnly = true;
            this.colCajaNombre.Visible = true;
            this.colCajaNombre.VisibleIndex = 0;
            this.colCajaNombre.Width = 94;
            // 
            // colAreaNombre
            // 
            this.colAreaNombre.AppearanceHeader.Options.UseTextOptions = true;
            this.colAreaNombre.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colAreaNombre.Caption = "Área";
            this.colAreaNombre.FieldName = "Area.NombreArea";
            this.colAreaNombre.MinWidth = 25;
            this.colAreaNombre.Name = "colAreaNombre";
            this.colAreaNombre.OptionsColumn.AllowEdit = false;
            this.colAreaNombre.OptionsColumn.ReadOnly = true;
            this.colAreaNombre.Visible = true;
            this.colAreaNombre.VisibleIndex = 1;
            this.colAreaNombre.Width = 94;
            // 
            // colAreaSolicitudNombre
            // 
            this.colAreaSolicitudNombre.AppearanceHeader.Options.UseTextOptions = true;
            this.colAreaSolicitudNombre.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colAreaSolicitudNombre.Caption = "Área Solicitud";
            this.colAreaSolicitudNombre.FieldName = "AreaSolicitud.NombreArea";
            this.colAreaSolicitudNombre.MinWidth = 25;
            this.colAreaSolicitudNombre.Name = "colAreaSolicitudNombre";
            this.colAreaSolicitudNombre.OptionsColumn.AllowEdit = false;
            this.colAreaSolicitudNombre.OptionsColumn.ReadOnly = true;
            this.colAreaSolicitudNombre.Visible = true;
            this.colAreaSolicitudNombre.VisibleIndex = 2;
            this.colAreaSolicitudNombre.Width = 94;
            // 
            // colProductoCategoria
            // 
            this.colProductoCategoria.AppearanceHeader.Options.UseTextOptions = true;
            this.colProductoCategoria.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colProductoCategoria.Caption = "Categoria";
            this.colProductoCategoria.FieldName = "Producto.Categoria.Nombre";
            this.colProductoCategoria.MinWidth = 25;
            this.colProductoCategoria.Name = "colProductoCategoria";
            this.colProductoCategoria.OptionsColumn.AllowEdit = false;
            this.colProductoCategoria.OptionsColumn.ReadOnly = true;
            this.colProductoCategoria.Visible = true;
            this.colProductoCategoria.VisibleIndex = 3;
            this.colProductoCategoria.Width = 94;
            // 
            // colProductoCodigo
            // 
            this.colProductoCodigo.AppearanceCell.Options.UseTextOptions = true;
            this.colProductoCodigo.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colProductoCodigo.AppearanceHeader.Options.UseTextOptions = true;
            this.colProductoCodigo.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colProductoCodigo.Caption = "Código";
            this.colProductoCodigo.FieldName = "Producto.Codigo";
            this.colProductoCodigo.MinWidth = 25;
            this.colProductoCodigo.Name = "colProductoCodigo";
            this.colProductoCodigo.OptionsColumn.AllowEdit = false;
            this.colProductoCodigo.OptionsColumn.ReadOnly = true;
            this.colProductoCodigo.Visible = true;
            this.colProductoCodigo.VisibleIndex = 4;
            this.colProductoCodigo.Width = 94;
            // 
            // colProductoNombre
            // 
            this.colProductoNombre.AppearanceHeader.Options.UseTextOptions = true;
            this.colProductoNombre.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colProductoNombre.Caption = "Nombre";
            this.colProductoNombre.FieldName = "Producto.Nombre";
            this.colProductoNombre.MinWidth = 25;
            this.colProductoNombre.Name = "colProductoNombre";
            this.colProductoNombre.OptionsColumn.AllowEdit = false;
            this.colProductoNombre.OptionsColumn.ReadOnly = true;
            this.colProductoNombre.Visible = true;
            this.colProductoNombre.VisibleIndex = 5;
            this.colProductoNombre.Width = 94;
            // 
            // colProductoNoInventariado
            // 
            this.colProductoNoInventariado.AppearanceHeader.Options.UseTextOptions = true;
            this.colProductoNoInventariado.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colProductoNoInventariado.Caption = "No Inventariado";
            this.colProductoNoInventariado.FieldName = "Producto.NoInventariado";
            this.colProductoNoInventariado.MinWidth = 25;
            this.colProductoNoInventariado.Name = "colProductoNoInventariado";
            this.colProductoNoInventariado.OptionsColumn.AllowEdit = false;
            this.colProductoNoInventariado.OptionsColumn.ReadOnly = true;
            this.colProductoNoInventariado.Visible = true;
            this.colProductoNoInventariado.VisibleIndex = 6;
            this.colProductoNoInventariado.Width = 94;
            // 
            // colProductoCompuesto
            // 
            this.colProductoCompuesto.AppearanceHeader.Options.UseTextOptions = true;
            this.colProductoCompuesto.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colProductoCompuesto.Caption = "Compuesto";
            this.colProductoCompuesto.FieldName = "Producto.EsConformado";
            this.colProductoCompuesto.MinWidth = 25;
            this.colProductoCompuesto.Name = "colProductoCompuesto";
            this.colProductoCompuesto.OptionsColumn.AllowEdit = false;
            this.colProductoCompuesto.OptionsColumn.ReadOnly = true;
            this.colProductoCompuesto.Visible = true;
            this.colProductoCompuesto.VisibleIndex = 7;
            this.colProductoCompuesto.Width = 94;
            // 
            // colTieneExistencia
            // 
            this.colTieneExistencia.AppearanceHeader.Options.UseTextOptions = true;
            this.colTieneExistencia.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colTieneExistencia.Caption = "Tiene Existencia";
            this.colTieneExistencia.FieldName = "TieneExistencia";
            this.colTieneExistencia.MinWidth = 25;
            this.colTieneExistencia.Name = "colTieneExistencia";
            this.colTieneExistencia.OptionsColumn.AllowEdit = false;
            this.colTieneExistencia.OptionsColumn.ReadOnly = true;
            this.colTieneExistencia.Visible = true;
            this.colTieneExistencia.VisibleIndex = 8;
            this.colTieneExistencia.Width = 94;
            // 
            // colMostrar
            // 
            this.colMostrar.AppearanceHeader.Options.UseTextOptions = true;
            this.colMostrar.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colMostrar.Caption = "Mostrar";
            this.colMostrar.ColumnEdit = this.repositoryItemCheckEdit1;
            this.colMostrar.FieldName = "Mostrar";
            this.colMostrar.MinWidth = 25;
            this.colMostrar.Name = "colMostrar";
            this.colMostrar.Visible = true;
            this.colMostrar.VisibleIndex = 9;
            this.colMostrar.Width = 94;
            // 
            // repositoryItemCheckEdit1
            // 
            this.repositoryItemCheckEdit1.AutoHeight = false;
            this.repositoryItemCheckEdit1.Name = "repositoryItemCheckEdit1";
            // 
            // cajaBindingSource
            // 
            this.cajaBindingSource.DataSource = typeof(CajaComun.Datos.Caja);
            // 
            // panelControl1
            // 
            this.panelControl1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panelControl1.Controls.Add(this.ConfiguracionButton);
            this.panelControl1.Controls.Add(this.MenuSimpleButton);
            this.panelControl1.Controls.Add(this.separatorControl1);
            this.panelControl1.Controls.Add(this.PreciosSimpleButton);
            this.panelControl1.Controls.Add(this.GenerarButton);
            this.panelControl1.Controls.Add(this.CajaLookUpEdit);
            this.panelControl1.Controls.Add(this.cajaLabel);
            this.panelControl1.Location = new System.Drawing.Point(0, 0);
            this.panelControl1.Name = "panelControl1";
            this.panelControl1.Size = new System.Drawing.Size(1337, 54);
            this.panelControl1.TabIndex = 3;
            // 
            // ConfiguracionButton
            // 
            this.ConfiguracionButton.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ConfiguracionButton.Appearance.Options.UseFont = true;
            this.ConfiguracionButton.Enabled = false;
            this.ConfiguracionButton.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("ConfiguracionButton.ImageOptions.Image")));
            this.ConfiguracionButton.ImageOptions.SvgImageSize = new System.Drawing.Size(20, 20);
            this.ConfiguracionButton.Location = new System.Drawing.Point(699, 2);
            this.ConfiguracionButton.Margin = new System.Windows.Forms.Padding(12);
            this.ConfiguracionButton.Name = "ConfiguracionButton";
            this.ConfiguracionButton.Size = new System.Drawing.Size(190, 50);
            this.ConfiguracionButton.TabIndex = 4;
            this.ConfiguracionButton.Text = "Configuración";
            this.ConfiguracionButton.ToolTip = "Refresca la lista de productos para la Caja Seleccionada";
            this.ConfiguracionButton.Click += new System.EventHandler(this.ConfiguracionButton_Click);
            // 
            // MenuSimpleButton
            // 
            this.MenuSimpleButton.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MenuSimpleButton.Appearance.Options.UseFont = true;
            this.MenuSimpleButton.Dock = System.Windows.Forms.DockStyle.Right;
            this.MenuSimpleButton.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("MenuSimpleButton.ImageOptions.Image")));
            this.MenuSimpleButton.ImageOptions.SvgImageSize = new System.Drawing.Size(20, 20);
            this.MenuSimpleButton.Location = new System.Drawing.Point(1043, 2);
            this.MenuSimpleButton.Margin = new System.Windows.Forms.Padding(12);
            this.MenuSimpleButton.Name = "MenuSimpleButton";
            this.MenuSimpleButton.Size = new System.Drawing.Size(120, 50);
            this.MenuSimpleButton.TabIndex = 2;
            this.MenuSimpleButton.Text = "Menú";
            this.MenuSimpleButton.ToolTip = "Mostrar Carta Menú";
            this.MenuSimpleButton.Click += new System.EventHandler(this.MenuSimpleButton_Click);
            // 
            // separatorControl1
            // 
            this.separatorControl1.Dock = System.Windows.Forms.DockStyle.Right;
            this.separatorControl1.LineOrientation = System.Windows.Forms.Orientation.Vertical;
            this.separatorControl1.Location = new System.Drawing.Point(1163, 2);
            this.separatorControl1.Name = "separatorControl1";
            this.separatorControl1.Size = new System.Drawing.Size(38, 50);
            this.separatorControl1.TabIndex = 3;
            // 
            // PreciosSimpleButton
            // 
            this.PreciosSimpleButton.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PreciosSimpleButton.Appearance.Options.UseFont = true;
            this.PreciosSimpleButton.Dock = System.Windows.Forms.DockStyle.Right;
            this.PreciosSimpleButton.ImageOptions.Image = ((System.Drawing.Image)(resources.GetObject("PreciosSimpleButton.ImageOptions.Image")));
            this.PreciosSimpleButton.ImageOptions.SvgImageSize = new System.Drawing.Size(20, 20);
            this.PreciosSimpleButton.Location = new System.Drawing.Point(1201, 2);
            this.PreciosSimpleButton.Margin = new System.Windows.Forms.Padding(12);
            this.PreciosSimpleButton.Name = "PreciosSimpleButton";
            this.PreciosSimpleButton.Size = new System.Drawing.Size(134, 50);
            this.PreciosSimpleButton.TabIndex = 3;
            this.PreciosSimpleButton.Text = "Precios";
            this.PreciosSimpleButton.ToolTip = "Mostrar Listado Oficial de Precios";
            this.PreciosSimpleButton.Click += new System.EventHandler(this.PreciosSimpleButton_Click);
            // 
            // GenerarButton
            // 
            this.GenerarButton.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.GenerarButton.Appearance.Options.UseFont = true;
            this.GenerarButton.Enabled = false;
            this.GenerarButton.ImageOptions.SvgImage = ((DevExpress.Utils.Svg.SvgImage)(resources.GetObject("GenerarButton.ImageOptions.SvgImage")));
            this.GenerarButton.ImageOptions.SvgImageSize = new System.Drawing.Size(20, 20);
            this.GenerarButton.Location = new System.Drawing.Point(526, 2);
            this.GenerarButton.Margin = new System.Windows.Forms.Padding(12);
            this.GenerarButton.Name = "GenerarButton";
            this.GenerarButton.Size = new System.Drawing.Size(119, 50);
            this.GenerarButton.TabIndex = 1;
            this.GenerarButton.Text = "Generar";
            this.GenerarButton.ToolTip = "Refresca la lista de productos para la Caja Seleccionada";
            this.GenerarButton.Click += new System.EventHandler(this.GenerarButton_Click);
            // 
            // CajaLookUpEdit
            // 
            this.CajaLookUpEdit.Location = new System.Drawing.Point(69, 14);
            this.CajaLookUpEdit.Margin = new System.Windows.Forms.Padding(24);
            this.CajaLookUpEdit.Name = "CajaLookUpEdit";
            this.CajaLookUpEdit.Properties.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CajaLookUpEdit.Properties.Appearance.Options.UseFont = true;
            this.CajaLookUpEdit.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.CajaLookUpEdit.Properties.Columns.AddRange(new DevExpress.XtraEditors.Controls.LookUpColumnInfo[] {
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("NoCaja", "No Caja", 331, DevExpress.Utils.FormatType.None, "", true, DevExpress.Utils.HorzAlignment.Near, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default),
            new DevExpress.XtraEditors.Controls.LookUpColumnInfo("Descripcion", "Descripción", 452, DevExpress.Utils.FormatType.None, "", true, DevExpress.Utils.HorzAlignment.Near, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.Default)});
            this.CajaLookUpEdit.Properties.DataSource = this.cajaBindingSource;
            this.CajaLookUpEdit.Properties.DisplayMember = "Descripcion";
            this.CajaLookUpEdit.Properties.NullText = "";
            this.CajaLookUpEdit.Properties.ValueMember = "CajaId";
            this.CajaLookUpEdit.Size = new System.Drawing.Size(440, 30);
            this.CajaLookUpEdit.TabIndex = 0;
            this.CajaLookUpEdit.EditValueChanged += new System.EventHandler(this.CajaLookUpEdit_EditValueChanged);
            // 
            // cajaLabel
            // 
            this.cajaLabel.Appearance.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cajaLabel.Appearance.Options.UseFont = true;
            this.cajaLabel.Location = new System.Drawing.Point(17, 17);
            this.cajaLabel.Margin = new System.Windows.Forms.Padding(24);
            this.cajaLabel.Name = "cajaLabel";
            this.cajaLabel.Size = new System.Drawing.Size(47, 24);
            this.cajaLabel.TabIndex = 2;
            this.cajaLabel.Text = "Caja:";
            // 
            // CartaMenu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1337, 587);
            this.Controls.Add(this.panelControl1);
            this.Controls.Add(this.CartaMenuGridControl);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "CartaMenu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Inventarios Iniciales";
            this.Load += new System.EventHandler(this.CartaMenu_Load);
            ((System.ComponentModel.ISupportInitialize)(this.CartaMenuBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.CartaMenuGridControl)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.CartaMenuGridView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.repositoryItemCheckEdit1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cajaBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.panelControl1)).EndInit();
            this.panelControl1.ResumeLayout(false);
            this.panelControl1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.separatorControl1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.CajaLookUpEdit.Properties)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.BindingSource CartaMenuBindingSource;
        private CajaGridControl CartaMenuGridControl;
        private DevExpress.XtraGrid.Views.Grid.GridView CartaMenuGridView;
        private DevExpress.XtraGrid.Columns.GridColumn colCajaNombre;
        private DevExpress.XtraGrid.Columns.GridColumn colAreaNombre;
        private DevExpress.XtraGrid.Columns.GridColumn colAreaSolicitudNombre;
        private DevExpress.XtraGrid.Columns.GridColumn colProductoCategoria;
        private DevExpress.XtraGrid.Columns.GridColumn colProductoCodigo;
        private DevExpress.XtraGrid.Columns.GridColumn colProductoNombre;
        private DevExpress.XtraGrid.Columns.GridColumn colProductoNoInventariado;
        private DevExpress.XtraGrid.Columns.GridColumn colProductoCompuesto;
        private DevExpress.XtraGrid.Columns.GridColumn colTieneExistencia;
        private DevExpress.XtraGrid.Columns.GridColumn colMostrar;
        private DevExpress.XtraEditors.Repository.RepositoryItemCheckEdit repositoryItemCheckEdit1;
        private System.Windows.Forms.BindingSource cajaBindingSource;
        private DevExpress.XtraEditors.PanelControl panelControl1;
        private DevExpress.XtraEditors.LookUpEdit CajaLookUpEdit;
        private DevExpress.XtraEditors.LabelControl cajaLabel;
        private DevExpress.XtraEditors.SimpleButton PreciosSimpleButton;
        private DevExpress.XtraEditors.SimpleButton GenerarButton;
        private DevExpress.XtraEditors.SimpleButton MenuSimpleButton;
        private DevExpress.XtraEditors.SeparatorControl separatorControl1;
        private DevExpress.XtraEditors.SimpleButton ConfiguracionButton;
    }
}