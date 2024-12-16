using System;
using System.Collections.Generic;

namespace CajaMenu.Data;

public partial class TipoMovimiento
{
    public int TipoMovimientoId { get; set; }

    public string Nombre { get; set; } = null!;

    public string Abreviatura { get; set; } = null!;

    /// <summary>
    /// 1-Entrada, 2-Salida, 3-Traslados
    /// </summary>
    public byte TipoOperacion { get; set; }

    /// <summary>
    /// Si necesito cobrar
    /// </summary>
    public bool IngresaEfectivo { get; set; }

    /// <summary>
    /// Si el movimiento se realiza a Precio de Costo
    /// </summary>
    public bool AlCosto { get; set; }

    /// <summary>
    /// 1-Área; 2-Cliente/Proveedor
    /// </summary>
    public byte Nomenclador { get; set; }

    /// <summary>
    /// Se agrupa con los demás Tipos que tienen esta característica
    /// </summary>
    public bool Agrupado { get; set; }

    /// <summary>
    /// Sólo se puden Efecturar por la Caja Registradora
    /// </summary>
    public bool EnCaja { get; set; }

    /// <summary>
    /// Pondera el Precio de Costo del Producto
    /// </summary>
    public bool Pondera { get; set; }

    public bool Factura { get; set; }

    /// <summary>
    /// 0-Ninguno, 1-Ingresos, Minoraciones, Costos, Gastos
    /// </summary>
    public byte GrupoEstadoResultado { get; set; }

    /// <summary>
    /// Prefijo para los consecutivos de los movimientos
    /// </summary>
    public string? Prefijo { get; set; }

    public int Color { get; set; }

    /// <summary>
    /// Tipo de movimiento Contrario para cuando se hacen exportaciones e importaciones
    /// </summary>
    public int? MovimientoContrarioId { get; set; }

    /// <summary>
    /// Activo = 1, Borrado = 2, Inactivo = 3, Modificado = 4, Pendiente = 5, NoVisible=6
    /// </summary>
    public byte EstadoRegistro { get; set; }

    public DateTime FechaCreado { get; set; }

    public int CreadoPorUsuarioId { get; set; }

    public DateTime FechaModificado { get; set; }

    public int ModificadoPorUsuarioId { get; set; }

    public byte[] Version { get; set; } = null!;

    public virtual ICollection<Configuracion> ConfiguracionMovimientoVenta { get; set; } = new List<Configuracion>();

    public virtual ICollection<Configuracion> ConfiguracionTipoMovimientoProvision { get; set; } = new List<Configuracion>();

    public virtual ICollection<TipoMovimiento> InverseMovimientoContrario { get; set; } = new List<TipoMovimiento>();

    public virtual ICollection<Movimiento> Movimiento { get; set; } = new List<Movimiento>();

    public virtual TipoMovimiento? MovimientoContrario { get; set; }

    public virtual ICollection<MovimientoFijo> MovimientoFijo { get; set; } = new List<MovimientoFijo>();
}
