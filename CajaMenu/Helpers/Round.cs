using CajaMenu.Models;

namespace CajaMenu.Helpers
{
    public static class Round
    {
        public static decimal Redondear(this decimal valor, byte tipoRedondeo)
        {
            var valorRedondeado = valor;

            switch (tipoRedondeo)
            {
                case (byte)TipoRedondeo.Superior:
                    valorRedondeado = Decimal.Ceiling(valor);
                    break;
                case (byte)TipoRedondeo.SuperiorCercano05:
                    valorRedondeado = Ceiling(valor, 0.05m);
                    break;
                case (byte)TipoRedondeo.Inferior:
                    valorRedondeado = Decimal.Floor(valor);
                    break;
                case (byte)TipoRedondeo.InferiorCercano05:
                    valorRedondeado = Floor(valor, 0.05m);
                    break;
            }

            return valorRedondeado;
        }
        /// <summary>
        /// Rounds a number up to the nearest multiple of significance. Ceiling(2.16, 0.05) = 2.20
        /// </summary>
        /// <param name="value"></param>
        /// <param name="significance"></param>
        /// <returns></returns>
        public static decimal Ceiling(this decimal value, decimal significance)
        {
            if ((value % significance) != 0)
            {
                return ((int)(value / significance) * significance) + significance;
            }

            return value;
        }

        /// <summary>
        /// Round a number down to the nearest multiple of significance. Floor(2.16, 0.05) = 2.15
        /// </summary>
        /// <param name="value"></param>
        /// <param name="significance"></param>
        /// <returns></returns>
        public static decimal Floor(this decimal value, decimal significance)
        {
            if ((value % significance) != 0)
            {
                return ((int)(value / significance) * significance);
            }

            return value;
        }
    }
}
