using System;
using System.Windows.Forms;
using System.Linq;
using Caja.Herramientas;
using CajaComun;
using CajaComun.Datos;
using DevExpress.XtraEditors.DXErrorProvider;
using Movimiento = CajaComun.Datos.Movimiento;
using System.Data.Linq;

namespace Caja.Interfaces
{
    public partial class DatosCliente : Telerik.WinControls.UI.ShapedForm
    {
        private Movimiento valeActual;

        private CajaDataContext dc;

        public DatosCliente()
        {
            InitializeComponent();
        }

        private void DatosCliente_Load(object sender, EventArgs e)
        {
            valeActual = ((Venta)this.Owner).valeActual;

            dc = ((Venta)this.Owner).dc;

            NombreTextBox.Text = valeActual.Documento;

            var valesExistentes = ((Venta)this.Owner).vales.Where(s => s != valeActual).Select(s => s.Documento).ToArray();
            var customValidationRule = new CustomValidationRule(valesExistentes) { ErrorText = "El nombre del vale no puede estar en Blanco o ya existe. Rectifíquelo." };
            dxValidationProvider1.SetValidationRule(NombreTextBox, customValidationRule);

            NotasTextBox.Text = valeActual.Notas;

            //var clientes = dc.ClienteSuministrador
            //    .Where(s => s.EstadoRegistro == (byte)EstadoRegistro.Activo && s.Tipo != (byte)TipoClienteSuministrador.Suministrador)
            //    .Select(s => new { s.ClienteSuministradorId, s.Identificacion, s.Nombre, s.CantidadAcumulada, Filtro = s.Identificacion + s.Nombre }).ToList();
            //clientes.Insert(0, new { ClienteSuministradorId = 0, Identificacion = "", Nombre = "Ninguno", CantidadAcumulada = 0m, Filtro = "Ninguno"});

            ClienteMultiColumnComboBox.DataSource = dc.ClienteSuministrador
                .Where(s => s.EstadoRegistro == (byte)EstadoRegistro.Activo && s.Tipo != (byte)TipoClienteSuministrador.Suministrador)
                .Select(s => new { s.ClienteSuministradorId, s.Identificacion, s.Nombre, s.CantidadAcumulada, Filtro = s.Identificacion + s.Nombre });

            if (valeActual.RecibeId == 0)
                ClienteMultiColumnComboBox.SelectedItem = null;
            else
                ClienteMultiColumnComboBox.SelectedValue = valeActual.RecibeId;


            tipoMovimientoBindingSource.DataSource = dc.TipoMovimiento.Where(s => s.EnCaja && s.EstadoRegistro == (byte)EstadoRegistro.Activo);

            TipoMovimientoDropDownList.SelectedValue = valeActual.TipoMovimientoId;
        }

        private void AceptarButton_Click(object sender, EventArgs e)
        {            
            var dc = ((Venta)this.Owner).dc;

            if (valeActual.TipoMovimientoId != (int)TipoMovimientoDropDownList.SelectedValue)
                valeActual.TipoMovimiento = dc.TipoMovimiento.FirstOrDefault(s => s.TipoMovimientoId == (int)TipoMovimientoDropDownList.SelectedValue);

            if (valeActual.TipoMovimiento.Factura && ClienteMultiColumnComboBox.SelectedValue == null)
            {
                Telerik.WinControls.RadMessageBox.Show(this, "Necesita seleccionar un Ciente para este tipo de Venta.", "Error", MessageBoxButtons.OK, Telerik.WinControls.RadMessageIcon.Error);
                return;
            }

            valeActual.Documento = NombreTextBox.Text;

            if (ClienteMultiColumnComboBox.SelectedValue != null)
                valeActual.ClienteSuministradorRecibe = dc.ClienteSuministrador.FirstOrDefault(s => s.ClienteSuministradorId == (int)ClienteMultiColumnComboBox.SelectedValue);
            else
            {
                valeActual.LimpiarClienteSuministradorRecibe();
                valeActual.RecibeId = 0; 
            }

            valeActual.Notas = NotasTextBox.Text;

            dc.SubmitChanges();

            DialogResult = DialogResult.OK;
            Close();
        }

        private void ClienteMultiColumnComboBox_ToolTipTextNeeded(object sender, Telerik.WinControls.ToolTipTextNeededEventArgs e)
        {
            e.ToolTipText = "Cliente Registrado";
        }

        private void NotasTextBox_ToolTipTextNeeded(object sender, Telerik.WinControls.ToolTipTextNeededEventArgs e)
        {
            e.ToolTipText = "Información adicional relacionada con el vale de venta. Nro de billete, direcciones, etc.";
        }

        private void Button_ToolTipTextNeeded(object sender, Telerik.WinControls.ToolTipTextNeededEventArgs e)
        {
            e.ToolTipText = ((Telerik.WinControls.UI.RadButtonElement)sender).Text == "&Guardar" ? "Guardar cambios y cerrar" : "Cancelar cambios";
        }

        private void TipoMovimientoDropDownList_ToolTipTextNeeded(object sender, Telerik.WinControls.ToolTipTextNeededEventArgs e)
        {
            e.ToolTipText = "Tipo de Movimiento a realizar con el Vale";
        }

        public class CustomValidationRule : ValidationRule
        {

            private string[] valueList;

            public CustomValidationRule(string[] validateList)
            {
                valueList = validateList;
            }

            public override bool Validate(Control control, object value)
            {
                var str = (string)value;

                return (str.Trim() != String.Empty && valueList.All(s => s != str));
            }
        }


    }
}
