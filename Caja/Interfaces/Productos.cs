using Caja.Herramientas;
using CajaComun;
using CajaComun.Datos;
using DevExpress.Data;
using DevExpress.Data.Filtering;
using DevExpress.Data.Filtering.Helpers;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Views.Grid.ViewInfo;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Producto = CajaComun.Datos.Producto;

namespace Caja.Interfaces
{
    public partial class Productos : Form
    {
        private CajaDataContext dc = new CajaDataContext();

        private FlashedCellsHelper _helper;

        AutoScrollHelper _autoScrollHelper;

        public Productos()
        {
            InitializeComponent();

            FlashedCellsHelper.FlashedCellAppearance.BackColor = Color.Red;
            FlashedCellsHelper.FlashedCellAppearance.BackColor2 = Color.Yellow;
            FlashedCellsHelper.FlashedCellAppearance.Font = new System.Drawing.Font("Tahoma", 12F);
            FlashedCellsHelper.FlashedCellAppearance.TextOptions.HAlignment = HorzAlignment.Far;
            FlashedCellsHelper.FlashedCellAppearance.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;

            var configuracion = dc.Configuracion.FirstOrDefault() ?? throw new CajaException("No está definida la Configuración.");

            colCodigoEAN.Visible = configuracion.UsarEAN;
        }

        private void Productos_Load(object sender, EventArgs e)
        {
            CategoriaProductogridControl.DContext = dc;

            categoriaBindingSource.DataSource = dc.Categoria; //.Select(s => new { s.CategoriaId, s.Imagen, s.Nombre });
            //productoBindingSource.DataSource = dc.Categoria.SelectMany(s=>s.Producto).OrderBy(o => o.Codigo);
            productoBindingSource.DataSource = dc.Producto.OrderByDescending(o => o.Codigo);
            areaBindingSource.DataSource = dc.Area.OrderBy(a => a.NombreArea);
            unidadMedidaBindingSource.DataSource = dc.UnidadMedida.OrderBy(s => s.Nombre);
            EnumeradoEstadobindingSource.DataSource = Enumerado.EnumToList("CajaComun.EstadoRegistro", true);

            var conf = dc.Configuracion.FirstOrDefault();

            if (conf != null)
                ProductogridView.Columns["Codigo"].OptionsColumn.ReadOnly = conf.GenerarCodigoProducto;

            _autoScrollHelper = new AutoScrollHelper(CategoriagridView);

            //Fuerzo inicialización del grid para que se incriba al evento RowUpdate antes que YO
            //porque me hace falta usar este evento una vez que ya se salve a la BD
            CategoriaProductogridControl.ForceInitialize();

            ProductogridView.RowUpdated += ProductogridView_RowUpdated;
            ComponentesgridView.RowUpdated += ComponentesgridView_RowUpdated;

        }

        private void gridView_InitNewRow(object sender, InitNewRowEventArgs e)
        {
            var view = sender as GridView;

            switch (view.Name)
            {
                case "CategoriagridView":
                    view.SetFocusedRowCellValue("OrdenMenu", 1);
                    break;
                case "ProductogridView":
                    var ultimoCodigo = (dc.Producto.Any() ? dc.Producto.Max(s => Convert.ToInt64(s.Codigo)) : 99) + 1;
                    view.SetFocusedRowCellValue("Codigo", ultimoCodigo.ToString("0"));
                    view.SetFocusedRowCellValue("CategoriaId", ((Categoria)view.SourceRow).CategoriaId);
                    view.SetFocusedRowCellValue("UnidadMedidaId", UMrepositoryItemLookUpEdit.GetDataSourceValue("UnidadMedidaId", 0));
                    break;
                case "ComponentesgridView":
                    view.SetFocusedRowCellValue("ProductoId", ((Producto)view.SourceRow).ProductoId);
                    view.SetFocusedRowCellValue("UnidadMedidaId", UMrepositoryItemLookUpEdit.GetDataSourceValue("UnidadMedidaId", 0));
                    break;
            }

            view.SetFocusedRowCellValue("EstadoRegistro", 1);
        }

