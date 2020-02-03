using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using Caja.Herramientas;
using CajaComun;
using CajaComun.Datos;
using DevExpress.Utils.Menu;
using DevExpress.XtraEditors;
using DevExpress.XtraTreeList;
using DevExpress.XtraTreeList.Menu;
using DevExpress.XtraTreeList.Nodes;
using Telerik.WinControls;
using MenuItem = CajaComun.Datos.MenuItem;

namespace Caja.Interfaces
{
    public partial class Menu : Form
    {
        private CajaDataContext dc = Globales.PantallaPrincipal.dc;

        public Menu()
        {
            InitializeComponent();

            menuItemBindingSource.DataSource = dc.MenuItem.OrderBy(s=>s.Orden);

            AperturaCierreBindingSource.DataSource = Enumerado.EnumToList("CajaComun.AperturaCierre", true);

            EstadoBindingSource.DataSource = new List<KeyValuePair<byte, string>>
                                                 {
                                                     new KeyValuePair<byte, string>(1, "Activo"),
                                                     new KeyValuePair<byte, string>(2, "Borrado"),
                                                     new KeyValuePair<byte, string>(3, "Inactivo"),
                                                     new KeyValuePair<byte, string>(6, "NoVisible")
                                                 };
        }

        private void SalvarDatos()
        {
            dc.SubmitChanges();

            Globales.PantallaPrincipal.CreaMenu();
        }

        private void MenuTreeList_AfterDragNode(object sender, DevExpress.XtraTreeList.NodeEventArgs e)
        {
            SalvarDatos();
        }

        private void MenuTreeList_CellValueChanged(object sender, DevExpress.XtraTreeList.CellValueChangedEventArgs e)
        {
            SalvarDatos();
        }

        private void MenuTreeList_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {

                // Check if a node's indicator cell is clicked. 
                var hitInfo = MenuTreeList.CalcHitInfo(e.Location);
                TreeListNode node = null;
                if (hitInfo.HitInfoType == HitInfoType.RowIndicator || hitInfo.HitInfoType == HitInfoType.Cell)
                {
                    node = hitInfo.Node;
                }
                if (node == null) return;
                // Create a menu with a 'Delete Node' item. 
                var menu = new TreeListMenu(sender as TreeList);
                var menuItemInsertPadre = new DXMenuItem("Nuevo Menú Raíz", newPadreNodeMenuItemClick) { Tag = node, Image = Properties.Resources.Add16x16 };
                var menuItemInsertHijo = new DXMenuItem("Nuevo Menú Hijo", newHijoNodeMenuItemClick) { Tag = node, Image = Properties.Resources.AddHijo16x16 };
                var menuItemDelete = new DXMenuItem("Eliminar Menú", deleteNodeMenuItemClick) { BeginGroup = true, Tag = node, Image = Properties.Resources.Delete16x16};
                menu.Items.Add(menuItemInsertPadre);
                menu.Items.Add(menuItemInsertHijo);
                menu.Items.Add(menuItemDelete);
                // Show the menu. 
                menu.Show(e.Location);
            }
        }

        // Add the node for which the command has been invoked. 
        private void newPadreNodeMenuItemClick(object sender, EventArgs e)
        {
            var item = sender as DXMenuItem;
            if (item == null) return;
            var node = item.Tag as TreeListNode;
            if (node == null) return;

            //var data = MenuTreeList.GetDataRecordByNode(node) as MenuItem;

            var newMenu = new MenuItem
            {
                NombreMenu = "Menu " + MenuTreeList.AllNodesCount + 1,
                Descripcion = "Menu " + MenuTreeList.AllNodesCount + 1,
                PadreId = null,
                AperturaCierre = (byte)AperturaCierre.Nada,
                EstadoRegistro = (byte)EstadoRegistro.Activo
            };

            menuItemBindingSource.Add(newMenu);
        }
        // Add the node for which the command has been invoked. 
        private void newHijoNodeMenuItemClick(object sender, EventArgs e)
        {
            var item = sender as DXMenuItem;
            if (item == null) return;
            var node = item.Tag as TreeListNode;
            if (node == null) return;

            var data = MenuTreeList.GetDataRecordByNode(node) as MenuItem;

            var newMenu = new MenuItem
                              {
                                  NombreMenu = "Copia de " + data.NombreMenu,
                                  Descripcion = "Copia de " + data.NombreMenu,
                                  PadreId = data.MenuItemId,
                                  AperturaCierre = (byte)AperturaCierre.Nada,
                                  EstadoRegistro = (byte)EstadoRegistro.Activo
                              };

            menuItemBindingSource.Add(newMenu);

            SalvarDatos();
        }

        // Deletes the node for which the command has been invoked. 
        private void deleteNodeMenuItemClick(object sender, EventArgs e)
        {
            var item = sender as DXMenuItem;
            if (item == null) return;
            var node = item.Tag as TreeListNode;
            if (node == null) return;

            if (XtraMessageBox.Show(CajaComunWin.Herramientas.Globales.MsBoxLook(),"¿Eliminar menú \"" + node.GetDisplayText(0) + "\" e hijos?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;

            node.TreeList.DeleteNode(node);
            SalvarDatos();
        }

        private void MenuTreeList_PopupMenuShowing(object sender, PopupMenuShowingEventArgs e)
        {
            TreeListHitInfo hitInfo = MenuTreeList.CalcHitInfo(e.Point);

            // removing the "Runtime columns customization" item of the column header menu 
            if (hitInfo.HitInfoType == HitInfoType.Column)
                e.Menu.Items.RemoveAt(2);
        }

        private void MenuTreeList_NodesReloaded(object sender, EventArgs e)
        {
            if (MenuTreeList.Nodes.Count > 0)
                MenuTreeList.SetFocusedNode(MenuTreeList.Nodes[0]);
        }
    }
}
