using CajaMenu.Data;
using CajaMenu.Models;
using Microsoft.EntityFrameworkCore;

namespace CajaMenu.Services
{
    public interface ITipoMonedaService
    {
        Task<List<TipoMoneda>> GEtTipoMoneda();
    }
    public class TipoMonedaService(IServiceProvider serviceProvider) : ITipoMonedaService
    {
        public async Task<List<TipoMoneda>> GEtTipoMoneda()
        {
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            return await context.TipoMoneda.Where(s => s.EstadoRegistro == (byte)EstadoRegistro.Activo).ToListAsync();
        }
    }
}
