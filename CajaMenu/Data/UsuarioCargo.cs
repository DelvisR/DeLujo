using System;
using System.Collections.Generic;

namespace CajaMenu.Data;

public partial class UsuarioCargo
{
    public int UsuarioCargoId { get; set; }

    public string Codigo { get; set; } = null!;

    public string NombreCargo { get; set; } = null!;

    /// <summary>
    /// Activo = 1, Borrado = 2, Inactivo = 3, Modificado = 4, Pendiente = 5, NoVisible=6
    /// </summary>
    public byte EstadoRegistro { get; set; }

    public DateTime FechaCreado { get; set; }

    public int CreadoPorUsuarioId { get; set; }

    public DateTime FechaModificado { get; set; }

    public int ModificadoPorUsuarioId { get; set; }

    public byte[] Version { get; set; } = null!;

    public virtual ICollection<Trabajadores> Trabajadores { get; set; } = new List<Trabajadores>();

    public virtual ICollection<Usuario> Usuario { get; set; } = new List<Usuario>();
}
