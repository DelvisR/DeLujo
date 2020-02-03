namespace CajaComun.Datos
{
    public partial class FondoCambio
    {
        private string _moneda;

        public string Moneda
        {
            get { return (TipoMoneda == null) ? _moneda : TipoMoneda.Abreviatura; }
            set { _moneda = value; }
        }

    }
}
