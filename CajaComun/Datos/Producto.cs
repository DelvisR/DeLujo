using System;
using System.Collections.Generic;
using System.Linq;

namespace CajaComun.Datos
{
    public partial class Producto
    {
        public bool EsConformado
        {
            get { return (Componentes != null && Componentes.Any()); }
        }

        public static void RecalculaCostoDelPadre(Producto producto)
        {
            foreach (var productoConformado in producto.ProductoConformador)
            {
                var costoAnterior = productoConformado.ProductoPadre.PrecioCosto;
                productoConformado.ProductoPadre.PrecioCosto = productoConformado.ProductoPadre.Componentes.Sum(componente => componente.ProductoPrimario.EstadoRegistro == (byte)CajaComun.EstadoRegistro.Activo ? componente.ProductoPrimario.PrecioCosto * componente.Cantidad : 0);
                if (costoAnterior != productoConformado.ProductoPadre.PrecioCosto && productoConformado.ProductoPadre.ProductoConformador.Any()) //Cambio su costo y es un componente de otros productos
                    RecalculaCostoDelPadre(productoConformado.ProductoPadre); // llamo al mismo método recursivo
            }
        }

        public static decimal CantidadDisponible(int productoId, int areaId, int? excluirMovimientoId = null)
        {
            using (var dc = new CajaDataContext())
            {
                var producto = dc.Producto.FirstOrDefault(s => s.ProductoId == productoId);
                if (producto != null
                    && producto.Componentes.Any(s => s.ProductoPrimario.EstadoRegistro == (byte)CajaComun.EstadoRegistro.Activo)
                    && dc.ProductoArea.Any(s => s.ProductoId == productoId && s.AreaId == areaId))
                {
                    var componentes = producto.Componentes
                        .Where(s => s.ProductoPrimario.EstadoRegistro == (byte)CajaComun.EstadoRegistro.Activo && !s.ProductoPrimario.NoInventariado)
                        .ObtenerComponentes(dc, dc.Area.First(s => s.AreaId == areaId))
                        .GroupBy(s => s.Key.ProductoId)
                        .Select(s => new { ProductoId = s.Key, Cantidad = s.Sum(componente => componente.Value) })
                        .ToList();

                    return componentes
                        .Select(componente =>
                        {
                            var inventario = dc.Inventario.FirstOrDefault(s => s.ProductoId == componente.ProductoId && s.AreaId == areaId);
                            var cantidadDisponible = (inventario?.Cantidad ?? 0)
                                + CantidadEnValesPendientes(dc, componente.ProductoId, areaId, excluirMovimientoId);

                            return componente.Cantidad > 0 ? cantidadDisponible / componente.Cantidad : 0;
                        })
                        .DefaultIfEmpty(0)
                        .Min();
                }

                var inv = dc.Inventario.FirstOrDefault(s => s.ProductoId == productoId && s.AreaId == areaId);
                var cantInv = inv?.Cantidad ?? 0;

                var enValesPendientes = CantidadEnValesPendientes(dc, productoId, areaId, excluirMovimientoId);

                return cantInv + enValesPendientes;
            }
        }

