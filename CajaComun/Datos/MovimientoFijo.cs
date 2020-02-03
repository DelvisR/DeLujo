using System;
using System.Collections.Generic;
using System.Data.Linq;
using System.Linq;
using System.Text;

namespace CajaComun.Datos
{
    public partial class MovimientoFijo
    {
        partial void OnValidate(ChangeAction action)
        {
            if (action == ChangeAction.Insert)
            {
                NoMovimiento = String.IsNullOrEmpty(NoMovimiento)? GenerarNumeroMovimiento(TipoMovimientoId): NoMovimiento;

                NoVale = GenerarNumeroVale();
            }
        }private string GenerarNumeroVale()
        {
            var dc = new CajaDataContext();
            var ultVale = dc.MovimientoFijo.Max(s => s.NoVale);
            return "G" + (ultVale == null ? 1 : int.Parse(ultVale.Substring(1, 7)) + 1).ToString().PadLeft(7, '0');
        }
        /// <summary>
        /// Generar el número del movimiento
        /// </summary>
        /// <param name="operacion"></param>
        /// <param name="anno"></param>
        /// <returns></returns>
        public static string GenerarNumeroMovimiento(int tipoMovId, bool pendiente = true)
        {
            var dc = new CajaDataContext();
            //var tipoMovimiento = dc.TipoMovimiento.SingleOrDefault(w => w.TipoMovimientoId == tipoMovId);
            //var operacion = Enumerado.StringValue("CajaComun.TipoOperacion", tipoMovimiento.TipoOperacion.ToString());

            var turno = AppHelper.ObtenerTurnoActual();
            var fecha = turno != null ? turno.FechaInicio : AppHelper.ObtenerFechaServerSql(dc);
            var encabezado = "GP" + fecha.ToString("yy");
            var numeroFinal = string.Empty;
            var digitos = pendiente ? 4 : 3;
            var prenumero = dc.MovimientoFijo.Where(w => w.NoMovimiento.Substring(0, digitos) == encabezado).Max(m => m.NoMovimiento);
            if (prenumero == null)
            {
                numeroFinal = encabezado + "000001";
            }
            else
            {
                //var mayNumero = prenumero.Max(m => m.NoMovimiento).SingleOrDefault().ToString();
                var numeroCadena = (int.Parse(prenumero.Substring(digitos, 6)) + 1).ToString();
                // var numero=numeroCadena.Substring(numeroCadena.Length-7, 6);
                numeroFinal = encabezado + numeroCadena.PadLeft(6, '0');
            }
            return numeroFinal;

        }
    }
}
