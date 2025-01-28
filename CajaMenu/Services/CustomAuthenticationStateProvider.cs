
using CajaMenu.Models;
using CajaMenu.States;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Components.Authorization;
using System.Security.Claims;

namespace CajaMenu.Services
{
    public class CustomAuthenticationStateProvider(IUserSession userSession, ICajaMenuService cajaMenuService) : AuthenticationStateProvider
    {
        private readonly IUserSession _userSession = userSession;
        private readonly ClaimsPrincipal anonymous = new(new ClaimsIdentity());
        private readonly ICajaMenuService _cajaMenuService = cajaMenuService;

        public override async Task<AuthenticationState> GetAuthenticationStateAsync()
        {
            try
            {

                var userLogin = _userSession.GetUserData<LoginResponse>("LoginResponse");
                if (userLogin != null && !string.IsNullOrEmpty(userLogin.Username))
                {
                    var turnos = await _cajaMenuService.GetTurnosAsync();
                    var list = new HashSet<string>(turnos.Select(s => s.TurnoId));
                    LoginState.UserLogins.RemoveAll(s => !list.Contains(s.Turno));
                    if (turnos.FirstOrDefault(s => s.TurnoId == userLogin.TurnoId.ToString()) != null)
                    {
                        var identity = ClaimsIdentity(userLogin);
                        return await Task.FromResult(new AuthenticationState(new ClaimsPrincipal(identity)));
                    }
                    _userSession.ClearUserData("LoginResponse");

                }
                // Devolver el estado de autenticación
                return await Task.FromResult(new AuthenticationState(anonymous));
            }
            catch
            {
                return await Task.FromResult(new AuthenticationState(anonymous));
            }


            return await Task.FromResult(new AuthenticationState(new ClaimsPrincipal()));
        }

        public async Task UpdateAuthenticationState(LoginResponse response)
        {

            var identity = ClaimsIdentity(response);


            NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(new ClaimsPrincipal(identity))));

        }

        private static ClaimsIdentity ClaimsIdentity(LoginResponse response)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, response.Id.ToString()),
                new Claim(ClaimTypes.Name, response.Username)
            };

            // Añadir los roles a los claims
            if (response.Roles != null)
            {
                foreach (var role in response.Roles)
                {
                    claims.Add(new Claim(ClaimTypes.Role, role));
                }
            }
            else
            {
                claims.Add(new Claim(ClaimTypes.Role, "none"));
            }

            // Convierte la lista de claims a un array si es necesario
            var claimsArray = claims.ToArray();


            return new ClaimsIdentity(claimsArray, CookieAuthenticationDefaults.AuthenticationScheme);

        }

        public void MarkUserAsLoggedOut()
        {
            NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(anonymous)));
        }
        public void CheckStates()
        {
            var userLogin = _userSession.GetUserData<LoginResponse>("LoginResponse");

        }
    }
}
