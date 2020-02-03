namespace CajaComun.Datos
{
    public partial class PedidoDeMateriasPrimas
    {
       //public static IEnumerable<PedidoDeMateriasPrimas> ObtenerComponentes(IEnumerable<PedidoDeMateriasPrimas>  pedido, CajaDataContext dc)
       // {

       //     //var movimientoDetalleNew = new List<PedidoDeMateriasPrimas>();

       //     //foreach (var md in movimientoDetalleNew)
       //     //{
       //     //    if (md.Producto.Componentes.Any(s => s.ProductoPrimario.EstadoRegistro == (byte)EstadoRegistro.Activo) && dc.ProductoArea.Any(s => s.ProductoId == md.ProductoId && s.AreaId == md.AreaId)) //Es Compuesto para esa área y se desglosa
       //     //    {
       //     //        movimientoDetalleNew.AddRange(md.Producto.Componentes.Where(s => s.ProductoPrimario.EstadoRegistro == (byte)EstadoRegistro.Activo && !s.ProductoPrimario.NoInventariado).ObtenerComponentes(dc, md.Area).Select(componente => new PedidoDeMateriasPrimas
       //     //        {
       //     //            Area = md.AreaId,
       //     //            ProductoId = componente.Key.ProductoId, //Key=ProductoPrimario
       //     //            PrecioCosto = componente.Key.PrecioCosto,
       //     //            Precio = md.PrecioVenta,
       //     //            CantidadPedido = componente.Value * (md.Cantidad*md.Porciento/100) //Value = Cantidad 
       //     //        }));
       //     //    }//     //    else
       //     //        movimientoDetalleNew.Add(md);
       //     //}

       //     return movimientoDetalleNew;
       // }
    }
}
