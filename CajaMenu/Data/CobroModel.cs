namespace CajaMenu.Data
{
    public class CobroModel
    {
        public decimal Descuento { get; set; } = 0m;
        public decimal Propina { get; set; } = 0m;
        public decimal TotalAPagar { get; set; } = 0m;
        public decimal TotalPagado { get; set; } = 0;
        public decimal TotalVuelto { get; set; } = 0;
        public decimal TasaConversion { get; set; } = 0;

        public string Comentarios { get; set; } = "";
        public string MetodoPago { get; set; } = "Efectivo";
        public string MonedaConvertida { get; set; } = "USD";

        public decimal TotalConvertido { get; set; } = 0m;
        public string? TarjetaCredito { get; set; }
        public string? TelefonoConfirmacion { get; set; }
    }
}
