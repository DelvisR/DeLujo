namespace CajaMenu.Models;

public class UserLogged
{
    public int UserId { get; set; }
    public string Username { get; set; }

    public string NombreCaja { get; set; }
    public string Caja { get; set; }

    public string NombreTurno { get; set; }
    public string Turno { get; set; }
}