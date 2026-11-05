using Caja.Controles;
using Caja.Herramientas;
using CajaComun;
using CajaComun.Datos;
using CajaComunWin.Herramientas;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Linq.Dynamic;
using System.Windows.Forms;
using Globales = Caja.Herramientas.Globales;
using Movimiento = CajaComun.Datos.Movimiento;
using Producto = CajaComun.Datos.Producto;

namespace Caja.Interfaces
{
    public partial class Movimientos : Form
    {

        private CajaDataContext dc = new CajaDataContext();

        private List<Producto> todosProductos;
        private List<Producto> productosPrimarios;
        private List<Area> areas;
        private List<ClienteSuministrador> entidades;
        private Configuracion configuracion;

        private DatosFacturaPopupContainerControl _datosFactura;

        private struct ComboData
        {
            public int Id { get; set; }
            public string Codigo { get; set; }
            public string Nombre { get; set; }
        }

        //private int movSel;
        //private decimal cantidadEntrada;

        public Movimientos()
        {
            InitializeComponent();
        }

        private void Movimiento_Load(object sender, EventArgs e)
        {
            MovimientoGridControl.DContext = dc;
            todosProductos = dc.Producto.OrderBy(o => o.Codigo).ToList();
            tipoMovimientoBindingSource.DataSource = dc.TipoMovimiento.Where(w => w.EstadoRegistro == (byte)EstadoRegistro.Activo /*&& !w.EnCaja*/ && w.TipoMovimientoId != -1).OrderBy(o => o.TipoOperacion);
            productoBindingSource.DataSource = todosProductos;
            CargarMovimientos();
            //productosPrimarios = todosProductos.Where(p => p.EstadoRegistro == (byte)EstadoRegistro.Activo && !p.NoInventariado && !p.Componentes.Any()).OrderBy(o => o.Codigo).ToList();
            productosPrimarios = todosProductos.Where(p => p.EstadoRegistro == (byte)EstadoRegistro.Activo && !p.NoInventariado).OrderBy(o => o.Codigo).ToList();
            areas = dc.Area.Where(p => p.EstadoRegistro == (byte)EstadoRegistro.Activo).OrderBy(o => o.NombreArea).ToList();
            entidades = dc.ClienteSuministrador.Where(p => p.EstadoRegistro == (byte)EstadoRegistro.Activo).OrderBy(o => o.Nombre).ToList();
            //tomar los valores de la configuracion
            configuracion = dc.Configuracion.FirstOrDefault();
            //ConfirmarButton.Visible = configuracion != null && configuracion.ProcesarMovimientoAlMomento;
            //ConfirmarButton.Enabled = dc.Movimiento.Any(m => !m.TipoMovimiento.EnCaja && m.EstadoRegistro == (byte)EstadoRegistro.Modificado);
            this.MovGridView.OptionsSelection.MultiSelect = true;//configuracion != null && configuracion.ProcesarMovimientoAlMomento;

            //Permite valores negativos en los movimientos
            if (configuracion != null && configuracion.PermitirMovimientoNegativo)
                Decimal15_5RepositoryItemCalcEdit.Mask.EditMask = "-?" + Decimal15_5RepositoryItemCalcEdit.Mask.EditMask;

            if (configuracion != null)
            {
                colFecha.Visible = configuracion.ModificarFechaMovimiento;
                FechaMovimientoRepositoryItemDateEdit.MinValue = Globales.Turno.FechaInicio.AddMinutes(1);
                FechaMovimientoRepositoryItemDateEdit.MaxValue = new DateTime(Globales.Turno.FechaInicio.Year, Globales.Turno.FechaInicio.Month, DateTime.DaysInMonth(Globales.Turno.FechaInicio.Year, Globales.Turno.FechaInicio.Month), 11, 59, 59);
            }

            movimientoBindingSource.ListChanged += movimientoBindingSource_ListChanged;
            MovimientoGridControl.RowPrinting += MovimientoGridControl_RowPrinting;
            MovGridView.BestFitColumns();

            MovGridView.MouseMove += MovGridViewOnMouseMove;

            MovimientoGridControl.ToolTipController.GetActiveObjectInfo += ToolTipControllerOnGetActiveObjectInfo;

            //Datos cliente
            _datosFactura = new DatosFacturaPopupContainerControl();
            DetalleFacturaRepositoryItemPopupContainerEdit.PopupControl = _datosFactura;
            _datosFactura.ClicBotonAceptar += AceptarDetFactBtn_Click;
        }

