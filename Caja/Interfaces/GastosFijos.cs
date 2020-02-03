using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Linq.Dynamic;
using System.Text;
using System.Windows.Forms;
using Caja.Controles;
using Caja.Herramientas;
using Caja.Informes;
using CajaComun;
using CajaComun.Datos;
using CajaComunWin.Herramientas;
using DevExpress.Charts.Native;
using DevExpress.LookAndFeel;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraReports.UI;
using Telerik.WinControls;
using Globales = Caja.Herramientas.Globales;

namespace Caja.Interfaces
{
    public partial class GastosFijos : Form
    {
        private CajaDataContext dc = new CajaDataContext();

        private List<Producto> productosPrimarios;
        private List<Area> areas;
        private List<ClienteSuministrador> entidades;
        private Configuracion configuracion;

        //private int movSel;
        //private decimal cantidadEntrada;
        public GastosFijos()
        {
            InitializeComponent();
        }
        private void GastosFijos_Load(object sender, EventArgs e)
        {
            MovimientoGridControl.DContext = dc;
            tipoMovimientoBindingSource.DataSource = dc.TipoMovimiento.Where(w => w.EstadoRegistro == (byte)EstadoRegistro.Activo && !w.EnCaja && w.TipoMovimientoId != -1 && w.GrupoEstadoResultado == (int)GrupoEstadoResultado.Gastos).OrderBy(o => o.TipoOperacion);
            CargarMovimientos();
            productosPrimarios = dc.Producto.Where(p => p.EstadoRegistro == (byte)EstadoRegistro.Activo && p.NoInventariado && !p.Componentes.Any()).OrderBy(o => o.Codigo).ToList();
            areas = dc.Area.Where(p => p.EstadoRegistro == (byte)EstadoRegistro.Activo).OrderBy(o => o.NombreArea).ToList();
            entidades = dc.ClienteSuministrador.Where(p => p.EstadoRegistro == (byte)EstadoRegistro.Activo).OrderBy(o => o.Nombre).ToList();
            productoBindingSource.DataSource = dc.Producto.Where(p => p.EstadoRegistro == (byte)EstadoRegistro.Activo).OrderBy(o => o.Codigo);
            EnumeradoEstadobindingSource.DataSource = Enumerado.EnumToList("CajaComun.EstadoRegistro", false);
            MovimientoGridControl.BeforeRowDeleting += MovimientoGridControlBeforeRowDeleting;
            MovimientoGridControl.AfterRowDeleted += MovimientoGridControlAfterRowDeleted;
            //tomar los valores de la configuracion
            configuracion = dc.Configuracion.FirstOrDefault();
            ConfirmarButton.Visible = configuracion != null && configuracion.ProcesarMovimientoAlMomento;
            ConfirmarButton.Enabled = dc.Movimiento.Any(m => !m.TipoMovimiento.EnCaja && m.EstadoRegistro == (byte)EstadoRegistro.Modificado);

            //Permite valores negativos en los movimientos
            if (configuracion != null && configuracion.PermitirMovimientoNegativo)
                Decimal15_5RepositoryItemCalcEdit.Mask.EditMask = "-?" + Decimal15_5RepositoryItemCalcEdit.Mask.EditMask;

            movimientoBindingSource.ListChanged += movimientoBindingSource_ListChanged;
            MovimientoGridControl.RowPrinting += MovimientoGridControl_RowPrinting;
            MovGridView.BestFitColumns();

        }
        private void MovimientoGridControlBeforeRowDeleting(object sender, BeforeEventArgs e)
        {
            //var view = sender as GridView;

            //var movimientoDetalle = (MovimientoDetalle)e.OriginalObject;

            ////Verifico que si no permite sobregirar inventario y es una Entrada o una Salida a un área interna, tenga existencias para devolver
            //if (view != null && view.Name == "DetallegridView" && configuracion != null && !configuracion.SobreGiraInventario
            //    && (movimientoDetalle.Movimiento.TipoMovimiento.TipoOperacion == (byte)TipoOperacion.Entrada
            //        || (movimientoDetalle.Movimiento.TipoMovimiento.TipoOperacion == (byte)TipoOperacion.Salida 
            //            && movimientoDetalle.Movimiento.TipoMovimiento.Nomenclador == (byte)TipoNomenclador.Area 
            //            && movimientoDetalle.Movimiento.AreaRecibe.EsInterna)))
            //{
            //    var existencia = Inventario.CantidadProductoInventario(movimientoDetalle.Movimiento.RecibeId, movimientoDetalle.ProductoId);

            //    if (existencia < movimientoDetalle.CantidadProducto)
            //    {
            //        XtraMessageBox.Show(CajaComunWin.Herramientas.Globales.MsBoxLook(),"La cantidad en exitencia: " + existencia + ", en el Área " + movimientoDetalle.Movimiento.AreaRecibe.NombreArea + ", es menor que la cantidad a borrar:" + movimientoDetalle.CantidadProducto + ". Imposible eliminar.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
            //        e.Cancel = true;
            //    }
            //}
        }

