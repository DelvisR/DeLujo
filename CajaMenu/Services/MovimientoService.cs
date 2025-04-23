using CajaMenu.Data;
using CajaMenu.Models;
using CajaMenu.States;
using Microsoft.EntityFrameworkCore;
using EstadoRegistro = CajaMenu.Models.EstadoRegistro;
using PrintHelper = CajaMenu.Helpers.PrintHelper;

namespace CajaMenu.Services
{
    public interface IMovimientoService
    {
        Task<List<ClientMovimiento>> GetPendingMovementWithDetails(int cajaId);
        Task<List<ClientMovimiento>> GetMovementWithDetails(int cajaId);
        Task<ClientMovimiento> GetMovementWithDetailByIdAsync(int movId);

        Task<bool> SetMovementWithDetails(SendCartModel cartModel, List<CartItem> cartItems, int cajaId);
        Task<bool> UpdateMovementDetails(int movimientoId, List<ClientMovimientoDetalle> clientMovimientoDetalles);
        Task<bool> UpdateMovementDetailAmount(int movimientoDetalleId, decimal amount, int userId);
        Task<bool> AddProductToMovementDetails(int movimientoId, Product product, int cajaId, int userId);
        Task<bool> AproveMovement(int movimientoId, int userId);
        Task<bool> PayMovement(int movimientoId, int userId, int cajaId, CobroModel model, bool Checked);
        Task<bool> CancelMovement(int movimientoId);
        Task<bool> CancelPendingMovement(int movimientoId, int userId);
        Task<bool> UpdateMovementDocument(int movimientoId, UpdateValeModel updateValeModel, int userId);
        Task<bool> AddEmptyMovement(int cajaId, int userId);
        Task<bool> RemoveMovementDetail(int movimientoDetalleId, int userId);

        Task<bool> ReImprimir(int caja, int turno);
        Task<bool> ImprimirArea(int movimientoId, int cajaId);
        Task<bool> ImprimirVale(int movimientoId, int cajaId);

        Task<bool> ProcesarVale(int movementId, int cajaId, int userId, bool Checked);
    }

