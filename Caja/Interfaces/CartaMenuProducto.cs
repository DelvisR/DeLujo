using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Caja.Informes;
using DevExpress.XtraEditors;
using DevExpress.XtraPrinting.Native;

namespace Caja.Interfaces
{
    public partial class CartaMenuProducto : Form
    {
        public CartaMenuProducto()
        {
            InitializeComponent();
        }

        private void CartaMenu_Load(object sender, EventArgs e)
        {
            // Create a form to show a progress bar, 
            // and adjust its properties. 
            var form = new Form
                           {
                               FormBorderStyle = FormBorderStyle.None,
                               Size = new System.Drawing.Size(300, 25),
                               ShowInTaskbar = false,
                               StartPosition = FormStartPosition.CenterScreen,
                               TopMost = true
                           };

            // Create a ProgressBar along with its ReflectorBar. 
            var progressBar = new ProgressBarControl();
            var reflectorBar = new ReflectorBar(progressBar);

            // Add a progress bar to a form and show it. 
            form.Controls.Add(progressBar);
            progressBar.Dock = DockStyle.Fill;
            form.Show();

            var menuRpt = new MenuProductosXtraReport { NombreReporte = "Carta Menú" };

            try
            {
                menuRpt.PrintingSystem.ProgressReflector = reflectorBar;

                menuRpt.CreateDocument();
            }
            finally
            {
                menuRpt.PrintingSystem.ResetProgressReflector();
                form.Close();
                form.Dispose();
            }

            printingSystem1.Pages.AddRange(menuRpt.Pages);
        }
    }
}
