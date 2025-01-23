using System.ComponentModel;

namespace CajaMenu.Models
{
    public enum EstadoRegistro : byte
    {
        Activo = 1,
        Borrado = 2,
        Inactivo = 3,

        Modificado = 4,

        Pendiente = 5,

        NoVisible = 6
    }

    public enum TipoOperacion : byte
    {
        Entrada = 1,
        Salida = 2,
    }

    public enum TipoRedondeo : byte
    {
        Predeterminado,
        Superior,
        [Description("Superior Múltiplo Cercano a 0.05")]
        SuperiorCercano05,
        Inferior,
        [Description("Inferior Múltiplo Cercano a 0.05")]
        InferiorCercano05
    }
}
