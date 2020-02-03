using System;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using CajaComun;
using CajaComun.Datos;
using CajaComunWin.Controles;
using DevExpress.XtraSplashScreen;

namespace CajaComunWin.Herramientas
{
    #region Trabajo con Ventanas

    public class WinApi
    {
        [DllImport("user32.dll")]
        public static extern bool CreateCaret(IntPtr hWnd, IntPtr hBitmap, int nWidth, int nHeight);

        [DllImport("user32.dll")]
        public static extern bool ShowCaret(IntPtr hWnd);

        [DllImport("user32.dll")]
        public static extern IntPtr GetFocus();

        [DllImport("user32.dll", EntryPoint = "GetSystemMetrics")]
        public static extern int GetSystemMetrics(int which);

        [DllImport("user32.dll")]
        public static extern void SetWindowPos(IntPtr hwnd, IntPtr hwndInsertAfter, int x, int y, int width, int height, uint flags);

        [DllImport("user32.dll")]
        private static extern bool SetForegroundWindow(IntPtr hWnd);
        [DllImport("user32.dll")]
        private static extern
            bool ShowWindowAsync(IntPtr hWnd, int nCmdShow);
        [DllImport("user32.dll")]
        private static extern
            bool IsIconic(IntPtr hWnd);

        private const int SW_HIDE = 0;
        private const int SW_SHOWNORMAL = 1;
        private const int SW_SHOWMINIMIZED = 2;
        private const int SW_SHOWMAXIMIZED = 3;
        private const int SW_SHOWNOACTIVATE = 4;
        private const int SW_RESTORE = 9;
        private const int SW_SHOWDEFAULT = 10;

        private const int SM_CXSCREEN = 0;
        private const int SM_CYSCREEN = 1;
        private static IntPtr HWND_TOP = IntPtr.Zero;
        private const int SWP_SHOWWINDOW = 64; // 0×0040

        public static int ScreenX
        {
            get { return GetSystemMetrics(SM_CXSCREEN); }
        }

        public static int ScreenY
        {
            get { return GetSystemMetrics(SM_CYSCREEN); }
        }

        public static void SetWinFullScreen(IntPtr hwnd)
        {
            SetWindowPos(hwnd, HWND_TOP, 0, 0, ScreenX, ScreenY, SWP_SHOWWINDOW);
        }

        private static double GetCorrectedWorkingAreaFactor(double workingAreaFactor)
        {
            const double MIN_FACTOR = 0.2;
            const double MAX_FACTOR = 1.0;

            if (workingAreaFactor < MIN_FACTOR) return MIN_FACTOR;
            if (workingAreaFactor > MAX_FACTOR) return MAX_FACTOR;

            return workingAreaFactor;
        }

        public static void SetDialogSizes(Form form, Control sizableControl, string text, double MAX_WIDTH_FACTOR = 0.7, double MAX_HEIGHT_FACTOR = 0.9)
        {
            //Set maximum dialog size
            form.MaximumSize = new Size(Convert.ToInt32(SystemInformation.WorkingArea.Width * GetCorrectedWorkingAreaFactor(MAX_WIDTH_FACTOR)),
                                                          Convert.ToInt32(SystemInformation.WorkingArea.Height * GetCorrectedWorkingAreaFactor(MAX_HEIGHT_FACTOR)));

            //Calculate dialog start size: Try to auto-size width to show longest text row
            var rowSize = Size.Empty;
            var maxTextRowWidth = 0;
            var maxTextRowHeight = 0f;
            var stringRows = StringHelper.GetStringRows(text);
            using (var graphics = form.CreateGraphics())
            {
                maxTextRowHeight = graphics.MeasureString(" ", sizableControl.Font).Height;

                foreach (var textForRow in stringRows)
                {
                    rowSize = graphics.MeasureString(textForRow, sizableControl.Font, form.MaximumSize.Width).ToSize();
                    if (rowSize.Width > maxTextRowWidth) maxTextRowWidth = rowSize.Width;
                }
            }

            //Set dialog start size
            form.Size = new Size(maxTextRowWidth + form.Width - sizableControl.Width,
                                               Convert.ToInt32(maxTextRowHeight * stringRows.Count()) + form.Height - sizableControl.Height);
        }

