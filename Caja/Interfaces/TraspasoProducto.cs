using Caja.Herramientas;
using CajaComun;
using CajaComun.Datos;
using CajaComunWin.Herramientas;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using System;
using System.Linq;
using System.Windows.Forms;
using Globales = Caja.Herramientas.Globales;
using Movimiento = CajaComun.Datos.Movimiento;
using Producto = CajaComun.Datos.Producto;

namespace Caja.Interfaces
{
    public partial class TraspasoProducto : Form
    {
        private CajaDataContext dc = new CajaDataContext();

        private Configuracion configuracion;

        public TraspasoProducto()
        {
            InitializeComponent();
        }

        private void Movimiento_Load(object sender, EventArgs e)
        {
            MovimientoGridControl.DContext = dc;
            CargarMovimientos();
            areaBindingSource.DataSource = dc.Area.Where(p => p.EstadoRegistro == (byte)EstadoRegistro.Activo).OrderBy(o => o.NombreArea);
            productoBindingSource.DataSource = dc.Producto.Where(p => p.EstadoRegistro == (byte)EstadoRegistro.Activo).OrderBy(o => o.Codigo);
            EnumeradoEstadobindingSource.DataSource = Enumerado.EnumToList("CajaComun.EstadoRegistro", false);
            //tomar los valores de la configuracion
            configuracion = dc.Configuracion.FirstOrDefault();
            //ConfirmarButton.Visible = configuracion != null && configuracion.ProcesarMovimientoAlMomento;
            //ConfirmarButton.Enabled = dc.Movimiento.Any(m => !m.TipoMovimiento.EnCaja && m.EstadoRegistro == (byte)EstadoRegistro.Modificado);
            this.MovGridView.OptionsSelection.MultiSelect = true; //configuracion != null && configuracion.ProcesarMovimientoAlMomento;

            //Permite valores negativos en los movimientos
            if (configuracion != null && configuracion.PermitirMovimientoNegativo)
                Decimal15_5RepositoryItemCalcEdit.Mask.EditMask = "-?" + Decimal15_5RepositoryItemCalcEdit.Mask.EditMask;

            movimientoBindingSource.ListChanged += movimientoBindingSource_ListChanged;

            MovGridView.BestFitColumns();
        }

        private void CargarMovimientos()
        {
            movimientoBindingSource.DataSource = dc.Movimiento.Where(w => w.TipoMovimientoId == -1 && w.TurnoId == Globales.Turno.TurnoId && w.EstadoRegistro == (byte)EstadoRegistro.Modificado);
        }

        void movimientoBindingSource_ListChanged(object sender, System.ComponentModel.ListChangedEventArgs e)
        {
            //ConfirmarButton.Enabled = (movimientoBindingSource.List as IList<Movimiento>).Any(m => m.TipoMovimientoId == -1 && m.EstadoRegistro == (byte)EstadoRegistro.Modificado && m.ProductoProcesoId == null);

            MovGridView.BestFitColumns();
        }

        private void MovGridViewOnCustomUnboundColumnData(object sender, CustomColumnDataEventArgs e)
        {
            if (!e.IsGetData) return;

            if (!(sender is GridView view)) return;

            if (e.Column.FieldName == "Borrar" && view.GetRowHandle(e.ListSourceRowIndex) != GridControl.NewItemRowHandle)
                e.Value = true; //Fuerzo True para borrar aunque tenga hijos porque sé que se borra en cascada en el SQL

            if (e.Column.FieldName == "colTotal" && view.GetRowHandle(e.ListSourceRowIndex) != GridControl.NewItemRowHandle)
            {
                e.Value = ((Movimiento)e.Row).MovimientoDetalle.Sum(s => s.PrecioCosto * s.CantidadProducto);
            }
        }

        private void MovGridView_InitNewRow(object sender, InitNewRowEventArgs e)
        {
            var view = sender as GridView;

            view.SetFocusedRowCellValue("TipoMovimientoId", -1);
            view.SetFocusedRowCellValue("TurnoId", Globales.Turno.TurnoId);
            view.SetFocusedRowCellValue("FechaMovimiento", Globales.Turno.FechaInicio);
            view.SetFocusedRowCellValue("EstadoRegistro", (byte)EstadoRegistro.Modificado);
        }

