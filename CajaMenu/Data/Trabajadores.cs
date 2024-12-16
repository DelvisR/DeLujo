using System;
using System.Collections.Generic;

namespace CajaMenu.Data;

public partial class Trabajadores
{
    public int TrabajadorId { get; set; }

    public string Nombre { get; set; } = null!;

    public string Apellido { get; set; } = null!;

    public string CarnetIdent { get; set; } = null!;

    public int AreaId { get; set; }

    public int CargoId { get; set; }

    /// <summary>
    /// Salario mínino a pagar según los ingresos obtenidos, si los ingresos es menor q el salario min se le paga el min
    /// </summary>
    public decimal SalarioMin { get; set; }

    /// <summary>
    /// Realizar el pago según los ingresos del área o del negocio
    /// </summary>
    public byte PagoSegun { get; set; }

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

    public virtual UsuarioCargo Cargo { get; set; } = null!;
}
