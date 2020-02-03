using System;
using System.Data.Linq;
using System.Windows.Forms;
using Caja.Controles;
using Caja.Herramientas;
using CajaComun;
using CajaComun.Datos;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using System.Linq;

namespace Caja.Interfaces
{
    public partial class Roles : Form
    {
        private CajaDataContext dc = new CajaDataContext();

        public Roles()
        {
            InitializeComponent();
        }

        private void Roles_Load(object sender, EventArgs e)
        {
            RolesGridControl.DContext = dc;
            RolesBindingSource.DataSource = dc.Rol;
            EnumeradoEstadobindingSource.DataSource = Enumerado.EnumToList("CajaComun.EstadoRegistro", true);
            MenuItemBindingSource.DataSource = dc.MenuItem;
            EnumeradoTipoPermisoBindingSource.DataSource = Enumerado.EnumToList("CajaComun.TipoPermiso", true);
        }

        private void RolGridView_ValidateRow(object sender, DevExpress.XtraGrid.Views.Base.ValidateRowEventArgs e)
        {
            var view = sender as GridView;

            view.ClearColumnErrors();

            if (String.IsNullOrEmpty(view.GetFocusedRowCellValue("Nombre") as string))
            {
                e.Valid = false;
                view.SetColumnError(view.Columns["Nombre"], "El valor no puede estar vacío");
            }
        }

        private void RolGridView_InitNewRow(object sender, InitNewRowEventArgs e)
        {
            var view = sender as GridView;

            view.SetFocusedRowCellValue("EstadoRegistro", 1);
        }

        private void PermisogridView_ShownEditor(object sender, EventArgs e)
        {
            var view = sender as GridView;

            if (view.FocusedColumn.FieldName == "MenuItemId" && view.ActiveEditor is LookUpEdit)
            {
                var edit = (LookUpEdit)view.ActiveEditor;

                var rol = (Rol)view.SourceRow; //Obtengo los datos del Padre (Rol)

                //Obtengo una lista de los menues que ya están para excluirlos de los que podemos mostrar
                var usados = rol.Permiso.Where(s => edit.EditValue == null || s.MenuItemId != (int)edit.EditValue).Select(s => s.MenuItemId).ToList();

                var menues = dc.MenuItem.ToList().Where(p => p.EstadoRegistro == (byte)EstadoRegistro.Activo && !p.MenuItemHijos.Any() 
                                                          && !String.IsNullOrEmpty(p.Pantalla) && !usados.Exists(c => c == p.MenuItemId)).OrderBy(o => o.Orden);

                edit.Properties.DataSource = new BindingSource(menues, "");
            }
        }

        private void PermisogridView_ValidateRow(object sender, DevExpress.XtraGrid.Views.Base.ValidateRowEventArgs e)
        {
            var view = sender as GridView;

            view.ClearColumnErrors();

            if (((int)view.GetFocusedRowCellValue("MenuItemId")) == 0)
            {
                e.Valid = false;
                view.SetColumnError(view.Columns["MenuItemId"], "Debe seleccionar un valor de la lista");
            }

            if (((byte)view.GetFocusedRowCellValue("TipoPermiso")) == 0)
            {
                e.Valid = false;
                view.SetColumnError(view.Columns["TipoPermiso"], "Debe seleccionar un valor de la lista");
            }
        }

        private void MenuItemRepositoryItemLookUpEdit_EditValueChanged(object sender, EventArgs e)
        {
            var detailView = RolesGridControl.FocusedView as ColumnView;
            
            if (detailView.FocusedRowHandle == GridControl.NewItemRowHandle) return;
            
            var editor = sender as LookUpEdit;
            //Fuerzo a Refrezcar la relación con MenuItem, de lo contrario da error LINQ ERROR
            ((Permiso)detailView.GetFocusedRow()).MenuItem = (CajaComun.Datos.MenuItem)editor.GetSelectedDataRow();
        }
    }
}