        private void EnviaRecibeRepositoryItemLookUpEdit_EditValueChanged(object sender, EventArgs e)
        {
            if (MovGridView.FocusedRowHandle == GridControl.NewItemRowHandle) return;

            var editor = sender as LookUpEdit;

            //Fuerzo a Refrezcar la relación con Area, de lo contrario da error LINQ ERROR
            var movimiento = MovGridView.GetFocusedRow() as Movimiento;
            if (MovGridView.FocusedColumn.FieldName == "EnviaId")
                movimiento.AreaEnvia = (Area)editor.GetSelectedDataRow();
            else
                movimiento.AreaRecibe = (Area)editor.GetSelectedDataRow();

            if (MovGridView.FocusedColumn.FieldName == "EnviaId" && movimiento.MovimientoDetalle.Any()) //El campo modificado es el que actualiza el detalle
            {
                //Actualizo detalles
                foreach (var detalle in movimiento.MovimientoDetalle)
                {
                    detalle.Area = movimiento.AreaEnvia;
                    detalle.AreaSolicitud = movimiento.AreaEnvia;
                }

                //dc.SaveChanges();
            }
        }

        private void MovGridView_ValidateRow(object sender, ValidateRowEventArgs e)
        {
            var view = sender as GridView;

            view.ClearColumnErrors();

            if ((int)view.GetFocusedRowCellValue("EnviaId") == 0)
            {
                e.Valid = false;
                view.SetColumnError(view.Columns["EnviaId"], "Tiene que seleccionar un Área que Envía");
            }

            if ((int)view.GetFocusedRowCellValue("RecibeId") == 0)
            {
                e.Valid = false;
                view.SetColumnError(view.Columns["RecibeId"], "Tiene que seleccionar un Área que Recibe");
            }

            //Esto es para que no me de error al salvar la modificación con la relación con Usuario (LINQ ERROR)
            if (e.Valid)
                ((Movimiento)MovGridView.GetFocusedRow()).ModificadoPorUsuario = dc.Usuario.SingleOrDefault(s => s.UsuarioId == GlobalesComunes.UsuarioActual.UsuarioId);
        }

        #region Para abrir detalle al insertar nuevo registro

        private bool insertando = false;

        private void MovGridView_BeforeLeaveRow(object sender, RowAllowEventArgs e)
        {
            if (insertando && e.RowHandle == 0)
            {
                insertando = false;
                e.Allow = false;

                var view = sender as GridView;

                view.ExpandMasterRow(e.RowHandle);
                //var detail = view.GetDetailView(e.RowHandle, 0);
                //detail.Focus();

                //(detail as GridView).FocusedRowHandle = GridControl.NewItemRowHandle;
                var detail = view.GetDetailView(e.RowHandle, 0) as GridView;
                detail.Focus();
                detail.AddNewRow();
            }
        }

        private void MovGridView_RowUpdated(object sender, RowObjectEventArgs e)
        {
            if (e.RowHandle == GridControl.NewItemRowHandle)
                insertando = true;
        }

        #endregion

        private void DetallegridView_InitNewRow(object sender, InitNewRowEventArgs e)
        {
            var view = sender as GridView;

            var movimiento = (Movimiento)view.SourceRow;

            view.SetFocusedRowCellValue("AreaId", movimiento.EnviaId);
            view.SetFocusedRowCellValue("AreaSolicitudId", movimiento.EnviaId);
        }