        private void GridView_ValidatingEditor(object sender, DevExpress.XtraEditors.Controls.BaseContainerValidateEditorEventArgs e)
        {
            //validando imágen
            if (((GridView)sender).FocusedColumn.FieldName == "Imagen" && e.Value != null)
            {
                var imagen = ImagenHelper.GetImageFromBytes((byte[])e.Value);
                if (imagen.Width > 450 || imagen.Height > 150)
                {
                    e.ErrorText = "Imágen no debe exceder de 540 x 150 pixels";
                    e.Valid = false;
                }
            }
        }

        private void CategoriagridView_ValidateRow(object sender, ValidateRowEventArgs e)
        {
            var view = sender as GridView;

            view.ClearColumnErrors();

            if (String.IsNullOrEmpty(view.GetFocusedRowCellValue("Nombre") as string))
            {
                e.Valid = false;
                view.SetColumnError(view.Columns["Nombre"], "El valor no puede estar vacío");
            }
        }

        private void FiltroSC_Validated(object sender, EventArgs e)
        {
            var valor = FiltroSC.EditValue;

            CategoriagridView.RefreshData();

            for (var i = 0; i < CategoriagridView.RowCount; i++)
            {
                if (CategoriagridView.GetDetailView(i, 0) is GridView view)
                {
                    view.ActiveFilterCriteria = CriteriaOperator.Parse("Contains([Codigo], '" + valor + "') OR Contains([Nombre], '" + valor + "')");
                    view.RefreshData();
                }
            }
        }

        private void CategoriagridView_MasterRowExpanded(object sender, CustomMasterRowEventArgs e)
        {
            var view = sender as GridView;

            var detailView = view.GetDetailView(e.RowHandle, e.RelationIndex) as GridView;

            detailView.BeginDataUpdate();
            try
            {
                detailView.ClearSorting();
                detailView.Columns["Codigo"].SortOrder = DevExpress.Data.ColumnSortOrder.Descending;
            }
            finally
            {
                detailView.EndDataUpdate();
            }

            detailView.BestFitColumns();

            //Esto es para el autofiltro
            detailView.ActiveFilterCriteria = CriteriaOperator.Parse("Contains([Codigo], '" + FiltroSC.EditValue + "') OR Contains([Nombre], '" + FiltroSC.EditValue + "')");
            //end autofiltro
        }

        private void CategoriagridView_CustomRowFilter(object sender, RowFilterEventArgs e)
        {
            if (FiltroSC.EditValue == null || Equals(FiltroSC.EditValue, String.Empty)) return;

            var view = (sender as GridView);
            var controller = view.DataController;

            e.Visible = !IsEmptyDetail(e.ListSourceRow, controller);

            e.Handled = true;
        }

        private bool IsEmptyDetail(int listSourceRow, BaseGridController controller)
        {
            var detail = controller.GetDetailList(listSourceRow, 0);

            if (detail == null) return false; //Es un registro que no tiene hijos aun

            var c = CriteriaOperator.Parse("Contains([Codigo], '" + FiltroSC.EditValue + "') OR Contains([Nombre], '" + FiltroSC.EditValue + "')");

            PropertyDescriptorCollection pdc;
            if (detail is ITypedList)
                pdc = (detail as ITypedList).GetItemProperties(null);
            else
                pdc = TypeDescriptor.GetProperties(detail.GetType().GetProperty("Item").PropertyType);
            var detailEvaluator = new ExpressionEvaluator(pdc, c, false);
            return detail.Cast<Producto>().All(row => !detailEvaluator.Fit(row));
        }

        //view de productos

