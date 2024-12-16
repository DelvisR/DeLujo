using System;
using System.Collections.Generic;

namespace CajaMenu.Data;

public partial class Actualizacion
{
    public int ActualizacionId { get; set; }

    public int NumeroActualizacion { get; set; }

    public string NombreFicheroActualizacion { get; set; } = null!;

    public string Descripcion { get; set; } = null!;

    public byte EstadoRegistro { get; set; }

    public DateTime FechaCreado { get; set; }

    public int CreadoPorUsuarioId { get; set; }

    public DateTime FechaModificado { get; set; }

    public int ModificadoPorUsuarioId { get; set; }

    public byte[] Version { get; set; } = null!;
}
