using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls;
using CajaComun;
using CajaComun.Datos;
using DevExpress.Web.ASPxCallback;
using DevExpress.Web.ASPxClasses;
using DevExpress.Web.ASPxGridView;
using Telerik.Web.UI;

namespace CajaWeb
{
    public partial class _Default : System.Web.UI.Page
    {
        protected List<ProductosParaVenta> Productos
        {
            get { return (List<ProductosParaVenta>)Session["_productosGridLookupItem"]; }
            set { Session["_productosGridLookupItem"] = value; }
        }

        protected decimal Propina
        {
            get { return (decimal)(Session["_cpPpropina"] ?? 0m); }
            set { Session["_cpPpropina"] = value; }
        }

        protected override void OnPreInit(EventArgs e)
        {

            // Verifico que esté autentificado
            if (AppHelper.ObtenerTurnoActual() == null /*&& !FormsAuthentication.LoginUrl.Equals(Request.AppRelativeCurrentExecutionFilePath.Substring(1))*/)
            {
                if (Page.IsCallback)
                    ASPxWebControl.RedirectOnCallback("~/Autenticacion.aspx");
                else
                    Response.Redirect("~/Autenticacion.aspx", true);

                return;
            }

            base.OnPreInit(e);

            Title = Session["_NombreCentro"] + " - Usuario: " + AppHelper.ObtenerUsuarioActual().NombreUsuario;

            AppDomain.CurrentDomain.UnhandledException += OnUnhandledException;
        }

        private void OnUnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            Server.Transfer("PaginaErrorSinMaster.aspx");
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack || IsCallback) return;

            Inicializa_Vales();

            Productos = Producto.CargarProductosParaLaVenta();

            var categorias = Productos.Where(p => p.Producto.Categoria.EstadoRegistro == (byte)EstadoRegistro.Activo && p.Producto.MuestraTeclaCaliente)
                                                        .Select(p => p.Producto.Categoria).Distinct()
                                                        .OrderBy(c => c.OrdenMenu);

            //CategoriasRadTabStrip.DataSource = categorias;
            //CategoriasRadTabStrip.DataBind();

            CategoriasImageSlider.DataSource = categorias;
            CategoriasImageSlider.DataBind();

            foreach (var categoria in categorias)
            {
                var tileGroup = new TileGroup();

                foreach (var pv in Productos.Where(p => p.Producto.CategoriaId == categoria.CategoriaId && p.Producto.MuestraTeclaCaliente)
                                            .Select(s=>s.Producto).Distinct())
                {
                    var tile = new RadTextTile
                    {
                        Width = 150,
                        Height = 50,
                        ToolTip = pv.Nombre,
                        Skin = "MetroTouch"
                    };

                    tile.Attributes.Add("ProductoId", pv.ProductoId.ToString());
                    tile.Name = pv.ProductoId.ToString();

                    tile.Controls.Add(new LiteralControl("<div style='text-align: center'>" + pv.Codigo + " ($" + pv.PrecioVenta + ")</div>"));
                    tile.Controls.Add(new LiteralControl("<div style='text-align: center'>" + pv.Abreviatura +"</div>"));

                    tile.Font.Bold = true;
                    tile.Font.Size = new FontUnit(FontSize.Medium);
                    tileGroup.Tiles.Add(tile);
                }

                var tileList = new RadTileList
                {
                    CssClass = "ProductoTileList",
                    ID = "ProductosTileList_" + categoria.CategoriaId,
                    TileRows = 8,
                    ScrollingMode = TileListScrollingMode.Accelerated,
                    Width = 10,
                    Height = 10
                };

                tileList.Groups.Add(tileGroup);

                tileList.OnClientTileClicked = "OnProductoTileclicked";

                TileSplitterContentControl.Controls.Add(tileList);
            }