        private void ProductogridView_ValidatingEditor(object sender, DevExpress.XtraEditors.Controls.BaseContainerValidateEditorEventArgs e)
        {
            var view = sender as GridView;

            if (view.FocusedColumn.FieldName == "Codigo" || view.FocusedColumn.FieldName == "Nombre")
            {
                var edit = view.ActiveEditor;
                if (e.Value != null && !e.Value.Equals(edit.OldEditValue)) //Modificando
                {
                    var prod = view.GetFocusedRow() as Producto;
                    if (prod.MovimientoDetalleReal.Any(p => !p.Movimiento.Turno.Cerrado))
                    {
                        e.ErrorText = "No puede cambiar este elemento a un producto que tiene movimientos Confirmados en un Turno Abierto";
                        e.Valid = false;
                    }
                }
            }

            if (view.FocusedColumn.FieldName == "Codigo" && e.Valid)
            {
                var edit = view.ActiveEditor;
                if (e.Value != null && !e.Value.Equals(edit.OldEditValue) &&
                    dc.Producto.Any(s => s.Codigo.Equals(e.Value))) // Modificando
                {
                    {
                        e.ErrorText = "Ya existe ese Código de Producto";
                        e.Valid = false;
                    }
                }
            }

            if (view.FocusedColumn.FieldName == "NoInventariado")
            {
                var edit = view.ActiveEditor as CheckEdit;
                var prod = view.GetFocusedRow() as Producto;
                if (edit.OldEditValue != null && e.Value != null && !edit.OldEditValue.Equals(e.Value) //modificando)
                    && prod.MovimientoDetalle.Any(p => !p.Movimiento.Turno.Cerrado)) //esta usado en algún movimiento de algún turno abierto) 
                {
                    e.ErrorText = "No puede cambiar este elemento a un producto que tiene movimientos en un Turno Abierto";
                    e.Valid = false;
                }
            }

            if (view.FocusedColumn.FieldName == "UnidadMedidaId")
            {
                var edit = view.ActiveEditor as LookUpEdit;
                var prod = view.GetFocusedRow() as Producto;
                if (edit.OldEditValue != null && e.Value != null && !edit.OldEditValue.Equals(e.Value) //modificando
                    && (prod.MovimientoDetalle.Any(p => !p.Movimiento.Turno.Cerrado) //esta usado en algún movimiento de algún turno abierto
                        || (prod.ProductoConformador.Any()
                            && Producto.EstaUsadoMiPadreEnturnoAbierto(dc, prod.ProductoId)))) //o es componente de algún producto que está usado en algún movimiento de algun turno abierto
                {
                    e.ErrorText = "No puede cambiar la UM a un producto si él o un ancestros tiene movimientos en un Turno Abierto";
                    e.Valid = false;
                }
            }

            if (view.FocusedColumn.FieldName == "EstadoRegistro")
            {
                var edit = view.ActiveEditor as LookUpEdit;
                var prod = view.GetFocusedRow() as Producto;
                if (edit.OldEditValue != null && e.Value != null && !edit.OldEditValue.Equals(e.Value) //modificando
                    && ((byte)e.Value != (byte)EstadoRegistro.Activo) //quitandolo de Activo
                    && prod.MovimientoDetalle.Any(p => !p.Movimiento.Turno.Cerrado)) //esta usado en algún movimiento de algún turno abierto
                {
                    e.ErrorText = "No puede cambiar el Estado a un producto que tiene movimientos en un Turno Abierto";
                    e.Valid = false;
                }
            }

            //validando imágen
            if (view.FocusedColumn.FieldName == "Imagen" && e.Value != null)
            {
                var imagen = ImagenHelper.GetImageFromBytes((byte[])e.Value);
                if (imagen.Width > 450 || imagen.Height > 450)
                {
                    e.ErrorText = "Imágen no debe exceder de 450 x 450 pixels";
                    e.Valid = false;
                }
            }
        }