        private void DetallegridView_ShownEditor(object sender, EventArgs e)
        {
            var view = sender as GridView;

            if (!(view.ActiveEditor is SearchLookUpEdit)) return;

            var edit = (SearchLookUpEdit)view.ActiveEditor;
            var productosEnVale = new int[] { };

            if (view.FocusedColumn.FieldName == "ProductoId")
            {
                var gMov = (Movimiento)view.SourceRow; //Obtengo los datos del Padre (Producto)
                productosEnVale = dc.MovimientoDetalle.Where(w => w.MovimientoId == gMov.MovimientoId).Select(s => s.ProductoId).ToList()
                /*Excluyo el que ya estaba puesto en el editor*/.Where(s => edit.EditValue == null || s != (int)edit.EditValue).ToArray();
            }

            var prodsInve = dc.Producto.Where(p => p.EstadoRegistro == (byte)EstadoRegistro.Activo && !p.NoInventariado)
                                        .Where(p => !productosEnVale.Contains(p.ProductoId))
                                        .OrderBy(o => o.Codigo);

            edit.Properties.DataSource = new BindingSource(prodsInve, "");
        }

        private void ProductoItemSearchLookUpEdit_EditValueChanged(object sender, EventArgs e)
        {
            var detailView = MovimientoGridControl.FocusedView as GridView;

            var editor = sender as SearchLookUpEdit;

            var view = editor.Properties.View;

            var producto = view.GetRow(view.FocusedRowHandle) as Producto;

            //Fuerzo a Refrezcar la relación con Producto, de lo contrario da error (LINQ ERROR)
            //if (detailView.FocusedRowHandle != GridControl.NewItemRowHandle)
            if (detailView.FocusedColumn.FieldName == "ProductoId")
            {
                ((MovimientoDetalle)detailView.GetFocusedRow()).Producto = producto;

                if (((MovimientoDetalle)detailView.GetFocusedRow()).ProductoDestino == null)
                    ((MovimientoDetalle)detailView.GetFocusedRow()).ProductoDestino = producto;
            }
            else
                ((MovimientoDetalle)detailView.GetFocusedRow()).ProductoDestino = producto;

            if (detailView.FocusedColumn.FieldName == "ProductoId" && producto != null)
            {
                detailView.SetFocusedRowCellValue(detailView.Columns["PrecioCosto"], producto.PrecioCosto);
                detailView.SetFocusedRowCellValue(detailView.Columns["PrecioCostoAnterior"], producto.PrecioCosto);
            }
        }

        private void Decimal15_5RepositoryItemCalcEdit_EditValueChanged(object sender, EventArgs e)
        {
            var editor = sender as CalcEdit;

            if (MovimientoGridControl.FocusedView is GridView detailView && detailView.FocusedColumn.FieldName == "CantidadProducto")
            {
                if (editor != null)
                    detailView.SetFocusedRowCellValue(detailView.Columns["CantidadProductoDestino"], editor.EditValue);
            }
        }

        private void DetallegridView_ValidatingEditor(object sender, DevExpress.XtraEditors.Controls.BaseContainerValidateEditorEventArgs e)
        {
            var view = sender as GridView;

            if (view.FocusedColumn.Name == "colCantidad")
            {
                if (Convert.ToDecimal(e.Value) == 0)
                {
                    e.Valid = false;
                    e.ErrorText = "La Cantidad no puede ser cero (0)";
                }
                else
                {
                    var gMov = (Movimiento)view.SourceRow; //Obtengo los datos del Padre (Producto)

                    var prod = ((MovimientoDetalle)view.GetFocusedRow()).Producto;

                    if (prod == null)
                    {
                        e.Valid = false;
                        e.ErrorText = "Debe escoger un producto";
                    }
                    else
                    {
                        var cantidadDisponible = prod.NoInventariado
                            ? 0
                            : CajaComun.Datos.Producto.CantidadDisponible(prod.ProductoId, gMov.EnviaId, gMov.MovimientoId);

                        if (!prod.NoInventariado && !configuracion.SobreGiraInventario)
                        {
                            if (Convert.ToDecimal(e.Value) > cantidadDisponible)
                            {
                                e.Valid = false;
                                e.ErrorText = "Solo tiene " + $"{cantidadDisponible:# ### ###.00000}".Trim() + " para rebajar";
                                return;
                            }
                        }

                        var enInventario = prod.NoInventariado
                            ? 0
                            : cantidadDisponible +
                              Convert.ToDecimal(e.Value) *
                              (gMov.TipoMovimiento.TipoOperacion == (byte)TipoOperacion.Entrada ? 1 : -1);

                        ((MovimientoDetalle)view.GetFocusedRow()).CantidadInventario = enInventario;
                    }
                }
            }

            if (view.FocusedColumn.Name == "colCantidadDestino" && Convert.ToDecimal(e.Value) == 0)
            {
                e.Valid = false;
                e.ErrorText = "La Cantidad Destino no puede ser cero (0)";
            }
        }