    public class MovimientoService(IServiceProvider serviceProvider, IProductService productService) : IMovimientoService
    {
        public async Task<List<ClientMovimiento>> GetPendingMovementWithDetails(int cajaId)
        {
            using var scope = serviceProvider.CreateScope();

            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            return await context.Movimiento.Include(s => s.MovimientoDetalle).ThenInclude(s => s.Producto)
                .Where(w => w.CajaId == cajaId && w.EstadoRegistro == (byte)EstadoRegistro.Pendiente)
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
                        AreaId = md.AreaId,
                        AreaSolicitudId = md.AreaSolicitudId,
                        EstadoRegistro = md.EstadoRegistro

                    }).ToList(),
                    MovimientoId = m.MovimientoId,
                    Documento = m.Documento,
                    Notas = m.Notas,
                    EstadoRegistro = m.EstadoRegistro,
                    FechaCreado = m.FechaCreado,
                    Impreso = m.Impreso,
                    TipoMovimientoId = m.TipoMovimientoId
                }).ToListAsync();
        }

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
                        AreaId = md.AreaId,
                        AreaSolicitudId = md.AreaSolicitudId,
                        EstadoRegistro = md.EstadoRegistro
                    }).ToList(),
                    MovimientoId = m.MovimientoId,
                    Documento = m.Documento,
                    Notas = m.Notas,
                    EstadoRegistro = m.EstadoRegistro,
                    FechaCreado = m.FechaCreado,
                    Impreso = m.Impreso,
                    TipoMovimientoId = m.TipoMovimientoId

                }).ToListAsync();
        }

        public async Task<ClientMovimiento?> GetMovementWithDetailByIdAsync(int movId)
        {
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            var movement = await context.Movimiento
                .AsNoTracking()
                .Where(m => m.MovimientoId == movId)
                .Select(m => new ClientMovimiento
                {
                    CajaId = m.CajaId,
                    MovimientoId = m.MovimientoId,
                    Documento = m.Documento,
                    Notas = m.Notas,
                    EstadoRegistro = m.EstadoRegistro,
                    FechaCreado = m.FechaCreado,
                    Impreso = m.Impreso,
                    TipoMovimientoId = m.TipoMovimientoId,
                    MovimientoDetalle = m.MovimientoDetalle.Select(md => new ClientMovimientoDetalle
                    {
                        MovimientoDetalleId = md.MovimientoDetalleId,
                        CantidadProducto = md.CantidadProducto,
                        Precio = md.Precio,
                        PrecioCosto = md.PrecioCosto,
                        ProductoId = md.ProductoId,
                        ProductName = md.Producto.Nombre,
                        AreaId = md.AreaId,
                        AreaSolicitudId = md.AreaSolicitudId,
                        EstadoRegistro = md.EstadoRegistro
                    }).ToList()
                })
                .FirstOrDefaultAsync();

            return movement;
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

            // Obtener el usuario logueado de manera segura
            var loggedUser = LoginState.UserLogins.Values.FirstOrDefault(s => s.Caja == cajaId.ToString());
            if (loggedUser == null)
            {
                loggedUser = LoginState.UserLogins.Values.FirstOrDefault();
            }

            if (loggedUser == null)
            {
                return false;
            }

            var turno = loggedUser.Turno;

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
                cajaId = int.Parse(loggedUser.Caja);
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

            if (!clientMovimientoDetalles.Any())
            {
                context.Movimiento.Remove(movimiento);
            }
            else
            {
                movimiento.FechaModificado = DateTime.Now;
                context.MovimientoDetalle.RemoveRange(movimiento.MovimientoDetalle);
                context.MovimientoDetalle.AddRange(clientMovimientoDetalles.Select(s => new MovimientoDetalle
                {
                    ProductoId = s.ProductoId,
                    ProductoDestinoId = s.ProductoId,
                    Precio = s.Precio,
                    CantidadProducto = s.CantidadProducto,
                    PrecioCosto = s.PrecioCosto,
                    AreaId = s.AreaId,
                    AreaSolicitudId = s.AreaSolicitudId,
                    CreadoPorUsuarioId = -1,
                    ModificadoPorUsuarioId = -1,
                    MovimientoId = movimiento.MovimientoId
                }));

            }


            // Guardar los cambios en la base de datos
            await context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdateMovementDetailAmount(int movimientoDetalleId, decimal amount, int userId)
        {
            using var scope = serviceProvider.CreateScope();

            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            var movimientoDetalle = await context.MovimientoDetalle
                .FirstOrDefaultAsync(m => m.MovimientoDetalleId == movimientoDetalleId);

            if (movimientoDetalle == null)
            {
                // El Movimiento no se encontró
                return false;
            }
            movimientoDetalle.ModificadoPorUsuarioId = userId;
            movimientoDetalle.CantidadProducto = amount;

            // Guardar los cambios en la base de datos
            await context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> AddProductToMovementDetails(int movimientoId, Product product, int cajaId, int userId)
        {
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            var config = await context.Configuracion.FirstOrDefaultAsync();
            if (config == null)
            {
                return false;
            }

            // Obtener el usuario logueado de manera segura
            var loggedUser = LoginState.UserLogins.Values.FirstOrDefault(s => s.Caja == cajaId.ToString());
            if (loggedUser == null)
            {
                loggedUser = LoginState.UserLogins.Values.FirstOrDefault();
            }

            if (loggedUser == null)
            {
                return false;
            }

            var turno = loggedUser.Turno;

            var clientMovementDetail = new MovimientoDetalle();

            var prod = productService.GetProductMenuById(cajaId, product.Id);
            if (prod != null)
            {
                clientMovementDetail = new MovimientoDetalle
                {
                    MovimientoId = movimientoId,
                    ProductoId = product.Id,
                    ProductoDestinoId = product.Id,
                    Precio = product.Price,
                    CantidadProducto = 1,
                    PrecioCosto = prod.Costo,
                    AreaId = prod.AreaId,
                    AreaSolicitudId = prod.AreaSolicitudId,
                    CreadoPorUsuarioId = userId,
                    ModificadoPorUsuarioId = userId,
                    EstadoRegistro = (byte)EstadoRegistro.Pendiente
                };
            }
            var movement = await context.Movimiento.Include(s => s.TipoMovimiento).FirstOrDefaultAsync(s => s.MovimientoId == movimientoId);
            if (movement == null)
            {
                return false;
            }
            movement.Impreso = false;

            if (cajaId == 0)
            {
                cajaId = int.Parse(loggedUser.Caja);
            }

            var tipoMov = movement.TipoMovimiento;
            if (tipoMov.AlCosto)
            {
                clientMovementDetail.Precio = clientMovementDetail.PrecioCosto;
            }
            if (!tipoMov.IngresaEfectivo)
            {
                clientMovementDetail.Precio = 0;
            }

            context.MovimientoDetalle.Add(clientMovementDetail);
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

        public async Task<bool> PayMovement(int movimientoId, int userId, int cajaId, CobroModel model, bool Checked)
        {
            using var scope = serviceProvider.CreateScope();

            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            var movimiento = await context.Movimiento
                .Include(s => s.Caja).Include(s => s.TipoMovimiento)
                .Include(s => s.MovimientoDetalle).ThenInclude(md => md.Area)
                .Include(s => s.MovimientoDetalle).ThenInclude(md => md.AreaSolicitud)

                .Include(s => s.MovimientoDetalle).ThenInclude(md => md.Producto)
                .Include(s => s.MovimientoDetalle).ThenInclude(md => md.ProductoDestino)
                .FirstOrDefaultAsync(m => m.MovimientoId == movimientoId);
            var cajaActual = await context.Caja.FirstOrDefaultAsync(s => s.CajaId == cajaId);

            if (movimiento == null)
            {
                // El Movimiento no se encontró
                return false;
            }
            movimiento.Propina = model.Propina;
            movimiento.Descuento = model.Descuento;
            movimiento.Notas = model.Comentarios;

            if (cajaActual.AbrirCajonAutomatico)
            {
                var ticket = new PrintHelper.CreaTicket();
                ticket.AbreCajon(); //abre el cajon
            }
            if (Checked)
                PrintHelper.ImprimirVale(context, movimiento, model.Propina, reImprimir: false, cobrando: true, pagado: model.TotalPagado, vuelto: model.TotalVuelto, tasaConversion: model.TasaConversion, monedaConversion: model.MonedaConvertida);

            movimiento.EstadoRegistro = (byte)EstadoRegistro.Modificado;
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

            context.Movimiento.Remove(movimiento);
            await context.SaveChangesAsync();
            return true;
        }
        public async Task<bool> CancelPendingMovement(int movimientoId, int userId)
        {
            using var scope = serviceProvider.CreateScope();

            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            var movimiento = await context.Movimiento.Where(s => s.EstadoRegistro == (byte)EstadoRegistro.Pendiente).Include(s => s.MovimientoDetalle)
                .FirstOrDefaultAsync(m => m.MovimientoId == movimientoId);

            if (movimiento == null)
            {
                // El Movimiento no se encontró
                return false;
            }

            if (movimiento.MovimientoDetalle.Any(s => s.EstadoRegistro == (byte)EstadoRegistro.Activo))
            {
                movimiento.EstadoRegistro = (byte)EstadoRegistro.Inactivo;
                movimiento.ModificadoPorUsuarioId = userId;
            }
            else
            {
                context.Movimiento.Remove(movimiento);
            }

            //context.Movimiento.Remove(movimiento);
            await context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdateMovementDocument(int movimientoId, UpdateValeModel updateValeModel, int userId)
        {
            using var scope = serviceProvider.CreateScope();

            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            var movimiento = await context.Movimiento.Include(s => s.MovimientoDetalle).ThenInclude(s => s.Producto)
                .FirstOrDefaultAsync(m => m.MovimientoId == movimientoId);


            if (movimiento == null)
            {
                // El Movimiento no se encontró
                return false;
            }

            if (string.IsNullOrEmpty(updateValeModel.Document))
            {
                return false;
            }

            if (updateValeModel.MovementTypeId == 0)
            {
                return false;
            }

            movimiento.ModificadoPorUsuarioId = userId;
            movimiento.Documento = updateValeModel.Document;
            movimiento.Notas = updateValeModel.Notes;
            movimiento.TipoMovimientoId = updateValeModel.MovementTypeId;

            var tipoMov = await context.TipoMovimiento.FirstOrDefaultAsync(s => s.TipoMovimientoId == updateValeModel.MovementTypeId);
            if (tipoMov == null)
            {
                return false;
            }

            if (movimiento.MovimientoDetalle != null && movimiento.MovimientoDetalle.Any())
            {
                foreach (var movementDetail in movimiento.MovimientoDetalle)
                {
                    if (!tipoMov.AlCosto)
                    {
                        movementDetail.Precio = movementDetail.Producto.PrecioVenta;
                    }
                    if (tipoMov.AlCosto)
                    {
                        movementDetail.Precio = movementDetail.PrecioCosto;
                    }
                    if (!tipoMov.IngresaEfectivo)
                    {
                        movementDetail.Precio = 0;
                    }
                }
            }
            await context.SaveChangesAsync();
            return true;

        }

        public async Task<bool> AddEmptyMovement(int cajaId, int userId)
        {
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            var config = await context.Configuracion.FirstOrDefaultAsync();
            if (config == null)
            {
                return false;
            }

            // Obtener el usuario logueado de manera segura
            var loggedUser = LoginState.UserLogins.Values.FirstOrDefault(s => s.Caja == cajaId.ToString() && s.UserId == userId);
            if (loggedUser == null)
            {
                loggedUser = LoginState.UserLogins.Values.FirstOrDefault();
            }

            if (loggedUser == null)
            {
                return false;
            }

            var turno = int.Parse(loggedUser.Turno);

            var clientMovementDetail = new List<MovimientoDetalle>();


            if (cajaId == 0)
            {
                cajaId = int.Parse(loggedUser.Caja);
            }

            var caja = await context.Caja.FirstOrDefaultAsync(s => s.CajaId == cajaId);
            if (caja == null)
            {
                return false;
            }

            var vales = await context.Movimiento.Where(s => s.EstadoRegistro == (byte)EstadoRegistro.Pendiente && s.TipoMovimiento.EnCaja
                    && s.CajaId == cajaId
                    && s.TurnoId == turno
                    && (loggedUser.UserId == 0 || s.CreadoPorUsuarioId == loggedUser.UserId))
                .OrderBy(s => s.Documento).ToListAsync();

            var nroVale = vales.Count + 1;

            var nombreVale = (!string.IsNullOrEmpty(caja.NombreVale) ? caja.NombreVale : "Vale") + " ";

            while (vales.Exists(v => v.Documento == (nombreVale + nroVale)))
            {
                nroVale++;
            }

            var fechaHora = context.Turno.FirstOrDefault(s => s.TurnoId == turno)?.FechaInicio ?? DateTime.Today;
            var sqlDateTime = context.Database.SqlQuery<DateTime>($"SELECT GETDATE();").AsEnumerable().FirstOrDefault();
            fechaHora = new DateTime(fechaHora.Year, fechaHora.Month, fechaHora.Day, sqlDateTime.Hour, sqlDateTime.Minute, sqlDateTime.Second);

            var movement = new Movimiento
            {
                Documento = nombreVale + nroVale,
                Notas = "",
                CajaId = cajaId,
                EnviaId = productService.GetAreaFromCaja(cajaId),
                MovimientoDetalle = clientMovementDetail,
                TurnoId = turno,
                TipoMovimientoId = config.MovimientoVentaId,
                CreadoPorUsuarioId = userId,
                ModificadoPorUsuarioId = userId,
                EstadoRegistro = (byte)EstadoRegistro.Pendiente,
                FechaCreado = fechaHora,
                FechaModificado = fechaHora
            };

            context.Movimiento.Add(movement);
            await context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> RemoveMovementDetail(int movimientoDetalleId, int userId)
        {
            using var scope = serviceProvider.CreateScope();

            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            var movimientoDetalle = await context.MovimientoDetalle.FirstOrDefaultAsync(m => m.MovimientoDetalleId == movimientoDetalleId);

            if (movimientoDetalle == null)
            {
                // El Movimiento no se encontró
                return false;
            }

            var movimento = context.Movimiento.FirstOrDefault(s => s.MovimientoId == movimientoDetalle.MovimientoId);
            if (movimento == null)
            {
                // El Movimiento no se encontró
                return false;
            }

            movimento.ModificadoPorUsuarioId = userId;

            context.MovimientoDetalle.Remove(movimientoDetalle);
            await context.SaveChangesAsync();
            return true;
        }

        private async Task<Movimiento?> ObtenerUltimoMovimientoVenta(ApplicationDbContext dc,
            int cajaActual, int turnoActual)
        {

            return await dc.Movimiento.Where(s => (s.EstadoRegistro == (byte)EstadoRegistro.Activo || s.EstadoRegistro == (byte)EstadoRegistro.Modificado)
                                            && s.TipoMovimiento.EnCaja
                                            && s.CajaId == cajaActual
                                            && s.TurnoId == turnoActual)
                .Include(s => s.Caja).Include(s => s.TipoMovimiento)
                .Include(s => s.MovimientoDetalle).ThenInclude(md => md.Area)
                .Include(s => s.MovimientoDetalle).ThenInclude(md => md.AreaSolicitud)
                .Include(s => s.MovimientoDetalle).ThenInclude(md => md.Producto)
                .Include(s => s.MovimientoDetalle).ThenInclude(md => md.ProductoDestino)
                .OrderByDescending(s => s.FechaModificado).FirstOrDefaultAsync();
        }

        public async Task<bool> ReImprimir(int caja, int turno)
        {
            using var scope = serviceProvider.CreateScope();
            var dc = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var vale = await ObtenerUltimoMovimientoVenta(dc, caja, turno);
            if (vale == null)
                return false;
            PrintHelper.ImprimirVale(dc, vale, vale.Propina, true);
            return true;
        }

        private decimal CalcularPropina(decimal TotalAPagar, Caja CajaInfo)
        {

            var propinaCaja = CajaInfo.PorcientoPropina;
            var Propina = TotalAPagar * propinaCaja / 100;
            //TotalAPagar = TotalAPagar + Propina;
            return Propina;
        }

        public async Task<bool> ImprimirArea(int movimientoId, int cajaId)
        {
            using var scope = serviceProvider.CreateScope();
            var dc = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var valeActual = await dc.Movimiento.Include(s => s.Caja).Include(s => s.TipoMovimiento)
                .Include(s => s.MovimientoDetalle).ThenInclude(md => md.Area)
                .Include(s => s.MovimientoDetalle).ThenInclude(md => md.AreaSolicitud)

                .Include(s => s.MovimientoDetalle).ThenInclude(md => md.Producto)
                .Include(s => s.MovimientoDetalle).ThenInclude(md => md.ProductoDestino)
                .FirstOrDefaultAsync(s => s.MovimientoId == movimientoId);
            var caja = await dc.Caja.FirstOrDefaultAsync(s => s.CajaId == cajaId);


            if (valeActual != null && caja != null)
            {
                var propina = CalcularPropina(valeActual.MovimientoDetalle.Sum(s => s.CantidadProducto * s.Precio), caja);
                valeActual.Propina = propina;
                PrintHelper.ImprimirPorArea(dc, valeActual);
                valeActual.Impreso = true;
                await dc.SaveChangesAsync();
                return true;

            }
            return false;
        }
        public async Task<bool> ImprimirVale(int movimientoId, int cajaId)
        {
            using var scope = serviceProvider.CreateScope();
            var dc = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var valeActual = await dc.Movimiento.Include(s => s.Caja).Include(s => s.TipoMovimiento)
                .Include(s => s.MovimientoDetalle).ThenInclude(md => md.Area)
                .Include(s => s.MovimientoDetalle).ThenInclude(md => md.AreaSolicitud)

                .Include(s => s.MovimientoDetalle).ThenInclude(md => md.Producto)
                .Include(s => s.MovimientoDetalle).ThenInclude(md => md.ProductoDestino)
                .FirstOrDefaultAsync(s => s.MovimientoId == movimientoId);
            var caja = await dc.Caja.FirstOrDefaultAsync(s => s.CajaId == cajaId);
            if (valeActual != null)
            {
                var propina = CalcularPropina(valeActual.MovimientoDetalle.Sum(s => s.CantidadProducto * s.Precio), caja);
                valeActual.Propina = propina;
                //PrintHelper.ImprimirPorArea(dc, valeActual);
                PrintHelper.ImprimirVale(dc, valeActual, valeActual.Propina);
                valeActual.Impreso = true;
                await dc.SaveChangesAsync();
                return true;
            }

            return false;
        }

        public async Task<bool> ProcesarVale(int movementId, int cajaId, int userId, bool Checked)
        {
            using var scope = serviceProvider.CreateScope();

            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            var movimiento = await context.Movimiento
                .Include(s => s.Caja)
                .Include(s => s.TipoMovimiento)
                .FirstOrDefaultAsync(m => m.MovimientoId == movementId);
            var cajaActual = await context.Caja.FirstOrDefaultAsync(s => s.CajaId == cajaId);

            if (movimiento == null)
            {
                // El Movimiento no se encontró
                return false;
            }
            bool procesar = false;

            if (!movimiento.TipoMovimiento.IngresaEfectivo)
            {
                if (Checked)
                    await ImprimirVale(movementId, cajaId);

                procesar = true;
            }

            if (procesar)
            {
                movimiento.EstadoRegistro = (byte)EstadoRegistro.Modificado;
                movimiento.ModificadoPorUsuarioId = userId;
                await context.SaveChangesAsync();

                //Verifico si ha impreso o no los vales de solicitud
                if (!cajaActual.ImprimirAntesDeCobrar) //si no se limita la impresión antes de cobrar
                    return await ImprimirArea(movementId, cajaId); //mando a imprimir los no impresos
            }

            return true;
        }
    }

    public class ClientMovimiento
    {
        public int MovimientoId { get; set; }
        public int TipoMovimientoId { get; set; }

        public int? CajaId { get; set; }

        public string? Documento { get; set; }
        public string? Notas { get; set; }

        public byte EstadoRegistro { get; set; }

        public DateTime FechaCreado { get; set; }
        public bool Impreso { get; set; }
        public List<ClientMovimientoDetalle> MovimientoDetalle { get; set; } = [];

    }

    public class ClientMovimientoDetalle
    {
        public int MovimientoDetalleId { get; set; }
        public int ProductoId { get; set; }
        public int AreaId { get; set; }
        public int AreaSolicitudId { get; set; }
        public string ProductName { get; set; }
        public decimal PrecioCosto { get; set; }
        public decimal Precio { get; set; }

        public decimal CantidadProducto { get; set; }
        public byte EstadoRegistro { get; set; }

    }
}
