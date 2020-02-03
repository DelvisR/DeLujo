using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic;

namespace CajaComun.Datos
    {
        public partial class Inventario
        {
            public static void ProcesarProductoInventario(CajaDataContext dc, List<Inventario> inventarios, List<global::CajaComun.Datos.Producto> productos, int areaId, int productoId, decimal cantidad, byte operacion = (byte)TipoOperacion.Salida, bool pondera = false, decimal precioCosto = 0m)
            {
                var inventario = inventarios.FirstOrDefault(s => s.AreaId == areaId && s.ProductoId == productoId); //producto en el inventario del area
                var inventarioProd = inventarios.Where(s => s.ProductoId == productoId); //todos los productos del inventario
                var inventarioTotal = inventarioProd.Any() ? inventarioProd.Sum(sm => sm.Cantidad) : 0; //cantidad total del producto en todo el inventario

                if (inventario == null)
                {
                    inventario = new Inventario { AreaId = areaId, ProductoId = productoId, Cantidad = 0, CantidadInicial = 0 };
                    inventarios.Add(inventario);
                    dc.Inventario.InsertOnSubmit(inventario);
                }

                //Ponderar el precio al producto
                if (pondera && operacion == (byte)TipoOperacion.Entrada) //Si es área interna no pondero
                {
                    var producto = productos.SingleOrDefault(s => s.ProductoId == productoId);
                    var costoActual = producto.PrecioCosto;
                    producto.PrecioCosto = (inventarioTotal + cantidad) == 0 ? 0 : Math.Abs(((inventarioTotal * costoActual) + (cantidad * precioCosto)) / (inventarioTotal + cantidad));
                    if (costoActual != producto.PrecioCosto && producto.ProductoConformador.Any()) //Cambio su costo y es un componente de otros productos
                        Producto.RecalculaCostoDelPadre(producto);
                }

                inventario.Cantidad += (cantidad * (operacion == (byte)TipoOperacion.Entrada ? 1 : -1));

                //dc.SubmitChanges();
            }

            /// <summary>
            /// Actualiza las Cantidades Procesadas por el Cierre del Turno 
            /// Renglón a Renglón
            /// </summary>
            public static void ActualizarCantidadesRebajadasInventario(CajaDataContext dc, List<Inventario> inventarios, List<global::CajaComun.Datos.Producto> productos, int areaId, int productoId, decimal cantidad, byte operacion = (byte)TipoOperacion.Salida, bool pondera = false, decimal precioCosto = 0m)
            {
                var inventario = inventarios.FirstOrDefault(s => s.AreaId == areaId && s.ProductoId == productoId);

                if (inventario != null)
                {
                    inventario.CantidadRebajada += (cantidad*(operacion == (byte) TipoOperacion.Entrada ? 1 : -1));

                    //dc.SubmitChanges();
                }
            }

            /// <summary>
            /// Actualiza las Cantidades Procesadas por el Cierre del Turno
            /// a partir de los Datos del IPV
            /// </summary>
            /// <param name="dc"></param>
            /// <param name="ipvsOrigen"></param>
            public static void ActualizarCantidadesProcesadasInventario(CajaDataContext dc, List<DatosIPV> ipvsOrigen)
            {
                if (!ipvsOrigen.Any()) return;

                var inventarios = dc.Inventario.ToList();

                var ipvs = ipvsOrigen.GroupBy(s => new { s.AreaId, s.ProductoId }).Select(s => new { s.Key.AreaId, s.Key.ProductoId, Cantidad = s.Sum(r => r.Cantidad) }).ToList();

                var inventarioAModificar = from inventario in inventarios
                                           from ipv in ipvs
                                           where inventario.AreaId == ipv.AreaId && inventario.ProductoId == ipv.ProductoId
                                           select new { inventario, ipv.Cantidad };

                foreach (var inv in inventarioAModificar)
                    inv.inventario.CantidadRebajada += inv.Cantidad - inv.inventario.CantidadInicial;

                dc.SubmitChanges(TipoSubmit.SinBitacora);

                DataHelper.EscribirBitacora(OperacionesDatos.Modificar, "Se actualizaron las Cantidades Procesadas del Inventario en el cierre del turno Id: " + ipvsOrigen.FirstOrDefault().TurnoId, dc);
            }

            /// <summary>
            /// Fija el Inventario Inicial al Cierre del Turno
            /// De todas las áreas o solo las seleccionadas
            /// </summary>
            /// <param name="turnoId"></param>
            /// <param name="areas"></param>
            public static void FijarInventario(CajaDataContext dc, int turnoId, params int[] areas)
            {
                foreach (var inventario in dc.Inventario.Where(s => areas.Length == 0 || areas.Contains(s.AreaId)))
                {
                    //inventario.CantidadInicial = inventario.Cantidad;
					/*CantidadRebajada puede venir negativa si no hubo entradas*/
					inventario.CantidadInicial = inventario.CantidadInicial + inventario.CantidadRebajada;
                    inventario.CantidadRebajada = 0;
                }

                dc.SubmitChanges(TipoSubmit.SinBitacora);

                DataHelper.EscribirBitacora(OperacionesDatos.Modificar, "Se fijó el inventario inicial del turno Id: " + turnoId, dc);
            }

            /// <summary>
            /// Obtiene IPV asociado a los inventarios de las áreas quee stan en un turno o todos si se pasa como turnoId=0
            /// </summary>
            /// <param name="turnoId"></param>
            /// <returns></returns>
            public static List<DatosIPV> ObtenerIPV(int turnoId, int[] areas)
            {
                using (var dc = new CajaDataContext())
                {
                    var invent = dc.Inventario.Where(s => s.CantidadInicial != 0 && /*s.Cantidad != 0 && */
                                                        (turnoId == 0 || areas.Contains(s.AreaId)))  
                        .GroupBy(g => new
                                          {
                                              g.Area,
                                              g.Producto,
                                              //g.Producto.UnidadMedida,
                                              g.CantidadInicial
                                          })
                        .Select(s => new {
                                             s.Key.Area.AreaId,
                                             Area = s.Key.Area.Abreviatura,
                                             Categoria = s.Key.Producto.Categoria.Nombre,
                                             s.Key.Producto.ProductoId,
                                             s.Key.Producto.Codigo,
                                             s.Key.Producto.Nombre,
                                             UM = s.Key.Producto.UnidadMedida.Abreviatura,
                                             //s.Key.Producto.PrecioCosto,
                                             Movimiento = "Inicio",
                                             Orden = 0,
                                             Cantidad = s.Key.CantidadInicial
                                         }).ToList();

                    var inventRebajado = dc.Inventario.Where(s => s.CantidadRebajada != 0 && (turnoId == 0 || areas.Contains(s.AreaId)))
                        .GroupBy(g => new
                        {
                            g.Area,
                            g.Producto,
                            //g.Producto.UnidadMedida,
                            g.CantidadRebajada
                        })
                        .Select(s => new
                        {
                            s.Key.Area.AreaId,
                            Area = s.Key.Area.Abreviatura,
                            Categoria = s.Key.Producto.Categoria.Nombre,
                            s.Key.Producto.ProductoId,
                            s.Key.Producto.Codigo,
                            s.Key.Producto.Nombre,
                            UM = s.Key.Producto.UnidadMedida.Abreviatura,
                            //s.Key.Producto.PrecioCosto,
                            Movimiento = "Procesados",
                            Orden = 1,
                            Cantidad = s.Key.CantidadRebajada
                        }).ToList();

                    //Cojo los movimientos ya procesados que están en MovimientoDetalleReal, 
                    var movprocesados = dc.MovimientoDetalleReal.Where(w => ((turnoId == 0 && !w.TurnoCerrado) || (w.TurnoId == turnoId && areas.Contains(w.AreaId)))
                                        && !w.NoInventariado && !w.Hijos.Any())
                            .GroupBy(g => new
                            {
                                g.TipoMovimiento,
                                g.Operacion,
                                g.Agrupado,
                                g.AreaId,
                                g.Area,
                                g.Categoria,
                                g.ProductoId,
                                g.Producto,
                                g.Nombre,
                                g.UM,
                                //g.Costo
                            })
                                .Select(s => new
                                {
                                    s.Key.AreaId,
                                    s.Key.Area,
                                    s.Key.Categoria,
                                    s.Key.ProductoId,
                                    Codigo = s.Key.Producto,
                                    s.Key.Nombre,
                                    s.Key.UM,
                                    //PrecioCosto = s.Key.Costo,
                                    Movimiento = s.Key.Operacion == "Entrada" && s.Key.Agrupado
                                                    ? "Entradas"
                                                        : s.Key.Operacion == "Salida" && s.Key.Agrupado
                                                            ? "Salidas"
                                                            : s.Key.TipoMovimiento,
                                    Orden = s.Key.Operacion == "Entrada" ? 2 : 3,
                                    Cantidad = s.Key.Operacion == "Entrada" ? s.Sum(sm => sm.Cantidad) : s.Sum(sm => sm.Cantidad) * -1
                                }).ToList();

                    //Cojo los movimientos de todos los productos, los movimientos planos
                    var movi = dc.MovimientoDetalle.Where(w => ((turnoId == 0 && !w.Movimiento.Turno.Cerrado) || (w.Movimiento.TurnoId == turnoId && areas.Contains(w.AreaId)))
                        /*&& w.Movimiento.EstadoRegistro != (byte)EstadoNomenclador.Pendiente
                        && w.Movimiento.EstadoRegistro != (byte)EstadoNomenclador.Borrado*/
                        && w.Movimiento.EstadoRegistro == (byte)CajaComun.EstadoRegistro.Modificado && !w.Producto.NoInventariado)
                            .ObtenerComponentes(dc)
                            .GroupBy(g => new
                                         {
                                             g.Movimiento.TipoMovimiento,
                                             g.Area,
                                             g.Producto
                                         })
                                .Select(s => new
                                        {
                                            s.Key.Area.AreaId,
                                            Area = s.Key.Area.Abreviatura,
                                            Categoria = s.Key.Producto.Categoria.Nombre,
                                            s.Key.Producto.ProductoId,
                                            s.Key.Producto.Codigo,
                                            s.Key.Producto.Nombre,
                                            UM = s.Key.Producto.UnidadMedida.Abreviatura,
                                            //s.Key.Producto.PrecioCosto,
                                            Movimiento = s.Key.TipoMovimiento.TipoOperacion == (byte)TipoOperacion.Entrada && s.Key.TipoMovimiento.Agrupado
                                                            ? "Entradas"
                                                                : s.Key.TipoMovimiento.TipoOperacion == (byte)TipoOperacion.Salida && s.Key.TipoMovimiento.Agrupado
                                                                    ? "Salidas"
                                                                    : s.Key.TipoMovimiento.Abreviatura,
                                            Orden = s.Key.TipoMovimiento.TipoOperacion == (byte)TipoOperacion.Entrada ? 2 : 3,
                                            Cantidad = s.Key.TipoMovimiento.TipoOperacion == (byte)TipoOperacion.Entrada ? s.Sum(sm => sm.CantidadProducto) : s.Sum(sm => sm.CantidadProducto) * -1
                                        }).ToList();                    

                    //cojo los movimientos internos al área q recibe pues es una entrada
                    //Si es un mov de doble anota se toman las salidas hacia areas internas, el area que recibe está en la cabeza del mov
                    //el área que envia esta en la cabeza y en el detalle del movimiento
                    //excluyo los movimientos de Gastos que no hacen doble anotación
                    var moviEntrada = dc.MovimientoDetalle.Where(w => /*w.Movimiento.EstadoRegistro != (byte)EstadoNomenclador.Pendiente
                                                                    && w.Movimiento.EstadoRegistro != (byte)EstadoNomenclador.Borrado*/
                                                                    w.Movimiento.EstadoRegistro == (byte)CajaComun.EstadoRegistro.Modificado
                                                                    && !w.ProductoDestino.NoInventariado
                                                                    && w.Movimiento.TipoMovimiento.TipoOperacion == (byte)TipoOperacion.Salida
                                                                    && w.Movimiento.TipoMovimiento.Nomenclador == (byte)TipoNomenclador.Area
                                                                    && w.Movimiento.AreaRecibe != null && w.Movimiento.AreaRecibe.EsInterna
                                                                    && w.Movimiento.TipoMovimiento.GrupoEstadoResultado != (byte)GrupoEstadoResultado.Gastos
                                                                    && ((turnoId == 0 && !w.Movimiento.Turno.Cerrado) || (w.Movimiento.TurnoId == turnoId && areas.Contains(w.Movimiento.RecibeId))))
                            .ObtenerComponentesDestino(dc)
                            .GroupBy(g => new
                                         {
                                             g.Movimiento.AreaRecibe,
                                             g.ProductoDestino
                                         })
                            .Select(s => new 
                                        {
                                            s.Key.AreaRecibe.AreaId,
                                            Area = s.Key.AreaRecibe.Abreviatura,
                                            Categoria = s.Key.ProductoDestino.Categoria.Nombre,
                                            s.Key.ProductoDestino.ProductoId,
                                            s.Key.ProductoDestino.Codigo,
                                            s.Key.ProductoDestino.Nombre,
                                            UM = s.Key.ProductoDestino.UnidadMedida.Abreviatura,
                                            //s.Key.ProductoDestino.PrecioCosto,
                                            Movimiento = "Entradas",
                                            Orden = 2,
                                            Cantidad = s.Sum(sm => sm.CantidadProducto)
                                        }).ToList();

                    //invent.AddRange(moviEntrada);
                    //Lo agrupo para que ya salga el IPV. 
                    //UNION hace el UNION en SQL (Registros unicos)
                    //CONCAT hace el UNION ALL en SQL (Todos)
                    var invUnido = invent.Concat(inventRebajado).Concat(movprocesados).Concat(movi).Concat(moviEntrada)
                        .GroupBy(g => new
                                          {
                                              g.Area,
                                              g.AreaId,
                                              g.Categoria,
                                              g.ProductoId,
                                              g.Codigo,
                                              g.Nombre,
                                              g.UM,
                                              //g.PrecioCosto,
                                              g.Movimiento,
                                              g.Orden
                                          })
                        .Select(s => new
                                         {
                                             IpvId = 0,
                                             TurnoId = turnoId,
                                             s.Key.AreaId,
                                             s.Key.Area,
                                             s.Key.Categoria,
                                             s.Key.ProductoId,
                                             s.Key.Codigo,
                                             s.Key.Nombre,
                                             s.Key.UM,
                                             //s.Key.PrecioCosto,
                                             s.Key.Movimiento,
                                             s.Key.Orden,
                                             Cantidad = s.Sum(sm => sm.Cantidad)
                                         });
                    var invFinal = (from i in invUnido
                                    from p in dc.Producto
                                    where i.ProductoId == p.ProductoId
                                    select new 
                                    {
                                        IpvId = 0,
                                        TurnoId = turnoId,
                                        i.AreaId,
                                        i.Area,
                                        i.Categoria,
                                        i.ProductoId,
                                        i.Codigo,
                                        i.Nombre,
                                        i.UM,
                                        p.PrecioCosto,
                                        i.Movimiento,
                                        i.Orden,
                                        i.Cantidad
                                    }).Transform<DatosIPV>().OrderBy(o => o.Area).ToList();

                    return invFinal;
                }
            }

            /// <summary>
            /// A partir del IPV actualizo las cantidades finales del inventario
            /// NO SE ESTÁ USANDO PERO ES UNA ALTERNATIVA RÁPIDA, 
            /// LO QUE FALTARÍA LA PONDERACIÓN DEL COSTO DE LOS PRODUCTOS
            /// </summary>
            /// <param name="ipvsOrigen"></param>
            public static void ActualizarInventario(List<DatosIPV> ipvsOrigen )
            {
                if (!ipvsOrigen.Any()) return;

                using (var dc = new CajaDataContext())
                {
                    var inventarios = dc.Inventario.ToList();

                    var ipvs = ipvsOrigen.GroupBy(s => new { s.AreaId, s.ProductoId }).Select(s => new { s.Key.AreaId, s.Key.ProductoId, Cantidad = s.Sum(r => r.Cantidad) }).ToList();

                    var inventarioAInsertar = ipvs.Where(ipv => !inventarios.Exists(i => i.AreaId == ipv.AreaId && i.ProductoId == ipv.ProductoId))
                                                .Select(s => new Inventario { AreaId = s.AreaId, ProductoId = s.ProductoId, Cantidad = s.Cantidad, CantidadRebajada = s.Cantidad });
                    
                    dc.Inventario.InsertAllOnSubmit(inventarioAInsertar);

                    var inventarioAModificar = from inventario in inventarios
                                               from ipv in ipvs
                                               where inventario.AreaId == ipv.AreaId && inventario.ProductoId == ipv.ProductoId
                                               select new { inventario, ipv.Cantidad };

                    foreach (var inv in inventarioAModificar)
                    {
                        inv.inventario.Cantidad = inv.Cantidad;
                        inv.inventario.CantidadRebajada += inv.Cantidad;
                    }

                    dc.SubmitChanges(TipoSubmit.SinBitacora);
                    DataHelper.EscribirBitacora(OperacionesDatos.Otros, "Producto del Cierre de Turno se Insertaron Productos e el Inventario que no existían y se actualizaron las Cantidades de los existentes. TurnoId: " + ipvsOrigen.FirstOrDefault().TurnoId);
                }
            }

            #region Lima
            public static decimal CantidadProductoInventario(int areaId, int prodId)
            {
                decimal cantidadExistencia = 0;
                var hayProducto =
                    new CajaDataContext().Inventario.SingleOrDefault(s => s.AreaId == areaId && s.ProductoId == prodId);
                //si hay en inventario
                if (hayProducto != null)
                    //sino es conformado verifico q la cantidad sea menor
                    cantidadExistencia = hayProducto.Cantidad;
                else
                {
                    //si es conformado verifico q la cantidad en inventario de sus componentes sea la necesaria
                    //si es conformado para el área q estoy moviendo
                    var conformado = hayProducto.Producto.ProductoArea.SingleOrDefault(s => s.ProductoId == prodId && s.AreaId == areaId);
                    if (conformado != null)
                    {
                        cantidadExistencia = conformado.Cantidad;
                    }
                }
                return cantidadExistencia;
            }

            #endregion

        }
    }
