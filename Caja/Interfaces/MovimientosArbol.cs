using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using Caja.Controles;
using Caja.Herramientas;
using CajaComun;
using CajaComun.Datos;
using DevExpress.Utils;
using DevExpress.Utils.Menu;
using DevExpress.XtraTreeList;
using System.Linq;
using System.Linq.Dynamic;
using CajaComunWin.Herramientas;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraPivotGrid;
using DevExpress.XtraTreeList.Columns;
using DevExpress.XtraTreeList.Menu;
using Telerik.WinControls;
using Globales = Caja.Herramientas.Globales;
using Movimiento = CajaComun.Datos.Movimiento;
using PopupMenuShowingEventArgs = DevExpress.XtraTreeList.PopupMenuShowingEventArgs;

namespace Caja.Interfaces
{
    public partial class MovimientosArbol : Form
    {
        private CajaDataContext dc = new CajaDataContext();

        public MovimientosArbol()
        {
            InitializeComponent();
        }

        private void MovimientosArbol_Load(object sender, EventArgs e)
        {
            EnumeradoEstadobindingSource.DataSource = new List<KeyValuePair<byte, string>>
                                                 {
                                                     new KeyValuePair<byte, string>(1, "Confirmado"),
                                                     new KeyValuePair<byte, string>(2, "Borrado"),
                                                     new KeyValuePair<byte, string>(3, "Inactivo"),
                                                     new KeyValuePair<byte, string>(4, "Sin Confirmar"),
                                                     new KeyValuePair<byte, string>(5, "Pendiente")
                                                 };
            var fecha = AppHelper.ObtenerFechaServerSql(dc);

            FDesderadDateTimePicker.Value = Globales.Turno != null ? Globales.Turno.FechaInicio : fecha;
            FHastaradDateTimePicker.Value = fecha; 

            //ActualizarDatos();
            movItemBindingSource.DataSource = new List<MovimientoDetalleReal>();
        }

        private void ActualizarDatos()
        {
            //Tomo los movimientos de turnos cerrados que cumplen el rango de fecha
            var movimientos = dc.MovimientoDetalleReal.Where(s => s.FechaMovimiento >= FDesderadDateTimePicker.Value && s.FechaMovimiento <= FHastaradDateTimePicker.Value).ToList();
            var usuarios = dc.Usuario.Select(s => new KeyValuePair<int, string>(s.UsuarioId, s.NombreUsuario)).ToList();
            Movimiento.ObtenerMovimientosArbol(FDesderadDateTimePicker.Value, FHastaradDateTimePicker.Value, usuarios, ref movimientos, true);
            movItemBindingSource.DataSource = movimientos.OrderBy(s=>s.NoMovimiento).ToList();

            MovimientoTreeList.ForceInitialize();MovimientoTreeList.ExpandAll();
            MovimientoTreeList.BestFitColumns();
            MovimientoTreeList.CollapseAll();
        }

        private void FiltrarButton_Click(object sender, EventArgs e)
        {
            using (new Wait(Globales.PantallaPrincipal, "Obteniendo Información", "Por favor espere...", true))
            {
                ActualizarDatos();
            }
        }

        private void ImprimirExcelButton_Click(object sender, EventArgs e)
        {
            DevExpressHelper.ShowPreview(MovimientoTreeList, "Movimientos", true);
        }

        private void MovimientoTreeList_GetCustomSummaryValue(object sender, GetCustomSummaryValueEventArgs e)
        {
            if (e.Column.FieldName == "Cantidad")
            {
                var treeList = sender as TreeList;

                var data = (List<MovimientoDetalleReal>)movItemBindingSource.DataSource;

                if (!data.Any()) return;

                var newFilterString = DevExpress.Data.Filtering.CriteriaToWhereClauseHelper.GetDynamicLinqWhere(treeList.ActiveFilterCriteria);
                e.CustomValue = data.AsQueryable().Where(String.IsNullOrEmpty(newFilterString) ? "true" : newFilterString).Sum("Cantidad");
            }
        }

