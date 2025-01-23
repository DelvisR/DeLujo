using System.Collections.Generic;
using System.Linq;

namespace CajaComun.Datos
{

    public static class DatosUtiles
    {
        public static decimal ObtenerCosto(this global::CajaComun.Datos.Producto producto, int areaId)
        {
            using (var dc = new CajaDataContext())
            {
                if (producto.Componentes.Any(s => s.EstadoRegistro == (byte)EstadoRegistro.Activo) && dc.ProductoArea.Any(s => s.ProductoId == producto.ProductoId && s.AreaId == areaId))
                    return producto.Componentes.Sum(componente => ObtenerCosto(componente.ProductoPrimario, areaId) * componente.Cantidad);

                return producto.EstadoRegistro == (byte)EstadoRegistro.Activo ? producto.PrecioCosto : 0;
            }
        }

        public static decimal ObtenerCantidad(this global::CajaComun.Datos.Producto producto, Area area)
        {
            using (var dc = new CajaDataContext())
            {
                return (from componente in producto.Componentes.Where(s => s.ProductoPrimario.EstadoRegistro == (byte)EstadoRegistro.Activo && !s.ProductoPrimario.NoInventariado).ObtenerComponentes(dc, area)
                        let inventario = componente.Key.Inventario.FirstOrDefault(s => s.AreaId == area.AreaId)
                        select inventario != null && componente.Value > 0 ? inventario.Cantidad / componente.Value : 0)
                    .DefaultIfEmpty(0).Min();
            }
        }

        //public static IEnumerable<KeyValuePair<Area, ProductoConformador>> ObtenerComponentes(this IEnumerable<ProductoConformador> componentes, CajaDataContext dc, Area area)
        //{
        //    var componentesResultante = new List<KeyValuePair<Area, ProductoConformador>>();

        //    foreach (var componente in componentes)
        //    {
        //        var productoArea = dc.ProductoArea.FirstOrDefault(s => s.ProductoId == componente.ComponenteId);

        //        if (productoArea == null) //no se descompone más
        //            componentesResultante.Add(new KeyValuePair<Area, ProductoConformador>(area, componente));
        //        else
        //            componentesResultante.AddRange(componente.ProductoPrimario.Componentes.ObtenerComponentes(dc, productoArea.Area));
        //    }

        //    return componentesResultante;
        //}

        //Devuelve una lista con un par de valores Area y ProductoConformador
        public static IEnumerable<KeyValuePair<global::CajaComun.Datos.Producto, decimal>> ObtenerComponentes(this IEnumerable<ProductoConformador> componentes, CajaDataContext dc, Area area, decimal cantidad = 1)
        {
            var componentesResultante = new List<KeyValuePair<global::CajaComun.Datos.Producto, decimal>>();

            foreach (var componente in componentes)
            {
                if (componente.ProductoPrimario.Componentes.Any(s => s.ProductoPrimario.EstadoRegistro == (byte)EstadoRegistro.Activo) && dc.ProductoArea.Any(s => s.ProductoId == componente.ComponenteId && s.AreaId == area.AreaId)) //se descompone más
                    componentesResultante.AddRange(componente.ProductoPrimario.Componentes.Where(s => s.ProductoPrimario.EstadoRegistro == (byte)EstadoRegistro.Activo && !s.ProductoPrimario.NoInventariado).ObtenerComponentes(dc, area, componente.Cantidad));
                else
                {
                    //componente.Cantidad *= cantidad;
                    componentesResultante.Add(new KeyValuePair<global::CajaComun.Datos.Producto, decimal>(componente.ProductoPrimario, componente.Cantidad * cantidad));
                }
            }

            return componentesResultante;
        }
        //        public static List<Pedidos> ObtenerComponentes(this List<Pedidos> pedido, CajaDataContext dc)
        //        {

        //            var pedidoProductos=from t in pedido
        //                                join t0 in dc.Producto on t.ProductoId equals t0.ProductoId
        //                                select new {
        //                                             t.PedidoId,
        //                                             t.CajaId,
        //                                             t.AreaId,
        //                                              ProductoId = (System.Int32?)t.ProductoId,
        //                                             CantidadProducto=t.Cantidad,
        //                                             t.PrecioVenta,
        //                                             t.PrecioCosto,
        //                                             t.Porciento,
        //                                             Cantidad=t.Cantidad*t.Porciento/100

