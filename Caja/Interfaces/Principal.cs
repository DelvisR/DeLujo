using Caja.Controles;
using Caja.Herramientas;
using Caja.Properties;
using CajaComun;
using CajaComun.Datos;
using DevExpress.LookAndFeel;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Views.Grid.ViewInfo;
using DevExpress.XtraReports.UI;
using DevExpress.XtraSplashScreen;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Telerik.WinControls;
using Telerik.WinControls.UI;
using MenuItem = CajaComun.Datos.MenuItem;

namespace Caja.Interfaces
{
    public partial class Principal : ShapedForm
    {
        #region Declaraciones

        public CajaDataContext dc = new CajaDataContext();

        #endregion

        #region Menu

        private static bool SinHijos(int padreId, IEnumerable<MenuItem> coleccion)
        {
            return coleccion.All(hijo => hijo.PadreId != padreId);
        }

        public void CreaMenu()
        {
            CajaMenu.Items.Clear();

            var menuItems = dc.MenuItem.Where(m => GlobalesComunes.UsuarioActual.UsuarioId == 0 || m.EstadoRegistro == (byte)EstadoRegistro.Activo).OrderBy(m => m.Orden).ToList();

            var nivelSuperior = dc.Configuracion.FirstOrDefault()?.NivelSuperior ?? true;

            List<KeyValuePair<int, byte>> menuesyPermiso = null;

            if (GlobalesComunes.UsuarioActual.UsuarioId != 0)
            {
                menuesyPermiso = dc.Rol.Where(r => r.UsuarioRol.Any(ur => ur.UsuarioId == GlobalesComunes.UsuarioActual.UsuarioId)).Select(r => r.Permiso) //Obtengo todos los roles del usuario
                        .SelectMany(permiso => permiso, (permiso, per) => new KeyValuePair<int, byte>(per.MenuItemId, per.TipoPermiso)).ToList() //Obtengo todos los menues y su tipo de acceso de dichos roles
                        .OrderBy(p => p.Key).ThenByDescending(p => p.Value) // Ordenos los menues de forma tal que los Tipos de Acceso mayores queden de primero por si se repiten los menues
                        .GroupBy(b => b.Key).Select(g => g.First()).ToList(); // tomo de todos los menues que tiene acceso el primero por si se repiten

                menuItems.RemoveAll(m => !string.IsNullOrEmpty(m.Pantalla) && !menuesyPermiso.Exists(mp => mp.Key == m.MenuItemId));
                //Elimino todos los que no tenga acceso

                menuItems.RemoveAll(m => string.IsNullOrEmpty(m.Pantalla) && SinHijos(m.MenuItemId, menuItems));
                //Elimino todos los padres sin hijos
            }

            foreach (var item in menuItems)
            {
                if (item.PadreId == null)
                {
                    var tipoPermiso = (byte)(GlobalesComunes.UsuarioActual.UsuarioId == 0 ? 2 : menuesyPermiso.FirstOrDefault(mp => mp.Key == item.MenuItemId).Value); //Value tiene el tipo de acceso

                    var padreItem = new RadMenuItem
                    {
                        Text = item.NombreMenu,
                        ToolTipText = item.Descripcion,
                        Image = item.Imagen != null ? ImageHelper.GetImageFromBytes(item.Imagen) : null,
                        Font = new Font("Segoe UI", 15F),
                        Tag = tipoPermiso + "|" + item.Modal + "|" + item.EsInforme + "|" + item.Parametro,
                        AccessibleName = item.Pantalla,
                        Enabled = ((item.AperturaCierre == (byte)AperturaCierre.Apertura && Globales.Turno != null)
                                    || (item.AperturaCierre == (byte)AperturaCierre.Cierre && Globales.Turno == null)
                                    || (item.AperturaCierre == (byte)AperturaCierre.Nada)
                                  )
                                  && ((item.NecesitaCaja && Globales.NoCaja != null) || !item.NecesitaCaja)
                    };

                    if (!string.IsNullOrEmpty(item.Pantalla))
                        padreItem.Click += menuItem_Click;

                    CajaMenu.Items.Add(padreItem);

                    var hijos = menuItems.Where(s => (GlobalesComunes.UsuarioActual.UsuarioId == 0 || s.EstadoRegistro == (byte)EstadoRegistro.Activo) && s.PadreId == item.MenuItemId).ToList();

                    if (hijos.Any())
                        CreaMenuHijos(menuItems, ref padreItem, item, hijos, menuesyPermiso, nivelSuperior);
                }
            }
            //dc.Dispose();
        }

