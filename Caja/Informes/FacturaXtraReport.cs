using CajaComun.Datos;
using System.Linq;

namespace Caja.Informes
{
    public partial class FacturaXtraReport : XtraReportBase
    {
        private readonly Movimiento _movimiento;

        public FacturaXtraReport(Movimiento movimiento)
        {
            _movimiento = movimiento;

            InitializeComponent();

            var conf = new CajaDataContext().Configuracion.FirstOrDefault();
            if (conf != null)
            {
                NombreReporte = conf.FacturaEncabezado;
                DireccionxrTableCell.Text = conf.FacturaDireccion;
                TelefonoxrTableCell.Text = conf.FacturaTelefono;
                BancoxrTableCell.Text = conf.FacturaCuentaBancariaNombre;
                BancoNroxrTableCell.Text = conf.FacturaCuentaBancariaNumero;
                NITxrTableCell.Text = conf.FacturaNIT;

                ServicioxrTable.Visible = movimiento.Propina > 0;
                ServicioxrTableCell.Text = conf.NombreRecargo;
                DescuentoxrTable.Visible = movimiento.Descuento > 0;
            }
        }

        private void FacturaXtraReport_DataSourceDemanded(object sender, System.EventArgs e)
        {
            DataSource = _movimiento.MovimientoDetalle;
        }
    }
}
