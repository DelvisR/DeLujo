using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Caja.Controles;
using CajaComun;
using CajaComun.Datos;
using CajaComunWin.Herramientas;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using Telerik.WinControls;
using Globales = Caja.Herramientas.Globales;


namespace Caja.Interfaces
{
    public partial class ProductoProcesado : Form
    {
        private CajaDataContext dc = new CajaDataContext();
        private Configuracion _configuracion;
        //private List<Area> areas;
        public ProductoProcesado()
        {
            if (!dc.ProductoProceso.Any())
                throw new CajaException("No existen Productos para Procesos definidos. Opción Nomencladores-> Productos Procesos");
            if (!dc.Movimiento.Any())
                  throw new CajaException("No existen Inventario de Productos");
            
            InitializeComponent();
        }
        private void ProductoProcesado_Load(object sender, EventArgs e)
        {
            MovimientoGridControl.DContext = dc;
            CargarMovimientos();
          //  areas = dc.Area.Where(p => p.EstadoRegistro == (byte)EstadoRegistro.Activo).OrderBy(o => o.NombreArea).ToList();
            productoBindingSource.DataSource = dc.Producto.Where(p => p.EstadoRegistro == (byte)EstadoRegistro.Activo).OrderBy(o => o.Codigo);
            ProductoProcesobindingSource.DataSource = dc.ProductoProceso;
            areaBindingSource.DataSource = dc.Area.Where(p => p.EstadoRegistro == (byte)EstadoRegistro.Activo).OrderBy(o => o.NombreArea);
            EnumeradoEstadobindingSource.DataSource = Enumerado.EnumToList("CajaComun.EstadoRegistro", false);
            MovimientoGridControl.BeforeRowDeleting += MovimientoGridControlBeforeRowDeleting;
            MovimientoGridControl.AfterRowDeleted += MovimientoGridControlAfterRowDeleted;
            //tomar los valores de la configuracion
            _configuracion = dc.Configuracion.FirstOrDefault();
            //ConfirmarButton.Visible = configuracion != null && configuracion.ProcesarMovimientoAlMomento;
            ConfirmarButton.Enabled = dc.Movimiento.Any(m => !m.TipoMovimiento.EnCaja && m.EstadoRegistro == (byte)EstadoRegistro.Modificado);

            ////Permite valores negativos en los movimientos//if (configuracion != null && configuracion.PermitirMovimientoNegativo)
            //    Decimal15_5RepositoryItemCalcEdit.Mask.EditMask = "-?" + Decimal15_5RepositoryItemCalcEdit.Mask.EditMask;

            movimientoBindingSource.ListChanged += movimientoBindingSource_ListChanged;

            MovGridView.BestFitColumns();
        }

        private void CargarMovimientos()
        {
            movimientoBindingSource.DataSource = dc.Movimiento.Where(w =>  w.TipoMovimientoId == -1 && w.TurnoId == Globales.Turno.TurnoId && w.EstadoRegistro == (byte)EstadoRegistro.Modificado && w.ProductoProcesoId!=null );
        }

        void movimientoBindingSource_ListChanged(object sender, ListChangedEventArgs e)
        {
            ConfirmarButton.Enabled = (movimientoBindingSource.List as IList<Movimiento>).Any(m => m.TipoMovimiento != null && !m.TipoMovimiento.EnCaja && m.EstadoRegistro == (byte)EstadoRegistro.Modificado && m.TipoMovimiento.TipoMovimientoId==-1 && m.ProductoProcesoId!=null);

            MovGridView.BestFitColumns();
        }

