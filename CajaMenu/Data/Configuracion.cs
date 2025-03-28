using System;
using System.Collections.Generic;

namespace CajaMenu.Data;

public partial class Configuracion
{
    public int ConfiguracionId { get; set; }

    public int? AreaId { get; set; }

    public string NombreCentro { get; set; } = null!;

    public string? Lema { get; set; }

    public byte[]? Logo { get; set; }

    public string? Direccion { get; set; }

    public string? Telefono { get; set; }

    public bool NivelSuperior { get; set; }

    /// <summary>
    /// Moneda Base de los Inventarios, precios, etc
    /// </summary>
    public int MonedaBaseId { get; set; }

    public bool GenerarCodigoProducto { get; set; }

    public int MovimientoVentaId { get; set; }

    public bool PermitirMovimientoNegativo { get; set; }

    public bool SobreGiraInventario { get; set; }

    public bool BloquearFondoCambioSiMovimiento { get; set; }

    public bool ProcesarMovimientoAlMomento { get; set; }

    /// <summary>
    /// Si se permite modificar la fecha del movimiento cuando se está realizando o se fija a la fecha de inicio del turno (por defecto)
    /// </summary>
    public bool ModificarFechaMovimiento { get; set; }

    /// <summary>
    /// 0-Por Defecto, 1-Superior, 2-Superior Múltiplo Cercano a 0.05, 3-Inferior, 4-Inferior Múltiplo Cercano a 0.05
    /// </summary>
    public byte RedondearEfectivo { get; set; }

    /// <summary>
    /// 0-Por Defecto, 1-Superior, 2-Superior Múltiplo Cercano a 0.05, 3-Inferior, 4-Inferior Múltiplo Cercano a 0.05
    /// </summary>
    public byte RedondearPropina { get; set; }

    /// <summary>
    /// 0-Por Defecto, 1-Superior, 2-Superior Múltiplo Cercano a 0.05, 3-Inferior, 4-Inferior Múltiplo Cercano a 0.05
    /// </summary>
    public byte RedondearOtraMoneda { get; set; }

    /// <summary>
    /// 0-Por Defecto, 1-Superior, 2-Superior Múltiplo Cercano a 0.05, 3-Inferior, 4-Inferior Múltiplo Cercano a 0.05
    /// </summary>
    public byte RedondearVuelto { get; set; }

    public string NombreRecargo { get; set; } = null!;

    public string? PieVale { get; set; }

    /// <summary>
    /// Imprime o no el No del Vale en el Ticket del Cliente o de Solicitud
    /// </summary>
    public bool ImprimirNoValeEnTicket { get; set; }

    /// <summary>
    /// Si es Sí, las impresiones se basan en las impresoras conectadas al Servidor donde corre el Sistema. Si es Web al server de IIS.  Se recomienda entonces poner los nombres de las impresoras con caminos de red. Ej. \\NombrePC\NombreImpresoraCompratida o usando el IP de la PC.
    /// </summary>
    public bool UsarImpresoraEnServer { get; set; }

    public byte CaracteresPorRenglon { get; set; }

    public byte[]? LogoTicket { get; set; }

    public string CaminoSalva { get; set; } = null!;

    public byte TiempoReposicionInventario { get; set; }

    public int? TipoMovimientoProvisionId { get; set; }

    public int ConsecutivoMovimientoPendiente { get; set; }

    public string? FacturaEncabezado { get; set; }

    public string? FacturaDireccion { get; set; }

    public string? FacturaCuentaBancariaNombre { get; set; }

    public string? FacturaCuentaBancariaNumero { get; set; }

    public string? FacturaTelefono { get; set; }

    public string? FacturaNit { get; set; }

    public string? FacturaOtros { get; set; }

    public bool FacturaModeloBasico { get; set; }

    /// <summary>
    /// Activo = 1, Borrado = 2, Inactivo = 3, Modificado = 4, Pendiente = 5, NoVisible=6
    /// </summary>
    public byte EstadoRegistro { get; set; }

    public DateTime FechaCreado { get; set; }

    public int CreadoPorUsuarioId { get; set; }

    public DateTime FechaModificado { get; set; }

    public int ModificadoPorUsuarioId { get; set; }

    public byte[] Version { get; set; } = null!;

    public virtual Area? Area { get; set; }

    public virtual TipoMoneda MonedaBase { get; set; } = null!;

    public virtual TipoMovimiento MovimientoVenta { get; set; } = null!;

    public virtual TipoMovimiento? TipoMovimientoProvision { get; set; }
}
