using System;
using System.Windows.Forms;
using Caja.Herramientas;
using CajaComun;
using CajaComun.Datos;
using DevExpress.XtraGrid.Views.Grid;

namespace Caja.Interfaces
{
    public partial class TiposBilleteMenudo : Form
    {
        private CajaDataContext dc = new CajaDataContext();

        public TiposBilleteMenudo()
        {
            InitializeComponent();
        }

        private void BilleteMenudo_Load(object sender, EventArgs e)
        {
            BilleteMenudoGridControl.DContext = dc;
            BilleteMenudoBindingSource.DataSource = dc.TipoBilleteMenudo;
            EnumeradoEstadobindingSource.DataSource = Enumerado.EnumToList("CajaComun.EstadoRegistro", true);
            EnumeradoTipoBilleteMenudoBindingSource.DataSource = Enumerado.EnumToList("CajaComun.TipoBilleteMenudo", true);
        }

        private void BMgridView_ValidateRow(object sender, DevExpress.XtraGrid.Views.Base.ValidateRowEventArgs e)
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
        }

        private void BMgridView_InitNewRow(object sender, InitNewRowEventArgs e)
        {
            var view = sender as GridView;

            view.SetFocusedRowCellValue("Tipo", 1);
            view.SetFocusedRowCellValue("Valor", 0.01);
            view.SetFocusedRowCellValue("EstadoRegistro", 1);

        }
    }
}