        private void MovGridView_MasterRowExpanded(object sender, CustomMasterRowEventArgs e)
        {
            var view = sender as GridView;
             //idmovimiento
            var idmovimiento=(int)view.GetFocusedRowCellValue(colMovimientoId);

            //reviso si ya está agregado el producto de la merma//Inserto el producto que recoge los valores de la merma
             var idproducto = (int) view.GetFocusedRowCellValue(colProductoProceso);
             var precioCosto = dc.ProductoProceso.FirstOrDefault(f => f.ProductoProcesoId == idproducto);
             var hayProducto = dc.MovimientoDetalle.FirstOrDefault(f => f.MovimientoId == idmovimiento && f.ProductoDestinoId == precioCosto.ProductoMermaId);
            if (hayProducto == null)
            {
                var cantidad = ((decimal) view.GetFocusedRowCellValue(colCantidadProcesar));
                var neto = ((cantidad*precioCosto.PorcientoMerma/100 + cantidad*precioCosto.PorcientoDescongelacion/100 +
                             cantidad*precioCosto.PorcientoOtros/100));
                var movimientoDetalle = new MovimientoDetalle();
                movimientoDetalle.MovimientoId = (int) view.GetFocusedRowCellValue(colMovimientoId);
                movimientoDetalle.ProductoId = precioCosto.ProductoId;
                movimientoDetalle.ProductoDestinoId = precioCosto.ProductoMermaId;
                movimientoDetalle.PrecioCosto = 0;
                movimientoDetalle.CantidadProducto = neto;
                movimientoDetalle.Precio = 0;
                movimientoDetalle.AreaId = (int) view.GetFocusedRowCellValue(colEnvia);
                movimientoDetalle.AreaSolicitudId = (int) view.GetFocusedRowCellValue(colRecibe);
                movimientoDetalle.PrecioCostoAnterior = 0;
                movimientoDetalle.CantidadInventario = 0;
                movimientoDetalle.CantidadEmpaque = 0;
                dc.MovimientoDetalle.InsertOnSubmit(movimientoDetalle);
                dc.SubmitChanges();
               
            }
            //buscar el inventario del producto original
            var productoProceso = dc.ProductoProceso.FirstOrDefault(w => w.ProductoProcesoId == (int)view.GetFocusedRowCellValue(colProductoProceso));
            if (productoProceso != null)
            {
                var idprodOrigen = productoProceso.ProductoId;
                var firstOrDefault = dc.Inventario.FirstOrDefault(w => w.ProductoId == idprodOrigen);
                decimal inventarioProdOrigen = 0M;
                if (firstOrDefault != null)
                    inventarioProdOrigen = firstOrDefault.Cantidad;
                view.SetFocusedRowCellValue(colCantidadInventario, inventarioProdOrigen);
            }
            //todo esto y la primera linea son de delvis
            var detailView = view.GetDetailView(e.RowHandle, e.RelationIndex) as GridView;
            detailView.BestFitColumns();
           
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
            view.SetFocusedRowCellValue(colTipoMovimiento, -1);
        }
        
       private void MovGridView_ValidateRow(object sender, ValidateRowEventArgs e)
        {
            var view = sender as GridView;

            view.ClearColumnErrors();

            var colEnvia = view.Columns["EnviaId"];
            var colRecibe = view.Columns["RecibeId"];

            if (colEnvia.OptionsColumn.AllowFocus && (int)view.GetFocusedRowCellValue(colEnvia) == 0)
            {
                e.Valid = false;
                view.SetColumnError(view.Columns["EnviaId"], "Tiene que seleccionar un Área que Envía");
            }

            if (colRecibe.OptionsColumn.AllowFocus && (int)view.GetFocusedRowCellValue(colRecibe) == 0)
            {
                e.Valid = false;
                view.SetColumnError(view.Columns["RecibeId"], "Tiene que seleccionar un Área que Recibe");
            }
            if ((int)view.GetFocusedRowCellValue(colProductoProceso) == 0)
            {
                e.Valid = false;
                view.SetColumnError(view.Columns["ProductoProcesoId"], "Tiene que seleccionar un Producto a Procesar");
            }
            if ((decimal)view.GetFocusedRowCellValue(colCantidadProcesar) == 0)
            {
                e.Valid = false;
                view.SetColumnError(view.Columns["Cantidad"], "Tiene que seleccionar una Cantidad de Producto a Procesar");
            }
            //Esto es para que no me de error al salvar la modificación con la relación con Usuario (LINQ ERROR)
            if (e.Valid)
                ((Movimiento)MovGridView.GetFocusedRow()).ModificadoPorUsuario = dc.Usuario.SingleOrDefault(s => s.UsuarioId == GlobalesComunes.UsuarioActual.UsuarioId);
            //buscar el inventario del producto original
            var productoProceso = dc.ProductoProceso.FirstOrDefault(w => w.ProductoProcesoId == (int)view.GetFocusedRowCellValue(colProductoProceso));
            if (productoProceso != null)
            {
                var idprodOrigen = productoProceso.ProductoId;
                var firstOrDefault = dc.Inventario.FirstOrDefault(w => w.ProductoId == idprodOrigen);
                decimal inventarioProdOrigen = 0M;
                if (firstOrDefault != null)
                    inventarioProdOrigen = firstOrDefault.Cantidad;
                view.SetFocusedRowCellValue(colCantidadInventario, inventarioProdOrigen);
            }
           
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
            view.SetFocusedRowCellValue("AreaSolicitudId", movimiento.RecibeId);
            view.SetFocusedRowCellValue("ProductoId", movimiento.ProductoProceso.ProductoId);
           }

