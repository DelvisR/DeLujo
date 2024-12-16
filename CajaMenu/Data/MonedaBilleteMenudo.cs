using System;
using System.Collections.Generic;

namespace CajaMenu.Data;

public partial class MonedaBilleteMenudo
{
    public int MonedaBilleteMenudoId { get; set; }

    public int TipoMonedaId { get; set; }

    public int TipoBilleteMenudoId { get; set; }

    /// <summary>
    /// Activo = 1, Borrado = 2, Inactivo = 3, Modificado = 4, Pendiente = 5, NoVisible=6
    /// </summary>
    public byte EstadoRegistro { get; set; }

    public DateTime FechaCreado { get; set; }

    public int CreadoPorUsuarioId { get; set; }

    public DateTime FechaModificado { get; set; }

    public int ModificadoPorUsuarioId { get; set; }

    public byte[] Version { get; set; } = null!;

    public virtual ICollection<DeclaracionEfectivo> DeclaracionEfectivo { get; set; } = new List<DeclaracionEfectivo>();

    public virtual TipoBilleteMenudo TipoBilleteMenudo { get; set; } = null!;

    public virtual TipoMoneda TipoMoneda { get; set; } = null!;
}
