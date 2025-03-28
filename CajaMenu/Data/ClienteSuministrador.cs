using System;
using System.Collections.Generic;

namespace CajaMenu.Data;

public partial class ClienteSuministrador
{
    public int ClienteSuministradorId { get; set; }

    public string Codigo { get; set; } = null!;

    public string Nombre { get; set; } = null!;

    public string? Identificacion { get; set; }

    /// <summary>
    /// 1-Cliente, 2-Suministrador, 3-Ambos
    /// </summary>
    public byte Tipo { get; set; }

    public decimal? CantidadAcumulada { get; set; }

    public string? Direccion { get; set; }

    public string? Telefono { get; set; }

    /// <summary>
    /// Activo = 1, Borrado = 2, Inactivo = 3, Modificado = 4, Pendiente = 5, NoVisible=6
    /// </summary>
    public byte EstadoRegistro { get; set; }

    public DateTime FechaCreado { get; set; }

    public int CreadoPorUsuarioId { get; set; }

    public DateTime FechaModificado { get; set; }

    public int ModificadoPorUsuarioId { get; set; }

    public byte[] Version { get; set; } = null!;

    public virtual ICollection<Movimiento> MovimientoEnviaNavigation { get; set; } = new List<Movimiento>();

    public virtual ICollection<Movimiento> MovimientoRecibeNavigation { get; set; } = new List<Movimiento>();
}