        /// <summary>
        /// Actualizo Inventario con el producto eliminado
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        void MovimientoGridControlAfterRowDeleted(object sender, AfterEventArgs e)
        {
            //var view = sender as GridView;

            //var movimientoDetalle = (MovimientoDetalle)e.Result;
            //var movimiento = (Movimiento)view.SourceRow; //Obtengo los datos del Padre (Movimiento)

            //if (view != null && view.Name == "DetallegridView")
            //    if (movimiento.TipoMovimiento.TipoOperacion == (byte)TipoOperacion.Entrada) //Entrada
            //        Inventario.MoverInventario(dc, (byte)TipoOperacion.Salida, movimiento.RecibeId,
            //                                    movimientoDetalle.ProductoId, movimientoDetalle.CantidadProducto,
            //                                    movimiento.TipoMovimiento.Pondera, movimientoDetalle.PrecioCosto);
            //    else //Salida
            //    {
            //        Inventario.MoverInventario(dc, (byte)TipoOperacion.Entrada, movimiento.EnviaId,
            //                movimientoDetalle.ProductoId, movimientoDetalle.CantidadProducto,
            //                movimiento.TipoMovimiento.Pondera, movimientoDetalle.PrecioCosto);

            //        if (movimiento.TipoMovimiento.Nomenclador == (byte)TipoNomenclador.Area
            //            && movimiento.AreaRecibe.EsInterna) //Salida con Doble Anotación
            //            Inventario.MoverInventario(dc, (byte)TipoOperacion.Salida, movimiento.RecibeId,
            //                                    movimientoDetalle.ProductoId, movimientoDetalle.CantidadProducto,
            //                                    movimiento.TipoMovimiento.Pondera, movimientoDetalle.PrecioCosto);
            //    }
        }

        private void MovimientoGridControl_RowPrinting(object sender, BeforeEventArgs e)
        {
            DevExpressHelper.ImprimirMovimiento(this, dc, MovGridView.GetFocusedRow() as Movimiento);
        }

        private void CargarMovimientos()
        {
            movimientoBindingSource.DataSource = dc.MovimientoFijo.Where(w => w.EstadoRegistro == (byte)EstadoRegistro.Modificado && w.Cantidad==0);
        }

        void movimientoBindingSource_ListChanged(object sender, ListChangedEventArgs e)
        {
            ConfirmarButton.Enabled = (movimientoBindingSource.List as IList<CajaComun.Datos.MovimientoFijo>).Any(m => m.TipoMovimiento != null && !m.TipoMovimiento.EnCaja && m.EstadoRegistro == (byte)EstadoRegistro.Modificado && m.TipoMovimiento.GrupoEstadoResultado == (int)GrupoEstadoResultado.Gastos);

            MovGridView.BestFitColumns();
        }

        private void MovGridView_MasterRowExpanded(object sender, CustomMasterRowEventArgs e)
        {
            var view = sender as GridView;
            var detailView = view.GetDetailView(e.RowHandle, e.RelationIndex) as GridView;
            detailView.BestFitColumns();
        }