        public static decimal CantidadEnValesPendientes(CajaDataContext dc, int productoId, int areaId, int? excluirMovimientoId = null)
        {
            var movimientosPendientes = dc.MovimientoDetalle
                .Where(s => (excluirMovimientoId == null || s.MovimientoId != excluirMovimientoId)
                            && (s.Movimiento.EstadoRegistro == (byte)CajaComun.EstadoRegistro.Pendiente
                                || s.Movimiento.EstadoRegistro == (byte)CajaComun.EstadoRegistro.Modificado)
                            && !s.Producto.NoInventariado)
                .ToList()
                .ObtenerComponentes(dc)
                .Where(s => s.ProductoId == productoId && s.AreaId == areaId);

            var cantEnMovimientosPendientes = movimientosPendientes.Sum(s =>
                s.CantidadProducto * (s.Movimiento.TipoMovimiento.TipoOperacion == (byte)TipoOperacion.Entrada ? 1 : -1));

            //cojo los movimientos internos al área q recibe pues es una entrada
            //Si es un mov de doble anota se toman las salidas hacia areas internas, el area que recibe está en la cabeza del mov
            //el área que envia esta en la cabeza y en el detalle del movimiento
            //excluyo los movimientos de Gastos que no hacen doble anotación
            var movimientosPendienteEntradas = dc.MovimientoDetalle
                .Where(s => (excluirMovimientoId == null || s.MovimientoId != excluirMovimientoId)
                            && (s.Movimiento.EstadoRegistro == (byte)CajaComun.EstadoRegistro.Pendiente
                                || s.Movimiento.EstadoRegistro == (byte)CajaComun.EstadoRegistro.Modificado)
                            && !s.ProductoDestino.NoInventariado
                            && s.Movimiento.TipoMovimiento.TipoOperacion == (byte)TipoOperacion.Salida
                            && s.Movimiento.TipoMovimiento.Nomenclador == (byte)TipoNomenclador.Area
                            && s.Movimiento.AreaRecibe != null && s.Movimiento.AreaRecibe.EsInterna
                            && s.Movimiento.TipoMovimiento.GrupoEstadoResultado != (byte)GrupoEstadoResultado.Gastos
                            && s.Movimiento.RecibeId == areaId)
                .ToList();

            var cantEnMovimientosPendienteEntradas = movimientosPendienteEntradas.Sum(s =>
            {
                var cantidad = s.Movimiento.TipoMovimientoId == -1 ? s.CantidadProductoDestino : s.CantidadProducto;
                var componentes = s.ProductoDestino.Componentes
                    .Where(componente => componente.ProductoPrimario.EstadoRegistro == (byte)CajaComun.EstadoRegistro.Activo
                                         && !componente.ProductoPrimario.NoInventariado);

                if (componentes.Any() && dc.ProductoArea.Any(area => area.ProductoId == s.ProductoDestinoId && area.AreaId == areaId))
                    return componentes.ObtenerComponentes(dc, s.Movimiento.AreaRecibe, cantidad)
                        .Where(componente => componente.Key.ProductoId == productoId)
                        .Sum(componente => componente.Value);

                return s.ProductoDestinoId == productoId ? cantidad : 0;
            });

            //var movimientosFijoPendientes = dc.MovimientoDetalleFijo
            //    .Where(s => (excluirMovimientoId == null || s.MovimientoFijoId != excluirMovimientoId)
            //                && (s.MovimientoFijo.EstadoRegistro == (byte) CajaComun.EstadoRegistro.Pendiente
            //                    || s.MovimientoFijo.EstadoRegistro == (byte) CajaComun.EstadoRegistro.Modificado)
            //                && !s.Producto.NoInventariado && s.ProductoId == productoId && s.AreaId == areaId);

            //var cantEnMovimientosFijoPendientes = movimientosFijoPendientes.Any()
            //    ? movimientosFijoPendientes.Sum(s => s.CantidadProducto * (s.MovimientoFijo.TipoMovimiento.TipoOperacion == (byte) TipoOperacion.Entrada ? 1 : -1))
            //    : 0;

            return cantEnMovimientosPendientes + cantEnMovimientosPendienteEntradas /*+ cantEnMovimientosFijoPendientes*/;
        }

