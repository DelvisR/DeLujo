using Caja.Herramientas;
using CajaComun;
using CajaComun.Datos;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using System;
using System.Linq;

namespace Caja.Informes
{
    public partial class VentasXtraReport : XtraReportBase
    {
        //private List<Ventas> ventas = new List<Ventas>();
        CajaDataContext dc = new CajaDataContext();

        public VentasXtraReport()
        {
            InitializeComponent();

            NombreReporte = "Informe de Ventas";

            var turnos = dc.Turno.OrderBy(t => t.Cerrado).ThenByDescending(s => s.FechaCierre).Select(s => new { s.TurnoId, Descripcion = (s.Descripcion + " (" + (s.Cerrado ? "Cerrado -> " + s.FechaCierre : "Abierto -> " + s.FechaInicio) + ")") }).ToList();
            turnos.Insert(0, new { TurnoId = 0, Descripcion = "Cualquiera" });

            var cajas = dc.Caja.OrderBy(s => s.NoCaja).Select(s => new { s.CajaId, Descripcion = (s.NoCaja + " - " + s.Descripcion) }).ToList();
            cajas.Insert(0, new { CajaId = 0, Descripcion = "Todas" });

            TurnoBindingSource.DataSource = turnos;
            CajaBindingSource.DataSource = cajas;

            Turno.Value = Globales.Turno != null ? Globales.Turno.TurnoId : 0;

            Caja.Value = Globales.NoCaja != null ? Globales.NoCaja.CajaId : 0;

            var fecha = AppHelper.ObtenerFechaServerSql();

            FechaInicio.Value = Globales.Turno != null ? Globales.Turno.FechaInicio : fecha;
            FechaFin.Value = fecha;
        }

        private void VentasXtraReport_DataSourceDemanded(object sender, EventArgs e)
        {
            var encabezados = dc.Movimiento
               .Where(w => ((int)Turno.Value == 0 || (int)Turno.Value == w.TurnoId)
                           && ((int)Caja.Value == 0 || (int)Caja.Value == w.CajaId)
                           && (!(bool)FiltrarFecha.Value || (w.FechaMovimiento >= Convert.ToDateTime(FechaInicio.Value) && w.FechaMovimiento <= Convert.ToDateTime(FechaFin.Value)))
                           && w.TipoMovimiento.IngresaEfectivo
                           && w.EstadoRegistro != (byte)EstadoRegistro.Pendiente && w.EstadoRegistro != (byte)EstadoRegistro.Borrado)
               .Select(s => new
               {
                   s.MovimientoId,
                   Caja = s.Caja != null ? s.Caja.NoCaja + " (" + s.Caja.Descripcion + ")" : "",
                   Factura = s.NoFactura != null,
                   s.Propina,
                   s.Descuento,
                   ImporteTotal = s.MovimientoDetalle.Sum(q => q.Precio * q.CantidadProducto)
                   //porcPropina = s.MovimientoDetalle.Sum(md => md.Precio * md.CantidadProducto * (md.Movimiento.TipoMovimiento.TipoOperacion == (byte)TipoOperacion.Entrada ? -1 : 1)) != 0 ? s.Propina * 100 / s.MovimientoDetalle.Sum(md => md.Precio * md.CantidadProducto * (md.Movimiento.TipoMovimiento.TipoOperacion == (byte)TipoOperacion.Entrada ? -1 : 1)) : 0,
                   //porcDescuento = s.MovimientoDetalle.Sum(md => md.Precio * md.CantidadProducto * (md.Movimiento.TipoMovimiento.TipoOperacion == (byte)TipoOperacion.Entrada ? -1 : 1)) != 0 ? s.Descuento * 100 / s.MovimientoDetalle.Sum(md => md.Precio * md.CantidadProducto * (md.Movimiento.TipoMovimiento.TipoOperacion == (byte)TipoOperacion.Entrada ? -1 : 1)) : 0,
               }).ToList();

            var detalles = dc.MovimientoDetalle
                .Where(w => ((int)Turno.Value == 0 || (int)Turno.Value == w.Movimiento.TurnoId)
                            && ((int)Caja.Value == 0 || (int)Caja.Value == w.Movimiento.CajaId)
                            && (!(bool)FiltrarFecha.Value ||
                                (w.Movimiento.FechaMovimiento >= Convert.ToDateTime(FechaInicio.Value)
                                 && w.Movimiento.FechaMovimiento <= Convert.ToDateTime(FechaFin.Value)))
                            && w.Movimiento.TipoMovimiento.IngresaEfectivo &&
                            w.Movimiento.EstadoRegistro != (byte)EstadoRegistro.Pendiente &&
                            w.Movimiento.EstadoRegistro != (byte)EstadoRegistro.Borrado)
                .GroupBy(s => new { s.MovimientoId, s.AreaSolicitud.NombreArea, s.Producto.Codigo, s.Producto.Nombre, s.Precio })
                .Select(s => new
                {
                    s.Key.MovimientoId,
                    s.Key.NombreArea,
                    s.Key.Codigo,
                    s.Key.Nombre,
                    s.Key.Precio,
                    Cantidad = s.Sum(q => q.CantidadProducto * (q.Movimiento.TipoMovimiento.TipoOperacion == (byte)TipoOperacion.Entrada ? -1 : 1))
                }).ToList();

            var ventas = (from m in encabezados
                          from md in detalles
                          where m.MovimientoId == md.MovimientoId
                          let porcDetalle = m.ImporteTotal == 0 ? 0 : md.Precio * md.Cantidad * 100 / m.ImporteTotal
                          select new
                          {
                              m.Caja,
                              m.Factura,
                              Descuento = m.Descuento * porcDetalle / 100,
                              Propina = m.Propina * porcDetalle / 100,
                              Area = md.NombreArea,
                              md.Codigo,
                              md.Nombre,
                              md.Precio,
                              md.Cantidad,
                              Importe = md.Precio * md.Cantidad
                          }).GroupBy(s => new { s.Factura, s.Caja, s.Area, s.Codigo, s.Nombre, s.Precio })
                      .Select(s => new
                      {
                          s.Key.Factura,
                          s.Key.Caja,
                          s.Key.Area,
                          s.Key.Codigo,
                          s.Key.Nombre,
                          Descuento = s.Sum(q => q.Descuento),
                          Propina = s.Sum(q => q.Propina),
                          s.Key.Precio,
                          Cantidad = s.Sum(q => q.Cantidad),
                          Importe = s.Sum(q => q.Importe).Redondear((byte)TipoRedondeo.InferiorCercano05)
                      }).Where(s => s.Cantidad != 0);

            DataSource = ventas;
        }

