using Caja.Herramientas;
using CajaComun;
using CajaComun.Datos;
using CajaComunWin.Herramientas;
using DevExpress.Utils.Menu;
using DevExpress.XtraPivotGrid;
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Globales = Caja.Herramientas.Globales;
using Movimiento = CajaComun.Datos.Movimiento;

namespace Caja.Interfaces
{
    public partial class RptMovimientos : Form
    {
        private CajaDataContext dc = new CajaDataContext();
        private Configuracion configuracion;

        public RptMovimientos()
        {
            InitializeComponent();

            MovimientoLayoutMRUEdit.PivotControl = MovimientoPivotGridControl;
            MovimientoLayoutMRUEdit.DContext = dc;
            configuracion = dc.Configuracion.FirstOrDefault();
        }

        private static readonly String[] Estado = { "", "Confirmado", "Borrado", "Inactivo", "Sin Confirmar", "Pendiente", "Otro" };

        private void ActualizarDatosGridMovs()
        {
            var fechaDesde = FDesderadDateTimePicker.Value;
            var fechaHasta = FHastaradDateTimePicker.Value;
            var listaMov = dc.MovimientoDetalle
                .Where(w => w.Movimiento.FechaMovimiento >= fechaDesde && w.Movimiento.FechaMovimiento <= fechaHasta).ToList()
                .Select(s => new
                {
                    Turno = s.Movimiento.Turno == null ? null : s.Movimiento.Turno.Descripcion + " (" + (s.Movimiento.Turno.Cerrado ? "Cerrado->" + String.Format("{0:dd/MM/yyyy h:mm t}", s.Movimiento.Turno.FechaCierre) : "Abierto->" + String.Format("{0:dd/MM/yyyy h:mm t}", s.Movimiento.Turno.FechaInicio)) + ")",
                    Caja = s.Movimiento.Caja == null ? null : s.Movimiento.Caja.NoCaja + " - " + s.Movimiento.Caja.Descripcion,
                    Area = s.Area.Abreviatura,
                    Envia = Movimiento.ObtenerEnvia(s.Movimiento, s.Area.Abreviatura),
                    Recibe = Movimiento.ObtenerRecibe(s.Movimiento, s.Area.Abreviatura),
                    TipoMov = s.Movimiento.TipoMovimiento.Nombre,
                    operacion = s.Movimiento.TipoMovimiento.TipoOperacion == (byte)TipoOperacion.Salida
                                ? "Salida"
                                : "Entrada",
                    s.Movimiento.MovimientoId,
                    s.Movimiento.NoMovimiento,
                    s.Movimiento.NoFactura,
                    s.Movimiento.NoVale,
                    s.Movimiento.TipoMovimiento.EnCaja,
                    s.Movimiento.FechaMovimiento,
                    s.PrecioCosto,
                    s.Precio,
                    s.CantidadProducto,
                    s.Movimiento.Notas,
                    s.Producto.Nombre,
                    s.Producto.Codigo,
                    s.Producto.UnidadMedida.Abreviatura,
                    Categoria = s.Producto.Categoria.Nombre,
                    s.Movimiento.Documento,
                    s.Movimiento.EstadoRegistro,
                    SePuedeBorrar = !s.Movimiento.Turno.Cerrado && s.Movimiento.EstadoRegistro == (byte)EstadoRegistro.Modificado
                }).ToList();
            //Movimientos de entradas cuando las salidas son internas
            //Tomo el área del RecibeId, pues es en Movimiento detalle tengo el área del EnviaId
            //&& w.Movimiento.TipoMovimiento.Nomenclador==(byte)TipoNomenclador.Área
            var listaMovEntrada = dc.MovimientoDetalle
                .Where(md => md.Movimiento.FechaMovimiento >= fechaDesde && md.Movimiento.FechaMovimiento <= fechaHasta
                             && md.Movimiento.TipoMovimiento.TipoOperacion == (byte)TipoOperacion.Salida
                             && md.Movimiento.TipoMovimiento.Nomenclador == (byte)TipoNomenclador.Area
                             && md.Movimiento.AreaRecibe != null && md.Movimiento.AreaRecibe.EsInterna
                             && md.Movimiento.TipoMovimiento.GrupoEstadoResultado != (byte)GrupoEstadoResultado.Gastos).ToList()
                .Select(s => new
                {
                    Turno = s.Movimiento.Turno == null ? null : s.Movimiento.Turno.Descripcion + " (" + (s.Movimiento.Turno.Cerrado ? "Cerrado->" + String.Format("{0:dd/MM/yyyy h:mm t}", s.Movimiento.Turno.FechaCierre) : "Abierto->" + String.Format("{0:dd/MM/yyyy h:mm t}", s.Movimiento.Turno.FechaInicio)) + ")",
                    Caja = s.Movimiento.Caja == null ? null : s.Movimiento.Caja.NoCaja + " - " + s.Movimiento.Caja.Descripcion,
                    Area = s.Movimiento.AreaRecibe.Abreviatura,
                    Envia = Movimiento.ObtenerEnvia(s.Movimiento, s.Area.Abreviatura),
                    Recibe = Movimiento.ObtenerRecibe(s.Movimiento, s.Area.Abreviatura),
                    TipoMov = s.Movimiento.TipoMovimiento.Nombre,
                    operacion = "Entrada",
                    s.Movimiento.MovimientoId,
                    s.Movimiento.NoMovimiento,
                    s.Movimiento.NoFactura,
                    s.Movimiento.NoVale,
                    s.Movimiento.TipoMovimiento.EnCaja,
                    s.Movimiento.FechaMovimiento,
                    PrecioCosto = s.Movimiento.TipoMovimientoId != -1 ? s.PrecioCosto : s.ProductoDestino.PrecioCosto, //Si es conversión cojo costo del producto destino
                    s.Precio,
                    s.CantidadProducto,
                    s.Movimiento.Notas,
                    s.ProductoDestino.Nombre,
                    s.ProductoDestino.Codigo,
                    s.ProductoDestino.UnidadMedida.Abreviatura,
                    Categoria = s.ProductoDestino.Categoria.Nombre,
                    s.Movimiento.Documento,
                    s.Movimiento.EstadoRegistro,
                    SePuedeBorrar = !s.Movimiento.Turno.Cerrado && s.Movimiento.EstadoRegistro == (byte)EstadoRegistro.Modificado
                }).ToList();

            listaMov.AddRange(listaMovEntrada);

            var listaFinal = listaMov.GroupBy(g => new
            {
                g.Turno,
                g.Caja,
                g.Area,
                g.Envia,
                g.Recibe,
                g.TipoMov,
                g.operacion,
                g.MovimientoId,
                g.NoMovimiento,
                g.NoFactura,
                g.NoVale,
                g.FechaMovimiento,
                g.EnCaja,
                g.PrecioCosto,
                g.Precio,
                g.CantidadProducto,
                g.Notas,
                g.Nombre,
                g.Codigo,
                g.Abreviatura,
                g.Categoria,
                g.Documento,
                g.EstadoRegistro,
                g.SePuedeBorrar
            })
                .Select(s => new
                {
                    s.Key.Turno,
                    s.Key.Caja,
                    s.Key.Area,
                    s.Key.Envia,
                    s.Key.Recibe,
                    s.Key.TipoMov,
                    s.Key.operacion,
                    s.Key.MovimientoId,
                    s.Key.NoMovimiento,
                    s.Key.NoFactura,
                    s.Key.NoVale,
                    s.Key.EnCaja,
                    s.Key.FechaMovimiento,
                    s.Key.PrecioCosto,
                    s.Key.Precio,
                    CantidadProducto = s.Sum(sm => sm.CantidadProducto),
                    s.Key.Notas,
                    s.Key.Nombre,
                    s.Key.Codigo,
                    s.Key.Abreviatura,
                    s.Key.Categoria,
                    s.Key.Documento,
                    Estado = Estado[s.Key.EstadoRegistro],
                    s.Key.SePuedeBorrar
                }).OrderBy(o => o.Area).ToList();

            MovimientoPivotGridControl.DataSource = listaFinal;

            MovimientoPivotGridControl.BestFit();
        }

