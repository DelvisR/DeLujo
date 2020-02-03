using System;
using System.Linq;
using CajaComun;
using CajaComun.Datos;
using DevExpress.Web.ASPxClasses;
using DevExpress.Web.ASPxEditors;

namespace CajaWeb
{
    public partial class Autenticacion : System.Web.UI.Page
    {

        //protected override void OnPreInit(EventArgs e)
        //{
        //    var cadena = AppHelper.DevolverValorLicencia();

        //    if (String.IsNullOrEmpty(cadena))
        //        throw new Exception("No se encuentra el Servidor SQL Server. Verifique que tenga instalada la Licencia de forma correcta.");
                
        //    Session["sqlServer"] = cadena.Split('|')[1];
            
        //    base.OnPreInit(e);
        //}
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack  && !IsCallback)
            {
                CmbCaja.DataBind();
                if (CmbCaja.Items.Count > 0)
                {
                    CmbCaja.SelectedIndex = 0;
                    LlenaComboTurnos(Convert.ToInt32(CmbCaja.Value));
                }
            }
        }

        protected void CmbTurno_Callback(object source, CallbackEventArgsBase e)
        {
            LlenaComboTurnos(Convert.ToInt32(e.Parameter));
        }

        private void LlenaComboTurnos(int cajaId)
        {
           CmbTurno.DataSource = new CajaDataContext().Turno.Where(s => !s.Cerrado).ToList()
               .Where(s=>String.IsNullOrEmpty(s.Cajas) || s.Cajas.Split(new[] { ',', ' ' }, StringSplitOptions.RemoveEmptyEntries)
                   .Select(n => Convert.ToInt32(n)).ToList().Contains(cajaId)).OrderBy(t => t.FechaInicio);
            CmbTurno.DataBind();
            if (CmbTurno.Items.Count > 0)
                CmbTurno.SelectedIndex = 0;
        }

        protected void tbPassword_OnValidation(object sender, ValidationEventArgs e)
        {
            if (string.IsNullOrEmpty(tbLogin.Text) || string.IsNullOrEmpty(tbPassword.Text))
                e.IsValid = false;
            else
            {
                var dc = new CajaDataContext();
                var usuario = dc.Usuario.FirstOrDefault(s => (s.EstadoRegistro == (byte)EstadoRegistro.Activo || s.EstadoRegistro == (byte)EstadoRegistro.NoVisible) && s.NombreUsuario.ToUpper() == tbLogin.Text.ToUpper());

                if (usuario == null || usuario.Password != StringHelper.GetMd5Hash(tbPassword.Text))
                    e.IsValid = false;
                else
                {
                    Session["UsuarioActual"] = usuario;
                    var conf = dc.Configuracion.FirstOrDefault();
                    Session["_NombreCentro"] = conf != null ? conf.NombreCentro : "Sistema Venta por Caja";
                }
            }
        }

        protected void btOK_Click(object sender, EventArgs e)
        {
            if(ASPxEdit.AreEditorsValid(PanelContainer)) 
            {
                var dc = new CajaDataContext();

                Session["CajaActual"] = dc.Caja.FirstOrDefault(s => s.CajaId == (int)CmbCaja.Value);
                Session["TurnoActual"] = dc.Turno.FirstOrDefault(s => s.TurnoId == (int)CmbTurno.Value); 
                
                Response.Redirect("~/Default.aspx", true); 
            }
        }


    }
}