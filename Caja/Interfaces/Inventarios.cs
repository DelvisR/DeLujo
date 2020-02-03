using System;
using System.Collections.Generic;using System.Linq;
using System.Windows.Forms;
using Caja.Herramientas;
using CajaComun;
using CajaComun.Datos;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using Inventario = CajaComun.Datos.Inventario;
using Producto = CajaComun.Datos.Producto;

namespace Caja.Interfaces
{
    public partial class Inventarios : Form
    {
        private CajaDataContext dc = new CajaDataContext();

        public Inventarios()
        {
            InitializeComponent();
        }

        private void AreaProductosConformados_Load(object sender, EventArgs e)
        {
            InventarioGridControl.DContext = dc;

            InventarioBindingSource.DataSource = dc.Inventario;
            AreaBindingSource.DataSource = dc.Area.Where(s => s.EstadoRegistro == (byte)EstadoRegistro.Activo).OrderBy(o => o.Codigo); 

            ProductoBindingSource.DataSource = dc.Producto.Where(s=>s.EstadoRegistro == (byte)EstadoRegistro.Activo).OrderBy(o => o.Codigo);
        }

        private void ArearepositoryItemSearchLookUpEdit_EditValueChanged(object sender, EventArgs e)
        {
            if (InventarioGridView.FocusedRowHandle == GridControl.NewItemRowHandle) return;

            var editor = sender as SearchLookUpEdit;

            var view = editor.Properties.View;

            //Fuerzo a Refrezcar la relación con Producto, de lo contrario da error LINQ ERROR
            ((Inventario)InventarioGridView.GetFocusedRow()).Area = view.GetFocusedRow() as Area;         
        }

        private void AreaProductosConformadosGridView_ValidateRow(object sender, DevExpress.XtraGrid.Views.Base.ValidateRowEventArgs e)
        {
            var view = sender as GridView;

            view.ClearColumnErrors();

            if ((int)view.GetFocusedRowCellValue("AreaId") == 0)
            {
                e.Valid = false;
                view.SetColumnError(view.Columns["AreaId"], "Debe seleccionar un área de la lista");
            }

            if ((int)view.GetFocusedRowCellValue("ProductoId") == 0)
            {
                e.Valid = false;
                view.SetColumnError(view.Columns["ProductoId"], "Debe seleccionar un Producto de la lista");
            }
        }

        private void ImprimirExcelButton_Click(object sender, EventArgs e)
        {
            DevExpressHelper.ShowPreview(InventarioGridControl, "Inventarios", true);
        }

        private void ProductorepositoryItemSearchLookUpEdit_EditValueChanged(object sender, EventArgs e)
        {
            //if (InventarioGridView.FocusedRowHandle == GridControl.NewItemRowHandle) return;

            var editor = sender as SearchLookUpEdit;

            var view = editor.Properties.View;

            //Fuerzo a Refrezcar la relación con Producto, de lo contrario da error LINQ ERROR
            ((Inventario)InventarioGridView.GetFocusedRow()).Producto = view.GetFocusedRow() as Producto;
        }

        private void InventarioGridView_ShownEditor(object sender, EventArgs e)
        {
            var view = sender as GridView;

            if (view.FocusedColumn.FieldName == "ProductoId" && view.ActiveEditor is SearchLookUpEdit)
            {
                var edit = (SearchLookUpEdit)view.ActiveEditor;

                var areaId = InventarioGridView.GetFocusedRowCellValue("AreaId");

                var prods = new List<Producto>();

                if (areaId != null && (int)areaId != 0) // ha seleccionado area
                {
                    var existentes = dc.Inventario.Where(s => s.AreaId == (int)areaId).ToList().Select(s => s.ProductoId).Where(s => edit.EditValue == null || s != (int)edit.EditValue).ToList();

                    prods = dc.Producto.Where(p => p.EstadoRegistro == (byte)EstadoRegistro.Activo).ToList().Where(p => !existentes.Exists(c => c == p.ProductoId)).OrderBy(o => o.Codigo).ToList();
                }

                edit.Properties.DataSource = new BindingSource(prods, "");
            }
        }
    }
}
