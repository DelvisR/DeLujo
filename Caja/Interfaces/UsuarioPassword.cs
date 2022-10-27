using System;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;
using Caja.Herramientas;
using Caja.Properties;
using CajaComun;
using CajaComun.Datos;
using DevExpress.XtraEditors;
using DevExpress.XtraSplashScreen;
using Telerik.WinControls;
using Telerik.WinControls.UI;
using System.Configuration;

namespace Caja.Interfaces
{
    public partial class UsuarioPassword : Telerik.WinControls.UI.ShapedForm
    {
        private CajaDataContext dc = new CajaDataContext();

        public UsuarioPassword()
        {
            InitializeComponent();

            var conf = ConfigurationManager.AppSettings["CajaPorDefecto1"];
        }

        private void CancelarButton_Click(object sender, EventArgs e)
        {
            Application.ExitThread();
        }

        private void UsuarioPassword_Load(object sender, EventArgs e)
        {
            ClaveDesktopAlert.ScreenPosition = AlertScreenPosition.Manual;
            Point mccbScreenLocation = UsuarioTextBox.PointToScreen(Point.Empty);
            mccbScreenLocation.Y = mccbScreenLocation.Y - ClaveDesktopAlert.FixedSize.Height - 2;
            ClaveDesktopAlert.Popup.Location = mccbScreenLocation;

            try
            {
                NoCajaRadDropDownList.Items.AddRange(dc.Caja.OrderBy(s => s.NoCaja).Select(s => new RadListDataItem(s.NoCaja + " - " + s.Descripcion, s)));
                NoCajaRadDropDownList.Items.Insert(0, new RadListDataItem { Value = null, Text = "Ninguna" });

                var cajaporDefecto = Globales.NoCajaPorDefecto;

                var confCajaPorDefecto = ConfigurationManager.AppSettings["CajaPorDefecto"];

                if (confCajaPorDefecto != null)
                    cajaporDefecto = byte.Parse(confCajaPorDefecto);


                var caja = dc.Caja.SingleOrDefault(s => s.NoCaja == cajaporDefecto);

                if (caja == null)
                    NoCajaRadDropDownList.SelectedIndex = 0;
                else
                    NoCajaRadDropDownList.SelectedValue = caja;
                
                //NoCajaRadDropDownList.Visible = CajaLabel.Visible = dc.Caja.Count() > 1; //Si tiene más de 1 caja declarada se activa combo

                ActualizarComboTurnos(caja);

            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(CajaComunWin.Herramientas.Globales.MsBoxLook(),"Error Detectado. Detalle:\n\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Application.ExitThread();
            }

        }

        private void ActualizarComboTurnos(CajaComun.Datos.Caja caja)
        {
            var turnos = dc.Turno.Where(s => !s.Cerrado).ToList().Where(s=>caja == null || String.IsNullOrEmpty(s.Cajas) || s.Cajas.Split(new[] { ',', ' ' }, StringSplitOptions.RemoveEmptyEntries).Select(n => Convert.ToInt32(n)).ToList().Contains(caja.CajaId));

            TurnoRadDropDownList.Items.Clear();
            TurnoRadDropDownList.Items.AddRange(turnos.OrderBy(s => s.FechaInicio).Select(s => new RadListDataItem(s.Descripcion + " (" + s.FechaInicio + ")", s)));
            TurnoRadDropDownList.Items.Insert(0, new RadListDataItem { Value = null, Text = "Ninguno" });

            //TurnoRadDropDownList.SelectedIndex = turnos.Any() && Globales.NoCajaPorDefecto != 0 ? 1 : 0;
            TurnoRadDropDownList.SelectedIndex = turnos.Any() ? 1 : 0;

            //TurnoRadDropDownList.Visible = TurnoLabel.Visible = TurnoRadDropDownList.Items.Count > 1;
        }

        private void NoCajaRadDropDownList_SelectedIndexChanged(object sender, Telerik.WinControls.UI.Data.PositionChangedEventArgs e)
        {
            ActualizarComboTurnos(NoCajaRadDropDownList.SelectedValue as CajaComun.Datos.Caja);
        }

        private void AceptarButton_Click(object sender, EventArgs e)
        {
            var usuario = dc.Usuario.FirstOrDefault(s => (s.EstadoRegistro == (byte)EstadoRegistro.Activo || s.EstadoRegistro == (byte)EstadoRegistro.NoVisible) && s.NombreUsuario.ToUpper() == UsuarioTextBox.Text.ToUpper());
            
            if (usuario != null && usuario.Password == StringHelper.GetMd5Hash(ClaveMaskedEditBox.Text))
            {
                GlobalesComunes.UsuarioActual = usuario;
                Globales.NoCaja = NoCajaRadDropDownList.SelectedValue as CajaComun.Datos.Caja;
                Globales.Turno = TurnoRadDropDownList.SelectedValue as Turno;

                ClaveDesktopAlert.Hide();
                Hide();
                //SeguridadTabla.PonerSeguridadTodoSistema();
                if (!ViolacionTabla.ExisteViolacionSistemaCompleto())
                {
                    SplashScreenManager.ShowImage(Resources.splatwindows, true, true);
                    Application.DoEvents();

                    DataHelper.EscribirBitacora(OperacionesDatos.Otros, "El usuario " + usuario.NombreCompleto + " entró al Sistema.");                    
                    
                    //SalvaRestaura.Salvar();
                    var frmPrincipal = new Principal();
                    //SplashScreenManager.HideImage();
                    frmPrincipal.ShowDialog();
                    frmPrincipal.Dispose();
                    Close();
                }
                else
                {
                    //DataHelper.EscribirBitacora(OperacionesDatos.Otros, "El usuario " + usuario.NombreCompleto + " entró al Sistema pero había violación de la Base de Datos y se abortó.");
                    Application.ExitThread();
                }
            }
            else
            {
                ClaveDesktopAlert.Show();
                UsuarioTextBox.Focus();
            }
        }

        private void UsuarioPassword_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                SelectNextControl(ActiveControl, true, true, true, true);
            } 
        }

        private void EditBox_Enter(object sender, EventArgs e)
        {
            ((RadTextBox)sender).SelectAll();
        }
        
        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            SplashScreenManager.CloseForm(false);
        }
    }
}