        //private void DetallegridView_ShownEditor(object sender, EventArgs e)
        //{
        //    var view = sender as GridView;

        //    if (view.FocusedColumn.FieldName == "ProductoId" && view.ActiveEditor is SearchLookUpEdit)
        //    {
        //        var edit = (SearchLookUpEdit)view.ActiveEditor;
        //        var gMov = (Movimiento)view.SourceRow; //Obtengo los datos del Padre (Producto)
        //        var productosEnVale = dc.MovimientoDetalle.Where(w => w.MovimientoId == gMov.MovimientoId).Select(s => s.ProductoId).ToList()
        //            /*Excluyo el que ya estaba puesto en el editor*/  .Where(s => edit.EditValue == null || s != (int)edit.EditValue).ToList();
        //        GridColumn colPrecioCosto = view.Columns.ColumnByFieldName("PrecioCosto");

        //        if (gMov.TipoMovimiento.TipoOperacion == (byte)TipoOperacion.Entrada && gMov.TipoMovimiento.Pondera)
        //        {
        //            //activo la columna preciode costo
        //            colPrecioCosto.OptionsColumn.ReadOnly = false;
        //            colPrecioCosto.OptionsColumn.AllowEdit = true;
        //            colPrecioCosto.OptionsColumn.AllowFocus = true;

        //            //si es entrada muestro todos los productos
        //            var prods = productosPrimarios.Where(p => !productosEnVale.Exists(c => c == p.ProductoId))
        //                                 .OrderBy(o => o.Codigo);

        //            edit.Properties.DataSource = new BindingSource(prods, "");

        //        }
        //        else
        //        {
        //            //desactivo la colummna precio de costo
        //            colPrecioCosto.OptionsColumn.ReadOnly = true;
        //            colPrecioCosto.OptionsColumn.AllowEdit = false;
        //            colPrecioCosto.OptionsColumn.AllowFocus = false;
        //            //cantidad.Caption = "Cantidad";
        //            //si es salida muestro solo los q tengan inventario
        //            //var prodsInve =
        //            //    dc.Inventario.Where(
        //            //        p =>
        //            //        p.Producto.EstadoRegistro == (byte) EstadoRegistro.Activo &&
        //            //        (p.Producto.ProductoArea.Any(a => a.AreaId == gMov.EnviaId)) &&
        //            //        p.AreaId == gMov.EnviaId).ToList()
        //            //        .Where(p => !producto.Exists(c => c == p.ProductoId))
        //            //        .Select(
        //            //            s =>
        //            //            new
        //            //                {
        //            //                    s.ProductoId,
        //            //                    s.Producto.Codigo,
        //            //                    s.Producto.Nombre,
        //            //                    s.Producto.UnidadMedida.Abreviatura,
        //            //                    s.Producto.PrecioCosto,
        //            //                    s.Producto.PrecioVenta
        //            //                })
        //            //        .OrderBy(o => o.Codigo);
        //            var prodsInve = dc.Producto.Where(p => p.EstadoRegistro == (byte)EstadoRegistro.Activo && !p.NoInventariado).ToList()
        //                                       .Where(p => !productosEnVale.Exists(c => c == p.ProductoId))
        //                                       .OrderBy(o => o.Codigo);

