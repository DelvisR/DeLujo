using System;
using System.Collections.Generic;

namespace CajaMenu.Data;

public partial class Caja
{
    public int CajaId { get; set; }

    public byte NoCaja { get; set; }

    public string Descripcion { get; set; } = null!;

    /// <summary>
    /// Área principal de la caja
    /// </summary>
    public int AreaId { get; set; }

    public string? NombreVale { get; set; }

    /// <summary>
    /// Si imprime el vale por defecto o no
    /// </summary>
    public bool ImprimeVale { get; set; }

    /// <summary>
    /// Se detallan todos los productos en el orden que se entran. Si falso se resumen las cantidades de los productos
    /// </summary>
    public bool ValeDetallado { get; set; }

    public string? ImpresoraVale { get; set; }

    public decimal PorcientoPropina { get; set; }

    public bool SobreGiraInventario { get; set; }

    /// <summary>
    /// Se habilita la posibilidad de definir las cantidades del producto para llevar (para empaquetarlo) 
    /// </summary>
    public bool PermiteLlevar { get; set; }

    /// <summary>
    /// Se activa si desea obligar que el cajero imprima las Solicitudes al área antes de cobrar
    /// </summary>
    public bool ImprimirAntesDeCobrar { get; set; }

    /// <summary>
    /// Cuando se imprime en vale al Cliente, si se muestra o no el importe a cobrar convertido en otras monedas
    /// </summary>
    public bool ImporteCobrarMultimonedaEnVale { get; set; }

    /// <summary>
    /// Si se dispara la secuencia de Apertura del Cajon de Forma automática cuando se cobra o se hace Declaración de Efectivo
    /// </summary>
    public bool AbrirCajonAutomatico { get; set; }

    public bool InventarioDeAreasComunes { get; set; }

    public byte DecimalesEnCantidad { get; set; }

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

    public virtual ICollection<CartaMenu> CartaMenu { get; set; } = new List<CartaMenu>();

    public virtual ICollection<CartaMenuConfiguracion> CartaMenuConfiguracion { get; set; } = new List<CartaMenuConfiguracion>();

    public virtual ICollection<DeclaracionEfectivo> DeclaracionEfectivo { get; set; } = new List<DeclaracionEfectivo>();

    public virtual ICollection<ExtraccionEfectivo> ExtraccionEfectivo { get; set; } = new List<ExtraccionEfectivo>();

    public virtual ICollection<FondoCambio> FondoCambio { get; set; } = new List<FondoCambio>();

    public virtual ICollection<Movimiento> Movimiento { get; set; } = new List<Movimiento>();

    public virtual ICollection<MovimientoFijo> MovimientoFijo { get; set; } = new List<MovimientoFijo>();

    public virtual ICollection<ProductoAreaCaja> ProductoAreaCaja { get; set; } = new List<ProductoAreaCaja>();

    public virtual ICollection<Provision> Provision { get; set; } = new List<Provision>();
}