        private void ProductogridView_ValidateRow(object sender, ValidateRowEventArgs e)
        {
            var view = sender as GridView;

            view.ClearColumnErrors();

            if (String.IsNullOrEmpty(view.GetFocusedRowCellValue("Nombre") as string))
            {
                e.Valid = false;
                view.SetColumnError(view.Columns["Nombre"], "El valor no puede estar vacío");
            }

            if (String.IsNullOrEmpty(view.GetFocusedRowCellValue("Abreviatura") as string))
            {
                e.Valid = false;
                view.SetColumnError(view.Columns["Abreviatura"], "El valor no puede estar vacío");
            }

            if ((int)view.GetFocusedRowCellValue("UnidadMedidaId") == 0)
            {
                e.Valid = false;
                view.SetColumnError(view.Columns["UnidadMedidaId"], "Debe seleccionar un UM de la lista");
            }

            //Chequeo que no desactive un producto o lo ponga No Inventariado si tiene saldos en inventario
            if (view.FocusedRowHandle != GridControl.NewItemRowHandle
                && ((byte)view.GetFocusedRowCellValue("EstadoRegistro") != (byte)EstadoRegistro.Activo
                        || (bool)view.GetFocusedRowCellValue("NoInventariado")))
            {
                var prodId = (int)view.GetFocusedRowCellValue("ProductoId");

                if (dc.Inventario.Any(s => s.ProductoId == prodId && !(s.CantidadInicial == 0 && s.CantidadRebajada == 0 && s.Cantidad == 0)))
                {
                    e.Valid = false;

                    view.SetColumnError(null, " No puede cambiar el Estado a este producto\n" +
                                              " porque tiene existencias en inventario");


                }
            }


            //if ((bool)view.GetFocusedRowCellValue("ParaLaVenta") && (decimal)view.GetFocusedRowCellValue("PrecioVenta") == 0)
            //{
            //    e.Valid = false;
            //    view.SetColumnError(view.Columns["PrecioVenta"], "Si el producto es \"Para la Venta\" debe especificar un Precio de Venta");
            //}

            ////Si estoy modificando y activo que es un Producto NO Inventariado verifico que no sea componente de algún producto
            //if (view.FocusedRowHandle != GridControl.NewItemRowHandle && (bool)view.GetFocusedRowCellValue("NoInventariado")
            //    && new CajaDataContext().Producto.FirstOrDefault(s => s.ProductoId == (e.Row as Producto).ProductoId).ProductoConformador.Any())
            //{
            //    e.Valid = false;
            //    view.SetColumnError(view.Columns["NoInventariado"], "Este Producto no puede ser No Inventariado ya que es Componente de Producto Compuesto");
            //}
        }

        private void ProductogridView_RowUpdated(object sender, RowObjectEventArgs e)
        {
            //Actualizo el Listado de productos por si agregaron alguno este disponible su descripción en los grids
            productoBindingSource.DataSource = dc.Producto.OrderBy(o => o.Codigo);

            if (((Producto)e.Row).EstadoRegistro != (byte)EstadoRegistro.Activo || ((Producto)e.Row).NoInventariado)
            //si no está activo elimino los productos del inventario que no tienen cantidad 
            {
                dc.Inventario.DeleteAllOnSubmit(dc.Inventario.Where(s => s.ProductoId == ((Producto)e.Row).ProductoId && s.CantidadInicial == 0 && s.CantidadRebajada == 0 && s.Cantidad == 0));

                if (((Producto)e.Row).EstadoRegistro != (byte)EstadoRegistro.Activo)
                    // lo quito de Producto Area
                    dc.ProductoArea.DeleteAllOnSubmit(dc.ProductoArea.Where(s => s.ProductoId == ((Producto)e.Row).ProductoId));

                if (((Producto)e.Row).NoInventariado && ((Producto)e.Row).Componentes.Any())
                    //le quito los componentes
                    ((Producto)e.Row).Componentes.Clear();
            }

            dc.SubmitChanges();

            (sender as GridView).BestFitColumns();
        }

        private void ProductogridView_ShowingEditor(object sender, System.ComponentModel.CancelEventArgs e)
        {
            var view = sender as GridView;
            //Cancelo la edición del precio de costo si es un producto compuesto
            if (view.FocusedColumn.FieldName == "PrecioCosto" && view.GetFocusedRow() != null && ((Producto)view.GetFocusedRow()).Componentes.Any())
                e.Cancel = true;
        }