        private void CreaMenuHijos(List<MenuItem> menuItems, ref RadMenuItem menuItem, MenuItem padreItem, List<MenuItem> subItems, List<KeyValuePair<int, byte>> menuesyPermiso, bool nivelSuperior)
        {
            foreach (var item in subItems)
            {
                if (item.PadreId != null && item.PadreId == padreItem.MenuItemId)
                {
                    var tipoPermiso = GlobalesComunes.UsuarioActual.UsuarioId == 0
                        ? (byte)TipoPermiso.Modificacion
                        : item.Centralizado && !nivelSuperior
                            ? (byte)TipoPermiso.Lectura
                            : menuesyPermiso.FirstOrDefault(mp => mp.Key == item.MenuItemId).Value; //Value tiene el tipo de acceso

                    var hijoItem = new RadMenuItem
                    {
                        Text = item.NombreMenu,
                        ToolTipText = item.Descripcion,
                        Image = item.Imagen != null ? ImageHelper.GetImageFromBytes(item.Imagen) : null,
                        Font = new Font("Segoe UI", 13F),
                        Tag = tipoPermiso + "|" + item.Modal + "|" + item.EsInforme + "|" + item.Parametro,
                        AccessibleName = item.Pantalla,
                        Enabled = ((item.AperturaCierre == (byte)AperturaCierre.Apertura && Globales.Turno != null)
                                    || (item.AperturaCierre == (byte)AperturaCierre.Cierre && Globales.Turno == null)
                                    || (item.AperturaCierre == (byte)AperturaCierre.Nada)
                                  )
                                  && ((item.NecesitaCaja && Globales.NoCaja != null) || !item.NecesitaCaja)
                    };

                    if (!string.IsNullOrEmpty(item.Pantalla))
                        hijoItem.Click += menuItem_Click;

                    menuItem.Items.Add(hijoItem);

                    var hijos = menuItems.Where(s => (GlobalesComunes.UsuarioActual.UsuarioId == 0 || s.EstadoRegistro == (byte)EstadoRegistro.Activo) && s.PadreId == item.MenuItemId).ToList();

                    if (hijos.Any())
                        CreaMenuHijos(menuItems, ref hijoItem, item, hijos, menuesyPermiso, nivelSuperior);
                }
            }
        }

