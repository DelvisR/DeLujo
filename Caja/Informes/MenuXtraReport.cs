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

            AreaBindingSource.DataSource = _dc.Inventario
                .Select(s => new { s.AreaId, Area = s.Area.Abreviatura }).Distinct()
                .OrderBy(s => s.Area);
        }

        private void MenuXtraReport_DataSourceDemanded(object sender, EventArgs e)
        {
            var inventarios = _dc.Inventario
                .Where(w => w.Cantidad > 0 && w.Producto.ParaLaVenta && w.Producto.PrecioVenta > 0)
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
                    AreaId = s.AreaId,
                    Area = s.Area.NombreArea.Trim()
                }).ToList();

            if ((bool)Parameters["Compuestos"].Value)
            {
                var compuestos = _dc.ProductoArea
                    .Where(s => s.Producto.ParaLaVenta && s.Producto.EstadoRegistro == (byte)EstadoRegistro.Activo &&
                                s.Producto.PrecioVenta > 0 &&
                                (s.Producto.NoInventariado || s.Producto.ProductoConformador
                                    .All(c => c.ProductoPrimario.Inventario.FirstOrDefault(i => i.AreaId == s.AreaId && i.Cantidad > 0) != null)))
                    .ToList()
                    .Select(s => new InformePrecio
                    {
                        CategoriaId = s.Producto.CategoriaId,
                        Categoria = s.Producto.Categoria.Nombre.Trim(),
                        Imagen = s.Producto.Categoria.Imagen,
                        ProductoId = s.ProductoId,
                        Producto = s.Producto.Nombre.Trim(),
                        //Precio = s.Producto.PrecioVenta,
                        Precio = s.Producto.Topado
                            ? s.Producto.PrecioVenta
                            : s.Producto.PrecioVenta + Convert
                                .ToDecimal(s.Producto.PrecioVenta * s.Area.PorcientoPagar / 100)
                                .Redondear((int)TipoRedondeo.Superior),
                        AreaId = s.AreaId,
                        Area = s.Area.NombreArea.Trim()
                    });

                inventarios.AddRange(compuestos);
            }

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
