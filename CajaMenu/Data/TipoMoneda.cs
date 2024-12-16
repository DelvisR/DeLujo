using System;
using System.Collections.Generic;

namespace CajaMenu.Data;

public partial class TipoMoneda
{
    public int TipoMonedaId { get; set; }

    public string Nombre { get; set; } = null!;

    public string Abreviatura { get; set; } = null!;

    public bool Foranea { get; set; }

    /// <summary>
    /// Índice de Conversión con respecto a la Moneda Base
    /// </summary>
    public decimal IndiceConversion { get; set; }

    /// <summary>
    /// Fondo para Cambio predeterminado de dicha moneda
    /// </summary>
    public decimal FondoCambio { get; set; }

    /// <summary>
    /// Activo = 1, Borrado = 2, Inactivo = 3, Modificado = 4, Pendiente = 5, NoVisible=6
    /// </summary>
    public byte EstadoRegistro { get; set; }

    public DateTime FechaCreado { get; set; }

    public int CreadoPorUsuarioId { get; set; }

    public DateTime FechaModificado { get; set; }

    public int ModificadoPorUsuarioId { get; set; }

    public byte[] Version { get; set; } = null!;

    public virtual ICollection<Configuracion> Configuracion { get; set; } = new List<Configuracion>();

    public virtual ICollection<ExtraccionEfectivo> ExtraccionEfectivo { get; set; } = new List<ExtraccionEfectivo>();

    public virtual ICollection<FondoCambio> FondoCambioNavigation { get; set; } = new List<FondoCambio>();

    public virtual ICollection<MonedaBilleteMenudo> MonedaBilleteMenudo { get; set; } = new List<MonedaBilleteMenudo>();
}
