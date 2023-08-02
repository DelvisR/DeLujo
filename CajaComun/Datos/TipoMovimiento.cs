using System.Collections.Generic;
using System.Linq;

namespace CajaComun.Datos
{
    public partial class TipoMovimiento
    {
        public static List<TipoMovimiento> ObtenerTodos()
        {
            using (var dc = new CajaDataContext())
            {
                return dc.TipoMovimiento.ToList();
            }
        }

        //Estos métodos limpian el objeto de la Relación para que no de el Error
        //ForeignKeyReferenceAlreadyHasValueException
        public void LimpiarMovimientoContrario()
        {
            this._TipoMovimiento1 = default;
        }
    }
}
