using System;
using System.IO;
using System.Windows.Forms;
using Caja.Herramientas;
using CajaComun;
using DevExpress.XtraEditors;

namespace Caja.Interfaces
{
    public partial class EncriptarSql : Form
    {
        private string fichero = string.Empty;

        public EncriptarSql()
        {
            InitializeComponent();
            
        }

        private void ExaminarButton_Click(object sender, EventArgs e)
        {
            var openFileDialog = new OpenFileDialog {DefaultExt = "*.sql"};
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                FicherotextBox.Text = openFileDialog.FileName;
                fichero = openFileDialog.SafeFileName;
            }
        }

        private void EncriptaradButton_Click(object sender, EventArgs e)
        {
            var camino = AppHelper.DevolverCaminoDocumentosComunes() + "\\_" + Guid.NewGuid();
            var directorioTemporalSalvas = Path.Combine(camino, "");
            var llaveEncriptacion = "!Pa5w03D#*";

            try
            {
                var respuesta = EncriptaDesencripta.GenerarFicheroSqlEncriptado(fichero, directorioTemporalSalvas, llaveEncriptacion, FicherotextBox.Text);

                XtraMessageBox.Show(CajaComunWin.Herramientas.Globales.MsBoxLook(), respuesta.mensaje, "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(CajaComunWin.Herramientas.Globales.MsBoxLook(), "Ha ocurrido un error en el proceso de Encriptado. \n\nDetalles: \n\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (Directory.Exists(directorioTemporalSalvas))
                    Directory.Delete(directorioTemporalSalvas, true); 
                this.Close();
            }
        }
    }
}

