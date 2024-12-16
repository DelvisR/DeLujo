using System;
using System.Collections.Generic;

namespace CajaMenu.Data;

public partial class MovimientoDetalleFijo
{
    public int MovimientoDetalleFijoId { get; set; }

    public int MovimientoFijoId { get; set; }

    public int AreaId { get; set; }

    public int AreaSolicitudId { get; set; }

    public int ProductoId { get; set; }

    public int ProductoDestinoId { get; set; }

    public decimal PrecioCosto { get; set; }

    public decimal PrecioCostoAnterior { get; set; }

    public decimal Precio { get; set; }

    public decimal CantidadProducto { get; set; }

    /// <summary>
    /// Canridad que existe en el inventario al agregar dicho renglón
    /// </summary>
    public decimal CantidadInventario { get; set; }

    /// <summary>
    /// Cantidad de unidades que se empacan para llevar
    /// </summary>
    public decimal CantidadEmpaque { get; set; }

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

    public virtual MovimientoFijo MovimientoFijo { get; set; } = null!;

    public virtual Producto Producto { get; set; } = null!;

    public virtual Producto ProductoDestino { get; set; } = null!;
}
