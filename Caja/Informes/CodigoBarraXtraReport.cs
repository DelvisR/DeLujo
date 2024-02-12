using CajaComun.Datos;
using System;

namespace Caja.Informes
{
    public partial class CodigoBarraXtraReport : Caja.Informes.XtraReportBase
    {
        private readonly string[] _productos;

        public CodigoBarraXtraReport(string[] productos)
        {
            _productos = productos;

            InitializeComponent();
        }

        private void CodigoBarraXtraReport_DataSourceDemanded(object sender, EventArgs e)
        {
            DataSource = Producto.CargarProductosParaCodigoBarra(_productos);
        }
    }
}
