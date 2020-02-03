using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Caja.Herramientas;
using Caja.Informes;
using CajaComun;
using CajaComun.Datos;
using DevExpress.LookAndFeel;
using DevExpress.Utils;
using DevExpress.XtraPivotGrid;
using DevExpress.XtraReports.UI;

namespace Caja.Interfaces
{
    public partial class RptUtilidad : Form
    {
        public RptUtilidad()
        {
            InitializeComponent();

            using (var dc = new CajaDataContext())
            {
                var fecha = AppHelper.ObtenerFechaServerSql(dc);

                FDesdeDateTimePicker.Value = Globales.Turno != null ? Globales.Turno.FechaInicio : fecha;

                FHastaDateTimePicker.Value = dc.Movimiento.Any() ? dc.Movimiento.Max(f => f.FechaModificado) : fecha;

            }
            
            ActualizarDatosGrid();
        }

        private void ActualizarDatosGrid()
        {
            var fechaDesde = FDesdeDateTimePicker.Value;
            var fechaHasta = FHastaDateTimePicker.Value;

            var dc = new CajaDataContext();

            var movGasto = dc.MovimientoDetalle.Where(w => w.Movimiento.FechaModificado >= fechaDesde && w.Movimiento.FechaModificado <= fechaHasta
                                                        && w.Movimiento.EstadoRegistro != (byte)EstadoRegistro.Pendiente
                                                        && w.Movimiento.EstadoRegistro != (byte)EstadoRegistro.Borrado
                                                        && w.Movimiento.TipoMovimiento.GrupoEstadoResultado == (byte)GrupoEstadoResultado.Gastos).ToList()
                                            .Select(s => new
                                            {
                                                Turno = (s.Movimiento.Turno.Descripcion + " (" + (s.Movimiento.Turno.Cerrado ? "Cerrado -> " + s.Movimiento.Turno.FechaCierre : "Abierto -> " + s.Movimiento.Turno.FechaInicio) + ")"),
                                                Area = s.Movimiento.AreaRecibe !=null  ? s.Movimiento.AreaRecibe.NombreArea : s.Movimiento.AreaEnvia.NombreArea,
                                                //No es al Costo, es Salida y Cantidad > 0
                                                IngresoBruto =0.00M,
                                                //No es al Costo, es Entrada o (Es Salida y Cantidad <0) 
                                                Devolucion = 0.00M,
                                                Costo = 0.00M,
                                                DevolucionCosto = 0.00M,
                                                Gasto = (s.CantidadProducto > 0 ? s.PrecioCosto : 0) * s.CantidadProducto,
                                                DevolucionGasto =(s.CantidadProducto < 0? s.PrecioCosto: 0)*s.CantidadProducto

                                     }).ToList();

            var movs = dc.MovimientoDetalle.Where(w => w.Movimiento.FechaModificado >= fechaDesde && w.Movimiento.FechaModificado <= fechaHasta
                                                        && w.Movimiento.EstadoRegistro != (byte)EstadoRegistro.Pendiente
                                                        && w.Movimiento.EstadoRegistro != (byte)EstadoRegistro.Borrado
                                                        && w.Movimiento.TipoMovimiento.GrupoEstadoResultado != (byte)GrupoEstadoResultado.Ninguno)
                                            .Select(s => new
                                                            {
                                                                Turno = (s.Movimiento.Turno.Descripcion + " (" + (s.Movimiento.Turno.Cerrado ? "Cerrado -> " + s.Movimiento.Turno.FechaCierre : "Abierto -> " + s.Movimiento.Turno.FechaInicio) + ")"),
                                                                Area = s.Area.NombreArea,
                                                                //No es al Costo, es Salida y Cantidad > 0
                                                                IngresoBruto = (s.Movimiento.TipoMovimiento.GrupoEstadoResultado == (byte)GrupoEstadoResultado.Ingresos  && s.CantidadProducto > 0 ? s.Precio : 0) * s.CantidadProducto,
                                                                //No es al Costo, es Entrada o (Es Salida y Cantidad <0) 
                                                                Devolucion = ((s.Movimiento.TipoMovimiento.GrupoEstadoResultado == (byte)GrupoEstadoResultado.Ingresos && s.CantidadProducto < 0) || s.Movimiento.TipoMovimiento.GrupoEstadoResultado == (byte)GrupoEstadoResultado.Minoraciones ? s.Precio : 0) * s.CantidadProducto,
                                                                Costo = (s.Movimiento.TipoMovimiento.GrupoEstadoResultado == (byte)GrupoEstadoResultado.Ingresos && s.CantidadProducto > 0 ? s.PrecioCosto : 0) * s.CantidadProducto,
                                                                DevolucionCosto = (s.Movimiento.TipoMovimiento.GrupoEstadoResultado == (byte)GrupoEstadoResultado.Ingresos && s.CantidadProducto < 0 ? s.PrecioCosto : 0) * s.CantidadProducto,
                                                                Gasto = 0.00M,
                                                                DevolucionGasto = 0.00M
                                                               
                                                            }).ToList();
            movGasto.AddRange(movs);
            var movFinal = movGasto.GroupBy(g => new
                                                     {
                                                         g.Turno,
                                                         g.Area})
                .Select(s => new
                                 {
                                     s.Key.Turno,
                                     s.Key.Area,
                                     IngresosBrutos = s.Sum(sm => sm.IngresoBruto),
                                     Devoluciones = s.Sum(sm => sm.Devolucion)*-1,Costos = s.Sum(sm => sm.Costo),
                                     DevolucionesCostos = s.Sum(sm => sm.DevolucionCosto),
                                     Gastos = s.Sum(sm => sm.Gasto),
                                     DevolucionesGastos = s.Sum(sm => sm.DevolucionGasto)

                                 });

            RptBindingSource.DataSource = movFinal;
            RptPivotGridControl.BestFit();
        }

