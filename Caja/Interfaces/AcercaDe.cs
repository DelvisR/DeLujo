using System;
using System.Linq;
using Caja.Herramientas;
using CajaComun;
using CajaComun.Datos;

namespace Caja.Interfaces
{
    partial class AcercaDe : Telerik.WinControls.UI.RadForm
    {
        public AcercaDe()
        {
            InitializeComponent();

            //  Initialize the AboutBox to display the product information from the assembly information.
            //  Change assembly information settings for your application through either:
            //  - Project->Properties->Application->Assembly Information
            //  - AssemblyInfo.cs
            this.Text = String.Format("Acerca de {0}", AssemblyAttributeAccessors.AssemblyTitle);
            this.radLabelProductName.Text = AssemblyAttributeAccessors.AssemblyProduct;
            this.radLabelVersion.Text = String.Format("Versión {0}", AssemblyAttributeAccessors.AssemblyVersion);
            this.radLabelCopyright.Text = AssemblyAttributeAccessors.AssemblyCopyright;
            this.radLabelCompanyName.Text = AssemblyAttributeAccessors.AssemblyCompany;
            //this.radTextBoxDescription.Text = AssemblyAttributeAccessors.AssemblyDescription;

            using (var dc = new CajaDataContext())
            {
                var licencia = ManejadorLicencia.ObtenerDatosLicencia();
               
                if (licencia == null) return;

                var conf = dc.Configuracion.FirstOrDefault();
                var estadoLicencia = ManejadorLicencia.ChequearParametrosDeLicencia(conf, licencia);

                this.radLabelDescription.Text = string.Format("<html><b>Licencia Otorgada a: </b><color=Blue>\"{0}\"<color=Black><br/>{1}<br/><b>{2}<br/>Propietario:</b> {3}<br/><b>Válida desde:</b> {4}<br/><b>Válida por:</b> {5}<br/><b>Prórroga:</b> {6}<br/><b>Funcionalidades activas:</b> {7}<br/><color:red>{8}",
                    licencia.Entity, 
                    string.IsNullOrEmpty(licencia.EntityReupCode) ? "" : "<b>Código REUP:</b> " + licencia.EntityReupCode,
                    ManagerPcIdentifier.ServerValue(),//licencia.SToken,
                    licencia.OwnerName + (string.IsNullOrEmpty(licencia.OwnerEmail) ? "" : " (" + licencia.OwnerEmail) + ")",
                    licencia.StartDate.ToShortDateString(),
                    licencia.Years != 0 ? licencia.Years > 1 ? licencia.Years + " años" : licencia.Years + " año" : " - ",
                    licencia.ExtentionDays != 0 ? licencia.ExtentionDays + " días." : " - ",
                    string.IsNullOrEmpty(licencia.Modules) ? "Todas" : licencia.Modules.Replace(",", ", "),
                    !string.IsNullOrEmpty(estadoLicencia) && (estadoLicencia.Contains("prórroga") || estadoLicencia.Contains("prueba"))
                        ? estadoLicencia
                        : null);
            }
        }

        private void okRadButton_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}