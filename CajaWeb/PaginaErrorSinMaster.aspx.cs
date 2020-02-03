using System;

namespace CajaWeb
{
    public partial class PaginaErrorSinMaster : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;

            var le = Server.GetLastError() ?? new Exception("Ocurrió algún error no controlado por el Sistema.");

            var ex = le.GetBaseException();

            //var mensaje = ex.Message.Replace("\t", string.Empty).Replace("\r", string.Empty).Replace("\n", string.Empty).Replace("'", string.Empty);
            //mensaje += " lauched by [" + ex.Source + "]";

            //errorLiteral.Text = mensaje;
            errorLiteral.Text = ex.ToString();


            // Clear the error from the server
            Server.ClearError();
        }
    }
}