using CajaComun;
using CajaComun.Datos;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using System;
using System.Linq;
using System.Windows.Forms;

namespace Caja.Interfaces
{
    public partial class Usuarios : Form
    {
        private CajaDataContext dc = new CajaDataContext();

        public Usuarios()
        {
            InitializeComponent();
        }

        private void Usuarios_Load(object sender, EventArgs e)
        {
            UsuarioGridControl.DContext = dc;

            usuarioBindingSource.DataSource = dc.Usuario.Where(u => GlobalesComunes.UsuarioActual.UsuarioId == 0 || u.EstadoRegistro != (byte)EstadoRegistro.NoVisible);
            EnumeradoEstadobindingSource.DataSource = Enumerado.EnumToList("CajaComun.EstadoRegistro", GlobalesComunes.UsuarioActual.UsuarioId != 0);
            rolBindingSource.DataSource = dc.Rol;
        }

        private void UsuarioGridView_ValidateRow(object sender, DevExpress.XtraGrid.Views.Base.ValidateRowEventArgs e)
        {
            var view = sender as GridView;

            view.ClearColumnErrors();

            if (String.IsNullOrEmpty(view.GetFocusedRowCellValue("NombreCompleto") as string))
            {
                e.Valid = false;
                view.SetColumnError(view.Columns["NombreCompleto"], "El valor no puede estar vacío");
            }

            if (String.IsNullOrEmpty(view.GetFocusedRowCellValue("NombreUsuario") as string))
            {
                e.Valid = false;
                view.SetColumnError(view.Columns["NombreUsuario"], "El valor no puede estar vacío");
            }

            if (String.IsNullOrEmpty(view.GetFocusedRowCellValue("Password") as string))
            {
                e.Valid = false;
                view.SetColumnError(view.Columns["Password"], "El valor no puede estar vacío");
            }
        }

        private void UsuarioGridView_InitNewRow(object sender, InitNewRowEventArgs e)
        {
            var view = sender as GridView;

            view.SetFocusedRowCellValue("EstadoRegistro", 1);
        }

        private void UsuarioGridView_CellValueChanged(object sender, DevExpress.XtraGrid.Views.Base.CellValueChangedEventArgs e)
        {
            if (e.Column.FieldName == "Password" && e.Value != null && !Convert.IsDBNull(e.Value))
            {
                UsuarioGridView.CellValueChanged -= UsuarioGridView_CellValueChanged;
                var view = sender as GridView;
                view.SetFocusedRowCellValue("Password", StringHelper.GetMd5Hash(e.Value.ToString()));
                UsuarioGridView.CellValueChanged += UsuarioGridView_CellValueChanged;
            }
        }

        private void PermisogridView_ShownEditor(object sender, EventArgs e)
        {
            var view = sender as GridView;

            if (view.FocusedColumn.FieldName == "RolId" && view.ActiveEditor is LookUpEdit)
            {
                var edit = (LookUpEdit)view.ActiveEditor;

                var usuario = (Usuario)view.SourceRow; //Obtengo los datos del Padre (Usuario)

                //Obtengo una lista de los roles que ya están para excluirlos de los que podemos mostrar
                var usados = usuario.UsuarioRol.Where(s => edit.EditValue == null || s.RolId != (int)edit.EditValue).Select(s => s.RolId).ToList();

                var roles = dc.Rol.ToList().Where(p => !usados.Exists(c => c == p.RolId));

                edit.Properties.DataSource = new BindingSource(roles, "");
            }
        }

        private void PermisogridView_ValidateRow(object sender, DevExpress.XtraGrid.Views.Base.ValidateRowEventArgs e)
        {
            var view = sender as GridView;

            view.ClearColumnErrors();

            if (((int)view.GetFocusedRowCellValue("RolId")) == 0)
            {
                e.Valid = false;
                view.SetColumnError(view.Columns["RolId"], "Debe seleccionar un valor de la lista");
            }
        }

        private void RolRepositoryItemLookUpEdit_EditValueChanged(object sender, EventArgs e)
        {
            var detailView = UsuarioGridControl.FocusedView as ColumnView;

            if (detailView.FocusedRowHandle == GridControl.NewItemRowHandle) return;

            var editor = sender as LookUpEdit;
            //Fuerzo a Refrezcar la relación con MenuItem, de lo contrario da error LINQ ERROR
            ((UsuarioRol)detailView.GetFocusedRow()).Rol = (Rol)editor.GetSelectedDataRow();
        }

        private void UsuarioGridView_CustomUnboundColumnData(object sender, CustomColumnDataEventArgs e)
        {
            if (e.Column.FieldName == "Borrar" && e.IsGetData && e.Value == null)
            {
                //Elimino boton de eliminar si es usuario no visible
                if ((sender as GridView).GetRowHandle(e.ListSourceRowIndex) >= 0 && (e.Row as Usuario).EstadoRegistro == (byte)EstadoRegistro.NoVisible)
                    e.Value = false;
            }
        }
    }
}
