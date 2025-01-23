using CajaMenu.Data;
using CajaMenu.Models;
using CajaMenu.States;
using Microsoft.EntityFrameworkCore;

namespace CajaMenu.Services
{
    public interface IMovimientoService
    {
        Task<List<ClientMovimiento>> GetMovementWithDetails(int cajaId);

        Task<bool> SetMovementWithDetails(SendCartModel cartModel, List<CartItem> cartItems, int cajaId);
        Task<bool> UpdateMovementDetails(int movimientoId, List<ClientMovimientoDetalle> clientMovimientoDetalles);
        Task<bool> AproveMovement(int movimientoId, int userId);
        Task<bool> CancelMovement(int movimientoId);
    }

    public class MovimientoService(IServiceProvider serviceProvider, IProductService productService) : IMovimientoService
    {
        public async Task<List<ClientMovimiento>> GetMovementWithDetails(int cajaId)
        {
            using var scope = serviceProvider.CreateScope();

            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            return await context.Movimiento.Include(s => s.MovimientoDetalle).ThenInclude(s => s.Producto)
                .Where(w => w.CajaId == cajaId && w.EstadoRegistro == (byte)EstadoRegistro.Borrado && w.CreadoPorUsuarioId == -1)
                .Select(m => new ClientMovimiento
                {
                    CajaId = m.CajaId,
                    MovimientoDetalle = m.MovimientoDetalle.Select(md => new ClientMovimientoDetalle
                    {
                        MovimientoDetalleId = md.MovimientoDetalleId,
                        CantidadProducto = md.CantidadProducto,
                        Precio = md.Precio,
                        PrecioCosto = md.PrecioCosto,
                        ProductoId = md.ProductoId,
                        ProductName = md.Producto.Nombre,
                    }).ToList(),
                    MovimientoId = m.MovimientoId,
                    Documento = m.Documento,
                    Notas = m.Notas,
                    EstadoRegistro = m.EstadoRegistro,
                    FechaCreado = m.FechaCreado,
                }).ToListAsync();
        }

