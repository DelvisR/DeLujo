namespace CajaMenu.Data;

public struct ProductosParaVenta
{
    public Area Area { get; set; }
    public Area AreaSolicitud { get; set; }
    public Producto Producto { get; set; }
    public decimal Costo { get; set; }
}

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; }
    public decimal Price { get; set; }
    public string? Description { get; set; }
    public int CategoryId { get; set; }
    public string Category { get; set; }

    public string Image { get; set; }
}