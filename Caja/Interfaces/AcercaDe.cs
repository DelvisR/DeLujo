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
            this.Text = $"Acerca de {AssemblyAttributeAccessors.AssemblyTitle}";
            this.radLabelProductName.Text = AssemblyAttributeAccessors.AssemblyProduct;
            this.radLabelVersion.Text = $"Versión {AssemblyAttributeAccessors.AssemblyVersion}";
            this.radLabelCopyright.Text = AssemblyAttributeAccessors.AssemblyCopyright;
            this.radLabelCompanyName.Text = AssemblyAttributeAccessors.AssemblyCompany;
            //this.radTextBoxDescription.Text = AssemblyAttributeAccessors.AssemblyDescription;

            //using (var dc = new CajaDataContext())
            //{
                var licencia = ManejadorLicencia.ObtenerDatosLicencia();
               
                if (licencia == null) return;

                //var conf = dc.Configuracion.FirstOrDefault();
                var estadoLicencia = ManejadorLicencia.ChequearParametrosDeLicencia(/*conf, */licencia);

                this.radLabelDescription.Text = $"<html><b>Licencia Otorgada a: </b><color=Blue>\"{licencia.Entity}\"<color=Black><br/>{(string.IsNullOrEmpty(licencia.EntityReupCode) ? "" : "<b>Código REUP:</b> " + licencia.EntityReupCode)}<br/><b>{ManagerPcIdentifier.ServerValue()}<br/><b>Propietario:</b> {licencia.OwnerName + (string.IsNullOrEmpty(licencia.OwnerEmail) ? "" : " (" + licencia.OwnerEmail + ")")}<br/><b>Válida desde:</b> {licencia.StartDate.ToShortDateString()}<br/><b>Válida por:</b> {(licencia.Years != 0 ? licencia.Years > 1 ? licencia.Years + " años" : licencia.Years + " año" : " - ")}<br/><b>Prórroga:</b> {(licencia.ExtentionDays != 0 ? licencia.ExtentionDays + " días." : " - ")}<br/><b>Funcionalidades activas:</b> {(string.IsNullOrEmpty(licencia.Modules) ? "Todas" : licencia.Modules.Replace(",", ", "))}<br/><color:red>{(!string.IsNullOrEmpty(estadoLicencia) && (estadoLicencia.Contains("prórroga") || estadoLicencia.Contains("prueba")) ? estadoLicencia : null)}";
            //}
        }

        private void okRadButton_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}