        public static List<ProductosParaVenta> CargarProductosParaLaVenta(int? cajaId = null)
        {
            var dc = new CajaDataContext();
            //using (var dc = new CajaDataContext())
            //{

            var cajaActual = cajaId == null
                ? AppHelper.ObtenerCajaActual()
                : dc.Caja.FirstOrDefault(s => s.CajaId == (int)cajaId);

            var inventariados = dc.Inventario.Where(s => (s.AreaId == cajaActual.AreaId || (cajaActual.InventarioDeAreasComunes && s.Area.Comun))
                                                    && s.Producto.ParaLaVenta && s.Producto.EstadoRegistro == (byte)CajaComun.EstadoRegistro.Activo
                                                    && (cajaActual.SobreGiraInventario || s.Cantidad > 0)).OrderByDescending(s => s.Cantidad)
                                     .Select(s => new ProductosParaVenta { Area = s.Area, AreaSolicitud = s.Area, Producto = s.Producto, Costo = s.Producto.PrecioCosto, Cantidad = s.Cantidad }).ToList();
            ///////////////// OJO /////////////////
            //var inventariados = dc.Producto.Where(s => s.ParaLaVenta)//                         .Select(s => new ProductosParaVenta { Area = Globales.NoCaja.Area, Producto = s, Costo = s.PrecioCosto}).ToList();
            ///////////////////// OJO /////////////////

            var compuestos = dc.ProductoArea.Where(s => (s.AreaId == cajaActual.AreaId || (cajaActual.InventarioDeAreasComunes && s.Area.Comun))
                                                        && (!s.ProductoAreaCaja.Any() || s.ProductoAreaCaja.Any(c => c.CajaId == cajaActual.CajaId))
                                                        && s.Producto.ParaLaVenta && s.Producto.EstadoRegistro == (byte)CajaComun.EstadoRegistro.Activo).ToList()
                                                 .Where(s => (cajaActual.SobreGiraInventario || s.Cantidad > 0)
                                                                  && !inventariados.Exists(i => i.Producto.ProductoId == s.ProductoId && i.Area.AreaId == s.AreaId))
                                              .Select(s => new ProductosParaVenta { Area = s.Area, AreaSolicitud = s.AreaSolicitud, Producto = s.Producto, Costo = s.Costo, Cantidad = s.Cantidad }).ToList();

            var noInventariados = dc.Producto.Where(s => s.ParaLaVenta && s.EstadoRegistro == (byte)CajaComun.EstadoRegistro.Activo
                                                            && s.NoInventariado && !s.ProductoArea.Any())
                         .Select(s => new ProductosParaVenta { Area = cajaActual.Area, AreaSolicitud = cajaActual.Area, Producto = s, Costo = s.PrecioCosto, Cantidad = 99999999 }).ToList();

            return inventariados.Union(compuestos).Union(noInventariados).ToList();
            //}
        }

        public static IQueryable CargarProductosParaMovimiento(Area area, bool sobreGiraInventario, int[] productosEnVale)
        {
            using (var dc = new CajaDataContext())
            {
                var inventariados = dc.Inventario.Where(s => (s.AreaId == area.AreaId || s.Area.Comun)
                                                    && s.Producto.EstadoRegistro == (byte)CajaComun.EstadoRegistro.Activo
                                                    && (sobreGiraInventario || s.Cantidad > 0)).OrderByDescending(s => s.Cantidad)
                                     .ToList()
                                     .Select(s => new
                                     {
                                         s.AreaId,
                                         s.Area,
                                         AreaSolicitudId = s.AreaId,
                                         s.ProductoId,
                                         s.Producto.Codigo,
                                         s.Producto.Nombre,
                                         s.Producto.UnidadMedida,
                                         s.Producto.PrecioCosto,
                                         //s.Producto.PrecioVenta
                                         PrecioVenta = s.Producto.Topado ? s.Producto.PrecioVenta : s.Producto.PrecioVenta + Convert.ToDecimal(s.Producto.PrecioVenta * s.Area.PorcientoPagar / 100).Redondear((int)TipoRedondeo.Superior)
                                     }).ToList();


                var compuestos = dc.ProductoArea.Where(s => (s.AreaId == area.AreaId || s.Area.Comun)
                                                            && s.Producto.EstadoRegistro == (byte)CajaComun.EstadoRegistro.Activo).ToList()
                                                     .Where(s => (sobreGiraInventario || s.Cantidad > 0)
                                                                      && !inventariados.Exists(i => i.ProductoId == s.ProductoId && i.AreaId == s.AreaId))
                                                     .ToList()
                                                     .Select(s => new
                                                     {
                                                         s.AreaId,
                                                         s.Area,
                                                         s.AreaSolicitudId,
                                                         s.ProductoId,
                                                         s.Producto.Codigo,
                                                         s.Producto.Nombre,
                                                         s.Producto.UnidadMedida,
                                                         s.Producto.PrecioCosto,
                                                         //s.Producto.PrecioVenta
                                                         PrecioVenta = s.Producto.Topado ? s.Producto.PrecioVenta : s.Producto.PrecioVenta + Convert.ToDecimal(s.Producto.PrecioVenta * s.Area.PorcientoPagar / 100).Redondear((int)TipoRedondeo.Superior)
                                                     }).ToList();

                var noInventariados = dc.Producto.Where(s => s.EstadoRegistro == (byte)CajaComun.EstadoRegistro.Activo
                                                                && s.NoInventariado && !s.ProductoArea.Any())
                    .ToList()
                    .Select(s => new
                    {
                        area.AreaId,
                        Area = area,
                        AreaSolicitudId = area.AreaId,
                        s.ProductoId,
                        s.Codigo,
                        s.Nombre,
                        s.UnidadMedida,
                        s.PrecioCosto,
                        //s.PrecioVenta
                        PrecioVenta = s.Topado ? s.PrecioVenta : s.PrecioVenta + Convert.ToDecimal(s.PrecioVenta * area.PorcientoPagar / 100).Redondear((int)TipoRedondeo.Superior)
                    }).ToList();

                return inventariados.Union(compuestos).Union(noInventariados)
                    .Where(p => !productosEnVale.Contains(p.ProductoId))
                    .OrderBy(p => p.Codigo)
                    .AsQueryable();
            }
        }