        public async Task<bool> SetMovementWithDetails(SendCartModel cartModel, List<CartItem> cartItems, int cajaId)
        {
            using var scope = serviceProvider.CreateScope();

            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            var config = await context.Configuracion.FirstOrDefaultAsync();

            if (config == null)
            {
                return false;
            }

            var loggedUser = LoginState.UserLogins.FirstOrDefault(s => s.Caja == cajaId.ToString());

            var error = "error";

            var turno = loggedUser != null ? loggedUser.Turno : LoginState.UserLogins.FirstOrDefault() != null ? LoginState.UserLogins.FirstOrDefault().Turno : error;

            if (turno == error)
            {
                return false;
            }

            var clientMovementDetail = new List<MovimientoDetalle>();

            foreach (var cartItem in cartItems)
            {
                var prod = productService.GetProductMenuById(cajaId, cartItem.ProductId);

                if (prod != null)
                {
                    clientMovementDetail.Add(new MovimientoDetalle
                    {
                        ProductoId = cartItem.ProductId,
                        ProductoDestinoId = cartItem.ProductId,
                        Precio = cartItem.Price,
                        CantidadProducto = cartItem.Quantity,
                        PrecioCosto = prod.Costo,
                        AreaId = prod.AreaId,
                        AreaSolicitudId = prod.AreaSolicitudId,
                        CreadoPorUsuarioId = -1,
                        ModificadoPorUsuarioId = -1,
                    });
                }
            }

            if (cajaId == 0)
            {
                var userLogged = LoginState.UserLogins.FirstOrDefault();
                if (userLogged == null)
                {
                    return false;
                }

                cajaId = int.Parse(userLogged.Caja);
            }

            var fechaHora = context.Turno.FirstOrDefault(s => s.TurnoId == int.Parse(turno))?.FechaInicio ?? DateTime.Today;

            var sqlDateTime = context.Database.SqlQuery<DateTime>($"SELECT GETDATE();").AsEnumerable().FirstOrDefault();

            fechaHora = new DateTime(fechaHora.Year, fechaHora.Month, fechaHora.Day, sqlDateTime.Hour, sqlDateTime.Minute, sqlDateTime.Second);

            var movement = new Movimiento
            {
                Documento = cartModel.Nombre,
                Notas = cartModel.Comentario,
                CajaId = cajaId,
                EnviaId = productService.GetAreaFromCaja(cajaId),
                MovimientoDetalle = clientMovementDetail,
                TurnoId = int.Parse(turno),
                TipoMovimientoId = config.MovimientoVentaId,
                CreadoPorUsuarioId = -1,
                ModificadoPorUsuarioId = -1,
                EstadoRegistro = (byte)EstadoRegistro.Borrado
            };

            context.Movimiento.Add(movement);
            await context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdateMovementDetails(int movimientoId, List<ClientMovimientoDetalle> clientMovimientoDetalles)
        {
            using var scope = serviceProvider.CreateScope();

            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            var movimiento = await context.Movimiento
                .Include(m => m.MovimientoDetalle)
                .FirstOrDefaultAsync(m => m.MovimientoId == movimientoId);

            if (movimiento == null)
            {
                // El Movimiento no se encontró
                return false;
            }

            if (clientMovimientoDetalles.Any())
            {
                movimiento.EstadoRegistro = (byte)EstadoRegistro.Inactivo;
                movimiento.MovimientoDetalle = new List<MovimientoDetalle>();
            }
            else
            {
                foreach (var detalle in clientMovimientoDetalles)
                {
                    var movimientoDetalle = movimiento.MovimientoDetalle
                        .FirstOrDefault(md => md.MovimientoDetalleId == detalle.MovimientoDetalleId);

                    if (movimientoDetalle != null)
                    {
                        // Actualizar el MovimientoDetalle existente
                        movimientoDetalle.Precio = detalle.Precio;
                        movimientoDetalle.CantidadProducto = detalle.CantidadProducto;
                        movimientoDetalle.PrecioCosto = detalle.PrecioCosto;
                    }
                    else
                    {
                        // Agregar un nuevo MovimientoDetalle si no existe
                        movimiento.MovimientoDetalle.Add(new MovimientoDetalle
                        {
                            ProductoId = detalle.ProductoId,
                            Precio = detalle.Precio,
                            CantidadProducto = detalle.CantidadProducto,
                            PrecioCosto = detalle.PrecioCosto,
                            MovimientoId = movimientoId
                        });
                    }
                }
            }


            // Guardar los cambios en la base de datos
            await context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> AproveMovement(int movimientoId, int userId)
        {
            using var scope = serviceProvider.CreateScope();

            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            var movimiento = await context.Movimiento.FirstOrDefaultAsync(m => m.MovimientoId == movimientoId);

            if (movimiento == null)
            {
                // El Movimiento no se encontró
                return false;
            }

            movimiento.EstadoRegistro = (byte)EstadoRegistro.Pendiente;
            movimiento.CreadoPorUsuarioId = userId;
            movimiento.ModificadoPorUsuarioId = userId;
            await context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> CancelMovement(int movimientoId)
        {
            using var scope = serviceProvider.CreateScope();

            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            var movimiento = await context.Movimiento.Where(s => s.EstadoRegistro == (byte)EstadoRegistro.Borrado)
                .FirstOrDefaultAsync(m => m.MovimientoId == movimientoId);

            if (movimiento == null)
            {
                // El Movimiento no se encontró
                return false;
            }

            movimiento.EstadoRegistro = (byte)EstadoRegistro.Inactivo;
            await context.SaveChangesAsync();
            return true;
        }
    }

    public class ClientMovimiento
    {
        public int MovimientoId { get; set; }

        public int? CajaId { get; set; }

        public string? Documento { get; set; }
        public string? Notas { get; set; }

        public byte EstadoRegistro { get; set; }

        public DateTime FechaCreado { get; set; }
        public List<ClientMovimientoDetalle> MovimientoDetalle { get; set; } = [];

    }

    public class ClientMovimientoDetalle
    {
        public int MovimientoDetalleId { get; set; }
        public int ProductoId { get; set; }
        public string ProductName { get; set; }
        public decimal PrecioCosto { get; set; }
        public decimal Precio { get; set; }

        public decimal CantidadProducto { get; set; }

    }
}
