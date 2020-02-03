using System.Linq;

namespace CajaComun.Datos
{
    public partial class ProductoArea
    {
        public decimal Cantidad
        {
            get
            {
                return Producto.ObtenerCantidad(Area);
                //return (from componente in Producto.Componentes let inventario = componente.ProductoPrimario.Inventario.FirstOrDefault(s => s.AreaId == AreaId) select inventario != null ? inventario.Cantidad / componente.Cantidad : 0).Min();
            }
        }

        public decimal Costo
        {
            get
            {
                return Producto.Componentes.Sum(componente => componente.ProductoPrimario.ObtenerCosto(AreaId) * componente.Cantidad);
            }
        }

        //public IQueryable<KeyValuePair<Area, Producto>> ObtenerProducto(CajaDataContext dc, int areaId, bool conExistencias)
        //{
        //    return dc.ProductoArea.Where(s => !s.Inventariado && (!conExistencias || s.Cantidad > 0)).Select(s => new KeyValuePair<Area, Producto>(s.Area, s.Producto));
        //}
    }
}
