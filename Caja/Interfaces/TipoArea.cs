using System;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Caja.Herramientas;
using CajaComun;
using CajaComun.Datos;

namespace Caja.Interfaces
{
    public partial class TipoArea : Form
    {
        public TipoArea()
        {
            InitializeComponent();
        }
        private void TipoArea_Load(object sender, EventArgs e)
        {
            var dc = new CajaDataContext();

            AreasgridControl.DContext = dc;

            TipoAreaBindingSource.DataSource = dc.TipoArea;

            EnumeradoEstadobindingSource.DataSource = Enumerado.EnumToList("CajaComun.EstadoRegistro", true);
        }
    }
}