        //            edit.Properties.DataSource = new BindingSource(prodsInve, "");
        //        }
        //    }
        //}

        // Llenar los datos adicionales y fijar inventario
        private void ProductoItemSearchLookUpEdit_EditValueChanged(object sender, EventArgs e)
        {
            var editor = sender as SearchLookUpEdit;

            var view = editor.Properties.View;


            var producto = view.GetRow(view.FocusedRowHandle) as Producto;

            var detailView = MovimientoGridControl.FocusedView as GridView;

            if (detailView.FocusedRowHandle != GridControl.NewItemRowHandle)
            //Fuerzo a Refrezcar la relación con Producto, de lo contrario da error (LINQ ERROR)
            {
                ((MovimientoDetalle)detailView.GetFocusedRow()).Producto = producto;
                ((MovimientoDetalle)detailView.GetFocusedRow()).ProductoDestino = producto;
            }

            if (producto != null)
            {
                detailView.SetFocusedRowCellValue(detailView.Columns["PrecioCosto"], producto.PrecioCosto);
                detailView.SetFocusedRowCellValue(detailView.Columns["Precio"], producto.PrecioVenta);
                detailView.SetFocusedRowCellValue(detailView.Columns["PrecioCostoAnterior"], producto.PrecioCosto);
            }

            }

