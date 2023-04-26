using System;
using System.Diagnostics;
using System.Linq;
using System.Windows.Forms;
using Caja.Herramientas;
using CajaComun;
using CajaComun.Datos;
using CajaComunWin.Herramientas;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using Globales = Caja.Herramientas.Globales;

namespace Caja.Interfaces
{
    public partial class Importar : Form
    {
        public Importar()
        {
            InitializeComponent();

            TipoComboBoxEdit.Properties.Items.AddRange(Enumerado.EnumToList("CajaComun.TipoFichero", true).Select(s => s.Value).ToList());

            ImportarxtraOpenFileDialog.Filter = @"Ficheros comprimidos (*.zip)|*.zip";
        }

        private void ExportarRadButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(PathButtonEdit.Text))
            {
                XtraMessageBox.Show(CajaComunWin.Herramientas.Globales.MsBoxLook(), "¡¡ Debe seleccionar un fichero !!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                PathButtonEdit.Focus();
                return;
            }

            var seleccion = Enum.Parse(typeof(TipoFichero), TipoComboBoxEdit.SelectedItem.ToString());

            if (!seleccion.Equals(TipoFichero.Nomencladores) && AppHelper.ObtenerTurnoActual() == null)
            {
                XtraMessageBox.Show(CajaComunWin.Herramientas.Globales.MsBoxLook(), "¡¡ Debe tener un turno abierto para realizar esta importación !!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                PathButtonEdit.Focus();
                return;
            }

            try
            {
                var resultado = "";

                using (new Wait(Globales.PantallaPrincipal, "Importando Información", "Por favor espere...", true))
                {
                    switch (seleccion)
                    {
                        case TipoFichero.Nomencladores:
                            resultado = ImportarExportar.RestaurarNomencladores(PathButtonEdit.Text);
                            break;
                        case TipoFichero.Ventas:
                            ImportarExportar.ImportarVentas(PathButtonEdit.Text);
                            break;
                        case TipoFichero.Transferencias:
                            break;
                        default:
                            throw new ArgumentOutOfRangeException();
                    }
                }

                var msg = "<b>Proceso de Importación realizado</b>." + (resultado != "" ? "<br><br>" + resultado : "");
                
                XtraMessageBox.Show(CajaComunWin.Herramientas.Globales.MsBoxLook(), msg, "Información", MessageBoxButtons.OK, MessageBoxIcon.Information, DefaultBoolean.True);

            }
            catch (CajaException exception)
            {
                XtraMessageBox.Show(CajaComunWin.Herramientas.Globales.MsBoxLook(), exception.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PathButtonEdit_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            ShowOpenFileDialog();
        }

        private void PathButtonEdit_Click(object sender, EventArgs e)
        {
            ShowOpenFileDialog();
        }

        void ShowOpenFileDialog()
        {
            if (ImportarxtraOpenFileDialog.ShowDialog() == DialogResult.OK)
            {
                // Get the path of specified file.
                PathButtonEdit.Text = ImportarxtraOpenFileDialog.FileName;
            }
        }

        private void TipoComboBoxEdit_SelectedIndexChanged(object sender, EventArgs e)
        {
            PathButtonEdit.Text = "";
            ImportarxtraOpenFileDialog.FileName = "";
        }
    }
}
