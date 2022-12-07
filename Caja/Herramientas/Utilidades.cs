using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Linq.Dynamic;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows.Forms;
using Caja.Controles;
using Caja.Informes;
using Caja.Interfaces;
using CajaComun;
using CajaComun.Datos;
using DevExpress.LookAndFeel;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraPrinting;
using DevExpress.XtraReports.UI;
using Telerik.WinControls;
using Telerik.WinControls.Themes;
using Telerik.WinControls.UI;
using Telerik.WinControls.UI.Localization;
using System.Management;
using System.Runtime.Serialization;
using System.Text;
using CajaComunWin.Controles;
using CajaComunWin.Herramientas;
using DevExpress.XtraSplashScreen;

namespace Caja.Herramientas
{
    public static class Utilidades
    {
        #region Exportar Ventas al Versat
        //Lima
        public static void ExportarVentas(string dirWin, string consecutivo, List<ProductosVentas> listaProducto)
        {
            //Encabezado
            var fechamovimiento = DateTime.Now;
            dirWin += @"\B" + consecutivo + ".Fac";
            if (File.Exists(dirWin))
            {//Borrar el fichero para crearlo de nuevo
                File.Delete(dirWin);
            }

            var sw = new StreamWriter(dirWin);
            // if()
            // sw.WriteLine("CLyD.2003*");
            sw.WriteLine("Numero=" + consecutivo);
            sw.WriteLine("MC=Moneda Nacional");
            sw.WriteLine("OM=Moneda Convertible");
            sw.WriteLine("Fecha=" + fechamovimiento.ToShortDateString());
            sw.WriteLine("Entidad=0001"); //**Entidad
            sw.WriteLine("Concepto=001");//**Concepto
            sw.WriteLine("Comercial=" + GlobalesComunes.UsuarioActual.NombreUsuario); // GARCIA GUERRA
            sw.WriteLine("CtaBancoMC=40596112769003");
            sw.WriteLine("CtaBancoOM=");
            sw.WriteLine("Forma=EFECTIVO");
            sw.WriteLine("Operacion=VENTAS EN EFECTIVOS"); //****Poner siempre esta operacion
            sw.WriteLine("Observacion=venta del dia" + fechamovimiento.Day.ToString() + "/" + fechamovimiento.Month.ToString());
            sw.WriteLine("MA=");
            sw.WriteLine("CtoArancel=");
            sw.WriteLine("PorcientoAra=0");
            sw.WriteLine("Talon=001");
            sw.WriteLine("VtaCadena=0");
            sw.WriteLine("NomHecho=" + GlobalesComunes.UsuarioActual.NombreUsuario);
            sw.WriteLine("CargoHecho=Especialista Comercial");
            sw.WriteLine("CIHecho=");
            sw.WriteLine("NomJA=");
            sw.WriteLine("CIJA=");
            sw.WriteLine("NomTra=");
            sw.WriteLine("Chapa=");
            sw.WriteLine("LicTra=");
            sw.WriteLine("CITra=");
            sw.WriteLine("NomCliente="); sw.WriteLine("CargoCliente=");
            sw.WriteLine("CICliente=");
            sw.WriteLine("[Detalle]");
            //Lisstado de los productos de la factura |
            //voy a convertir las cantidades a int pues esto es para tiendas solamente hay q ver para los centros culturales
            foreach (var prod in listaProducto)
            {
                sw.WriteLine(prod.Area.Trim() + "|" + prod.TipoArea.Trim() + "|" + prod.CodigoProducto.Trim() + "|" + prod.Um.Trim() + "|" +
                                Convert.ToInt32(prod.Cantidad).ToString() + "|0|0|0|0|0|" + decimal.Round(prod.PrecioVenta, 2).ToString() + "|");
            }
            sw.WriteLine("[PieFirma]"); sw.Close();
            //fecha = fecha.AddMonths(int.Parse(esprueba));
            //esprueba = "1";
            ////string fechaCad = fecha.Day.ToString() + "/" + fecha.Month.ToString() + "/" + fecha.Year;
            //sw.WriteLine(serial + "|" + nombreserver + "|" + fecha.ToBinary() + "|" + esprueba + "|" + nroCaja + "| Katy");
            //sw.Close();
        }
        #endregion

        #region Otras

        //public static bool TieneLicencia()
        //{
        //    var cadena = AppHelper.DevolverValorLicencia();

        //    if (string.IsNullOrEmpty(cadena)) return false;

        //    var configuraciones = cadena.Split('|'); //pcId, fecha, #Caja, seguridad, licencia
        //    //var locDisco = ObtenerNoDisco();
        //    var pcId = ManagerPcIdentifier.Value();

        //    if (Encoding.UTF8.GetString(Convert.FromBase64String(configuraciones[0])) != pcId) return false;

        //    Globales.NoCajaPorDefecto = (byte)(configuraciones.Length > 2 && configuraciones[2] != "" ? Convert.ToByte(configuraciones[2]) : 0);
        //    GlobalesComunes.ChequearSeguridad = configuraciones.Length <= 3 || configuraciones[3] == "" || Convert.ToBoolean(Convert.ToByte(configuraciones[3]));
        //    GlobalesComunes.ChequearLicencia = configuraciones.Length <= 4 || configuraciones[4] == "" || Convert.ToBoolean(Convert.ToByte(configuraciones[4]));

        //    long fecha;
        //    long.TryParse(configuraciones[1], out fecha);
        //    var fecVencimiento = DateTime.FromBinary(fecha);

        //    var fechaHoy = DateTime.Parse(DateTime.Now.Day + "/" + DateTime.Now.Month + "/" + DateTime.Now.Year).Date;

        //    if (fechaHoy > fecVencimiento)
        //    {
        //        XtraMessageBox.Show(CajaComunWin.Herramientas.Globales.MsBoxLook(),"Su Licencia Caducó. Contacte a su Distribuidor", "Información", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //        return false;
        //    }
        //    return true;
        //}