        /// <summary>
        /// Devuelve si el padre de un producto esta usado en algun movimiento de un turno abierto
        /// </summary>
        /// <param name="dc"></param>
        /// <param name="componenteId"></param>
        /// <returns></returns>
        public static bool EstaUsadoMiPadreEnturnoAbierto(CajaDataContext dc, int componenteId)
        {
            foreach (var productoConformador in dc.ProductoConformador.Where(p => p.ComponenteId == componenteId))
            {
                return productoConformador.ProductoPadre.MovimientoDetalle.Any(s => !s.Movimiento.Turno.Cerrado) //verifico el producto
                       || (productoConformador.ProductoPadre.ProductoConformador.Any() //verifico sus padres
                            && EstaUsadoMiPadreEnturnoAbierto(dc, productoConformador.ProductoId));
            }
            return false;
        }

        public static IQueryable CargarProductosParaCodigoBarra(params string[] productosFiltro)
        {
            var dc = new CajaDataContext();

            var inventariados = dc.Inventario
                .Where(s => s.Producto.ParaLaVenta && s.Producto.EstadoRegistro == (byte)CajaComun.EstadoRegistro.Activo)
                .ToList()
                .Where(s => !productosFiltro.Any() || productosFiltro.Contains($"{s.AreaId}_{s.ProductoId}"))
                .Select(s => new
                {
                    s.Area,
                    s.Producto,
                    s.Cantidad,
                    Precio = s.Producto.Topado ? s.Producto.PrecioVenta : s.Producto.PrecioVenta + Convert.ToDecimal(s.Producto.PrecioVenta * s.Area.PorcientoPagar / 100).Redondear((int)TipoRedondeo.Superior),
                    Inventariado = true
                }).ToList();

            var compuestosEIntangibles = dc.ProductoArea
                .Where(s => s.Producto.ParaLaVenta && s.Producto.EstadoRegistro == (byte)CajaComun.EstadoRegistro.Activo)
                .ToList()
                .Where(s => !productosFiltro.Any() || productosFiltro.Contains($"{s.AreaId}_{s.ProductoId}"))
                .Select(s => new
                {
                    s.Area,
                    s.Producto,
                    Cantidad = (decimal)0,
                    Precio = s.Producto.Topado ? s.Producto.PrecioVenta : s.Producto.PrecioVenta + Convert.ToDecimal(s.Producto.PrecioVenta * s.Area.PorcientoPagar / 100).Redondear((int)TipoRedondeo.Superior),
                    Inventariado = false
                }).ToList();

            return inventariados.Union(compuestosEIntangibles).Distinct().AsQueryable();
        }
    }
}
