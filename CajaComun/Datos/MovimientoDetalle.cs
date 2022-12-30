using System.Data.Linq;

namespace CajaComun.Datos
{
    public partial class MovimientoDetalle
    {
        //Estos métodos limpian el objeto de la Relación para que no de el Error
        //ForeignKeyReferenceAlreadyHasValueException
        public void LimpiarProducto()
        {
            _Producto = default(EntityRef<Producto>);
            _ProductoDestino = default(EntityRef<Producto>);
        }

        public void LimpiarProductoDestino()
        {
            _Producto = default(EntityRef<Producto>);
            _ProductoDestino = default(EntityRef<Producto>);
        }

        public void LimpiarArea()
        {
            _Area = default(EntityRef<Area>);
            _Area1 = default(EntityRef<Area>);
        }
    }
}
