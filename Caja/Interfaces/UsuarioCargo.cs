using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using CajaComun;
using CajaComun.Datos;
using DevExpress.XtraGrid.Views.Grid;

namespace Caja.Interfaces
{
    public partial class UsuarioCargo : Form
    {
        public UsuarioCargo()
        {
            InitializeComponent();
        }

        private void UsuarioCargo_Load(object sender, EventArgs e)
        {
            var dc = new CajaDataContext();

            CargoGridControl.DContext = dc;

            UsuarioCargoBindingSource.DataSource = dc.UsuarioCargo;
            EnumeradoEstadobindingSource.DataSource = Enumerado.EnumToList("CajaComun.EstadoRegistro", true);
        }

        private void UsuarioCargoGridView_InitNewRow(object sender, InitNewRowEventArgs e)
        {
            var view = sender as GridView;

            view.SetFocusedRowCellValue("EstadoRegistro", 1);
        }

        private void UsuarioCargoGridView_ValidateRow(object sender, DevExpress.XtraGrid.Views.Base.ValidateRowEventArgs e)
        {
            var view = sender as GridView;

            view.ClearColumnErrors();

            if (String.IsNullOrEmpty(view.GetFocusedRowCellValue("NombreCargo") as string))
            {
                e.Valid = false;
                view.SetColumnError(view.Columns["NombreCargo"], "El valor no puede estar vacío");
            }

            if (String.IsNullOrEmpty(view.GetFocusedRowCellValue("Codigo") as string))
            {
                e.Valid = false;
                view.SetColumnError(view.Columns["Codigo"], "El valor no puede estar vacío");
            }
        }
    }
}
