using CajaComun.Datos;
using DevExpress.Office.Import.OpenXml;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static DevExpress.Utils.Drawing.Helpers.NativeMethods;

namespace Caja.Interfaces
{
    public partial class Deudas : Form
    {
        private CajaDataContext dc = new CajaDataContext();
        public Deudas()
        {
            InitializeComponent();
        }
        private void CargarMovimientos()
        {
            deudabindingSource.DataSource = dc.MovimientoDetalle.GroupBy(g => new { g.Movimiento, g.MovimientoId }).Select(se => new { se.Key.Movimiento.NoFactura, se.Key.Movimiento.FechaMovimiento, se.Key.Movimiento.ClienteSuministradorRecibe.Nombre, Importe=se.Sum(sm => sm.Precio * sm.CantidadProducto), se.Key.Movimiento.Cantidad,se.Key.Movimiento.Notas }).Where(w => w.NoFactura != null && w.Cantidad < w.Importe);
        }

        private void Deudas_Load(object sender, EventArgs e)
        {
            DeudasGridControl.DContext = dc;
            //deudabindingSource.Filter = "Movimiento.NoFactura != null && Movimiento.Cantidad < w.MovimientoDetalle.Sum(s => s.Precio * s.CantidadProducto)";
          
            CargarMovimientos();
        }
    }
}
