using Microsoft.Owin;
using Owin;

[assembly: OwinStartup(typeof(CajaWeb.Startup))]

namespace CajaWeb
{
    public class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            app.MapSignalR();
        }
    }
}
