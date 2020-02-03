using System;
using System.Data.Linq;
using System.Windows.Forms;
using Caja.Controles;
using Caja.Herramientas;
using CajaComun;
using CajaComun.Datos;
using DevExpress.XtraGrid.Views.Grid;

namespace Caja.Interfaces
{
    public partial class UnidadMedida : Form
    {
        private CajaDataContext dc = new CajaDataContext();

        public UnidadMedida()
        {
            InitializeComponent();
        }

        private void UnidadMedida_Load(object sender, EventArgs e)
        {
            UMgridControl.DContext = dc;
            
            unidadMedidaBindingSource.DataSource = dc.UnidadMedida;
            EnumeradoEstadobindingSource.DataSource = Enumerado.EnumToList("CajaComun.EstadoRegistro", true);
        }

        private void UMgridView_ValidateRow(object sender, DevExpress.XtraGrid.Views.Base.ValidateRowEventArgs e)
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

        private void UMgridView_InitNewRow(object sender, InitNewRowEventArgs e)
        {
            var view = sender as GridView;

            view.SetFocusedRowCellValue("EstadoRegistro", 1);
        }
    }
}
