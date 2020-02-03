using System;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;
using Caja.Herramientas;
using CajaComun;
using CajaComun.Datos;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Grid;

namespace Caja.Interfaces{
    public partial class ProductoProceso : Form
    {
        private CajaDataContext dc = new CajaDataContext();

        public ProductoProceso()
        {
           InitializeComponent();
            
        }

        private void ProductoProceso_Load(object sender, EventArgs e)
        {
            ProductosProcesoGridControl.DContext = dc;

            ProductoProcesoBindingSource.DataSource = dc.ProductoProceso;

            ProductoBindingSource.DataSource = dc.Producto.Where(s => s.EstadoRegistro == (byte)EstadoRegistro.Activo).OrderBy(o => o.Codigo);
            ProductoMermabindingSource.DataSource = dc.Producto.Where(s => s.EstadoRegistro == (byte)EstadoRegistro.Activo  && s.PrecioCosto==0 && s.NoInventariado).OrderBy(o => o.Codigo);
            AreaProductosConformadosGridView.BestFitColumns();
        }
        private void AreaProductosConformadosGridView_ShowingEditor(object sender, CancelEventArgs e)
        {
            var view = sender as GridView;

            if (view.FocusedColumn.FieldName == "ProductoId" && view.ActiveEditor is SearchLookUpEdit)
            {
                var edit = (SearchLookUpEdit)view.ActiveEditor;
                var prods = dc.Producto.Where(p => p.EstadoRegistro == (byte)EstadoRegistro.Activo && p.Componentes.Any()).ToList();
                edit.Properties.DataSource = new BindingSource(prods, "");
            }

        }
    }
}
