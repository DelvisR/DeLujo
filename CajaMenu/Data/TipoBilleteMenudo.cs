using System;
using System.Collections.Generic;

namespace CajaMenu.Data;

public partial class TipoBilleteMenudo
{
    public int TipoBilleteMenudoId { get; set; }

    public string Nombre { get; set; } = null!;

    public string Abreviatura { get; set; } = null!;

    /// <summary>
    /// 1-Billete, 2-Menudo
    /// </summary>
    public byte Tipo { get; set; }

    public decimal Valor { get; set; }

    /// <summary>
    /// Activo = 1, Borrado = 2, Inactivo = 3, Modificado = 4, Pendiente = 5, NoVisible=6
    /// </summary>
    public byte EstadoRegistro { get; set; }

    public DateTime FechaCreado { get; set; }

    public int CreadoPorUsuarioId { get; set; }

    public DateTime FechaModificado { get; set; }

    public int ModificadoPorUsuarioId { get; set; }

    public byte[] Version { get; set; } = null!;

    public virtual ICollection<MonedaBilleteMenudo> MonedaBilleteMenudo { get; set; } = new List<MonedaBilleteMenudo>();
}
