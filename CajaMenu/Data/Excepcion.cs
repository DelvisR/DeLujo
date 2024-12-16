using System;
using System.Collections.Generic;

namespace CajaMenu.Data;

public partial class Excepcion
{
    public int ExcepcionId { get; set; }

    public string Descripcion { get; set; } = null!;

    public DateTime FechaCreado { get; set; }

    public byte[] Version { get; set; } = null!;
}
