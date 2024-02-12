using Caja.Herramientas;
using CajaComun.Datos;
using System;
using System.Linq;
using System.Linq.Dynamic;
using System.Windows.Forms;

namespace Caja.Interfaces
{
    public partial class CodigoBarra : Form
    {
        public CodigoBarra()
        {
            InitializeComponent();
        }

        private void AreaProductosConformados_Load(object sender, EventArgs e)
        {
            InventarioBindingSource.DataSource = Producto.CargarProductosParaCodigoBarra();
        }

        private void ImprimirExcelButton_Click(object sender, EventArgs e)
        {
            var selectedRowHandles = InventarioGridView.GetSelectedRows();

            var rows = (from selectedRowHandle in selectedRowHandles
                        where selectedRowHandle >= 0
                        select $"{InventarioGridView.GetRow(selectedRowHandle).GetFieldValue("Area.AreaId")}_{InventarioGridView.GetRow(selectedRowHandle).GetFieldValue("Producto.ProductoId")}").ToArray();

            DevExpressHelper.ImprimirCodigoBarra(this, rows);
        }

        private void InventarioGridView_SelectionChanged(object sender, DevExpress.Data.SelectionChangedEventArgs e)
        {
            ImprimirExcelButton.Enabled = InventarioGridView.SelectedRowsCount > 0;
        }
    }
}
