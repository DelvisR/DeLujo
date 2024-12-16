using System;
using System.Collections.Generic;

namespace CajaMenu.Data;

public partial class Licencia
{
    public Guid LicenciaId { get; set; }

    public string PrimerDato { get; set; } = null!;

    public string? SegundoDato { get; set; }

    public string UltimoDato { get; set; } = null!;

    public string? Dato { get; set; }

    public byte[] Version { get; set; } = null!;
}
