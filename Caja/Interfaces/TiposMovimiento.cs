using CajaComun;
using CajaComun.Datos;
using DevExpress.Data.ODataLinq.Helpers;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using System;
using System.Linq;
using System.Windows.Forms;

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
            tipoMovimientoBindingSource.DataSource = dc.TipoMovimiento.Select(s => new { s.TipoMovimientoId, s.Abreviatura }); //tipos de movs contrarios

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

            if (string.IsNullOrEmpty(view.GetFocusedRowCellValue("Nombre") as string))
            {
                e.Valid = false;
                view.SetColumnError(view.Columns["Nombre"], "El valor no puede estar vacío");
            }

            if (string.IsNullOrEmpty(view.GetFocusedRowCellValue("Abreviatura") as string))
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

        private void TiposMovimientoGridView_ShownEditor(object sender, EventArgs e)
        {
            var view = sender as GridView;

            if (view.FocusedColumn.FieldName == "MovimientoContrarioId" && view.ActiveEditor is LookUpEdit)
            {
                var edit = (LookUpEdit)view.ActiveEditor;

                var tipoOperacion = (byte?)view.GetRowCellValue(view.FocusedRowHandle, "TipoOperacion");

                var tiposMovs = dc.TipoMovimiento.Where(s =>
                    (tipoOperacion == null && false) || s.TipoOperacion != tipoOperacion).Select(s => new { s.TipoMovimientoId, s.Abreviatura });

                edit.Properties.DataSource = new BindingSource(tiposMovs, "");
            }
        }

        private void ContrarioItemLookUpEdit_ButtonClick(object sender, ButtonPressedEventArgs e)
        {
            if (e.Button.Kind == ButtonPredefines.Close)
            {
                ((TipoMovimiento)TiposMovimientoGridView.GetFocusedRow()).LimpiarMovimientoContrario();
                TiposMovimientoGridView.SetRowCellValue(TiposMovimientoGridView.FocusedRowHandle, "MovimientoContrarioId", null);
            }
        }

        private void ContrarioItemLookUpEdit_EditValueChanged(object sender, EventArgs e)
        {
            if (((ChangingEventArgs)e).NewValue == null)
                ((TipoMovimiento)TiposMovimientoGridView.GetFocusedRow()).LimpiarMovimientoContrario();
        }
    }
}