        private void MovimientoTreeList_PopupMenuShowing(object sender, PopupMenuShowingEventArgs e)
        {
            e.Menu.Items.Add(new DXMenuItem("Expandir Todo", Expand_ItemClick) { BeginGroup = (e.Menu.MenuType == TreeListMenuType.Column), Image = Properties.Resources.expanded });
            e.Menu.Items.Add(new DXMenuItem("Contraer Todo", Collapse_ItemClick) {Image = Properties.Resources.collapsed });

            var hitInfo = MovimientoTreeList.CalcHitInfo(e.Point);

            if (e.Menu.MenuType == TreeListMenuType.Column) //Agrego opción para Fijar la columna a la Izquierda o Derecha
                {
                    var subMenu = new DXSubMenuItem("Fijar"){BeginGroup = true, Image = Properties.Resources.FixedColumn };
                    subMenu.Items.Add(new DXMenuItem("Ninguno", Fijar_ItemClick) { Tag = new KeyValuePair<FixedStyle, TreeListColumn>(FixedStyle.None, hitInfo.Column), Enabled = hitInfo.Column.Fixed != FixedStyle.None, Image = Properties.Resources.NoneFixedColumn });
                    subMenu.Items.Add(new DXMenuItem("A la Izquierda", Fijar_ItemClick) { Tag = new KeyValuePair<FixedStyle, TreeListColumn>(FixedStyle.Left, hitInfo.Column), Enabled = hitInfo.Column.Fixed != FixedStyle.Left, Image = Properties.Resources.LeftFixedColumn });
                    subMenu.Items.Add(new DXMenuItem("A la Derecha", Fijar_ItemClick) { Tag = new KeyValuePair<FixedStyle, TreeListColumn>(FixedStyle.Right, hitInfo.Column), Enabled = hitInfo.Column.Fixed != FixedStyle.Right, Image = Properties.Resources.RightFixedColumn });
                    e.Menu.Items.Add(subMenu);
                }

            if (e.Menu.MenuType == TreeListMenuType.Node)
            {
                e.Menu.Items.Add(new DXMenuItem("Imprimir Movimiento", ImprimirMovimiento_ItemClick) { Tag = hitInfo.Node.GetValue(colMovimientoId), BeginGroup = true, Image = Properties.Resources.print_24x24 });
           
                if (hitInfo.Node.GetValue(colCaja) != null) //Agrego opción para Imprimir un vale
                    e.Menu.Items.Add(new DXMenuItem("Imprimir Vale", Imprimir_ItemClick) { Tag = hitInfo.Node.GetValue(colMovimientoId), BeginGroup = false, Image = Properties.Resources.print_24x24 });
            }

        }

        private void Imprimir_ItemClick(object sender, EventArgs e)
        {
            var item = sender as DXMenuItem;
            var movimientoId = (int)item.Tag;
            var vale = dc.Movimiento.FirstOrDefault(s => s.MovimientoId == movimientoId);
            if (vale != null) PrintHelper.ImprimirVale(vale, vale.Propina, true);
        }

        private void ImprimirMovimiento_ItemClick(object sender, EventArgs e)
        {
            var item = sender as DXMenuItem;
            var movimientoId = (int)item.Tag;
            var mov = dc.Movimiento.FirstOrDefault(s => s.MovimientoId == movimientoId);
            if (mov != null) DevExpressHelper.ImprimirMovimiento(this, dc, mov);
        }

        private void Fijar_ItemClick(object sender, EventArgs e)
        {
            var item = sender as DXMenuItem;
            var info = (KeyValuePair<FixedStyle, TreeListColumn>)item.Tag;

            info.Value.Fixed = info.Key;
        }

        private void Collapse_ItemClick(object sender, EventArgs e)
        {
            MovimientoTreeList.CollapseAll();
        }

        private void Expand_ItemClick(object sender, EventArgs e)
        {
            MovimientoTreeList.ExpandAll();

        }

        private void Button_ToolTipTextNeeded(object sender, Telerik.WinControls.ToolTipTextNeededEventArgs e)
        {
            switch (((Telerik.WinControls.UI.RadButtonElement)sender).Text)
            {
                case "&Filtrar":
                    e.ToolTipText = "Muestra el Informe con el rango de fechas seleccionadas";
                    break;
                case "&Imprimir":
                    e.ToolTipText = "Muestra el Informe en Vista Previa listo para Imprimir";
                    break;
            }
            using (var graphics = this.CreateGraphics())
            {
                var rowSize = graphics.MeasureString(e.ToolTipText, this.Font).ToSize();
                //e.Offset = new Size(-e.ToolTipText.Length, 0);
                e.Offset = new Size(-rowSize.Width, 0);
            }
        }

        private void MovimientoTreeList_Click(object sender, EventArgs e)
        {
            var ee = e as MouseEventArgs;
            var tree = sender as DLTreeList;
            var hi = tree.CalcHitInfo(ee.Location);

            if (hi.HitInfoType == HitInfoType.Cell && hi.Column.ColumnEdit == repositoryItemHyperLinkEdit1)
            {
                var movId = hi.Node.GetValue(colMovimientoId);
                var caja = hi.Node.GetValue(colCaja);

                var movimiento = dc.Movimiento.FirstOrDefault(m => m.MovimientoId == (int)movId);

                if (movimiento == null) return;

                if (caja != null)
                    PrintHelper.ImprimirVale(movimiento, movimiento.Propina, true);
                else
                    DevExpressHelper.ImprimirMovimiento(this, dc, movimiento);
            }
        }
    }
}