        //Devuelvo los valores de Evia y Recibe en dependencia del Tipo de Movimiento
        private void MovGridView_CustomColumnDisplayText(object sender, CustomColumnDisplayTextEventArgs e)
        {
            if ((e.Column.FieldName == "EnviaId" || e.Column.FieldName == "RecibeId") && e.Value != null)
            {
                var view = sender as GridView;

                var tipoMovimiento = TipoMovimientoItemLookUpEdit.GetDataSourceRowByKeyValue(view.GetListSourceRowCellValue(e.ListSourceRowIndex, "TipoMovimientoId")) as TipoMovimiento;

                if (tipoMovimiento == null || tipoMovimiento.Nomenclador == (byte)TipoNomenclador.Ninguno) return;

                if (Movimiento.EsArea(tipoMovimiento, e.Column.FieldName))
                {
                    var area = areas.FirstOrDefault(a => a.AreaId == (int)e.Value);
                    if (area != null) e.DisplayText = area.NombreArea;
                }
                else
                {
                    var sum = entidades.FirstOrDefault(a => a.ClienteSuministradorId == (int)e.Value);
                    if (sum != null) e.DisplayText = sum.Nombre;
                }
            }
        }

        //Lleno el editor de Envia o Recibe en dependencia del Tipo de Movimiento
        private void MovGridView_ShownEditor(object sender, EventArgs e)
        {
            var view = sender as GridView;

            if ((view.FocusedColumn.FieldName == "EnviaId" || view.FocusedColumn.FieldName == "RecibeId") && view.ActiveEditor is SearchLookUpEdit)
            {
                var editor = (SearchLookUpEdit)view.ActiveEditor;

                TipoMovimiento tipoMovimiento;

                if (view.FocusedRowHandle == GridControl.NewItemRowHandle)
                    tipoMovimiento = TipoMovimientoItemLookUpEdit.GetDataSourceRowByKeyValue(view.GetRowCellValue(view.FocusedRowHandle, "TipoMovimientoId")) as TipoMovimiento;
                else
                    tipoMovimiento = ((Movimiento)view.GetRow(view.FocusedRowHandle)).TipoMovimiento;

                if (tipoMovimiento == null) return;

                editor.Properties.DataSource = Movimiento.EsArea(tipoMovimiento, view.FocusedColumn.FieldName)
                    ? new BindingSource(areas.Select(t => new KeyValuePair<int, string>(t.AreaId, t.NombreArea)).ToList(), "")
                    : new BindingSource(entidades.Select(t => new KeyValuePair<int, string>(t.ClienteSuministradorId, t.Nombre)).ToList(), "");
            }
        }

        private void MovGridViewOnCustomUnboundColumnData(object sender, CustomColumnDataEventArgs e)
        {
            if (e.Column.FieldName == "Borrar" && e.IsGetData && (sender as ColumnView).GetRowHandle(e.ListSourceRowIndex) != GridControl.NewItemRowHandle)
                e.Value = true; //Fuerzo True para borrar aunque tenga hijos porque sé que se borra en cascada en el SQL
        }

        private void MovGridView_InitNewRow(object sender, InitNewRowEventArgs e)
        {
            var view = sender as GridView;

            view.SetFocusedRowCellValue("TurnoId", Globales.Turno.TurnoId);
            view.SetFocusedRowCellValue("FechaMovimiento", Globales.Turno.FechaInicio);
            view.SetFocusedRowCellValue("EstadoRegistro", (byte)EstadoRegistro.Modificado);
            view.SetFocusedRowCellValue("EnviaId", 0);
            view.SetFocusedRowCellValue("Cantidad", 0);
        }

