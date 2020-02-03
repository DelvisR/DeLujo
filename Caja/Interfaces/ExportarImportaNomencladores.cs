using System;
using System.Linq;
using System.Windows.Forms;
using Caja.Controles;
using Caja.Herramientas;
using CajaComun;
using CajaComun.Datos;
using CajaComunWin.Herramientas;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using Globales = Caja.Herramientas.Globales;

namespace Caja.Interfaces
{
    public partial class ExportarImportaNomencladores : Form
    {
        public ExportarImportaNomencladores()
        {
            InitializeComponent();
        }

        private void ExportarImportaNomencladores_Load(object sender, EventArgs e)
        {
             EnumeradoEstadobindingSource.DataSource = Enumerado.EnumToList("CajaComun.ExportarImportar", true);
             
              SeleccionRadDropDownList.DataSource = EnumeradoEstadobindingSource;
              SeleccionRadDropDownList.ValueMember = "Key";
              SeleccionRadDropDownList.DisplayMember = "Value";
        }

        private void EncriptaradButton_Click(object sender, EventArgs e)
        {
            using (var dc = new CajaDataContext())
            {
                var caminoExporta = dc.Configuracion.FirstOrDefault().CaminoExportacion;
                if (string.IsNullOrEmpty(caminoExporta))
                {
                    XtraMessageBox.Show(CajaComunWin.Herramientas.Globales.MsBoxLook(), "No ha definido el camino para la Exportación en la configuración.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                using (new Wait(Globales.PantallaPrincipal, "Exportando Información", "Por favor espere...", true))
                {
                    ImportarExportar.ExportarNomenclador(int.Parse(SeleccionRadDropDownList.SelectedValue.ToString()), caminoExporta);
                }

                XtraMessageBox.Show(CajaComunWin.Herramientas.Globales.MsBoxLook(), "Proceso de Exportación realizado.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
