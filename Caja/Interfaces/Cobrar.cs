using System;
using System.Windows.Forms;
using System.Linq;
using CajaComun;
using CajaComun.Datos;
using CajaComunWin.Herramientas;
using Globales = Caja.Herramientas.Globales;
using Movimiento = CajaComun.Datos.Movimiento;
using StringHelper = CajaComun.StringHelper;
using DevExpress.XtraEditors;

namespace Caja.Interfaces
{
    public partial class Cobrar : Telerik.WinControls.UI.ShapedForm
    {
        private Movimiento valeActual;

        private CajaDataContext dc;

        private decimal PorCobrar = 0;

        private Configuracion configuracion;

        public Cobrar()
        {
            InitializeComponent();
        }

        private void DatosCliente_Load(object sender, EventArgs e)
        {
           valeActual = ((Venta)this.Owner).valeActual;

            dc = ((Venta)this.Owner).dc;

            PorCobrar = ((Venta)this.Owner).PorCobrar;
            configuracion = ((Venta)this.Owner).configuracion;

            //PagadoSpinEditor.Value = PagadoSpinEditor.Minimum = ((Principal) this.Owner).PorCobrar;

            NotasTextBox.Text = valeActual.Notas;

            ClienteMultiColumnComboBox.DataSource = dc.ClienteSuministrador
                .Where(s => s.EstadoRegistro == (byte)EstadoRegistro.Activo && s.Tipo != (byte)TipoClienteSuministrador.Suministrador)
                .Select(s => new { s.ClienteSuministradorId, s.Identificacion, s.Nombre, s.CantidadAcumulada, Filtro = s.Identificacion + s.Nombre });

            if (valeActual.RecibeId == 0)
                ClienteMultiColumnComboBox.SelectedItem = null;
            else
                ClienteMultiColumnComboBox.SelectedValue = valeActual.RecibeId;

            var monedasAdicionales = dc.TipoMoneda.Where(m => m.EstadoRegistro == (byte)EstadoRegistro.Activo
                                                  && m.TipoMonedaId != configuracion.MonedaBaseId);

            if (monedasAdicionales.Any())
            {
                MonedaConversionLookUpEdit.Enabled = true;
                CobrarConvertidoLabel.Enabled = true;
                tipoMonedaBindingSource.DataSource = monedasAdicionales;
                MonedaConversionLookUpEdit.ItemIndex = 0;
            }

            ActualizarCobrar();
        }

        private void ActualizarCobrarConvertido()
        {
            var moneda = MonedaConversionLookUpEdit.GetSelectedDataRow() as TipoMoneda;

            var indice = moneda != null ? moneda.IndiceConversion : 1;

            CobrarConvertidoLabel.Text = (PorCobrar / indice).Redondear(configuracion.RedondearOtraMoneda).ToString("#,###,##0.00");
        }

        private void ActualizarCobrar()
        {
            PorCobrar = (((Venta)this.Owner).PorCobrar - DescuentoSpinEditor.Value).Redondear(configuracion.RedondearEfectivo);
            CobrarLabel.Text = PorCobrar.ToString("#,###,##0.00");
            ActualizarCobrarConvertido();
            CambioLabel.Text = (PagadoSpinEditor.Value - PorCobrar).Redondear(configuracion.RedondearVuelto).ToString("#,###,##0.00");
        }

        private void AceptarButton_Click(object sender, EventArgs e)
        {
            if (PagadoSpinEditor.Value >= PorCobrar)
            {
                var dc = ((Venta)this.Owner).dc;

                if (valeActual.TipoMovimiento.Factura && ClienteMultiColumnComboBox.SelectedValue == null)
                {
                    Telerik.WinControls.RadMessageBox.Show(this, "Necesita seleccionar un Ciente para este tipo de Venta.", "Error", MessageBoxButtons.OK, Telerik.WinControls.RadMessageIcon.Error);
                    return;
                }

                if (ClienteMultiColumnComboBox.SelectedValue != null)
                    valeActual.ClienteSuministradorRecibe = dc.ClienteSuministrador.FirstOrDefault(s => s.ClienteSuministradorId == (int)ClienteMultiColumnComboBox.SelectedValue);
                else
                {
                    valeActual.LimpiarClienteSuministradorRecibe();
                    valeActual.RecibeId = 0;
                }

                valeActual.Notas = NotasTextBox.Text;
                valeActual.Propina = ((Venta) this.Owner).Propina;
                valeActual.Descuento = DescuentoSpinEditor.Value;

                dc.SubmitChanges();

                Globales.PantallaPrincipal.MostraNotificacion("<b><color=Blue><size=20>   Total:" + StringHelper.PadLeft(CobrarLabel.Text, 20, "&nbsp;") + "<br>" +
                                            "<color=Green>   Pagado:" + StringHelper.PadLeft(PagadoSpinEditor.Value.ToString("#,###,##0.00"), 15, "&nbsp;") + "<br>" +
                                            "<b><color=Red>   Devolver:" + StringHelper.PadLeft(CambioLabel.Text, 14, "&nbsp;") + "</b>",
                                            "<b><size=12>Resultado:</b>",
                                            TipoNotificacion.Informacion, 0);
                Application.DoEvents();

                DialogResult = DialogResult.OK;

                //Abro el Cajon aunque no se imprima el ticket
                if (!valeActual.TipoMovimiento.AlCosto && Globales.NoCaja.AbrirCajonAutomatico)
                {
                    var ticket = new PrintHelper.CreaTicket();
                    ticket.AbreCajon(); //abre el cajon
                }

                if (((Venta)Owner).ReciboCheckEdit.Checked)
                {
                    var monedaConv = MonedaConversionLookUpEdit.GetSelectedDataRow() as TipoMoneda;
                    var indice = monedaConv != null ? monedaConv.IndiceConversion : 0;
                    var abrevConv = monedaConv != null ? monedaConv.Abreviatura : "";
                    //((Venta)Owner).ImprimirVale(valeActual, true, PagadoSpinEditor.Value, Decimal.Parse(CambioLabel.Text), MonedaConversionLookUpEdit);
                    PrintHelper.ImprimirVale(valeActual, ((Venta)Owner).Propina, false, true, PagadoSpinEditor.Value, decimal.Parse(CambioLabel.Text), indice, abrevConv);
                }
                
                Close();
                
            }
            else
            {
                Globales.PantallaPrincipal.MostraNotificacion("<size=15>  Importe Pagado Incorrecto", "<size=12><color=Red>Error", TipoNotificacion.Error, 5);
                PagadoSpinEditor.Focus();
            }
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
            e.ToolTipText = ((Telerik.WinControls.UI.RadButtonElement)sender).Text == "&Aceptar" ? "Cobrar y cerrar" : "Cancelar operación";
        }

        private void PagadoSpinEditor_ValueChanged(object sender, EventArgs e)
        {
            CambioLabel.Text = (PagadoSpinEditor.Value - PorCobrar).Redondear(configuracion.RedondearVuelto).ToString("#,###,##0.00");
        }

        private void CobrarPageView_SelectedPageChanged(object sender, EventArgs e)
        {
            switch (CobrarPageView.SelectedPage.Text)
            {
                case "Cobrar":
                    PagadoSpinEditor.Focus();
                    break;
                case "Notas":
                    ClienteMultiColumnComboBox.Focus();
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

        private void CobrarPageView_Enter(object sender, EventArgs e)
        {
            PagadoSpinEditor.Focus();
        }
    }
}
