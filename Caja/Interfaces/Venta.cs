using Caja.Herramientas;
using CajaComun;
using CajaComun.Datos;
using CajaComunWin.Herramientas;
using DevExpress.Utils.Drawing;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Grid;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Linq;
using System.Linq.Dynamic;
using System.Threading.Tasks;
using System.Windows.Forms;
using Telerik.WinControls;
using Telerik.WinControls.UI;
using FormState = Caja.Herramientas.FormState;
using Globales = Caja.Herramientas.Globales;
using Movimiento = CajaComun.Datos.Movimiento;
using Producto = CajaComun.Datos.Producto;

namespace Caja.Interfaces
{
    public partial class Venta : Form
    {
        #region Declaraciones

        public CajaDataContext dc = new CajaDataContext();

        public Configuracion configuracion;

        private List<ProductosParaVenta> productos;

        public List<Movimiento> vales;

        public Movimiento valeActual;

        public decimal PorCobrar = 0;

        public decimal PorCobrarConvertido = 0;

        public decimal Propina = 0;

        FormState formState = new FormState();

        #endregion

        public Venta()
        {
            configuracion = dc.Configuracion.FirstOrDefault();

            if (configuracion == null)
                throw new CajaException("No está definida la Configuración.");

            InitializeComponent();

            RefrescaProductos(false);

            if (!productos.Any())
                throw new CajaException("No existen productos para la venta. Debe tener Productos No Inventariados y/o en Inventario y/o Compuestos");

            AddValeButton.ButtonElement.Shortcuts.Add(new RadShortcut(Keys.Control, Keys.A));
            CobrarButton.ButtonElement.Shortcuts.Add(new RadShortcut(Keys.None, Keys.F2));
            ReImprimirButton.ButtonElement.Shortcuts.Add(new RadShortcut(Keys.None, Keys.F8));
            ImprimirAreaButton.ButtonElement.Shortcuts.Add(new RadShortcut(Keys.None, Keys.F3));
            ImprimirValeButton.ButtonElement.Shortcuts.Add(new RadShortcut(Keys.None, Keys.F4));

            //Me escribo al evento de edición del nombre del vale
            VentasPageView.ViewElement.AllowEdit = true;
            VentasPageView.ViewElement.EditorInitialized += ViewElement_EditorInitialized;
        }

        protected override void OnKeyPress(KeyPressEventArgs e)
        {
            var focused = FromHandle(WinApi.GetFocus());

            if (focused is RadPageView || focused is TextBoxMaskBox || focused is HostedTextBoxBase ||
                focused is RadMultiColumnComboBox)
                base.OnKeyPress(e);
            else
            {
                ProductoMultiColumnComboBox.Focus();
                e.Handled = true;
                SendKeys.Send(e.KeyChar.ToString());
            }
        }

        private void Venta_KeyUp(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.F11:
                    if (formState.IsMaximized)
                        formState.Restore(this);
                    else
                        formState.Maximize(this);
                    break;
                case Keys.F5:
                    RefrescarVales();
                    break;
            }
            //if (e.KeyCode == Keys.F11)
            //{
            //    if (formState.IsMaximized)
            //        formState.Restore(this);
            //    else
            //        formState.Maximize(this);
            //}

        }

        private void Venta_Load(object sender, EventArgs e)
        {
            AgregarToolTips();

            ValeVtaGridControl.DContext = dc;

            var monedasAdicionales = dc.TipoMoneda.Where(m => m.EstadoRegistro == (byte)EstadoRegistro.Activo
                                                  && m.TipoMonedaId != configuracion.MonedaBaseId);

            if (monedasAdicionales.Any())
            {
                MonedaConversionLookUpEdit.Visible = true;
                CobrarConvertidoLabel.Visible = true;
                tipoMonedaBindingSource.DataSource = monedasAdicionales;
                MonedaConversionLookUpEdit.ItemIndex = 0;
            }

            movimientoDetalleBindingSource.ListChanged += movimientoDetalleBindingSource_ListChanged;

            PropinaCheckEdit.Checked = Globales.NoCaja.PorcientoPropina > 0;
            PropinaCheckEdit.Text = configuracion.NombreRecargo + " (" + Globales.NoCaja.PorcientoPropina.ToString("0") + "%)";

            ReciboCheckEdit.Checked = Globales.NoCaja.ImprimeVale;

            CantidadSpinEditor.Minimum = configuracion.PermitirMovimientoNegativo ? -10000M : 0.001M;

            if (Globales.NoCaja.DecimalesEnCantidad > 0)
            {
                CantidadSpinEditor.DecimalPlaces = Globales.NoCaja.DecimalesEnCantidad;

                var decimales = "0.".PadRight(Globales.NoCaja.DecimalesEnCantidad + 2, '0');

                colCantidadProducto.DisplayFormat.FormatString = "{0:" + decimales + "}";

                colCantidadEmpaque.DisplayFormat.FormatString = "{0:" + decimales + "}";

                CantidadLlevarRepositoryItemSpinEdit.IsFloatValue = true;

                CantidadLlevarRepositoryItemSpinEdit.Mask.EditMask = "[0-9]*([.][0-9]{0," + Globales.NoCaja.DecimalesEnCantidad + "})";
            }

            ValeVtaGridView.Columns["CantidadEmpaque"].Visible = Globales.NoCaja.PermiteLlevar;

            CargarVales();
        }

        private void AgregarToolTips()
        {
            //** Page View de Venta **//
            ((RadPageViewStripButtonElement)(VentasPageView.GetChildAt(0).GetChildAt(0).GetChildAt(1).GetChildAt(0))).ToolTipText = "Mover a los Vales de la Izquierda";
            ((RadPageViewStripButtonElement)(VentasPageView.GetChildAt(0).GetChildAt(0).GetChildAt(1).GetChildAt(1))).ToolTipText = "Mover a los Vales de la Derecha";
            ((RadPageViewStripButtonElement)(VentasPageView.GetChildAt(0).GetChildAt(0).GetChildAt(1).GetChildAt(2))).ToolTipText = "Vales Abiertos";
            ((RadPageViewStripButtonElement)(VentasPageView.GetChildAt(0).GetChildAt(0).GetChildAt(1).GetChildAt(3))).ToolTipText = "Cancelar Vale Actual";

            //** Vale de Venta **//
            ((RadButtonElement)(AddValeButton.GetChildAt(0))).ToolTipText = "Agregar Nuevo Vale (Ctrl + A)";

            //** Cantidad **//
            ((RadSpinElementUpButton)(CantidadSpinEditor.GetChildAt(0).GetChildAt(2).GetChildAt(1).GetChildAt(0))).ToolTipText = "Aumentar Cantidad";
            ((RadSpinElementDownButton)(CantidadSpinEditor.GetChildAt(0).GetChildAt(2).GetChildAt(1).GetChildAt(1))).ToolTipText = "Disminuir Cantidad";
        }

