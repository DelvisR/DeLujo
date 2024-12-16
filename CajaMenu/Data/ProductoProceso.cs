using System;
using System.Collections.Generic;

namespace CajaMenu.Data;

public partial class ProductoProceso
{
    public int ProductoProcesoId { get; set; }

    public string Descripcion { get; set; } = null!;

    public int ProductoId { get; set; }

    public int ProductoMermaId { get; set; }

    public decimal PorcientoMerma { get; set; }

    public decimal PorcientoDescongelacion { get; set; }

    public decimal PorcientoOtros { get; set; }

    /// <summary>
    /// Activo = 1, Borrado = 2, Inactivo = 3, Modificado = 4, Pendiente = 5, NoVisible=6
    /// </summary>
    public byte EstadoRegistro { get; set; }

    public DateTime FechaCreado { get; set; }

    public int CreadoPorUsuarioId { get; set; }

    public DateTime FechaModificado { get; set; }

    public int ModificadoPorUsuarioId { get; set; }

    public byte[] Version { get; set; } = null!;

    public virtual ICollection<Movimiento> Movimiento { get; set; } = new List<Movimiento>();

    public virtual Producto Producto { get; set; } = null!;

    public virtual Producto ProductoMerma { get; set; } = null!;
}
