using CajaMenu.Data;
using CajaMenu.Models;

namespace CajaMenu.Services
{
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.DependencyInjection;

    public interface ICajaMenuService
    {
        Task<IEnumerable<CajaDropdown>> GetCajasAsync();
        Task<IEnumerable<TurnoDropdown>> GetTurnosAsync();
        Task<Caja?> GetCajaById(int cajaId);

    }
    public class CajaMenuService(IServiceProvider serviceProvider) : ICajaMenuService
    {

        public async Task<IEnumerable<CajaDropdown>> GetCajasAsync()
        {
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            return await context.Caja
                .Where(c => c.EstadoRegistro == 1)
                .Select(c => new CajaDropdown
                {
                    CajaId = c.CajaId.ToString(),
                    Descripcion = $"{c.NoCaja} - {c.Descripcion}",
                    BdDescripcion = c.Descripcion
                })
                .ToListAsync();
        }

        public async Task<Caja?> GetCajaById(int cajaId)
        {
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            return await context.Caja
                .FirstOrDefaultAsync(c => c.CajaId == cajaId);
        }

        public async Task<IEnumerable<TurnoDropdown>> GetTurnosAsync()
        {
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            return await context.Turno
                .Where(t => !t.Cerrado)
                .Select(t => new TurnoDropdown
                {
                    TurnoId = t.TurnoId.ToString(),
                    Descripcion = t.Descripcion
                })
                .ToListAsync();
        }
    }


}