        #endregion

        //#region UTILITARIOS AVANZADOS (ENCRIPTAR, LICENCIA, NODISCO)

        //public static string ObtenerNoDisco()
        //{
        //    var currentDir = new DirectoryInfo(Environment.SystemDirectory);
        //    string path = string.Format("win32_logicaldisk.deviceid=\"{0}\"", currentDir.Root.Name.Replace("\\", ""));
        //    var disk = new ManagementObject(path);
        //    disk.Get();

        //    //foreach (PropertyData property in disk.Properties)
        //    //{
        //    //    string name = property.Name.PadRight(25);
        //    //    string value = (property.Value ?? string.Empty)
        //    //      .ToString().PadRight(25);
        //    string serial = disk["VolumeSerialNumber"].ToString();
        //    return serial;
        //}

        //#endregion
    }

    #region Violacion

    public class ViolacionTabla
    {

        /// <summary>
        /// Comprueba si existe violación de seguridad en las tablas
        /// </summary>
        /// <returns></returns>
        public static bool EstaViolada(params string[] tablas)
        {
            foreach (var tablaViolada in from tabla in tablas select EstaViolada(tabla) into tablaViolada where tablaViolada != null select tablaViolada)
            {
                ViolacionDatos(tablaViolada);
                return true;
            }

            return false;
        }

        private static string EstaViolada(string tabla)
        {
            using (var dc = new CajaDataContext())
            {
                var registroNomenclador = dc.TablaSistema.SingleOrDefault(n => n.Tabla == tabla);

                // Tabla bloqueada, no se revisa, si Orden tabla es mayor que 0 significa que un usuario está escribiendo en dicha tabla
                if (registroNomenclador == null || registroNomenclador.EnUso > 0)
                    return null;

                // Calculo la suma CRC de la tabla seleccionada
                var sumaCrc = SeguridadTabla.CalcularValor(tabla);

                var valor1 = StringHelper.GetMd5Hash((sumaCrc + registroNomenclador.TablaID).ToString());

                var valor2 = StringHelper.GetMd5Hash((sumaCrc + tabla.Length).ToString());

                if (registroNomenclador.Campo1 != valor1 || registroNomenclador.Campo2 != valor2)
                    return tabla;

                return null;
            }
        }

        /// <summary>
        /// Revisar las seguridad de todas las tablas
        /// </summary>
        public static bool ExisteViolacionSistemaCompleto()
        {
            return false;
            using (var dc = new CajaDataContext())
            {
                var listaTablasVioladas = (from n in dc.TablaSistema.Where(s => !(s.EnUso > 0)).AsParallel().WithMergeOptions(ParallelMergeOptions.FullyBuffered)
                                           where EstaViolada(n.Tabla) != null
                                           select n.Tabla).ToArray();

                if (listaTablasVioladas.Length > 0)
                {
                    ViolacionDatos(listaTablasVioladas);
                    return true;
                }

                //if (EstaVioladaNomenclador()) return true;

                return false;
            }
        }

        public static bool EstaVioladaNomenclador()
        {
            //var nochequear = new[] { "TablaSistema", "ResumeSeguridad" };

            using (var dc = new CajaDataContext())
            {
                //var ts = dc.TablaSistema.Select(t => t.Tabla).ToArray();

                //if (dc.GetTables().Any(t => !t.StartsWith("sys_") && !ts.Contains(t) && !nochequear.Contains(t)))
                //{
                //    ViolacionDatos("TablaSistema");
                //    return true;
                //}
                
                var valor = Math.Pow(SeguridadTabla.CalcularValor("TablaSistema"), 2) / 2;
                    
                var registroSeguridad = dc.ResumeSeguridad.SingleOrDefault();

                if (registroSeguridad == null || Math.Abs(registroSeguridad.Seguridad - valor) > 0.00001)
                {
                    ViolacionDatos("TablaSistema");
                    return true;
                }

                return false;
            }
        }

        private static void ViolacionDatos(params string[] tabla)
        {
            // Elimino el menú activo para evitar que me vuelvan a acceder a él por la barra de direcciones
            Globales.EstaViolada = true;
            var tablaViolada = tabla.Aggregate(string.Empty, (current, establa) => current + (establa + "\n"));
            XtraMessageBox.Show(CajaComunWin.Herramientas.Globales.MsBoxLook(), "Existe violación en la Base de Datos.\n\nTablas violadas:\n\n" + tablaViolada,
                            "Información", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //Si existe alguna pantalla abierta la cierro
            ApplicationHelper.CloseCurrentForm();

            var frmRestaura = new Restaura();
            frmRestaura.ShowDialog();
            frmRestaura.Dispose();
        }
    }

    #endregion Seguridad

    #region Trabajo con Ventanas

    //public class WinApi
    //{
    //    [DllImport("user32.dll")]
    //    public static extern bool CreateCaret(IntPtr hWnd, IntPtr hBitmap, int nWidth, int nHeight);

    //    [DllImport("user32.dll")]
    //    public static extern bool ShowCaret(IntPtr hWnd);

    //    [DllImport("user32.dll")]
    //    public static extern IntPtr GetFocus();

    //    [DllImport("user32.dll", EntryPoint = "GetSystemMetrics")]
    //    public static extern int GetSystemMetrics(int which);

    //    [DllImport("user32.dll")]
    //    public static extern void SetWindowPos(IntPtr hwnd, IntPtr hwndInsertAfter, int x, int y, int width, int height, uint flags);

    //    [DllImport("user32.dll")]
    //    private static extern bool SetForegroundWindow(IntPtr hWnd);
    //    [DllImport("user32.dll")]
    //    private static extern
    //        bool ShowWindowAsync(IntPtr hWnd, int nCmdShow);
    //    [DllImport("user32.dll")]
    //    private static extern
    //        bool IsIconic(IntPtr hWnd);