        //Cuando escojo un Tipo de Mov debo resetear los valores de Envia y Recibe y Activarlos o no
        private void TipoMovimientoItemLookUpEdit_EditValueChanged(object sender, EventArgs e)
        {
            var editor = sender as LookUpEdit;

            var tipoMovimiento = editor.GetSelectedDataRow() as TipoMovimiento;

            //Si no hago esto no me salva el cambio cuando es un nuevo registro. Parece ERROR del DEVExpress
            MovGridView.SetFocusedRowCellValue("TipoMovimientoId", tipoMovimiento.TipoMovimientoId);

            if (MovGridView.FocusedRowHandle != GridControl.NewItemRowHandle)
                //Fuerzo a Refrezcar la relación con TipoMovimiento, de lo contrario da error (LINQ ERROR)
                ((CajaComun.Datos.MovimientoFijo)MovGridView.GetFocusedRow()).TipoMovimiento = tipoMovimiento;

            MovGridView.SetFocusedRowCellValue("EnviaId", 0);
            MovGridView.SetFocusedRowCellValue("RecibeId", 0);
            colRecibe.OptionsColumn.AllowFocus = true;
            // ActivarDesactivarEdicionEnviaRecibe(tipoMovimiento);
        }
     //Cuando se cambia el IdRecibe o Envía hay que cambiarle al detalle el area
        private void EnviaRecibeItemSearchLookUpEdit_EditValueChanged(object sender, EventArgs e)
        {
            if (MovGridView.FocusedRowHandle == GridControl.NewItemRowHandle) return;

            var editor = sender as SearchLookUpEdit;

            var movimiento = MovGridView.GetFocusedRow() as CajaComun.Datos.MovimientoFijo;

            //Fuerzo a Refrezcar la relación con Area/Suministrador, de lo contrario da error (LINQ ERROR)
            //if (MovGridView.FocusedColumn.FieldName == "EnviaId")
            //    if (Movimiento.EsArea(movimiento.TipoMovimiento, MovGridView.FocusedColumn.FieldName))
            //        movimiento.AreaEnvia = areas.SingleOrDefault(s => s.AreaId == (int)editor.EditValue);
            //    else
            //        movimiento.ClienteSuministradorEnvia = entidades.SingleOrDefault(s => s.ClienteSuministradorId == (int)editor.EditValue);
            //else
            //    if (Movimiento.EsArea(movimiento.TipoMovimiento, MovGridView.FocusedColumn.FieldName))
            movimiento.AreaRecibe = areas.SingleOrDefault(s => s.AreaId == (int)editor.EditValue);
            //else
            //    movimiento.ClienteSuministradorRecibe = entidades.SingleOrDefault(s => s.ClienteSuministradorId == (int)editor.EditValue);

            // var campoDetalle = movimiento.TipoMovimiento.TipoOperacion == (int)TipoOperacion.Entrada ? "RecibeId" : "EnviaId";
            var campoDetalle = "RecibeId";
            if (campoDetalle == MovGridView.FocusedColumn.FieldName && movimiento.MovimientoDetalleFijo.Any()) //El campo modificado es el que actualiza el detalle
            {
                //Actualizo detalles
                foreach (var detalle in movimiento.MovimientoDetalleFijo)
                {
                    detalle.Area = movimiento.AreaRecibe;
                    detalle.Area1 = movimiento.AreaRecibe;
                }
                dc.SubmitChanges(TipoSubmit.SinBitacora);
            }
        }

        private void MovGridView_ValidateRow(object sender, ValidateRowEventArgs e)
        {
            var view = sender as GridView;

            view.ClearColumnErrors();

            if ((int)view.GetFocusedRowCellValue("TipoMovimientoId") == 0)
            {
                e.Valid = false;
                view.SetColumnError(view.Columns["TipoMovimientoId"], "Tiene que seleccionar un Tipo de Movimiento");
            }

            //var colEnvia = view.Columns["EnviaId"];
            var colRecibe = view.Columns["RecibeId"];

            //if (colEnvia.OptionsColumn.AllowFocus && (int)view.GetFocusedRowCellValue(colEnvia) == 0)
            //{
            //    e.Valid = false;
            //    view.SetColumnError(view.Columns["EnviaId"], "Tiene que seleccionar una Entidad que Envía");
            //}

            if (colRecibe.OptionsColumn.AllowFocus && (int)view.GetFocusedRowCellValue(colRecibe) == 0)
            {
                e.Valid = false;
                view.SetColumnError(view.Columns["RecibeId"], "Tiene que seleccionar una Entidad que Recibe");
            }

            //Esto es para que no me de error al salvar la modificación con la relación con Usuario (LINQ ERROR)
            if (e.Valid)
                ((CajaComun.Datos.MovimientoFijo)MovGridView.GetFocusedRow()).ModificadoPorUsuario = dc.Usuario.SingleOrDefault(s => s.UsuarioId == GlobalesComunes.UsuarioActual.UsuarioId);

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

            var movimiento = (CajaComun.Datos.MovimientoFijo)view.SourceRow;

            view.SetFocusedRowCellValue("AreaId", movimiento.RecibeId);
            view.SetFocusedRowCellValue("AreaSolicitudId", movimiento.RecibeId);
        }

