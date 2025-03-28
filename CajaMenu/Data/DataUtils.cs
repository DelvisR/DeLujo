namespace CajaMenu.Data;

public enum Estados : byte
{
    Activo = 1
}

public static class DataUtils
{
    public static decimal ObtenerCosto(this Producto producto, ApplicationDbContext dc, int areaId)
    {

        if (producto.ProductoConformadorComponente.Any(s => s.EstadoRegistro == (byte)Estados.Activo) && dc.ProductoArea.Any(s => s.ProductoId == producto.ProductoId && s.AreaId == areaId))
            return producto.ProductoConformadorComponente.Sum(componente => ObtenerCosto(componente.Producto, dc, areaId) * componente.Cantidad);

        return producto.EstadoRegistro == (byte)Estados.Activo ? producto.PrecioCosto : 0;

    }

    public static IEnumerable<KeyValuePair<Producto, decimal>> ObtenerComponentes(this IEnumerable<ProductoConformador> componentes, ApplicationDbContext dc, Area area, decimal cantidad = 1)
    {
        var componentesResultante = new List<KeyValuePair<Producto, decimal>>();

        foreach (var componente in componentes)
        {
            if (componente.Producto.ProductoConformadorComponente.Any(s => s.Producto.EstadoRegistro == (byte)Estados.Activo) && dc.ProductoArea.Any(s => s.ProductoId == componente.ComponenteId && s.AreaId == area.AreaId)) //se descompone más
                componentesResultante.AddRange(componente.Producto.ProductoConformadorComponente.Where(s => s.Producto is { EstadoRegistro: (byte)Estados.Activo, NoInventariado: false }).ObtenerComponentes(dc, area, componente.Cantidad));
            else
            {
                componentesResultante.Add(new KeyValuePair<Producto, decimal>(componente.Producto, componente.Cantidad * cantidad));
            }
        }

        return componentesResultante;
    }

    public static decimal ObtenerCantidad(this Producto producto, ApplicationDbContext dc, Area area)
    {
        return (from componente in producto.ProductoConformadorComponente.Where(s => s.Producto is { EstadoRegistro: (byte)Estados.Activo, NoInventariado: false }).ObtenerComponentes(dc, area)
                let inventario = componente.Key.Inventario.FirstOrDefault(s => s.AreaId == area.AreaId)
                select inventario != null && componente.Value > 0 ? inventario.Cantidad / componente.Value : 0)
            .DefaultIfEmpty(0).Min();
    }

    public static decimal CantidadSegunComponentes(this ProductoArea productoArea, ApplicationDbContext dc)
    {
        return productoArea.Producto.ObtenerCantidad(dc, productoArea.Area);

    }

    public static decimal CostoSegunComponentes(this ProductoArea productoArea, ApplicationDbContext dc)
    {

        return productoArea.Producto.ProductoConformadorComponente.Sum(componente => componente.Producto.ObtenerCosto(dc, productoArea.AreaId) * componente.Cantidad);

    }
}