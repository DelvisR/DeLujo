using CajaMenu.Data;
using Microsoft.EntityFrameworkCore;

namespace CajaMenu.Services
{
    public interface ITipoMovimientoService
    {
        Task<List<TipoMovimiento>> GetTipoMovimientoCajaSalida();
    }
    public class TipoMovimientoService(IServiceProvider serviceProvider) : ITipoMovimientoService
    {
        public async Task<List<TipoMovimiento>> GetTipoMovimientoCajaSalida()
        {
            using var scope = serviceProvider.CreateScope();

            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            return await context.TipoMovimiento.Where(s => s.TipoOperacion == 2 && s.EnCaja).ToListAsync();
        }
    }
}
