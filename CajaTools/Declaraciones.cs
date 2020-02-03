using CajaComun.Datos;

namespace CajaTools
{
    public class ReponerData
    {
        public Area Area { get; set; }
        public Producto Producto { get; set; }
        public string UM { get; set; }
        public string Columna { get; set; }
        public decimal Cantidad { get; set; }

        public byte Orden { get; set; }
    }
}
