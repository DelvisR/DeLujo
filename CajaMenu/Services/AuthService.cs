using CajaMenu.Data;
using CajaMenu.Models;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;

namespace CajaMenu.Services
{
    public interface IAuthService
    {
        Task<LoginResponse> Login(string username, string password, int cajaId, int turnoId);

    }
    public class AuthService(IServiceProvider serviceProvider) : IAuthService
    {

        public async Task<LoginResponse> Login(string username, string password, int cajaId, int turnoId)
        {
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var user = context.Usuario.Include(s => s.UsuarioRol).ThenInclude(s => s.Rol).FirstOrDefault(s => (s.EstadoRegistro == (byte)EstadoRegistro.Activo || s.EstadoRegistro == (byte)EstadoRegistro.NoVisible) && s.NombreUsuario.ToUpper() == username.ToUpper());

            if (user != null)
            {
                // Simulación de verificación de contraseña. En producción, usa una biblioteca como BCrypt
                var hashedPassword = GetMd5Hash(password);
                if (user.Password == hashedPassword)
                {
                    return new LoginResponse
                    {
                        Id = user.UsuarioId,
                        Username = user.NombreCompleto,
                        Roles = user.UsuarioRol.Where(s => s.EstadoRegistro == (byte)EstadoRegistro.Activo)
                            .Select(s => s.Rol.Nombre).ToList(),
                        CajaId = cajaId,
                        TurnoId = turnoId
                    };
                }
            }

            return null;
        }



        private string HashPassword(string password)
        {
            // Implementación básica de hash. En producción, usa una biblioteca como BCrypt
            using var sha256 = SHA256.Create();
            var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            var hashedPassword = BitConverter.ToString(bytes).Replace("-", "").ToLower();
            return hashedPassword;
        }
        public static string GetMd5Hash(string input)
        {
            // Create a new instance of the MD5CryptoServiceProvider object.
            var md5Hasher = MD5.Create();

            // Convert the input string to a byte array and compute the hash.
            byte[] data = md5Hasher.ComputeHash(Encoding.Default.GetBytes(input));

            // Create a new Stringbuilder to collect the bytes
            // and create a string.
            var sBuilder = new StringBuilder();

            // Loop through each byte of the hashed data 
            // and format each one as a hexadecimal string.
            for (int i = 0; i < data.Length; i++)
            {
                sBuilder.Append(data[i].ToString("x2"));
            }

            // Return the hexadecimal string.
            return sBuilder.ToString();
        }


    }
}