        private void VentasXtraReport_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            CajaGroupHeader.Visible = (bool)Parameters["VerCajas"].Value;

            CajaGroupHeader.Level = CajaGroupHeader.Visible ? 3 : 0;

            CajaAreaLabel.Text = CajaGroupHeader.Visible ? "Caja / Área" : "Área";

            ProductoPrecioGroupHeader.Visible = DetallesGroupHeader.Visible = (bool)Parameters["VerDetalles"].Value;
        }

        private void VentasXtraReport_ParametersRequestBeforeShow(object sender, DevExpress.XtraReports.Parameters.ParametersRequestEventArgs e)
        {
            foreach (var info in e.ParametersInformation)
            {
                if (info.Parameter.Type == typeof(bool))
                {
                    info.Editor = new CheckEdit { Text = info.Parameter.Description };
                    info.Parameter.Description = " ";
                }

                if (info.Parameter.Type == typeof(DateTime))
                {
                    //Show a DateTime edit including the time portion for datetime parameters
                    var editor = info.Editor as DateEdit;
                    editor.Properties.Mask.EditMask = "dd/MM/yyyy h:mm t";
                    editor.Properties.Mask.UseMaskAsDisplayFormat = true;
                    editor.Properties.Mask.BeepOnError = true;
                    editor.Properties.VistaEditTime = DefaultBoolean.True;
                    editor.Properties.VistaTimeProperties.Mask.BeepOnError = true;
                    editor.Properties.VistaTimeProperties.Mask.EditMask = "h:mm t";
                    editor.Properties.VistaTimeProperties.Mask.UseMaskAsDisplayFormat = true;
                }
            }
        }

        private void PropinaTableCell_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            using (var dc = new CajaDataContext())
            {
                var conf = dc.Configuracion.FirstOrDefault();
                if (conf == null || String.IsNullOrEmpty(conf.NombreRecargo)) return;

                PropinaTableCell.Text = conf.NombreRecargo;
            }
        }
    }
}
