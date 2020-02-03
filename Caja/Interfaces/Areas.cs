using System;
using System.Drawing.Printing;
using System.Linq;
using System.Windows.Forms;
using CajaComun;
using CajaComun.Datos;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Grid;

namespace Caja.Interfaces
{
    public partial class Areas : Form
    {
        private CajaDataContext dc = new CajaDataContext();

        public Areas()
        {
            InitializeComponent();
        }

        private void Areas_Load(object sender, EventArgs e)
        {
            AreasgridControl.DContext = dc;

            areasMedidaBindingSource.DataSource = dc.Area;
            TipAreabindingSource.DataSource = dc.TipoArea;
            ImpresoraRepositoryItemComboBox.Items.AddRange(PrinterSettings.InstalledPrinters);
            EnumeradoEstadobindingSource.DataSource = Enumerado.EnumToList("CajaComun.EstadoRegistro", true);
        }
        
        private void AreasgridView_ValidatingEditor(object sender, DevExpress.XtraEditors.Controls.BaseContainerValidateEditorEventArgs e)
        {
            var view = sender as GridView;

            if (view.FocusedColumn.FieldName == "Codigo")
            {
                var edit = view.ActiveEditor;
                if (e.Value != null && !e.Value.Equals(edit.OldEditValue) && dc.Area.Any(s => s.Codigo.Equals(e.Value)))
                {
                    e.ErrorText = "Ya existe ese Código de Área";
                    e.Valid = false;
                }
            }
        }

        private void AreasgridView_ValidateRow(object sender, DevExpress.XtraGrid.Views.Base.ValidateRowEventArgs e)
        {
            var view = sender as GridView;

            view.ClearColumnErrors();

            if (String.IsNullOrEmpty(view.GetFocusedRowCellValue("NombreArea") as string))
            {
                e.Valid = false;
                view.SetColumnError(view.Columns["NombreArea"], "El valor no puede estar vacío");
            }

            if (String.IsNullOrEmpty(view.GetFocusedRowCellValue("Codigo") as string))
            {
                e.Valid = false;
                view.SetColumnError(view.Columns["Codigo"], "El valor no puede estar vacío");
            }

            if (String.IsNullOrEmpty(view.GetFocusedRowCellValue("Abreviatura") as string))
            {
                e.Valid = false;
                view.SetColumnError(view.Columns["Abreviatura"], "El valor no puede estar vacío");
            }
        }

        private void AreasgridView_InitNewRow(object sender, InitNewRowEventArgs e)
        {
            var view = sender as GridView;

            view.SetFocusedRowCellValue("EstadoRegistro", 1);

            view.SetFocusedRowCellValue("EsInterna", true);
        }

        private void AreasgridView_CellValueChanged(object sender, DevExpress.XtraGrid.Views.Base.CellValueChangedEventArgs e)
        {
            if (e.Column.FieldName == "NombreImpresora" && e.Value != null && !Convert.IsDBNull(e.Value))
            {
                var view = sender as GridView;
                view.SetFocusedRowCellValue("TamanoPapel", null);
            }
        }

        private void AreasgridView_ShownEditor(object sender, EventArgs e)
        {
            var view = sender as GridView;

            if (view.FocusedColumn.FieldName == "TamanoPapel")
            {
                var editor = (ComboBoxEdit)view.ActiveEditor;

                printDocument1.PrinterSettings.PrinterName = (string)view.GetRowCellValue(view.FocusedRowHandle, view.Columns["NombreImpresora"]);

                editor.Properties.Items.AddRange((printDocument1.PrinterSettings.PaperSizes.Cast<PaperSize>().Select(papel => papel.PaperName)).ToList());
            }
        }


    }
}
