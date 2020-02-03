using System;
using System.Linq;
using System.Windows.Forms;
using Caja.Herramientas;
using CajaComun;
using CajaComun.Datos;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;

namespace Caja.Interfaces
{
    public partial class TiposMoneda : Form
    {
        private CajaDataContext dc = new CajaDataContext();

        public TiposMoneda()
        {
            InitializeComponent();
        }

        private void TiposMoneda_Load(object sender, EventArgs e)
        {
            MonedasGridControl.DContext = dc;

            MonedasBindingSource.DataSource = dc.TipoMoneda;
            TipoBilleteMenudoBindingSource.DataSource = dc.TipoBilleteMenudo;
            EnumeradoEstadobindingSource.DataSource = Enumerado.EnumToList("CajaComun.EstadoRegistro", true);
        }

        private void TiposMonedaGridView_ValidateRow(object sender, DevExpress.XtraGrid.Views.Base.ValidateRowEventArgs e)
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

        private void GridView_InitNewRow(object sender, InitNewRowEventArgs e)
        {
            var view = sender as GridView;
           
            if (view.Name == "MonedasGridView")
                view.SetFocusedRowCellValue("IndiceConversion", 1);
            else
            {
                view.SetFocusedRowCellValue("TipoMonedaId", ((TipoMoneda)view.SourceRow).TipoMonedaId);
            }

            view.SetFocusedRowCellValue("EstadoRegistro", 1);
        }

        private void BilleteMonedaGridView_ValidateRow(object sender, DevExpress.XtraGrid.Views.Base.ValidateRowEventArgs e)
        {
            var view = sender as GridView;

            view.ClearColumnErrors();

            if (((int)view.GetFocusedRowCellValue("TipoBilleteMenudoId")) == 0)
            {
                e.Valid = false;
                view.SetColumnError(view.Columns["TipoBilleteMenudoId"], "Debe seleccionar un valor de la lista");
            }
        }

        private void BilleteMonedaGridView_ShownEditor(object sender, EventArgs e)
        {
            var view = sender as GridView;

            if (view.FocusedColumn.FieldName == "TipoBilleteMenudoId" && view.ActiveEditor is LookUpEdit)
            {
                var edit = (LookUpEdit)view.ActiveEditor;

                var moneda = (TipoMoneda)view.SourceRow; //Obtengo los datos del Padre (TipoMoneda)

                //Obtengo una lista de los billetes que ya están para excluirlos de los que podemos mostrar
                var usados = dc.MonedaBilleteMenudo.Where(s => s.TipoMonedaId == moneda.TipoMonedaId).ToList().Select(s => s.TipoBilleteMenudoId).Where(s => edit.EditValue == null || s != (int)edit.EditValue).ToList();

                var billetes = dc.TipoBilleteMenudo.Where(p => p.EstadoRegistro == (byte)EstadoRegistro.Activo).ToList().Where(p => !usados.Exists(c => c == p.TipoBilleteMenudoId)).OrderBy(o => o.Tipo).ThenByDescending(o=>o.Valor);

                edit.Properties.DataSource = new BindingSource(billetes, "");
            }
        }

        private void TipoBilleteMonedaRepositoryItemLookUpEdit_EditValueChanged(object sender, EventArgs e)
        {
            var detailView = MonedasGridControl.FocusedView as ColumnView;
            
            if (detailView.FocusedRowHandle == GridControl.NewItemRowHandle) return;
            
            var editor = sender as LookUpEdit;
            //Fuerzo a Refrezcar la relación con MenuItem, de lo contrario da error LINQ ERROR
            ((MonedaBilleteMenudo)detailView.GetFocusedRow()).TipoBilleteMenudo = (CajaComun.Datos.TipoBilleteMenudo)editor.GetSelectedDataRow();
        }
    }
}