    //    private const int SW_HIDE = 0;
    //    private const int SW_SHOWNORMAL = 1;
    //    private const int SW_SHOWMINIMIZED = 2;
    //    private const int SW_SHOWMAXIMIZED = 3;
    //    private const int SW_SHOWNOACTIVATE = 4;
    //    private const int SW_RESTORE = 9;
    //    private const int SW_SHOWDEFAULT = 10;

    //    private const int SM_CXSCREEN = 0;
    //    private const int SM_CYSCREEN = 1;
    //    private static IntPtr HWND_TOP = IntPtr.Zero;
    //    private const int SWP_SHOWWINDOW = 64; // 0×0040

    //    public static int ScreenX
    //    {
    //        get { return GetSystemMetrics(SM_CXSCREEN); }
    //    }

    //    public static int ScreenY
    //    {
    //        get { return GetSystemMetrics(SM_CYSCREEN); }
    //    }

    //    public static void SetWinFullScreen(IntPtr hwnd)
    //    {
    //        SetWindowPos(hwnd, HWND_TOP, 0, 0, ScreenX, ScreenY, SWP_SHOWWINDOW);
    //    }

    //    private static double GetCorrectedWorkingAreaFactor(double workingAreaFactor)
    //    {
    //        const double MIN_FACTOR = 0.2;
    //        const double MAX_FACTOR = 1.0;

    //        if (workingAreaFactor < MIN_FACTOR) return MIN_FACTOR;
    //        if (workingAreaFactor > MAX_FACTOR) return MAX_FACTOR;

    //        return workingAreaFactor;
    //    }

    //    public static void SetDialogSizes(Form form, Control sizableControl, string text, double MAX_WIDTH_FACTOR = 0.7, double MAX_HEIGHT_FACTOR = 0.9)
    //    {
    //        //Set maximum dialog size
    //        form.MaximumSize = new Size(Convert.ToInt32(SystemInformation.WorkingArea.Width * GetCorrectedWorkingAreaFactor(MAX_WIDTH_FACTOR)),
    //                                                      Convert.ToInt32(SystemInformation.WorkingArea.Height * GetCorrectedWorkingAreaFactor(MAX_HEIGHT_FACTOR)));

    //        //Calculate dialog start size: Try to auto-size width to show longest text row
    //        var rowSize = Size.Empty;
    //        var maxTextRowWidth = 0;
    //        var maxTextRowHeight = 0f;
    //        var stringRows = StringHelper.GetStringRows(text);
    //        using (var graphics = form.CreateGraphics())
    //        {
    //            maxTextRowHeight = graphics.MeasureString(" ", sizableControl.Font).Height;

    //            foreach (var textForRow in stringRows)
    //            {
    //                rowSize = graphics.MeasureString(textForRow, sizableControl.Font, form.MaximumSize.Width).ToSize();
    //                if (rowSize.Width > maxTextRowWidth) maxTextRowWidth = rowSize.Width;
    //            }
    //        }

    //        //Set dialog start size
    //        form.Size = new Size(maxTextRowWidth + form.Width - sizableControl.Width,
    //                                           Convert.ToInt32(maxTextRowHeight * stringRows.Count()) + form.Height - sizableControl.Height);
    //    }

    //    public static bool IsProcessOpen()
    //    {
    //        string proc = Process.GetCurrentProcess().ProcessName;
    //        // get the list of all processes by that name
    //        Process[] processes = Process.GetProcessesByName(proc);
    //        // if there is more than one process...
    //        if (processes.Length > 1)
    //        {
    //            // Assume there is our process, which we will terminate, 
    //            // and the other process, which we want to bring to the 
    //            // foreground. This assumes there are only two processes 
    //            // in the processes array, and we need to find out which 
    //            // one is NOT us.

    //            // get our process
    //            Process p = Process.GetCurrentProcess();
    //            int n = 0;        // assume the other process is at index 0
    //            // if this process id is OUR process ID...
    //            if (processes[0].Id == p.Id)
    //            {
    //                // then the other process is at index 1
    //                n = 1;
    //            }
    //            // get the window handle
    //            IntPtr hWnd = processes[n].MainWindowHandle;
    //            // if iconic, we need to restore the window
    //            if (IsIconic(hWnd))
    //            {
    //                ShowWindowAsync(hWnd, SW_RESTORE);
    //            }
    //            // bring it to the foreground
    //            SetForegroundWindow(hWnd);
    //            // exit our process
    //            return true;
    //        }

    //        return false;
    //    }
    //}

    //public class Wait : IDisposable
    //{
    //    public Wait()
    //    {
    //        Enabled = true;
    //        SplashScreenManager.CloseForm(false);
    //        SplashScreenManager.ShowForm(typeof(CajaWaitForm), true, true);
    //    }

    //    public Wait(Form parentForm, bool modal = false)
    //    {
    //        Enabled = true;
    //        SplashScreenManager.CloseForm(false);
    //        SplashScreenManager.ShowForm(parentForm, typeof(CajaWaitForm), true, true, false, modal ? ParentFormState.Locked : ParentFormState.Unlocked);
    //    }

    //    public Wait(string caption, string description)
    //    {
    //        Enabled = true;
    //        SplashScreenManager.CloseForm(false);
    //        SplashScreenManager.ShowForm(typeof(CajaWaitForm), true, true);
    //        SplashScreenManager.Default.SetWaitFormCaption(caption);
    //        SplashScreenManager.Default.SetWaitFormDescription(description);
    //    }

    //    public Wait(Form parentForm, string caption, string description, bool modal = false)
    //    {
    //        Enabled = true;
    //        SplashScreenManager.CloseForm(false);
    //        SplashScreenManager.ShowForm(parentForm, typeof(CajaWaitForm), true, true, false, modal ? ParentFormState.Locked : ParentFormState.Unlocked);
    //        SplashScreenManager.Default.SetWaitFormCaption(caption);
    //        SplashScreenManager.Default.SetWaitFormDescription(description);
    //    }

