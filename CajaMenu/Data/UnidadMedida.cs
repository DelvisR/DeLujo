using System;
using System.Collections.Generic;

namespace CajaMenu.Data;

public partial class UnidadMedida
{
    public int UnidadMedidaId { get; set; }

    public string Nombre { get; set; } = null!;

    public string Abreviatura { get; set; } = null!;

    /// <summary>
    /// Activo = 1, Borrado = 2, Inactivo = 3, Modificado = 4, Pendiente = 5, NoVisible=6
    /// </summary>
    public byte EstadoRegistro { get; set; }

    public DateTime FechaCreado { get; set; }

    public int CreadoPorUsuarioId { get; set; }

    public DateTime FechaModificado { get; set; }

    public int ModificadoPorUsuarioId { get; set; }

    public byte[] Version { get; set; } = null!;

    public virtual ICollection<Producto> Producto { get; set; } = new List<Producto>();

    public virtual ICollection<ProductoConformador> ProductoConformador { get; set; } = new List<ProductoConformador>();
}
