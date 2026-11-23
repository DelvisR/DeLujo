using Caja.Controles;
using Caja.Herramientas;
using Caja.Informes;
using CajaComun;
using CajaComun.Datos;
using CajaComunWin.Herramientas;
using DevExpress.LookAndFeel;
using DevExpress.Utils.Menu;
using DevExpress.XtraPivotGrid;
using DevExpress.XtraReports.UI;
using System;
using System.Drawing;
using System.Linq;
using Globales = Caja.Herramientas.Globales;

namespace Caja.Interfaces
{
    public partial class Ventas : CajaForm
    {
        private CajaDataContext dc = new CajaDataContext();

        public Ventas()
        {
            InitializeComponent();

            var fecha = AppHelper.ObtenerFechaServerSql(dc);
            var ultimoTurno = dc.Turno.Any() ? dc.Turno.Max(s => s.TurnoId) : -1;

            FDesdeVtasDateTimePicker.Value = Globales.Turno != null
                ? Globales.Turno.FechaInicio
                : ultimoTurno != -1 && dc.Movimiento.Any(s => s.TurnoId == ultimoTurno)
                    ? dc.Movimiento.Where(s => s.TurnoId == ultimoTurno).Min(s => s.FechaMovimiento)
                    : fecha;

            FHastaVtaDateTimePicker.Value = dc.Movimiento.Any() ? dc.Movimiento.Max(f => f.FechaMovimiento) : fecha;

            var conf = dc.Configuracion.FirstOrDefault();
            VentasPivotGridControl.Fields["Propina"].Caption = conf != null ? conf.NombreRecargo : "Propina";

            ActualizarDatosVentasGrid();

            VentasLayoutMRUEdit.PivotControl = VentasPivotGridControl;
            VentasLayoutMRUEdit.DContext = dc;
        }

        private void ActualizarDatosVentasGrid()
        {
            var fechaDesde = FDesdeVtasDateTimePicker.Value;
            var fechaHasta = FHastaVtaDateTimePicker.Value;

            var encabezados = dc.Movimiento.Where(w => w.FechaMovimiento >= fechaDesde && w.FechaMovimiento <= fechaHasta
                            && w.TipoMovimiento.IngresaEfectivo
                            && w.EstadoRegistro != (byte)EstadoRegistro.Pendiente && w.EstadoRegistro != (byte)EstadoRegistro.Borrado)
                .Select(s => new
                {
                    s.MovimientoId,
                    porcPropina = s.MovimientoDetalle.Sum(md => md.Precio * md.CantidadProducto * (md.Movimiento.TipoMovimiento.TipoOperacion == (byte)TipoOperacion.Entrada ? -1 : 1)) != 0 ? s.Propina * 100 / s.MovimientoDetalle.Sum(md => md.Precio * md.CantidadProducto * (md.Movimiento.TipoMovimiento.TipoOperacion == (byte)TipoOperacion.Entrada ? -1 : 1)) : 0,
                    porcDescuento = s.MovimientoDetalle.Sum(md => md.Precio * md.CantidadProducto * (md.Movimiento.TipoMovimiento.TipoOperacion == (byte)TipoOperacion.Entrada ? -1 : 1)) != 0 ? s.Descuento * 100 / s.MovimientoDetalle.Sum(md => md.Precio * md.CantidadProducto * (md.Movimiento.TipoMovimiento.TipoOperacion == (byte)TipoOperacion.Entrada ? -1 : 1)) : 0
                }).ToList();

            var detalles = dc.MovimientoDetalle.Where(w => w.Movimiento.FechaMovimiento >= fechaDesde && w.Movimiento.FechaMovimiento <= fechaHasta
                                                            && w.Movimiento.TipoMovimiento.IngresaEfectivo
                                                            && w.Movimiento.EstadoRegistro != (byte)EstadoRegistro.Pendiente && w.Movimiento.EstadoRegistro != (byte)EstadoRegistro.Borrado).ToList();

            var ventas = (from m in encabezados
                          from md in detalles
                          where m.MovimientoId == md.MovimientoId
                          let cantidad = md.CantidadProducto * (md.Movimiento.TipoMovimiento.TipoOperacion == (byte)TipoOperacion.Entrada ? -1 : 1)
                          select new
                          {
                              Turno = (md.Movimiento.Turno.Descripcion + " (" + (md.Movimiento.Turno.Cerrado ? "Cerrado -> " + md.Movimiento.Turno.FechaCierre : "Abierto -> " + md.Movimiento.Turno.FechaInicio) + ")"),
                              Caja = md.Movimiento.Caja != null ? md.Movimiento.Caja.NoCaja + " (" + md.Movimiento.Caja.Descripcion + ")" : "",
                              md.Movimiento.NoMovimiento,
                              Vale = md.Movimiento.Documento,
                              FechaTurno = md.Movimiento.Turno.FechaInicio,
                              Descuento = (md.Precio * cantidad) * m.porcDescuento / 100,
                              Propina = (md.Precio * cantidad) * m.porcPropina / 100,
                              Area = md.Area.NombreArea,
                              AreaSolicitud = md.AreaSolicitud.NombreArea,
                              Categoria = md.Producto.Categoria.Nombre,
                              OrdenCategoria = md.Producto.Categoria.OrdenMenu,
                              Producto = md.Producto.Codigo,
                              md.Producto.Nombre,
                              md.Precio,
                              Cantidad = cantidad,
                              Costo = md.PrecioCosto,
                              Cliente = md.Movimiento.ClienteSuministradorRecibe != null ? md.Movimiento.ClienteSuministradorRecibe.Nombre : "",
                              Fecha = md.Movimiento.FechaMovimiento,
                              Hora = md.Movimiento.FechaMovimiento.Hour,
                              Dia = md.Movimiento.FechaMovimiento.Day,
                              Um = md.Producto.UnidadMedida.Abreviatura,
                              m.porcDescuento,
                              m.porcPropina,
                              CosPeso = md.Precio == 0 ||
                                        (md.Precio * cantidad + ((md.Precio * cantidad) * m.porcPropina / 100) - ((md.Precio * cantidad) * m.porcDescuento / 100)) == 0
                                        ? 0
                                        : (md.PrecioCosto * cantidad) / (md.Precio * cantidad + ((md.Precio * cantidad) * m.porcPropina / 100) - ((md.Precio * cantidad) * m.porcDescuento / 100))
                          }).ToList();

            MovimientoDetalleBindingSource.DataSource = ventas;

            VentasPivotGridControl.BestFit();
        }