    //    public void Dispose()
    //    {
    //        Enabled = false;
    //        SplashScreenManager.CloseForm(false);
    //    }

    //    public static bool Enabled
    //    {
    //        get { return Application.UseWaitCursor; }
    //        set
    //        {
    //            if (value == Application.UseWaitCursor) return;
    //            Application.UseWaitCursor = value;
    //            var f = Form.ActiveForm;
    //            if (f != null && f.Handle != IntPtr.Zero)   // Send WM_SETCURSOR
    //                SendMessage(f.Handle, 0x20, f.Handle, (IntPtr)1);
    //        }
    //    }
    //    [System.Runtime.InteropServices.DllImport("user32.dll")]
    //    private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wp, IntPtr lp);
    //}

    public static class ApplicationHelper
    {
        public static void CloseCurrentForm()
        {
            if (SplashScreenManager.Default != null && SplashScreenManager.Default.IsSplashFormVisible) SplashScreenManager.CloseForm(false); 

            if (Application.OpenForms.Count == 0) return;

            var currentForm = Application.OpenForms[Application.OpenForms.Count - 1];

            if (!(currentForm is Caja.Interfaces.Principal) && currentForm.Visible)
                Application.OpenForms.Cast<Form>().Last().Close();
        }

        //public static void Wait()
        //{
        //    CloseWait();
        //    SplashScreenManager.ShowForm(typeof(CajaWaitForm), true, true);
        //}

        //public static void Wait(Form parentForm, bool modal = false)
        //{
        //    CloseWait();
        //    SplashScreenManager.ShowForm(parentForm, typeof(CajaWaitForm), true, true, false, modal ? ParentFormState.Locked : ParentFormState.Unlocked);
        //}

        //public static void Wait(string caption, string description)
        //{
        //    CloseWait();
        //    SplashScreenManager.ShowForm(typeof(CajaWaitForm), true, true);
        //    SplashScreenManager.Default.SetWaitFormCaption(caption);
        //    SplashScreenManager.Default.SetWaitFormDescription(description);
        //}

        //public static void Wait(Form parentForm, string caption, string description, bool modal = false)
        //{
        //    CloseWait();
        //    SplashScreenManager.ShowForm(parentForm, typeof(CajaWaitForm), true, true, false, modal ? ParentFormState.Locked : ParentFormState.Unlocked);
        //    SplashScreenManager.Default.SetWaitFormCaption(caption);
        //    SplashScreenManager.Default.SetWaitFormDescription(description);
        //}

        //public static void CloseWait()
        //{
        //    SplashScreenManager.CloseForm(false);
        //}
    }

    /// <span class="code-SummaryComment"><summary></span>
    /// Class used to preserve / restore / maximize state of the form
    /// <span class="code-SummaryComment"></summary></span>
    public class FormState
    {
        private FormWindowState winState;
        private FormBorderStyle brdStyle;
        private bool topMost;
        private Rectangle bounds;
        private Form mdiParent;

        public bool IsMaximized = false;

        public void Maximize(Form targetForm)
        {
            if (!IsMaximized)
            {
                IsMaximized = true;
                Save(targetForm);
                targetForm.WindowState = FormWindowState.Maximized;
                targetForm.FormBorderStyle = FormBorderStyle.None;
                targetForm.TopMost = true;
                targetForm.MdiParent = null;
                WinApi.SetWinFullScreen(targetForm.Handle);
            }
        }

        public void Save(Form targetForm)
        {
            winState = targetForm.WindowState;
            brdStyle = targetForm.FormBorderStyle;
            topMost = targetForm.TopMost;
            bounds = targetForm.Bounds;
            mdiParent = targetForm.MdiParent;

        }

        public void Restore(Form targetForm)
        {
            targetForm.WindowState = winState;
            targetForm.FormBorderStyle = brdStyle;
            targetForm.TopMost = topMost;
            targetForm.Bounds = bounds;
            targetForm.MdiParent = mdiParent;
            IsMaximized = false;
        }
    }

    #endregion

    #region ExceptionHelper

    public static class ExceptionHelper
    {
        public static void TrataException(Exception e)
        {
            if (e is LicenciaException)
            {
                if (MessageBox.Show(e.Message + Environment.NewLine + @"Desea proporcionar una nueva Licencia", "Error de Licencia", MessageBoxButtons.YesNo, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1) == DialogResult.Yes)
                {
                    using (var dc = new CajaDataContext())
                    {
                        var licencia = dc.Licencia.FirstOrDefault();
                        licencia.SegundoDato = "";
                        dc.SubmitChanges(TipoSubmit.SinCamposControlNiBitacora);
                        Application.Restart();
                    }
                }
            }
            else
            {
                frmShowErrorMessage.Show("Se ha detectado algún tipo de error en el Sistema.\n\n" + e.Message, "Error", e.ToString());

                ApplicationHelper.CloseCurrentForm();

                try
                {
                    Logger.Error(e);

                    if (e is CajaException) return;

                    ComunExceptionHelper.AgregarException(e.ToString());
                }
                catch (Exception ex)
                {
                    Logger.Error(ex);

                    frmShowErrorMessage.Show(ex.Message, "Error", ex.ToString());
                }
                finally
                {
                    //Application.ExitThread();
                    //Environment.Exit(-1);
                }
            }

            var proc = Process.GetCurrentProcess();
            proc.Kill();
        }
    }

    #endregion

    #region Traducciones

