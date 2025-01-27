using System.ComponentModel.DataAnnotations;

namespace CajaMenu.Models
{
    public class UserLogin
    {
        [Required(ErrorMessage = "Usuario Requerido")]
        [StringLength(50, ErrorMessage = "Usuario Requerido"), MinLength(1)]
        public string Username { get; set; }
        [Required(ErrorMessage = "Contraseña Requerida")]
        [StringLength(30, ErrorMessage = "Contraseña Requerida"), MinLength(1)]
        public string Password { get; set; }
        [Required(ErrorMessage = "Selecciona un Valor")]
        [StringLength(10, ErrorMessage = "Selecciona un Valor"), MinLength(1)]
        public string Caja { get; set; }
        [Required(ErrorMessage = "Selecciona un Valor")]
        [StringLength(10, ErrorMessage = "Selecciona un Valor"), MinLength(1)]
        public string Turno { get; set; }
    }

    public class UserLogged
    {
        public int UserId { get; set; }
        public string Username { get; set; }

        public string NombreCaja { get; set; }
        public string Caja { get; set; }

        public string NombreTurno { get; set; }
        public string Turno { get; set; }
    }
}
