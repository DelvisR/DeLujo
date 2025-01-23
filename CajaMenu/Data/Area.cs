using System;
using System.Collections.Generic;

namespace CajaMenu.Data;

public partial class Area
{
    public int AreaId { get; set; }

    public string Codigo { get; set; } = null!;

    public string NombreArea { get; set; } = null!;

    public string Abreviatura { get; set; } = null!;

    public string? NombreImpresora { get; set; }

    public string? TamanoPapel { get; set; }

    /// <summary>
    /// Si imprime el vale de solicitud de los productos
    /// </summary>
    public bool ImprimeVale { get; set; }

    /// <summary>
    /// Si el área es comun comparte su inventario con las demás áreas
    /// </summary>
    public bool Comun { get; set; }

    /// <summary>
    /// 1-Interna; 0-Externa
    /// </summary>
    public bool EsInterna { get; set; }

    public bool EsAlmacen { get; set; }

    public int? TipoAreaId { get; set; }

    public string? ConsecutivoFactura { get; set; }

    /// <summary>
    /// Porciento a pagar de salario a los trabajadores según el ingreso o la utilidad
    /// </summary>
    public decimal? PorcientoPagar { get; set; }

    /// <summary>
    /// Si el pago es según los ingresos brutos o utilidad
    /// </summary>
    public byte? PagoIngresoUtilidad { get; set; }

    /// <summary>
    /// Activo = 1, Borrado = 2, Inactivo = 3, Modificado = 4, Pendiente = 5, NoVisible=6
    /// </summary>
    public byte EstadoRegistro { get; set; }

    public DateTime FechaCreado { get; set; }

    public int CreadoPorUsuarioId { get; set; }

    public DateTime FechaModificado { get; set; }

    public int ModificadoPorUsuarioId { get; set; }

    public byte[] Version { get; set; } = null!;

    public virtual ICollection<Caja> Caja { get; set; } = new List<Caja>();

    public virtual ICollection<CartaMenu> CartaMenuArea { get; set; } = new List<CartaMenu>();

    public virtual ICollection<CartaMenu> CartaMenuAreaSolicitud { get; set; } = new List<CartaMenu>();

    public virtual ICollection<Configuracion> Configuracion { get; set; } = new List<Configuracion>();

    public virtual ICollection<Inventario> Inventario { get; set; } = new List<Inventario>();

    public virtual ICollection<MovimientoDetalle> MovimientoDetalleArea { get; set; } = new List<MovimientoDetalle>();

    public virtual ICollection<MovimientoDetalle> MovimientoDetalleAreaSolicitud { get; set; } = new List<MovimientoDetalle>();

    public virtual ICollection<MovimientoDetalleFijo> MovimientoDetalleFijoArea { get; set; } = new List<MovimientoDetalleFijo>();

    public virtual ICollection<MovimientoDetalleFijo> MovimientoDetalleFijoAreaSolicitud { get; set; } = new List<MovimientoDetalleFijo>();

    public virtual ICollection<Movimiento> MovimientoEnvia { get; set; } = new List<Movimiento>();

    public virtual ICollection<MovimientoFijo> MovimientoFijo { get; set; } = new List<MovimientoFijo>();

    public virtual ICollection<Movimiento> MovimientoRecibe { get; set; } = new List<Movimiento>();

    public virtual ICollection<ProductoArea> ProductoAreaArea { get; set; } = new List<ProductoArea>();

    public virtual ICollection<ProductoArea> ProductoAreaAreaSolicitud { get; set; } = new List<ProductoArea>();

    public virtual ICollection<Provision> Provision { get; set; } = new List<Provision>();

    public virtual TipoArea? TipoArea { get; set; }

    public virtual ICollection<Trabajadores> Trabajadores { get; set; } = new List<Trabajadores>();
}