        private void DetallegridView_ShownEditor(object sender, EventArgs e)
        {
            var view = sender as GridView;

            if (view.FocusedColumn.FieldName == "ProductoId" && view.ActiveEditor is SearchLookUpEdit)
            {
                var edit = (SearchLookUpEdit)view.ActiveEditor;
                var gMov = (CajaComun.Datos.MovimientoFijo)view.SourceRow; //Obtengo los datos del Padre (Producto)
                var productosEnVale = dc.MovimientoDetalleFijo.Where(w => w.MovimientoFijoId == gMov.MovimientoFijoId).Select(s => s.ProductoId).ToList()
                    /*Excluyo el que ya estaba puesto en el editor*/  .Where(s => edit.EditValue == null || s != (int)edit.EditValue).ToList();
                var prodsInve = dc.Producto.Where(p => p.EstadoRegistro == (byte)EstadoRegistro.Activo && p.NoInventariado && p.PrecioCosto !=0).ToList()
                                               .Where(p => !productosEnVale.Exists(c => c == p.ProductoId))
                                               .OrderBy(o => o.Codigo);

                edit.Properties.DataSource = new BindingSource(prodsInve, "");
            }
        }

        // Llenar los datos adicionales y fijar inventario
        private void ProductoItemSearchLookUpEdit_EditValueChanged(object sender, EventArgs e)
        {
            var editor = sender as SearchLookUpEdit;

            var view = editor.Properties.View;

            var producto = view.GetRow(view.FocusedRowHandle) as Producto;
            //var producto = view.GetFocusedRow() as Producto;

            var detailView = MovimientoGridControl.FocusedView as GridView;

            if (detailView.FocusedRowHandle != GridControl.NewItemRowHandle)
            //Fuerzo a Refrezcar la relación con Producto, de lo contrario da error (LINQ ERROR)
            {
                ((MovimientoDetalleFijo)detailView.GetFocusedRow()).Producto = producto;
                ((MovimientoDetalleFijo)detailView.GetFocusedRow()).ProductoDestino = producto;
            }

            if (producto != null)
            {
                detailView.SetFocusedRowCellValue(detailView.Columns["ProductoDestinoId"], producto.ProductoId);
                detailView.SetFocusedRowCellValue(detailView.Columns["PrecioCosto"], producto.PrecioCosto);
                detailView.SetFocusedRowCellValue(detailView.Columns["Precio"], producto.PrecioVenta);
                detailView.SetFocusedRowCellValue(detailView.Columns["PrecioCostoAnterior"], producto.PrecioCosto);
            }
        }

        private void DetallegridView_ValidateRow(object sender, ValidateRowEventArgs e)
        {
            var view = sender as GridView;

            view.ClearColumnErrors();

            if ((int)view.GetFocusedRowCellValue(view.Columns[0]) == 0) //ProductoId
            {
                e.Valid = false;
                view.SetColumnError(view.Columns[0], "El valor no puede estar vacío");
            }
            if ((decimal)view.GetFocusedRowCellValue("CantidadProducto") == 0)
            {
                e.Valid = false;
                view.SetColumnError(view.Columns["CantidadProducto"], "La Cantidad no puede se cero (0)");
            }

            if (configuracion != null && !configuracion.PermitirMovimientoNegativo && (decimal)view.GetFocusedRowCellValue("CantidadProducto") < 0)
            {
                e.Valid = false;
                view.SetColumnError(view.Columns["CantidadProducto"], "La Cantidad debe de ser mayor que cero (0)");
            }

            if ((decimal)view.GetFocusedRowCellValue("PrecioCosto") < 0)
            {
                e.Valid = false;
                view.SetColumnError(view.Columns["PrecioCosto"], "Precio Costo debe de ser mayor o igual a cero (0)");
            }
        }
        private void ConfirmarButton_ToolTipTextNeeded(object sender, ToolTipTextNeededEventArgs e)
        {
            e.ToolTipText = "Confirma los Movimientos Realizados Sin Procesar";
        }

