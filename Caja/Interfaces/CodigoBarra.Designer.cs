using Caja.Controles;
using CajaComun.Datos;

namespace Caja.Interfaces
{
    partial class CodigoBarra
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
            this.InventarioGridControl = new DevExpress.XtraGrid.GridControl();
            this.InventarioGridView = new DevExpress.XtraGrid.Views.Grid.GridView();
            this.colCategoria = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colArea = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colProducto = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colDescripcion = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colPrecio = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colCantidad = new DevExpress.XtraGrid.Columns.GridColumn();
            this.colInventariado = new DevExpress.XtraGrid.Columns.GridColumn();
            this.radPanel4 = new Telerik.WinControls.UI.RadPanel();
            this.ImprimirExcelButton = new Telerik.WinControls.UI.RadButton();
            ((System.ComponentModel.ISupportInitialize)(this.InventarioBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.InventarioGridControl)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.InventarioGridView)).BeginInit();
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
            this.InventarioGridControl.EmbeddedNavigator.Margin = new System.Windows.Forms.Padding(4);
            this.InventarioGridControl.Location = new System.Drawing.Point(0, 62);
            this.InventarioGridControl.MainView = this.InventarioGridView;
            this.InventarioGridControl.Margin = new System.Windows.Forms.Padding(4);
            this.InventarioGridControl.Name = "InventarioGridControl";
            this.InventarioGridControl.ShowOnlyPredefinedDetails = true;
            this.InventarioGridControl.Size = new System.Drawing.Size(1455, 532);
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
            this.colCategoria,
            this.colArea,
            this.colProducto,
            this.colDescripcion,
            this.colPrecio,
            this.colCantidad,
            this.colInventariado});
            this.InventarioGridView.DetailHeight = 431;
            this.InventarioGridView.GridControl = this.InventarioGridControl;
            this.InventarioGridView.Name = "InventarioGridView";
            this.InventarioGridView.OptionsBehavior.Editable = false;
            this.InventarioGridView.OptionsCustomization.AllowQuickHideColumns = false;
            this.InventarioGridView.OptionsDetail.EnableMasterViewMode = false;
            this.InventarioGridView.OptionsSelection.CheckBoxSelectorColumnWidth = 40;
            this.InventarioGridView.OptionsSelection.MultiSelect = true;
            this.InventarioGridView.OptionsSelection.MultiSelectMode = DevExpress.XtraGrid.Views.Grid.GridMultiSelectMode.CheckBoxRowSelect;
            this.InventarioGridView.OptionsView.RowAutoHeight = true;
            this.InventarioGridView.SortInfo.AddRange(new DevExpress.XtraGrid.Columns.GridColumnSortInfo[] {
            new DevExpress.XtraGrid.Columns.GridColumnSortInfo(this.colArea, DevExpress.Data.ColumnSortOrder.Ascending),
            new DevExpress.XtraGrid.Columns.GridColumnSortInfo(this.colCategoria, DevExpress.Data.ColumnSortOrder.Ascending)});
            this.InventarioGridView.SelectionChanged += new DevExpress.Data.SelectionChangedEventHandler(this.InventarioGridView_SelectionChanged);
            // 
            // colCategoria
            // 
            this.colCategoria.Caption = "Categoría";
            this.colCategoria.FieldName = "Producto.Categoria.Nombre";
            this.colCategoria.MinWidth = 25;
            this.colCategoria.Name = "colCategoria";
            this.colCategoria.ToolTip = "Categoría del Producto";
            this.colCategoria.Visible = true;
            this.colCategoria.VisibleIndex = 1;
            this.colCategoria.Width = 229;
            // 
            // colArea
            // 
            this.colArea.Caption = "Área";
            this.colArea.FieldName = "Area.NombreArea";
            this.colArea.MinWidth = 27;
            this.colArea.Name = "colArea";
            this.colArea.ToolTip = "Área al que pertenece";
            this.colArea.Visible = true;
            this.colArea.VisibleIndex = 2;
            this.colArea.Width = 253;
            // 
            // colProducto
            // 
            this.colProducto.Caption = "Producto";
            this.colProducto.FieldName = "Producto.Codigo";
            this.colProducto.MaxWidth = 333;
            this.colProducto.MinWidth = 27;
            this.colProducto.Name = "colProducto";
            this.colProducto.ToolTip = "Producto Compuesto";
            this.colProducto.Visible = true;
            this.colProducto.VisibleIndex = 3;
            this.colProducto.Width = 131;
            // 
            // colDescripcion
            // 
            this.colDescripcion.Caption = "Nombre";
            this.colDescripcion.FieldName = "Producto.Nombre";
            this.colDescripcion.MinWidth = 27;
            this.colDescripcion.Name = "colDescripcion";
            this.colDescripcion.OptionsColumn.AllowEdit = false;
            this.colDescripcion.OptionsColumn.TabStop = false;
            this.colDescripcion.Visible = true;
            this.colDescripcion.VisibleIndex = 4;
            this.colDescripcion.Width = 498;
            // 
            // colPrecio
            // 
            this.colPrecio.AppearanceHeader.Options.UseTextOptions = true;
            this.colPrecio.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colPrecio.Caption = "Precio";
            this.colPrecio.DisplayFormat.FormatString = "#,##0.00";
            this.colPrecio.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colPrecio.FieldName = "Precio";
            this.colPrecio.MinWidth = 25;
            this.colPrecio.Name = "colPrecio";
            this.colPrecio.Visible = true;
            this.colPrecio.VisibleIndex = 5;
            this.colPrecio.Width = 161;
            // 
            // colCantidad
            // 
            this.colCantidad.AppearanceHeader.Options.UseTextOptions = true;
            this.colCantidad.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far;
            this.colCantidad.Caption = "Cantidad";
            this.colCantidad.DisplayFormat.FormatString = "#,##0.00000";
            this.colCantidad.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            this.colCantidad.FieldName = "Cantidad";
            this.colCantidad.MinWidth = 27;
            this.colCantidad.Name = "colCantidad";
            this.colCantidad.Visible = true;
            this.colCantidad.VisibleIndex = 6;
            this.colCantidad.Width = 157;
            // 
            // colInventariado
            // 
            this.colInventariado.AppearanceCell.Options.UseTextOptions = true;
            this.colInventariado.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colInventariado.AppearanceHeader.Options.UseTextOptions = true;
            this.colInventariado.AppearanceHeader.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            this.colInventariado.Caption = "Inventariado";
            this.colInventariado.FieldName = "Inventariado";
            this.colInventariado.MinWidth = 25;
            this.colInventariado.Name = "colInventariado";
            this.colInventariado.Visible = true;
            this.colInventariado.VisibleIndex = 7;
            this.colInventariado.Width = 171;
            // 
            // radPanel4
            // 
            this.radPanel4.Controls.Add(this.ImprimirExcelButton);
            this.radPanel4.Dock = System.Windows.Forms.DockStyle.Top;
            this.radPanel4.Location = new System.Drawing.Point(0, 0);
            this.radPanel4.Margin = new System.Windows.Forms.Padding(38, 38, 38, 38);
            this.radPanel4.Name = "radPanel4";
            this.radPanel4.Size = new System.Drawing.Size(1455, 55);
            this.radPanel4.TabIndex = 7;
            // 
            // ImprimirExcelButton
            // 
            this.ImprimirExcelButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.ImprimirExcelButton.Enabled = false;
            this.ImprimirExcelButton.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ImprimirExcelButton.Image = global::Caja.Properties.Resources.print_24x24;
            this.ImprimirExcelButton.Location = new System.Drawing.Point(1334, 5);
            this.ImprimirExcelButton.Margin = new System.Windows.Forms.Padding(38, 38, 38, 38);
            this.ImprimirExcelButton.Name = "ImprimirExcelButton";
            this.ImprimirExcelButton.Size = new System.Drawing.Size(110, 44);
            this.ImprimirExcelButton.TabIndex = 22;
            this.ImprimirExcelButton.Tag = "CategoriaProductogridControl";
            this.ImprimirExcelButton.Text = "Imprimir";
            this.ImprimirExcelButton.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.ImprimirExcelButton.Click += new System.EventHandler(this.ImprimirExcelButton_Click);
            // 
            // CodigoBarra
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1455, 587);
            this.Controls.Add(this.radPanel4);
            this.Controls.Add(this.InventarioGridControl);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "CodigoBarra";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Inventarios Iniciales";
            this.Load += new System.EventHandler(this.AreaProductosConformados_Load);
            ((System.ComponentModel.ISupportInitialize)(this.InventarioBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.InventarioGridControl)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.InventarioGridView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.radPanel4)).EndInit();
            this.radPanel4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.ImprimirExcelButton)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.BindingSource InventarioBindingSource;
        private DevExpress.XtraGrid.GridControl InventarioGridControl;
        private DevExpress.XtraGrid.Views.Grid.GridView InventarioGridView;
        private DevExpress.XtraGrid.Columns.GridColumn colArea;
        private DevExpress.XtraGrid.Columns.GridColumn colProducto;
        private DevExpress.XtraGrid.Columns.GridColumn colDescripcion;
        private Telerik.WinControls.UI.RadPanel radPanel4;
        private Telerik.WinControls.UI.RadButton ImprimirExcelButton;
        private DevExpress.XtraGrid.Columns.GridColumn colCantidad;
        private DevExpress.XtraGrid.Columns.GridColumn colCategoria;
        private DevExpress.XtraGrid.Columns.GridColumn colInventariado;
        private DevExpress.XtraGrid.Columns.GridColumn colPrecio;
    }
}