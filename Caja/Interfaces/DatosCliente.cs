using Caja.Controles;
using CajaComun;
using CajaComun.Datos;
using DevExpress.XtraEditors.DXErrorProvider;
using System;
using System.Linq;
using System.Windows.Forms;
using Movimiento = CajaComun.Datos.Movimiento;

namespace Caja.Interfaces
{
    public partial class DatosCliente : Telerik.WinControls.UI.ShapedForm
    {
        private Movimiento _valeActual;

        private CajaDataContext _dc;

        private DatosFacturaPopupContainerControl _datosFactura;

        public DatosCliente()
        {
            InitializeComponent();
        }

        private void DatosCliente_Load(object sender, EventArgs e)
        {
            _valeActual = ((Venta)this.Owner).valeActual;

            _dc = ((Venta)this.Owner).dc;

            NombreTextBox.Text = _valeActual.Documento;

            var valesExistentes = ((Venta)this.Owner).vales.Where(s => s != _valeActual).Select(s => s.Documento).ToArray();
            var customValidationRule = new CustomValidationRule(valesExistentes) { ErrorText = "El nombre del vale no puede estar en Blanco o ya existe. Rectifíquelo." };
            dxValidationProvider1.SetValidationRule(NombreTextBox, customValidationRule);

            Notas.Text = _valeActual.Notas;

            clienteBindingSource.DataSource = _dc.ClienteSuministrador
                .Where(s => s.EstadoRegistro == (byte)EstadoRegistro.Activo && s.Tipo != (byte)TipoClienteSuministrador.Suministrador)
                .Select(s => new { s.ClienteSuministradorId, s.Identificacion, s.Nombre, s.CantidadAcumulada });

            if (_valeActual.RecibeId == 0)
                Cliente.EditValue = null;
            else
                Cliente.EditValue = _valeActual.RecibeId;

            _datosFactura = new DatosFacturaPopupContainerControl();

            clientePopupContainerEdit.Properties.PopupControl = _datosFactura;

            _datosFactura.ClicBotonAceptar += DatosFacturaOnClicBotonAceptar;

            tipoMovimientoBindingSource.DataSource = _dc.TipoMovimiento.Where(s => s.EnCaja && s.EstadoRegistro == (byte)EstadoRegistro.Activo);

            TipoMovimiento.EditValue = _valeActual.TipoMovimientoId;
        }

        private void clientePopupContainerEdit_BeforePopup(object sender, EventArgs e)
        {
            _datosFactura.Cliente.EditValue = _valeActual?.FacturaDetalle?.Cliente;
            _datosFactura.Identificacion.EditValue = _valeActual?.FacturaDetalle?.Identificacion;
            _datosFactura.Telefono.EditValue = _valeActual?.FacturaDetalle?.Telefono;
            _datosFactura.Direccion.EditValue = _valeActual?.FacturaDetalle?.Direccion;

            _datosFactura.Cliente.Focus();
        }

        private void DatosFacturaOnClicBotonAceptar(object sender, EventArgs e)
        {
            if (!_datosFactura.Cliente.DoValidate()) return;

            // Guardar los valores en el registro actual

            if (_valeActual.FacturaDetalle == null)
                _valeActual.FacturaDetalle = new FacturaDetalle();

            _valeActual.FacturaDetalle.Cliente = _datosFactura.Cliente.EditValue?.ToString();
            _valeActual.FacturaDetalle.Identificacion = _datosFactura.Identificacion.EditValue?.ToString();
            _valeActual.FacturaDetalle.Telefono = _datosFactura.Telefono.EditValue?.ToString();
            _valeActual.FacturaDetalle.Direccion = _datosFactura.Direccion.EditValue?.ToString();

            NombreTextBox.Text = _datosFactura.Cliente.EditValue?.ToString();
            // Cerrar el PopupContainerControl
            clientePopupContainerEdit.ClosePopup();
        }

        private void clientePopupContainerEdit_QueryDisplayText(object sender, DevExpress.XtraEditors.Controls.QueryDisplayTextEventArgs e)
        {
            e.DisplayText = _valeActual?.FacturaDetalle?.Cliente;
        }

        private void TipoMovimiento_EditValueChanged(object sender, EventArgs e)
        {
            if (!(TipoMovimiento.Properties.GetDataSourceRowByKeyValue(TipoMovimiento.EditValue) is TipoMovimiento tipoMovimiento)) return;

            var esFacturaMinorista = Movimiento.EsFacturaMinorista(tipoMovimiento);

            if (esFacturaMinorista && Cliente.EditValue != null)
            {
                _valeActual.ClienteSuministradorRecibe = null;
                Cliente.EditValue = null;
            }

            if (!esFacturaMinorista && _valeActual.FacturaDetalle != null)
            {
                _valeActual.FacturaDetalle = null;
            }

            clientePopupContainerEdit.Visible = esFacturaMinorista;
            Cliente.Visible = !esFacturaMinorista;
        }

        private void AceptarButton_Click(object sender, EventArgs e)
        {
            if (_valeActual.TipoMovimientoId != (int)TipoMovimiento.EditValue)
                _valeActual.TipoMovimiento = _dc.TipoMovimiento.FirstOrDefault(s => s.TipoMovimientoId == (int)TipoMovimiento.EditValue);

            if (_valeActual.TipoMovimiento.Factura)
            {
                if (_valeActual.TipoMovimiento.Nomenclador == (byte)TipoNomenclador.Cliente &&
                    Cliente.EditValue == null)
                {
                    Telerik.WinControls.RadMessageBox.Show(this,
                        "Necesita seleccionar un Ciente para este tipo de Venta.", "Error", MessageBoxButtons.OK,
                        Telerik.WinControls.RadMessageIcon.Error);
                    Cliente.Focus();
                    return;
                }

                if (_valeActual.TipoMovimiento.Nomenclador == (byte)TipoNomenclador.Ninguno &&
                    _valeActual.FacturaDetalle?.Cliente == null)
                {
                    Telerik.WinControls.RadMessageBox.Show(this,
                        "Necesita especificar un Ciente y sus datos para este tipo de Venta.", "Error", MessageBoxButtons.OK,
                        Telerik.WinControls.RadMessageIcon.Error);
                    clientePopupContainerEdit.Focus();
                    return;
                }
            }

            _valeActual.Documento = NombreTextBox.Text;

            if (Cliente.EditValue != null)
                _valeActual.ClienteSuministradorRecibe = _dc.ClienteSuministrador.FirstOrDefault(s => s.ClienteSuministradorId == (int)Cliente.EditValue);
            else
            {
                _valeActual.LimpiarClienteSuministradorRecibe();
                _valeActual.RecibeId = 0;
            }

            _valeActual.Notas = Notas.Text;

            _dc.SubmitChanges();

            DialogResult = DialogResult.OK;
            Close();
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

                return (str.Trim() != string.Empty && valueList.All(s => s != str));
            }
        }


    }
}
