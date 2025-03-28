using CajaMenu.Data;
using Microsoft.EntityFrameworkCore;

namespace CajaMenu.Services
{
    public interface IConfigService
    {
        Task<Configuracion?> GetConfig();
        Task<CartaMenuConfiguracion?> GetCartaMenuConfig(int cajaId);
    }

    public class ConfigService(IServiceProvider serviceProvider) : IConfigService
    {
        public async Task<Configuracion?> GetConfig()
        {
            using var scope = serviceProvider.CreateScope();

            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            return await context.Configuracion.FirstOrDefaultAsync();
        }

        public async Task<CartaMenuConfiguracion?> GetCartaMenuConfig(int cajaId)
        {
            using var scope = serviceProvider.CreateScope();

            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            return await context.CartaMenuConfiguracion.FirstOrDefaultAsync(s => s.CajaId == cajaId);
        }
    }
}
