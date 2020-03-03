using System;
using DevExpress.Utils.Menu;
using DevExpress.XtraPivotGrid;
using DevExpress.XtraPivotGrid.Data;
using DevExpress.XtraPivotGrid.ViewInfo;

namespace CajaComunWin.Controles
{
    public class CajaPivotGridControl : PivotGridControl
    {
        public CajaPivotGridControl() : base() { }
        public CajaPivotGridControl(PivotGridViewInfoData viewInfoData) : base(viewInfoData) { }

        //protected override PivotGridViewInfoData CreateData()
        //{
        //    return new CajaPivotGridViewInfoData(this);
        //}

        public override void BeginInit()
        {
            base.BeginInit();

            if (DesignMode) return;

            PopupMenuShowing += OnPopupMenuShowing;
        }

        private void OnPopupMenuShowing(object sender, PopupMenuShowingEventArgs e)
        {
            e.Menu.Items.Add(new DXMenuItem("Ajustar Columnas al Contenido", BestFit_ItemClick)
            {
                BeginGroup = true,
                Image = Properties.Resources.fit
            });
        }

        private void BestFit_ItemClick(object sender, EventArgs e)
        {
            this.BestFit();
        }
    }

    //public class CajaPivotGridViewInfoData : PivotGridViewInfoData
    //{
    //    public CajaPivotGridViewInfoData() : base() { }
    //    public CajaPivotGridViewInfoData(IViewInfoControl control) : base(control) { }
    //    protected override PivotGridViewInfo CreateViewInfo()
    //    {
    //        return new CajaPivotGridViewInfo(this);
    //    }
    //}
    //public class CajaPivotGridViewInfo : PivotGridViewInfo
    //{
    //    public CajaPivotGridViewInfo(PivotGridViewInfoData data) : base(data) { }
    //    //public override bool IsPrefilterPanelVisible { get { return true; } }
    //}
}
