using System.Linq;

namespace CajaComun.Datos
{
    public partial class Configuracion
    {
        public static int ObtenerConsecutivoMovimientoPendiente()
        {
            using (var dc = new CajaDataContext())
            {
                return dc.Configuracion.SingleOrDefault().ConsecutivoMovimientoPendiente;
            }
        }

    }
}
