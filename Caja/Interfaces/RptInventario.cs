using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using Caja.Controles;
using Caja.Herramientas;
using CajaComun;
using CajaComun.Datos;
using DevExpress.Utils;
using DevExpress.Utils.Menu;
using DevExpress.XtraSplashScreen;

namespace Caja.Interfaces
    {

        public partial class RptInventario : CajaForm
        {
            private CajaDataContext dc = new CajaDataContext();

            //private int[] _areas = new int[]{};

            public RptInventario(params int[] areas)
            {
              //  _areas = areas;

                InitializeComponent();
            }

            public RptInventario()
            {
                //  _areas = areas;

                InitializeComponent();

                InventarioLayoutMRUEdit.PivotControl = InventarioPivotGridControl;
                InventarioLayoutMRUEdit.DContext = dc;
            }

            private void RptInventario_Load(object sender, EventArgs e)
            {
                //var dlg = new pWaitForm(Globales.PantallaPrincipal, "Obteniendo Información", "Por favor espere...");
                //var dc = new CajaDataContext();


                var dias = dc.Configuracion.FirstOrDefault().TiempoReposicionInventario;

                var maxMinAlmacen= new List<InventarioCompras>();

                if (dc.Area.Any(s => s.EsAlmacen))
                {
                    //Calcular los stock Max y Min para el o los almacenes
                        maxMinAlmacen = dc.MovimientoDetalle.Where(w => w.Movimiento.TipoMovimiento.TipoOperacion==(int)TipoOperacion.Salida && w.Movimiento.AreaEnvia.EsAlmacen ).ToList()
                        .Where(w => !w.Producto.EsConformado && !w.Producto.NoInventariado)
                        .GroupBy(g => new
                        {
                            g.Area.NombreArea,
                            g.Producto,
                            g.PrecioCosto,
                            g.Precio

                        }).Select(s => new InventarioCompras
                        {
                            NombreArea = s.Key.NombreArea,
                            PrecioCosto = 0,
                            PrecioVenta = 0,
                            StockMax = s.Max(m => m.CantidadProducto),
                            StockMin = s.Min(m => m.CantidadProducto) > 0 ? s.Min(m => m.CantidadProducto) : 0,
                            PromedioVenta = s.Average(m => m.CantidadProducto),
                            Nombre = s.Key.Producto.Nombre,
                            Codigo = s.Key.Producto.Codigo,
                            UM = s.Key.Producto.UnidadMedida.Abreviatura,
                            Categoria = s.Key.Producto.Categoria.Nombre,
                            Cantidad = 0,
                            CantidadInicial = 0,
                            CantidadPedido = 0,
                            PuntoPedido = 0,
                            Dias = dias
                        }).ToList();

                    var invAlmacen = dc.Inventario.Where(w => w.Area.EsAlmacen)
                        .Select(s => new InventarioCompras
                        {
                            NombreArea = s.Area.NombreArea,
                            PrecioCosto = s.Producto.PrecioCosto,
                            PrecioVenta = s.Producto.PrecioVenta,
                            StockMax = 0,
                            StockMin = 0,
                            PromedioVenta = 0,
                            Nombre = s.Producto.Nombre,
                            Codigo = s.Producto.Codigo,
                            UM = s.Producto.UnidadMedida.Abreviatura,
                            Categoria = s.Producto.Categoria.Nombre,
                            Cantidad = s.Cantidad,
                            CantidadInicial = s.CantidadInicial,
                            CantidadPedido = 0,
                            PuntoPedido = 0,
                            Dias = 0,
                        }).ToList();
                    maxMinAlmacen.AddRange(invAlmacen);
                }

                //Calcular los stock Max y Min para las demás áreas
                var maxMin = dc.MovimientoDetalle.Where(w => w.Movimiento.TipoMovimiento.IngresaEfectivo).ToList()
                    .Where(w=> !w.Producto.EsConformado & !w.Producto.NoInventariado)
                    .GroupBy(g=> new{
                                            g.Area,
                                            g.Producto,
                                            g.PrecioCosto,g.Precio
                                         
                                        }).Select(s => new InventarioCompras
                    {
                        NombreArea = s.Key.Area.NombreArea,
                        PrecioCosto = 0,
                        PrecioVenta =0,
                        StockMax = s.Max(m=> m.CantidadProducto),
                        StockMin = s.Min(m => m.CantidadProducto)>0 ?s.Min(m => m.CantidadProducto):0,
                        PromedioVenta = s.Average(m => m.CantidadProducto),Nombre =s.Key.Producto.Nombre,
                        Codigo =s.Key.Producto.Codigo,
                        UM =s.Key.Producto.UnidadMedida.Abreviatura,
                        Categoria = s.Key.Producto.Categoria.Nombre,
                        Cantidad = 0,
                        CantidadInicial =0,
                        CantidadPedido = 0,
                        PuntoPedido =0,
                        Dias = dias}).ToList();

                var inventario = dc.Inventario.Where(w=> !w.Area.EsAlmacen )
                    .Select(s => new InventarioCompras
                    {
                        NombreArea = s.Area.NombreArea,
                        PrecioCosto = s.Producto.PrecioCosto,
                        PrecioVenta = s.Producto.PrecioVenta,
                        StockMax = 0,
                        StockMin = 0,
                        PromedioVenta =0,
                        Nombre = s.Producto.Nombre,
                        Codigo = s.Producto.Codigo,
                        UM = s.Producto.UnidadMedida.Abreviatura,
                        Categoria = s.Producto.Categoria.Nombre,
                        Cantidad = s.Cantidad,
                        CantidadInicial = s.CantidadInicial,
                        CantidadPedido = 0,
                        PuntoPedido = 0,
                        Dias = 0,
                    }).ToList();

                maxMin.AddRange(inventario);

                maxMinAlmacen.AddRange(maxMin);

                var inventarioFinal = maxMinAlmacen.GroupBy(g => new
                                                                {
                                                                    g.NombreArea,g.Codigo,
                                                                    g.Nombre,
                                                                    g.Categoria,
                                                                    g.UM
                                                                })
                    .Select(s => new InventarioCompras
                                        {
                                            NombreArea = s.Key.NombreArea,
                                            PrecioCosto = s.Sum(sm => sm.PrecioCosto),
                                            PrecioVenta = s.Sum(sm => sm.PrecioVenta),
                                            StockMax = s.Sum(sm => sm.StockMax) * s.Sum(sm => sm.Dias) + s.Sum(sm => sm.StockMin) * s.Sum(sm => sm.Dias),
                                            StockMin = s.Sum(sm => sm.StockMin)*dias,
                                            PromedioVenta = s.Sum(sm => sm.PromedioVenta),
                                            Nombre = s.Key.Nombre,
                                            Codigo = s.Key.Codigo,
                                            UM = s.Key.UM,
                                            Categoria = s.Key.Categoria,
                                            Cantidad = s.Sum(sm => sm.Cantidad),
                                            CantidadPedido = (s.Sum(sm => sm.StockMax) * s.Sum(sm => sm.Dias) + s.Sum(sm => sm.StockMin) * s.Sum(sm => sm.Dias))!=0 ?s.Sum(sm => sm.StockMax) * s.Sum(sm => sm.Dias) + s.Sum(sm => sm.StockMin) * s.Sum(sm => sm.Dias) - s.Sum(sm => sm.Cantidad):0,
                                            PuntoPedido = s.Sum(sm => sm.PromedioVenta) * s.Sum(sm => sm.Dias) + s.Sum(sm => sm.StockMin) * s.Sum(sm => sm.Dias),
                                        }).ToList().OrderBy(o => o.NombreArea).ThenBy(t => t.Codigo);
                

                InventarioPivotGridControl.DataSource = inventarioFinal.ToList();
                
                //dlg.Close();
            }

            private void ImprimirExcelButton_Click(object sender, EventArgs e)
            {
                DevExpressHelper.ShowPreview(InventarioPivotGridControl, "Inventarios", true);
            }

            private void InventarioPivotGridControl_PopupMenuShowing(object sender, DevExpress.XtraPivotGrid.PopupMenuShowingEventArgs e)
            {
                e.Menu.Items.Add(new DXMenuItem("Ajustar Columnas al Contenido", BestFit_ItemClick) { BeginGroup = true, Image = Properties.Resources.fit });
            }

            private void BestFit_ItemClick(object sender, EventArgs e)
            {
                InventarioPivotGridControl.BestFit();
            }

            private void RptInventario_Shown(object sender, EventArgs e)
            {
                InventarioPivotGridControl.BestFit();
            }
        }
    }
