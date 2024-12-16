using System;
using System.Collections.Generic;

namespace CajaMenu.Data;

public partial class Ipv
{
    public int IpvId { get; set; }

    public int TurnoId { get; set; }

    public string Area { get; set; } = null!;

    public string Categoria { get; set; } = null!;

    public string Nombre { get; set; } = null!;

    public string Codigo { get; set; } = null!;

    public decimal PrecioCosto { get; set; }

    public string Movimiento { get; set; } = null!;

    public decimal Cantidad { get; set; }

    public string Um { get; set; } = null!;

    /// <summary>
    /// Activo = 1, Borrado = 2, Inactivo = 3, Modificado = 4, Pendiente = 5, NoVisible=6
    /// </summary>
    public byte EstadoRegistro { get; set; }

    public DateTime FechaCreado { get; set; }

    public int CreadoPorUsuarioId { get; set; }

    public DateTime FechaModificado { get; set; }

    public int ModificadoPorUsuarioId { get; set; }

    public byte[] Version { get; set; } = null!;

    public virtual Turno Turno { get; set; } = null!;
}