        void menuItem_Click(object sender, EventArgs e)
        {

            if (ActiveMdiChild != null && !ActiveMdiChild.Validate()) return;

            var menu = sender as RadMenuItem;

            if (SplashScreenManager.Default != null && SplashScreenManager.Default.IsSplashFormVisible) return;

            //si el menu que selecciona ya está activo, no hago nada
            if (ActiveMdiChild != null && ActiveMdiChild.GetType().Name == menu.AccessibleName) return;

            //while (ActiveMdiChild != null)
            if (ActiveMdiChild != null) ActiveMdiChild.Close();

            if (ViolacionTabla.ExisteViolacionSistemaCompleto()) return;

            var modal = bool.Parse((menu.Tag as string).Split('|')[1]);
            var esInforme = bool.Parse((menu.Tag as string).Split('|')[2]);
            var parametro = (menu.Tag as string).Split('|')[3];

            if (esInforme)
            {
                Cursor = Cursors.WaitCursor;

                var inf = string.IsNullOrEmpty(parametro)
                    ? (XtraReport)Activator.CreateInstance(Type.GetType("Caja.Informes." + menu.AccessibleName))
                    : (XtraReport)Activator.CreateInstance(Type.GetType("Caja.Informes." + menu.AccessibleName), parametro);

                var printTool = new ReportPrintTool(inf);
                //printTool.PreviewRibbonForm.Icon = this.Icon;

                Cursor = Cursors.Default;

                if (modal)
                    printTool.ShowRibbonPreviewDialog(this, UserLookAndFeel.Default);
                else
                    printTool.ShowRibbonPreview(this, UserLookAndFeel.Default);

                return;
            }

            var tipoPermiso = byte.Parse((menu.Tag as string).Split('|')[0]);

            try
            {
                Cursor = Cursors.WaitCursor;

                var frmX = string.IsNullOrEmpty(parametro)
                ? Activator.CreateInstance(Type.GetType("Caja.Interfaces." + menu.AccessibleName))
                : Activator.CreateInstance(Type.GetType("Caja.Interfaces." + menu.AccessibleName), parametro);

                Cursor = Cursors.Default;

                if (frmX != null)
                {
                    var frm = (Form)frmX;

                    if (frmX is CajaForm)
                        CajaComunWin.Herramientas.ApplicationHelper.Wait(this);

                    frm.Text = menu.Text;
                    frm.Tag = tipoPermiso;
                    if (modal)
                        frm.ShowDialog();
                    else
                    {
                        frm.MdiParent = this;
                        frm.Show();
                    }
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show(CajaComunWin.Herramientas.Globales.MsBoxLook(), ex.InnerException != null ? ex.InnerException.Message : ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        #endregion

        public Principal()
        {
            InitializeComponent();

            RadButtonElement b = new RadImageButtonElement();
            b.ShowBorder = false;
            b.Image = Resources.Minimizar;
            b.Click += B_Click;
            CajaTitleBar.TitleBarElement.SystemButtons.Children.Insert(0, b);

            //Globales.Turno = dc.Turno.FirstOrDefault(t => !t.Cerrado);

            CreaMenu();

            //DesktopAlertManager.Instance.SetActiveScreen(Screen.AllScreens[1]);
            DesktopAlertManager.Instance.SetActiveScreen(Screen.FromControl(this));

            ThemeResolutionService.LoadPackageResource("Caja.Resources.CajaDesktopAlertThemeDesert.tssp");
        }

        private void B_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void Principal_Load(object sender, EventArgs e)
        {
            NombreUsuariolabel.Text = "Usuario: " + GlobalesComunes.UsuarioActual.NombreCompleto;

            if (Globales.NoCaja != null)
                CajaLabel.Text = "Caja: " + Globales.NoCaja.NoCaja + " <<" + Globales.NoCaja.Descripcion + ">>";

            if (Globales.Turno != null)
                FechaInicioTurnoLabel.Text = "Turno: " + Globales.Turno.Descripcion + " (" + Globales.Turno.FechaInicio.ToString("ddd, d MMM yyyy h:mm t") + ")";

            AgregarToolTips();

            CajaDesktopAlert.ThemeName = "CajaDesktopAlertThemeDesert";

            Globales.PantallaPrincipal = this;

            var conf = dc.Configuracion.FirstOrDefault();
            if (conf != null)
            {
                if (conf.Logo != null)
                    CajaPrintableComponentLink.Images.Add(ImageHelper.GetImageFromBytes(conf.Logo).Resize(60));
                if (!string.IsNullOrEmpty(conf.NombreCentro))
                {
                    CajaTitleBar.Text = conf.NombreCentro.Trim();
                    this.Text = conf.NombreCentro.Trim();
                }

            }

            //Chequear licencia
            var licencia = ManejadorLicencia.ObtenerDatosLicencia();

            if (licencia == null) return;

            //var conf = dc.Configuracion.FirstOrDefault();
            var estadoLicencia = ManejadorLicencia.ChequearParametrosDeLicencia(/*conf, */licencia);

            if (!string.IsNullOrEmpty(estadoLicencia))
            {
                var msg = Environment.NewLine + Environment.NewLine + Environment.NewLine + "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;" + estadoLicencia + Environment.NewLine;
                MostraNotificacion(msg, "Estado de la Licencia", TipoNotificacion.Alerta, 0);
            }
        }

        private void radButtonSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Principal_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (XtraMessageBox.Show(CajaComunWin.Herramientas.Globales.MsBoxLook(), "¿Confirma que desea Salir del Sistema?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) == DialogResult.Yes)
                DataHelper.EscribirBitacora(OperacionesDatos.Otros, "El usuario " + GlobalesComunes.UsuarioActual.NombreCompleto + " salió del Sistema.");
            else
                e.Cancel = true;
        }

        private void AgregarToolTips()
        {
            ((RadImageButtonElement)(CajaTitleBar.GetChildAt(0).GetChildAt(2).GetChildAt(1).GetChildAt(0))).ToolTipText = "Minimizar";
            ((RadButtonElement)(radButtonSalir.GetChildAt(0))).ToolTipText = "Cerrar la Aplicación";
        }

        #region MostrarMensaje

        public void MostraNotificacion(string mensaje, string titulo, TipoNotificacion tipo, int tiempo)
        {
            CajaDesktopAlert.Hide();

            CajaDesktopAlert.ContentText = "<html>" + mensaje + "</html>";
            CajaDesktopAlert.CaptionText = "<html>" + titulo + "</html>";

            switch (tipo)
            {
                case TipoNotificacion.Informacion:
                    CajaDesktopAlert.ContentImage = Resources.informacion;
                    break;
                case TipoNotificacion.Ok:
                    CajaDesktopAlert.ContentImage = Resources.ok;
                    break;
                case TipoNotificacion.Alerta:
                    CajaDesktopAlert.ContentImage = Resources.alerta;
                    break;
                case TipoNotificacion.Error:
                    CajaDesktopAlert.ContentImage = Resources.error;
                    //SystemSounds.Beep.Play();
                    //SystemSounds.Hand.Play();
                    Console.Beep();
                    break;
                default:
                    CajaDesktopAlert.ContentImage = null;
                    break;
            }

            CajaDesktopAlert.AutoClose = tiempo > 0;
            CajaDesktopAlert.AutoCloseDelay = tiempo;

            CajaDesktopAlert.Popup.LoadElementTree();
            var alertElement = CajaDesktopAlert.Popup.RootElement.Children[0] as RadDesktopAlertElement;
            //alertElement.ContentElement.MinSize = new Size(350, 50);
            alertElement.ContentElement.Measure(new SizeF(float.PositiveInfinity, float.PositiveInfinity));
            CajaDesktopAlert.FixedSize = new Size((int)alertElement.ContentElement.DesiredSize.Width + 50, (int)alertElement.ContentElement.DesiredSize.Height + 50);

            CajaDesktopAlert.Show();
        }

        #endregion

        private void CajaToolTipController_GetActiveObjectInfo(object sender, DevExpress.Utils.ToolTipControllerGetActiveObjectInfoEventArgs e)
        {
            if (e.SelectedControl is GridControl)
            {
                var view = ((GridControl)e.SelectedControl).FocusedView as GridView;
                var hi = view.CalcHitInfo(e.ControlMousePosition);
                //Verifico si existe error en la columna para mostrarlo en un ToolTips
                if (hi.InRowCell && view.FocusedRowHandle == hi.RowHandle)
                {
                    string error = view.GetColumnError(hi.Column);
                    if (error != string.Empty)
                    {
                        object o = hi.HitTest.ToString() + hi.RowHandle.ToString();
                        e.Info = new ToolTipControlInfo(o, error, ToolTipIconType.Error);
                    }
                }
                //Verifico Columnas ImagenComboBox
                if (hi.HitTest == GridHitTest.RowCell && hi.Column.ColumnEdit is RepositoryItemImageComboBox)
                {
                    var cellValue = view.GetRowCellValue(hi.RowHandle, hi.Column);
                    var item = ((RepositoryItemImageComboBox)hi.Column.ColumnEdit).Items.GetItem(cellValue);
                    e.Info = item == null ? null : new ToolTipControlInfo(hi.RowHandle.ToString() + hi.Column.FieldName, item.Description);
                }
            }
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            SplashScreenManager.HideImage();
        }


    }
}