        private void ProductogridView_CellValueChanged(object sender, CellValueChangedEventArgs e)
        {
            var view = sender as GridView;
            if (e.Column.FieldName == "PrecioCosto")
                if (!view.IsFocusedView)
                {
                    //CellPaintHelper.CreateCellPaintHelper((GridView)sender, e.RowHandle, e.Column);
                    _helper = new FlashedCellsHelper((GridView)sender);
                    _helper.SetFlashSpeed(e.RowHandle, e.Column, 1000);
                }
                else //Se hizo una modificación directamente
                {
                    var producto = (Producto)view.GetFocusedRow();
                    if (producto.ProductoConformador.Any()) //Si es componente de algún producto recalculo el costo de los padres
                        Producto.RecalculaCostoDelPadre(producto);
                }
        }

        private void ProductogridView_MasterRowExpanded(object sender, CustomMasterRowEventArgs e)
        {
            var view = sender as GridView;

            var detailView = view.GetDetailView(e.RowHandle, e.RelationIndex) as GridView;

            detailView.BestFitColumns();
        }

        //Componentes
        private void ComponentesgridView_ShownEditor(object sender, EventArgs e)
        {
            var view = sender as GridView;

            if (view.FocusedColumn.FieldName == "ComponenteId" && view.ActiveEditor is SearchLookUpEdit)
            {
                var edit = (SearchLookUpEdit)view.ActiveEditor;

                var producto = (Producto)view.SourceRow; //Obtengo los datos del Padre (Producto)

                //var componentes = producto.Componentes.Where(s => edit.EditValue == null || s.ComponenteId != (int)edit.EditValue).Select(s => s.ComponenteId).ToList();
                var componentes = dc.ProductoConformador.Where(s => s.ProductoId == producto.ProductoId).ToList().Select(s => s.ComponenteId).Where(s => edit.EditValue == null || s != (int)edit.EditValue).ToList();
                componentes.Add(producto.ProductoId); //Obtengo una lista de los productos que ya están y el producto padre para excluirlos de los que podemos mostrar

                var prods = dc.Producto.Where(p => p.EstadoRegistro == (byte)EstadoRegistro.Activo /*&& !p.NoInventariado*/).ToList().Where(p => !componentes.Exists(c => c == p.ProductoId)).OrderBy(o => o.Codigo);

                edit.Properties.DataSource = new BindingSource(prods, "");
            }
        }

        private void ProductorepositoryItemSearchLookUpEdit_EditValueChanged(object sender, EventArgs e)
        {
            var detailView = CategoriaProductogridControl.FocusedView as ColumnView;

            var editor = sender as SearchLookUpEdit;

            if (editor != null)
            {
                var view = editor.Properties.View;

                //var producto = view.GetRow(view.FocusedRowHandle) as Producto;
                var producto = view.GetFocusedRow() as Producto;
                if (producto == null) return;

                //Fuerzo a Refrezcar la relación con Producto, de lo contrario da error LINQ ERROR
                //if (detailView.FocusedRowHandle != GridControl.NewItemRowHandle)
                ((ProductoConformador)detailView.GetFocusedRow()).ProductoPrimario = producto;

                //Si no hago esto no me salva el cambio cuando es un nuevo registro. Parece ERROR del DEVExpress
                detailView.SetFocusedRowCellValue("ComponenteId", producto.ProductoId);

                detailView.SetFocusedRowCellValue("UnidadMedidaId", producto.UnidadMedidaId);

                detailView.FocusedColumn = detailView.Columns["Cantidad"];
            }
        }

        //UM de Producto y de conformados
        private void UMrepositoryItemLookUpEdit_EditValueChanged(object sender, EventArgs e)
        {
            var detailView = CategoriaProductogridControl.FocusedView as ColumnView;

            if (detailView.FocusedRowHandle == GridControl.NewItemRowHandle) return;

            var editor = sender as LookUpEdit;

            if (editor == null) return;

            //Fuerzo a Refrezcar la relación con UM, de lo contrario da error LINQ ERROR
            if (detailView.Name == "ProductogridView")
                ((Producto)detailView.GetFocusedRow()).UnidadMedida = editor.GetSelectedDataRow() as CajaComun.Datos.UnidadMedida;
            else
                ((ProductoConformador)detailView.GetFocusedRow()).UnidadMedida = editor.GetSelectedDataRow() as CajaComun.Datos.UnidadMedida;
        }

