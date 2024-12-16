using System;
using System.Collections.Generic;

namespace CajaMenu.Data;

public partial class SysLayout
{
    public int Id { get; set; }

    public byte[] Control { get; set; } = null!;

    public byte[] Name { get; set; } = null!;

    public byte[] Layout { get; set; } = null!;
}
