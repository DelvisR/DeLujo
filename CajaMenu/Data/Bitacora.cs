using System;
using System.Collections.Generic;

namespace CajaMenu.Data;

public partial class Bitacora
{
    public int BitacoraId { get; set; }

    public string Accion { get; set; } = null!;

    public string Descripcion { get; set; } = null!;

    public DateTime FechaCreado { get; set; }

    public int CreadoPorUsuarioId { get; set; }

    public byte[] Version { get; set; } = null!;
}
