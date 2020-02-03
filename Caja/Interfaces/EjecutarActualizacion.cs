using System;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Caja.Controles;
using Caja.Herramientas;
using CajaComun;
using CajaComun.Datos;
using DevExpress.Skins;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using Telerik.WinControls;

namespace Caja.Interfaces
{
    public partial class EjecutarActualizacion : Form
    {
        private string fichero = string.Empty;
        private string _llaveEncriptacion = string.Empty;
        private CajaDataContext dc = new CajaDataContext();

        public EjecutarActualizacion()
        {
            InitializeComponent();
            _llaveEncriptacion = "!Pa5w03D#*";
        }

        private void EjecutarActualizacion_Load(object sender, EventArgs e)
        {
            var currentSkin = GridSkins.GetSkin(ActualizacionGridControl.LookAndFeel.ActiveLookAndFeel);
            var element = currentSkin[GridSkins.SkinViewCaption];
            labelControl1.BackColor = element.Color.BackColor;
            RestauraBindingSource.DataSource = dc.Actualizacion.OrderByDescending(o => o.NumeroActualizacion);
        }

        private void ExaminarButton_Click(object sender, EventArgs e)
        {
            var openFileDialog = new OpenFileDialog(); 
            openFileDialog.DefaultExt="*.egds || *.pegds";
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                FicherotextBox.Text = openFileDialog.FileName;
                fichero = openFileDialog.SafeFileName;
            }
            if (Path.GetExtension(openFileDialog.FileName) != ".egds" && Path.GetExtension(openFileDialog.FileName) != ".pegds")
                XtraMessageBox.Show(CajaComunWin.Herramientas.Globales.MsBoxLook(), "Debe seleccionar un archivo de actualización correcto.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void EncriptaradButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(fichero) || (Path.GetExtension(fichero) != ".egds" && Path.GetExtension(fichero) != ".pegds"))
            {
                XtraMessageBox.Show(CajaComunWin.Herramientas.Globales.MsBoxLook(), "Debe seleccionar un archivo de actualización correcto.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            EncriptaDesencripta.RespuestaActualizacion respuesta = null;
            try
            {
                CajaComunWin.Herramientas.ApplicationHelper.Wait(Globales.PantallaPrincipal, "Actualizando Base de Datos", "Por favor espere...", true);

                respuesta = EncriptaDesencripta.EjecutarActualizacion(fichero, _llaveEncriptacion, FicherotextBox.Text);
            }
            finally
            {
                CajaComunWin.Herramientas.ApplicationHelper.CloseWait();

                RestauraBindingSource.DataSource = dc.Actualizacion.OrderByDescending(o => o.NumeroActualizacion);
            }

            if (respuesta != null)
            {
                if (respuesta.TipoFichero == EncriptaDesencripta.TipoFichero.Simple)
                {
                    switch (respuesta.tipoResultado)
                    {
                        case EncriptaDesencripta.TipoResultado.Correcto:
                            XtraMessageBox.Show(CajaComunWin.Herramientas.Globales.MsBoxLook(), respuesta.mensaje, "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            break;
                        case EncriptaDesencripta.TipoResultado.Error:
                            XtraMessageBox.Show(CajaComunWin.Herramientas.Globales.MsBoxLook(), respuesta.mensaje, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            break;

                    }
                }
                else if (respuesta.TipoFichero == EncriptaDesencripta.TipoFichero.Incorrecto)
                {
                    XtraMessageBox.Show(CajaComunWin.Herramientas.Globales.MsBoxLook(), respuesta.mensaje, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else if (respuesta.TipoFichero == EncriptaDesencripta.TipoFichero.Multiple)
                {
                    XtraMessageBox.Show(CajaComunWin.Herramientas.Globales.MsBoxLook(), respuesta.mensaje, "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

            }
        }

    }
}
