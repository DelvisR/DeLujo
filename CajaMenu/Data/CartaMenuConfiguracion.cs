using System;
using System.Collections.Generic;

namespace CajaMenu.Data;

public partial class CartaMenuConfiguracion
{
    public int CartaMenuConfId { get; set; }

    public int CajaId { get; set; }

    public byte[]? Imagen { get; set; }

    public string Titulo { get; set; } = null!;

    public string? SubTitulo { get; set; }

    public string? Siguenos { get; set; }

    public string? Horario { get; set; }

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

    public virtual Caja Caja { get; set; } = null!;
}
