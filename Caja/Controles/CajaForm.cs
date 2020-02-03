using System;
using System.Windows.Forms;
using Caja.Herramientas;

namespace Caja.Controles
{
    public class CajaForm : Form
    {
        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            CajaComunWin.Herramientas.ApplicationHelper.CloseWait();
        }
    }
}
