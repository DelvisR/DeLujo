using System;
using System.Collections.Generic;

namespace CajaMenu.Data;

public partial class Usuario
{
    public int UsuarioId { get; set; }

    public string NombreCompleto { get; set; } = null!;

    public string NombreUsuario { get; set; } = null!;

    public string Password { get; set; } = null!;

    public string? Direccion { get; set; }

    public string? Telefono { get; set; }

    public string? Correo { get; set; }

    public byte[]? Foto { get; set; }

    public int? UsuarioCargoId { get; set; }

    /// <summary>
    /// Activo = 1, Borrado = 2, Inactivo = 3, Modificado = 4, Pendiente = 5, NoVisible=6
    /// </summary>
    public byte EstadoRegistro { get; set; }

    public DateTime FechaCreado { get; set; }

    public int CreadoPorUsuarioId { get; set; }

    public DateTime FechaModificado { get; set; }

    public int ModificadoPorUsuarioId { get; set; }

    public byte[] Version { get; set; } = null!;

    public virtual ICollection<MovimientoFijo> MovimientoFijo { get; set; } = new List<MovimientoFijo>();

    public virtual UsuarioCargo? UsuarioCargo { get; set; }

    public virtual ICollection<UsuarioRol> UsuarioRol { get; set; } = new List<UsuarioRol>();
}