        private void ToolTipControllerOnGetActiveObjectInfo(object sender, ToolTipControllerGetActiveObjectInfoEventArgs e)
        {
            if (e.Info == null && e.SelectedControl == MovimientoGridControl)
            {
                var view = MovimientoGridControl.FocusedView as GridView;

                if (view == MovGridView)
                {
                    var hi = view.CalcHitInfo(e.ControlMousePosition);
                    if (hi.InRowCell && hi.Column.Name == "DX$CheckboxSelectorColumn" && hi.InDataRow &&
                        (int)view.GetRowCellValue(hi.RowHandle, "TurnoId") != Globales.Turno.TurnoId)
                    {
                        var cellKey = hi.RowHandle + " - " + hi.Column;
                        e.Info = new ToolTipControlInfo(cellKey, "El movimiento NO pertenece al Turno actual.");
                    }
                }
            }
        }

        private void MovGridViewOnMouseMove(object sender, MouseEventArgs e)
        {
            var view = sender as GridView;
            var hi = view.CalcHitInfo(new Point(e.X, e.Y));
            if (hi.InRowCell && hi.Column.Name == "DX$CheckboxSelectorColumn" && hi.InDataRow &&
                (int)view.GetRowCellValue(hi.RowHandle, "TurnoId") != Globales.Turno.TurnoId)
                view.GridControl.Cursor = Cursors.No;
            else
                view.GridControl.Cursor = Cursors.Default;
        }

        private void MovimientoGridControl_RowPrinting(object sender, BeforeEventArgs e)
        {
            DevExpressHelper.ImprimirMovimiento(this, dc, MovGridView.GetFocusedRow() as Movimiento);
        }

        private void CargarMovimientos()
        {
            movimientoBindingSource.DataSource = dc.Movimiento
                .Where(w => w.CajaId == null && w.TipoMovimientoId != -1
                                             && (w.Turno.Cerrado || w.TurnoId == Globales.Turno.TurnoId)
                                             && w.EstadoRegistro == (byte)EstadoRegistro.Modificado);
        }

        void movimientoBindingSource_ListChanged(object sender, ListChangedEventArgs e)
        {
            //ConfirmarButton.Enabled = (movimientoBindingSource.List as IList<Movimiento>).Any(m => m.TipoMovimiento != null && !m.TipoMovimiento.EnCaja && m.EstadoRegistro == (byte)EstadoRegistro.Modificado);

            MovGridView.BestFitColumns();
        }

        private void MovGridView_MasterRowExpanded(object sender, CustomMasterRowEventArgs e)
        {
            var view = sender as GridView;
            var detailView = view.GetDetailView(e.RowHandle, e.RelationIndex) as GridView;
            detailView.BestFitColumns();
        }

