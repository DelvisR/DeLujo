using System;
using System.Drawing.Printing;
using System.Linq;
using System.Windows.Forms;
using Caja.Herramientas;
using CajaComun;
using CajaComun.Datos;
using DevExpress.XtraVerticalGrid;
using DevExpress.XtraVerticalGrid.Events;

namespace Caja.Interfaces
{
    public partial class Configuraciones : Form
    {
        private CajaDataContext dc = new CajaDataContext();

        public Configuraciones()
        {
            InitializeComponent();
        }

        private void Configuracion_Load(object sender, EventArgs e)
        {
           
            if ((byte)Tag == (byte)TipoPermiso.Lectura) //Si tipo Acceso es de Lectura
                ConfiguracionVGridControl.OptionsBehavior.Editable = false;

            //ConfiguracionVGridControl.ToolTipController = (Globales.PantallaPrincipal).CajaToolTipController;

            configuracionBindingSource.DataSource = dc.Configuracion;
            TipoMonedaBindingSource.DataSource = dc.TipoMoneda.Where(menu => menu.EstadoRegistro == (byte)EstadoRegistro.Activo && !menu.Foranea);

            tipoMovimientoBindingSource.DataSource = dc.TipoMovimiento/*.Where(s => s.EnCaja)*/;

            EnumeradoTipoRedondeoBindingSource.DataSource = Enumerado.EnumToList("CajaComun.TipoRedondeo", true);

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

            if (String.IsNullOrEmpty(view.GetCellValue(rowNombreCentro, e.RecordIndex) as string))
            {
                e.Valid = false;
                view.SetRowError(rowNombreCentro.Properties, "El valor no puede estar vacío");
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

            if ((view.FocusedRow.Name == "rowLogoTicket" || view.FocusedRow.Name == "rowLogo") && e.Value != null)
            {
                var imagen = ImagenHelper.GetImageFromBytes((byte[])e.Value);

                if (view.FocusedRow.Name == "rowLogoTicket")
                {
                    var cols = (byte)view.GetCellValue(rowCaracteresPorRenglon, view.FocusedRecordCellIndex);
                    
                    if (imagen.Width > (cols*5.57))
                    {
                        e.ErrorText = "La Imágen excede el ancho del tamaño del ticket. No debe exceder de " + cols * 5.57 + " pixels, según los caractereas por renglón suministrados";
                        e.Valid = false;
                    }
                }
                else if (imagen.Width > 350 || imagen.Height > 350)
                {
                    e.ErrorText = "Imágen no debe exceder de 350 pixels";
                    e.Valid = false;
                }
            }
        }

    }
}