        private void FiltrarButton_Click(object sender, EventArgs e)
        {
           // var dlg = new WaitDialog("Obteniendo Datos", "Por favor espere...");
            
            ActualizarDatosGrid();

         //   dlg.Close();
        }

        private void ImprimirExcelButton_Click(object sender, EventArgs e)
        {
            DevExpressHelper.ShowPreview(RptPivotGridControl, "Reporte de Utilidad", true);
        }

        //private void InformeRadButton_Click(object sender, EventArgs e)
        //{
        //    var ventaRpt = new VentasXtraReport
        //                       {
        //                           NombreReporte = "Reporte de Utilidad",
        //                           FiltrarFecha = { Value = true },
        //                           FechaInicio = {Value = FDesdeDateTimePicker.Value},
        //                           FechaFin = {Value = FHastaDateTimePicker.Value},
        //                           Caja = {Value = 0}
        //                       };

        //    var printTool = new ReportPrintTool(ventaRpt);

        //    // Invoke the Print Preview form modally,  
        //    // and load the report document into it. 
        //    printTool.ShowRibbonPreviewDialog(this, UserLookAndFeel.Default);
        //    //printTool.ShowPreviewDialog(this, UserLookAndFeel.Default);

        //}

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
                    e.ToolTipText = "Informe Resumido de las Utilidades";
                    break;
            }
            using (var graphics = this.CreateGraphics())
            {
                var rowSize = graphics.MeasureString(e.ToolTipText, this.Font).ToSize();
                //e.Offset = new Size(-e.ToolTipText.Length, 0);
                e.Offset = new Size(-rowSize.Width, 0);
            }
        }
        private void RptPivotGridControl_CustomSummary(object sender, DevExpress.XtraPivotGrid.PivotGridCustomSummaryEventArgs e)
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
                    impoCosto = (decimal)row[fieldCostoNeto];
                    impoVenta = (decimal)row[fieldVentasNetas];
                }
                if (impoVenta != 0)
                    e.CustomValue = (decimal.Round(impoCosto / impoVenta, 2));
                else
                    e.CustomValue = (decimal.Round((impoCosto / 1), 2));//}

            }
        }
    }
}
