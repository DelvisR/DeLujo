using System;
using System.Data.Linq;
using System.Linq;
using System.Windows.Forms;
using Caja.Controles;
using Caja.Herramientas;
using CajaComun;
using CajaComun.Datos;
using DevExpress.XtraGrid.Views.Grid;

namespace Caja.Interfaces
{
    public partial class ClienteSuministradores : Form
    {
        private CajaDataContext dc = new CajaDataContext();

        public ClienteSuministradores()
        {
            InitializeComponent();
        }

        private void ClienteSuministradores_Load(object sender, EventArgs e)
        {
            ClienteSuministradoresGridControl.DContext = dc;

            ClienteSuministradoresBindingSource.DataSource = dc.ClienteSuministrador;
            EnumeradoEstadobindingSource.DataSource = Enumerado.EnumToList("CajaComun.EstadoRegistro", true);
            EnumeradoTipoClientesuministradorBindingSource.DataSource = Enumerado.EnumToList("CajaComun.TipoClienteSuministrador", true);
        }

        private void ClienteSuministradoresGridView_ValidatingEditor(object sender, DevExpress.XtraEditors.Controls.BaseContainerValidateEditorEventArgs e)
        {
            var view = sender as GridView;

            if (view.FocusedColumn.FieldName == "Codigo")
            {
                var edit = view.ActiveEditor;
                if (e.Value != null && !e.Value.Equals(edit.OldEditValue) && dc.ClienteSuministrador.Any(s => s.Codigo.Equals(e.Value)))
                {
                    e.ErrorText = "Ya existe ese Código de Entidad";
                    e.Valid = false;
                }
            }
        }

        private void CSgridView_ValidateRow(object sender, DevExpress.XtraGrid.Views.Base.ValidateRowEventArgs e)
        {
            var view = sender as GridView;

            view.ClearColumnErrors();

            if (String.IsNullOrEmpty(view.GetFocusedRowCellValue("Codigo") as string))
            {
                e.Valid = false;
                view.SetColumnError(view.Columns["Codigo"], "El valor no puede estar vacío");
            }

            if (String.IsNullOrEmpty(view.GetFocusedRowCellValue("Nombre") as string))
            {
                e.Valid = false;
                view.SetColumnError(view.Columns["Nombre"], "El valor no puede estar vacío");
            }

            if (String.IsNullOrEmpty(view.GetFocusedRowCellValue("Identificacion") as string))
            {
                e.Valid = false;
                view.SetColumnError(view.Columns["Identificacion"], "El valor no puede estar vacío");
            }
        }

        private void CSgridView_InitNewRow(object sender, InitNewRowEventArgs e)
        {
            var view = sender as GridView;

            view.SetFocusedRowCellValue("EstadoRegistro", 1);
            view.SetFocusedRowCellValue("Tipo", 3);
        }

 
    }
}
