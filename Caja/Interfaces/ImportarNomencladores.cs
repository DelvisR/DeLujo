using System;
using System.IO;
using System.Windows.Forms;
using Caja.Herramientas;
using CajaComun;
using DevExpress.XtraEditors;
using Telerik.WinControls;

namespace Caja.Interfaces
{
    public partial class ImportarNomencladores : Form
    {
        private string fichero = string.Empty; 
        public ImportarNomencladores()
        {
            InitializeComponent();
        }

        private void ImportarNomencladores_Load(object sender, EventArgs e)
        {
            EnumeradoEstadobindingSource.DataSource = Enumerado.EnumToList("Caja.Herramientas.ExportarImportar", true);

            SeleccionRadDropDownList.DataSource = EnumeradoEstadobindingSource;
            SeleccionRadDropDownList.ValueMember = "Key";
            SeleccionRadDropDownList.DisplayMember = "Value";
        }

        private void EncriptaradButton_Click(object sender, EventArgs e)
        {
            var directorioTemporal = AppHelper.DevolverCaminoMisDocumentos() + @"\" + GlobalesComunes.UsuarioActual.NombreUsuario  + "_" + Guid.NewGuid()+ @"\";
            ImportarExportar.RestaurarNomencladores(fichero, directorioTemporal,FicherotextBox.Text);
            
        }

        private void ExaminarButton_Click(object sender, EventArgs e)
        {
      
            var openFileDialog = new OpenFileDialog {DefaultExt = ".zip"};
            openFileDialog.DefaultExt = "*.zip";
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                FicherotextBox.Text = openFileDialog.FileName;
                fichero = openFileDialog.SafeFileName;
            }
            if (Path.GetExtension(openFileDialog.FileName) != ".zip" && !Path.GetExtension(openFileDialog.FileName).Contains(SeleccionRadDropDownList.Text))
                XtraMessageBox.Show(CajaComunWin.Herramientas.Globales.MsBoxLook(), "Debe de seleccionar un archivo correcto.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
