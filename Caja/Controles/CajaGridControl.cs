using Caja.Herramientas;
using Caja.Properties;
using CajaComun;
using CajaComun.Datos;
using DevExpress.Utils.Drawing;
using DevExpress.Utils.Menu;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Localization;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Caja.Controles
{
    /*
     NOTAS:
     * Este control permite agregar o no en una View determinada el boton de eliminar registro. 
     * A partir de esa tabla se buscan si no hay dependecias de ella y se activa a eliminación
     * Se debe establecer el DataContext en la propiedad "DContext" del Control para poder realizar las Salvas de las modificaciones
     */
    public class CajaGridControl : GridControl
    {
        public delegate void DeletingEventHandler(object sender, BeforeEventArgs e);
        public delegate void DeletedEventHandler(object sender, AfterEventArgs e);
        public delegate void PrintingEventHandler(object sender, BeforeEventArgs e);

        public event DeletingEventHandler BeforeRowDeleting;
        public event DeletedEventHandler AfterRowDeleted;
        /// <summary>
        /// Se incribe al Evento de Impresión del Control Grid
        /// </summary>
        public event PrintingEventHandler RowPrinting;

        [DefaultValue(""), Category("Caja"), Browsable(true),
         Description("Establecer los Nombres de las Views (separados por coma) donde desea agregar la columna de eliminación")]
        public string MostrarBotonEliminarEnViews { get; set; }

        [DefaultValue(""), Category("Caja"), Browsable(true),
         Description("Establecer los Nombres de las Views (separados por coma) donde desea agregar la columna de impresión")]
        public string MostrarBotonImprimirEnViews { get; set; }

        public CajaDataContext DContext { get; set; }

        [DefaultValue(false), Browsable(true), Category("Caja"),
         Description("Muestra Menu Contextual con la posibilidad de Mostrar/Ocultar columna")]
        public bool MenuColumnaActivo { get; set; }

        private ImageList borrarImageList;

        private RepositoryItemImageComboBox borrarRepositoryItemImageComboBox;
        private RepositoryItemButtonEdit imprimirRepositoryItemButtonEdit;

        public override void BeginInit()
        {
            base.BeginInit();

            if (DesignMode) return;

            Load += CajaGridControl_Load;
        }

        void CajaGridControl_Load(object sender, System.EventArgs e)
        {
            if (Globales.PantallaPrincipal != null)
                ToolTipController = Globales.PantallaPrincipal.CajaToolTipController;

            var soloLectura = FindForm() != null && FindForm().Tag != null && (byte)FindForm().Tag == (byte)TipoPermiso.Lectura;

            AllowDrop = !soloLectura;

            var nombresGridBorrar = String.IsNullOrEmpty(MostrarBotonEliminarEnViews) ? new string[] { } : MostrarBotonEliminarEnViews.Split(',');
            if (nombresGridBorrar.Any()) CrearRepositorioBorrar();

            var nombresGridImprimir = String.IsNullOrEmpty(MostrarBotonImprimirEnViews) ? new string[] { } : MostrarBotonImprimirEnViews.Split(',');
            if (nombresGridImprimir.Any()) CrearRepositorioImprimir();

            foreach (GridView view in ViewCollection)
            {
                if (nombresGridBorrar.Contains(view.Name)) //Creo columna de Borrado
                {
                    CrearColumnaBorrar(view);
                    view.CustomUnboundColumnData += view_CustomUnboundColumnData;
                    view.ShowingEditor += view_ShowingEditor;
                }

                if (nombresGridImprimir.Contains(view.Name)) //Creo columna de Imprimir
                {
                    CrearColumnaImprimir(view);
                }

                //Establezco tipo de acceso de las view
                if (soloLectura) //Si tipo Acceso es de Lectura
                {
                    view.OptionsBehavior.Editable = false;
                    view.OptionsView.NewItemRowPosition = NewItemRowPosition.None;
                }

                view.InvalidRowException += View_InvalidRowException; //Reseteo el tratamiento de errores
                view.CustomDrawRowIndicator += View_CustomDrawRowIndicator;
                view.RowCellStyle += View_RowCellStyle;

                if (!MenuColumnaActivo)
                    view.PopupMenuShowing += view_PopupMenuShowing; //Elimino posibilidad de Eliminar/Mostrar Columnas en Menú Contextual

                view.RowUpdated += View_RowUpdated;
                //Establezco tipofiltro checkbox
                foreach (var c in view.Columns.Cast<GridColumn>())
                {
                    c.OptionsFilter.FilterPopupMode = FilterPopupMode.CheckedList;
                }
            }
        }

        void CrearColumnaBorrar(GridView view)
        {

            var borrarGridColumn = view.Columns.AddField("Borrar");

            borrarGridColumn.VisibleIndex = view.Columns.Count;

            borrarGridColumn.ColumnEdit = borrarRepositoryItemImageComboBox;
            borrarGridColumn.MaxWidth = 25;
            borrarGridColumn.OptionsColumn.AllowGroup = DevExpress.Utils.DefaultBoolean.False;
            borrarGridColumn.OptionsColumn.AllowMove = false;
            borrarGridColumn.OptionsColumn.AllowShowHide = false;
            borrarGridColumn.OptionsColumn.AllowSize = false;
            borrarGridColumn.OptionsColumn.AllowSort = DevExpress.Utils.DefaultBoolean.False;
            borrarGridColumn.OptionsColumn.FixedWidth = true;
            borrarGridColumn.OptionsColumn.ShowCaption = false;
            borrarGridColumn.OptionsColumn.TabStop = false;
            borrarGridColumn.OptionsFilter.AllowAutoFilter = false;
            borrarGridColumn.OptionsFilter.AllowFilter = false;
            borrarGridColumn.Tag = view.Tag;
            borrarGridColumn.ToolTip = "Borrar renglón";
            borrarGridColumn.UnboundType = DevExpress.Data.UnboundColumnType.Boolean;
            borrarGridColumn.Visible = true;
            borrarGridColumn.Width = 25;
            borrarGridColumn.OptionsColumn.FixedWidth = true;
        }

        void CrearRepositorioBorrar()
        {
            borrarImageList = new System.Windows.Forms.ImageList { TransparentColor = System.Drawing.Color.Transparent };
            borrarImageList.Images.Add(Resources.Borrar16x16);

            borrarRepositoryItemImageComboBox = new DevExpress.XtraEditors.Repository.RepositoryItemImageComboBox();

            ((System.ComponentModel.ISupportInitialize)(borrarRepositoryItemImageComboBox)).BeginInit();

            borrarRepositoryItemImageComboBox.GlyphAlignment = DevExpress.Utils.HorzAlignment.Near;
            borrarRepositoryItemImageComboBox.Items.AddRange(new[] { new DevExpress.XtraEditors.Controls.ImageComboBoxItem("Borrar renglón", true, 0) });
            borrarRepositoryItemImageComboBox.Name = "BorrarRepositoryItemImageComboBox";
            borrarRepositoryItemImageComboBox.ShowDropDown = DevExpress.XtraEditors.Controls.ShowDropDown.Never;
            borrarRepositoryItemImageComboBox.ShowToolTipForTrimmedText = DevExpress.Utils.DefaultBoolean.True;
            borrarRepositoryItemImageComboBox.SmallImages = borrarImageList;

            ((System.ComponentModel.ISupportInitialize)(borrarRepositoryItemImageComboBox)).EndInit();

        }

        void CrearColumnaImprimir(GridView view)
        {
            var colImprimir = view.Columns.AddField("Imprimir");

            colImprimir.VisibleIndex = view.Columns.Count;
            colImprimir.ColumnEdit = imprimirRepositoryItemButtonEdit;
            colImprimir.Name = "colImprimir";
            colImprimir.OptionsColumn.AllowGroup = DevExpress.Utils.DefaultBoolean.False;
            colImprimir.OptionsColumn.AllowMove = false;
            colImprimir.OptionsColumn.AllowSort = DevExpress.Utils.DefaultBoolean.False;
            colImprimir.OptionsColumn.FixedWidth = true;
            colImprimir.OptionsColumn.ShowCaption = false;
            colImprimir.OptionsColumn.ShowInCustomizationForm = false;
            colImprimir.OptionsColumn.ShowInExpressionEditor = false;
            colImprimir.OptionsColumn.TabStop = false;
            colImprimir.OptionsFilter.AllowAutoFilter = false;
            colImprimir.OptionsFilter.AllowFilter = false;
            colImprimir.Tag = view.Tag;
            colImprimir.Visible = true;
            colImprimir.Width = 35;
        }

        void CrearRepositorioImprimir()
        {
            var imprimirSerializableAppearanceObject = new DevExpress.Utils.SerializableAppearanceObject
            {
                BackColor = System.Drawing.Color.Transparent,
                BackColor2 = System.Drawing.Color.Transparent,
                BorderColor = System.Drawing.Color.Transparent
            };

            imprimirRepositoryItemButtonEdit = new RepositoryItemButtonEdit();

            imprimirSerializableAppearanceObject.Options.UseBackColor = true;
            imprimirSerializableAppearanceObject.Options.UseBorderColor = true;
            imprimirRepositoryItemButtonEdit.Buttons.Add(new EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Glyph, "", -1, true, true, false, DevExpress.XtraEditors.ImageLocation.MiddleCenter, Resources.print_24x24, new DevExpress.Utils.KeyShortcut((Keys.Control | Keys.P)), imprimirSerializableAppearanceObject, "Imprimir Registro (Ctrl + P)", null, null, true));
            imprimirRepositoryItemButtonEdit.ButtonsStyle = DevExpress.XtraEditors.Controls.BorderStyles.Office2003;
            imprimirRepositoryItemButtonEdit.Name = "ImprimirRepositoryItemButtonEdit";
            imprimirRepositoryItemButtonEdit.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.HideTextEditor;

            imprimirRepositoryItemButtonEdit.ButtonClick += ImprimirRepositoryItemButtonEditOnButtonClick;
            imprimirRepositoryItemButtonEdit.Enter += ImprimirRepositoryItemButtonEditOnButtonClick;
        }

        private void ImprimirRepositoryItemButtonEditOnButtonClick(object sender, EventArgs args)
        {
            var view = FocusedView as GridView;

            var row = view.GetFocusedRow();

            //Verifico si se inscribieron al Evento RowPrinting
            if (RowPrinting != null)
            {
                var printingEventArgs = new BeforeEventArgs { Cancel = false, OriginalObject = row }; //Creo parámetro

                RowPrinting(sender, printingEventArgs); //Disparo Evento

                if (printingEventArgs.Cancel) return; //Chequeo Resultado
            }
        }

        public void SalvarDatos()
        {
            if (DContext != null)
                try
                {
                    DContext.SubmitChanges(TipoSubmit.CamposControlyBitacora);
                }
                catch (Exception e)
                {
                    ExceptionHelper.TrataException(e);
                }
        }

        void View_InvalidRowException(object sender, InvalidRowExceptionEventArgs e)
        {
            e.ExceptionMode = ExceptionMode.NoAction;
        }

        //Elimina del menu de las columnas del Grid las opciones de Mostrar/Ocultar columna y agrupación
        void view_PopupMenuShowing(object sender, DevExpress.XtraGrid.Views.Grid.PopupMenuShowingEventArgs e)
        {
            if (e.MenuType == GridMenuType.Column)
            {
                FindRemoveItem(e.Menu, GridStringId.MenuColumnColumnCustomization);
                FindRemoveItem(e.Menu, GridStringId.MenuColumnRemoveColumn);
                if (!(sender as GridView).OptionsCustomization.AllowGroup)
                    FindRemoveItem(e.Menu, GridStringId.MenuGroupPanelShow);
            }
        }

        void FindRemoveItem(DevExpress.XtraGrid.Menu.GridViewMenu menu, GridStringId gridStringId)
        {
            foreach (DXMenuItem item in menu.Items)
                if (item.Caption == GridLocalizer.Active.GetLocalizedString(gridStringId))
                {
                    menu.Items.Remove(item);
                    return;
                }
        }

        void view_CustomUnboundColumnData(object sender, CustomColumnDataEventArgs e)
        {
            if (e.Column.FieldName == "Borrar" && e.IsGetData && e.Value == null)
            {
                //Se chequean todas las relaciones y se verifica si alguna de ellas tiene datos. 
                //Si hay alguna con datos es que ese renglón ya está usado por alguien y no lo permito eliminar

                e.Value = (sender as GridView).GetRowHandle(e.ListSourceRowIndex) != NewItemRowHandle && !e.Row.TieneDatosLasTablasRelacionadas();
            }
        }

        void view_ShowingEditor(object sender, System.ComponentModel.CancelEventArgs e)
        {
            var view = sender as GridView;

            if (view.FocusedColumn.FieldName == "Borrar")
            {
                e.Cancel = true;

                var row = view.GetFocusedRow();

                //Verifico si se inscribieron al Evento BeforeRowDeleting
                if (BeforeRowDeleting != null)
                {
                    var deletingEventArgs = new BeforeEventArgs { Cancel = false, OriginalObject = row }; //Creo parámetro

                    BeforeRowDeleting(sender, deletingEventArgs); //Disparo Evento

                    if (deletingEventArgs.Cancel) return; //Chequeo Resultado
                }

                if (view.GetFocusedRowCellValue("Borrar") != null && (bool)view.GetFocusedRowCellValue("Borrar") && XtraMessageBox.Show(CajaComunWin.Herramientas.Globales.MsBoxLook(), "¿Confirma que desea Borrar este renglón?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
                {
                    //Salvo los valores originales de los Ids de las relaciones porque Linq los pone en 0 cuando borras
                    var originalObject = row.MemberwiseClone();

                    EliminarRegistro(view);

                    //Verifico si se inscribieron al Evento AfterRowDeleted
                    if (AfterRowDeleted != null)
                    {
                        var deletedEventArgs = new AfterEventArgs { Result = originalObject }; //Creo parámetro

                        AfterRowDeleted(sender, deletedEventArgs); //Disparo Evento
                    }
                }
            }
        }

        void EliminarRegistro(GridView view)
        {
            view.DeleteRow(view.FocusedRowHandle);
            SalvarDatos();
        }

        void View_RowUpdated(object sender, RowObjectEventArgs e)
        {
            SalvarDatos();
        }

        /// <summary>
        /// Dibujo un icono diferente (rojo) en el inicio de la fila indicando error. El que trae por defecto esta muy pequeño y negro
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void View_CustomDrawRowIndicator(object sender, RowIndicatorCustomDrawEventArgs e)
        {
            var view = sender as GridView;

            if (e.RowHandle != NewItemRowHandle && e.Info.IsRowIndicator && e.Info.Kind == IndicatorKind.Row
                && e.RowHandle == view.FocusedRowHandle && view.GetColumnError(null) != String.Empty)
            {
                DevExpress.Utils.ImageCollection imageColl = e.Info.ImageCollection as DevExpress.Utils.ImageCollection;
                imageColl.AddImage(global::Caja.Properties.Resources.cancel_16x16, "Error_Icon");
                e.Info.ImageIndex = imageColl.Images.Count - 1;

            }
        }

        /// <summary>
        /// Pongo la cenda en rojo cuando hay error.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void View_RowCellStyle(object sender, RowCellStyleEventArgs e)
        {
            var view = sender as GridView;
            if (e.RowHandle != NewItemRowHandle && e.RowHandle == view.FocusedRowHandle && view.GetColumnError(null) != string.Empty)
            {
                e.Appearance.BackColor = Color.Salmon;
                e.Appearance.BackColor2 = Color.SeaShell;
            }
        }
    }

    public class BeforeEventArgs : EventArgs
    {
        public bool Cancel { get; set; }

        public object OriginalObject { get; set; }
    }

    public class AfterEventArgs : EventArgs
    {
        public object Result { get; set; }
    }
}