        //}
        //            var movimientoDetalleNew = new List<MovimientoDetalle>();

        //            foreach (var md in Pedido)
        //            {
        //                if (md.Producto.Componentes.Any(s => s.ProductoPrimario.EstadoRegistro == (byte)EstadoRegistro.Activo) && dc.ProductoArea.Any(s => s.ProductoId == md.ProductoId && s.AreaId == md.AreaId)) //Es Compuesto para esa área y se desglosa
        //                {
        //                    movimientoDetalleNew.AddRange(md.Producto.Componentes.Where(s => s.ProductoPrimario.EstadoRegistro == (byte)EstadoRegistro.Activo && !s.ProductoPrimario.NoInventariado).ObtenerComponentes(dc, md.Area).Select(componente => new MovimientoDetalle
        //                    {
        //                        MovimientoDetalleId = md.MovimientoDetalleId,
        //                        Movimiento = md.Movimiento,
        //                        Area = md.Area,
        //                        Producto = componente.Key, //Key=ProductoPrimario
        //                        PrecioCosto = componente.Key.PrecioCosto,
        //                        PrecioCostoAnterior = componente.Key.PrecioCosto,
        //                        Precio = 0,
        //                        CantidadInventario = 0,
        //                        CantidadEmpaque = 0,
        //                        CantidadProducto = componente.Value * md.CantidadProducto //Value = Cantidad 
        //                    }));
        //                }
        //                else
        //                    movimientoDetalleNew.Add(md);
        //            }

        //            return movimientoDetalleNew;
        //        }

        public static IEnumerable<MovimientoDetalle> ObtenerComponentes(this IEnumerable<MovimientoDetalle> movimientoDetalles, CajaDataContext dc)
        {
            var movimientoDetalleNew = new List<MovimientoDetalle>();

            foreach (var md in movimientoDetalles)
            {
                if (md.Producto.Componentes.Any(s => s.ProductoPrimario.EstadoRegistro == (byte)EstadoRegistro.Activo) && dc.ProductoArea.Any(s => s.ProductoId == md.ProductoId && s.AreaId == md.AreaId)) //Es Compuesto para esa área y se desglosa
                {
                    movimientoDetalleNew.AddRange(md.Producto.Componentes.Where(s => s.ProductoPrimario.EstadoRegistro == (byte)EstadoRegistro.Activo && !s.ProductoPrimario.NoInventariado).ObtenerComponentes(dc, md.Area).Select(componente => new MovimientoDetalle
                    {
                        MovimientoDetalleId = md.MovimientoDetalleId,
                        Movimiento = md.Movimiento,
                        Area = md.Area,
                        Producto = componente.Key, //Key=ProductoPrimario
                        PrecioCosto = componente.Key.PrecioCosto,
                        PrecioCostoAnterior = componente.Key.PrecioCosto,
                        Precio = 0,
                        CantidadInventario = 0,
                        CantidadEmpaque = 0,
                        CantidadProducto = componente.Value * md.CantidadProducto //Value = Cantidad 
                    }));
                }
                else
                    movimientoDetalleNew.Add(md);
            }

            return movimientoDetalleNew;
        }