        private void ConfirmarButton_Click(object sender, EventArgs e)
        {
            if (XtraMessageBox.Show(CajaComunWin.Herramientas.Globales.MsBoxLook(),"¿Confirma que desea Procesar los Movimientos Pendientes?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
            {
                using (new Wait(Globales.PantallaPrincipal, "Procesando Movimientos", "Por favor espere...", true))
                { 
                    //printTool.ShowPreviewDialog(this, UserLookAndFeel.Default);
               
                    //var selfila = MovGridView.SelectRow(MovGridView;
                    var filasSel = MovGridView.GetSelectedRows();
                    foreach (var selfila in filasSel)
                    {
                        var gMov = (CajaComun.Datos.MovimientoFijo)MovGridView.GetRow(selfila);
                        var movId = int.Parse(gMov.MovimientoFijoId.ToString());
                        AgregarMovSeleccionado(movId);
                        MovGridView.UnselectRow(MovGridView.SourceRowHandle); 

                    }
                }
                XtraMessageBox.Show(CajaComunWin.Herramientas.Globales.MsBoxLook(), "Movimiento(s) Confirmado(s)", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void AgregarMovSeleccionado(int movId)
        {
           
            var movFijo = dc.MovimientoFijo.FirstOrDefault(f => f.MovimientoFijoId == movId);
            var nuevoMov = new Movimiento()
            {
                    CajaId = Globales.NoCaja.CajaId,
                    TurnoId = GlobalesComunes.TurnoActual.TurnoId,
                    TipoMovimientoId = movFijo.TipoMovimientoId,
                    NoVale = movFijo.NoVale,
                    Documento =movFijo.Documento,
                    FechaMovimiento = GlobalesComunes.TurnoActual.FechaInicio,
                    EnviaId = 0,
                    RecibeId = movFijo.RecibeId,
                    Notas = movFijo.Notas,
                    Propina = 0,
                    Descuento =0,
                    Cantidad = 0,
                    EstadoRegistro =(int) EstadoRegistro.Activo,
                    FechaCreado = DateTime.Now,
                    CreadoPorUsuarioId = GlobalesComunes.UsuarioActual.UsuarioId,
                    ModificadoPorUsuarioId = GlobalesComunes.UsuarioActual.UsuarioId

                    
     

            };
            dc.Movimiento.InsertOnSubmit(nuevoMov);
            dc.SubmitChanges();
            //insertar los detalles
            var movDetFijo = dc.MovimientoDetalleFijo.Where(f => f.MovimientoFijoId == movId).ToList();
            foreach (var detalle in movDetFijo)
            {
                var nuevoDetMov = new MovimientoDetalle()
                {
                    MovimientoId = nuevoMov.MovimientoId,
                    AreaId = nuevoMov.RecibeId,
                    AreaSolicitudId = nuevoMov.RecibeId,
                    ProductoId = detalle.ProductoId,
                    ProductoDestinoId = detalle.ProductoDestinoId,
                    Precio = detalle.Precio,
                    PrecioCosto = detalle.PrecioCosto,
                    PrecioCostoAnterior = detalle.PrecioCostoAnterior,
                    CantidadProducto = detalle.CantidadProducto,
                    CantidadEmpaque = detalle.CantidadEmpaque,
                    CantidadInventario = detalle.CantidadInventario,
                    EstadoRegistro = (int)EstadoRegistro.Activo,
                    FechaCreado = DateTime.Now,
                    CreadoPorUsuarioId = GlobalesComunes.UsuarioActual.UsuarioId,
                    ModificadoPorUsuarioId = GlobalesComunes.UsuarioActual.UsuarioId

                };

                dc.MovimientoDetalle.InsertOnSubmit(nuevoDetMov);
                dc.SubmitChanges();
            }


        }
    }
}