        private void ImprimirExcelButton_Click(object sender, EventArgs e)
        {
            DevExpressHelper.ShowPreview(MovimientoPivotGridControl, "Movimientos", true);
        }

        private void RptMovimientos_Load(object sender, EventArgs e)
        {
            var fecha = AppHelper.ObtenerFechaServerSql(dc);
            FDesderadDateTimePicker.Value = Globales.Turno != null ? Globales.Turno.FechaInicio : fecha;
            FHastaradDateTimePicker.Value = fecha;

        }


        private void FiltrarButton_Click(object sender, EventArgs e)
        {
            using (new Wait(Globales.PantallaPrincipal, "Obteniendo Datos", "Por favor espere...", true))
            {
                ActualizarDatosGridMovs();
            }
        }

        private void Button_ToolTipTextNeeded(object sender, Telerik.WinControls.ToolTipTextNeededEventArgs e)
        {
            switch (((Telerik.WinControls.UI.RadButtonElement)sender).Text)
            {
                case "&Filtrar":
                    e.ToolTipText = "Muestra el Informe con el rango de fechas seleccionadas";
                    break;
                case "&Imprimir":
                    e.ToolTipText = "Muestra el Informe en Vista Previa listo para Imprimir";
                    break;
            }
            using (var graphics = this.CreateGraphics())
            {
                var rowSize = graphics.MeasureString(e.ToolTipText, this.Font).ToSize();
                //e.Offset = new Size(-e.ToolTipText.Length, 0);
                e.Offset = new Size(-rowSize.Width, 0);
            }
        }

