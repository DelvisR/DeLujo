using CajaMenu.Data;
using Microsoft.EntityFrameworkCore;

namespace CajaMenu.Services
{
    public interface IConfigService
    {
        Task<Configuracion?> GetConfig();
    }
    public class ConfigService(IServiceProvider serviceProvider) : IConfigService
    {
        public async Task<Configuracion?> GetConfig()
        {
            using var scope = serviceProvider.CreateScope();

            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            return await context.Configuracion.FirstOrDefaultAsync();
        }
    }
}
