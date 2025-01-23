namespace CajaMenu.Models;

public class LoginResponse
{
    public int Id { get; set; }
    public string Username { get; set; }
    public List<string> Roles { get; set; }

}