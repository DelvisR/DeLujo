using System;
using System.Collections.Generic;
using System.Linq;
using Caja.Herramientas;
using CajaComun;
using CajaComun.Datos;
using FondoCambio = CajaComun.Datos.FondoCambio;

namespace Caja.Interfaces
{
    public partial class DeclaracionEfectivos : Telerik.WinControls.UI.ShapedForm
    {
        private readonly CajaDataContext dc = new CajaDataContext();

        private readonly Configuracion configuracion;

        private readonly IEnumerable<DeclaracionEfectivo> declaracionEfectivo;
        
        private readonly List<FondoCambio> fondosCambio;

        public DeclaracionEfectivos()
        {
            InitializeComponent();

            configuracion = dc.Configuracion.FirstOrDefault();

            declaracionEfectivo = dc.DeclaracionEfectivo.Where(de => de.CajaId == Globales.NoCaja.CajaId && de.TurnoId == Globales.Turno.TurnoId);

            if (!declaracionEfectivo.Any())
            {
                foreach (var mbm in dc.MonedaBilleteMenudo.Where(mbm => mbm.TipoMoneda.EstadoRegistro == (byte)EstadoRegistro.Activo && mbm.EstadoRegistro == (byte)EstadoRegistro.Activo))
                    dc.DeclaracionEfectivo.InsertOnSubmit(new DeclaracionEfectivo
                                                              {
                                                                  CajaId = Globales.NoCaja.CajaId,
                                                                  TurnoId = Globales.Turno.TurnoId,
                                                                  MonedaBilleteMenudoId = mbm.MonedaBilleteMenudoId, 
                                                                  Cantidad = 0
                                                              });

                SalvarDatos();

                declaracionEfectivo = dc.DeclaracionEfectivo.Where(de => de.CajaId == Globales.NoCaja.CajaId && de.TurnoId == Globales.Turno.TurnoId);
            }

            DecEfectBindingSource.DataSource = declaracionEfectivo.OrderBy(s=>s.MonedaBilleteMenudo.TipoBilleteMenudo.Tipo).ThenByDescending(s => s.MonedaBilleteMenudo.TipoBilleteMenudo.Valor);

            fondosCambio = dc.FondoCambio.Where(f => f.CajaId == Globales.NoCaja.CajaId && f.TurnoId == Globales.Turno.TurnoId).OrderBy(f => f.TipoMoneda.Abreviatura).ToList();
            FondoTextEdit.EditValue = fondosCambio.Sum(f => f.Valor * f.TipoMoneda.IndiceConversion);

            var extracciones = dc.ExtraccionEfectivo.Where(ex => ex.CajaId == Globales.NoCaja.CajaId && ex.TurnoId == Globales.Turno.TurnoId).GroupBy(ex => ex.TipoMoneda).Select(g => new { moneda = g.Key, valor = g.Sum(s => s.Valor) }).OrderBy(ex => ex.moneda.Abreviatura).ToList();
            ExtraccionesTextEdit.EditValue = extracciones.Sum(ex => ex.valor * ex.moneda.IndiceConversion);

            var movimientos = dc.Movimiento.Where(m => m.EstadoRegistro != (byte)EstadoRegistro.Pendiente && m.EstadoRegistro != (byte)EstadoRegistro.Borrado 
                                                    && m.TipoMovimiento.IngresaEfectivo && m.CajaId == Globales.NoCaja.CajaId 
                                                    && m.TurnoId == Globales.Turno.TurnoId && m.MovimientoDetalle.Any())
                    .Select(g => new { Efectivo = g.MovimientoDetalle.Sum(md => md.Precio * md.CantidadProducto), g.Descuento, g.Propina }).ToList();

            EfectivoTextEdit.EditValue = movimientos.Sum(s => s.Efectivo);

            DescuentosTextEdit.EditValue = movimientos.Sum(m => m.Descuento);

            PropinaTextEdit.EditValue = movimientos.Sum(m => m.Propina);

            EfectivoTotalTextEdit.EditValue = (decimal)FondoTextEdit.EditValue + (decimal)EfectivoTextEdit.EditValue + (decimal)PropinaTextEdit.EditValue;

            if (configuracion != null)
                PropinaLabelControl.Text = configuracion.NombreRecargo + ":";

            EfectivoEnCajaTtextEdit.EditValue = (decimal)EfectivoTotalTextEdit.EditValue - (decimal)ExtraccionesTextEdit.EditValue - (decimal)DescuentosTextEdit.EditValue;

            DecEfectGridControl.ForceInitialize();

            ActualizarDiferencia();

            if (string.IsNullOrEmpty(Globales.NoCaja.ImpresoraVale))
            {
                AceptarButton.Enabled = false;
            }
        }

