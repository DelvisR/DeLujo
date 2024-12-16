using System;
using System.Collections.Generic;

namespace CajaMenu.Data;

public partial class Turno
{
    public int TurnoId { get; set; }

    public string Descripcion { get; set; } = null!;

    public DateTime FechaInicio { get; set; }

    public DateTime? FechaCierre { get; set; }

    /// <summary>
    /// 0
    /// </summary>
    public bool Cerrado { get; set; }

    public string? Cajas { get; set; }

    /// <summary>
    /// Activo = 1, Borrado = 2, Inactivo = 3, Modificado = 4, Pendiente = 5, NoVisible=6
    /// </summary>
    public byte EstadoRegistro { get; set; }

    public DateTime FechaCreado { get; set; }

    public int CreadoPorUsuarioId { get; set; }

    public DateTime FechaModificado { get; set; }

    public int ModificadoPorUsuarioId { get; set; }

    public byte[] Version { get; set; } = null!;

    public virtual ICollection<DeclaracionEfectivo> DeclaracionEfectivo { get; set; } = new List<DeclaracionEfectivo>();

    public virtual ICollection<ExtraccionEfectivo> ExtraccionEfectivo { get; set; } = new List<ExtraccionEfectivo>();

    public virtual ICollection<FondoCambio> FondoCambio { get; set; } = new List<FondoCambio>();

    public virtual ICollection<Ipv> Ipv { get; set; } = new List<Ipv>();

    public virtual ICollection<Movimiento> Movimiento { get; set; } = new List<Movimiento>();

    public virtual ICollection<MovimientoDetalleReal> MovimientoDetalleReal { get; set; } = new List<MovimientoDetalleReal>();

    public virtual ICollection<MovimientoFijo> MovimientoFijo { get; set; } = new List<MovimientoFijo>();
}
