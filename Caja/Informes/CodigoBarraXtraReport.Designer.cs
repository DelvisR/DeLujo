namespace Caja.Informes
{
    partial class CodigoBarraXtraReport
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
            DevExpress.XtraPrinting.BarCode.Code128Generator code128Generator1 = new DevExpress.XtraPrinting.BarCode.Code128Generator();
            this.xrBarCode1 = new DevExpress.XtraReports.UI.XRBarCode();
            this.bindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            this.xrLabel1 = new DevExpress.XtraReports.UI.XRLabel();
            this.xrLabel2 = new DevExpress.XtraReports.UI.XRLabel();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSource1)).BeginInit();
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
            this.Detail.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.xrLabel2,
            this.xrLabel1,
            this.xrBarCode1});
            this.Detail.HeightF = 112.375F;
            this.Detail.MultiColumn.ColumnCount = 3;
            this.Detail.MultiColumn.Layout = DevExpress.XtraPrinting.ColumnLayout.AcrossThenDown;
            this.Detail.MultiColumn.Mode = DevExpress.XtraReports.UI.MultiColumnMode.UseColumnCount;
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
            this.NombreReporteRHLabel.Text = "Códigos de Barra";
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
            // xrBarCode1
            // 
            this.xrBarCode1.AutoModule = true;
            this.xrBarCode1.Borders = ((DevExpress.XtraPrinting.BorderSide)((((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Top) 
            | DevExpress.XtraPrinting.BorderSide.Right) 
            | DevExpress.XtraPrinting.BorderSide.Bottom)));
            this.xrBarCode1.ExpressionBindings.AddRange(new DevExpress.XtraReports.UI.ExpressionBinding[] {
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Producto].[Codigo]")});
            this.xrBarCode1.LocationFloat = new DevExpress.Utils.PointFloat(0F, 0F);
            this.xrBarCode1.Name = "xrBarCode1";
            this.xrBarCode1.Padding = new DevExpress.XtraPrinting.PaddingInfo(10, 10, 0, 0, 100F);
            this.xrBarCode1.SizeF = new System.Drawing.SizeF(226.6667F, 75F);
            this.xrBarCode1.StylePriority.UseBorders = false;
            this.xrBarCode1.Symbology = code128Generator1;
            // 
            // bindingSource1
            // 
            this.bindingSource1.DataSource = typeof(CajaComun.Datos.Producto);
            // 
            // xrLabel1
            // 
            this.xrLabel1.CanGrow = false;
            this.xrLabel1.ExpressionBindings.AddRange(new DevExpress.XtraReports.UI.ExpressionBinding[] {
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Producto].[Abreviatura]")});
            this.xrLabel1.Font = new System.Drawing.Font("Arial", 8F);
            this.xrLabel1.LocationFloat = new DevExpress.Utils.PointFloat(0F, 75F);
            this.xrLabel1.Name = "xrLabel1";
            this.xrLabel1.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrLabel1.SizeF = new System.Drawing.SizeF(165F, 23F);
            this.xrLabel1.StylePriority.UseFont = false;
            this.xrLabel1.WordWrap = false;
            // 
            // xrLabel2
            // 
            this.xrLabel2.CanGrow = false;
            this.xrLabel2.ExpressionBindings.AddRange(new DevExpress.XtraReports.UI.ExpressionBinding[] {
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[Precio]")});
            this.xrLabel2.Font = new System.Drawing.Font("Arial", 8F);
            this.xrLabel2.LocationFloat = new DevExpress.Utils.PointFloat(175.8333F, 75F);
            this.xrLabel2.Name = "xrLabel2";
            this.xrLabel2.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.xrLabel2.SizeF = new System.Drawing.SizeF(50.83334F, 23F);
            this.xrLabel2.StylePriority.UseFont = false;
            this.xrLabel2.StylePriority.UseTextAlignment = false;
            this.xrLabel2.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopRight;
            this.xrLabel2.TextFormatString = "{0: $ #,###.00}";
            this.xrLabel2.WordWrap = false;
            // 
            // CodigoBarraXtraReport
            // 
            this.Bands.AddRange(new DevExpress.XtraReports.UI.Band[] {
            this.Detail,
            this.TopMargin,
            this.BottomMargin,
            this.ReportHeader,
            this.PageHeader,
            this.PageFooter,
            this.ReportFooter});
            this.ComponentStorage.AddRange(new System.ComponentModel.IComponent[] {
            this.bindingSource1});
            this.DataSource = this.bindingSource1;
            this.Version = "22.1";
            this.DataSourceDemanded += new System.EventHandler<System.EventArgs>(this.CodigoBarraXtraReport_DataSourceDemanded);
            ((System.ComponentModel.ISupportInitialize)(this.bindingSource1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this)).EndInit();

        }


        #endregion

        private DevExpress.XtraReports.UI.XRLabel xrLabel2;
        private DevExpress.XtraReports.UI.XRLabel xrLabel1;
        private DevExpress.XtraReports.UI.XRBarCode xrBarCode1;
        private System.Windows.Forms.BindingSource bindingSource1;
    }
}
