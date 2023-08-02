using System.Collections.Generic;
using System.Linq;

namespace CajaComun.Datos
{
    public partial class Area
    {
        public static List<Area> ObtenerTodos()
        {
            using (var dc = new CajaDataContext())
            {
                return dc.Area.ToList();
            }
        }
    }
}