    /// <summary>
    /// Traducir el grid a español
    /// </summary>
    public class SpanishRadGridLocalizationProvider : RadGridLocalizationProvider
    {
        public override string GetLocalizedString(string id)
        {
            switch (id)
            {

                case RadGridStringId.CustomFilterDialogTrue:
                    return "Verdadero";
                case RadGridStringId.CustomFilterDialogFalse:
                    return "Falso";

                case RadGridStringId.FilterMenuAvailableFilters:
                    return "Filtro Disponible";
                case RadGridStringId.FilterMenuSearchBoxText:
                    return "Buscar...";
                case RadGridStringId.FilterMenuClearFilters:
                    return "Limpiar filtro";
                case RadGridStringId.FilterMenuButtonOK:
                    return "OK";
                case RadGridStringId.FilterMenuButtonCancel:
                    return "Cancelar";
                case RadGridStringId.FilterMenuSelectionAll:
                    return "Todo";
                case RadGridStringId.FilterMenuSelectionAllSearched:
                    return "Todos los Resultados de la búsqueda";
                case RadGridStringId.FilterMenuSelectionNull:
                    return "Nulo";
                case RadGridStringId.FilterMenuSelectionNotNull:
                    return "No es Nulo";

                case RadGridStringId.FilterFunctionSelectedDates:
                    return "Filtrar por una fecha específica:";
                case RadGridStringId.FilterFunctionToday:
                    return "Hoy";
                case RadGridStringId.FilterFunctionYesterday:
                    return "Ayer";
                case RadGridStringId.FilterFunctionDuringLast7days:
                    return "Durante los últimos 7 días";

                case RadGridStringId.FilterLogicalOperatorAnd:
                    return "Y";
                case RadGridStringId.FilterLogicalOperatorOr:
                    return "O";
                case RadGridStringId.FilterCompositeNotOperator:
                    return "NO";

                case RadGridStringId.DeleteRowMenuItem:
                    return "Borrar Fila";
                case RadGridStringId.SortAscendingMenuItem:
                    return "Ordenado Ascendente";
                case RadGridStringId.SortDescendingMenuItem:
                    return "Ordenado Descendente";
                case RadGridStringId.ClearSortingMenuItem:
                    return "Quitar Orden";
                case RadGridStringId.ConditionalFormattingMenuItem:
                    return "Formato condicional";
                case RadGridStringId.GroupByThisColumnMenuItem:
                    return "Agrupa por esta columna";
                case RadGridStringId.UngroupThisColumn:
                    return "Desagrupa por esta columna";
                case RadGridStringId.ColumnChooserMenuItem:
                    return "Columna seleccionada";
                case RadGridStringId.HideMenuItem:
                    return "Esconder Columna";
                case RadGridStringId.HideGroupMenuItem:
                    return "Esconder Groupo";
                case RadGridStringId.UnpinMenuItem:
                    return "Liberar Columna";
                case RadGridStringId.UnpinRowMenuItem:
                    return "Liberar Fila";
                case RadGridStringId.PinMenuItem:
                    return "Estado Fijado";
                case RadGridStringId.PinAtLeftMenuItem:
                    return "Fijar a la Izquierda";
                case RadGridStringId.PinAtRightMenuItem:
                    return "Fijar a la Derecha";
                case RadGridStringId.PinAtBottomMenuItem:
                    return "Fijar al final";
                case RadGridStringId.PinAtTopMenuItem:
                    return "Fijar arriba";
                case RadGridStringId.BestFitMenuItem:
                    return "Ajustar al tamaño";
                case RadGridStringId.PasteMenuItem:
                    return "Pegar";
                case RadGridStringId.EditMenuItem:
                    return "Editar";
                case RadGridStringId.ClearValueMenuItem:
                    return "Borrar Valor";
                case RadGridStringId.CopyMenuItem:
                    return "Copiar";
                case RadGridStringId.CutMenuItem:
                    return "Cortar";
                case RadGridStringId.AddNewRowString:
                    return "Haga Click aquí para agregar una fila";
                case RadGridStringId.ConditionalFormattingSortAlphabetically:
                    return "Ordenar columnas alfabeticamente";
                case RadGridStringId.ConditionalFormattingCaption:
                    return "Reglas par Formato condicional";
                case RadGridStringId.ConditionalFormattingLblColumn:
                    return "Formatear celdas solo con";
                case RadGridStringId.ConditionalFormattingLblName:
                    return "Nombre de la regla";
                case RadGridStringId.ConditionalFormattingLblType:
                    return "Valor de la celda";
                case RadGridStringId.ConditionalFormattingLblValue1:
                    return "Valor1";
                case RadGridStringId.ConditionalFormattingLblValue2:
                    return "Valor2";
                case RadGridStringId.ConditionalFormattingGrpConditions:
                    return "Regla";
                case RadGridStringId.ConditionalFormattingGrpProperties:
                    return "Propieadad de la regla";
                case RadGridStringId.ConditionalFormattingChkApplyToRow:
                    return "Aplicar este fomato a toda la fila";
                case RadGridStringId.ConditionalFormattingChkApplyOnSelectedRows:
                    return "Aplicar este formato si la fila está seleccionada";
                case RadGridStringId.ConditionalFormattingBtnAdd:
                    return "Agregar nueva regla";
                case RadGridStringId.ConditionalFormattingBtnRemove:
                    return "Borrar";
                case RadGridStringId.ConditionalFormattingBtnOK:
                    return "OK";
                case RadGridStringId.ConditionalFormattingBtnCancel:
                    return "Cancelar";
                case RadGridStringId.ConditionalFormattingBtnApply:
                    return "Aplicar";
                case RadGridStringId.ConditionalFormattingRuleAppliesOn:
                    return "Aplicar Regla a";
                case RadGridStringId.ConditionalFormattingCondition:
                    return "Condición";
                case RadGridStringId.ConditionalFormattingExpression:
                    return "Expresión";
                case RadGridStringId.ConditionalFormattingChooseOne:
                    return "[Seleccionar uno]";
                case RadGridStringId.ConditionalFormattingEqualsTo:
                    return "igual a [Valor1]";
                case RadGridStringId.ConditionalFormattingIsNotEqualTo:
                    return "no es igual a [Valor1]";
                case RadGridStringId.ConditionalFormattingStartsWith:
                    return "comienza con [Valor1]";
                case RadGridStringId.ConditionalFormattingEndsWith:
                    return "termina con [Valor1]";
                case RadGridStringId.ConditionalFormattingContains:
                    return "contiene [Valor1]";
                case RadGridStringId.ConditionalFormattingDoesNotContain:
                    return "no contiene [Valor1]";
                case RadGridStringId.ConditionalFormattingIsGreaterThan:
                    return "es mayor que [Valor1]";
                case RadGridStringId.ConditionalFormattingIsGreaterThanOrEqual:
                    return "es mayor o igual a [Valor1]";
                case RadGridStringId.ConditionalFormattingIsLessThan:
                    return "es menor que [Valor1]";
                case RadGridStringId.ConditionalFormattingIsLessThanOrEqual:
                    return "es menor o igual a [Valor1]";
                case RadGridStringId.ConditionalFormattingIsBetween:
                    return "entre [Valor1] y [Valor2]";
                case RadGridStringId.ConditionalFormattingIsNotBetween:
                    return "no está entre [Valor1] y [Valor1]";
                case RadGridStringId.ConditionalFormattingLblFormat:
                    return "Formato";

                case RadGridStringId.ConditionalFormattingBtnExpression:
                    return "Editor de Expresiones ";
                case RadGridStringId.ConditionalFormattingTextBoxExpression:
                    return "Expresión";

                case RadGridStringId.ConditionalFormattingPropertyGridCaseSensitive:
                    return "Distinguir mayúsculas de minúsculas";
                case RadGridStringId.ConditionalFormattingPropertyGridCellBackColor:
                    return "Color de fondo de la celda";
                case RadGridStringId.ConditionalFormattingPropertyGridCellForeColor:
                    return "Color de la letra de la celda";
                case RadGridStringId.ConditionalFormattingPropertyGridEnabled:
                    return "Disponible";
                case RadGridStringId.ConditionalFormattingPropertyGridRowBackColor:
                    return "Color de fondo de la fila";
                case RadGridStringId.ConditionalFormattingPropertyGridRowForeColor:
                    return "Color de la letra de la fila";
                case RadGridStringId.ConditionalFormattingPropertyGridRowTextAlignment:
                    return "Alinear texto en la fila";
                case RadGridStringId.ConditionalFormattingPropertyGridTextAlignment:
                    return "Alinear texto";

                case RadGridStringId.ColumnChooserFormCaption:
                    return "Seleccionar Columna";
                case RadGridStringId.ColumnChooserFormMessage:
                    return "Arrastre el encabezado de la columna\ngrid aquí para borrarla\nde  esta vista.";
                case RadGridStringId.GroupingPanelDefaultMessage:
                    return "Arrastre aquí el encabezado de la columna para Agruparla.";
                case RadGridStringId.GroupingPanelHeader:
                    return "Agrupar por:";
                case RadGridStringId.NoDataText:
                    return "No hay datos que mostrar";
                case RadGridStringId.CompositeFilterFormErrorCaption:
                    return "Error en el filtr";
                case RadGridStringId.CompositeFilterFormInvalidFilter:
                    return "El filtro compuesto no es válido.";

                case RadGridStringId.ExpressionMenuItem:
                    return "Expresión";
                case RadGridStringId.ExpressionFormTitle:
                    return "Crear Expresión";
                case RadGridStringId.ExpressionFormFunctions:
                    return "Funciones";
                case RadGridStringId.ExpressionFormFunctionsText:
                    return "Texto";
                case RadGridStringId.ExpressionFormFunctionsAggregate:
                    return "Agregado";
                case RadGridStringId.ExpressionFormFunctionsDateTime:
                    return "Fecha-Hora";
                case RadGridStringId.ExpressionFormFunctionsLogical:
                    return "Logico";
                case RadGridStringId.ExpressionFormFunctionsMath:
                    return "Matemático";
                case RadGridStringId.ExpressionFormFunctionsOther:
                    return "Otro";
                case RadGridStringId.ExpressionFormOperators:
                    return "Operadores";
                case RadGridStringId.ExpressionFormConstants:
                    return "Constantes";
                case RadGridStringId.ExpressionFormFields:
                    return "Campos";
                case RadGridStringId.ExpressionFormDescription:
                    return "Descripción";
                case RadGridStringId.ExpressionFormResultPreview:
                    return "Resultados previos";
                case RadGridStringId.ExpressionFormTooltipPlus:
                    return "Más";
                case RadGridStringId.ExpressionFormTooltipMinus:
                    return "Menos";
                case RadGridStringId.ExpressionFormTooltipMultiply:
                    return "Multicar";
                case RadGridStringId.ExpressionFormTooltipDivide:
                    return "Dividir";
                case RadGridStringId.ExpressionFormTooltipModulo:
                    return "Módulo";
                case RadGridStringId.ExpressionFormTooltipEqual:
                    return "Igual";
                case RadGridStringId.ExpressionFormTooltipNotEqual:
                    return "Desigual";
                case RadGridStringId.ExpressionFormTooltipLess:
                    return "Menor";
                case RadGridStringId.ExpressionFormTooltipLessOrEqual:
                    return "Menor o Igual";
                case RadGridStringId.ExpressionFormTooltipGreaterOrEqual:
                    return "Mayor o Igual";
                case RadGridStringId.ExpressionFormTooltipGreater:
                    return "Mayor";
                case RadGridStringId.ExpressionFormTooltipAnd:
                    return "Logico \"Y\"";
                case RadGridStringId.ExpressionFormTooltipOr:
                    return "Logico \"O\"";
                case RadGridStringId.ExpressionFormTooltipNot:
                    return "Logico \"NO\"";
                case RadGridStringId.ExpressionFormAndButton:
                    return string.Empty; //if empty, default button image is used
                case RadGridStringId.ExpressionFormOrButton:
                    return string.Empty; //if empty, default button image is used
                case RadGridStringId.ExpressionFormNotButton:
                    return string.Empty; //if empty, default button image is used
                case RadGridStringId.ExpressionFormOKButton:
                    return "OK";
                case RadGridStringId.ExpressionFormCancelButton:
                    return "Cancelar";
                default:
                    return base.GetLocalizedString(id);
            }
        }
    }

