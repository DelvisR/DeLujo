using CajaComun.Datos;

namespace Caja.Informes
    {
    partial class MenuXtraReport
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

        #region Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
            {
            this.components = new System.ComponentModel.Container();
            DevExpress.XtraReports.Parameters.DynamicListLookUpSettings dynamicListLookUpSettings1 = new DevExpress.XtraReports.Parameters.DynamicListLookUpSettings();
            DevExpress.XtraReports.Parameters.DynamicListLookUpSettings dynamicListLookUpSettings2 = new DevExpress.XtraReports.Parameters.DynamicListLookUpSettings();
            this.AreaBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.CajaBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.xrTable1 = new DevExpress.XtraReports.UI.XRTable();
            this.xrTableRow1 = new DevExpress.XtraReports.UI.XRTableRow();
            this.xrTableCell2 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell5 = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTable3 = new DevExpress.XtraReports.UI.XRTable();
            this.xrTableRow3 = new DevExpress.XtraReports.UI.XRTableRow();
            this.xrTableCell6 = new DevExpress.XtraReports.UI.XRTableCell();
            this.CatPictureBox = new DevExpress.XtraReports.UI.XRPictureBox();
            this.xrTable2 = new DevExpress.XtraReports.UI.XRTable();
            this.xrTableRow2 = new DevExpress.XtraReports.UI.XRTableRow();
            this.xrTableCell10 = new DevExpress.XtraReports.UI.XRTableCell();
            this.MenubindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.Categorias = new DevExpress.XtraReports.UI.GroupHeaderBand();
            this.AreaLabel = new DevExpress.XtraReports.UI.XRTable();
            this.xrTableRow5 = new DevExpress.XtraReports.UI.XRTableRow();
            this.xrTableCell1 = new DevExpress.XtraReports.UI.XRTableCell();
            this.Area = new DevExpress.XtraReports.Parameters.Parameter();
            this.xrTable5 = new DevExpress.XtraReports.UI.XRTable();
            this.xrTableRow4 = new DevExpress.XtraReports.UI.XRTableRow();
            this.PrecioPageLabel = new DevExpress.XtraReports.UI.XRTableCell();
            this.MostrarCategorias = new DevExpress.XtraReports.Parameters.Parameter();
            this.groupHeaderBand1 = new DevExpress.XtraReports.UI.GroupHeaderBand();
            this.Imagen = new DevExpress.XtraReports.UI.CalculatedField();
            this.Compuestos = new DevExpress.XtraReports.Parameters.Parameter();
            this.Caja = new DevExpress.XtraReports.Parameters.Parameter();
            ((System.ComponentModel.ISupportInitialize)(this.AreaBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.CajaBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.xrTable1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.xrTable3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.xrTable2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.MenubindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.AreaLabel)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.xrTable5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
            // 
            // rUsuario
            // 
            this.rUsuario.StylePriority.UseFont = false;
            this.rUsuario.StylePriority.UseTextAlignment = false;
            // 
            // rVersion
            // 
            this.rVersion.StylePriority.UseFont = false;
            this.rVersion.StylePriority.UseTextAlignment = false;
            this.rVersion.Text = "Punto de Venta Versión 1.0";
            // 
            // rPagina
            // 
            this.rPagina.StylePriority.UseBorders = false;
            this.rPagina.StylePriority.UseFont = false;
            this.rPagina.StylePriority.UseTextAlignment = false;
            // 
            // rFecha
            // 
            this.rFecha.StylePriority.UseBorders = false;
            this.rFecha.StylePriority.UseFont = false;
            this.rFecha.StylePriority.UseTextAlignment = false;
            // 
            // Detail
            // 
            this.Detail.SortFields.AddRange(new DevExpress.XtraReports.UI.GroupField[] {
            new DevExpress.XtraReports.UI.GroupField("Producto", DevExpress.XtraReports.UI.XRColumnSortOrder.Ascending)});
            // 
            // ReportHeader
            // 
            this.ReportHeader.Visible = false;
            // 
            // PageHeader
            // 
            this.PageHeader.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.AreaLabel,
            this.xrTable5});
            this.PageHeader.HeightF = 66.99997F;
            this.PageHeader.Visible = true;
            this.PageHeader.Controls.SetChildIndex(this.NombreCentroPHLabel, 0);
            this.PageHeader.Controls.SetChildIndex(this.NombreReportePHLabel, 0);
            this.PageHeader.Controls.SetChildIndex(this.LogoPHPictureBox, 0);
            this.PageHeader.Controls.SetChildIndex(this.PHxrLine, 0);
            this.PageHeader.Controls.SetChildIndex(this.xrTable5, 0);
            this.PageHeader.Controls.SetChildIndex(this.AreaLabel, 0);
            // 
            // ReportFooter
            // 
            this.ReportFooter.HeightF = 1.041667F;
            this.ReportFooter.KeepTogether = true;
            this.ReportFooter.PageBreak = DevExpress.XtraReports.UI.PageBreak.AfterBand;
            // 
            // NombreCentroRHLabel
            // 
            this.NombreCentroRHLabel.StylePriority.UseFont = false;
            this.NombreCentroRHLabel.StylePriority.UseTextAlignment = false;
            // 
            // NombreReporteRHLabel
            // 
            this.NombreReporteRHLabel.StylePriority.UseFont = false;
            this.NombreReporteRHLabel.StylePriority.UseTextAlignment = false;
            // 
            // NombreReportePHLabel
            // 
            this.NombreReportePHLabel.LocationFloat = new DevExpress.Utils.PointFloat(0F, 37F);
            this.NombreReportePHLabel.StylePriority.UseFont = false;
            this.NombreReportePHLabel.StylePriority.UseTextAlignment = false;
            this.NombreReportePHLabel.Text = "Menú";
            // 
            // NombreCentroPHLabel
            // 
            this.NombreCentroPHLabel.StylePriority.UseFont = false;
            this.NombreCentroPHLabel.StylePriority.UseTextAlignment = false;
            // 
            // PFxrLine
            // 
            this.PFxrLine.StylePriority.UseBorderDashStyle = false;
            this.PFxrLine.StylePriority.UseBorderWidth = false;
            this.PFxrLine.StylePriority.UseForeColor = false;
            // 
            // RHxrLine
            // 
            this.RHxrLine.StylePriority.UseBorderDashStyle = false;
            this.RHxrLine.StylePriority.UseBorderWidth = false;
            this.RHxrLine.StylePriority.UseForeColor = false;
            // 
            // PHxrLine
            // 
            this.PHxrLine.StylePriority.UseBorderDashStyle = false;
            this.PHxrLine.StylePriority.UseBorderWidth = false;
            this.PHxrLine.StylePriority.UseForeColor = false;
            // 
            // AreaBindingSource
            // 
            this.AreaBindingSource.AllowNew = false;
            // 
            // CajaBindingSource
            // 
            this.CajaBindingSource.AllowNew = false;
            // 
            // xrTable1
            // 
            this.xrTable1.BorderColor = System.Drawing.Color.Silver;
            this.xrTable1.Borders = ((DevExpress.XtraPrinting.BorderSide)((((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Top) 
            | DevExpress.XtraPrinting.BorderSide.Right) 
            | DevExpress.XtraPrinting.BorderSide.Bottom)));
            this.xrTable1.BorderWidth = 0.5F;
            this.xrTable1.Font = new System.Drawing.Font("Arial", 11F);
            this.xrTable1.LocationFloat = new DevExpress.Utils.PointFloat(0F, 0F);
            this.xrTable1.Name = "xrTable1";
            this.xrTable1.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrTable1.Rows.AddRange(new DevExpress.XtraReports.UI.XRTableRow[] {
            this.xrTableRow1});
            this.xrTable1.SizeF = new System.Drawing.SizeF(701F, 25F);
            this.xrTable1.StylePriority.UseBorderColor = false;
            this.xrTable1.StylePriority.UseBorders = false;
            this.xrTable1.StylePriority.UseBorderWidth = false;
            this.xrTable1.StylePriority.UseFont = false;
            this.xrTable1.StylePriority.UsePadding = false;
            this.xrTable1.StylePriority.UseTextAlignment = false;
            this.xrTable1.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
            // 
            // xrTableRow1
            // 
            this.xrTableRow1.Cells.AddRange(new DevExpress.XtraReports.UI.XRTableCell[] {
            this.xrTableCell2,
            this.xrTableCell5});
            this.xrTableRow1.Name = "xrTableRow1";
            this.xrTableRow1.Weight = 1D;
            // 
            // xrTableCell2
            // 
            this.xrTableCell2.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "Producto")});
            this.xrTableCell2.Name = "xrTableCell2";
            this.xrTableCell2.Padding = new DevExpress.XtraPrinting.PaddingInfo(8, 2, 0, 0, 100F);
            this.xrTableCell2.StylePriority.UsePadding = false;
            this.xrTableCell2.StylePriority.UseTextAlignment = false;
            this.xrTableCell2.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            this.xrTableCell2.Weight = 2.348133119823534D;
            // 
            // xrTableCell5
            // 
            this.xrTableCell5.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "Precio")});
            this.xrTableCell5.Name = "xrTableCell5";
            this.xrTableCell5.StylePriority.UseTextAlignment = false;
            this.xrTableCell5.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
            this.xrTableCell5.TextFormatString = "{0:#,##0.00}";
            this.xrTableCell5.Weight = 0.55985256137515593D;
            // 
            // xrTable3
            // 
            this.xrTable3.BorderColor = System.Drawing.Color.DarkGray;
            this.xrTable3.Borders = ((DevExpress.XtraPrinting.BorderSide)(((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Top) 
            | DevExpress.XtraPrinting.BorderSide.Right)));
            this.xrTable3.Font = new System.Drawing.Font("Arial", 11F);
            this.xrTable3.LocationFloat = new DevExpress.Utils.PointFloat(87.29168F, 29.16667F);
            this.xrTable3.Name = "xrTable3";
            this.xrTable3.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 2, 0, 0, 100F);
            this.xrTable3.Rows.AddRange(new DevExpress.XtraReports.UI.XRTableRow[] {
            this.xrTableRow3});
            this.xrTable3.SizeF = new System.Drawing.SizeF(478.7501F, 25F);
            this.xrTable3.StylePriority.UseBorderColor = false;
            this.xrTable3.StylePriority.UseBorders = false;
            this.xrTable3.StylePriority.UseFont = false;
            this.xrTable3.StylePriority.UsePadding = false;
            this.xrTable3.StylePriority.UseTextAlignment = false;
            this.xrTable3.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
            // 
            // xrTableRow3
            // 
            this.xrTableRow3.Cells.AddRange(new DevExpress.XtraReports.UI.XRTableCell[] {
            this.xrTableCell6});
            this.xrTableRow3.Name = "xrTableRow3";
            this.xrTableRow3.Weight = 1D;
            // 
            // xrTableCell6
            // 
            this.xrTableCell6.BorderColor = System.Drawing.Color.Transparent;
            this.xrTableCell6.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "Categoria")});
            this.xrTableCell6.Font = new System.Drawing.Font("Arial", 11F, System.Drawing.FontStyle.Bold);
            this.xrTableCell6.Name = "xrTableCell6";
            this.xrTableCell6.Padding = new DevExpress.XtraPrinting.PaddingInfo(5, 2, 0, 0, 100F);
            this.xrTableCell6.StylePriority.UseBorderColor = false;
            this.xrTableCell6.StylePriority.UseFont = false;
            this.xrTableCell6.StylePriority.UsePadding = false;
            this.xrTableCell6.StylePriority.UseTextAlignment = false;
            this.xrTableCell6.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            this.xrTableCell6.Weight = 2.9340932710705969D;
            // 
            // CatPictureBox
            // 
            this.CatPictureBox.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Image", null, "Producto.Categoria.Imagen"),
            new DevExpress.XtraReports.UI.XRBinding("ImageSource", null, "Imagen")});
            this.CatPictureBox.LocationFloat = new DevExpress.Utils.PointFloat(0F, 12.16667F);
            this.CatPictureBox.Name = "CatPictureBox";
            this.CatPictureBox.SizeF = new System.Drawing.SizeF(70F, 60F);
            this.CatPictureBox.Sizing = DevExpress.XtraPrinting.ImageSizeMode.StretchImage;
            // 
            // xrTable2
            // 
            this.xrTable2.BorderColor = System.Drawing.Color.DarkGray;
            this.xrTable2.Borders = ((DevExpress.XtraPrinting.BorderSide)((((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Top) 
            | DevExpress.XtraPrinting.BorderSide.Right) 
            | DevExpress.XtraPrinting.BorderSide.Bottom)));
            this.xrTable2.Font = new System.Drawing.Font("Arial", 11F, System.Drawing.FontStyle.Bold);
            this.xrTable2.LocationFloat = new DevExpress.Utils.PointFloat(566.0417F, 55F);
            this.xrTable2.Name = "xrTable2";
            this.xrTable2.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 2, 0, 0, 100F);
            this.xrTable2.Rows.AddRange(new DevExpress.XtraReports.UI.XRTableRow[] {
            this.xrTableRow2});
            this.xrTable2.SizeF = new System.Drawing.SizeF(134.9581F, 25F);
            this.xrTable2.StylePriority.UseBorderColor = false;
            this.xrTable2.StylePriority.UseBorders = false;
            this.xrTable2.StylePriority.UseFont = false;
            this.xrTable2.StylePriority.UsePadding = false;
            this.xrTable2.StylePriority.UseTextAlignment = false;
            this.xrTable2.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
            // 
            // xrTableRow2
            // 
            this.xrTableRow2.Cells.AddRange(new DevExpress.XtraReports.UI.XRTableCell[] {
            this.xrTableCell10});
            this.xrTableRow2.Name = "xrTableRow2";
            this.xrTableRow2.Weight = 1D;
            // 
            // xrTableCell10
            // 
            this.xrTableCell10.Borders = DevExpress.XtraPrinting.BorderSide.None;
            this.xrTableCell10.Name = "xrTableCell10";
            this.xrTableCell10.StylePriority.UseBorders = false;
            this.xrTableCell10.StylePriority.UseTextAlignment = false;
            this.xrTableCell10.Text = "Precio";
            this.xrTableCell10.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
            this.xrTableCell10.Weight = 0.50059433337684323D;
            // 
            // MenubindingSource
            // 
            this.MenubindingSource.DataSource = typeof(Caja.Informes.InformePrecio);
            // 
            // Categorias
            // 
            this.Categorias.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.CatPictureBox,
            this.xrTable2,
            this.xrTable3});
            this.Categorias.GroupFields.AddRange(new DevExpress.XtraReports.UI.GroupField[] {
            new DevExpress.XtraReports.UI.GroupField("CategoriaId", DevExpress.XtraReports.UI.XRColumnSortOrder.None)});
            this.Categorias.HeightF = 80F;
            this.Categorias.KeepTogether = true;
            this.Categorias.Level = 1;
            this.Categorias.Name = "Categorias";
            this.Categorias.Visible = false;
            // 
            // AreaLabel
            // 
            this.AreaLabel.BorderColor = System.Drawing.Color.DarkGray;
            this.AreaLabel.Borders = DevExpress.XtraPrinting.BorderSide.None;
            this.AreaLabel.Font = new System.Drawing.Font("Arial", 11F, System.Drawing.FontStyle.Bold);
            this.AreaLabel.ForeColor = System.Drawing.Color.Transparent;
            this.AreaLabel.LocationFloat = new DevExpress.Utils.PointFloat(612.6027F, 0F);
            this.AreaLabel.Name = "AreaLabel";
            this.AreaLabel.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100F);
            this.AreaLabel.Rows.AddRange(new DevExpress.XtraReports.UI.XRTableRow[] {
            this.xrTableRow5});
            this.AreaLabel.SizeF = new System.Drawing.SizeF(88.39716F, 23.00001F);
            this.AreaLabel.StylePriority.UseBorderColor = false;
            this.AreaLabel.StylePriority.UseBorders = false;
            this.AreaLabel.StylePriority.UseFont = false;
            this.AreaLabel.StylePriority.UseForeColor = false;
            this.AreaLabel.StylePriority.UsePadding = false;
            this.AreaLabel.StylePriority.UseTextAlignment = false;
            this.AreaLabel.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
            // 
            // xrTableRow5
            // 
            this.xrTableRow5.Cells.AddRange(new DevExpress.XtraReports.UI.XRTableCell[] {
            this.xrTableCell1});
            this.xrTableRow5.Name = "xrTableRow5";
            this.xrTableRow5.Weight = 1D;
            // 
            // xrTableCell1
            // 
            this.xrTableCell1.Borders = DevExpress.XtraPrinting.BorderSide.None;
            this.xrTableCell1.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "Area")});
            this.xrTableCell1.Name = "xrTableCell1";
            this.xrTableCell1.StylePriority.UseBorders = false;
            this.xrTableCell1.StylePriority.UseTextAlignment = false;
            this.xrTableCell1.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
            this.xrTableCell1.Weight = 0.50059433337684323D;
            this.xrTableCell1.BeforePrint += new System.Drawing.Printing.PrintEventHandler(this.xrTableCell1_BeforePrint);
            // 
            // Area
            // 
            this.Area.Description = "Área";
            this.Area.MultiValue = true;
            this.Area.Name = "Area";
            this.Area.SelectAllValues = true;
            this.Area.Type = typeof(int);
            dynamicListLookUpSettings1.DataMember = null;
            dynamicListLookUpSettings1.DataSource = this.AreaBindingSource;
            dynamicListLookUpSettings1.DisplayMember = "Area";
            dynamicListLookUpSettings1.FilterString = null;
            dynamicListLookUpSettings1.ValueMember = "AreaId";
            this.Area.ValueSourceSettings = dynamicListLookUpSettings1;
            // 
            // xrTable5
            // 
            this.xrTable5.BorderColor = System.Drawing.Color.DarkGray;
            this.xrTable5.Borders = ((DevExpress.XtraPrinting.BorderSide)((((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Top) 
            | DevExpress.XtraPrinting.BorderSide.Right) 
            | DevExpress.XtraPrinting.BorderSide.Bottom)));
            this.xrTable5.Font = new System.Drawing.Font("Arial", 11F, System.Drawing.FontStyle.Bold);
            this.xrTable5.LocationFloat = new DevExpress.Utils.PointFloat(566.0419F, 37.99998F);
            this.xrTable5.Name = "xrTable5";
            this.xrTable5.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 2, 0, 0, 100F);
            this.xrTable5.Rows.AddRange(new DevExpress.XtraReports.UI.XRTableRow[] {
            this.xrTableRow4});
            this.xrTable5.SizeF = new System.Drawing.SizeF(134.9581F, 25F);
            this.xrTable5.StylePriority.UseBorderColor = false;
            this.xrTable5.StylePriority.UseBorders = false;
            this.xrTable5.StylePriority.UseFont = false;
            this.xrTable5.StylePriority.UsePadding = false;
            this.xrTable5.StylePriority.UseTextAlignment = false;
            this.xrTable5.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
            // 
            // xrTableRow4
            // 
            this.xrTableRow4.Cells.AddRange(new DevExpress.XtraReports.UI.XRTableCell[] {
            this.PrecioPageLabel});
            this.xrTableRow4.Name = "xrTableRow4";
            this.xrTableRow4.Weight = 1D;
            // 
            // PrecioPageLabel
            // 
            this.PrecioPageLabel.Borders = DevExpress.XtraPrinting.BorderSide.None;
            this.PrecioPageLabel.Name = "PrecioPageLabel";
            this.PrecioPageLabel.StylePriority.UseBorders = false;
            this.PrecioPageLabel.StylePriority.UseTextAlignment = false;
            this.PrecioPageLabel.Text = "Precio";
            this.PrecioPageLabel.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
            this.PrecioPageLabel.Visible = false;
            this.PrecioPageLabel.Weight = 0.50059433337684323D;
            // 
            // MostrarCategorias
            // 
            this.MostrarCategorias.Description = "Categorías";
            this.MostrarCategorias.Name = "MostrarCategorias";
            this.MostrarCategorias.Type = typeof(bool);
            this.MostrarCategorias.ValueInfo = "True";
            // 
            // groupHeaderBand1
            // 
            this.groupHeaderBand1.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.xrTable1});
            this.groupHeaderBand1.GroupFields.AddRange(new DevExpress.XtraReports.UI.GroupField[] {
            new DevExpress.XtraReports.UI.GroupField("ProductoId", DevExpress.XtraReports.UI.XRColumnSortOrder.None)});
            this.groupHeaderBand1.HeightF = 25F;
            this.groupHeaderBand1.Name = "groupHeaderBand1";
            // 
            // Imagen
            // 
            this.Imagen.Expression = "[Imagen]";
            this.Imagen.Name = "Imagen";
            // 
            // Compuestos
            // 
            this.Compuestos.Description = "Compuestos";
            this.Compuestos.Name = "Compuestos";
            this.Compuestos.Type = typeof(bool);
            this.Compuestos.ValueInfo = "True";
            // 
            // Caja
            // 
            this.Caja.Description = "Caja";
            this.Caja.MultiValue = true;
            this.Caja.Name = "Caja";
            this.Caja.SelectAllValues = true;
            this.Caja.Type = typeof(int);
            dynamicListLookUpSettings2.DataMember = null;
            dynamicListLookUpSettings2.DataSource = this.CajaBindingSource;
            dynamicListLookUpSettings2.DisplayMember = "Caja";
            dynamicListLookUpSettings2.FilterString = null;
            dynamicListLookUpSettings2.SortMember = null;
            dynamicListLookUpSettings2.ValueMember = "CajaId";
            this.Caja.ValueSourceSettings = dynamicListLookUpSettings2;
            // 
            // MenuXtraReport
            // 
            this.Bands.AddRange(new DevExpress.XtraReports.UI.Band[] {
            this.Detail,
            this.TopMargin,
            this.BottomMargin,
            this.ReportHeader,
            this.PageHeader,
            this.PageFooter,
            this.ReportFooter,
            this.Categorias,
            this.groupHeaderBand1});
            this.CalculatedFields.AddRange(new DevExpress.XtraReports.UI.CalculatedField[] {
            this.Imagen});
            this.ComponentStorage.AddRange(new System.ComponentModel.IComponent[] {
            this.AreaBindingSource,
            this.CajaBindingSource});
            this.DataSource = this.MenubindingSource;
            this.FilterString = "[AreaId] In (?Area) And [CajaId] In (?Caja)";
            this.Font = new System.Drawing.Font("Arial", 11F, System.Drawing.FontStyle.Bold);
            this.Margins = new System.Drawing.Printing.Margins(99, 40, 40, 40);
            this.ParameterPanelLayoutItems.AddRange(new DevExpress.XtraReports.Parameters.ParameterPanelLayoutItem[] {
            new DevExpress.XtraReports.Parameters.ParameterLayoutItem(this.Caja, DevExpress.XtraReports.Parameters.Orientation.Horizontal),
            new DevExpress.XtraReports.Parameters.ParameterLayoutItem(this.Area, DevExpress.XtraReports.Parameters.Orientation.Horizontal),
            new DevExpress.XtraReports.Parameters.ParameterLayoutItem(this.MostrarCategorias, DevExpress.XtraReports.Parameters.Orientation.Horizontal),
            new DevExpress.XtraReports.Parameters.ParameterLayoutItem(this.Compuestos, DevExpress.XtraReports.Parameters.Orientation.Horizontal)});
            this.Parameters.AddRange(new DevExpress.XtraReports.Parameters.Parameter[] {
            this.Caja,
            this.Area,
            this.MostrarCategorias,
            this.Compuestos});
            this.RequestParameters = true;
            this.Version = "22.1";
            this.DataSourceDemanded += new System.EventHandler<System.EventArgs>(this.MenuXtraReport_DataSourceDemanded);
            this.BeforePrint += new System.Drawing.Printing.PrintEventHandler(this.MenuXtraReport_BeforePrint);
            this.Controls.SetChildIndex(this.groupHeaderBand1, 0);
            this.Controls.SetChildIndex(this.Categorias, 0);
            this.Controls.SetChildIndex(this.ReportFooter, 0);
            this.Controls.SetChildIndex(this.PageFooter, 0);
            this.Controls.SetChildIndex(this.PageHeader, 0);
            this.Controls.SetChildIndex(this.ReportHeader, 0);
            this.Controls.SetChildIndex(this.BottomMargin, 0);
            this.Controls.SetChildIndex(this.TopMargin, 0);
            this.Controls.SetChildIndex(this.Detail, 0);
            ((System.ComponentModel.ISupportInitialize)(this.AreaBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.CajaBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xrTable1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xrTable3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xrTable2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.MenubindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.AreaLabel)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xrTable5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this)).EndInit();

            }

        #endregion
        private System.Windows.Forms.BindingSource MenubindingSource;
        private DevExpress.XtraReports.UI.XRTable xrTable2;
        private DevExpress.XtraReports.UI.XRTableRow xrTableRow2;
        private DevExpress.XtraReports.UI.XRTableCell xrTableCell10;
        protected DevExpress.XtraReports.UI.XRPictureBox CatPictureBox;
        private DevExpress.XtraReports.UI.XRTable xrTable3;
        private DevExpress.XtraReports.UI.XRTableRow xrTableRow3;
        private DevExpress.XtraReports.UI.XRTableCell xrTableCell6;
        private DevExpress.XtraReports.UI.GroupHeaderBand Categorias;
        private DevExpress.XtraReports.UI.XRTable xrTable1;
        private DevExpress.XtraReports.UI.XRTableRow xrTableRow1;
        private DevExpress.XtraReports.UI.XRTableCell xrTableCell2;
        private DevExpress.XtraReports.UI.XRTableCell xrTableCell5;
        private DevExpress.XtraReports.Parameters.Parameter Area;
        private DevExpress.XtraReports.UI.XRTable xrTable5;
        private DevExpress.XtraReports.UI.XRTableRow xrTableRow4;
        private DevExpress.XtraReports.UI.XRTableCell PrecioPageLabel;
        private DevExpress.XtraReports.Parameters.Parameter MostrarCategorias;
        private System.Windows.Forms.BindingSource AreaBindingSource;
        private DevExpress.XtraReports.UI.GroupHeaderBand groupHeaderBand1;
        private DevExpress.XtraReports.UI.XRTable AreaLabel;
        private DevExpress.XtraReports.UI.XRTableRow xrTableRow5;
        private DevExpress.XtraReports.UI.XRTableCell xrTableCell1;
        private DevExpress.XtraReports.UI.CalculatedField Imagen;
        private DevExpress.XtraReports.Parameters.Parameter Compuestos;
        private DevExpress.XtraReports.Parameters.Parameter Caja;
        private System.Windows.Forms.BindingSource CajaBindingSource;
    }
    }