            if (AppHelper.ObtenerCajaActual().ValeDetallado)
            {
                VentaGridView.SettingsPager.Mode = GridViewPagerMode.EndlessPaging;
                VentaGridView.Settings.VerticalScrollBarStyle = GridViewVerticalScrollBarStyle.Virtual;
            }
            else
            {
                VentaGridView.SettingsPager.Mode = GridViewPagerMode.ShowAllRecords;
                VentaGridView.Settings.VerticalScrollBarMode = ScrollBarMode.Auto;
            }
        }

        private void Inicializa_Vales()
        {
            using (var dc = new CajaDataContext())
            {
                if (!dc.Movimiento.Any(s => s.EstadoRegistro == (byte) EstadoRegistro.Pendiente && s.TipoMovimiento.EnCaja
                                             && s.CajaId == AppHelper.ObtenerCajaActual().CajaId
                                             && s.TurnoId == AppHelper.ObtenerTurnoActual().TurnoId
                                             && (AppHelper.ObtenerUsuarioActual().UsuarioId == 0 || s.CreadoPorUsuarioId == AppHelper.ObtenerUsuarioActual().UsuarioId)))
                {
                    var newVale = Movimiento.CrearNuevoMovimientoVenta(dc);
                    dc.Movimiento.InsertOnSubmit(newVale);
                    dc.SubmitChanges();
                }
            }
            ValesRadTabStrip.DataBind();

            ValesRadTabStrip.SelectedIndex = 0;

            hfVale.Value = ValesRadTabStrip.SelectedTab.Value;

            VentaGridView.DataBind();
        }

        protected void ValesLinqDataSource_Selecting(object sender, LinqDataSourceSelectEventArgs e)
        {
            e.Result = new CajaDataContext().Movimiento.Where(s => s.EstadoRegistro == (byte)EstadoRegistro.Pendiente && s.TipoMovimiento.EnCaja
                                             && s.CajaId == AppHelper.ObtenerCajaActual().CajaId
                                             && s.TurnoId == AppHelper.ObtenerTurnoActual().TurnoId
                                             && (AppHelper.ObtenerUsuarioActual().UsuarioId == 0 || s.CreadoPorUsuarioId == AppHelper.ObtenerUsuarioActual().UsuarioId))
                                             .OrderBy(s => s.Documento);
        }

        protected void ProductosLinqDataSource_Selecting(object sender, LinqDataSourceSelectEventArgs e)
        {
            e.Result = Productos.Select(p=>p.Producto);
        }

        protected void AddValeASPxButton_Click(object sender, EventArgs e)
        {
            using (var dc = new CajaDataContext())
            {
                var newVale = Movimiento.CrearNuevoMovimientoVenta(dc);
                dc.Movimiento.InsertOnSubmit(newVale);
                dc.SubmitChanges();

                ValesRadTabStrip.DataBind();

                var newTab = ValesRadTabStrip.FindTabByValue(newVale.MovimientoId.ToString());

                ValesRadTabStrip.SelectedIndex = newTab.Index;
                hfVale.Value = newTab.Value;

                //VentaGridView.DataBind();
            }
        }

        protected void EliminarValeButton_Click(object sender, EventArgs e)
        {
            using (var dc = new CajaDataContext())
            {
                var vale = dc.Movimiento.FirstOrDefault(s=>s.MovimientoId == Convert.ToInt32(ValesRadTabStrip.SelectedTab.Value));

                if (vale == null) return;

                PrintHelper.ImprimirPorArea(dc, vale, true);

                if (vale.MovimientoDetalle.Any())
                    vale.EstadoRegistro = (byte)EstadoRegistro.Borrado;
                else
                    dc.Movimiento.DeleteOnSubmit(vale);

                dc.SubmitChanges();
            }

            Inicializa_Vales();
        }

        protected void VentaGridView_OnCustomCallback(object sender, ASPxGridViewCustomCallbackEventArgs e)
        {
            var parametro = new JavaScriptSerializer().Deserialize<CallbackEventParameter>(e.Parameters);

            VentaGridView.JSProperties["cpComando"] = parametro.Comando;

            switch (parametro.Comando)
            {
                case "AddProducto":
                    using (var dc = new CajaDataContext())
                    {
                        var valeActual = dc.Movimiento.FirstOrDefault(s => s.MovimientoId == Convert.ToInt32(ValesRadTabStrip.SelectedTab.Value));
                        var detalle = valeActual.MovimientoDetalle.FirstOrDefault(s => s.MovimientoId == Int32.Parse(ValesRadTabStrip.SelectedTab.Value) 
                                                                            && s.ProductoId == parametro.ProductoId && s.CantidadProducto > 0 
                                                                            && ((s.Area.ImprimeVale && s.EstadoRegistro == (byte)EstadoRegistro.Pendiente) 
                                                                                    || !s.Area.ImprimeVale));

                        if (detalle != null && !AppHelper.ObtenerCajaActual().ValeDetallado && (decimal)CantidadASPxSpinEdit.Value > 0)
                            // el producto existe, se imprime y se permite resumen de productos,  
                            detalle.CantidadProducto += (decimal)CantidadASPxSpinEdit.Value;
                        else
                            //los productos los detallo conforme entran (no se hace resumen)
                        {
                            var producto = Productos.FirstOrDefault(p => p.Producto.ProductoId == parametro.ProductoId);

                            dc.MovimientoDetalle.InsertOnSubmit(new MovimientoDetalle
                            {
                                MovimientoId = Int32.Parse(ValesRadTabStrip.SelectedTab.Value),
                                ProductoId = parametro.ProductoId,
                                ProductoDestinoId = parametro.ProductoId,
                                Precio = valeActual.TipoMovimiento.IngresaEfectivo
                                            ? valeActual.TipoMovimiento.AlCosto //Precio de Venta = Precio de Costo
                                                ? producto.Costo
                                                : producto.Producto.PrecioVenta
                                            : 0, // No ingresa Efectivo
                                PrecioCosto = producto.Costo,
                                PrecioCostoAnterior = producto.Costo,
                                CantidadProducto = (decimal) CantidadASPxSpinEdit.Value,
                                AreaId = producto.Area.AreaId,
                                AreaSolicitudId = producto.AreaSolicitud.AreaId,
                                EstadoRegistro = producto.Area.ImprimeVale
                                    ? (byte) EstadoRegistro.Pendiente
                                    : (byte) EstadoRegistro.NoVisible

                            });
                        }
                        dc.SubmitChanges();
                        VentaGridView.DataBind();
                        var pos = (!AppHelper.ObtenerCajaActual().ValeDetallado && detalle != null && (decimal) CantidadASPxSpinEdit.Value > 0) 
                                    ? VentaGridView.FindVisibleIndexByKeyValue(detalle.MovimientoDetalleId)
                                    : 0;
                        VentaGridView.FocusedRowIndex = VentaGridView.ScrollToVisibleIndexOnClient = pos;
                    }
                    
                    break;
                case "ImprimirVale":
                    using (var dc = new CajaDataContext())
                    {
                        var valeActual = dc.Movimiento.FirstOrDefault(s => s.MovimientoId == Convert.ToInt32(ValesRadTabStrip.SelectedTab.Value));

                        if (valeActual != null)
                        {
                            //PrintHelper.ImprimirPorArea(dc, valeActual);
                            PrintHelper.ImprimirVale(valeActual, Propina);
                            valeActual.Impreso = true;
                            dc.SubmitChanges();
                            VentaGridView.DataBind();
                        }
                    }
                    break;
                case "ImprimirArea":
                    using (var dc = new CajaDataContext())
                    {
                        var valeActual = dc.Movimiento.FirstOrDefault(s => s.MovimientoId == Convert.ToInt32(ValesRadTabStrip.SelectedTab.Value));

                        if (valeActual != null)
                        {
                            PrintHelper.ImprimirPorArea(dc, valeActual);
                            VentaGridView.DataBind();
                        }
                    }
                    break;
                case "CambiarVale":
                    using (var dc = new CajaDataContext())
                    {
                        var valeActual = dc.Movimiento.FirstOrDefault(s => s.MovimientoId == Convert.ToInt32(ValesRadTabStrip.SelectedTab.Value));

                        if (valeActual != null)
                        {
                            var tipoMovIdAntes = valeActual.TipoMovimientoId;

                            valeActual.TipoMovimientoId = parametro.TipoMovimientoId;
                            valeActual.Notas = parametro.Notas;

                            if (parametro.TipoMovimientoId != tipoMovIdAntes)
                                //si cambio el tipo de movimiento
                            {
                                var movDetalles = from detalle in valeActual.MovimientoDetalle
                                    from producto in Productos
                                    where detalle.ProductoId == producto.Producto.ProductoId && detalle.AreaId == producto.Area.AreaId
                                    select new {detalle, producto.Costo, producto.Producto.PrecioVenta};

                                foreach (var md in movDetalles)
                                {
                                    md.detalle.Precio = valeActual.TipoMovimiento.IngresaEfectivo
                                        ? valeActual.TipoMovimiento.AlCosto
                                            ? md.Costo
                                            : md.PrecioVenta
                                        : 0;
                                }
                            }

                            dc.SubmitChanges();

                            VentaGridView.DataBind();
                        }
                    }
                    break;
            }
        }

        protected void CajaASPxCallback_Callback(object source, CallbackEventArgs e)
        {
            var parametro = new JavaScriptSerializer().Deserialize<CallbackEventParameter>(e.Parameter);

            VentaGridView.JSProperties["cpComando"] = parametro.Comando;

            switch (parametro.Comando)
            {
                case "ReImprimir":
                    var vale = Movimiento.ObtenerUltimoMovimientoVenta(new CajaDataContext());
                    if (vale != null)
                        PrintHelper.ImprimirVale(vale, vale.Propina, true);
                    else
                        e.Result = "No existen vales.";
                    break;
                //case "ImprimirVale":
                //    using (var dc = new CajaDataContext())
                //    {
                //        var valeActual = dc.Movimiento.FirstOrDefault(s => s.MovimientoId == Convert.ToInt32(ValesRadTabStrip.SelectedTab.Value));

                //        if (valeActual != null)
                //        {
                //            //PrintHelper.ImprimirPorArea(dc, valeActual);
                //            PrintHelper.ImprimirVale(valeActual, Propina);
                //            valeActual.Impreso = true;
                //            dc.SubmitChanges();
                //            VentaGridView.DataBind();
                //        }
                //    }
                //    break;
            }
        }

        protected void VentaGridView_OnDataBound(object sender, EventArgs e)
        {
            var grid = sender as ASPxGridView;

            var total = 0m;
            Propina = 0m;

            using (var dc = new CajaDataContext())
            {
                var valeActual = dc.Movimiento.FirstOrDefault(s => s.MovimientoId == Convert.ToInt32(ValesRadTabStrip.SelectedTab.Value));
                var configuracion = dc.Configuracion.FirstOrDefault();

                //grid.JSProperties["cpAlCosto"] = false;
                grid.JSProperties["cpIngresaEfectivo"] = true;

                if (valeActual != null)
                {
                    //if (!valeActual.TipoMovimiento.AlCosto)
                    total = Convert.ToDecimal(grid.GetTotalSummaryValue(grid.TotalSummary["Importe"]));
                    
                    Propina = (total*valeActual.Caja.PorcientoPropina/100).Redondear(configuracion.RedondearPropina);

                    grid.Styles.Header.BackColor = Color.FromArgb(valeActual.TipoMovimiento.Color);

                    //grid.JSProperties["cpAlCosto"] = valeActual.TipoMovimiento.AlCosto;
                    grid.JSProperties["cpIngresaEfectivo"] = valeActual.TipoMovimiento.IngresaEfectivo;
                    grid.JSProperties["cpTipoMovimiento"] = valeActual.TipoMovimientoId;
                    grid.JSProperties["cpNotas"] = valeActual.Notas;
                    //valeActual.Propina = propina;
                    grid.JSProperties["cpImprimirAreaButtonEnabled"] = valeActual.MovimientoDetalle.Any(s => s.Area.ImprimeVale && s.EstadoRegistro == (byte)EstadoRegistro.Pendiente);
                    var imprimirValeButtonEnabled = valeActual.MovimientoDetalle.Any();
                    grid.JSProperties["cpImprimirValeButtonEnabled"] = imprimirValeButtonEnabled;
                    grid.JSProperties["cpCobrarButtonEnabled"] = imprimirValeButtonEnabled && (!AppHelper.ObtenerCajaActual().ImprimirAntesDeCobrar || (AppHelper.ObtenerCajaActual().ImprimirAntesDeCobrar && !ImprimirAreaButton.Enabled));
                }

                var porCobrar = (total + Propina).Redondear(configuracion.RedondearEfectivo);

                grid.JSProperties["cpImporteTotal"] = porCobrar;

                //TotalACobrarLabel.Text = (bool)grid.JSProperties["cpAlCosto"] ? "0.00" : porCobrar.ToString("$# ##0.00");
                TotalACobrarLabel.Text = (bool)grid.JSProperties["cpIngresaEfectivo"] ? porCobrar.ToString("$# ##0.00") : "0.00";
            }
        }

        protected void OnRadNotificationCallbackUpdate(object sender, RadNotificationEventArgs e)
        {
            var args = e.Value.Split('|');
            RadNotificationControl.Text = args[0];
            RadNotificationControl.ContentIcon = args[1];
        }

        protected void bCASH_OnClick(object sender, EventArgs e)
        {

            var cajaActual = AppHelper.ObtenerCajaActual();

            using (var dc = new CajaDataContext())
            {
                var vale = dc.Movimiento.FirstOrDefault(s => s.MovimientoId == Convert.ToInt32(ValesRadTabStrip.SelectedTab.Value));
                var configuracion = dc.Configuracion.FirstOrDefault();

                if (vale == null || configuracion == null) return;

                if (vale.TipoMovimiento.AlCosto)
                {
                    foreach (var movimientoDetalle in vale.MovimientoDetalle)
                        movimientoDetalle.Precio = 0;

                    Propina = 0;

                    if (cajaActual.ImprimeVale)
                        PrintHelper.ImprimirVale(vale, Propina);
                }
                else
                {
                    vale.Propina = Propina;

                    vale.Descuento = (decimal)tbDescuento.Value;

                    if (cajaActual.AbrirCajonAutomatico)
                    {
                        var ticket = new PrintHelper.CreaTicket();
                        ticket.AbreCajon(); //abre el cajon
                    }

                    PrintHelper.ImprimirVale(vale, Propina, false, true, (decimal)tbPagoCon.Value, decimal.Parse(tbCambio.Text), 1, tbConvertido.Text);

                    var msg = "<table style=\"font-size: xx-large\"><tr style=\"color: blue\"><td>Total:</td><td style=\"text-align: right; width: 120px\">" +
                                string.Format("{0:# ##0.00}", Decimal.Parse(tbACobrar.Text)) + "</td></tr><tr style=\"color: green\"><td>Pagado:</td><td style=\"text-align: right\">" +
                                string.Format("{0:# ##0.00}", tbPagoCon.Value) + "</td></tr><tr style=\"color: red\"><td>Devolver:</td><td style=\"text-align: right\">" +
                                string.Format("{0:# ##0.00}", Decimal.Parse(tbCambio.Text)) + "</td></tr></table>";

                    RadAjaxManager1.ResponseScripts.Add(string.Format("ShowNotification('{0}','ok')", msg));

                }

                vale.EstadoRegistro = (byte)EstadoRegistro.Modificado;

                dc.SubmitChanges();

                //Verifico si ha impreso o no los vales de solicitud
                if (!cajaActual.ImprimirAntesDeCobrar) //si no se limita la impresión antes de cobrar
                    PrintHelper.ImprimirPorArea(dc, vale); //mando a imprimir los no impresos

                //Si los movimientos se procesan al momento efectúo su rebaja en inventario en un hilo independiente para evitar demoras
                if (configuracion.ProcesarMovimientoAlMomento)
                    Movimiento.HacerEfectivoMovimientos(AppHelper.ObtenerTurnoActual().TurnoId, dc, vale.MovimientoId);
                //{
                //    var ctx = HttpContext.Current;
                //    var turnoId = AppHelper.ObtenerTurnoActual().TurnoId;
                //    var movimientoId = vale.MovimientoId;
                //    Task.Factory.StartNew(() =>
                //    {
                //        HttpContext.Current = ctx;
                //        Movimiento.HacerEfectivoMovimientos(turnoId, movimientoId);
                //    })
                //    .ContinueWith(t =>
                //    {
                //        ComunExceptionHelper.MostrarComunException(t.Exception.InnerException.Message);
                //    }, TaskContinuationOptions.OnlyOnFaulted);
                //}
                    
            }

            Inicializa_Vales();
        }

        [System.Web.Services.WebMethod]
        public static bool ValidarNombreVale(int movimientoId, string nombreNuevo, int tipoMovimientoId, string notas)
        {
            using (var dc = new CajaDataContext())
            {
                var mov = dc.Movimiento.FirstOrDefault(s => s.EstadoRegistro == (byte) EstadoRegistro.Pendiente && s.TipoMovimiento.EnCaja
                         && s.CajaId == AppHelper.ObtenerCajaActual().CajaId
                         && s.TurnoId == AppHelper.ObtenerTurnoActual().TurnoId
                         && s.MovimientoId == movimientoId);
                if (mov == null) return false;
                var valueList = dc.Movimiento.Where(s => s != mov).Select(s => s.Documento).ToArray();
                var isValid = valueList.All(s => !String.Equals(s, nombreNuevo, StringComparison.CurrentCultureIgnoreCase));
                if (isValid)
                {
                    mov.Documento = nombreNuevo;
                    mov.TipoMovimientoId = tipoMovimientoId;
                    mov.Notas = notas;
                    dc.SubmitChanges();
                }
                return isValid;
            }
        }
    }

    class CallbackEventParameter
    {
        public string Comando { get; set; }
        public int ProductoId { get; set; }
        public int TipoMovimientoId { get; set; }
        public string Notas { get; set; }
    }
}