    public class SpanishRadPageViewLocalizationProvider : RadPageViewLocalizationProvider
    {
        public override string GetLocalizedString(string id)
        {
            switch (id)
            {
                case RadPageViewStringId.CloseButtonTooltip:
                    return "Cerrar página Actual";
                case RadPageViewStringId.ItemListButtonTooltip:
                    return "Páginas Disponibles";
                case RadPageViewStringId.LeftScrollButtonTooltip:
                    return "Mover a la Izquierda";
                case RadPageViewStringId.RightScrollButtonTooltip:
                    return "Mover a la Derecha";
                case RadPageViewStringId.ShowMoreButtonsItemCaption:
                    return "Mostrar más botones";
                case RadPageViewStringId.ShowFewerButtonsItemCaption:
                    return "Mostrar menos botones";
                case RadPageViewStringId.AddRemoveButtonsItemCaption:
                    return "Adicionar o Eliminar botones";
                case RadPageViewStringId.ItemCloseButtonTooltip:
                    return "Cerrar Página";
                case RadPageViewStringId.NewItemTooltipText:
                    return "Agregar nueva Página";
            }

            return base.GetLocalizedString(id);
        }
    }

    #endregion Traducciones

    #region PrintHelper

    public static class DevExpressHelper
    {       
        #region DevExpress Printing Add

