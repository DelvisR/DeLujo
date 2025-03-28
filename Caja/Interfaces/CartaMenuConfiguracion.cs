using CajaComun;
using CajaComun.Datos;
using DevExpress.Data.ODataLinq.Helpers;
using DevExpress.XtraVerticalGrid;
using DevExpress.XtraVerticalGrid.Events;
using System;
using System.Linq;
using System.Windows.Forms;

namespace Caja.Interfaces
{
    public partial class CartaMenuConfiguracion : Form
    {
        private CajaDataContext dc = new CajaDataContext();
        private readonly int _cajaId = 0;

        public CartaMenuConfiguracion()
        {
            InitializeComponent();
        }
        public CartaMenuConfiguracion(int cajaId)
        {
            InitializeComponent();

            _cajaId = cajaId;
        }

        private void Configuracion_Load(object sender, EventArgs e)
        {
            var conf = dc.CartaMenuConfiguracion.FirstOrDefault(s => s.CajaId == _cajaId);

            if (conf == null)
            {
                dc.CartaMenuConfiguracion.InsertOnSubmit(new CajaComun.Datos.CartaMenuConfiguracion { CajaId = _cajaId, Titulo = "Mi Título" });
                SalvarDatos();
            }

            configuracionBindingSource.DataSource = dc.CartaMenuConfiguracion.Where(s => s.CajaId == _cajaId);
        }

        private void ConfiguracionVGridControl_RecordUpdated(object sender, DevExpress.XtraVerticalGrid.Events.RecordObjectEventArgs e)
        {
            SalvarDatos();
        }

        private void SalvarDatos()
        {
            dc.SubmitChanges();
        }

        private void ConfiguracionVGridControl_ValidateRecord(object sender, DevExpress.XtraVerticalGrid.Events.ValidateRecordEventArgs e)
        {
            var view = sender as VGridControl;

            view.ClearRowErrors();

            if (string.IsNullOrEmpty(view.GetCellValue(rowTitulo, e.RecordIndex) as string))
            {
                e.Valid = false;
                view.SetRowError(rowTitulo.Properties, "El valor no puede estar vacío");
            }
        }

        private void ConfiguracionVGridControl_InvalidRecordException(object sender, InvalidRecordExceptionEventArgs e)
        {
            // Suppress displaying the error message box. 
            e.ExceptionMode = DevExpress.XtraEditors.Controls.ExceptionMode.NoAction;
        }

        private void ConfiguracionVGridControl_ValidatingEditor(object sender, DevExpress.XtraEditors.Controls.BaseContainerValidateEditorEventArgs e)
        {
            var view = sender as VGridControl;

            if (view.FocusedRow.Name == "rowImagen" && e.Value != null)
            {
                var imagen = ImagenHelper.GetImageFromBytes((byte[])e.Value);

                if (imagen.Width > 600 || imagen.Height > 500)
                {
                    e.ErrorText = "Imágen no debe exceder de 600 x 500 pixels";
                    e.Valid = false;
                }
            }
        }

        private void GenerarButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void CartaMenuConfiguracion_FormClosing(object sender, FormClosingEventArgs e)
        {
            SalvarDatos();
        }
    }
}
