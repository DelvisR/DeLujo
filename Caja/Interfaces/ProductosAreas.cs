using System;
using System.Linq;
using System.Windows.Forms;
using Caja.Herramientas;
using CajaComun;
using CajaComun.Datos;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using Producto = CajaComun.Datos.Producto;
using ProductoArea = CajaComun.Datos.ProductoArea;

namespace Caja.Interfaces
{
    public partial class ProductosAreas : Form
    {
        private CajaDataContext dc = new CajaDataContext();

        public ProductosAreas()
        {
            InitializeComponent();
        }

        private void AreaProductosConformados_Load(object sender, EventArgs e)
        {
            AreaProductosConformadosGridControl.DContext = dc;

            AreaBindingSource.DataSource = dc.Area.Where(s => s.EstadoRegistro == (byte)EstadoRegistro.Activo);

            ProductoBindingSource.DataSource = dc.Producto.Where(s => s.EstadoRegistro == (byte)EstadoRegistro.Activo && (s.Componentes.Any() || s.NoInventariado)).OrderBy(o => o.Codigo);

            cajaBindingSource.DataSource = dc.Caja.Where(s => s.EstadoRegistro == (byte)EstadoRegistro.Activo).OrderBy(s => s.Descripcion);

        }

        private void ProductoConformadosGridView_InitNewRow(object sender, InitNewRowEventArgs e)
        {
            var view = sender as GridView;

            view.SetFocusedRowCellValue("AreaId", ((Area)view.SourceRow).AreaId);
        }

        private void AreaProductosConformadosGridView_ValidateRow(object sender, DevExpress.XtraGrid.Views.Base.ValidateRowEventArgs e)
        {
            var view = sender as GridView;

            view.ClearColumnErrors();

            if ((int)view.GetFocusedRowCellValue("AreaSolicitudId") == 0)
            {
                e.Valid = false;
                view.SetColumnError(view.Columns["AreaSolicitudId"], "Debe seleccionar un área de la lista");
            }

            if ((int)view.GetFocusedRowCellValue("ProductoId") == 0)
            {
                e.Valid = false;
                view.SetColumnError(view.Columns["ProductoId"], "Debe seleccionar un Producto de la lista");
            }


            if (e.Valid && dc.Inventario.Any(s => s.AreaId == (view.SourceRow as Area).AreaId
                                       && s.ProductoId == (int)view.GetFocusedRowCellValue("ProductoId")
                                       && !(s.CantidadInicial == 0 && s.CantidadRebajada == 0 && s.Cantidad == 0)))
            {
                e.Valid = false;
                view.SetColumnError(view.Columns["ProductoId"], "Este producto tiene inventario en esta área");
            }
        }

        private void ImprimirExcelButton_Click(object sender, EventArgs e)
        {
            DevExpressHelper.ShowPreview(AreaProductosConformadosGridControl, "Productos Conformados por Áreas", false);
        }

        private void AreaRepositoryItemLookUpEdit_EditValueChanged(object sender, EventArgs e)
        {
            var detailView = AreaProductosConformadosGridControl.FocusedView as ColumnView;

            if (detailView.FocusedRowHandle == GridControl.NewItemRowHandle) return;

            var editor = sender as LookUpEdit;

            //Fuerzo a Refrezcar la relación con Area, de lo contrario da error LINQ ERROR
            ((ProductoArea)detailView.GetFocusedRow()).AreaSolicitud = (Area)editor.GetSelectedDataRow();

            var productoId = (int)detailView.GetFocusedRowCellValue("ProductoId");

            foreach (var detalle in dc.MovimientoDetalle.Where(s => s.Movimiento.EstadoRegistro == (int)EstadoRegistro.Modificado && s.ProductoId == productoId))
                    detalle.AreaSolicitudId = (int)editor.EditValue;
        }

        private void ProductorepositoryItemSearchLookUpEdit_EditValueChanged(object sender, EventArgs e)
        {
            var detailView = AreaProductosConformadosGridControl.FocusedView as ColumnView;
           
           // if (detailView.FocusedRowHandle == GridControl.NewItemRowHandle) return;
            
            var editor = sender as SearchLookUpEdit;

            var view = editor.Properties.View;

            //var producto = view.GetRow(view.FocusedRowHandle) as Producto;
            var producto = view.GetFocusedRow() as Producto;

            //Fuerzo a Refrezcar la relación con Producto, de lo contrario da error LINQ ERROR
            ((ProductoArea)detailView.GetFocusedRow()).Producto = producto;

        }

