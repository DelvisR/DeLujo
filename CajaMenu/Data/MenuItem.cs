using System;
using System.Collections.Generic;

namespace CajaMenu.Data;

public partial class MenuItem
{
    public int MenuItemId { get; set; }

    public int? PadreId { get; set; }

    public string NombreMenu { get; set; } = null!;

    public string Descripcion { get; set; } = null!;

    public short Orden { get; set; }

    public byte[]? Imagen { get; set; }

    public string? Pantalla { get; set; }

    /// <summary>
    /// Si el Contructor de la pantalla tiene un parámetro de entrada se pueden especificar aqui
    /// </summary>
    public string? Parametro { get; set; }

    public bool EsInforme { get; set; }

    public bool NecesitaCaja { get; set; }

    /// <summary>
    /// 0-Nada, 1-Necesita Apertura, 2-Necesita Cierre
    /// </summary>
    public byte AperturaCierre { get; set; }

    public bool Modal { get; set; }

    public bool Centralizado { get; set; }

    /// <summary>
    /// Activo = 1, Borrado = 2, Inactivo = 3, Modificado = 4, Pendiente = 5, NoVisible=6
    /// </summary>
    public byte EstadoRegistro { get; set; }

    public DateTime FechaCreado { get; set; }

    public int CreadoPorUsuarioId { get; set; }

    public DateTime FechaModificado { get; set; }

    public int ModificadoPorUsuarioId { get; set; }

    public byte[] Version { get; set; } = null!;

    public virtual ICollection<MenuItem> InversePadre { get; set; } = new List<MenuItem>();

    public virtual MenuItem? Padre { get; set; }

    public virtual ICollection<Permiso> Permiso { get; set; } = new List<Permiso>();
}
