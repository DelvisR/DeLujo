using CajaMenu.Data;

namespace CajaMenu.Models
{
    public class AdminLayoutValues
    {
        public bool IsPrintActive { get; set; } = true;
        public Configuracion? Config { get; set; }
        public Caja? CajaInfo { get; set; }
        public int CajaId = 0;
        public int UserId = -1;
        public int TurnoId = -1;

    }
}