        private void DetallegridView_ValidateRow(object sender, ValidateRowEventArgs e)
        {
            var view = sender as GridView;

            view.ClearColumnErrors();

            if ((int)view.GetFocusedRowCellValue("ProductoId") == 0)
            {
                e.Valid = false;
                view.SetColumnError(view.Columns[0], "El valor no puede estar vacío");
            }

            if ((int)view.GetFocusedRowCellValue("ProductoDestinoId") == 0)
            {
                e.Valid = false;
                view.SetColumnError(view.Columns[0], "El valor no puede estar vacío");
            }

            if ((decimal)view.GetFocusedRowCellValue("CantidadProducto") == 0)
            {
                e.Valid = false;
                view.SetColumnError(view.Columns["CantidadProducto"], "La Cantidad no puede ser cero (0)");
            }

            if (configuracion != null && !configuracion.PermitirMovimientoNegativo && (decimal)view.GetFocusedRowCellValue("CantidadProducto") < 0)
            {
                e.Valid = false;
                view.SetColumnError(view.Columns["CantidadProducto"], "La Cantidad debe de ser mayor que cero (0)");
            }

            if ((decimal)view.GetFocusedRowCellValue("CantidadProductoDestino") == 0)
            {
                e.Valid = false;
                view.SetColumnError(view.Columns["CantidadProductoDestino"], "La Cantidad no puede ser cero (0)");
            }
        }

        private void ConfirmarButton_ToolTipTextNeeded(object sender, Telerik.WinControls.ToolTipTextNeededEventArgs e)
        {
            e.ToolTipText = "Confirma los Movimientos Realizados Sin Procesar";
        }

        private void ConfirmarButton_Click(object sender, EventArgs e)
        {
            if (XtraMessageBox.Show(CajaComunWin.Herramientas.Globales.MsBoxLook(), "¿Confirma que desea Procesar los Movimientos Pendientes?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
            {
                using (new Wait(Globales.PantallaPrincipal, "Procesando Movimientos", "Por favor espere...", true))
                {
                    var movimientos = MovGridView.GetSelectedRows().Select(selectedRow => (int)MovGridView.GetRowCellValue(selectedRow, "MovimientoId")).ToArray();

                    //var movimientos = dc.Movimiento.Where(w => w.TipoMovimientoId == -1 && w.TurnoId == Globales.Turno.TurnoId && w.EstadoRegistro == (byte)EstadoRegistro.Modificado).Select(s => s.MovimientoId).ToArray();
                    Movimiento.HacerEfectivoMovimientos(Globales.Turno.TurnoId, null, movimientos);

                    CargarMovimientos();
                }

            }
        }

        private void BorrarRepositoryItemButtonEdit_Click(object sender, EventArgs e)
        {
            if (XtraMessageBox.Show(CajaComunWin.Herramientas.Globales.MsBoxLook(), "¿Confirma que desea Borrar este renglón?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
            {
                var detailView = MovimientoGridControl.FocusedView as GridView;
                detailView.DeleteRow(detailView.FocusedRowHandle);
                dc.SubmitChanges();
            }
        }

        private void MovimientoGridControl_RowPrinting(object sender, Controles.BeforeEventArgs e)
        {
            DevExpressHelper.ImprimirMovimiento(this, dc, MovGridView.GetFocusedRow() as Movimiento, true);
        }

        private void MovGridView_SelectionChanged(object sender, DevExpress.Data.SelectionChangedEventArgs e)
        {
            ConfirmarButton.Enabled = MovGridView.SelectedRowsCount > 0;
        }
    }
}