        private void AceptarButton_Click(object sender, EventArgs e)
        {
            //Task.Factory.StartNew(ImprimirDeclaracion).ContinueWith(t =>
            //{
            //    XtraMessageBox.Show(CajaComunWin.Herramientas.Globales.MsBoxLook(), t.Exception.InnerException.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //}, TaskContinuationOptions.OnlyOnFaulted);

            ImprimirDeclaracion();
        }

        private void ImprimirDeclaracion()
        {
            if (configuracion == null) return;

            var ticket = new PrintHelper.CreaTicket
            {
                TipoImpresora = Globales.NoCaja.ImpresoraVale,
                EnLote = true,
                NombreDocumento = string.Format("Declaración Efectivo - Turno: {0} - Caja: {1} - Cajero: {2}",
                                                                    Globales.Turno.Descripcion,
                                                                    Globales.NoCaja.Descripcion,
                                                                    GlobalesComunes.UsuarioActual.NombreUsuario)
            };

            ticket.TextoCentro(configuracion.NombreCentro);
            ticket.TextoCentro("Declaración de Efectivo");
            ticket.TextoCentro("Turno: " + Globales.Turno.Descripcion + " (" + Globales.Turno.FechaInicio.ToString("d/MM/yyyy h:mm t") + ")");
            ticket.TextoCentro("Caja: " + Globales.NoCaja.NoCaja + " - " + Globales.NoCaja.Descripcion);

            ticket.LineasGuion(); // imprime una linea de guiones

            decimal total = 0;
            decimal totalTasa = 0;

            var declaracionEfectivoConValor = declaracionEfectivo.Where(d => d.Cantidad > 0).ToList();

            if (declaracionEfectivoConValor.Any())
            {
                var elPrimero = true;

                foreach (var moneda in declaracionEfectivoConValor.OrderBy(d => d.MonedaBilleteMenudo.TipoMoneda.Abreviatura).Select(d => d.MonedaBilleteMenudo.TipoMoneda).Distinct())
                {
                    if (elPrimero)
                        elPrimero = false;
                    else
                        ticket.TextoCentro(" ");

                    ticket.TextoIzquierda("Moneda: " + moneda.Abreviatura);

                    decimal totalMoneda = 0;

                    foreach (var tipoMoneda in declaracionEfectivoConValor.Where(d => d.MonedaBilleteMenudo.TipoMonedaId == moneda.TipoMonedaId).OrderBy(d => d.MonedaBilleteMenudo.TipoBilleteMenudo.Tipo).Select(d => d.MonedaBilleteMenudo.TipoBilleteMenudo.Tipo).Distinct())
                    {
                        var tipoMonedaTxt = Enumerado.StringValue("CajaComun.TipoBilleteMenudo", tipoMoneda.ToString());
                        ticket.TextoIzquierda("     " + tipoMonedaTxt);
                        decimal totalTipoMoneda = 0;

                        foreach (var declaracion in declaracionEfectivoConValor.Where(d => d.MonedaBilleteMenudo.TipoMonedaId == moneda.TipoMonedaId && d.MonedaBilleteMenudo.TipoBilleteMenudo.Tipo == tipoMoneda).OrderByDescending(d => d.MonedaBilleteMenudo.TipoBilleteMenudo.Valor))
                        {
                            var importe = declaracion.Cantidad * declaracion.MonedaBilleteMenudo.TipoBilleteMenudo.Valor;
                            ticket.TextoDerecha(String.Format("{0,8:0.00} x {1,4:0} ==> {2,10:0.00}", declaracion.MonedaBilleteMenudo.TipoBilleteMenudo.Valor, declaracion.Cantidad, importe));
                            totalTipoMoneda += importe;
                        } // Fin desgloses

                        totalMoneda += totalTipoMoneda;

                        ticket.LineasTotales();
                        ticket.TextoDerecha(totalTipoMoneda.ToString("0.00"));
                    } //Fin de Tipos de Monedas

                    total += totalMoneda;
                    totalTasa += totalMoneda * moneda.IndiceConversion;

                    ticket.LineasTotalesIgual();
                    ticket.AgregaTotales("Total " + moneda.Abreviatura, (double)totalMoneda);

                    if (configuracion.MonedaBaseId != moneda.TipoMonedaId) // Si no es la Moneda Base
                        ticket.AgregaTotales("  Según Tasa (" + moneda.IndiceConversion.ToString("0.00000") + ")", (double)(totalMoneda * moneda.IndiceConversion));


                } //Fin Monedas

                ticket.LineasGuion();
            } //Fin declaración

            ticket.AgregaTotales("Total Declarado", (double)totalTasa);

            //ticket.TextoCentro(" ");

            //Fondo p/ Cambio
            ticket.AgregaTotales("Fondo p/ Cambio", Convert.ToDouble(FondoTextEdit.EditValue));
            if (!(fondosCambio.Count == 1 && fondosCambio.FirstOrDefault().TipoMonedaId == configuracion.MonedaBaseId)) //Si hay mas de 1 fondo
                foreach (var fondoCambio in fondosCambio)
                {
                    ticket.AgregaTotales("  En " + fondoCambio.TipoMoneda.Abreviatura, (double)fondoCambio.Valor);
                    if (configuracion.MonedaBaseId != fondoCambio.TipoMoneda.TipoMonedaId) // Si no es la Moneda Base
                        ticket.AgregaTotales("    Según Tasa (" + fondoCambio.TipoMoneda.IndiceConversion.ToString("0.00000") + ")", (double)(fondoCambio.Valor * fondoCambio.TipoMoneda.IndiceConversion));
                }

            var totalEnCaja = (decimal)FondoTextEdit.EditValue;

            //ticket.TextoCentro(" ");

            //Extracciones
            var extracciones = dc.ExtraccionEfectivo.Where(ex => ex.CajaId == Globales.NoCaja.CajaId && ex.TurnoId == Globales.Turno.TurnoId).GroupBy(ex => ex.TipoMoneda).Select(g => new { moneda = g.Key, valor = g.Sum(s => s.Valor) }).OrderBy(ex => ex.moneda.Abreviatura).ToList();
            var totalExtracciones = extracciones.Sum(ex => ex.valor * ex.moneda.IndiceConversion);

            ticket.AgregaTotales("Extracciones", -(double)totalExtracciones);

            if (!(extracciones.Count == 1 && extracciones.FirstOrDefault().moneda.TipoMonedaId == configuracion.MonedaBaseId)) //Si hay mas de 1 extracción
                foreach (var extraccion in extracciones)
                {
                    ticket.AgregaTotales("  En " + extraccion.moneda.Abreviatura, -(double)extraccion.valor);
                    if (configuracion.MonedaBaseId != extraccion.moneda.TipoMonedaId) // Si no es la Moneda Base
                        ticket.AgregaTotales("    Según Tasa (" + extraccion.moneda.IndiceConversion.ToString("0.00000") + ")", -(double)(extraccion.valor * extraccion.moneda.IndiceConversion));
                }

            totalEnCaja -= totalExtracciones;

            //ticket.TextoCentro(" ");

            //Movimientos
            var movimientos = dc.Movimiento.Where(m => m.EstadoRegistro != (byte)EstadoRegistro.Pendiente && m.EstadoRegistro != (byte)EstadoRegistro.Borrado
                                                    && m.TipoMovimiento.IngresaEfectivo && m.CajaId == Globales.NoCaja.CajaId
                                                    && m.TurnoId == Globales.Turno.TurnoId && m.MovimientoDetalle.Any())
                                .GroupBy(m => m.TipoMovimiento).Select(g => new { tipoMovimiento = g.Key, Efectivo = g.Sum(s => s.MovimientoDetalle.Sum(md => md.Precio * md.CantidadProducto)), Descuento = g.Sum(s => s.Descuento), Propina = g.Sum(s => s.Propina) }).ToList();
            foreach (var movimiento in movimientos)
            {
                var signo = movimiento.tipoMovimiento.TipoOperacion == (byte)TipoOperacion.Entrada ? -1 : 1;
                ticket.AgregaTotales(movimiento.tipoMovimiento.Abreviatura, (double)(movimiento.Efectivo * signo));
                totalEnCaja += (movimiento.Efectivo * signo);
            }

            var descuentos = movimientos.Sum(m => m.Descuento);
            if (descuentos > 0)
            {
                ticket.AgregaTotales("Descuentos", -(double)descuentos);
                totalEnCaja -= descuentos;
            }

            var propinas = movimientos.Sum(m => m.Propina);
            if (propinas > 0)
            {
                ticket.AgregaTotales(String.IsNullOrEmpty(configuracion.NombreRecargo) ? "Propina" : configuracion.NombreRecargo, (double)propinas);
                totalEnCaja += propinas;
            }

            ticket.LineasGuion();

            ticket.AgregaTotales("Efectivo en Caja", (double)totalEnCaja);

            ticket.LineasIgual();

            ticket.AgregaTotales("Diferencia", (double)decimal.Subtract(Math.Abs(totalEnCaja), Math.Abs(totalTasa)));

            ticket.TextoCentro(" ");
            ticket.TextoDerecha("Cajero: " + GlobalesComunes.UsuarioActual.NombreUsuario);
            ticket.TextoDerecha(AppHelper.ObtenerFechaServerSql(dc).ToString("ddd, d MMM yyyy h:mm t"));
            ticket.CortaTicket(); // corta el ticket
            ticket.ImprimirLote();
        }