        private void RefrescarVales()
        {
            VentasPageView.PageRemoving -= VentasPageView_PageRemoving;
            VentasPageView.Pages.Clear();
            VentasPageView.PageRemoving += VentasPageView_PageRemoving;

            dc = new CajaDataContext();

            CargarVales();
        }

        private void Cobrar()
        {
            bool procesar;

            //if (valeActual.TipoMovimiento.AlCosto)
            if (!valeActual.TipoMovimiento.IngresaEfectivo)
                if (XtraMessageBox.Show(CajaComunWin.Herramientas.Globales.MsBoxLook(), "¿Esta seguro que desea Procesar y Cerrar este vale?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
                {
                    //foreach (var movimientoDetalle in valeActual.MovimientoDetalle)
                    //    movimientoDetalle.Precio = 0;

                    if (ReciboCheckEdit.Checked)
                        PrintHelper.ImprimirVale(valeActual, 0);

                    procesar = true;
                }
                else
                    return;
            else
            {
                var cobrarFrm = new Cobrar { Owner = this };
                procesar = (cobrarFrm.ShowDialog() == DialogResult.OK);
                cobrarFrm.Dispose();
            }

            if (procesar)
            {
                valeActual.EstadoRegistro = (byte)EstadoRegistro.Modificado;

                dc.SubmitChanges();

                //Verifico si ha impreso o no los vales de solicitud
                if (!Globales.NoCaja.ImprimirAntesDeCobrar) //si no se limita la impresión antes de cobrar
                    ImprimirPorArea(); //mando a imprimir los no impresos

                var turnoId = AppHelper.ObtenerTurnoActual().TurnoId;
                var movimientoId = valeActual.MovimientoId;

                //Si necesita emitir factura lo confirmo
                if (valeActual.TipoMovimiento.Factura)
                {
                    Movimiento.HacerEfectivoMovimientos(turnoId, null, movimientoId);
                    var mov = new CajaDataContext().Movimiento.FirstOrDefault(m => m.MovimientoId == valeActual.MovimientoId);
                    DevExpressHelper.ImprimirFactura(this, mov, configuracion.FacturaModeloBasico);
                }
                else if (configuracion.ProcesarMovimientoAlMomento)
                {
                    //Si los movimientos se procesan al momento efectúo su rebaja en inventario en un hilo independiente para evitar demoras
                    Task.Factory.StartNew(() => Movimiento.HacerEfectivoMovimientos(turnoId, null, movimientoId))
                    .ContinueWith(t =>
                    {
                        ComunExceptionHelper.MostrarComunException(t.Exception.InnerException.Message);
                    }, TaskContinuationOptions.OnlyOnFaulted);
                }
                //Movimiento.HacerEfectivoMovimientso(AppHelper.ObtenerTurnoActual().TurnoId, valeActual.MovimientoId);

                vales.Remove(valeActual);
                valeActual = null;
                VentasPageView.PageRemoving -= VentasPageView_PageRemoving;
                VentasPageView.Pages.Remove(VentasPageView.SelectedPage);
                VentasPageView.PageRemoving += VentasPageView_PageRemoving;

                if (!vales.Any())
                    CrearNuevoVale();

                ProductoMultiColumnComboBox.SelectedValue = null;

                //Proceso todos los eventos pendientes como teclas presionadas de mas
                ProductoMultiColumnComboBox.Enabled = false;
                Application.DoEvents();
                ProductoMultiColumnComboBox.Enabled = true;
                ProductoMultiColumnComboBox.Focus();
            }

        }

        #region Métodos Generales

        private void movimientoDetalleBindingSource_ListChanged(object sender, ListChangedEventArgs e)
        {
            ValeVtaGridView.BestFitColumns();

            ActualizaCobrar();

            //Activo Columna Area si hay más de un área diferente en la Venta.
            if (valeActual != null)
            {
                var col = ValeVtaGridView.Columns["Area.Abreviatura"];
                //col.Visible = (valeActual.MovimientoDetalle.Select(s => s.AreaId).Distinct().Count() > 1);
                col.Visible = (valeActual.MovimientoDetalle.Any(s => s.AreaId != Globales.NoCaja.AreaId));
                if (col.Visible)
                    col.VisibleIndex = ValeVtaGridView.Columns["Importe"].VisibleIndex + 1;
            }
        }

        //Llena el DataSource con los datos del inventario
        private void CargarProductosBd()
        {
            var inventariados = dc.Inventario.Where(s => (s.AreaId == Globales.NoCaja.AreaId || s.Area.Comun)
                                                    && s.Producto.ParaLaVenta && s.Producto.EstadoRegistro == (byte)EstadoRegistro.Activo
                                                    && (Globales.NoCaja.SobreGiraInventario || s.Cantidad > 0)).OrderByDescending(s => s.Cantidad)
                                     .Select(s => new ProductosParaVenta { Area = s.Area, AreaSolicitud = s.Area, Producto = s.Producto, Costo = s.Producto.PrecioCosto }).ToList();
            ///////////////// OJO /////////////////
            //var inventariados = dc.Producto.Where(s => s.ParaLaVenta)//                         .Select(s => new ProductosParaVenta { Area = Globales.NoCaja.Area, Producto = s, Costo = s.PrecioCosto}).ToList();
            ///////////////////// OJO /////////////////

            var compuestos = dc.ProductoArea.Where(s => (s.AreaId == Globales.NoCaja.AreaId || s.Area.Comun)
                && (!s.ProductoAreaCaja.Any() || s.ProductoAreaCaja.Any(c => c.CajaId == Globales.NoCaja.CajaId))
                                                                  && s.Producto.ParaLaVenta && s.Producto.EstadoRegistro == (byte)EstadoRegistro.Activo).ToList()
                                                 .Where(s => (Globales.NoCaja.SobreGiraInventario || s.Cantidad > 0)
                                                                  && !inventariados.Exists(i => i.Producto.ProductoId == s.ProductoId && i.Area.AreaId == s.AreaId))
                                              .Select(s => new ProductosParaVenta { Area = s.Area, AreaSolicitud = s.AreaSolicitud, Producto = s.Producto, Costo = s.Costo }).ToList();

            var noInventariados = dc.Producto.Where(s => s.ParaLaVenta && s.EstadoRegistro == (byte)EstadoRegistro.Activo
                                                            && s.NoInventariado)
                         .Select(s => new ProductosParaVenta { Area = Globales.NoCaja.Area, AreaSolicitud = Globales.NoCaja.Area, Producto = s, Costo = s.PrecioCosto }).ToList();

            productos = inventariados.Union(compuestos).Union(noInventariados).ToList();

            //Activo Columna de Imprimir en área si hay algun área que imprime.
            ValeVtaGridView.Columns["EstadoRegistro"].Visible = ImprimirAreaButton.Visible = productos.Any(s => s.Area.ImprimeVale);
        }

        private void RefrescaProductos(bool refrescando)
        {
            if (!refrescando || !Globales.NoCaja.SobreGiraInventario)
            {
                productos = Producto.CargarProductosParaLaVenta();

                ProductoMultiColumnComboBox.DataSource = productos.Select(s => new
                {
                    s.Area,
                    s.AreaSolicitud,
                    s.Producto.ProductoId,
                    s.Producto.Codigo,
                    s.Producto.Nombre,
                    s.Costo,
                    //s.Producto.PrecioVenta,
                    PrecioVenta = s.Producto.Topado ? s.Producto.PrecioVenta : s.Producto.PrecioVenta + Convert.ToDecimal(s.Producto.PrecioVenta * s.Area.PorcientoPagar / 100).Redondear((int)TipoRedondeo.Superior),
                    Filtro = s.Producto.Codigo + s.Producto.Nombre,
                    NoInventariado = s.Producto.NoInventariado ||
                                     (s.Producto.ProductoConformador.Any() && s.Producto.ProductoArea.Any(pa => pa.AreaId == s.Area.AreaId))
                }).OrderBy(s => s.Codigo);
                ProductoMultiColumnComboBox.MultiColumnComboBoxElement.Columns["Area"].IsVisible = productos.Select(s => s.Area.AreaId).Distinct().Count() > 1;
                //ProductoMultiColumnComboBox.MultiColumnComboBoxElement.Columns["Inventariado"].IsVisible = productos.Select(s => s.Producto.ProductoId+s.Inventariado.ToString()).Distinct().Count() > 1;
                ProductoMultiColumnComboBox.BestFitColumns();

                CargarCategorias();
            }

            //else if (!configuracion.SobreGiraInventario)
            //{
            //    CargarProductosBd();

            //    ProductoMultiColumnComboBox.DataSource = productos.Select(s => new { s.ProductoId, s.Codigo, s.Nombre, s.PrecioVenta, Filtro = s.Codigo + s.Nombre });

            //    CargarProductos();
            //}

            CantidadSpinEditor.Value = 1;

            ProductoMultiColumnComboBox.Text = null;

        }

        #endregion

        //Boton Numerico
        #region Boton Numerico
        private void BotonNumerico_Click(object sender, EventArgs e)
        {
            var presionado = ((RadButton)sender).Tag as string;

            ProductoMultiColumnComboBox.Focus();

            switch (presionado)
            {
                case "CL":
                    SendKeys.Send("{ESC}");
                    break;
                case "BACKSPACE":
                    SendKeys.Send("{BACKSPACE}");
                    break;
                case "*":
                    SendKeys.Send("{MULTIPLY}");
                    break;
                case "PLU":
                    SendKeys.Send("{ENTER}");
                    break;
                case "CASH":
                    Cobrar();
                    break;
                case "ReImprimir":
                    var vale = Movimiento.ObtenerUltimoMovimientoVenta(dc);
                    if (vale != null)
                        PrintHelper.ImprimirVale(vale, vale.Propina, true);
                    else
                        Globales.PantallaPrincipal.MostraNotificacion("<size=15>  No existen vales.", "<size=12><color=Blue>Información", TipoNotificacion.Informacion, 3);
                    break;
                case "ImprimirArea":
                    ImprimirPorArea();
                    break;
                case "ImprimirVale":
                    //ImprimirVale(valeActual, false, 0, 0, MonedaConversionLookUpEdit);
                    PrintHelper.ImprimirVale(valeActual, Propina, false, false, 0, 0, (decimal)MonedaConversionLookUpEdit.EditValue, MonedaConversionLookUpEdit.Text);
                    valeActual.Impreso = true;
                    dc.SubmitChanges();
                    ValeVtaGridView.RefreshData();
                    break;
                default:
                    SendKeys.Send(presionado);
                    break;
            }
        }

        private void BotonNumerico_ToolTipTextNeeded(object sender, ToolTipTextNeededEventArgs e)
        {
            var boton = sender as RadButtonElement;

            if (boton == null) return;

            switch (boton.Tag.ToString())
            {
                case "ReImprimir":
                    e.ToolTipText = "Imprime el último vale cerrado (F8)";
                    break;
                case "ImprimirArea":
                    e.ToolTipText = "Imprime los productos del Vale actual a sus respectivas áreas (F3)";
                    break;
                case "ImprimirVale":
                    e.ToolTipText = "Imprime vale actual (F4)";
                    break;
                case "CASH":
                    e.ToolTipText = ((valeActual != null && valeActual.TipoMovimiento.AlCosto) ? "Procesa" : "Efectúa cobro") + " y cierra el vale actual (F2)";
                    break;
            }
        }

        //public void ImprimirVale(Movimiento vale, bool cobrando = false, decimal pagado = 0m, decimal vuelto = 0m, LookUpEdit monedaConversionLookUpEdit = null)
        //{
        //    var ticket = new PrintHelper.CreaTicket
        //                     {
        //                         TipoImpresora = Globales.NoCaja.ImpresoraVale, 
        //                         EnLote = true,
        //                         NombreDocumento = string.Format("Caja: {0} - Vale: {1} - Cajero: {2} - {3}",
        //                                                            vale.Caja.Descripcion,
        //                                                            vale.NoVale,
        //                                                            vale.ModificadoPorUsuario.NombreUsuario,
        //                                                            vale.Documento.Trim())
        //                     };

        //    //Ticket1.AbreCajon();  //abre el cajon
        //    var prodParaImprmir = vale.MovimientoDetalle
        //        .Where(m => m.EstadoRegistro != (byte)EstadoRegistro.Borrado)
        //        .OrderBy(o => o.FechaModificado)
        //        .Select(s => new
        //        {
        //            s.Producto,
        //            s.CantidadProducto,
        //        }).ToArray();

        //    ticket.TextoCentro(configuracion.NombreCentro);
        //    ticket.TextoCentro(configuracion.Lema); // imprime en el centro "Venta mostrador"
        //    ticket.TextoExtremos(vale.Documento.Trim(), "Cajero: " + GlobalesComunes.UsuarioActual.NombreUsuario);

        //    if (vale.TipoMovimiento.AlCosto)
        //        ticket.TextoCentro("<< " + vale.TipoMovimiento.Abreviatura + " >>");

        //    //Ticket1.TextoCentro(configuracion.Direccion); // imprime en el centro "Venta mostrador"

        //    ticket.LineasGuion(); // imprime una linea de guiones
        //    ticket.EncabezadoVenta(); // imprime encabezados
        //    double total = 0;
        //    foreach (var prod in prodParaImprmir)
        //    {
        //        ticket.AgregaArticulo(/*prod.Producto.Codigo + ' ' + */prod.Producto.Abreviatura, Convert.ToDouble(prod.CantidadProducto), Convert.ToDouble(prod.Producto.PrecioVenta), Convert.ToDouble(prod.CantidadProducto * prod.Producto.PrecioVenta)); //imprime una linea de descripcion
        //        total += Convert.ToDouble(prod.CantidadProducto * prod.Producto.PrecioVenta);
        //    }

        //    if (Propina > 0)
        //    {
        //        //Ticket1.AgregaArticulo("--- Propina ---", 1, propina, propina); //imprime propina
        //        ticket.TextoExtremos(configuracion.NombreRecargo + " (" + Globales.NoCaja.PorcientoPropina + "%) ---", Propina.ToString("#,##0.00"));
        //        total += Convert.ToDouble(Propina);
        //    }

        //    ticket.LineasTotales(); // imprime linea 
        //    ticket.AgregaTotales("A Pagar", total); // imprime linea con total

        //    if (monedaConversionLookUpEdit != null && Globales.NoCaja.ImporteCobrarMultimonedaEnVale)
        //    {
        //        var totalConvertido = ((decimal)total / (decimal)monedaConversionLookUpEdit.EditValue).Redondear(configuracion.RedondearOtraMoneda);
        //        ticket.AgregaTotales("  En " + monedaConversionLookUpEdit.Text, Convert.ToDouble(totalConvertido)); // imprime linea con total
        //    }

        //    if (vale.Descuento > 0)
        //    {
        //        ticket.AgregaTotales("Descuento", Convert.ToDouble(vale.Descuento));
        //        ticket.AgregaTotales("Total", total - Convert.ToDouble(vale.Descuento)); // imprime linea con total
        //    }

        //    if (cobrando)
        //    {

        //        ticket.AgregaTotales("Pagado", Convert.ToDouble(pagado)); // imprime linea con total
        //        ticket.AgregaTotales("Vuelto", Convert.ToDouble(vuelto)); // imprime linea con total
        //    }
        //    ticket.LineasGuion(); // imprime una linea de guiones
        //    ticket.TextoCentro(configuracion.PieVale); // imprime en el centro "Venta mostrador"
        //    //Ticket1.TextoCentro(" ");
        //    ticket.TextoExtremos(configuracion.ImprimirNoValeEnTicket ? "Vale: " + vale.NoVale : string.Empty, vale.FechaModificado.ToString("d/MM/yyyy h:mm t"));

        //    ticket.CortaTicket(); // corta el ticket

        //    ticket.ImprimirLote();
        //}


        private void ImprimirPorArea(bool cancelando = false)
        {
            PrintHelper.ImprimirPorArea(dc, valeActual, cancelando);

            movimientoDetalleBindingSource.DataSource = null;
            movimientoDetalleBindingSource.DataSource = valeActual.MovimientoDetalle;

            //DevExpress.Data.CurrencyDataController.DisableThreadingProblemsDetection = true;
            //Task.Factory.StartNew(()=>
            //{
            //    PrintHelper.ImprimirPorArea(dc, valeActual, cancelando);
            //    movimientoDetalleBindingSource.DataSource = null;
            //    movimientoDetalleBindingSource.DataSource = valeActual.MovimientoDetalle;
            //}).ContinueWith(t =>
            //{
            //    XtraMessageBox.Show(CajaComunWin.Herramientas.Globales.MsBoxLook(), t.Exception.InnerException.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //}, TaskContinuationOptions.OnlyOnFaulted);
        }

        private void PropinaCheckEdit_CheckedChanged(object sender, EventArgs e)
        {
            ActualizaCobrar();
        }

        #endregion

        //Codigo Producto
        #region Codigo del Producto

        private void MostrarInformacionProducto()
        {
            var selected = ((GridViewDataRowInfo)ProductoMultiColumnComboBox.SelectedItem);
            var cantidad = CantidadSpinEditor.Value == 1 ? string.Empty : "(" + CantidadSpinEditor.Value.ToString() + ") - ";

            Globales.PantallaPrincipal.MostraNotificacion("<b><color=Blue><size=20>" + selected.Cells["Nombre"].Value + "</b>", "<b><size=20>" + cantidad + selected.Cells["Codigo"].Value + "</b>", TipoNotificacion.Ninguna, 5);
        }

        private void ProductoMultiColumnComboBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Multiply || e.KeyCode == Keys.Oemplus)
            {
                decimal cantidad;
                CantidadSpinEditor.Value = (decimal.TryParse(ProductoMultiColumnComboBox.Text, out cantidad) &&
                                            cantidad != 0)
                                               ? cantidad > 0
                                                     ? cantidad > CantidadSpinEditor.Maximum
                                                           ? CantidadSpinEditor.Maximum
                                                           : cantidad
                                                     : cantidad < CantidadSpinEditor.Minimum
                                                           ? CantidadSpinEditor.Minimum
                                                           : cantidad
                                               : 1;
                ProductoMultiColumnComboBox.Text = string.Empty;
                ProductoMultiColumnComboBox.SelectedValue = null;
                e.SuppressKeyPress = true;
            }

            if (e.KeyCode == Keys.Escape)
            {
                ProductoMultiColumnComboBox.Text = String.Empty;
                e.SuppressKeyPress = true;
            }
            ProductoMultiColumnComboBox.MultiColumnComboBoxElement.TextBoxElement.TextBoxItem.SelectionStart = string.IsNullOrEmpty(ProductoMultiColumnComboBox.Text) ? 0 : ProductoMultiColumnComboBox.Text.Length;
        }