        public static bool IsProcessOpen()
        {
            string proc = Process.GetCurrentProcess().ProcessName;
            // get the list of all processes by that name
            Process[] processes = Process.GetProcessesByName(proc);
            // if there is more than one process...
            if (processes.Length > 1)
            {
                // Assume there is our process, which we will terminate, 
                // and the other process, which we want to bring to the 
                // foreground. This assumes there are only two processes 
                // in the processes array, and we need to find out which 
                // one is NOT us.

                // get our process
                Process p = Process.GetCurrentProcess();
                int n = 0;        // assume the other process is at index 0
                // if this process id is OUR process ID...
                if (processes[0].Id == p.Id)
                {
                    // then the other process is at index 1
                    n = 1;
                }
                // get the window handle
                IntPtr hWnd = processes[n].MainWindowHandle;
                // if iconic, we need to restore the window
                if (IsIconic(hWnd))
                {
                    ShowWindowAsync(hWnd, SW_RESTORE);
                }
                // bring it to the foreground
                SetForegroundWindow(hWnd);
                // exit our process
                return true;
            }

            return false;
        }
    }

    public class Wait : IDisposable
    {
        public Wait()
        {
            Enabled = true;
            SplashScreenManager.CloseForm(false);
            SplashScreenManager.ShowForm(typeof(CajaWaitForm), true, true);
        }

        public Wait(Form parentForm, bool modal = false)
        {
            Enabled = true;
            SplashScreenManager.CloseForm(false);
            SplashScreenManager.ShowForm(parentForm, typeof(CajaWaitForm), true, true, false, modal ? ParentFormState.Locked : ParentFormState.Unlocked);
        }

        public Wait(string caption, string description)
        {
            Enabled = true;
            SplashScreenManager.CloseForm(false);
            SplashScreenManager.ShowForm(typeof(CajaWaitForm), true, true);
            SplashScreenManager.Default.SetWaitFormCaption(caption);
            SplashScreenManager.Default.SetWaitFormDescription(description);
        }

        public Wait(Form parentForm, string caption, string description, bool modal = false)
        {
            Enabled = true;
            SplashScreenManager.CloseForm(false);
            SplashScreenManager.ShowForm(parentForm, typeof(CajaWaitForm), true, true, false, modal ? ParentFormState.Locked : ParentFormState.Unlocked);
            SplashScreenManager.Default.SetWaitFormCaption(caption);
            SplashScreenManager.Default.SetWaitFormDescription(description);
        }

        public void Dispose()
        {
            Enabled = false;
            SplashScreenManager.CloseForm(false);
        }

        public static bool Enabled
        {
            get { return Application.UseWaitCursor; }
            set
            {
                if (value == Application.UseWaitCursor) return;
                Application.UseWaitCursor = value;
                var f = Form.ActiveForm;
                if (f != null && f.Handle != IntPtr.Zero)   // Send WM_SETCURSOR
                    SendMessage(f.Handle, 0x20, f.Handle, (IntPtr)1);
            }
        }
        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wp, IntPtr lp);
    }

    public static class ApplicationHelper
    {
        public static void Wait()
        {
            CloseWait();
            SplashScreenManager.ShowForm(typeof(CajaWaitForm), true, true);
        }

        public static void Wait(Form parentForm, bool modal = false)
        {
            CloseWait();
            SplashScreenManager.ShowForm(parentForm, typeof(CajaWaitForm), true, true, false, modal ? ParentFormState.Locked : ParentFormState.Unlocked);
        }

        public static void Wait(string caption, string description)
        {
            CloseWait();
            SplashScreenManager.ShowForm(typeof(CajaWaitForm), true, true);
            SplashScreenManager.Default.SetWaitFormCaption(caption);
            SplashScreenManager.Default.SetWaitFormDescription(description);
        }

        public static void Wait(Form parentForm, string caption, string description, bool modal = false)
        {
            CloseWait();
            SplashScreenManager.ShowForm(parentForm, typeof(CajaWaitForm), true, true, false, modal ? ParentFormState.Locked : ParentFormState.Unlocked);
            SplashScreenManager.Default.SetWaitFormCaption(caption);
            SplashScreenManager.Default.SetWaitFormDescription(description);
        }

        public static void CloseWait()
        {
            SplashScreenManager.CloseForm(false);
        }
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
}