        private void DecEfectGridView_RowUpdated(object sender, DevExpress.XtraGrid.Views.Base.RowObjectEventArgs e)
        {
            SalvarDatos();
        }

        private void SalvarDatos()
        {
            dc.SubmitChanges();
        }

        private void LimpiarButton_Click(object sender, EventArgs e)
        {
            if (!declaracionEfectivo.Any()) return;

            foreach (var de in declaracionEfectivo)
            {
                de.Cantidad = 0;
            }

            SalvarDatos();
        }

        private void Button_ToolTipTextNeeded(object sender, Telerik.WinControls.ToolTipTextNeededEventArgs e)
        {
            switch (((Telerik.WinControls.UI.RadButtonElement)sender).Text)
            {
                case "&Limpiar":
                    e.ToolTipText = "Establece las cantidades en 0 de todos los Billetes y/o Monedas";
                    break;
                case "&Imprimir":
                    e.ToolTipText = "Imprime informe del resultado";
                    break;
            }
        }

        private void DeclaracionEfectivos_Load(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(Globales.NoCaja.ImpresoraVale) && Globales.NoCaja.AbrirCajonAutomatico)
            {
                var ticket = new PrintHelper.CreaTicket();
                ticket.AbreCajon(); //abre el cajon
            }
        }

        private void DecEfectBindingSource_ListChanged(object sender, System.ComponentModel.ListChangedEventArgs e)
        {
            ActualizarDiferencia();
        }

        private void ActualizarDiferencia()
        {
            DiferenciaTextEdit.EditValue = decimal.Subtract(Math.Abs((decimal)EfectivoEnCajaTtextEdit.EditValue), Math.Abs((decimal)(DecEfectGridView.Columns["colImporteTasa"].Summary[0].SummaryValue ?? 0m)));
        }

        private void DecEfectGridControl_Enter(object sender, EventArgs e)
        {
            ActualizarDiferencia();
        }        
    }
}
