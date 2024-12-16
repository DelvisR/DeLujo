using System;
using System.Collections.Generic;

namespace CajaMenu.Data;

/// <summary>
/// Especifica los Productos Compuestos a qué Caja se limita su venta
/// </summary>
public partial class ProductoAreaCaja
{
    public int ProductoAreaCajaId { get; set; }

    public int ProductoAreaId { get; set; }

    public int CajaId { get; set; }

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

    public virtual ProductoArea ProductoArea { get; set; } = null!;
}
