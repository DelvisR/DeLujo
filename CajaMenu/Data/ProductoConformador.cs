using System;
using System.Collections.Generic;

namespace CajaMenu.Data;

public partial class ProductoConformador
{
    public int ProductoConformadorId { get; set; }

    public int ProductoId { get; set; }

    public int ComponenteId { get; set; }

    public decimal Cantidad { get; set; }

    public int UnidadMedidaId { get; set; }

    /// <summary>
    /// Activo = 1, Borrado = 2, Inactivo = 3, Modificado = 4, Pendiente = 5, NoVisible=6
    /// </summary>
    public byte EstadoRegistro { get; set; }

    public DateTime FechaCreado { get; set; }

    public int CreadoPorUsuarioId { get; set; }

    public DateTime FechaModificado { get; set; }

    public int ModificadoPorUsuarioId { get; set; }

    public byte[] Version { get; set; } = null!;

    public virtual Producto Componente { get; set; } = null!;

    public virtual Producto Producto { get; set; } = null!;

    public virtual UnidadMedida UnidadMedida { get; set; } = null!;
}
