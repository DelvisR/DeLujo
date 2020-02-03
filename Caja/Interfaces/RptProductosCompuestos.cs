using System;using System.Windows.Forms;
using Caja.Herramientas;
using CajaComun.Datos;
using DevExpress.Utils.Menu;

namespace Caja.Interfaces
    {
        public partial class RptProductosCompuestos : Form
        {
            private CajaDataContext dc = new CajaDataContext();
            public RptProductosCompuestos()
            {
                InitializeComponent();

                ProdCompuestosLayoutMRUEdit.PivotControl = CategoriosProductosPivotGridControl;
                ProdCompuestosLayoutMRUEdit.DContext = dc;
            }

            private void RptInventario_Load(object sender, EventArgs e)
            {
                productoConformadorBindingSource.DataSource = dc.ProductoConformador;
            }

            private void ImprimirExcelButton_Click(object sender, EventArgs e)
            {
                DevExpressHelper.ShowPreview(CategoriosProductosPivotGridControl, "Productos Compuestos", true);
            }

            private void RptProductosCompuestos_Shown(object sender, EventArgs e)
            {
                CategoriosProductosPivotGridControl.BestFit();
            }

            private void CategoriosProductosPivotGridControl_PopupMenuShowing(object sender, DevExpress.XtraPivotGrid.PopupMenuShowingEventArgs e)
            {
                e.Menu.Items.Add(new DXMenuItem("Ajustar Columnas al Contenido", BestFit_ItemClick) { BeginGroup = true, Image = Properties.Resources.fit });
            }

            private void BestFit_ItemClick(object sender, EventArgs e)
            {
                CategoriosProductosPivotGridControl.BestFit();
            }
        }
    }