        //Devuelvo los valores de Envia y Recibe en dependencia del Tipo de Movimiento
        private void MovGridView_CustomColumnDisplayText(object sender, CustomColumnDisplayTextEventArgs e)
        {
            if ((e.Column.FieldName == "EnviaId" || e.Column.FieldName == "RecibeId") && e.Value != null)
            {
                e.DisplayText = "";

                var view = sender as GridView;

                var tipoMovimiento = view.GetListSourceRowCellValue(e.ListSourceRowIndex, "TipoMovimiento") as TipoMovimiento;
                //var tipoMovimiento = TipoMovimientoItemLookUpEdit.GetDataSourceRowByKeyValue(view.GetListSourceRowCellValue(e.ListSourceRowIndex, "TipoMovimientoId")) as TipoMovimiento;

                if (tipoMovimiento == null /*|| tipoMovimiento.Nomenclador == (byte)TipoNomenclador.Ninguno*/) return;

                if (e.Column.FieldName == "RecibeId" && Movimiento.EsFacturaMinorista(tipoMovimiento))
                {
                    var facturaDetalle = view.GetListSourceRowCellValue(e.ListSourceRowIndex, "FacturaDetalle") as FacturaDetalle;
                    e.DisplayText = facturaDetalle?.Cliente;
                    return;
                }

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

        private TipoMovimiento ObtenerTipoMovimientoFilaEditada(GridView view)
        {
            return view.FocusedRowHandle == GridControl.NewItemRowHandle
                ? TipoMovimientoItemLookUpEdit.GetDataSourceRowByKeyValue(view.GetRowCellValue(view.FocusedRowHandle, "TipoMovimientoId")) as TipoMovimiento
                : ((Movimiento)view.GetRow(view.FocusedRowHandle)).TipoMovimiento;
        }

        //Lleno el editor de Envia o Recibe en dependencia del Tipo de Movimiento
        private void MovGridView_ShownEditor(object sender, EventArgs e)
        {
            if (sender is GridView view && (view.FocusedColumn.FieldName == "EnviaId" || view.FocusedColumn.FieldName == "RecibeId") && view.ActiveEditor is SearchLookUpEdit)
            {
                var editor = (SearchLookUpEdit)view.ActiveEditor;

                var tipoMovimiento = ObtenerTipoMovimientoFilaEditada(view);

                if (tipoMovimiento == null) return;

                editor.Properties.DataSource = Movimiento.EsArea(tipoMovimiento, view.FocusedColumn.FieldName)
                    ? new BindingSource(areas.Select(t => new ComboData { Id = t.AreaId, Codigo = t.Codigo, Nombre = t.NombreArea }).ToList(), "")
                    : new BindingSource(entidades.Select(t => new ComboData { Id = t.ClienteSuministradorId, Codigo = t.Codigo, Nombre = t.Nombre }).ToList(), "");
            }
        }

        private void MovGridViewOnCustomUnboundColumnData(object sender, CustomColumnDataEventArgs e)
        {
            if (!e.IsGetData) return;

            if (!(sender is GridView view)) return;

            if (e.Column.FieldName == "Borrar" && view.GetRowHandle(e.ListSourceRowIndex) != GridControl.NewItemRowHandle)
                e.Value = true; //Fuerzo True para borrar aunque tenga hijos porque sé que se borra en cascada en el SQL

            if (e.Column.FieldName == "colTotal" && view.GetRowHandle(e.ListSourceRowIndex) != GridControl.NewItemRowHandle)
            {
                e.Value = ((Movimiento)e.Row).MovimientoDetalle.Sum(s => s.Precio * s.CantidadProducto);
            }
        }

        private void MovGridView_InitNewRow(object sender, InitNewRowEventArgs e)
        {
            var view = sender as GridView;

            view.SetFocusedRowCellValue("TurnoId", Globales.Turno.TurnoId);

            view.SetFocusedRowCellValue("FechaMovimiento", DateHelper.ObtenerFechaTurnoHoraActual(dc, Globales.Turno));
            view.SetFocusedRowCellValue("EstadoRegistro", (byte)EstadoRegistro.Modificado);
        }

        //Cuando escojo un Tipo de Mov debo resetear los valores de Envia y Recibe y Activarlos o no
        private void TipoMovimientoItemLookUpEdit_EditValueChanged(object sender, EventArgs e)
        {
            var editor = sender as LookUpEdit;

            var tipoMovimiento = editor.GetSelectedDataRow() as TipoMovimiento;

            var movimiento = MovGridView.GetFocusedRow() as Movimiento;

            //if (MovGridView.FocusedRowHandle != GridControl.NewItemRowHandle)
            //Fuerzo a Refrezcar la relación con TipoMovimiento, de lo contrario da error (LINQ ERROR)
            movimiento.TipoMovimiento = tipoMovimiento;

            movimiento.FacturaDetalle = null;

            //Si no hago esto no me salva el cambio cuando es un nuevo registro. Parece ERROR del DEVExpress
            //MovGridView.SetFocusedRowCellValue("TipoMovimientoId", tipoMovimiento.TipoMovimientoId);
            movimiento.LimpiarAreaEnviaRecibe();
            movimiento.LimpiarClienteSuministradorEnviaRecibe();

            MovGridView.SetFocusedRowCellValue("EnviaId", 0);
            MovGridView.SetFocusedRowCellValue("RecibeId", 0);

            ActivarDesactivarEdicionEnviaRecibe(tipoMovimiento);

        }

        //Cada vez que cambio de fila debo activar o no los controles de Recibe y Envia
        private void MovGridView_FocusedRowChanged(object sender, FocusedRowChangedEventArgs e)
        {
            var view = sender as GridView;
            var tipoMovimiento = TipoMovimientoItemLookUpEdit.GetDataSourceRowByKeyValue(view.GetFocusedRowCellValue("TipoMovimientoId")) as TipoMovimiento;
            ActivarDesactivarEdicionEnviaRecibe(tipoMovimiento);
        }

        //En dependencia del Tipo de Movimiento se activan o no las columnas Envía y Recibe
        private void ActivarDesactivarEdicionEnviaRecibe(TipoMovimiento tipoMovimiento)
        {
            if (tipoMovimiento == null)
                colEnvia.OptionsColumn.AllowFocus = colRecibe.OptionsColumn.AllowFocus = false;
            else
            {
                colEnvia.OptionsColumn.AllowFocus = tipoMovimiento.TipoOperacion == (byte)TipoOperacion.Salida
                                                   || (tipoMovimiento.TipoOperacion == (byte)TipoOperacion.Entrada
                                                       && tipoMovimiento.Nomenclador != (byte)TipoNomenclador.Ninguno);
                colRecibe.OptionsColumn.AllowFocus = tipoMovimiento.TipoOperacion == (byte)TipoOperacion.Entrada
                                   || (tipoMovimiento.TipoOperacion == (byte)TipoOperacion.Salida
                                       && tipoMovimiento.Nomenclador != (byte)TipoNomenclador.Ninguno)
                                   || Movimiento.EsFacturaMinorista(tipoMovimiento);
            }
        }

        //Cuando se cambia el IdRecibe o Envía hay que cambiarle al detalle el area
        private void EnviaRecibeItemSearchLookUpEdit_EditValueChanged(object sender, EventArgs e)
        {
            if (MovGridView.FocusedRowHandle == GridControl.NewItemRowHandle) return;

            var editor = sender as SearchLookUpEdit;

            var movimiento = MovGridView.GetFocusedRow() as Movimiento;

            //Fuerzo a Refrezcar la relación con Area/Suministrador, de lo contrario da error (LINQ ERROR)
            if (editor.EditValue != null)
            {
                if (MovGridView.FocusedColumn.FieldName == "EnviaId")
                {
                    if (Movimiento.EsArea(movimiento.TipoMovimiento, MovGridView.FocusedColumn.FieldName))
                    {
                        movimiento.AreaEnvia = areas.SingleOrDefault(s => s.AreaId == (int)editor.EditValue);
                    }
                    else
                    {
                        movimiento.ClienteSuministradorEnvia = entidades.SingleOrDefault(s => s.ClienteSuministradorId == (int)editor.EditValue);
                    }
                }
                else
                {
                    if (Movimiento.EsArea(movimiento.TipoMovimiento, MovGridView.FocusedColumn.FieldName))
                    {
                        movimiento.AreaRecibe = areas.SingleOrDefault(s => s.AreaId == (int)editor.EditValue);
                    }
                    else
                    {
                        movimiento.ClienteSuministradorRecibe = entidades.SingleOrDefault(s => s.ClienteSuministradorId == (int)editor.EditValue);
                    }
                }
            }

            var campoDetalle = movimiento.TipoMovimiento.TipoOperacion == (int)TipoOperacion.Entrada ? "RecibeId" : "EnviaId";

            if (campoDetalle == MovGridView.FocusedColumn.FieldName && movimiento.MovimientoDetalle.Any()) //El campo modificado es el que actualiza el detalle
            {
                //Actualizo detalles si es Entrada
                if (movimiento.TipoMovimiento.TipoOperacion == (byte)TipoOperacion.Entrada)
                {
                    var area = areas.SingleOrDefault(s => s.AreaId == (int)editor.EditValue);

                    foreach (var detalle in movimiento.MovimientoDetalle)
                    {
                        detalle.Area = area;
                        detalle.AreaSolicitud = area;
                    }
                }
                else // elimino hijos si es salida
                {
                    var detailGrid = MovGridView.GetDetailView(MovGridView.FocusedRowHandle, 0) as GridView;
                    for (int i = 0; i < detailGrid.RowCount;)
                        detailGrid.DeleteRow(i);
                }

                dc.SubmitChanges(TipoSubmit.SinBitacora);
            }
        }

        private void MovGridView_CustomRowCellEditForEditing(object sender, CustomRowCellEditEventArgs e)
        {
            var view = sender as GridView;

            if (e.Column.FieldName == "RecibeId")
            {
                var tipoMovimiento = ObtenerTipoMovimientoFilaEditada(view);
                if (tipoMovimiento != null && Movimiento.EsFacturaMinorista(tipoMovimiento))
                {
                    e.RepositoryItem = DetalleFacturaRepositoryItemPopupContainerEdit;
                }
                else
                {
                    e.RepositoryItem = EnviaRecibeItemSearchLookUpEdit;
                }
            }
        }

        #region Detalle de Factura

        private void DetalleFacturaRepositoryItemPopupContainerEdit_BeforePopup(object sender, EventArgs e)
        {
            var movimiento = (Movimiento)MovGridView.GetFocusedRow();

            _datosFactura.Cliente.EditValue = movimiento?.FacturaDetalle?.Cliente;
            _datosFactura.Identificacion.EditValue = movimiento?.FacturaDetalle?.Identificacion;
            _datosFactura.Telefono.EditValue = movimiento?.FacturaDetalle?.Telefono;
            _datosFactura.Direccion.EditValue = movimiento?.FacturaDetalle?.Direccion;

            _datosFactura.Cliente.Focus();
        }

        private void DetalleFacturaRepositoryItemPopupContainerEdit_QueryDisplayText(object sender, QueryDisplayTextEventArgs e)
        {
            var movimiento = (Movimiento)MovGridView.GetFocusedRow();

            e.DisplayText = movimiento?.FacturaDetalle?.Cliente;
        }

        private void clienteFactura_EditValueChanged(object sender, EventArgs e)
        {
            if (!(sender is TextEdit textEdit) || textEdit.EditValue == null) return;

            var value = textEdit.EditValue.ToString();
            if (value == value.ToUpper()) return;
            var ti = CultureInfo.GetCultureInfo("es-ES").TextInfo;
            textEdit.EditValue = ti.ToTitleCase(value.ToLower());
        }

        private void AceptarDetFactBtn_Click(object sender, EventArgs e)
        {
            if (!_datosFactura.Cliente.DoValidate()) return;

            // Guardar los valores en el registro actual
            var movimiento = (Movimiento)MovGridView.GetFocusedRow();

            if (movimiento != null)
            {
                if (movimiento.FacturaDetalle == null)
                    movimiento.FacturaDetalle = new FacturaDetalle();

                movimiento.FacturaDetalle.Cliente = _datosFactura.Cliente.EditValue?.ToString();
                movimiento.FacturaDetalle.Identificacion = _datosFactura.Identificacion.EditValue?.ToString();
                movimiento.FacturaDetalle.Telefono = _datosFactura.Telefono.EditValue?.ToString();
                movimiento.FacturaDetalle.Direccion = _datosFactura.Direccion.EditValue?.ToString();

                MovGridView.SetRowCellValue(MovGridView.FocusedRowHandle, "colFechaModificado", DateTime.Now);
            }

            // Cerrar el PopupContainerControl
            var popupContainerEdit = MovGridView.ActiveEditor as PopupContainerEdit;
            popupContainerEdit?.ClosePopup();
        }

        #endregion

        private void MovGridView_ValidateRow(object sender, ValidateRowEventArgs e)
        {
            var view = sender as GridView;

            view.ClearColumnErrors();

            if ((int)view.GetFocusedRowCellValue("TipoMovimientoId") == 0)
            {
                e.Valid = false;
                view.SetColumnError(view.Columns["TipoMovimientoId"], "Tiene que seleccionar un Tipo de Movimiento");
            }

            var colEnvia = view.Columns["EnviaId"];
            var colRecibe = view.Columns["RecibeId"];

            if (colEnvia.OptionsColumn.AllowFocus && (int)view.GetFocusedRowCellValue(colEnvia) == 0)
            {
                e.Valid = false;
                view.SetColumnError(view.Columns["EnviaId"], "Tiene que seleccionar una Entidad que Envía");
            }

            var mov = ((Movimiento)MovGridView.GetFocusedRow());

            if (colRecibe.OptionsColumn.AllowFocus)
            {
                var tipoMovimiento = ObtenerTipoMovimientoFilaEditada(view);

                if (Movimiento.EsFacturaMinorista(tipoMovimiento))
                {
                    if (mov.FacturaDetalle?.Cliente == null)
                    {
                        e.Valid = false;
                        view.SetColumnError(view.Columns["RecibeId"], "Tiene que llenar los datos del Cliente");
                    }
                }
                else if ((int)view.GetFocusedRowCellValue(colRecibe) == 0)
                {
                    e.Valid = false;
                    view.SetColumnError(view.Columns["RecibeId"], "Tiene que seleccionar una Entidad que Recibe");
                }
            }

            //Esto es para que no me de error al salvar la modificación con la relación con Usuario (LINQ ERROR)
            if (e.Valid)
                mov.ModificadoPorUsuario = dc.Usuario.SingleOrDefault(s => s.UsuarioId == GlobalesComunes.UsuarioActual.UsuarioId);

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
            //var view = sender as GridView;

            //var movimiento = (Movimiento)view.SourceRow;

            //view.SetFocusedRowCellValue("AreaId", movimiento.TipoMovimiento.TipoOperacion == (int)TipoOperacion.Entrada ? movimiento.RecibeId : movimiento.EnviaId);
            //view.SetFocusedRowCellValue("AreaSolicitudId", movimiento.TipoMovimiento.TipoOperacion == (int)TipoOperacion.Entrada ? movimiento.RecibeId : movimiento.EnviaId);
        }

        private void DetallegridView_ShownEditor(object sender, EventArgs e)
        {
            var view = sender as GridView;

            if (view.FocusedColumn.FieldName == "ProductoId" && view.ActiveEditor is SearchLookUpEdit)
            {
                var edit = (SearchLookUpEdit)view.ActiveEditor;
                var gMov = (Movimiento)view.SourceRow; //Obtengo los datos del Padre (Producto)
                var productosEnVale = dc.MovimientoDetalle.Where(w => w.MovimientoId == gMov.MovimientoId).Select(s => s.ProductoId).ToList()
                /*Excluyo el que ya estaba puesto en el editor*/  .Where(s => edit.EditValue == null || s != (int)edit.EditValue).ToArray();

                GridColumn colPrecioCosto = view.Columns.ColumnByFieldName("PrecioCosto");

                IQueryable prods;

                if (gMov.TipoMovimiento.TipoOperacion == (byte)TipoOperacion.Entrada)
                {
                    //activo la columna preciode costo
                    colPrecioCosto.OptionsColumn.ReadOnly = false;
                    colPrecioCosto.OptionsColumn.AllowEdit = true;
                    colPrecioCosto.OptionsColumn.AllowFocus = true;

                    var subProds = gMov.TipoMovimiento.Pondera
                        ? productosPrimarios.Where(s => !productosEnVale.Contains(s.ProductoId) && gMov.AreaRecibe.ProductoArea.All(pa => pa.ProductoId != s.ProductoId))
                        : todosProductos.Where(p => p.EstadoRegistro == (byte)EstadoRegistro.Activo /*&& !p.NoInventariado*/)
                                               .Where(p => !productosEnVale.Contains(p.ProductoId))
                                               .OrderBy(o => o.Codigo).ToList();
                    prods = subProds.Select(s => new
                    {
                        AreaId = gMov.RecibeId,
                        Area = gMov.AreaRecibe,
                        AreaSolicitudId = gMov.RecibeId,
                        s.ProductoId,
                        s.Codigo,
                        s.Nombre,
                        s.UnidadMedida,
                        s.PrecioCosto,
                        s.PrecioVenta
                    }).AsQueryable();
                }
                else
                {
                    //desactivo la colummna precio de costo
                    colPrecioCosto.OptionsColumn.ReadOnly = true;
                    colPrecioCosto.OptionsColumn.AllowEdit = false;
                    colPrecioCosto.OptionsColumn.AllowFocus = false;

                    //Precio de Venta. Permito o no modificar el precio de venta
                    var colPrecio = view.Columns.ColumnByFieldName("Precio");
                    //activo la columna precio
                    colPrecio.OptionsColumn.ReadOnly = !gMov.TipoMovimiento.IngresaEfectivo;
                    colPrecio.OptionsColumn.AllowEdit = gMov.TipoMovimiento.IngresaEfectivo;
                    colPrecio.OptionsColumn.AllowFocus = gMov.TipoMovimiento.IngresaEfectivo;

                    prods = CajaComun.Datos.Producto.CargarProductosParaMovimiento(gMov.AreaEnvia, configuracion.SobreGiraInventario, productosEnVale);
                    //if (configuracion.SobreGiraInventario) //los pongo todos
                    //    prods = todosProductos.Where(p => p.EstadoRegistro == (byte) EstadoRegistro.Activo /*&& !p.NoInventariado*/).ToList()
                    //        .Where(p => !productosEnVale.Contains(p.ProductoId))
                    //        .OrderBy(o => o.Codigo);
                    //else
                    //{
                    //    var invs = dc.Inventario.Where(s => s.AreaId == gMov.EnviaId && !productosEnVale.Contains(s.ProductoId))
                    //                 .Select(p=>p.Producto);

                    //    var prodCompuestos = todosProductos.Where(p => p.ProductoArea !=null && p.ProductoArea.Any(s => s.AreaId == gMov.EnviaId));
                    //    //var prodCompuestos = todosProductosArea.Where(s => s.AreaId == gMov.EnviaId && !productosEnVale.Exists(c => c == s.ProductoId))
                    //    //                       .Select(p=>p.Producto);

                    //    //Adiciono los No Inventariados
                    //    var noInventariados = todosProductos.Where(s => s.EstadoRegistro == (byte) EstadoRegistro.Activo && s.NoInventariado
                    //                                            && !productosEnVale.Contains(s.ProductoId));

                    //    prods = invs.Union(prodCompuestos).Union(noInventariados);
                    //}
                }

                edit.Properties.DataSource = new BindingSource(prods, "");
            }
        }

        // Llenar los datos adicionales y fijar inventario
        private void ProductoItemSearchLookUpEdit_EditValueChanged(object sender, EventArgs e)
        {
            var editor = sender as SearchLookUpEdit;

            var view = editor.Properties.View;

            var producto = view.GetRow(view.FocusedRowHandle);

            var detailView = MovimientoGridControl.FocusedView as GridView;

            //if (detailView.FocusedRowHandle != GridControl.NewItemRowHandle)
            ////Fuerzo a Refrezcar la relación con Producto, de lo contrario da error (LINQ ERROR)
            //{
            //((MovimientoDetalle) detailView.GetFocusedRow()).Producto = producto;
            //((MovimientoDetalle) detailView.GetFocusedRow()).ProductoDestino = producto;
            //}

            //Limpio los valores previos si tenía para que no de error de Linq ForeignKeyReferenceAlreadyHasValueException
            ((MovimientoDetalle)detailView.GetFocusedRow()).LimpiarProducto();
            ((MovimientoDetalle)detailView.GetFocusedRow()).LimpiarProductoDestino();
            ((MovimientoDetalle)detailView.GetFocusedRow()).LimpiarArea();

            if (producto != null)
            {
                detailView.SetFocusedRowCellValue(detailView.Columns["AreaId"], producto.GetFieldValue("AreaId"));
                detailView.SetFocusedRowCellValue(detailView.Columns["AreaSolicitudId"], producto.GetFieldValue("AreaSolicitudId"));
                detailView.SetFocusedRowCellValue(detailView.Columns["ProductoDestinoId"], producto.GetFieldValue("ProductoId"));
                detailView.SetFocusedRowCellValue(detailView.Columns["PrecioCosto"], producto.GetFieldValue("PrecioCosto"));
                //if (((Movimiento)detailView.SourceRow).TipoMovimiento.IngresaEfectivo)
                detailView.SetFocusedRowCellValue(detailView.Columns["Precio"], producto.GetFieldValue("PrecioVenta"));
                detailView.SetFocusedRowCellValue(detailView.Columns["PrecioCostoAnterior"], producto.GetFieldValue("PrecioCosto"));
                detailView.SetFocusedRowCellValue(detailView.Columns["CantidadProducto"], 0.0);
            }
        }

        /// <summary>
        /// Mover inventario
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void DetallegridView_ValidatingEditor(object sender, BaseContainerValidateEditorEventArgs e)
        {
            var view = sender as GridView;

            var gMov = (Movimiento)view.SourceRow; //Obtengo los datos del Padre (Movimiento)

            if (gMov.TipoMovimiento.TipoOperacion == (byte)TipoOperacion.Entrada
                && view.FocusedColumn.Name == "colPrecioCosto"
                && Convert.ToDecimal(e.Value) == 0
                && !configuracion.PermitirCostoCero)
            {
                e.Valid = false;
                e.ErrorText = "El Costo debe ser mayor que 0";
            }

            if (view.FocusedColumn.Name == "colCantidad")
            {
                if (Convert.ToDecimal(e.Value) == 0)
                {
                    e.Valid = false;
                    e.ErrorText = "La Cantidad no puede ser cero (0)";
                }
                else
                {
                    var prod = todosProductos.FirstOrDefault(s => s.ProductoId == (int)view.GetFocusedRowCellValue(view.Columns["ProductoId"]));

                    if (prod == null)
                    {
                        e.Valid = false;
                        e.ErrorText = "Debe escoger un producto";
                    }
                    else
                    {
                        var areaId = gMov.TipoMovimiento.TipoOperacion == (byte)TipoOperacion.Entrada
                            ? gMov.RecibeId
                            : gMov.EnviaId;

                        var cantidadDisponible = prod.NoInventariado
                            ? 0
                            : CajaComun.Datos.Producto.CantidadDisponible(prod.ProductoId, (int)areaId, gMov.MovimientoId);

                        if (!prod.NoInventariado && gMov.TipoMovimiento.TipoOperacion == (byte)TipoOperacion.Salida && !configuracion.SobreGiraInventario)
                        {
                            if (Convert.ToDecimal(e.Value) > cantidadDisponible)
                            {
                                e.Valid = false;
                                e.ErrorText = "Solo tiene " + string.Format("{0:# ### ###.00000}", cantidadDisponible).Trim() + " para rebajar";
                                return;
                            }
                        }

                        var enInventario = prod.NoInventariado
                            ? 0
                            : cantidadDisponible + Convert.ToDecimal(e.Value) * (gMov.TipoMovimiento.TipoOperacion == (byte)TipoOperacion.Entrada ? 1 : -1);

                        ((MovimientoDetalle)view.GetFocusedRow()).CantidadInventario = enInventario;
                    }
                }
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

            var prod = todosProductos.FirstOrDefault(s => s.ProductoId == (int)view.GetFocusedRowCellValue(view.Columns["ProductoId"]));

            if (prod != null && prod.Topado && (decimal)view.GetFocusedRowCellValue("Precio") > prod.PrecioVenta)
            {
                e.Valid = false;
                view.SetColumnError(view.Columns["Precio"], $"El producto tiene precio Topado a {prod.PrecioVenta:#,##0.00}");
            }

            var gMov = (Movimiento)view.SourceRow; //Obtengo los datos del Padre (Movimiento)

            if (gMov.TipoMovimiento.TipoOperacion == (byte)TipoOperacion.Entrada && !configuracion.PermitirCostoCero
                && (decimal)view.GetFocusedRowCellValue("PrecioCosto") == 0)
            {
                e.Valid = false;
                view.SetColumnError(view.Columns["PrecioCosto"], "El Costo debe ser mayor que 0");
            }

            if ((decimal)view.GetFocusedRowCellValue("PrecioCosto") < 0)
            {
                e.Valid = false;
                view.SetColumnError(view.Columns["PrecioCosto"], "Precio Costo debe de ser mayor o igual a cero (0)");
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
        }

        private void DetallegridView_RowUpdated(object sender, RowObjectEventArgs e)
        {
            (sender as GridView).BestFitColumns();
        }

        private void ConfirmarButton_Click(object sender, EventArgs e)
        {
            if (XtraMessageBox.Show(CajaComunWin.Herramientas.Globales.MsBoxLook(), "¿Confirma que desea Procesar los Movimientos Pendientes?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
            {
                int[] movimientos;

                using (new Wait(Globales.PantallaPrincipal, "Procesando Movimientos", "Por favor espere...", true))
                {
                    movimientos = MovGridView.GetSelectedRows().Select(selectedRow => (int)MovGridView.GetRowCellValue(selectedRow, "MovimientoId")).ToArray();

                    //var movimientos = dc.Movimiento.Where(w => !w.TipoMovimiento.EnCaja && w.TurnoId == Globales.Turno.TurnoId && w.EstadoRegistro == (byte)EstadoRegistro.Modificado).Select(s => s.MovimientoId).ToArray();
                    Movimiento.HacerEfectivoMovimientos(Globales.Turno.TurnoId, null, movimientos);

                    CargarMovimientos(); //refresco el gridp


                }

                ChequeaEImprimeFactura(movimientos);
            }
        }

        private void ChequeaEImprimeFactura(int[] movimientos)
        {
            using (var _dc = new CajaDataContext())
            {
                foreach (var movimiento in movimientos)
                {
                    var mov = _dc.Movimiento.FirstOrDefault(m => m.MovimientoId == movimiento);
                    if (mov.NoFactura != null)
                        DevExpressHelper.ImprimirFactura(this, mov, configuracion.FacturaModeloBasico);
                }
            }
        }

        private void MovGridView_SelectionChanged(object sender, DevExpress.Data.SelectionChangedEventArgs e)
        {
            var view = sender as GridView;

            var selectedRows = view.GetSelectedRows();

            if (view.GetSelectedRows().Length > 0)
            {
                view.BeginSelection();

                foreach (var rowHandle in selectedRows)
                {
                    if ((int)view.GetRowCellValue(rowHandle, "TurnoId") != Globales.Turno.TurnoId)
                        view.UnselectRow(rowHandle);
                }

                view.SelectionChanged -= MovGridView_SelectionChanged;

                view.EndSelection();

                view.SelectionChanged += MovGridView_SelectionChanged;
            }

            ConfirmarButton.Enabled = MovGridView.SelectedRowsCount > 0;

        }

        private void DetallegridView_CustomUnboundColumnData(object sender, CustomColumnDataEventArgs e)
        {
            if (e.IsGetData)
            {
                var view = sender as GridView;

                if (e.Column.Name == "colUM" || e.Column.Name == "colDescripcion")
                {

                    var producto = todosProductos.FirstOrDefault(s => s.ProductoId == (int)view.GetListSourceRowCellValue(e.ListSourceRowIndex, "ProductoId"));
                    if (producto != null)
                        e.Value = e.Column.Name == "colUM" ? producto.UnidadMedida.Abreviatura : producto.Nombre;
                }

                if (e.Column.Name == "colAreaRebaja")
                {

                    var area = areas.FirstOrDefault(s => s.AreaId == (int)view.GetListSourceRowCellValue(e.ListSourceRowIndex, "AreaId"));
                    if (area != null)
                        e.Value = area.Abreviatura;
                }
            }

        }

        private void OnFormClosing(object sender, FormClosingEventArgs e)
        {
            MovimientoGridControl.ToolTipController.GetActiveObjectInfo -= ToolTipControllerOnGetActiveObjectInfo;
        }
    }
}



