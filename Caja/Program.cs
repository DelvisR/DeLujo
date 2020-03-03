using System;
using System.Diagnostics;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;
using Caja.Controles;
using Caja.Herramientas;
using Caja.Interfaces;
using CajaComun;
using CajaComunWin.Controles;
using CajaComunWin.Herramientas;
using DevExpress.LookAndFeel;
using DevExpress.Utils;
using DevExpress.XtraSplashScreen;
using Globales = Caja.Herramientas.Globales;

namespace Caja
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        
        [STAThread]
        private static void Main()
        {
            //var dc = new CajaDataContext();
            //var prods = dc.Producto.Where(s => s.Codigo == "425" | s.Codigo == "426").ToList();
            //var c = prods.Count;
            //GlobalesComunes.UsuarioActual = dc.Usuario.FirstOrDefault();
            ////dc.CreateDatabase();

            //Verifico que la aplicación no este ejecutandose, si está le pongo el foco
            if (WinApi.IsProcessOpen())
            {
                Application.ExitThread();
                return;
            }
           
//#if !DEBUG
            if (!Debugger.IsAttached)
            {
                //Global Exception Handler
                Application.ThreadException += ApplicationOnThreadException;
                Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException, true);
                AppDomain.CurrentDomain.UnhandledException += CurrentDomainOnUnhandledException;
            }
//#endif

            //var config = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);

            // The following line provides localization for data formats. 
             Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo("es-MX");

             // The following line provides localization for the application's user interface. 
             Thread.CurrentThread.CurrentUICulture = new System.Globalization.CultureInfo("es");

             Logger.Info($"Versión: {VersionHelper.Version}, Fecha de Versión: {VersionHelper.VersionDate}, Fecha de Compilación: {VersionHelper.BuildDate}");

            //if (Utilidades.TieneLicencia()) //Se chequea licencia de pc
            //{

                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);

                //Establece Tema de todos los controles de Telerik de la aplicación
                //ThemeResolutionService.ApplicationThemeName = "Desert";

                //Establece theme solo a donde estoy y sus hijos y no afecta cuando personalizamos RadMessageBox.SetThemeName("Desert")
                //ThemeResolutionService.ApplyThemeToControlTree(this, "Windows7");

                DevExpress.Skins.SkinManager.EnableFormSkins();
                DevExpress.UserSkins.BonusSkins.Register();
                UserLookAndFeel.Default.SetSkinStyle("DevExpress Style");
                AppearanceObject.DefaultFont = new Font("Tahoma", 11F); // Define el tamaño de letra para toda la aplicacion DevExpress

                SplashScreenManager.ShowForm(typeof(CajaWaitForm), true, true);

                TransactionHelper.OverrideMaximumTimeout(60); // 1 horas maximo

                if (/*GlobalesComunes.ChequearLicencia &&*/ !ManejadorLicencia.ChequearLicenciaExistente()) //chequear licencia server
                {
                    var lic = new ActivarLicencia();
                    if (lic.ShowDialog() != DialogResult.OK) return;
                }

                //if (!RuntimePolicyHelper.LegacyV2RuntimeEnabledSuccessfully)
                //    XtraMessageBox.Show(CajaComunWin.Herramientas.Globales.MsBoxLook(),"Para que las tareas de mantenimiento de la Base de Datos funcionen de forma correcta debe agregar en el fichero de configuración del Sistema: \n\n <startup useLegacyV2RuntimeActivationPolicy=\"true\"/> ", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);

                //// The following line provides localization for data formats. 
                //System.Threading.Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo("es-MX");

                //// The following line provides localization for the application's user interface. 
                //System.Threading.Thread.CurrentThread.CurrentUICulture = new System.Globalization.CultureInfo("es");

                
                Application.Run(new UsuarioPassword());
            //}
        }

        public static void ApplicationOnThreadException(object sender, ThreadExceptionEventArgs e)
        {
            //if (AppDomain.CurrentDomain.FriendlyName.EndsWith("vshost.exe")) return; //not catch exceptions when debugging

            ExceptionHelper.TrataException(e.Exception);
        }

        public static void CurrentDomainOnUnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            //if (AppDomain.CurrentDomain.FriendlyName.EndsWith("vshost.exe")) return; //not catch exceptions when debugging

            ExceptionHelper.TrataException(e.ExceptionObject as Exception);
        }

        
    }
}
