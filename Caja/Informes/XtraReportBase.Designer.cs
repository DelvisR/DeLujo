namespace Caja.Informes
{
    partial class XtraReportBase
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
            this.Detail = new DevExpress.XtraReports.UI.DetailBand();
            this.TopMargin = new DevExpress.XtraReports.UI.TopMarginBand();
            this.BottomMargin = new DevExpress.XtraReports.UI.BottomMarginBand();
            this.ReportHeader = new DevExpress.XtraReports.UI.ReportHeaderBand();
            this.RHxrLine = new DevExpress.XtraReports.UI.XRLine();
            this.LogoRHPictureBox = new DevExpress.XtraReports.UI.XRPictureBox();
            this.NombreCentroRHLabel = new DevExpress.XtraReports.UI.XRLabel();
            this.NombreReporteRHLabel = new DevExpress.XtraReports.UI.XRLabel();
            this.PageHeader = new DevExpress.XtraReports.UI.PageHeaderBand();
            this.PHxrLine = new DevExpress.XtraReports.UI.XRLine();
            this.LogoPHPictureBox = new DevExpress.XtraReports.UI.XRPictureBox();
            this.NombreReportePHLabel = new DevExpress.XtraReports.UI.XRLabel();
            this.NombreCentroPHLabel = new DevExpress.XtraReports.UI.XRLabel();
            this.PageFooter = new DevExpress.XtraReports.UI.PageFooterBand();
            this.PFxrLine = new DevExpress.XtraReports.UI.XRLine();
            this.rUsuario = new DevExpress.XtraReports.UI.XRLabel();
            this.rVersion = new DevExpress.XtraReports.UI.XRLabel();
            this.rPagina = new DevExpress.XtraReports.UI.XRPageInfo();
            this.rFecha = new DevExpress.XtraReports.UI.XRPageInfo();
            this.ReportFooter = new DevExpress.XtraReports.UI.ReportFooterBand();
            ((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
            // 
            // Detail
            // 
            this.Detail.HeightF = 0F;
            this.Detail.Name = "Detail";
            this.Detail.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100F);
            this.Detail.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
            // 
            // TopMargin
            // 
            this.TopMargin.HeightF = 40F;
            this.TopMargin.Name = "TopMargin";
            this.TopMargin.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100F);
            this.TopMargin.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
            // 
            // BottomMargin
            // 
            this.BottomMargin.HeightF = 40F;
            this.BottomMargin.Name = "BottomMargin";
            this.BottomMargin.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100F);
            this.BottomMargin.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
            // 
            // ReportHeader
            // 
            this.ReportHeader.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.RHxrLine,
            this.LogoRHPictureBox,
            this.NombreCentroRHLabel,
            this.NombreReporteRHLabel});
            this.ReportHeader.HeightF = 64.16667F;
            this.ReportHeader.Name = "ReportHeader";
            // 
            // RHxrLine
            // 
            this.RHxrLine.BorderDashStyle = DevExpress.XtraPrinting.BorderDashStyle.Solid;
            this.RHxrLine.BorderWidth = 1;
            this.RHxrLine.ForeColor = System.Drawing.Color.DarkGray;
            this.RHxrLine.LocationFloat = new DevExpress.Utils.PointFloat(0F, 61F);
            this.RHxrLine.Name = "RHxrLine";
            this.RHxrLine.SizeF = new System.Drawing.SizeF(707.5607F, 2F);
            this.RHxrLine.StylePriority.UseBorderDashStyle = false;
            this.RHxrLine.StylePriority.UseBorderWidth = false;
            this.RHxrLine.StylePriority.UseForeColor = false;
            // 
            // LogoRHPictureBox
            // 
            this.LogoRHPictureBox.LocationFloat = new DevExpress.Utils.PointFloat(0F, 0F);
            this.LogoRHPictureBox.Name = "LogoRHPictureBox";
            this.LogoRHPictureBox.SizeF = new System.Drawing.SizeF(70F, 60F);
            this.LogoRHPictureBox.Sizing = DevExpress.XtraPrinting.ImageSizeMode.StretchImage;
            // 
            // NombreCentroRHLabel
            // 
            this.NombreCentroRHLabel.Font = new System.Drawing.Font("Arial", 11F, System.Drawing.FontStyle.Bold);
            this.NombreCentroRHLabel.LocationFloat = new DevExpress.Utils.PointFloat(0F, 0F);
            this.NombreCentroRHLabel.Name = "NombreCentroRHLabel";
            this.NombreCentroRHLabel.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.NombreCentroRHLabel.SizeF = new System.Drawing.SizeF(709.0001F, 23F);
            this.NombreCentroRHLabel.StylePriority.UseFont = false;
            this.NombreCentroRHLabel.StylePriority.UseTextAlignment = false;
            this.NombreCentroRHLabel.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter;
            // 
            // NombreReporteRHLabel
            // 
            this.NombreReporteRHLabel.Font = new System.Drawing.Font("Arial", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))));
            this.NombreReporteRHLabel.LocationFloat = new DevExpress.Utils.PointFloat(0F, 36.99999F);
            this.NombreReporteRHLabel.Name = "NombreReporteRHLabel";
            this.NombreReporteRHLabel.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.NombreReporteRHLabel.SizeF = new System.Drawing.SizeF(709.0001F, 23F);
            this.NombreReporteRHLabel.StylePriority.UseFont = false;
            this.NombreReporteRHLabel.StylePriority.UseTextAlignment = false;
            this.NombreReporteRHLabel.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter;
            // 
            // PageHeader
            // 
            this.PageHeader.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.PHxrLine,
            this.LogoPHPictureBox,
            this.NombreReportePHLabel,
            this.NombreCentroPHLabel});
            this.PageHeader.HeightF = 65.20834F;
            this.PageHeader.Name = "PageHeader";
            this.PageHeader.Visible = false;
            // 
            // PHxrLine
            // 
            this.PHxrLine.BorderDashStyle = DevExpress.XtraPrinting.BorderDashStyle.Solid;
            this.PHxrLine.BorderWidth = 1;
            this.PHxrLine.ForeColor = System.Drawing.Color.DarkGray;
            this.PHxrLine.LocationFloat = new DevExpress.Utils.PointFloat(0F, 60.99999F);
            this.PHxrLine.Name = "PHxrLine";
            this.PHxrLine.SizeF = new System.Drawing.SizeF(707.5607F, 2F);
            this.PHxrLine.StylePriority.UseBorderDashStyle = false;
            this.PHxrLine.StylePriority.UseBorderWidth = false;
            this.PHxrLine.StylePriority.UseForeColor = false;
            // 
            // LogoPHPictureBox
            // 
            this.LogoPHPictureBox.LocationFloat = new DevExpress.Utils.PointFloat(0F, 0F);
            this.LogoPHPictureBox.Name = "LogoPHPictureBox";
            this.LogoPHPictureBox.SizeF = new System.Drawing.SizeF(70F, 60F);
            this.LogoPHPictureBox.Sizing = DevExpress.XtraPrinting.ImageSizeMode.StretchImage;
            // 
            // NombreReportePHLabel
            // 
            this.NombreReportePHLabel.Font = new System.Drawing.Font("Arial", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))));
            this.NombreReportePHLabel.LocationFloat = new DevExpress.Utils.PointFloat(0F, 36.99999F);
            this.NombreReportePHLabel.Name = "NombreReportePHLabel";
            this.NombreReportePHLabel.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.NombreReportePHLabel.SizeF = new System.Drawing.SizeF(709.0001F, 23F);
            this.NombreReportePHLabel.StylePriority.UseFont = false;
            this.NombreReportePHLabel.StylePriority.UseTextAlignment = false;
            this.NombreReportePHLabel.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter;
            // 
            // NombreCentroPHLabel
            // 
            this.NombreCentroPHLabel.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold);
            this.NombreCentroPHLabel.LocationFloat = new DevExpress.Utils.PointFloat(0F, 0F);
            this.NombreCentroPHLabel.Name = "NombreCentroPHLabel";
            this.NombreCentroPHLabel.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.NombreCentroPHLabel.SizeF = new System.Drawing.SizeF(709.0001F, 23F);
            this.NombreCentroPHLabel.StylePriority.UseFont = false;
            this.NombreCentroPHLabel.StylePriority.UseTextAlignment = false;
            this.NombreCentroPHLabel.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter;
            // 
            // PageFooter
            // 
            this.PageFooter.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.PFxrLine,
            this.rUsuario,
            this.rVersion,
            this.rPagina,
            this.rFecha});
            this.PageFooter.HeightF = 47.14584F;
            this.PageFooter.Name = "PageFooter";
            // 
            // PFxrLine
            // 
            this.PFxrLine.BorderDashStyle = DevExpress.XtraPrinting.BorderDashStyle.Solid;
            this.PFxrLine.BorderWidth = 1;
            this.PFxrLine.ForeColor = System.Drawing.Color.DarkGray;
            this.PFxrLine.LocationFloat = new DevExpress.Utils.PointFloat(0F, 0F);
            this.PFxrLine.Name = "PFxrLine";
            this.PFxrLine.SizeF = new System.Drawing.SizeF(707.9999F, 2F);
            this.PFxrLine.StylePriority.UseBorderDashStyle = false;
            this.PFxrLine.StylePriority.UseBorderWidth = false;
            this.PFxrLine.StylePriority.UseForeColor = false;
            // 
            // rUsuario
            // 
            this.rUsuario.CanGrow = false;
            this.rUsuario.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rUsuario.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.rUsuario.LocationFloat = new DevExpress.Utils.PointFloat(0F, 3.999996F);
            this.rUsuario.Name = "rUsuario";
            this.rUsuario.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.rUsuario.SizeF = new System.Drawing.SizeF(488.3561F, 17.00003F);
            this.rUsuario.StylePriority.UseFont = false;
            this.rUsuario.StylePriority.UseTextAlignment = false;
            this.rUsuario.Text = "Usuario: X";
            this.rUsuario.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            // 
            // rVersion
            // 
            this.rVersion.CanGrow = false;
            this.rVersion.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rVersion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.rVersion.LocationFloat = new DevExpress.Utils.PointFloat(0F, 25.97917F);
            this.rVersion.Name = "rVersion";
            this.rVersion.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.rVersion.SizeF = new System.Drawing.SizeF(488.3561F, 16.99999F);
            this.rVersion.StylePriority.UseFont = false;
            this.rVersion.StylePriority.UseTextAlignment = false;
            this.rVersion.Text = "Punto de Venta Versión: 1.00.00";
            this.rVersion.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            // 
            // rPagina
            // 
            this.rPagina.Borders = DevExpress.XtraPrinting.BorderSide.None;
            this.rPagina.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rPagina.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.rPagina.Format = "Página: {0 } / {1}";
            this.rPagina.LocationFloat = new DevExpress.Utils.PointFloat(488.356F, 23.97928F);
            this.rPagina.Name = "rPagina";
            this.rPagina.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.rPagina.SizeF = new System.Drawing.SizeF(219.2048F, 18.99989F);
            this.rPagina.StylePriority.UseBorders = false;
            this.rPagina.StylePriority.UseFont = false;
            this.rPagina.StylePriority.UseTextAlignment = false;
            this.rPagina.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopRight;
            // 
            // rFecha
            // 
            this.rFecha.AnchorVertical = DevExpress.XtraReports.UI.VerticalAnchorStyles.Bottom;
            this.rFecha.Borders = DevExpress.XtraPrinting.BorderSide.None;
            this.rFecha.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rFecha.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.rFecha.Format = "Fecha de Emisión: {0:dd/MMM/yyyy}";
            this.rFecha.LocationFloat = new DevExpress.Utils.PointFloat(489.7954F, 3.999996F);
            this.rFecha.Name = "rFecha";
            this.rFecha.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
            this.rFecha.PageInfo = DevExpress.XtraPrinting.PageInfo.DateTime;
            this.rFecha.SizeF = new System.Drawing.SizeF(219.2047F, 17F);
            this.rFecha.StylePriority.UseBorders = false;
            this.rFecha.StylePriority.UseFont = false;
            this.rFecha.StylePriority.UseTextAlignment = false;
            this.rFecha.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopRight;
            // 
            // ReportFooter
            // 
            this.ReportFooter.HeightF = 0F;
            this.ReportFooter.Name = "ReportFooter";
            this.ReportFooter.Visible = false;
            // 
            // XtraReportBase
            // 
            this.Bands.AddRange(new DevExpress.XtraReports.UI.Band[] {
            this.Detail,
            this.TopMargin,
            this.BottomMargin,
            this.ReportHeader,
            this.PageHeader,
            this.PageFooter,
            this.ReportFooter});
            this.Font = new System.Drawing.Font("Arial", 11F);
            this.Margins = new System.Drawing.Printing.Margins(100, 40, 40, 40);
            this.RequestParameters = false;
            this.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
            this.Version = "12.2";
            this.BeforePrint += new System.Drawing.Printing.PrintEventHandler(this.XtraReportBase_BeforePrint);
            ((System.ComponentModel.ISupportInitialize)(this)).EndInit();

        }

        #endregion

        protected DevExpress.XtraReports.UI.XRLabel rUsuario;
        protected DevExpress.XtraReports.UI.XRLabel rVersion;
        protected DevExpress.XtraReports.UI.XRPageInfo rPagina;
        protected DevExpress.XtraReports.UI.XRPageInfo rFecha;
        protected DevExpress.XtraReports.UI.DetailBand Detail;
        protected DevExpress.XtraReports.UI.ReportHeaderBand ReportHeader;
        protected DevExpress.XtraReports.UI.PageHeaderBand PageHeader;
        protected DevExpress.XtraReports.UI.PageFooterBand PageFooter;
        protected DevExpress.XtraReports.UI.ReportFooterBand ReportFooter;
        protected DevExpress.XtraReports.UI.TopMarginBand TopMargin;
        protected DevExpress.XtraReports.UI.BottomMarginBand BottomMargin;
        protected DevExpress.XtraReports.UI.XRPictureBox LogoRHPictureBox;
        protected DevExpress.XtraReports.UI.XRLabel NombreCentroRHLabel;
        protected DevExpress.XtraReports.UI.XRLabel NombreReporteRHLabel;
        protected DevExpress.XtraReports.UI.XRLabel NombreReportePHLabel;
        protected DevExpress.XtraReports.UI.XRLabel NombreCentroPHLabel;
        protected DevExpress.XtraReports.UI.XRPictureBox LogoPHPictureBox;
        protected DevExpress.XtraReports.UI.XRLine PFxrLine;
        protected DevExpress.XtraReports.UI.XRLine RHxrLine;
        protected DevExpress.XtraReports.UI.XRLine PHxrLine;
    }
}
