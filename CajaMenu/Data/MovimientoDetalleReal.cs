using System;
using System.Collections.Generic;

namespace CajaMenu.Data;

public partial class MovimientoDetalleReal
{
    public int Id { get; set; }

    public int? PadreId { get; set; }

    public string TipoMovimiento { get; set; } = null!;

    public string Operacion { get; set; } = null!;

    public bool Agrupado { get; set; }

    public int TurnoId { get; set; }

    public string Turno { get; set; } = null!;

    public bool TurnoCerrado { get; set; }

    public string? Caja { get; set; }

    public int MovimientoId { get; set; }

    public string NoMovimiento { get; set; } = null!;

    public string? NoVale { get; set; }

    public string? Documento { get; set; }

    public int AreaId { get; set; }

    public string Area { get; set; } = null!;

    public int EnviaId { get; set; }

    public string? Envia { get; set; }

    public int RecibeId { get; set; }

    public string? Recibe { get; set; }

    public DateTime FechaMovimiento { get; set; }

    public string Categoria { get; set; } = null!;

    public int ProductoId { get; set; }

    public string Producto { get; set; } = null!;

    public string Nombre { get; set; } = null!;

    public string Um { get; set; } = null!;

    public decimal Cantidad { get; set; }

    public decimal Costo { get; set; }

    public decimal Precio { get; set; }

    public bool NoInventariado { get; set; }

    public string Usuario { get; set; } = null!;

    /// <summary>
    /// Activo = 1, Borrado = 2, Inactivo = 3, Modificado = 4, Pendiente = 5, NoVisible=6
    /// </summary>
    public byte EstadoRegistro { get; set; }

    public DateTime FechaCreado { get; set; }

    public int CreadoPorUsuarioId { get; set; }

    public DateTime FechaModificado { get; set; }

    public int ModificadoPorUsuarioId { get; set; }

    public byte[] Version { get; set; } = null!;

    public virtual ICollection<MovimientoDetalleReal> InversePadre { get; set; } = new List<MovimientoDetalleReal>();

    public virtual MovimientoDetalleReal? Padre { get; set; }

    public virtual Turno TurnoNavigation { get; set; } = null!;
}
