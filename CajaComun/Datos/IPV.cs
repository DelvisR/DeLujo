using System.Collections.Generic;
using System.Linq;

namespace CajaComun.Datos
{
    public partial class IPV
    {
        public static void GuardarIPVBD(CajaDataContext dc, List<DatosIPV> ipv)
        {
            if (!ipv.Any()) return;

           dc.IPV.InsertAllOnSubmit(ipv.Select(s=>new IPV
                                                      {
                                                          TurnoId = s.TurnoId,
                                                          Area = s.Area,
                                                          Categoria = s.Categoria,
                                                          Codigo = s.Codigo,
                                                          Nombre = s.Nombre,
                                                          UM = s.UM,
                                                          PrecioCosto = s.PrecioCosto,
                                                          Movimiento = s.Movimiento,
                                                          Cantidad = s.Cantidad
                                                      })); 
            dc.SubmitChanges(TipoSubmit.SinBitacora);

            DataHelper.EscribirBitacora(OperacionesDatos.Adicionar, "Se guardó IPV en la Base de Datos. TurnoId: " + ipv.FirstOrDefault().TurnoId, dc);
        }
    }
}