        private void VentasPivotGridControl_PopupMenuShowing(object sender, DevExpress.XtraPivotGrid.PopupMenuShowingEventArgs e)
        {
            if (e.MenuType == PivotGridMenuType.FieldValue)
            {
                var valueInfo = e.HitInfo.ValueInfo;
                var campoClic = valueInfo.Field;

                if (campoClic != null && campoClic.Name == NoMovField.Name)
                {
                    var value = valueInfo.GetFieldValue(NoMovField, valueInfo.MaxIndex);
                    if (value != null)
                    {
                        e.Menu.Items.Add(new DXMenuItem("Imprimir Movimiento", ImprimirMovimiento_ItemClick) { Tag = value, BeginGroup = true, Image = Properties.Resources.print_24x24 });

                        var ds = valueInfo.CreateDrillDownDataSource();
                        if (ds.RowCount > 0)
                        {
                            var fila = ds[0];
                            var sePuedeBorrar = fila[SePuedeBorrarField];
                            if (sePuedeBorrar != null && (bool)sePuedeBorrar)
                            {
                                var movimientoId = fila[fieldMovimientoId];
                                if (movimientoId != null)
                                    e.Menu.Items.Add(new DXMenuItem("Borrar Movimiento", BorrarMovimiento_ItemClick) { Tag = movimientoId, BeginGroup = true, Image = Properties.Resources.Salir });
                            }
                        }
                    }
                }
                else if (campoClic != null && campoClic.Name == FacturaGridField.Name)
                {
                    var value = valueInfo.GetFieldValue(FacturaGridField, valueInfo.MaxIndex);
                    if (value != null)
                        e.Menu.Items.Add(new DXMenuItem("Imprimir Factura", ImprimirFactura_ItemClick) { Tag = value, BeginGroup = true, Image = Properties.Resources.print_24x24 });
                }
            }

            e.Menu.Items.Add(new DXMenuItem("Ajustar Columnas al Contenido", BestFit_ItemClick) { BeginGroup = true, Image = Properties.Resources.fit });
        }

