using System;
using System.Collections.Generic;

namespace CajaMenu.Data;

public partial class CartaMenu
{
    public int CartaMenuId { get; set; }

    public int CajaId { get; set; }

    public int AreaId { get; set; }

    public int AreaSolicitudId { get; set; }

    public int ProductoId { get; set; }

    public decimal Costo { get; set; }

    public bool TieneExistencia { get; set; }

    public bool Mostrar { get; set; }

    /// <summary>
    /// Activo = 1, Borrado = 2, Inactivo = 3, Modificado = 4, Pendiente = 5, NoVisible=6
    /// </summary>
    public byte EstadoRegistro { get; set; }

    public DateTime FechaCreado { get; set; }

    public int CreadoPorUsuarioId { get; set; }

    public DateTime FechaModificado { get; set; }

    public int ModificadoPorUsuarioId { get; set; }

    public byte[] Version { get; set; } = null!;

    public virtual Area Area { get; set; } = null!;

    public virtual Area AreaSolicitud { get; set; } = null!;

    public virtual Caja Caja { get; set; } = null!;

    public virtual Producto Producto { get; set; } = null!;
}
