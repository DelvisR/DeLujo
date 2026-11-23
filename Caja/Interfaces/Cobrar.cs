using Caja.Controles;
using CajaComun;
using CajaComun.Datos;
using CajaComunWin.Herramientas;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using Globales = Caja.Herramientas.Globales;
using Movimiento = CajaComun.Datos.Movimiento;

namespace Caja.Interfaces
{
    public partial class Cobrar : Telerik.WinControls.UI.ShapedForm
    {
        private Movimiento _valeActual;

        private CajaDataContext _dc;

        private decimal _porCobrar = 0;

        private decimal _descuento;

        private Configuracion _configuracion;

        private DatosFacturaPopupContainerControl _datosFactura;

        public Cobrar()
        {
            InitializeComponent();
        }

        private void DatosCliente_Load(object sender, EventArgs e)
        {
            _valeActual = ((Venta)this.Owner).valeActual;

            _dc = ((Venta)this.Owner).dc;

            _porCobrar = ((Venta)this.Owner).PorCobrar;
            _configuracion = ((Venta)this.Owner).configuracion;
            TipoDescuentoToggleSwitch.Value = true;

            //PagadoSpinEditor.Value = PagadoSpinEditor.Minimum = ((Principal) this.Owner).PorCobrar;

            Notas.EditValue = _valeActual.Notas;

            if (!Movimiento.EsFacturaMinorista(_valeActual.TipoMovimiento))
            {
                clienteBindingSource.DataSource = _dc.ClienteSuministrador
                    .Where(s => s.EstadoRegistro == (byte)EstadoRegistro.Activo &&
                                s.Tipo != (byte)TipoClienteSuministrador.Suministrador)
                    .Select(s => new { s.ClienteSuministradorId, s.Identificacion, s.Nombre, s.CantidadAcumulada });

                if (_valeActual.RecibeId == 0)
                    Cliente.EditValue = null;
                else
                    Cliente.EditValue = _valeActual.RecibeId;
            }
            else
            {
                Cliente.Visible = false;
                clientePopupContainerEdit.Visible = true;
            }

            var monedasAdicionales = _dc.TipoMoneda.Where(m => m.EstadoRegistro == (byte)EstadoRegistro.Activo
                                                               && m.TipoMonedaId != _configuracion.MonedaBaseId);

            if (monedasAdicionales.Any())
            {
                MonedaConversionLookUpEdit.Enabled = true;
                CobrarConvertidoLabel.Enabled = true;
                tipoMonedaBindingSource.DataSource = monedasAdicionales;
                MonedaConversionLookUpEdit.ItemIndex = 0;
            }

            ActualizarCobrar();

            _datosFactura = new DatosFacturaPopupContainerControl();

            clientePopupContainerEdit.Properties.PopupControl = _datosFactura;

            _datosFactura.ClicBotonAceptar += DatosFacturaOnClicBotonAceptar;
        }

        private void clientePopupContainerEdit_BeforePopup(object sender, EventArgs e)
        {
            _datosFactura.Cliente.EditValue = _valeActual?.FacturaDetalle?.Cliente;
            _datosFactura.Identificacion.EditValue = _valeActual?.FacturaDetalle?.Identificacion;
            _datosFactura.Telefono.EditValue = _valeActual?.FacturaDetalle?.Telefono;
            _datosFactura.Direccion.EditValue = _valeActual?.FacturaDetalle?.Direccion;

            _datosFactura.Cliente.Focus();
        }

        private void clientePopupContainerEdit_QueryDisplayText(object sender, DevExpress.XtraEditors.Controls.QueryDisplayTextEventArgs e)
        {
            e.DisplayText = _valeActual?.FacturaDetalle?.Cliente;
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

            // Cerrar el PopupContainerControl
            clientePopupContainerEdit.ClosePopup();
        }

        private void ActualizarCobrarConvertido()
        {
            var indice = MonedaConversionLookUpEdit.GetSelectedDataRow() is TipoMoneda moneda ? moneda.IndiceConversion : 1;

            CobrarConvertidoLabel.Text = (_porCobrar / indice).Redondear(_configuracion.RedondearOtraMoneda).ToString("#,###,##0.00");
        }

        private void ActualizarCobrar()
        {
            var total = ((Venta)this.Owner).PorCobrar;
            _descuento = TipoDescuentoToggleSwitch.Value ? total * DescuentoSpinEditor.Value / 100 : DescuentoSpinEditor.Value;
            _porCobrar = (total - _descuento).Redondear(_configuracion.RedondearEfectivo);
            CobrarLabel.Text = _porCobrar.ToString("#,###,##0.00");
            ActualizarCobrarConvertido();
            CambioLabel.Text = (PagadoSpinEditor.Value - _porCobrar).Redondear(_configuracion.RedondearVuelto).ToString("#,###,##0.00");
        }

