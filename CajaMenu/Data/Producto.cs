using System;
using System.Collections.Generic;

namespace CajaMenu.Data;

public partial class Producto
{
    public int ProductoId { get; set; }

    public int CategoriaId { get; set; }

    public string Codigo { get; set; } = null!;

    public string Nombre { get; set; } = null!;

    public string Abreviatura { get; set; } = null!;

    public string? Descripcion { get; set; }

    public int UnidadMedidaId { get; set; }

    public decimal PrecioCosto { get; set; }

    public decimal PrecioVenta { get; set; }

    /// <summary>
    /// Si el precio está topado y no se puede modificar
    /// </summary>
    public bool Topado { get; set; }

    public bool NoInventariado { get; set; }

    public bool ParaLaVenta { get; set; }

    public bool MuestraTeclaCaliente { get; set; }

    public byte[]? Imagen { get; set; }

    /// <summary>
    /// Activo = 1, Borrado = 2, Inactivo = 3, Modificado = 4, Pendiente = 5, NoVisible=6
    /// </summary>
    public byte EstadoRegistro { get; set; }

    public DateTime FechaCreado { get; set; }

    public int CreadoPorUsuarioId { get; set; }

    public DateTime FechaModificado { get; set; }

    public int ModificadoPorUsuarioId { get; set; }

    public byte[] Version { get; set; } = null!;

    public virtual ICollection<CartaMenu> CartaMenu { get; set; } = new List<CartaMenu>();

    public virtual Categoria Categoria { get; set; } = null!;

    public virtual ICollection<Inventario> Inventario { get; set; } = new List<Inventario>();

    public virtual ICollection<MovimientoDetalleFijo> MovimientoDetalleFijoProducto { get; set; } = new List<MovimientoDetalleFijo>();

    public virtual ICollection<MovimientoDetalleFijo> MovimientoDetalleFijoProductoDestino { get; set; } = new List<MovimientoDetalleFijo>();

    public virtual ICollection<MovimientoDetalle> MovimientoDetalleProducto { get; set; } = new List<MovimientoDetalle>();

    public virtual ICollection<MovimientoDetalle> MovimientoDetalleProductoDestino { get; set; } = new List<MovimientoDetalle>();

    public virtual ICollection<ProductoArea> ProductoArea { get; set; } = new List<ProductoArea>();

    public virtual ICollection<ProductoConformador> ProductoConformadorComponente { get; set; } = new List<ProductoConformador>();

    public virtual ICollection<ProductoConformador> ProductoConformadorProducto { get; set; } = new List<ProductoConformador>();

    public virtual ICollection<ProductoProceso> ProductoProcesoProducto { get; set; } = new List<ProductoProceso>();

    public virtual ICollection<ProductoProceso> ProductoProcesoProductoMerma { get; set; } = new List<ProductoProceso>();

    public virtual ICollection<Provision> Provision { get; set; } = new List<Provision>();

    public virtual UnidadMedida UnidadMedida { get; set; } = null!;
}
