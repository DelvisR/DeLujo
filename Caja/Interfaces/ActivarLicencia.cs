using System;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Caja.Herramientas;
using CajaComun;
using CajaComun.Datos;

namespace Caja.Interfaces
{
    public partial class ActivarLicencia : DevExpress.XtraEditors.XtraForm
    {
        public ActivarLicencia()
        {
            InitializeComponent();

            using (var dc = new CajaDataContext())
            {
                var conf = dc.Configuracion.FirstOrDefault();
                if (conf == null)
                {
                    var moneda = dc.TipoMoneda.OrderBy(s => s.TipoMonedaId).FirstOrDefault() ?? new TipoMoneda { Nombre = "Peso", Abreviatura = "$", Foranea = false, FechaCreado = DateTime.Now, FechaModificado = DateTime.Now};
                    dc.TipoMoneda.InsertOnSubmit(moneda);
                    conf = new Configuracion { NombreCentro = "<<Nombre del Centro>>", NombreRecargo = "Propina", CaminoSalva = @"C:\Salva", MovimientoVentaId = -1, TipoMoneda = moneda, FechaCreado = DateTime.Now, FechaModificado = DateTime.Now };
                    dc.Configuracion.InsertOnSubmit(conf);
                    dc.SubmitChanges();
                }
                NombreCentroText.Text = conf.NombreCentro;
                IdentificadorLabel.Text = ManagerPcIdentifier.ServerValue();
            }

            CopyrightLabel.Text = AssemblyAttributeAccessors.AssemblyCopyright + Environment.NewLine + @"Todos los derechos reservados";
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            CajaComunWin.Herramientas.ApplicationHelper.CloseWait();
        }

        private void FicheroButtonEdit_Properties_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {

            if (e.Button.Index == 0) // examinar
            {
                var openFileDialog = new OpenFileDialog
                {
                    CheckFileExists = true,
                    Title = @"Seleccione Fichero de Licencia",
                    Filter = @"Archivos de Licencia | *.dlglic"
                };

                if (openFileDialog.ShowDialog() == DialogResult.OK && Path.GetExtension(openFileDialog.FileName) == ".dlglic")
                {
                    FicheroButtonEdit.Text = openFileDialog.FileName;
                    //fichero = openFileDialog.SafeFileName;
                }
            }
            else
            {
                if (string.IsNullOrEmpty(FicheroButtonEdit.Text) || !File.Exists(FicheroButtonEdit.Text))
                    MessageBox.Show("Debe suministrar un fichero de Licencia válido", "Fichero Incorrecto", MessageBoxButtons.OK, MessageBoxIcon.Error);
                else
                {
                    var estadoLicencia = ManejadorLicencia.ChequearYSalvarFicheroDeLicencia(FicheroButtonEdit.Text);

                    if (estadoLicencia != null)
                    {
                        MessageBox.Show(estadoLicencia, "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }   

                    DialogResult = DialogResult.OK;
                    Close();
                }
            }
        }
    }
}