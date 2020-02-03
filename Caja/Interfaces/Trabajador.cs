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
    public partial class Trabajador : Form
    {
        public Trabajador()
        {
            InitializeComponent();
        }

        private void Trabajador_Load(object sender, EventArgs e)
        {
            var dc = new CajaDataContext();

            TrabajadoresGridControl.DContext = dc;

            TrabajadoresBindingSource.DataSource = dc.Trabajadores;
            EnumeradoEstadobindingSource.DataSource = Enumerado.EnumToList("CajaComun.EstadoRegistro", true);
            PagoSegunbindingSource.DataSource = Enumerado.EnumToList("CajaComun.PagoSegun", true);
            CargobindingSource.DataSource = dc.UsuarioCargo.Where(w => w.EstadoRegistro == (int) EstadoRegistro.Activo);
            AreabindingSource.DataSource = dc.Area.Where(w => w.EstadoRegistro == (int)EstadoRegistro.Activo);
        }

        private void TrabajadoresGridView_InitNewRow(object sender, InitNewRowEventArgs e)
        {
            var view = sender as GridView;

            view.SetFocusedRowCellValue("EstadoRegistro", 1);
           
        }
    }
}