        public static void ShowPreview(DevExpress.XtraPrinting.IPrintable sender, string nombreReporte = "", bool papelHorizontal = false)
        {

            Globales.PantallaPrincipal.CajaPrintableComponentLink.Component = sender;

            var phf = Globales.PantallaPrincipal.CajaPrintableComponentLink.PageHeaderFooter as PageHeaderFooter;

            var nombreCentro = string.Empty;

            using (var dc = new CajaDataContext())
            {
                var conf = dc.Configuracion.FirstOrDefault();
                if (conf != null)
                    nombreCentro = conf.NombreCentro;
            }

            var headerText = nombreCentro + Environment.NewLine + Environment.NewLine + nombreReporte;

            phf.Header.Content.Clear();
            phf.Header.Content.AddRange(new[] { "[Image 0]", headerText });
            phf.Header.LineAlignment = BrickAlignment.Center;

            var footerLeftColumn = "Usuario: " + GlobalesComunes.UsuarioActual.NombreCompleto + Environment.NewLine + Globales.Version;
            var footerRightColumn = "Fecha de Emisión: [Date Printed]" + Environment.NewLine + "Página: [Page # of Pages #]";

            phf.Footer.Content.Clear();
            phf.Footer.Content.AddRange(new[] { footerLeftColumn, string.Empty, footerRightColumn });
            phf.Footer.LineAlignment = BrickAlignment.Far;

            var gridColumns = new List<GridColumn>();

            if (sender is CajaGridControl)
            {
                var grid = sender as CajaGridControl;

                var nombresGrid = String.IsNullOrEmpty(grid.MostrarBotonEliminarEnViews) ? new string[] { } : grid.MostrarBotonEliminarEnViews.Split(',');

                gridColumns.AddRange(from GridView view in (sender as CajaGridControl).ViewCollection where nombresGrid.Contains(view.Name) select view.Columns.ColumnByFieldName("Borrar") into col where col != null select col);
            }

            foreach (var gridColumn in gridColumns)
            {
                gridColumn.Visible = false;
            }

            Globales.PantallaPrincipal.CajaPrintableComponentLink.Landscape = papelHorizontal;

            Globales.PantallaPrincipal.CajaPrintableComponentLink.CreateDocument();

            Globales.PantallaPrincipal.CajaPrintableComponentLink.ShowRibbonPreviewDialog(UserLookAndFeel.Default);

            foreach (var gridColumn in gridColumns)
            {
                gridColumn.Visible = true;
            }
        }

        #endregion

        public static void ImprimirMovimiento(IWin32Window owner, CajaDataContext dc, Movimiento movimiento, bool esConversion = false)
        {
            var ventaRpt = new MovimientosXtraReport(dc, movimiento, esConversion) { NombreReporte = "Informe de Movimiento de Productos" };

            var printTool = new ReportPrintTool(ventaRpt);

            // Invoke the Print Preview form modally,  
            // and load the report document into it. 
            printTool.ShowRibbonPreviewDialog(owner, UserLookAndFeel.Default);
        }

        public static void ImprimirFactura(IWin32Window owner, Movimiento movimiento)
        {
            var facturaRpt = new FacturaXtraReport(movimiento);

            var printTool = new ReportPrintTool(facturaRpt);

            // Invoke the Print Preview form modally,  
            // and load the report document into it. 
            printTool.ShowRibbonPreviewDialog(owner, UserLookAndFeel.Default);
        }
    }

    #endregion

    #region AutoScrollHelper
    /// <summary>
    /// Utilizada para hacer Auto Scroll en un GridView de DevExperience cuando se realiza el Drag && Drop
    /// </summary>
    public class AutoScrollHelper
    {
        public AutoScrollHelper(GridView view)
        {
            fGrid = view.GridControl;
            fView = view;
            fScrollInfo = new ScrollInfo(this, view);
        }

        private GridControl fGrid;
        private GridView fView;
        private ScrollInfo fScrollInfo;
        public int ThresholdInner = 20;
        public int ThresholdOutter = 100;
        public int HorizontalScrollStep = 10;

        public int ScrollTimerInterval
        {
            get { return fScrollInfo.scrollTimer.Interval; }
            set { fScrollInfo.scrollTimer.Interval = value; }
        }

