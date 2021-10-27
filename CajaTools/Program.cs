using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading;
using System.Windows.Forms;
using CajaComun;
using CajaComunWin.Controles;
using CajaComunWin.Herramientas;
using DevExpress.UserSkins;
using DevExpress.Skins;
using DevExpress.LookAndFeel;
using DevExpress.Utils;
using DevExpress.XtraPrinting;
using DevExpress.XtraSplashScreen;

namespace CajaTools
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            //Verifico que la aplicación no este ejecutandose, si está le pongo el foco
            if (WinApi.IsProcessOpen())
            {
                Application.ExitThread();
                return;
            }

            //Global Exception Handler
            Application.ThreadException += ApplicationOnThreadException;
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException, true);
            AppDomain.CurrentDomain.UnhandledException += CurrentDomainOnUnhandledException;

            // The following line provides localization for data formats. 
            System.Threading.Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo("es-MX");

            // The following line provides localization for the application's user interface. 
            System.Threading.Thread.CurrentThread.CurrentUICulture = new System.Globalization.CultureInfo("es");

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            SkinManager.EnableFormSkins();
            BonusSkins.Register();
            UserLookAndFeel.Default.SetSkinStyle("DevExpress Style");
            AppearanceObject.DefaultFont = new Font("Tahoma", 11F); // Define el tamaño de letra para toda la aplicacion DevExpress

            SplashScreenManager.ShowForm(typeof(CajaWaitForm), true, true);

            TransactionHelper.OverrideMaximumTimeout(60); // 1 horas maximo

            Application.Run(new Provision());
        }

        public static void ApplicationOnThreadException(object sender, ThreadExceptionEventArgs e)
        {
            TrataException(e.Exception);
        }

        public static void CurrentDomainOnUnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            //if (AppDomain.CurrentDomain.FriendlyName.EndsWith("vshost.exe")) return; //not catch exceptions when debugging

            TrataException(e.ExceptionObject as Exception);
        }

        private static void TrataException(Exception e)
        {
            try
            {
                Logger.Error(e);
            }
            catch (Exception ex)
            {
                Logger.Error(ex);
            }
        }
    }
}