        private void ProductoMultiColumnComboBox_KeyUp(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Enter:
                    //if (ProductoMultiColumnComboBox.Text == string.Empty && PorCobrar > 0)
                    //{
                    //    Cobrar();
                    //}
                    //else
                    if (ProductoMultiColumnComboBox.SelectedValue != null && !string.IsNullOrEmpty(ProductoMultiColumnComboBox.Text))
                    {
                        if (ProcesarProducto())
                            MostrarInformacionProducto();
                        RefrescaProductos(true);
                    }
                    else
                        Globales.PantallaPrincipal.MostraNotificacion("<size=15>  Producto Incorrecto.", "<size=12><color=Red>Error", TipoNotificacion.Error, 5);

                    e.SuppressKeyPress = true;
                    e.Handled = true;
                    break;
            }
        }

        private (bool, decimal) ChequearExistencias(object selectedProducto)
        {
            var noInventariado = (bool)selectedProducto.GetFieldValue("NoInventariado");

            if ((!configuracion.SobreGiraInventario || !valeActual.Caja.SobreGiraInventario) && !noInventariado && CantidadSpinEditor.Value > 0)
            {
                var cantidadDisponible = Producto.CantidadDisponible((int)ProductoMultiColumnComboBox.SelectedValue,
                    (int)selectedProducto.GetFieldValue("Area.AreaId"), valeActual.TipoMovimientoId);

                if (CantidadSpinEditor.Value > cantidadDisponible)
                {
                    return (false, cantidadDisponible);
                }
            }

            return (true, 0);
        }

        private bool ProcesarProducto()
        {
            var selectedProducto = ((GridViewDataRowInfo)ProductoMultiColumnComboBox.SelectedItem).DataBoundItem;

            var (existencias, cantidadDisponible) = ChequearExistencias(selectedProducto);

            if (!existencias)
            {
                var msg = $"<color=Black><size=18>  No se puede rebajar <color=Red><b>{CantidadSpinEditor.Value:0}</b><color=Black> del producto <br><b><i>  {ProductoMultiColumnComboBox.Text} - {((GridViewDataRowInfo)ProductoMultiColumnComboBox.SelectedItem).Cells["Nombre"].Value}</i></b><br>  Solo tiene <color=Red><b>{cantidadDisponible:0}</b><color=Black> de existencia.";
                Globales.PantallaPrincipal.MostraNotificacion(msg, "<color=Red><size=15>Error", TipoNotificacion.Error, 5);
                return false;
            }

            var detalle = valeActual.MovimientoDetalle.FirstOrDefault(s => s.ProductoId == (int)ProductoMultiColumnComboBox.SelectedValue && s.CantidadProducto > 0 && ((s.Area.ImprimeVale && s.EstadoRegistro == (byte)EstadoRegistro.Pendiente) || !s.Area.ImprimeVale));

            //if (CantidadSpinEditor.Value < 0)
            //{
            //    //Chequeo existencias si estoy Devolviendo
            //    //var existencia = VentaGridView.Rows.Where(s => (int)s.Cells["ProductoId"].Value == (int)ProductoMultiColumnComboBox.SelectedValue).Sum(s => (decimal)s.Cells["CantidadProducto"].Value);
            //    var existencia = valeActual.MovimientoDetalle.Where(s => s.ProductoId == (int)ProductoMultiColumnComboBox.SelectedValue).Sum(s => s.CantidadProducto);

            //    if (existencia < Math.Abs(CantidadSpinEditor.Value))
            //    //No hay existencias a devolver
            //    {
            //        var msg = String.Format("<size=18>  No se puede devolver <color=Red><b>{0:0}</b><color=Black> del producto <br><b><i>  {1} - {2}</i></b><br>  Solo tiene en vale <color=Red><b>{3:0}</b>", CantidadSpinEditor.Value, ProductoMultiColumnComboBox.Text, ((GridViewDataRowInfo)ProductoMultiColumnComboBox.SelectedItem).Cells["Nombre"].Value, existencia);
            //        Globales.PantallaPrincipal.MostraNotificacion(msg, "<color=Red><size=15>Error", TipoNotificacion.Error, 5);
            //        return false;
            //    }
            //}

            if (detalle != null && !Globales.NoCaja.ValeDetallado && CantidadSpinEditor.Value > 0)
                // el producto existe, se imprime y se permite resumen de productos,  
                detalle.CantidadProducto += CantidadSpinEditor.Value;
            else
            //los productos los detallo conforme entran (no se hace resumen)
            {
                valeActual.MovimientoDetalle.Add(new MovimientoDetalle
                {
                    ProductoId = (int)ProductoMultiColumnComboBox.SelectedValue,
                    ProductoDestinoId = (int)ProductoMultiColumnComboBox.SelectedValue,
                    Precio = valeActual.TipoMovimiento.IngresaEfectivo
                                                                    ? valeActual.TipoMovimiento.AlCosto //Precio de Venta = Precio de Costo
                                                                        ? (decimal)selectedProducto.GetFieldValue("Costo")
                                                                        : (decimal)selectedProducto.GetFieldValue("PrecioVenta")
                                                                    : 0, // No ingresa Efectivo
                                                                         //Precio = (decimal)selectedProducto.GetFieldValue("PrecioVenta"),
                    PrecioCosto = (decimal)selectedProducto.GetFieldValue("Costo"),
                    PrecioCostoAnterior = (decimal)selectedProducto.GetFieldValue("Costo"),
                    CantidadProducto = CantidadSpinEditor.Value,
                    AreaId = (int)selectedProducto.GetFieldValue("Area.AreaId"),
                    AreaSolicitudId = (int)selectedProducto.GetFieldValue("AreaSolicitud.AreaId"),
                    EstadoRegistro = (bool)selectedProducto.GetFieldValue("Area.ImprimeVale")
                                                                             ? (byte)EstadoRegistro.Pendiente
                                                                             : (byte)EstadoRegistro.NoVisible

                });
            }

            try
            {
                dc.SubmitChanges();

                movimientoDetalleBindingSource.DataSource = null;
                movimientoDetalleBindingSource.DataSource = valeActual.MovimientoDetalle;

                if (!Globales.NoCaja.ValeDetallado && detalle != null && CantidadSpinEditor.Value > 0)
                    ValeVtaGridView.FocusedRowHandle = ValeVtaGridView.LocateByValue("MovimientoDetalleId", detalle.MovimientoDetalleId);
                else
                    ValeVtaGridView.MoveLast();

                //Si permite llevar entonces pongo el foco en el Grid en la Columna Llevar
                if (ValeVtaGridView.Columns["CantidadEmpaque"].Visible)
                {
                    ValeVtaGridView.Focus();
                    ValeVtaGridView.FocusedColumn = ValeVtaGridView.Columns["CantidadEmpaque"];
                    ValeVtaGridView.ShowEditor();
                }

                return true;

            }
            catch (Exception)
            {
                return false;
            }
        }

        private void ActualizarCobrarConvertido()
        {
            if (MonedaConversionLookUpEdit.Visible)
            {
                PorCobrarConvertido = (PorCobrar / (decimal)MonedaConversionLookUpEdit.EditValue).Redondear(configuracion.RedondearOtraMoneda);
                CobrarConvertidoLabel.Text = PorCobrarConvertido.ToString("0.00");
            }
        }

        private void ActualizaCobrar()
        {
            var total = 0m;

            //if (valeActual != null && !valeActual.TipoMovimiento.AlCosto)
            if (valeActual != null)
                total = Convert.ToDecimal(ValeVtaGridView.Columns["Importe"].Summary[0].SummaryValue);
            Propina = PropinaCheckEdit.Checked ? (total * Globales.NoCaja.PorcientoPropina / 100).Redondear(configuracion.RedondearPropina) : 0;

            PorCobrar = (total + Propina).Redondear(configuracion.RedondearEfectivo);
            CobrarLabel.Text = PorCobrar.ToString("C", new CultureInfo("en"));

            ActualizarCobrarConvertido();
            //PorCobrarConvertido = Utilidades.Ceiling(PorCobrar * configuracion.IndiceConversion, 0.05m);
            //CobrarConvertidoLabel.Text = PorCobrarConvertido.ToString("C", new CultureInfo("en"));

            if (valeActual != null)
            {
                //valeActual.Propina = propina;
                ImprimirAreaButton.Enabled = valeActual.MovimientoDetalle.Any(s => s.Area.ImprimeVale && s.EstadoRegistro == (byte)EstadoRegistro.Pendiente);
                ImprimirValeButton.Enabled = valeActual.MovimientoDetalle.Any();
                CobrarButton.Enabled = ImprimirValeButton.Enabled && (!Globales.NoCaja.ImprimirAntesDeCobrar || (Globales.NoCaja.ImprimirAntesDeCobrar && !ImprimirAreaButton.Enabled));
                //CobrarButton.Text = valeActual.TipoMovimiento.AlCosto ? "Procesar" : "Cobrar";
                CobrarButton.Text = valeActual.TipoMovimiento.IngresaEfectivo ? "Cobrar" : "Procesar";
            }
        }

        private void ProductoMultiColumnComboBox_DropDownOpening(object sender, CancelEventArgs args)
        {
            //Point mccbScreenLocation = ((RadMultiColumnComboBox)sender).PointToScreen(Point.Empty);
            //mccbScreenLocation.X = mccbScreenLocation.X + ProductoMultiColumnComboBox.Width;
            ////mccbScreenLocation.Y = mccbScreenLocation.Y - ProductoMultiColumnComboBox.MultiColumnComboBoxElement.MultiColumnPopupForm.Height;
            //((RadPopupOpeningEventArgs)args).CustomLocation = mccbScreenLocation;
            ProductoMultiColumnComboBox.AutoFilter = true;
        }

        private void ProductoMultiColumnComboBox_DropDownClosed(object sender, RadPopupClosedEventArgs args)
        {
            ProductoMultiColumnComboBox.AutoFilter = false;
        }

        private void ProductoMultiColumnComboBox_ToolTipTextNeeded(object sender, ToolTipTextNeededEventArgs e)
        {
            e.ToolTipText = sender is RadTextBoxItem ? "Teclee el código del producto o su descripción" : "Clic para Mostrar Listado de Productos";
        }

        #endregion

        // Teclas Calientes
        #region Trabajo con Teclas Calientes

        private int categoriaId;

        private void CargarCategorias()
        {
            CategoriasPanorama.Items.Clear();

            var shape = new RoundRectShape();

            foreach (var categoria in productos.Where(p => p.Producto.Categoria.EstadoRegistro == (byte)EstadoRegistro.Activo
                                                              && p.Producto.MuestraTeclaCaliente)
                                                     .Select(p => p.Producto.Categoria).Distinct()
                                                     .OrderBy(c => c.OrdenMenu))
            {
                var liveTileElement = new RadLiveTileElement
                {
                    Name = categoria.CategoriaId.ToString(),
                    Text = categoria.Nombre,
                    ToolTipText = categoria.Descripcion,
                    Image = ImageHelper.GetImageFromBytes(categoria.Imagen),
                    ImageLayout = ImageLayout.Stretch,
                    TextImageRelation = TextImageRelation.Overlay,
                    TextAlignment = ContentAlignment.BottomCenter,
                    Shape = shape,
                    Font = new Font("Segoe UI Emoji", 12F, FontStyle.Bold),
                    ForeColor = categoria.Imagen == null ? Color.Black : SystemColors.MenuHighlight
                };

                liveTileElement.Click += CategoriaTileElement_Click;

                CategoriasPanorama.Items.Add(liveTileElement);
            }

            //Cargo los productos de la primera catagoría por defecto
            if (CategoriasPanorama.Items.Any())
            {
                var categoria = categoriaId == 0
                                    ? CategoriasPanorama.Items[0]
                                    : CategoriasPanorama.Items.FirstOrDefault(s => s.Name == categoriaId.ToString());

                if (categoria != null)
                {
                    categoriaId = int.Parse(categoria.Name);

                    categoria.PerformClick();
                }
            }
        }

        private void CategoriaTileElement_Click(object sender, EventArgs e)
        {
            categoriaId = int.Parse(((RadLiveTileElement)sender).Name);

            CargarProductos();
        }

        private void CargarProductos()
        {
            ProductosPanorama.Items.Clear();

            var shape = new RoundRectShape();

            foreach (var p in productos.Where(p => p.Producto.Categoria.CategoriaId == categoriaId && p.Producto.MuestraTeclaCaliente)
                         .Select(s => new { s.Area.PorcientoPagar, s.Producto }).Distinct())
            {
                var liveTileElement = new RadLiveTileElement
                {
                    Name = p.Producto.ProductoId.ToString(),
                    AccessibleName = p.Producto.Codigo,
                    //Text = producto.Codigo + "\n" + producto.Abreviatura,
                    Text = p.Producto.Codigo + Environment.NewLine + p.Producto.Abreviatura,
                    ToolTipText = p.Producto.Nombre + " - $ " + (p.Producto.Topado ? p.Producto.PrecioVenta : p.Producto.PrecioVenta + Convert.ToDecimal(p.Producto.PrecioVenta * p.PorcientoPagar / 100).Redondear((int)TipoRedondeo.Superior)).ToString("0.00"),
                    //Image = Herramientas.ImagenHelper.GetImageFromBytes(producto.Imagen),
                    //ImageLayout = ImageLayout.Zoom,
                    Shape = shape,
                    TextWrap = false,
                    //BackColor = Color.Pink,
                    ForeColor = Color.Black,
                    Font = new Font("Arial", 12F)
                };

                liveTileElement.Click += ProductoTileElement_Click;

                ProductosPanorama.Items.Add(liveTileElement);
            }
        }

        private void ProductoTileElement_Click(object sender, EventArgs e)
        {
            ProductoMultiColumnComboBox.Text = ((RadLiveTileElement)sender).AccessibleName;

            ProductoMultiColumnComboBox.Focus();
            SendKeys.Send("{ENTER}");
        }

        #endregion Trabajo con Teclas Calientes

        #region Vales de Venta
        private void CargarVales()
        {
            vales = dc.Movimiento.Where(s => s.EstadoRegistro == (byte)EstadoRegistro.Pendiente && s.TipoMovimiento.EnCaja
                                            && s.CajaId == Globales.NoCaja.CajaId
                                            && s.TurnoId == Globales.Turno.TurnoId).OrderBy(s => s.Documento).ToList();
            if (!vales.Any())
                CrearNuevoVale();
            else
            {
                for (var index = 0; index < vales.Count; index++)
                    CrearVale(vales[index], false, index == 0);

                valeActual = vales.FirstOrDefault();
            }

            VentasPageView.SelectedPage = VentasPageView.Pages[0];
        }

        private RadPageViewPage CrearNuevoVale()
        {
            //var nroVale = vales.Count + 1;

            //var nombreVale = (!String.IsNullOrEmpty(Globales.NoCaja.NombreVale) ? Globales.NoCaja.NombreVale : "Vale") + " ";

            //while (vales.Exists(v => v.Documento == (nombreVale + nroVale)))
            //{
            //    nroVale ++;
            //}

            //valeActual = new Movimiento
            //               {
            //                   Documento = nombreVale + nroVale,
            //                   TurnoId = Globales.Turno.TurnoId,
            //                   CajaId = Globales.NoCaja.CajaId,
            //                   TipoMovimientoId = configuracion.MovimientoVentaId, 
            //                   EnviaId = Globales.NoCaja.AreaId,
            //                   FechaMovimiento = Globales.Turno.FechaInicio,
            //                   EstadoRegistro = (byte) EstadoRegistro.Pendiente
            //               };
            valeActual = Movimiento.CrearNuevoMovimientoVenta(dc);

            vales.Add(valeActual);

            return CrearVale(valeActual, true, true);

        }

        private RadPageViewPage CrearVale(Movimiento movimiento, bool agregarABaseDatos, bool activarEdicionCliente)
        {
            if (agregarABaseDatos)
            {
                dc.Movimiento.InsertOnSubmit(movimiento);

                dc.SubmitChanges();
            }

            var page = new RadPageViewPage
            {
                Text = movimiento.Documento,
                ToolTipText = "<< " + movimiento.TipoMovimiento.Abreviatura + " >>" + Environment.NewLine + movimiento.NoVale + Environment.NewLine + (movimiento.RecibeId == 0 ? String.Empty : (movimiento.ClienteSuministradorRecibe.Nombre + Environment.NewLine)) + movimiento.Notas
            };

            VentasPageView.Pages.Add(page);
            var clienteButton = new RadPageViewButtonElement { Name = "UsuarioButtom", ToolTipText = "Editar Datos del Cliente" };
            clienteButton.Click += clienteButton_Click;
            clienteButton.MinSize = new Size(40, 35);
            clienteButton.Enabled = activarEdicionCliente;
            clienteButton.Image = ImagenHelper.LoadImage(this.GetType(), "Caja.Resources.usuario.png");
            clienteButton.ImageLayout = ImageLayout.Stretch;
            page.Item.ButtonsPanel.Children.Add(clienteButton);

            return page;
        }

        void clienteButton_Click(object sender, EventArgs e)
        {
            var datosCliente = new DatosCliente
            {
                Owner = this,
                Location = ((RadPageViewButtonElement)sender).PointToScreen(Point.Empty)
            };

            var anchoPantalla = this.Width;
            if ((datosCliente.Location.X + datosCliente.Width) > anchoPantalla)
                datosCliente.Location = new Point(datosCliente.Location.X - datosCliente.Width, datosCliente.Location.Y);

            var tipoMovIdAntes = valeActual.TipoMovimientoId;

            if (datosCliente.ShowDialog() == DialogResult.OK)
            {
                VentasPageView.SelectedPage.Text = valeActual.Documento;
                VentasPageView.SelectedPage.ToolTipText = "<< " + valeActual.TipoMovimiento.Abreviatura + " >>" + Environment.NewLine + valeActual.NoVale + Environment.NewLine + (valeActual.RecibeId == 0 ? string.Empty : (valeActual.ClienteSuministradorRecibe.Nombre + Environment.NewLine)) + valeActual.Notas;
                ValeVtaGridControl.Refresh();

                if (tipoMovIdAntes != valeActual.TipoMovimientoId)
                {
                    var movDetalles = from detalle in valeActual.MovimientoDetalle
                                      from producto in productos
                                      where detalle.ProductoId == producto.Producto.ProductoId && detalle.AreaId == producto.Area.AreaId
                                      select new
                                      {
                                          detalle,
                                          producto.Costo,
                                          PrecioVenta = producto.Producto.Topado ? producto.Producto.PrecioVenta : producto.Producto.PrecioVenta + Convert.ToDecimal(producto.Producto.PrecioVenta * producto.Area.PorcientoPagar / 100).Redondear((int)TipoRedondeo.Superior)
                                      };

                    foreach (var md in movDetalles)
                    {
                        md.detalle.Precio = valeActual.TipoMovimiento.IngresaEfectivo
                            ? valeActual.TipoMovimiento.AlCosto
                                ? md.Costo
                                : md.PrecioVenta
                            : 0;
                    }
                    dc.SubmitChanges();
                }

                ActualizaCobrar();
            }
            datosCliente.Dispose();
        }

        private void AddValeButton_Click(object sender, EventArgs e)
        {
            var stripElement = VentasPageView.ViewElement as RadPageViewStripElement;

            var vale = CrearNuevoVale();

            VentasPageView.SelectedPage = vale;
            VentasPageView.ViewElement.EnsureItemVisible(stripElement.NewItem);
        }

        private void VentasPageView_PageRemoving(object sender, RadPageViewCancelEventArgs e)
        {
            if (XtraMessageBox.Show(CajaComunWin.Herramientas.Globales.MsBoxLook(), this, "¿Confirma la Eliminación de este Vale de Venta?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
            {
                ImprimirPorArea(true); //Imprimir cancelación a las áreas

                if (valeActual.MovimientoDetalle.Any())
                    valeActual.EstadoRegistro = (byte)EstadoRegistro.Borrado;
                else
                    dc.Movimiento.DeleteOnSubmit(valeActual);

                dc.SubmitChanges();

                vales.Remove(valeActual);

                if (!vales.Any())
                    CrearNuevoVale();
            }
            else
                e.Cancel = true;
        }

        private void VentasPageView_SelectedPageChanging(object sender, RadPageViewCancelEventArgs e)
        {
            var paginaActual = VentasPageView.SelectedPage;

            if (paginaActual != null)
            {
                var usuarioButtomActual = paginaActual.Item.ButtonsPanel.Children.FirstOrDefault(s => s.Name == "UsuarioButtom");
                if (usuarioButtomActual != null)
                    usuarioButtomActual.Enabled = false;
            }

            if (e.Page != null)
            {
                var usuarioButtomNuevo = e.Page.Item.ButtonsPanel.Children.FirstOrDefault(s => s.Name == "UsuarioButtom");
                if (usuarioButtomNuevo != null)
                    usuarioButtomNuevo.Enabled = true;

                valeActual = vales.FirstOrDefault(s => s.Documento == e.Page.Text);
            }
        }

        private void VentasPageView_SelectedPageChanged(object sender, EventArgs e)
        {
            movimientoDetalleBindingSource.DataSource = valeActual != null
                                                            ? movimientoDetalleBindingSource.DataSource = valeActual.MovimientoDetalle
                                                            : null;
        }

        //Modificaciones del nombre del Vale con doble clic
        private string currentValue = string.Empty;

        private void ViewElement_EditorInitialized(object sender, RadPageViewEditorEventArgs e)
        {
            var editor = e.ActiveEditor as RadPageViewElement.PageViewItemTextEditor;
            var element = editor.EditorElement as RadTextBoxControlElement;

            currentValue = editor.Value.ToString();

            element.MaxLength = 40;

            element.BackColor = Color.LemonChiffon;

            element.RadPropertyChanging += element_RadPropertyChanging;

            e.ActiveEditor.Validating += ActiveEditor_Validating;
        }

        private void element_RadPropertyChanging(object sender, RadPropertyChangingEventArgs args)
        {
            if (args.Property == RadElement.ContainsFocusProperty)
            {
                if (!(bool)args.NewValue && VentasPageView.ViewElement.ActiveEditor != null)
                    if (!NombreValeCorrecto(VentasPageView.ViewElement.ActiveEditor.Value.ToString()))
                    {
                        VentasPageView.ViewElement.ActiveEditor.Value = currentValue;
                        args.Cancel = true;
                    }
                    else
                    {
                        valeActual.Documento = VentasPageView.ViewElement.ActiveEditor.Value.ToString();
                        dc.SubmitChanges();
                    }
            }
        }

        private void ActiveEditor_Validating(object sender, CancelEventArgs e)
        {
            var editor = sender as RadPageViewElement.PageViewItemTextEditor;

            if (editor != null)
                if (!NombreValeCorrecto(VentasPageView.ViewElement.ActiveEditor.Value.ToString()))
                {
                    VentasPageView.ViewElement.ActiveEditor.Value = currentValue;
                    e.Cancel = true;
                }
                else
                {
                    valeActual.Documento = VentasPageView.ViewElement.ActiveEditor.Value.ToString();
                    dc.SubmitChanges();
                }
        }

        private bool NombreValeCorrecto(string nombreVale)
        {
            var valesExistentes = vales.Where(s => s != valeActual).Select(s => s.Documento).ToArray();

            var valido = (nombreVale.Trim() != String.Empty && valesExistentes.All(s => s != nombreVale));

            if (!valido)
                Globales.PantallaPrincipal.MostraNotificacion("<size=15>  El nombre del vale no puede estar en Blanco o ya existe. Rectifíquelo.", "<size=12><color=Red>Error", TipoNotificacion.Error, 5);

            return valido;
        }

        #endregion

        #region Grid de Venta

        private void ValeVtaGridView_ShownEditor(object sender, EventArgs e)
        {
            var view = sender as GridView;

            if (view.FocusedColumn.FieldName == "CantidadEmpaque")
            {
                //CantidadLlevarRepositoryItemSpinEdit.MaxValue = (decimal)view.GetRowCellValue(view.FocusedRowHandle, view.Columns["CantidadProducto"]);
                var editor = (SpinEdit)view.ActiveEditor;

                var cantidad = (decimal)view.GetRowCellValue(view.FocusedRowHandle, view.Columns["CantidadProducto"]);

                editor.Properties.MaxValue = cantidad < 0 ? 0 : cantidad;
            }
        }

        private void ValeVtaGridView_ShowingEditor(object sender, CancelEventArgs e)
        {
            var view = sender as GridView;

            if (view.FocusedColumn.FieldName == "EstadoRegistro")
            {
                e.Cancel = true;

                if (view.GetFocusedRowCellValue("EstadoRegistro") != null)
                {
                    switch ((byte)view.GetFocusedRowCellValue("EstadoRegistro"))
                    {
                        case (byte)EstadoRegistro.NoVisible: //El área no imprime (se pone No Visible cuando se crea registro)
                            return;
                        case (byte)EstadoRegistro.Pendiente: //No impreso
                            view.SetFocusedRowCellValue("EstadoRegistro", (byte)EstadoRegistro.Activo);
                            break;
                        case (byte)EstadoRegistro.Activo: //Impreso y pongo su estado a Reimpreso (Modificado)
                            view.SetFocusedRowCellValue("EstadoRegistro", (byte)EstadoRegistro.Modificado);
                            break;
                    }

                    PrintHelper.ImprimirProductoEnArea(dc, (MovimientoDetalle)view.GetRow(view.FocusedRowHandle));
                }
            }
        }

        private void ValeVtaGridView_HiddenEditor(object sender, EventArgs e)
        {
            //var view = sender as GridView;

            //if (view.FocusedColumn.FieldName == "CantidadEmpaque")
            //    ProductoMultiColumnComboBox.Focus();
        }

        //Para Pintar el Encabezado del Grid en Dependencia del color del Tipo de movimiento
        private void ValeVtaGridView_CustomDrawColumnHeader(object sender, ColumnHeaderCustomDrawEventArgs e)
        {
            if (e.Column == null || valeActual == null) return;
            Rectangle rect = e.Bounds;
            ControlPaint.DrawBorder3D(e.Graphics, e.Bounds);
            Brush brush = e.Cache.GetGradientBrush(rect, Color.FromArgb(valeActual.TipoMovimiento.Color), Color.GreenYellow, LinearGradientMode.BackwardDiagonal);
            rect.Inflate(-1, -1);
            // Fill column headers with the specified colors. 
            e.Graphics.FillRectangle(brush, rect);
            e.Appearance.DrawString(e.Cache, e.Info.Caption, e.Info.CaptionRect);
            // Draw the filter and sort buttons. 
            foreach (DrawElementInfo info in e.Info.InnerElements.Cast<DrawElementInfo>().Where(info => info.Visible))
            {
                DevExpress.Utils.Drawing.ObjectPainter.DrawObject(e.Cache, info.ElementPainter, info.ElementInfo);
            }
            e.Handled = true;
        }

        private void ValeVtaGridView_CustomUnboundColumnData(object sender, DevExpress.XtraGrid.Views.Base.CustomColumnDataEventArgs e)
        {
            if (e.Column.FieldName == "Borrar" && e.IsGetData)
            {
                var estadoRegistro = ((MovimientoDetalle)e.Row).EstadoRegistro;
                e.Value = !valeActual.Impreso && (estadoRegistro == (byte)EstadoRegistro.NoVisible || estadoRegistro == (byte)EstadoRegistro.Pendiente);
            }
        }

        private void CantidadLlevarRepositoryItemSpinEdit_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;
                ProductosPanorama.Focus();
            }
        }

        #endregion

        //Cantidad
        #region Cantidad
        private void CantidadSpinEditor_ValueChanging(object sender, ValueChangingEventArgs e)
        {
            if (decimal.Parse(e.NewValue.ToString()) == 0)
            {
                if (decimal.Parse(e.OldValue.ToString()) > 0)
                    e.NewValue = CantidadSpinEditor.Increment * -1;
                else
                    e.NewValue = CantidadSpinEditor.Increment;

                e.Cancel = true;

                CantidadSpinEditor.Value = decimal.Parse(e.NewValue.ToString());
            }
        }

        private void CantidadSpinEditor_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                ProductoMultiColumnComboBox.Focus();
        }

        #endregion

        #region Comun

        private void SalvarDatos()
        {
            dc.SubmitChanges();

            RefrescaProductos(false);
        }

        private void MonedaConversionLookUpEdit_EditValueChanged(object sender, EventArgs e)
        {
            ActualizarCobrarConvertido();
        }

        #endregion

        private void Venta_FormClosed(object sender, FormClosedEventArgs e)
        {
            Globales.PantallaPrincipal.CajaDesktopAlert.Hide();
        }






    }
}