        private void ComponentesgridView_ValidateRow(object sender, ValidateRowEventArgs e)
        {
            var view = sender as GridView;

            view.ClearColumnErrors();

            //verifico que no este usado él padre o algún ancestro en un turno abierto
            var prod = view.SourceRow as Producto;
            if (prod.MovimientoDetalle.Any(p => !p.Movimiento.Turno.Cerrado) || Producto.EstaUsadoMiPadreEnturnoAbierto(dc, prod.ProductoId))
            //esta usado en algún movimiento de algún turno abierto
            //o es componente de algún producto que está usado en algún movimiento de algun turno abierto
            {
                view.SetColumnError(null, "No puede realizar cambios ya que el producto padre o un ancestro tiene movimientos sin confirmar en un Turno Abierto");
                e.Valid = false;
                return;
            }

            if ((int)view.GetFocusedRowCellValue("ComponenteId") == 0)
            {
                e.Valid = false;
                view.SetColumnError(view.Columns["ComponenteId"], "Debe seleccionar un producto de la lista");
            }

            if ((int)view.GetFocusedRowCellValue("UnidadMedidaId") == 0)
            {
                e.Valid = false;
                view.SetColumnError(view.Columns["UnidadMedidaId"], "Debe seleccionar un UM de la lista");
            }

            if ((decimal)view.GetFocusedRowCellValue("Cantidad") <= 0)
            {
                e.Valid = false;
                view.SetColumnError(view.Columns["Cantidad"], "Se requiere un valor mayor que 0");
            }
        }

        private void CategoriaProductogridControl_BeforeRowDeleting(object sender, Controles.BeforeEventArgs e)
        {
            var view = sender as GridView;

            if (view != null && view.Name == "ComponentesgridView")
            {
                var prod = view.SourceRow as Producto;
                if (prod.MovimientoDetalle.Any(p => !p.Movimiento.Turno.Cerrado) || Producto.EstaUsadoMiPadreEnturnoAbierto(dc, prod.ProductoId))
                //esta usado en algún movimiento de algún turno abierto
                //o es componente de algún producto que está usado en algún movimiento de algun turno abierto
                {
                    view.SetColumnError(null, "No puede realizar cambios ya que el producto padre o un ancestro tiene movimientos en un Turno Abierto");
                    e.Cancel = true;
                }
            }
        }


        private void CategoriaProductogridControl_OnDeleted(object sender, Controles.AfterEventArgs e)
        {
            var view = sender as GridView;

            if (view != null && view.Name == "ComponentesgridView")
            {
                var producto = (Producto)view.SourceRow; //Obtengo los datos del Padre (Producto)

                if (!producto.Componentes.Any()) //Verifico si eliminó todos los componentes
                {
                    var productoArea = dc.ProductoArea.FirstOrDefault(s => s.ProductoId == producto.ProductoId);
                    if (productoArea != null) //Si ya no tiene componentes no puede estar en ProductoArea
                        dc.ProductoArea.DeleteOnSubmit(productoArea);
                }

                ActualizaCostoProducto(view.ParentView as GridView, producto, view.SourceRowHandle);
            }
        }

        private void ActualizaCostoProducto(ColumnView view, Producto producto, int rowHandle)
        {
            var costoAnterior = producto.PrecioCosto;
            producto.PrecioCosto = producto.Componentes.Sum(componente => componente.ProductoPrimario.EstadoRegistro == (byte)EstadoRegistro.Activo ? componente.ProductoPrimario.PrecioCosto * componente.Cantidad : 0);
            if (costoAnterior != producto.PrecioCosto && producto.ProductoConformador.Any()) //Si cambio el costo y es componente de otro producto lo cambio
                Producto.RecalculaCostoDelPadre(producto);
            view.SetRowCellValue(rowHandle, "PrecioCosto", producto.PrecioCosto);

            //dc.SaveChanges();
            dc.SubmitChanges(TipoSubmit.SinBitacora);

        }

