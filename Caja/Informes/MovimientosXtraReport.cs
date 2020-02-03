using System;
using System.Linq;
using CajaComun.Datos;
using DevExpress.XtraReports.UI;

namespace Caja.Informes
{
    public partial class MovimientosXtraReport : XtraReportBase
    {
        private readonly Movimiento _movimiento;
        private readonly CajaDataContext _dc;

        public MovimientosXtraReport(CajaDataContext dc, Movimiento movimiento, bool esConversion = false)
        {
            _dc = dc;
            _movimiento = movimiento;

            InitializeComponent();

            if (!esConversion)
            {
                labelProducto.Width += labelProductoDestino.Width;
                labelProductoCodigo.Width += labelProductoDestinoCodigo.Width;
            }
        }

        private void MovimientosXtraReport_DataSourceDemanded(object sender, EventArgs e)
        {
            DataSource = _movimiento.MovimientoDetalle;
        }

        private void EnviaRecibexrTableCell_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            var txt = sender as XRTableCell;

            if (txt.Text == "") return;

            var enviaOrecibe = txt.DataBindings[0].DataMember.Split('.')[1];

            if (Movimiento.EsArea(_movimiento.TipoMovimiento, enviaOrecibe))
            {
                var area = _dc.Area.FirstOrDefault(a => a.AreaId == int.Parse(txt.Text));
                if (area != null) txt.Text = area.NombreArea;
            }
            else if (Movimiento.EsEntidad(_movimiento.TipoMovimiento, enviaOrecibe))
            {
                var sum = _dc.ClienteSuministrador.FirstOrDefault(a => a.ClienteSuministradorId == int.Parse(txt.Text));
                if (sum != null) txt.Text = sum.Nombre;
            }
            else txt.Text = "";
        }       
    }
}
  