        private async void AceptarButton_Click(object sender, EventArgs e)
        {
            if (PagadoSpinEditor.Value >= _porCobrar)
            {
                if (_valeActual.TipoMovimiento.Factura)
                {
                    if (_valeActual.TipoMovimiento.Nomenclador == (byte)TipoNomenclador.Cliente &&
                        Cliente.EditValue == null)
                    {
                        Telerik.WinControls.RadMessageBox.Show(this,
                            "Necesita seleccionar un Ciente para este tipo de Venta.", "Error", MessageBoxButtons.OK,
                            Telerik.WinControls.RadMessageIcon.Error);
                        CobrarPageView.SelectedPage = radPageViewPage2;
                        return;
                    }

                    if (_valeActual.TipoMovimiento.Nomenclador == (byte)TipoNomenclador.Ninguno &&
                        _valeActual.FacturaDetalle?.Cliente == null)
                    {
                        Telerik.WinControls.RadMessageBox.Show(this,
                            "Necesita especificar un Ciente y sus datos para este tipo de Venta.", "Error", MessageBoxButtons.OK,
                            Telerik.WinControls.RadMessageIcon.Error);
                        CobrarPageView.SelectedPage = radPageViewPage2;
                        return;
                    }
                }

                if (Cliente.EditValue != null)
                    _valeActual.ClienteSuministradorRecibe = _dc.ClienteSuministrador.FirstOrDefault(s => s.ClienteSuministradorId == (int)Cliente.EditValue);
                else
                {
                    _valeActual.LimpiarClienteSuministradorRecibe();
                    _valeActual.RecibeId = 0;
                }

                _valeActual.Notas = Notas.EditValue?.ToString();
                _valeActual.Propina = ((Venta)this.Owner).Propina;
                _valeActual.Descuento = _descuento;

                _dc.SubmitChanges();

                Globales.PantallaPrincipal.MostraNotificacion("<b><color=Blue><size=20>   Total:" + CobrarLabel.Text.PadLeft(20, "&nbsp;") + "<br>" +
                                            "<color=Green>   Pagado:" + PagadoSpinEditor.Value.ToString("#,###,##0.00").PadLeft(15, "&nbsp;") + "<br>" +
                                            "<b><color=Red>   Devolver:" + CambioLabel.Text.PadLeft(14, "&nbsp;") + "</b>",
                                            "<b><size=12>Resultado:</b>",
                                            TipoNotificacion.Informacion, 0);
                Application.DoEvents();

                DialogResult = DialogResult.OK;

                //Abro el Cajon aunque no se imprima el ticket
                if (!_valeActual.TipoMovimiento.AlCosto && Globales.NoCaja.AbrirCajonAutomatico)
                {
                    var ticket = new PrintHelper.CreaTicket();
                    ticket.AbreCajon(); //abre el cajon
                }

                if (((Venta)Owner).ReciboCheckEdit.Checked)
                {
                    var monedaConv = MonedaConversionLookUpEdit.GetSelectedDataRow() as TipoMoneda;
                    var indice = monedaConv?.IndiceConversion ?? 0;
                    var abrevConv = monedaConv != null ? monedaConv.Abreviatura : "";
                    //((Venta)Owner).ImprimirVale(valeActual, true, PagadoSpinEditor.Value, Decimal.Parse(CambioLabel.Text), MonedaConversionLookUpEdit);
                    PrintHelper.ImprimirVale(_valeActual, ((Venta)Owner).Propina, false, true, PagadoSpinEditor.Value, decimal.Parse(CambioLabel.Text), indice, abrevConv);
                }

                Close();

            }
            else
            {
                Globales.PantallaPrincipal.MostraNotificacion("<size=15>  Importe Pagado Incorrecto", "<size=12><color=Red>Error", TipoNotificacion.Error, 5);
                await Task.Run(() =>
                {
                    CobrarPageView.SelectedPage = radPageViewPage1;
                });
                PagadoSpinEditor.Focus();
            }
        }

        private void Button_ToolTipTextNeeded(object sender, Telerik.WinControls.ToolTipTextNeededEventArgs e)
        {
            e.ToolTipText = ((Telerik.WinControls.UI.RadButtonElement)sender).Text == "&Aceptar" ? "Cobrar y cerrar" : "Cancelar operación";
        }

        private void PagadoSpinEditor_ValueChanged(object sender, EventArgs e)
        {
            CambioLabel.Text = (PagadoSpinEditor.Value - _porCobrar).Redondear(_configuracion.RedondearVuelto).ToString("#,###,##0.00");
        }

        private void CobrarPageView_SelectedPageChanged(object sender, EventArgs e)
        {
            switch (CobrarPageView.SelectedPage.Text)
            {
                case "Cobrar":
                    PagadoSpinEditor.Focus();
                    break;
                case "Otros Datos":
                    if (Cliente.Visible)
                        Cliente.Focus();
                    else
                        clientePopupContainerEdit.Focus();
                    break;
            }
        }

        private void PagadoSpinEditor_Enter(object sender, EventArgs e)
        {
            PagadoSpinEditor.SpinElement.TextBoxControl.SelectAll();
        }

        private void DescuentoSpinEditor_ValueChanged(object sender, EventArgs e)
        {
            ActualizarCobrar();
        }

        private void DescuentoSpinEditor_Enter(object sender, EventArgs e)
        {
            DescuentoSpinEditor.SpinElement.TextBoxControl.SelectAll();
        }

        private void MonedaConversionLookUpEdit_EditValueChanged(object sender, EventArgs e)
        {
            ActualizarCobrarConvertido();
        }

        private void Cobrar_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;

                switch (FromHandle(WinApi.GetFocus()).Name)
                {
                    case "DescuentoSpinEditor":
                        PagadoSpinEditor.Focus();
                        break;
                    case "PagadoSpinEditor":
                        AceptarButton.Focus();
                        break;
                }
            }
        }

        private void Cobrar_Shown(object sender, EventArgs e)
        {
            PagadoSpinEditor.Focus();
        }

        private void TipoDescuentoToggleSwitch_ValueChanged(object sender, EventArgs e)
        {
            switch (TipoDescuentoToggleSwitch.Value)
            {
                case true: // %
                    DescuentoSpinEditor.Maximum = 100;
                    break;
                case false: // Monto
                    DescuentoSpinEditor.Maximum = _porCobrar.Redondear(_configuracion.RedondearEfectivo);
                    break;
            }
            DescuentoSpinEditor.Value = 0;
        }
    }
}
