using System;
using System.Linq;
using System.Windows.Forms;
using Caja.Herramientas;
using CajaComun;
using CajaComun.Datos;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;

namespace Caja.Interfaces
{
    public partial class TiposMovimiento : Form
    {
        private CajaDataContext dc = new CajaDataContext();

        public TiposMovimiento()
        {
            InitializeComponent();
        }

        private void TiposMovimiento_Load(object sender, EventArgs e)
        {
            TiposMovimientoGridControl.DContext = dc;

            TiposMovimientoBindingSource.DataSource = dc.TipoMovimiento;
            EnumeradoTipoOperacionbindingSource.DataSource = Enumerado.EnumToList("CajaComun.TipoOperacion", true);
            EnumeradoEstadobindingSource.DataSource = Enumerado.EnumToList("CajaComun.EstadoRegistro", true);
            EnumeradoNomencladorbindingSource.DataSource = Enumerado.EnumToList("CajaComun.TipoNomenclador", true);
            EnumeradoGpoEstResbindingSource.DataSource = Enumerado.EnumToList("CajaComun.GrupoEstadoResultado", true);

            //TiposMovimientoGridView.BestFitColumns();
        }

        private void TiposMovimientoGridControl_InitNewRow(object sender, InitNewRowEventArgs e)
        {
            var view = sender as GridView;
            view.SetFocusedRowCellValue("TipoOperacion", 1);
            view.SetFocusedRowCellValue("Nomenclador", 1);
            view.SetFocusedRowCellValue("EstadoRegistro", 1);
        }

        private void TiposMovimientoGridControl_ValidateRow(object sender, ValidateRowEventArgs e)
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

        private void TiposMovimientoGridView_FocusedRowChanged(object sender, FocusedRowChangedEventArgs e)
        {
            var tipoMovimiento = TiposMovimientoGridView.GetFocusedRowCellValue("TipoMovimientoId");
            TiposMovimientoGridView.OptionsBehavior.Editable = tipoMovimiento == null || (int)tipoMovimiento != -1;
        }
    }
}
