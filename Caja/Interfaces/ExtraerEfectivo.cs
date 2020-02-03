using System;
using System.Linq;
using Caja.Herramientas;
using CajaComun;
using CajaComun.Datos;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;

namespace Caja.Interfaces
{
    public partial class ExtraerEfectivo : Telerik.WinControls.UI.ShapedForm
    {
        private CajaDataContext dc = new CajaDataContext();

        public ExtraerEfectivo()
        {
            InitializeComponent();

            ExtraccionGridControl.DContext = dc;

            tipoMonedaBindingSource.DataSource = dc.TipoMoneda.Where(s => s.EstadoRegistro == (byte)EstadoRegistro.Activo);

            ExtraccionBindingSource.DataSource = dc.ExtraccionEfectivo.Where(e => e.CajaId == Globales.NoCaja.CajaId && e.TurnoId == Globales.Turno.TurnoId);

            ExtraccionGridControl.ForceInitialize();

        }

        private void Button_ToolTipTextNeeded(object sender, Telerik.WinControls.ToolTipTextNeededEventArgs e)
        {
            switch (((Telerik.WinControls.UI.RadButtonElement)sender).Text)
            {
                case "&Imprimir":
                    e.ToolTipText = "Imprime la Extracción de Efectivo";
                    break;
                case "&Cerrar":
                    e.ToolTipText = "Cerrar esta pantalla";
                    break;
            }
        }

        private void ExtraccionEfectivoGridView_InitNewRow(object sender, DevExpress.XtraGrid.Views.Grid.InitNewRowEventArgs e)
        {
            var view = sender as GridView;

            view.SetFocusedRowCellValue("TurnoId", Globales.Turno.TurnoId);
            view.SetFocusedRowCellValue("CajaId", Globales.NoCaja.CajaId);
        }

        private void ExtraccionEfectivoGridView_ValidateRow(object sender, DevExpress.XtraGrid.Views.Base.ValidateRowEventArgs e)
        {
            var view = sender as GridView;

            view.ClearColumnErrors();

            if ((int)view.GetFocusedRowCellValue("TipoMonedaId") == 0)
            {
                e.Valid = false;
                view.SetColumnError(view.Columns["TipoMonedaId"], "Debe seleccionar una Moneda de la lista");
            }

            if ((decimal)view.GetFocusedRowCellValue("Valor") == 0)
            {
                e.Valid = false;
                view.SetColumnError(view.Columns["Valor"], "Debe especificar un Importe");
            }
        }

        private void radButton1_Click(object sender, EventArgs e)
        {
            DevExpressHelper.ShowPreview(ExtraccionGridControl, "Extracción de Efectivo");
        }

        private void TipoMonedaRepositoryItemLookUpEdit_EditValueChanged(object sender, EventArgs e)
        {
            if (ExtraccionEfectivoGridView.FocusedRowHandle == GridControl.NewItemRowHandle) return;
            
            var editor = sender as LookUpEdit;
            //Fuerzo a Refrezcar la relación con TipoMoneda, de lo contrario da error LINQ ERROR
            ((ExtraccionEfectivo)ExtraccionEfectivoGridView.GetFocusedRow()).TipoMoneda = (TipoMoneda)editor.GetSelectedDataRow();            
        }
    }
}
