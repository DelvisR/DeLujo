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
            this.Platos = new DevExpress.XtraReports.UI.GroupHeaderBand();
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
            this.CajaAreaLabel = new DevExpress.XtraReports.UI.XRTableCell();
            this.xrTableCell10 = new DevExpress.XtraReports.UI.XRTableCell();
            this.MenubindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.Categorias = new DevExpress.XtraReports.UI.GroupHeaderBand();
            this.xrTable4 = new DevExpress.XtraReports.UI.XRTable();
            this.CategoriaId = new DevExpress.XtraReports.UI.XRTableRow();
            this.CatID = new DevExpress.XtraReports.UI.XRTableCell();
            ((System.ComponentModel.ISupportInitialize)(this.xrTable1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.xrTable3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.xrTable2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.MenubindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.xrTable4)).BeginInit();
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
            // ReportHeader
            // 
            this.ReportHeader.Visible = false;
            // 
            // PageHeader
            // 
            this.PageHeader.HeightF = 62.99999F;
            this.PageHeader.Visible = true;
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
            this.NombreReportePHLabel.StylePriority.UseFont = false;
            this.NombreReportePHLabel.StylePriority.UseTextAlignment = false;
            // 
            // NombreCentroPHLabel
            // 
            this.NombreCentroPHLabel.StylePriority.UseFont = false;
            this.NombreCentroPHLabel.StylePriority.UseTextAlignment = false;
            this.NombreCentroPHLabel.Text = "Menú";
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
            // Platos
            // 
            this.Platos.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.xrTable1});
            this.Platos.GroupFields.AddRange(new DevExpress.XtraReports.UI.GroupField[] {
            new DevExpress.XtraReports.UI.GroupField("Producto.Nombre", DevExpress.XtraReports.UI.XRColumnSortOrder.Ascending)});
            this.Platos.HeightF = 25F;
            this.Platos.KeepTogether = true;
            this.Platos.Name = "Platos";
            // 
            // xrTable1
            // 
            this.xrTable1.BorderColor = System.Drawing.Color.Silver;
            this.xrTable1.Borders = ((DevExpress.XtraPrinting.BorderSide)((((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Top) 
            | DevExpress.XtraPrinting.BorderSide.Right) 
            | DevExpress.XtraPrinting.BorderSide.Bottom)));
            this.xrTable1.Font = new System.Drawing.Font("Arial", 11F);
            this.xrTable1.LocationFloat = new DevExpress.Utils.PointFloat(0F, 0F);
            this.xrTable1.Name = "xrTable1";
            this.xrTable1.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrTable1.Rows.AddRange(new DevExpress.XtraReports.UI.XRTableRow[] {
            this.xrTableRow1});
            this.xrTable1.SizeF = new System.Drawing.SizeF(624.5417F, 25F);
            this.xrTable1.StylePriority.UseBorderColor = false;
            this.xrTable1.StylePriority.UseBorders = false;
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
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "Producto.Nombre")});
            this.xrTableCell2.Name = "xrTableCell2";
            this.xrTableCell2.Padding = new DevExpress.XtraPrinting.PaddingInfo(8, 2, 0, 0, 100F);
            this.xrTableCell2.StylePriority.UsePadding = false;
            this.xrTableCell2.StylePriority.UseTextAlignment = false;
            this.xrTableCell2.Text = "xrTableCell2";
            this.xrTableCell2.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            this.xrTableCell2.Weight = 2.08759291761331D;
            // 
            // xrTableCell5
            // 
            this.xrTableCell5.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "Producto.PrecioVenta")});
            this.xrTableCell5.Name = "xrTableCell5";
            this.xrTableCell5.StylePriority.UseTextAlignment = false;
            this.xrTableCell5.Text = "xrTableCell5";
            this.xrTableCell5.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
            this.xrTableCell5.Weight = 0.50321787012851926D;
            // 
            // xrTable3
            // 
            this.xrTable3.BorderColor = System.Drawing.Color.DarkGray;
            this.xrTable3.Borders = ((DevExpress.XtraPrinting.BorderSide)(((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Top) 
            | DevExpress.XtraPrinting.BorderSide.Right)));
            this.xrTable3.Font = new System.Drawing.Font("Arial", 11F);
            this.xrTable3.LocationFloat = new DevExpress.Utils.PointFloat(86.45834F, 10.00001F);
            this.xrTable3.Name = "xrTable3";
            this.xrTable3.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 2, 0, 0, 100F);
            this.xrTable3.Rows.AddRange(new DevExpress.XtraReports.UI.XRTableRow[] {
            this.xrTableRow3});
            this.xrTable3.SizeF = new System.Drawing.SizeF(584.0607F, 25F);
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
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "Producto.Categoria.Descripcion")});
            this.xrTableCell6.Font = new System.Drawing.Font("Arial", 11F, System.Drawing.FontStyle.Bold);
            this.xrTableCell6.Name = "xrTableCell6";
            this.xrTableCell6.Padding = new DevExpress.XtraPrinting.PaddingInfo(5, 2, 0, 0, 100F);
            this.xrTableCell6.StylePriority.UseBorderColor = false;
            this.xrTableCell6.StylePriority.UseFont = false;
            this.xrTableCell6.StylePriority.UsePadding = false;
            this.xrTableCell6.StylePriority.UseTextAlignment = false;
            this.xrTableCell6.Text = "xrTableCell6";
            this.xrTableCell6.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            this.xrTableCell6.Weight = 2.9340932710705969D;
            // 
            // CatPictureBox
            // 
            this.CatPictureBox.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Image", null, "Producto.Categoria.Imagen")});
            this.CatPictureBox.LocationFloat = new DevExpress.Utils.PointFloat(1.589457E-05F, 0F);
            this.CatPictureBox.Name = "CatPictureBox";
            this.CatPictureBox.SizeF = new System.Drawing.SizeF(70F, 60F);
            this.CatPictureBox.Sizing = DevExpress.XtraPrinting.ImageSizeMode.StretchImage;
            this.CatPictureBox.BeforePrint += new System.Drawing.Printing.PrintEventHandler(this.CatPictureBox_BeforePrint);
            // 
            // xrTable2
            // 
            this.xrTable2.BorderColor = System.Drawing.Color.DarkGray;
            this.xrTable2.Borders = ((DevExpress.XtraPrinting.BorderSide)((((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Top) 
            | DevExpress.XtraPrinting.BorderSide.Right) 
            | DevExpress.XtraPrinting.BorderSide.Bottom)));
            this.xrTable2.Font = new System.Drawing.Font("Arial", 11F, System.Drawing.FontStyle.Bold);
            this.xrTable2.LocationFloat = new DevExpress.Utils.PointFloat(1.589457E-05F, 75F);
            this.xrTable2.Name = "xrTable2";
            this.xrTable2.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 2, 0, 0, 100F);
            this.xrTable2.Rows.AddRange(new DevExpress.XtraReports.UI.XRTableRow[] {
            this.xrTableRow2});
            this.xrTable2.SizeF = new System.Drawing.SizeF(624.5417F, 25F);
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
            this.CajaAreaLabel,
            this.xrTableCell10});
            this.xrTableRow2.Name = "xrTableRow2";
            this.xrTableRow2.Weight = 1D;
            // 
            // CajaAreaLabel
            // 
            this.CajaAreaLabel.Name = "CajaAreaLabel";
            this.CajaAreaLabel.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.CajaAreaLabel.StylePriority.UsePadding = false;
            this.CajaAreaLabel.StylePriority.UseTextAlignment = false;
            this.CajaAreaLabel.Text = "Plato";
            this.CajaAreaLabel.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            this.CajaAreaLabel.Weight = 2.0767102536332311D;
            // 
            // xrTableCell10
            // 
            this.xrTableCell10.Name = "xrTableCell10";
            this.xrTableCell10.StylePriority.UseTextAlignment = false;
            this.xrTableCell10.Text = "Precio";
            this.xrTableCell10.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
            this.xrTableCell10.Weight = 0.50059433337684323D;
            // 
            // MenubindingSource
            // 
            this.MenubindingSource.DataSource = typeof(Inventario);
            // 
            // Categorias
            // 
            this.Categorias.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.xrTable4,
            this.CatPictureBox,
            this.xrTable2,
            this.xrTable3});
            this.Categorias.GroupFields.AddRange(new DevExpress.XtraReports.UI.GroupField[] {
            new DevExpress.XtraReports.UI.GroupField("Producto.Categoria.OrdenMenu", DevExpress.XtraReports.UI.XRColumnSortOrder.Ascending)});
            this.Categorias.KeepTogether = true;
            this.Categorias.Level = 1;
            this.Categorias.Name = "Categorias";
            // 
            // xrTable4
            // 
            this.xrTable4.BorderColor = System.Drawing.Color.DarkGray;
            this.xrTable4.Borders = ((DevExpress.XtraPrinting.BorderSide)(((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Top) 
            | DevExpress.XtraPrinting.BorderSide.Right)));
            this.xrTable4.Font = new System.Drawing.Font("Arial", 11F);
            this.xrTable4.LocationFloat = new DevExpress.Utils.PointFloat(175F, 35.00001F);
            this.xrTable4.Name = "xrTable4";
            this.xrTable4.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 2, 0, 0, 100F);
            this.xrTable4.Rows.AddRange(new DevExpress.XtraReports.UI.XRTableRow[] {
            this.CategoriaId});
            this.xrTable4.SizeF = new System.Drawing.SizeF(244.4774F, 25F);
            this.xrTable4.StylePriority.UseBorderColor = false;
            this.xrTable4.StylePriority.UseBorders = false;
            this.xrTable4.StylePriority.UseFont = false;
            this.xrTable4.StylePriority.UsePadding = false;
            this.xrTable4.StylePriority.UseTextAlignment = false;
            this.xrTable4.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleRight;
            // 
            // CategoriaId
            // 
            this.CategoriaId.Cells.AddRange(new DevExpress.XtraReports.UI.XRTableCell[] {
            this.CatID});
            this.CategoriaId.Name = "CategoriaId";
            this.CategoriaId.Visible = false;
            this.CategoriaId.Weight = 1D;
            // 
            // CatID
            // 
            this.CatID.BorderColor = System.Drawing.Color.Transparent;
            this.CatID.DataBindings.AddRange(new DevExpress.XtraReports.UI.XRBinding[] {
            new DevExpress.XtraReports.UI.XRBinding("Text", null, "Producto.Categoria.CategoriaId")});
            this.CatID.Name = "CatID";
            this.CatID.Padding = new DevExpress.XtraPrinting.PaddingInfo(5, 2, 0, 0, 100F);
            this.CatID.StylePriority.UseBorderColor = false;
            this.CatID.StylePriority.UsePadding = false;
            this.CatID.StylePriority.UseTextAlignment = false;
            this.CatID.Text = "CatID";
            this.CatID.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            this.CatID.Weight = 2.9340932710705969D;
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
            this.Platos,
            this.Categorias});
            this.DataSource = this.MenubindingSource;
            this.Font = new System.Drawing.Font("Arial", 11F, System.Drawing.FontStyle.Bold);
            this.Margins = new System.Drawing.Printing.Margins(99, 40, 40, 40);
            this.Version = "12.2";
            this.DataSourceDemanded += new System.EventHandler<System.EventArgs>(this.MenuXtraReport_DataSourceDemanded);
            this.Controls.SetChildIndex(this.Categorias, 0);
            this.Controls.SetChildIndex(this.Platos, 0);
            this.Controls.SetChildIndex(this.ReportFooter, 0);
            this.Controls.SetChildIndex(this.PageFooter, 0);
            this.Controls.SetChildIndex(this.PageHeader, 0);
            this.Controls.SetChildIndex(this.ReportHeader, 0);
            this.Controls.SetChildIndex(this.BottomMargin, 0);
            this.Controls.SetChildIndex(this.TopMargin, 0);
            this.Controls.SetChildIndex(this.Detail, 0);
            ((System.ComponentModel.ISupportInitialize)(this.xrTable1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xrTable3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xrTable2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.MenubindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.xrTable4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this)).EndInit();

            }

        #endregion

        private DevExpress.XtraReports.UI.GroupHeaderBand Platos;
        private System.Windows.Forms.BindingSource MenubindingSource;
        private DevExpress.XtraReports.UI.XRTable xrTable2;
        private DevExpress.XtraReports.UI.XRTableRow xrTableRow2;
        private DevExpress.XtraReports.UI.XRTableCell CajaAreaLabel;
        private DevExpress.XtraReports.UI.XRTableCell xrTableCell10;
        protected DevExpress.XtraReports.UI.XRPictureBox CatPictureBox;
        private DevExpress.XtraReports.UI.XRTable xrTable3;
        private DevExpress.XtraReports.UI.XRTableRow xrTableRow3;
        private DevExpress.XtraReports.UI.XRTableCell xrTableCell6;
        private DevExpress.XtraReports.UI.GroupHeaderBand Categorias;
        private DevExpress.XtraReports.UI.XRTable xrTable4;
        private DevExpress.XtraReports.UI.XRTableRow CategoriaId;
        private DevExpress.XtraReports.UI.XRTableCell CatID;
        private DevExpress.XtraReports.UI.XRTable xrTable1;
        private DevExpress.XtraReports.UI.XRTableRow xrTableRow1;
        private DevExpress.XtraReports.UI.XRTableCell xrTableCell2;
        private DevExpress.XtraReports.UI.XRTableCell xrTableCell5;

        }
    }
