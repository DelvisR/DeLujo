using System;
using System.Collections.Generic;

namespace CajaMenu.Data;

public partial class TablaSistema
{
    public int TablaId { get; set; }

    public string Tabla { get; set; } = null!;

    public string? Descripcion { get; set; }

    public bool EsNomenclador { get; set; }

    public string Campo1 { get; set; } = null!;

    public string Campo2 { get; set; } = null!;

    public int EnUso { get; set; }

    public byte[] Version { get; set; } = null!;
}
