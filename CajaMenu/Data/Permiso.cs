using System;
using System.Collections.Generic;

namespace CajaMenu.Data;

/// <summary>
/// Establece los permisos a las opciones del menú de cada Rol
/// </summary>
public partial class Permiso
{
    public int PermisoId { get; set; }

    public int RolId { get; set; }

    public int MenuItemId { get; set; }

    /// <summary>
    /// 1-Lectura, 2-Edición
    /// </summary>
    public byte TipoPermiso { get; set; }

    /// <summary>
    /// Activo = 1, Borrado = 2, Inactivo = 3, Modificado = 4, Pendiente = 5, NoVisible=6
    /// </summary>
    public byte EstadoRegistro { get; set; }

    public DateTime FechaCreado { get; set; }

    public int CreadoPorUsuarioId { get; set; }

    public DateTime FechaModificado { get; set; }

    public int ModificadoPorUsuarioId { get; set; }

    public byte[] Version { get; set; } = null!;

    public virtual MenuItem MenuItem { get; set; } = null!;

    public virtual Rol Rol { get; set; } = null!;
}
