using System.Drawing;
using System.Windows.Forms;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Registrator;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Base.Handler;
using DevExpress.XtraGrid.Views.Base.ViewInfo;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Views.Grid.Handler;
using DevExpress.XtraGrid.Views.Grid.ViewInfo;

namespace Caja.Controles
{
    public class DLGridControl : GridControl
    {
        protected override BaseView CreateDefaultView()
        {
            return CreateView("DLGridView");
        }
        protected override void RegisterAvailableViewsCore(InfoCollection collection)
        {
            base.RegisterAvailableViewsCore(collection);
            collection.Add(new DLGridViewInfoRegistrator());
        }
    }

    public class DLGridView : GridView
    {
        public DLGridView() : this(null) { }
        public DLGridView(GridControl grid)
            : base(grid)
        {
            // put your initialization code here
        }
        protected override string ViewName { get { return "DLGridView"; } }
    }

    public class DLGridHandler : GridHandler
    {
        public DLGridHandler(GridView gridView) : base(gridView) { }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (e.KeyData == Keys.Delete && View.State == GridState.Normal)
                View.DeleteRow(View.FocusedRowHandle);
        }
    }

    public class DLGridViewInfo : GridViewInfo
    {
        public DLGridViewInfo(GridView gridView) : base(gridView) { }

        public override int CalcRowHeight(Graphics graphics, int rowHandle, int min, int level, bool useCache, GridColumnsInfo columns)
        {
            return base.CalcRowHeight(graphics, rowHandle, MinRowHeight, level, useCache, columns);
        }

        public override int MinRowHeight
        {
            get
            {
                return base.MinRowHeight - 2;
            }
        }
    }

    public class DLGridViewInfoRegistrator : GridInfoRegistrator
    {
        public override string ViewName { get { return "DLGridView"; } }
        public override BaseView CreateView(GridControl grid) { return new DLGridView(grid as GridControl); }
        public override BaseViewInfo CreateViewInfo(BaseView view) { return new DLGridViewInfo(view as DLGridView); }
        public override BaseViewHandler CreateHandler(BaseView view) { return new DLGridHandler(view as DLGridView); }
    }
}
