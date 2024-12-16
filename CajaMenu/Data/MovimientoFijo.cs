using System;
using System.Collections.Generic;

namespace CajaMenu.Data;

public partial class MovimientoFijo
{
    public int MovimientoFijoId { get; set; }

    public int? CajaId { get; set; }

    public int TurnoId { get; set; }

    public int TipoMovimientoId { get; set; }

    public string NoMovimiento { get; set; } = null!;

    /// <summary>
    /// Nro Consecutivo del Vale por Caja
    /// </summary>
    public string? NoVale { get; set; }

    public string? Documento { get; set; }

    public DateTime FechaMovimiento { get; set; }

    public int EnviaId { get; set; }

    public int RecibeId { get; set; }

    public string? Notas { get; set; }

    public decimal Propina { get; set; }

    public decimal Descuento { get; set; }

    public int? ProductoProcesoId { get; set; }

    public decimal? Cantidad { get; set; }

    /// <summary>
    /// Activo = 1, Borrado = 2, Inactivo = 3, Modificado = 4, Pendiente = 5, NoVisible=6
    /// </summary>
    public byte EstadoRegistro { get; set; }

    public DateTime FechaCreado { get; set; }

    public int CreadoPorUsuarioId { get; set; }

    public DateTime FechaModificado { get; set; }

    public int ModificadoPorUsuarioId { get; set; }

    public byte[] Version { get; set; } = null!;

    public virtual Caja? Caja { get; set; }

    public virtual Usuario ModificadoPorUsuario { get; set; } = null!;

    public virtual ICollection<MovimientoDetalleFijo> MovimientoDetalleFijo { get; set; } = new List<MovimientoDetalleFijo>();

    public virtual Area Recibe { get; set; } = null!;

    public virtual TipoMovimiento TipoMovimiento { get; set; } = null!;

    public virtual Turno Turno { get; set; } = null!;
}