        /// <summary>
        /// Mover inventario
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void DetallegridView_ValidatingEditor(object sender, BaseContainerValidateEditorEventArgs e)
        {
            //Agregar producto a Inventario
            //var view = sender as GridView;
            //if (((GridView)sender).FocusedColumn.FieldName == "ProductoId")
            //{
            //    var editor = view.ActiveEditor;
            //    if (int.Parse(editor.EditValue.ToString()) == 0)
            //    {
            //        e.Valid = false;
            //        view.SetColumnError(view.Columns["ProductoId"], "El valor no puede estar vacío");
            //    }
            //}

            //if (view.FocusedColumn.Name != "colCantidad") return;

            //     int areaid;
            //     var gMov = (Movimiento)view.SourceRow;
            //     var operacion = gMov.TipoMovimiento.TipoOperacion;
            //     bool pondera = gMov.TipoMovimiento.Pondera;
            //     //Buscar el área para saber la cantidad en inventario
            //     if (operacion == (int)TipoOperacion.Entrada)
            //         areaid =int.Parse(gMov.RecibeId.ToString());
            //     else
            //         {
            //         areaid =  int.Parse(gMov.EnviaId.ToString());
            //         }

            //     var editor = view.ActiveEditor;
            //     decimal cantidadEntrada = Convert.ToDecimal(e.Value);
            //     decimal cantidadAnterior = Convert.ToDecimal(editor.OldEditValue);
            //     prodId = (int)view.GetRowCellValue(view.FocusedRowHandle, view.Columns["ProductoId"]);
            //     var precio = Convert.ToDecimal(view.GetRowCellValue(view.FocusedRowHandle, view.Columns["PrecioCosto"]));
            // //Saber si no permite sobreGirar inventario
            // var sobreGiraInv = new CajaDataContext().Configuracion.SingleOrDefault();
            // var sobreGira = sobreGiraInv != null && sobreGiraInv.SobreGiraInventario;
            // if (!sobreGira && operacion == (byte)TipoOperacion.Salida)
            // {
            //    if (Inventario.CantidadProductoInventario(areaid,prodId)<cantidadEntrada - cantidadAnterior)
            //         {
            //             XtraMessageBox.Show(CajaComunWin.Herramientas.Globales.MsBoxLook(),"No existe inventario para realizar esta salida", "Advertencia");
            //             e.Value = false;
            //             return;
            //         }

            // }
            // //mover inventario
            //           Inventario.MoverInventario(dc, operacion, areaid, prodId, cantidadEntrada - cantidadAnterior,
            //                                      pondera, precio);

            //        //Si la salida es hacia un área interna le hago la entrada
            //         var areaInterna = dc.Area.FirstOrDefault(w => w.AreaId == int.Parse(gMov.RecibeId.ToString()));
            //          if (areaInterna!=null)
            //             if (operacion == (byte)TipoOperacion.Salida && areaInterna.EsInterna)
            //                 {
            //                 Inventario.MoverInventario(dc, operacion, areaInterna.AreaId, prodId, cantidadEntrada - cantidadAnterior,
            //                                      pondera, precio);

            //                 }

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
            //var gMov = (Movimiento) view.SourceRow;
            //if (e.Valid && dc.MovimientoDetalle.Any(s => s.MovimientoId ==gMov.MovimientoId
            //      && s.ProductoId == (int)view.GetFocusedRowCellValue("ProductoId")))
            //    {
            //    e.Valid = false;
            //    view.SetColumnError(null, "El Producto ya existe en este movimiento");
            //    }
            if ((decimal)view.GetFocusedRowCellValue("CantidadProducto") == 0)
            {
                e.Valid = false;
                view.SetColumnError(view.Columns["CantidadProducto"], "La Cantidad no puede se cero (0)");
            }

            if (_configuracion != null && !_configuracion.PermitirMovimientoNegativo && (decimal)view.GetFocusedRowCellValue("CantidadProducto") < 0)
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

        private void DetallegridView_ShowingEditor(object sender, CancelEventArgs e)
        {
            //var view = sender as GridView;
            //var gMov = (Movimiento)view.SourceRow;

            //if (gMov.TurnoId != Globales.Turno.TurnoId)
            //{
            //    XtraMessageBox.Show(CajaComunWin.Herramientas.Globales.MsBoxLook(),"No puede editar productos de turnos anteriores", "Advertencia");
            //    e.Cancel = true;
            //}
        }

        /// <summary>
        /// Verifico si existen Existencias a devolver cuando borro un renglon
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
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

        private void ConfirmarButton_ToolTipTextNeeded(object sender, ToolTipTextNeededEventArgs e)
        {
            e.ToolTipText = "Confirma los Movimientos Realizados Sin Procesar";
            using (var graphics = this.CreateGraphics())
            {
                var rowSize = graphics.MeasureString(e.ToolTipText, this.Font).ToSize();
                //e.Offset = new Size(-e.ToolTipText.Length, 0);
                e.Offset = new Size(-rowSize.Width, 0);
            }
        }

        private void ConfirmarButton_Click(object sender, EventArgs e)
        {
            if (XtraMessageBox.Show(CajaComunWin.Herramientas.Globales.MsBoxLook(),"¿Confirma que desea Procesar los Movimientos Pendientes?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
            {
                using (new Wait(Globales.PantallaPrincipal, "Procesando Movimientos", "Por favor espere...", true))
                { 
                    var movi = dc.Movimiento.Where(w => !w.TipoMovimiento.EnCaja && w.TurnoId == Globales.Turno.TurnoId && w.EstadoRegistro == (byte)EstadoRegistro.Modificado && w.TipoMovimiento.TipoMovimientoId ==-1 && w.ProductoProcesoId!=null).Select(s => s.MovimientoId).ToArray();
                    //prorrateo los costos de los productos

                    if (!HayProductosMenorQueInventario()) return;
                    if (!NetoMayorQCantidadAprovechada()) return;
                    ProrratearCosto();
                
                    Movimiento.HacerEfectivoMovimientos(Globales.Turno.TurnoId, null, movi);
                    BorrarDeInventarioProducto0();
                    CargarMovimientos();
                    DataHelper.EscribirBitacora(OperacionesDatos.Adicionar , "Procensando productos y entrandolos como otros productos");                    
                }

            }

        }
        private void BorrarDeInventarioProducto0()
        {
            var inventario0 = dc.Inventario.Where(w => w.ProductoId == 0).ToList();
            foreach (var inventario in inventario0)
                dc.Inventario.DeleteOnSubmit(inventario);
            dc.SubmitChanges();
        }
        private void ProrratearCosto()
        {
            var movi = dc.Movimiento.Where(w => !w.TipoMovimiento.EnCaja && w.TurnoId == Globales.Turno.TurnoId && w.EstadoRegistro == (byte)EstadoRegistro.Modificado && w.TipoMovimiento.TipoMovimientoId == -1 && w.ProductoProcesoId != null).ToList();
            foreach (var i in movi)
            {

                //Obtengo la cantidad total del movimiento
                var cantidadTotal = i.Cantidad;
                var costoTotalMovimiento = i.ProductoProceso.Producto.PrecioCosto*cantidadTotal;
                //Obtengo el producto de merma para el movimiento
                var prodMerma = i.ProductoProceso.ProductoMermaId;
                var movProd = dc.MovimientoDetalle.Where(f => f.MovimientoId == i.MovimientoId && f.ProductoDestinoId!=prodMerma).ToList();
                //Obtengo la cantidad total que se aprovechó
                var cantidadProvecho = movProd.Sum(s => s.CantidadProducto);
                foreach (var movimientoDetalle in movProd)
                {
                    //Hallo el porciento q representa la cantidad de un producto con respecto al total q se aprovecha
                    var porProducto = movimientoDetalle.CantidadProducto*100/cantidadProvecho;
                    //Hallo el porciento del costo q le toca según el porciento del producto
                    movimientoDetalle.PrecioCosto = (decimal)(costoTotalMovimiento * porProducto / 100);
                }
            }
            dc.SubmitChanges();
            
        }
        private bool NetoMayorQCantidadAprovechada()
        {
            var continua = true;
            var movi = dc.Movimiento.Where(w => !w.TipoMovimiento.EnCaja && w.TurnoId == Globales.Turno.TurnoId && w.EstadoRegistro == (byte)EstadoRegistro.Modificado && w.TipoMovimiento.TipoMovimientoId == -1 && w.ProductoProcesoId != null).ToList();
            foreach (var i in movi)
            {

                //Obtengo la cantidad total del movimiento
                var cantidadTotal = i.Cantidad;
                //Obtengo el producto de merma para el movimiento
                var prodMerma = i.ProductoProceso.ProductoMermaId;
                var cantNeta = dc.MovimientoDetalle.Where(f => f.MovimientoId == i.MovimientoId).Sum(s=> s.CantidadProducto);
                if (cantidadTotal!=cantNeta)
                {
                    if (XtraMessageBox.Show(CajaComunWin.Herramientas.Globales.MsBoxLook(),"En el proceso de "+ i.ProductoProceso.Descripcion+" la cantidad total:"+ cantNeta.ToString()+ " es menor que el neto:"+ cantidadTotal.ToString() +", ¿Desea llevar la diferencia a Pérdida y continuar?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
                    {
                        var movProd =dc.MovimientoDetalle.FirstOrDefault(f => f.MovimientoId == i.MovimientoId && f.ProductoDestinoId == prodMerma);
                        movProd.CantidadProducto += (decimal)cantidadTotal - cantNeta;
                    }
                    else
                    {
                        continua = false;
                    }
                }
            }
            dc.SubmitChanges();   
            return continua;
        }
        private bool HayProductosMenorQueInventario()
        {
            var continua = true;
            var movi = dc.Movimiento.Where(w => !w.TipoMovimiento.EnCaja && w.TurnoId == Globales.Turno.TurnoId && w.EstadoRegistro == (byte)EstadoRegistro.Modificado && w.TipoMovimiento.TipoMovimientoId == -1 && w.ProductoProcesoId != null).ToList();
            foreach (var i in movi)
            {
                
                //Obtengo la cantidad total del movimiento
                var cantidadTotal = i.Cantidad;
                //Obtengo el producto de merma para el movimiento
                var prodMerma = i.ProductoProceso.ProductoId;
                var cantNeta = dc.Inventario.FirstOrDefault(f => f.AreaId == i.AreaEnvia.AreaId && f.ProductoId==prodMerma);
                var cntNeta = 0M;
                if (cantNeta != null)cntNeta = cantNeta.Cantidad;
                if (cantidadTotal < cntNeta) continue;
                if (XtraMessageBox.Show(CajaComunWin.Herramientas.Globales.MsBoxLook(),"La cantidad de producto a Procesar de " + i.ProductoProceso.Producto.Nombre + " Cantidad:" + cantidadTotal.ToString() + " es mayor que el Inventario: " + cntNeta + ", ¿Desea continuar?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
                {}
                else
                {
                    continua = false;
                }
            }
            return continua;
        }
        
   }
}