        public void ScrollIfNeeded()
        {
            Point pt = fGrid.PointToClient(Control.MousePosition);
            Rectangle rect = fView.ViewRect;
            fScrollInfo.GoLeft = (pt.X > rect.Left - ThresholdOutter) && (pt.X < rect.Left + ThresholdInner);
            fScrollInfo.GoRight = (pt.X > rect.Right - ThresholdInner) && (pt.X < rect.Right + ThresholdOutter);
            fScrollInfo.GoUp = (pt.Y < rect.Top + ThresholdInner) && (pt.Y > rect.Top - ThresholdOutter);
            fScrollInfo.GoDown = (pt.Y > rect.Bottom - ThresholdInner) && (pt.Y < rect.Bottom + ThresholdOutter);
            Console.WriteLine("{0} {1} {2} {3} {4}", pt, fScrollInfo.GoLeft, fScrollInfo.GoRight, fScrollInfo.GoUp, fScrollInfo.GoDown);
        }

        internal class ScrollInfo
        {
            internal Timer scrollTimer;
            private GridView view = null;
            private bool left, right, up, down;

            private AutoScrollHelper owner;

            public ScrollInfo(AutoScrollHelper owner, GridView view)
            {
                this.owner = owner;
                this.view = view;
                this.scrollTimer = new Timer();
                this.scrollTimer.Tick += new EventHandler(scrollTimer_Tick);
            }

            public bool GoLeft
            {
                get { return left; }
                set
                {
                    if (left != value)
                    {
                        left = value;
                        CalcInfo();
                    }
                }
            }

            public bool GoRight
            {
                get { return right; }
                set
                {
                    if (right != value)
                    {
                        right = value;
                        CalcInfo();
                    }
                }
            }

            public bool GoUp
            {
                get { return up; }
                set
                {
                    if (up != value)
                    {
                        up = value;
                        CalcInfo();
                    }
                }
            }

            public bool GoDown
            {
                get { return down; }
                set
                {
                    if (down != value)
                    {
                        down = value;
                        CalcInfo();
                    }
                }
            }

            private void scrollTimer_Tick(object sender, System.EventArgs e)
            {
                owner.ScrollIfNeeded();

                if (GoDown)
                    view.TopRowIndex++;
                if (GoUp)
                    view.TopRowIndex--;
                if (GoLeft)
                    view.LeftCoord -= owner.HorizontalScrollStep;
                if (GoRight)
                    view.LeftCoord += owner.HorizontalScrollStep;

                if ((Control.MouseButtons & MouseButtons.Left) == MouseButtons.None)
                    scrollTimer.Stop();
            }

            private void CalcInfo()
            {
                if (!(GoDown && GoLeft && GoRight && GoUp))
                    scrollTimer.Stop();

                if (GoDown || GoLeft || GoRight || GoUp)
                    scrollTimer.Start();
            }
        }
    }

    #endregion

    #region Assembly Attribute Accessors

    public static class AssemblyAttributeAccessors
    {

        public static string AssemblyTitle
        {
            get
            {
                // Get all Title attributes on this assembly
                object[] attributes =
                    Assembly.GetExecutingAssembly().GetCustomAttributes(typeof (AssemblyTitleAttribute), false);
                // If there is at least one Title attribute
                if (attributes.Length > 0)
                {
                    // Select the first one
                    AssemblyTitleAttribute titleAttribute = (AssemblyTitleAttribute) attributes[0];
                    // If it is not an empty string, return it
                    if (titleAttribute.Title != "")
                        return titleAttribute.Title;
                }
                // If there was no Title attribute, or if the Title attribute was the empty string, return the .exe name
                return System.IO.Path.GetFileNameWithoutExtension(Assembly.GetExecutingAssembly().CodeBase);
            }
        }

        public static string AssemblyVersion
        {
            get { return Assembly.GetExecutingAssembly().GetName().Version.ToString(); }
        }

        public static string AssemblyDescription
        {
            get
            {
                // Get all Description attributes on this assembly
                object[] attributes =
                    Assembly.GetExecutingAssembly().GetCustomAttributes(typeof (AssemblyDescriptionAttribute), false);
                // If there aren't any Description attributes, return an empty string
                if (attributes.Length == 0)
                    return "";
                // If there is a Description attribute, return its value
                return ((AssemblyDescriptionAttribute) attributes[0]).Description;
            }
        }

        public static string AssemblyProduct
        {
            get
            {
                // Get all Product attributes on this assembly
                object[] attributes =
                    Assembly.GetExecutingAssembly().GetCustomAttributes(typeof (AssemblyProductAttribute), false);
                // If there aren't any Product attributes, return an empty string
                if (attributes.Length == 0)
                    return "";
                // If there is a Product attribute, return its value
                return ((AssemblyProductAttribute) attributes[0]).Product;
            }
        }

        public static string AssemblyCopyright
        {
            get
            {
                // Get all Copyright attributes on this assembly
                object[] attributes =
                    Assembly.GetExecutingAssembly().GetCustomAttributes(typeof (AssemblyCopyrightAttribute), false);
                // If there aren't any Copyright attributes, return an empty string
                if (attributes.Length == 0)
                    return "";
                // If there is a Copyright attribute, return its value
                return ((AssemblyCopyrightAttribute) attributes[0]).Copyright;
            }
        }

        public static string AssemblyCompany
        {
            get
            {
                // Get all Company attributes on this assembly
                object[] attributes =
                    Assembly.GetExecutingAssembly().GetCustomAttributes(typeof (AssemblyCompanyAttribute), false);
                // If there aren't any Company attributes, return an empty string
                if (attributes.Length == 0)
                    return "";
                // If there is a Company attribute, return its value
                return ((AssemblyCompanyAttribute) attributes[0]).Company;
            }
        }
    }

    #endregion
}