        private void BorrarMovimiento_ItemClick(object sender, EventArgs e)
        {
            var usuarioActualId = GlobalesComunes.UsuarioActual.UsuarioId;
            var puedeBorrar = usuarioActualId == 0 || dc.Rol
                .Where(r => r.UsuarioRol.Any(ur => ur.UsuarioId == usuarioActualId))
                .SelectMany(r => r.Permiso)
                .Any(p => p.MenuItem.Pantalla == "Movimientos" && p.TipoPermiso == (byte)TipoPermiso.Modificacion);

            if (!puedeBorrar)
            {
                MessageBox.Show("No tiene permiso para borrar movimientos.", "Acceso denegado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var item = sender as DXMenuItem;
            var movimientoId = (int)item.Tag;
            var mov = dc.Movimiento.FirstOrDefault(s => s.MovimientoId == movimientoId);
            if (mov != null)
            {
                if (MessageBox.Show("¿Está seguro que desea borrar el movimiento " + mov.NoMovimiento + "?", "Borrar Movimiento", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    try
                    {
                        mov.EstadoRegistro = (byte)EstadoRegistro.Borrado;
                        dc.SubmitChanges();
                        ActualizarDatosGridMovs();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error al borrar el movimiento: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }

        }

        private void BestFit_ItemClick(object sender, EventArgs e)
        {
            MovimientoPivotGridControl.BestFit();
        }

        private void MovimientoPivotGridControl_CustomDrawFieldValue(object sender, PivotCustomDrawFieldValueEventArgs e)
        {
            if (e.Field == NoMovField || e.Field == FacturaGridField)
            {
                e.Painter.DrawObject(e.Info);
                e.GraphicsCache.DrawString(e.DisplayText, new Font(e.Appearance.GetFont().FontFamily, e.Appearance.GetFont().Size, FontStyle.Underline), new SolidBrush(Color.Blue), e.Info.CaptionRect, e.Appearance.GetStringFormat());

                e.Handled = true;
            }

        }

        private void MovimientoPivotGridControl_MouseMove(object sender, MouseEventArgs e)
        {
            var hi = MovimientoPivotGridControl.CalcHitInfo(e.Location);

            if (hi.ValueInfo != null && hi.ValueInfo.Item != null && hi.ValueInfo.Item.Value != null
                && hi.ValueInfo.Item.Field != null && (hi.ValueInfo.Item.Field.Name == "NoMovField" || hi.ValueInfo.Item.Field.Name == "FacturaGridField")
                && hi.HitTest == PivotGridHitTest.Value)
                Cursor = Cursors.Hand;
            else
                Cursor = Cursors.Default;
        }

        private void MovimientoPivotGridControl_Click(object sender, EventArgs e)
        {
            var ee = e as MouseEventArgs;
            var piv = sender as PivotGridControl;
            var hi = piv.CalcHitInfo(ee.Location);
            if (hi.ValueInfo != null && hi.ValueInfo.Item != null && hi.ValueInfo.Item.Value != null
                && hi.ValueInfo.Item.Field != null && hi.HitTest == PivotGridHitTest.Value)
            {
                if (hi.ValueInfo.Item.Field.Name == "NoMovField")
                    Imprimir((string)hi.ValueInfo.Item.Value);
                if (hi.ValueInfo.Item.Field.Name == "FacturaGridField")
                    ImprimirFactura((string)hi.ValueInfo.Item.Value);
            }
        }

        private void ImprimirMovimiento_ItemClick(object sender, EventArgs e)
        {
            var item = sender as DXMenuItem;
            Imprimir((string)item.Tag);
        }

        private void ImprimirFactura_ItemClick(object sender, EventArgs e)
        {
            var item = sender as DXMenuItem;
            ImprimirFactura((string)item.Tag);
        }

        void Imprimir(string nMov)
        {
            var mov = dc.Movimiento.FirstOrDefault(s => s.NoMovimiento == nMov);
            if (mov != null) DevExpressHelper.ImprimirMovimiento(this, dc, mov);
        }

        void ImprimirFactura(string nFactura)
        {
            var mov = dc.Movimiento.FirstOrDefault(s => s.NoFactura == nFactura);
            if (mov != null) DevExpressHelper.ImprimirFactura(this, mov, configuracion.FacturaModeloBasico);
        }
    }
}
