using CajaComun;
using CajaComun.Datos;
using System.Linq;

namespace Caja.Informes
{
    public partial class FacturaTemplate1XtraReport : XtraReportBase
    {
        private readonly Movimiento _movimiento;

        public FacturaTemplate1XtraReport(Movimiento movimiento)
        {
            _movimiento = movimiento;

            InitializeComponent();

            var conf = new CajaDataContext().Configuracion.FirstOrDefault();
            if (conf != null)
            {
                NombreReporte = conf.FacturaEncabezado;
                direccion.Text = conf.FacturaDireccion;
                telefono.Text = conf.FacturaTelefono;
                nit.Text = conf.FacturaNIT;
                otrosDatosRT.Html = $"<div style='font-family:Arial; font-size:10.5pt;'>{conf.FacturaOtros}</div>";
            }

            usuario.Text = GlobalesComunes.UsuarioActual.NombreCompleto;
        }

        private void FacturaXtraReport_DataSourceDemanded(object sender, System.EventArgs e)
        {
            DataSource = _movimiento.MovimientoDetalle;
        }

        private void FacturaTemplate1XtraReport_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            Cliente.Text = _movimiento.FacturaDetalle?.Cliente ?? _movimiento.ClienteSuministradorRecibe?.Nombre;
            ClienteCI.Text = _movimiento.FacturaDetalle?.Identificacion ?? _movimiento.ClienteSuministradorRecibe?.Identificacion;
            ClienteTelefono.Text = _movimiento.FacturaDetalle?.Telefono ?? _movimiento.ClienteSuministradorRecibe?.Telefono;
            ClienteDireccion.Text = _movimiento.FacturaDetalle?.Direccion ?? _movimiento.ClienteSuministradorRecibe?.Direccion;
        }
    }
}