        private void ProductoConformadosGridView_ShownEditor(object sender, EventArgs e)
        {
            var view = sender as GridView;

            if (view.FocusedColumn.FieldName == "ProductoId" && view.ActiveEditor is SearchLookUpEdit)
            {
                var edit = (SearchLookUpEdit)view.ActiveEditor;

                var existentes = dc.ProductoArea.ToList()
                    .Where(s => s.AreaId == (view.SourceRow as Area).AreaId)
                    .Select(s => s.ProductoId).Where(s => edit.EditValue == null || s != (int)edit.EditValue).ToList();

                var prods = dc.Producto.Where(p => p.EstadoRegistro == (byte)EstadoRegistro.Activo && (p.Componentes.Any() || p.NoInventariado)).ToList().Where(p => !existentes.Exists(c => c == p.ProductoId)).OrderBy(o => o.Codigo);

                edit.Properties.DataSource = new BindingSource(prods, "");
            }
        }

        private void ProductoConformadosGridView_CustomUnboundColumnData(object sender, CustomColumnDataEventArgs e)
        {
            if (e.Column.FieldName == "Cajas" && e.IsGetData)
            {
                var productoArea = e.Row as ProductoArea;
                e.Value = productoArea.ProductoAreaCaja.Any() ? productoArea.ProductoAreaCaja.Select(s => s.CajaId.ToString()).Aggregate((s, next) => s + ", " + next) : String.Empty;//"1, 3";
            }
            //No se permite borrar si está en un movimiento confirmado de un turno abierto
            //y la suma de la cantidad rebajada da 0
            //de forma que puedas hacer un ajuste donde quede en 0 los movimientos de dicho producto
            if (e.Column.FieldName == "Borrar" && e.IsGetData && (sender as ColumnView).GetRowHandle(e.ListSourceRowIndex) != GridControl.NewItemRowHandle && ((ProductoArea)e.Row).Producto != null)
                e.Value = !(((ProductoArea)e.Row).Producto.MovimientoDetalle.Any(s => !s.Movimiento.Turno.Cerrado && s.Movimiento.EstadoRegistro == (byte)EstadoRegistro.Activo)
                                && ((ProductoArea)e.Row).Producto.MovimientoDetalle.Sum(s => s.CantidadProducto * (s.Movimiento.TipoMovimiento.TipoOperacion == (byte)TipoOperacion.Entrada ? 1 : -1)) == 0)
                          &&
                          !(((ProductoArea)e.Row).Producto.MovimientoDetalleDestino.Any(s => !s.Movimiento.Turno.Cerrado && s.Movimiento.EstadoRegistro == (byte)EstadoRegistro.Activo)
                                && ((ProductoArea)e.Row).Producto.MovimientoDetalleDestino.Sum(s => s.CantidadProducto * (s.Movimiento.TipoMovimiento.TipoOperacion == (byte)TipoOperacion.Entrada ? 1 : -1)) == 0);}

        private void ProductoConformadosGridView_RowUpdated(object sender, RowObjectEventArgs e)
        {
            //Actualizo la Tabla ProductoAreaCaja 
            var seleccionados = CajasRepositoryItemCheckedComboBoxEdit.GetCheckedItems().ToString().Split(new[] { ',', ' ' }, StringSplitOptions.RemoveEmptyEntries)
                                .Select(n => Convert.ToInt32(n)).ToList();

            var productoArea = e.Row as ProductoArea;
            //elimino los que ya no están
            dc.ProductoAreaCaja.DeleteAllOnSubmit(productoArea.ProductoAreaCaja.Where(productoAreaCaja => !seleccionados.Contains(productoAreaCaja.CajaId)));

            //Agrego los nuevos
            productoArea.ProductoAreaCaja.AddRange(seleccionados.Where(seleccionado => productoArea.ProductoAreaCaja.All(s => s.CajaId != seleccionado))
                .Select(s => new ProductoAreaCaja { CajaId = s, ProductoAreaId = productoArea.ProductoAreaId }));
        }


    }
}