        private void ComponentesgridView_RowUpdated(object sender, RowObjectEventArgs e)
        {
            //Recalculo el Precio de costo del Producto Padre según sus Componentes
            var view = sender as GridView;
            var productoPadre = view.SourceRow as Producto;

            ActualizaCostoProducto(view.ParentView as GridView, productoPadre, view.SourceRowHandle);

            view.BestFitColumns();
        }

        private void ImprimirExcelButton_Click(object sender, EventArgs e)
        {
            DevExpressHelper.ShowPreview(CategoriaProductogridControl, "Productos", true);
        }


        #region Drag and Drop

        GridHitInfo downHitInfo = null;
        GridView sourceView = null;

        private void gridView_MouseDown(object sender, System.Windows.Forms.MouseEventArgs e)
        {
            var view = sender as GridView;
            downHitInfo = null;
            sourceView = null;

            var hitInfo = view.CalcHitInfo(new Point(e.X, e.Y));
            if (ModifierKeys != Keys.None)
                return;
            if (e.Button == MouseButtons.Left && hitInfo.InRow && hitInfo.RowHandle != GridControl.NewItemRowHandle)
            {
                downHitInfo = hitInfo;
                sourceView = view;
            }
        }

        private void gridView_MouseMove(object sender, System.Windows.Forms.MouseEventArgs e)
        {
            var view = sender as GridView;
            if (e.Button == MouseButtons.Left && downHitInfo != null)
            {
                Size dragSize = SystemInformation.DragSize;
                var dragRect = new Rectangle(new Point(downHitInfo.HitPoint.X - dragSize.Width / 2,
                    downHitInfo.HitPoint.Y - dragSize.Height / 2), dragSize);

                if (!dragRect.Contains(new Point(e.X, e.Y)))
                {
                    view.GridControl.DoDragDrop(downHitInfo, DragDropEffects.All);
                    downHitInfo = null;
                }
            }
        }

        private void gridControl_DragOver(object sender, DragEventArgs e)
        {
            e.Effect = e.Data.GetDataPresent(typeof(GridHitInfo)) ? DragDropEffects.Move : DragDropEffects.None;
            _autoScrollHelper.ScrollIfNeeded();
        }

        private void gridControl_DragDrop(object sender, System.Windows.Forms.DragEventArgs e)
        {
            var grid = sender as GridControl;

            var targetView = grid.GetViewAt(new Point(e.X, e.Y)) as GridView;

            if (sourceView == null || sourceView.Name != "ProductogridView"
                || targetView == null || targetView.Name != "ProductogridView" || sourceView.SourceRow == targetView.SourceRow) return;

            //Source:
            var sourceRow = (e.Data.GetData(typeof(GridHitInfo)) as GridHitInfo).RowHandle;

            var producto = sourceView.GetRow(sourceRow) as Producto;

            if (producto != null)
            {
                sourceView.DeleteRow(sourceRow);

                var ds = targetView.DataSource as IList<Producto>;

                ds.Add(producto);

                //dc.SaveChanges();
                dc.SubmitChanges(TipoSubmit.SinBitacora);

            }
        }


        #endregion

        private void GridView_CalcRowHeight(object sender, RowHeightEventArgs e)
        {
            if (!(sender is GridView view)) return;

            // Obtener el valor de la columna de imagen
            var imageValue = view.GetRowCellValue(e.RowHandle, "Imagen");

            if (imageValue != null)
            {
                // Si hay un valor (no nulo), establecer un alto fijo
                e.RowHeight = 115; // Altura fija en píxeles
            }
            else
            {
                // Si no hay valor, usar el alto por defecto
                e.RowHeight = -1; // Altura calculada automáticamente
            }
        }
    }
}
