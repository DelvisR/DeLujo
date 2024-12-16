using System;
using System.Collections.Generic;

namespace CajaMenu.Data;

public partial class ResumeSeguridad
{
    public int SeguridadId { get; set; }

    public double Seguridad { get; set; }

    public byte[] Version { get; set; } = null!;
}
