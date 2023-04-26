using System;
using System.Linq;
using Caja.Herramientas;
using CajaComun;
using CajaComun.Datos;

namespace Caja.Informes
{
    public partial class XtraReportBase : DevExpress.XtraReports.UI.XtraReport
    {
        public string NombreReporte { get; set; }

        public XtraReportBase()
        {
            Initialize();
        }

        private void Initialize()
        {
            InitializeComponent();

            PrintingSystem.BeforeBuildPages += PrintingSystem_BeforeBuildPages;
        }

        private void PrintingSystem_BeforeBuildPages(object sender, EventArgs e)
        {
            AjustarControlesAlAnchoPagina();
        }

        protected virtual void AjustarControlesAlAnchoPagina()
        {
            var usagepagesize = Convert.ToSingle(PrintingSystem.PageSettings.UsablePageSize.Width / PrintingSystem.Document.ScaleFactor);

            NombreCentroRHLabel.WidthF = usagepagesize;
            NombreCentroPHLabel.WidthF = usagepagesize;
            NombreReporteRHLabel.WidthF = usagepagesize;
            NombreReportePHLabel.WidthF = usagepagesize;

            rPagina.LeftF = usagepagesize - rPagina.WidthF - 2;
            rFecha.LeftF = usagepagesize - rFecha.WidthF - 2;

            RHxrLine.WidthF = usagepagesize;
            PHxrLine.WidthF = usagepagesize;
            PFxrLine.WidthF = usagepagesize;

        }

        private void XtraReportBase_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            rUsuario.Text = $"Usuario: {GlobalesComunes.UsuarioActual.NombreCompleto}";

            rVersion.Text = Globales.Version;

            if (!string.IsNullOrEmpty(NombreReporte))
            {
                NombreReportePHLabel.Text = NombreReporte;
                NombreReporteRHLabel.Text = NombreReporte;
            }

            var conf = new CajaDataContext().Configuracion.FirstOrDefault();
            if (conf != null)
            {
                LogoRHPictureBox.Image = conf.Logo != null ? ImagenHelper.GetImageFromBytes(conf.Logo) : null;
                LogoPHPictureBox.Image = conf.Logo != null ? ImagenHelper.GetImageFromBytes(conf.Logo) : null;

                NombreCentroRHLabel.Text = conf.NombreCentro;
                NombreCentroPHLabel.Text = conf.NombreCentro;
            }
        }
    }
}