        private void FiltrarButton_Click(object sender, EventArgs e)
        {
            using (new Wait(Globales.PantallaPrincipal, "Obteniendo Datos", "Por favor espere...", true))
            {
                ActualizarDatosVentasGrid();
            }
        }

        private void ImprimirExcelButton_Click(object sender, EventArgs e)
        {
            DevExpressHelper.ShowPreview(VentasPivotGridControl, "Reporte de Ventas", true);
        }

        private void InformeRadButton_Click(object sender, EventArgs e)
        {
            var ventaRpt = new VentasXtraReport
            {
                NombreReporte = "Informe de Venta",
                FiltrarFecha = { Value = true },
                FechaInicio = { Value = FDesdeVtasDateTimePicker.Value },
                FechaFin = { Value = FHastaVtaDateTimePicker.Value },
                Caja = { Value = 0 }
            };

            var printTool = new ReportPrintTool(ventaRpt);

            // Invoke the Print Preview form modally,  
            // and load the report document into it. 
            printTool.ShowRibbonPreviewDialog(this, UserLookAndFeel.Default);
            //printTool.ShowPreviewDialog(this, UserLookAndFeel.Default);

        }

        private void Button_ToolTipTextNeeded(object sender, Telerik.WinControls.ToolTipTextNeededEventArgs e)
        {
            switch (((Telerik.WinControls.UI.RadButtonElement)sender).Text)
            {
                case "&Filtrar":
                    e.ToolTipText = "Muestra el Informe con el rango de fechas seleccionadas";
                    break;
                case "&Ver":
                    e.ToolTipText = "Muestra el Informe en Vista Previa listo para Imprimir";
                    break;
                case "&Informe":
                    e.ToolTipText = "Informe Resumido de las Ventas";
                    break;
            }
            using (var graphics = this.CreateGraphics())
            {
                var rowSize = graphics.MeasureString(e.ToolTipText, this.Font).ToSize();
                //e.Offset = new Size(-e.ToolTipText.Length, 0);
                e.Offset = new Size(-rowSize.Width, 0);
            }
        }

        private void VentasPivotGridControl_CustomSummary(object sender, PivotGridCustomSummaryEventArgs e)
        {
            var impoCosto = 0M;
            var impoVenta = 0M;
            if (e.FieldName == "PesoCosto")
            {

                PivotDrillDownDataSource ds = e.CreateDrillDownDataSource();
                // Iterate through the records and count the orders.
                for (int i = 0; i < ds.RowCount; i++)
                {
                    PivotDrillDownDataRow row = ds[i];
                    // Get the order's total sum.
                    impoCosto += (decimal)row[fieldImporteCosto];
                    impoVenta += (decimal)row[fieldImporte];
                }
                if (impoVenta != 0)
                    e.CustomValue = (decimal.Round(impoCosto / impoVenta, 2));
                else
                    e.CustomValue = (decimal.Round((impoCosto / 1), 2));//}

            }

        }

        private void VentasPivotGridControl_PopupMenuShowing(object sender, PopupMenuShowingEventArgs e)
        {
            e.Menu.Items.Add(new DXMenuItem("Ajustar Columnas al Contenido", BestFit_ItemClick) { BeginGroup = true, Image = Properties.Resources.fit });
        }

        private void BestFit_ItemClick(object sender, EventArgs e)
        {
            VentasPivotGridControl.BestFit();
        }
    }
}