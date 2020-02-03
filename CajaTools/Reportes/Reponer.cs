using System;
using System.Collections.Generic;
using System.Drawing.Printing;
using System.Linq;
using System.Windows.Forms;
using CajaComun;
using CajaComun.Datos;
using DevExpress.LookAndFeel;
using DevExpress.Utils.Menu;
using DevExpress.XtraSplashScreen;

namespace CajaTools.Reportes
{
    public partial class Reponer : Form
    {
        public Reponer(CajaDataContext dc)
        {
            InitializeComponent();

            var newIpv = CajaTools.Reportes.IPVReponer.NewIpv.Where(s => s.Movimiento != "Ajustado")
                .GroupBy(s=>new{s.TurnoId, s.AreaId,s.Area,s.Categoria,s.ProductoId,s.Codigo, s.Nombre, s.UM, s.PrecioCosto}).Select(s => new DatosIPV
            {
                TurnoId = s.Key.TurnoId,
                AreaId = s.Key.AreaId,
                Area = s.Key.Area,
                Categoria = s.Key.Categoria,
                ProductoId = s.Key.ProductoId,
                Codigo = s.Key.Codigo,
                Nombre = s.Key.Nombre,
                UM = s.Key.UM,
                PrecioCosto = s.Key.PrecioCosto,
                Movimiento = "Inicio",
                Cantidad = s.Sum(q => q.Cantidad)*-1,
                Orden = 200
            }).ToList();

            newIpv.AddRange(CajaTools.Reportes.IPVReponer.NewIpv.Where(s => s.Movimiento == "Ajustado"));

            ReponerBindingSource.DataSource = newIpv;

            DLUtilReponerPivotGridControl.Refresh();
            DLUtilReponerPivotGridControl.BestFit();
            DLUtilReponerPivotGridControl.OptionsDataField.EnableFilteringByData = true;

            AprovisionLayoutMRUEdit.PivotControl = DLUtilReponerPivotGridControl;
            AprovisionLayoutMRUEdit.DContext = dc;

            //Left = Top = 20;
            //Width = Screen.PrimaryScreen.WorkingArea.Width - 40;
            //Height = Screen.PrimaryScreen.WorkingArea.Height - 40;
        }

        private void ImprimirExcelButton_Click(object sender, System.EventArgs e)
        {
            CajaPrintableComponentLink.Component = DLUtilReponerPivotGridControl;

            CajaPrintableComponentLink.CreateDocument();

            CajaPrintableComponentLink.ShowRibbonPreviewDialog(UserLookAndFeel.Default);
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            SplashScreenManager.CloseForm(false);
            Owner.Enabled = false;
        }
    }
}
