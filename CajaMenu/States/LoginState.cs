using CajaMenu.Models;
using System.Collections.Concurrent;

namespace CajaMenu.States
{
    public static class LoginState
    {
        public static ConcurrentDictionary<int, UserLogged> UserLogins { get; set; } = new ConcurrentDictionary<int, UserLogged>();
    }
}
