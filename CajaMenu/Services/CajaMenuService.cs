using CajaMenu.Models;

namespace CajaMenu.Services
{
    using CajaMenu.Data;
    using Microsoft.EntityFrameworkCore;

    public interface ICajaMenuService
    {
        Task<IEnumerable<CajaDropdown>> GetCajasAsync();
        Task<IEnumerable<TurnoDropdown>> GetTurnosAsync();

    }
    public class CajaMenuService : ICajaMenuService
    {
        private readonly ApplicationDbContext _context;

        public CajaMenuService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<CajaDropdown>> GetCajasAsync()
        {
            return await _context.Caja
                .Where(c => c.EstadoRegistro == 1)
                .Select(c => new CajaDropdown
                {
                    CajaId = c.CajaId.ToString(),
                    Descripcion = $"{c.NoCaja} - {c.Descripcion}",
                    BdDescripcion = c.Descripcion
                })
                .ToListAsync();
        }

        public async Task<IEnumerable<TurnoDropdown>> GetTurnosAsync()
        {
            return await _context.Turno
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
