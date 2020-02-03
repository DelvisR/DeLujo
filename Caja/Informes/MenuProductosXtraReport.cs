using System;
using System.Drawing;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using Caja.Herramientas;
using CajaComun;
using CajaComun.Datos;
using DevExpress.XtraReports.UI;

namespace Caja.Informes
{
    public partial class MenuProductosXtraReport : Caja.Informes.XtraReportBase
    {
        public MenuProductosXtraReport()
        {
            InitializeComponent();
        }

        private void MenuProductosXtraReport_DataSourceDemanded(object sender, EventArgs e)
        {
            //|| bool.Parse(w.Producto.Componentes.ToString())
            var dc = new CajaDataContext();
            //Tomando en cuenta los a hay en inventario
            //var menu = dc.Inventario.Where(w => (w.Cantidad > 0 ) && w.Producto.ParaLaVenta).ToList();
            //Tomando en cuenta los a hay en productos y sson para la venta
            var menu = dc.Producto.Where(w => w.ParaLaVenta).ToList();
            DataSource = menu;
        }

        private void CatPictureBox_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            var dc = new CajaDataContext();
            var catImagen = dc.Categoria.SingleOrDefault(s => s.CategoriaId == int.Parse(CatID.Text));
            CatPictureBox.Image = catImagen.Imagen != null ? ImagenHelper.GetImageFromBytes(catImagen.Imagen) : null;
        }

    }
}
