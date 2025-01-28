using CajaComun;
using CajaComun.Datos;
using DevExpress.XtraReports.UI;
using System;
using System.Linq;

namespace Caja.Informes
{
    public partial class MenuXtraReport : XtraReportBase
    {
        private readonly CajaDataContext _dc = new CajaDataContext();

        private string _nombreCentro;

        public MenuXtraReport()
        {
            Initialize();
        }

        public MenuXtraReport(string nombreReporte)
        {
            NombreReporte = nombreReporte;

            Initialize();
        }

        private void Initialize()
        {
            InitializeComponent();

            CajaBindingSource.DataSource = _dc.CartaMenu
                .Select(s => new { s.CajaId, Caja = s.Caja.Descripcion.Trim() }).Distinct()
                .OrderBy(s => s.Caja);

            AreaBindingSource.DataSource = _dc.CartaMenu
                .Select(s => new { s.AreaId, Area = s.Area.Abreviatura }).Distinct()
                .OrderBy(s => s.Area);
        }

        private void MenuXtraReport_DataSourceDemanded(object sender, EventArgs e)
        {
            var mostrarCompuestos = (bool)Parameters["Compuestos"].Value;

            var inventarios = _dc.CartaMenu
                .Where(w => w.Mostrar &&
                            (mostrarCompuestos ||
                             (!w.Producto.NoInventariado && !w.Producto.Componentes.Any())))
                .ToList()
                .Select(s => new InformePrecio
                {
                    CategoriaId = s.Producto.CategoriaId,
                    Categoria = s.Producto.Categoria.Nombre.Trim(),
                    Imagen = s.Producto.Categoria.Imagen,
                    ProductoId = s.ProductoId,
                    Producto = s.Producto.Nombre.Trim(),
                    //Precio = s.Producto.PrecioVenta,
                    Precio = s.Producto.Topado ? s.Producto.PrecioVenta : s.Producto.PrecioVenta + Convert.ToDecimal(s.Producto.PrecioVenta * s.Area.PorcientoPagar / 100).Redondear((int)TipoRedondeo.Superior),
                    CajaId = s.CajaId,
                    Caja = s.Caja.Descripcion.Trim(),
                    AreaId = s.AreaId,
                    Area = s.Area.NombreArea.Trim()
                }).ToList();

            var ds = (bool)Parameters["MostrarCategorias"].Value
                ? inventarios.OrderBy(s => s.Categoria).ThenBy(s => s.Producto)
                : inventarios.OrderBy(s => s.Producto);

            DataSource = ds;
        }

        private void MenuXtraReport_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            PrecioPageLabel.Visible = !(bool)Parameters["MostrarCategorias"].Value;
            Categorias.Visible = (bool)Parameters["MostrarCategorias"].Value;
        }

        private void xrTableCell1_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            if (sender is XRTableCell label)
            {
                if (string.IsNullOrEmpty(_nombreCentro))
                    _nombreCentro = NombreCentroPHLabel.Text;

                NombreCentroPHLabel.Text = _nombreCentro + (((int[])Parameters["Area"].Value).Length == 1 ? " - " + label.Text : "");
            }
        }
    }
    public class InformePrecio
    {
        public int CajaId { get; set; }
        public string Caja { get; set; }
        public int AreaId { get; set; }
        public string Area { get; set; }
        public int CategoriaId { get; set; }
        public string Categoria { get; set; }
        public byte[] Imagen { get; set; }
        public int ProductoId { get; set; }
        public string Producto { get; set; }
        public decimal Precio { get; set; }
    }
}
