using System;
using System.Collections.Generic;

namespace CajaMenu.Data;

public partial class ExtraccionEfectivo
{
    public int ExtraccionEfectivoId { get; set; }

    public int CajaId { get; set; }

    public int TurnoId { get; set; }

    public int TipoMonedaId { get; set; }

    public decimal Valor { get; set; }

    public string? Nota { get; set; }

    /// <summary>
    /// Activo = 1, Borrado = 2, Inactivo = 3, Modificado = 4, Pendiente = 5, NoVisible=6
    /// </summary>
    public byte EstadoRegistro { get; set; }

    public DateTime FechaCreado { get; set; }

    public int CreadoPorUsuarioId { get; set; }

    public DateTime FechaModificado { get; set; }

    public int ModificadoPorUsuarioId { get; set; }

    public byte[] Version { get; set; } = null!;

    public virtual Caja Caja { get; set; } = null!;

    public virtual TipoMoneda TipoMoneda { get; set; } = null!;

    public virtual Turno Turno { get; set; } = null!;
}
