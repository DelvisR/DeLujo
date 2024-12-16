using CajaMenu.Data;
using Microsoft.EntityFrameworkCore;

namespace CajaMenu.Services;

public interface IProductService
{
    List<string> GetCategories();
    List<Product> GetProducts();
    Product GetProductById(int id);
}

public class ProductService : IProductService
{
    private const int CajaId = 1;

    private readonly ApplicationDbContext _context;

    private List<ProductosParaVenta> _product = [];

    public ProductService(ApplicationDbContext context)
    {
        _context = context;

        GetProductsForSale();
    }

    private void GetProductsForSale()
    {
        var cash = _context.Caja.Include(s => s.Area).FirstOrDefault(s => s.CajaId == CajaId);

        if (cash != null)
        {
            var inventariados = _context.Inventario
                .Where(s => (s.AreaId == cash.AreaId || (cash.InventarioDeAreasComunes && s.Area.Comun))
                            && s.Producto.ParaLaVenta && s.Producto.EstadoRegistro == (byte)Estados.Activo
                            && (cash.SobreGiraInventario || s.Cantidad > 0)).OrderByDescending(s => s.Cantidad)
                .Include(s => s.Producto).ThenInclude(s => s.Categoria)
                .Select(s => new ProductosParaVenta
                { Area = s.Area, AreaSolicitud = s.Area, Producto = s.Producto, Costo = s.Producto.PrecioCosto })
                .ToList();

            var compuestos = _context.ProductoArea.Where(s =>
                    (s.AreaId == cash.AreaId || (cash.InventarioDeAreasComunes && s.Area.Comun))
                    && (!s.ProductoAreaCaja.Any() || s.ProductoAreaCaja.Any(c => c.CajaId == cash.CajaId))
                    && s.Producto.ParaLaVenta && s.Producto.EstadoRegistro == (byte)Estados.Activo)
                .Include(s => s.Area).Include(s => s.AreaSolicitud)
                .Include(s => s.Producto).ThenInclude(s => s.Categoria)
                .ToList()
                .Where(s => (cash.SobreGiraInventario || s.CantidadSegunComponentes(_context) > 0)
                            && !inventariados.Exists(i =>
                                i.Producto.ProductoId == s.ProductoId && i.Area.AreaId == s.AreaId))
                .Select(s => new ProductosParaVenta
                { Area = s.Area, AreaSolicitud = s.AreaSolicitud, Producto = s.Producto, Costo = s.CostoSegunComponentes(_context) })
                .ToList();

            var noInventariados = _context.Producto
                .Where(s => s.ParaLaVenta && s.EstadoRegistro == (byte)Estados.Activo
                                          && s.NoInventariado && !s.ProductoArea.Any())
                .Include(s => s.Categoria)
                .Select(s => new ProductosParaVenta
                { Area = cash.Area, AreaSolicitud = cash.Area, Producto = s, Costo = s.PrecioCosto }).ToList();

            _product = inventariados.Union(compuestos).Union(noInventariados).ToList();
        }
    }

    public List<string> GetCategories() => _product.Select(s => s.Producto.Categoria.Nombre).Distinct().ToList();

    public Product GetProductById(int id)
    {
        var pv = _product.FirstOrDefault(p => p.Producto.ProductoId == id);
        return new Product
        {
            Id = pv.Producto.ProductoId,
            Name = pv.Producto.Nombre,
            Category = pv.Producto.Categoria.Nombre,
            Description = pv.Producto.Descripcion,
            Price = pv.Producto.PrecioVenta
        };
    }

    public List<Product> GetProducts()
    {
        return _product.Select(pv => new Product
        {
            Id = pv.Producto.ProductoId,
            Name = pv.Producto.Nombre,
            Category = pv.Producto.Categoria.Nombre,
            Description = pv.Producto.Descripcion,
            Price = pv.Producto.PrecioVenta

        }).ToList();
    }
}