        public static IEnumerable<MovimientoDetalle> ObtenerComponentesDestino(this IEnumerable<MovimientoDetalle> movimientoDetalles, CajaDataContext dc)
        {
            var movimientoDetalleNew = new List<MovimientoDetalle>();

            foreach (var md in movimientoDetalles)
            {
                if (md.ProductoDestino.Componentes.Any(s => s.ProductoPrimario.EstadoRegistro == (byte)EstadoRegistro.Activo) && dc.ProductoArea.Any(s => s.ProductoId == md.ProductoDestinoId && s.AreaId == md.Movimiento.RecibeId)) //Es NO Inventariado y se desglosa
                {
                    movimientoDetalleNew.AddRange(md.ProductoDestino.Componentes.Where(s => s.ProductoPrimario.EstadoRegistro == (byte)EstadoRegistro.Activo && !s.ProductoPrimario.NoInventariado).ObtenerComponentes(dc, md.Movimiento.AreaRecibe).Select(componente => new MovimientoDetalle
                    {
                        MovimientoDetalleId = md.MovimientoDetalleId,
                        Movimiento = md.Movimiento,
                        Area = md.Movimiento.AreaRecibe,
                        ProductoDestino = componente.Key, //Key=ProductoPrimario
                        PrecioCosto = componente.Key.PrecioCosto,
                        PrecioCostoAnterior = componente.Key.PrecioCosto,
                        Precio = 0,
                        CantidadInventario = 0,
                        CantidadEmpaque = 0,
                        CantidadProducto = componente.Value * (md.Movimiento.TipoMovimientoId == -1 ? md.CantidadProductoDestino : md.CantidadProducto) //Value = Cantidad 
                    }));
                }
                else
                {
                    if (md.Movimiento.TipoMovimientoId == -1)
                        md.CantidadProducto = md.CantidadProductoDestino;

                    movimientoDetalleNew.Add(md);
                }
            }

            return movimientoDetalleNew;
        }

        //public static IEnumerable<MovimientoDetalle> ObtenerComponentes(this IEnumerable<MovimientoDetalle> movimientoDetalles, CajaDataContext dc, bool dobleAnotacion = false)
        //{
        //    var movimientoDetalleNew = new List<MovimientoDetalle>();

        //    foreach (var md in movimientoDetalles)
        //    {
        //        if (md.Producto.Componentes.Any() && dc.ProductoArea.Any(s => s.ProductoId == md.ProductoId && s.AreaId == (dobleAnotacion ? md.Movimiento.RecibeId : md.AreaId))) //Es NO Inventariado y se desglosa
        //        {
        //            movimientoDetalleNew.AddRange(md.Producto.Componentes.ObtenerComponentes(dc, dobleAnotacion ? md.Movimiento.AreaRecibe : md.Area).Select(componente => new MovimientoDetalle
        //            {
        //                MovimientoDetalleId = md.MovimientoDetalleId,
        //                Movimiento = md.Movimiento,
        //                Area = componente.Key, //Key = Area
        //                Producto = componente.Value.ProductoPrimario,
        //                PrecioCosto = componente.Value.ProductoPrimario.PrecioCosto,
        //                PrecioCostoAnterior = componente.Value.ProductoPrimario.PrecioCosto,
        //                Precio = 0, // md.Precio,
        //                CantidadInventario = 0, //md.CantidadInventario,
        //                CantidadEmpaque = 0, //md.CantidadEmpaque,
        //                CantidadProducto = componente.Value.Cantidad * md.CantidadProducto
        //            }));
        //        }
        //        else
        //            movimientoDetalleNew.Add(md);
        //    }

        //    return movimientoDetalleNew;
        //}

        //public static IEnumerable<MovimientoDetalle> ObtenerComponentes(this IQueryable<MovimientoDetalle> movimientoDetalles, CajaDataContext dc, bool dobleAnotacion = false)
        //{
        //    var movimientoDetalleNew = new List<MovimientoDetalle>();

        //    foreach (var md in movimientoDetalles)
        //    {
        //        if (dc.ProductoArea.Any(s => s.ProductoId == md.ProductoId && s.AreaId == (dobleAnotacion ? md.Movimiento.RecibeId : md.AreaId))) //Es NO Inventariado y se desglosa
        //        {
        //            movimientoDetalleNew.AddRange(md.Producto.Componentes.Select(componente => new MovimientoDetalle
        //            {
        //                MovimientoDetalleId = md.MovimientoDetalleId,
        //                Movimiento = md.Movimiento,
        //                Area = md.Area,
        //                Producto = componente.ProductoPrimario,
        //                PrecioCosto = componente.ProductoPrimario.PrecioCosto,
        //                PrecioCostoAnterior = componente.ProductoPrimario.PrecioCosto,
        //                Precio = 0, // md.Precio,
        //                CantidadInventario = 0, //md.CantidadInventario,
        //                CantidadEmpaque = 0, //md.CantidadEmpaque,
        //                CantidadProducto = componente.Cantidad * md.CantidadProducto
        //            }));
        //        }
        //        else
        //            movimientoDetalleNew.Add(md);
        //    }

        //    return movimientoDetalleNew.AsQueryable();
        //}
    }
}
