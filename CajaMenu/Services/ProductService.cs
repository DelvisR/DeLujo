using CajaMenu.Crosscutting;
using CajaMenu.Data;
using CajaMenu.Models;
using Microsoft.EntityFrameworkCore;

namespace CajaMenu.Services;

public interface IProductService
{
    List<string> GetCategories(int cajaId);
    string GetCategoryImagenById(int cajaId, int id);
    List<Product> GetProducts(int cajaId);
    Product? GetProductById(int cajaId, int id);
    CartaMenu? GetProductMenuById(int cajaId, int id);
    string GetProductImagenById(int cajaId, int id);
    decimal GetServicePercent(int cajaId);
    int GetAreaFromCaja(int cajaId);
    void RefreshMenuData(int cajaId);
}

public class ProductService(IServiceProvider serviceProvider) : IProductService
{
    private List<CartaMenu> _product = [];
    const string DefaultImage = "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";

    private void GetMenuData(int cajaId)
    {
        _product.RemoveAll(s => s.CajaId == cajaId);

        using var scope = serviceProvider.CreateScope();

        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        var caja = context.Caja.Include(s => s.Area).FirstOrDefault(s => s.CajaId == cajaId);

        if (caja != null)
        {
            _product = context.CartaMenu.Where(s => s.CajaId == cajaId && s.Mostrar)
                .Include(s => s.Producto).ThenInclude(s => s.Categoria).Include(s => s.Caja).Include(s => s.Area).ToList();
        }
    }

    public List<string> GetCategories(int cajaId)
    {
        if (!_product.Any())
            GetMenuData(cajaId);

        return _product.Select(s => s.Producto.Categoria.Nombre).Distinct().ToList();
    }

    public string GetCategoryImagenById(int cajaId, int id)
    {
        var prod = _product.FirstOrDefault(p => p.CajaId == cajaId && p.Producto.ProductoId == id);

        return prod?.Producto.Categoria.Imagen == null ? DefaultImage : Convert.ToBase64String(prod.Producto.Categoria.Imagen);
    }

    public List<Product> GetProducts(int cajaId)
    {
        if (!_product.Any())
            GetMenuData(cajaId);

        return _product.Select(s => new Product
        {
            Id = s.Producto.ProductoId,
            Name = s.Producto.Nombre,
            CategoryId = s.Producto.CategoriaId,
            Category = s.Producto.Categoria.Nombre,
            Description = s.Producto.Descripcion,
            Price = s.Producto.Topado ? s.Producto.PrecioVenta : s.Producto.PrecioVenta + Convert.ToDecimal(s.Producto.PrecioVenta * s.Area.PorcientoPagar / 100).Round((byte)TipoRedondeo.Superior),
            //Price = s.Producto.PrecioVenta

        }).ToList();
    }

    public Product? GetProductById(int cajaId, int id)
    {
        var pv = _product.FirstOrDefault(p => p.CajaId == cajaId && p.Producto.ProductoId == id);
        if (pv != null)
            return new Product
            {
                Id = pv.Producto.ProductoId,
                Name = pv.Producto.Nombre,
                CategoryId = pv.Producto.CategoriaId,
                Category = pv.Producto.Categoria.Nombre,
                Description = pv.Producto.Descripcion,
                // Price = pv.Producto.PrecioVenta,
                Price = pv.Producto.Topado ? pv.Producto.PrecioVenta : pv.Producto.PrecioVenta + Convert.ToDecimal(pv.Producto.PrecioVenta * pv.Area.PorcientoPagar / 100).Round((byte)TipoRedondeo.Superior),
                Image = pv.Producto.Imagen != null ? Convert.ToBase64String(pv.Producto.Imagen) : DefaultImage
            };
        return null;
    }

    public CartaMenu? GetProductMenuById(int cajaId, int id)
    {
        return _product.FirstOrDefault(p => p.CajaId == cajaId && p.ProductoId == id);
    }

    public string GetProductImagenById(int cajaId, int id)
    {
        var prod = _product.FirstOrDefault(p => p.CajaId == cajaId && p.Producto.ProductoId == id);

        return prod?.Producto.Imagen != null ? Convert.ToBase64String(prod.Producto.Imagen) : DefaultImage;

        //return prod?.Producto.Imagen != null
        //    ? Convert.ToBase64String(prod.Producto.Imagen)
        //    : prod?.Producto.Categoria.Imagen != null
        //        ? Convert.ToBase64String(prod.Producto.Categoria.Imagen)
        //        : DefaultImage;
    }


    public decimal GetServicePercent(int cajaId)
    {
        Caja? caja;

        if (_product.Any())
        {
            caja = _product.FirstOrDefault(s => s.CajaId == cajaId)?.Caja;
        }
        else
        {
            using var scope = serviceProvider.CreateScope();

            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            caja = context.Caja.FirstOrDefault(s => s.CajaId == cajaId);
        }

        return caja?.PorcientoPropina ?? 0;
    }

    public int GetAreaFromCaja(int cajaId)
    {
        var anyProduct = _product.FirstOrDefault(s => s.CajaId == cajaId);

        return anyProduct?.Caja.AreaId ?? 0;
    }

    public void RefreshMenuData(int cajaId)
    {
        GetMenuData(cajaId);
    }
}