using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Linq.Dynamic;
using System.Windows.Forms;
using Caja.Herramientas;
using CajaComun;
using CajaComun.Datos;
using DevExpress.Utils;
using DevExpress.XtraGrid.Views.Grid;

namespace Caja.Interfaces
{
    public partial class Cajas : Form
    {
        private CajaDataContext dc = new CajaDataContext();

        public Cajas()
        {
            InitializeComponent();
        }

        private void Cajas_Load(object sender, EventArgs e)
        {
            CajasGridControl.DContext = dc;
            
            CajasBindingSource.DataSource = dc.Caja.OrderBy(c=>c.NoCaja);

            areaBindingSource.DataSource = dc.Area.OrderBy(a=>a.NombreArea);

            EnumeradoEstadobindingSource.DataSource = Enumerado.EnumToList("CajaComun.EstadoRegistro", true);

            ImpresoraRepositoryItemComboBox.Items.AddRange(PrinterSettings.InstalledPrinters);

            CajasGridView.BestFitColumns();
        }

        private void CajaGridView_ValidateRow(object sender, DevExpress.XtraGrid.Views.Base.ValidateRowEventArgs e)
        {
            var view = sender as GridView;

            view.ClearColumnErrors();

            if (String.IsNullOrEmpty(view.GetFocusedRowCellValue("Descripcion") as string))
            {
                e.Valid = false;
                view.SetColumnError(view.Columns["Descripcion"], "El valor no puede estar vacío");
            }

            if ((int)view.GetFocusedRowCellValue("AreaId") == 0)
            {
                e.Valid = false;
                view.SetColumnError(view.Columns["AreaId"], "Debe seleccionar un área de la lista");
            }
        }

        private void CajaGridView_InitNewRow(object sender, InitNewRowEventArgs e)
        {
            var view = sender as GridView;

            var ultimaCaja = dc.Caja.Any() ? dc.Caja.Max(s => s.NoCaja) : 0;

            view.SetFocusedRowCellValue("NoCaja", ultimaCaja + 1);
            view.SetFocusedRowCellValue("AreaId", AreaRepositoryItemLookUpEdit.GetDataSourceValue("AreaId", 0));
            view.SetFocusedRowCellValue("PorcientoPropina", 0);
            view.SetFocusedRowCellValue("InventarioDeAreasComunes", true);
            view.SetFocusedRowCellValue("EstadoRegistro", 1);
        }

        private void CajasGridView_ValidatingEditor(object sender, DevExpress.XtraEditors.Controls.BaseContainerValidateEditorEventArgs e)
        {
            var view = sender as GridView;

            if(view.FocusedColumn.FieldName == "NoCaja")
            {
                var edit = view.ActiveEditor;
                if (!edit.OldEditValue.Equals(e.Value) && dc.Caja.Any(s=>s.NoCaja.Equals(e.Value)))
                {
                    e.ErrorText = "Ya existe ese Nro de Caja";
                    e.Valid = false;
                }
            }
        }

        private void CajasGridView_RowUpdated(object sender, DevExpress.XtraGrid.Views.Base.RowObjectEventArgs e)
        {
            if (Globales.NoCaja != null && ((CajaComun.Datos.Caja)e.Row).CajaId == Globales.NoCaja.CajaId)
                Globales.NoCaja = e.Row as CajaComun.Datos.Caja;
        }

        private void CajasBindingSource_ListChanged(object sender, System.ComponentModel.ListChangedEventArgs e)
        {
            //Si me borra la Caja Activa, la desactivo
            if (e.ListChangedType == ListChangedType.ItemDeleted && Globales.NoCaja != null)
                if (!CajasBindingSource.List.AsQueryable().Any("CajaId = @0", Globales.NoCaja.CajaId))
                    Globales.NoCaja = null;
        }

        private void CajaContextMenuStrip_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {
            switch (e.ClickedItem.Tag.ToString())
            {
                case "1":
                    Globales.NoCaja = CajasGridView.GetFocusedRow() as CajaComun.Datos.Caja;
                    break;
                case "2":
                    Globales.NoCaja = null;
                    break;
            }
        }

        private void CajasGridView_PopupMenuShowing(object sender, PopupMenuShowingEventArgs e)
        {
            if (e.MenuType == GridMenuType.Row && !(e.HitInfo.RowHandle < 0)
                && (Globales.Turno == null || String.IsNullOrEmpty(Globales.Turno.Cajas) ||
                    Globales.Turno.Cajas.Split(new[] {',', ' '}, StringSplitOptions.RemoveEmptyEntries).Select(n => Convert.ToInt32(n)).ToList().Contains(((CajaComun.Datos.Caja) CajasGridView.GetFocusedRow()).CajaId)))
                CajaContextMenuStrip.Show(MousePosition);
        }
    }
}
