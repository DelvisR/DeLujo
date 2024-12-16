using System;
using System.Collections.Generic;

namespace CajaMenu.Data;

public partial class Rol
{
    public int RolId { get; set; }

    public string Nombre { get; set; } = null!;

    public string? Descripcion { get; set; }

    /// <summary>
    /// Activo = 1, Borrado = 2, Inactivo = 3, Modificado = 4, Pendiente = 5, NoVisible=6
    /// </summary>
    public byte EstadoRegistro { get; set; }

    public DateTime FechaCreado { get; set; }

    public int CreadoPorUsuarioId { get; set; }

    public DateTime FechaModificado { get; set; }

    public int ModificadoPorUsuarioId { get; set; }

    public byte[] Version { get; set; } = null!;

    public virtual ICollection<Permiso> Permiso { get; set; } = new List<Permiso>();

    public virtual ICollection<UsuarioRol> UsuarioRol { get; set; } = new List<UsuarioRol>();
}
