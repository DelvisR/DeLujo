using System.ComponentModel.DataAnnotations;

namespace MenuCartApp.Models
{
    public class SendCartModel
    {
        [Required(ErrorMessage = "El nombre es requerido")]
        public string Nombre { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "El número de mesa debe ser mayor a 0")]
        public int MesaNumero { get; set; } = 1;
    }
}
