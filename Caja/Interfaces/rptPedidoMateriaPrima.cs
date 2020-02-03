using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Caja.Herramientas;
using CajaComun;
using CajaComun.Datos;
using DevExpress.XtraPrinting;

namespace Caja.Interfaces
{public partial class rptPedidoMateriaPrima : Form
    {
        private CajaDataContext dc = new CajaDataContext();
        private List<Pedidos > _pedido = new List<Pedidos>();
        public rptPedidoMateriaPrima()
        {
            InitializeComponent();
            if (!HayInventario())
                throw new CajaException("No existen Movimientos de Productos");
        }
        private bool HayInventario()
        {
            var fecha = dc.Movimiento.ToList();
            return fecha.Count > 0;
        }
        private void rptPedidoMateriaPrima_Load(object sender, EventArgs e)
        {
            //MovimientoPivotGridControl.DContext = dc;
            //  areas = dc.Area.Where(p => p.EstadoRegistro == (byte)EstadoRegistro.Activo).OrderBy(o => o.NombreArea).ToList();
            ActualizarDatos();
            movimientoBindingSource.DataSource = _pedido.OrderBy(o => o.caja).ThenBy(t => t.area);
                //dc.PedidoDeMateriasPrimas.OrderBy(o => o.Caja.Nombre).ThenBy(t => t.Caja.Area.NombreArea);
               // _pedido.OrderBy(o => o.caja).ThenBy(t => t.area);
        }
    public void ActualizarDatos()
    {
        var fecha = AppHelper.ObtenerFechaServerSql(dc);
        FDesderadDateTimePicker.Value = Globales.Turno != null ? Globales.Turno.FechaInicio : fecha;
        FHastaradDateTimePicker.Value = fecha;
       // _pedido = dc.PedidoDeMateriasPrimas.ToList();
        _pedido = dc.MovimientoDetalle.Where(w => w.Movimiento.TipoMovimiento.IngresaEfectivo && w.Movimiento.FechaMovimiento >= FDesderadDateTimePicker.Value && w.Movimiento.FechaMovimiento <= FHastaradDateTimePicker.Value).ToList()
            .GroupBy(g => new
            {
                g.Movimiento,
                g.Producto,
                g.PrecioCosto,
                g.Precio

            })
            .Select(s => new Pedidos()
            {
                caja = s.Key.Movimiento.Caja.Descripcion,
                area = s.Key.Movimiento.AreaEnvia.NombreArea,
                codigo = s.Key.Producto.Codigo,
                descripcion = s.Key.Producto.Nombre,
                um = s.Key.Producto.UnidadMedida.Abreviatura,
                PrecioCosto = s.Key.PrecioCosto,
                Precio = s.Key.Precio,
                Porciento = 10,
                CantidadProducto = s.Sum(sm => sm.CantidadProducto),
                AreaId = s.Key.Movimiento.AreaEnvia.AreaId,
                ProductoId = s.Key.Producto.ProductoId

            }).ToList();
    }

    private void CerrarTurnoButton_Click(object sender, EventArgs e)
    {
        //var movimientos = dc.MovimientoDetalleReal.Where(s => s.FechaMovimiento >= FDesderadDateTimePicker.Value && s.FechaMovimiento <= FHastaradDateTimePicker.Value).ToList();
        //var usuarios = dc.Usuario.Select(s => new KeyValuePair<int, string>(s.UsuarioId, s.NombreUsuario)).ToList();
        //Movimiento.ObtenerMovimientosArbol(FDesderadDateTimePicker.Value, FHastaradDateTimePicker.Value, usuarios, ref movimientos, true);
        //IPrintable Primovimientos = (IPrintable)movimientos;
        //PrintHelper.ShowPreview(Primovimientos, nombreReporte: "Pedidos", papelHorizontal: true);
    }
}
}
