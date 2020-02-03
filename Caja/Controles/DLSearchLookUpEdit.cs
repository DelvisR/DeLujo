using System.Windows.Forms;
using System.ComponentModel;
using DevExpress.XtraEditors.Registrator;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraEditors.Drawing;
using DevExpress.XtraEditors.ViewInfo;
using DevExpress.XtraGrid.Editors;
using DevExpress.XtraGrid.Views.Grid;

namespace Caja.Controles
{
    public class DLSearchLookUpEdit : SearchLookUpEdit
    {
        private RepositoryItemSearchLookUpEdit fProperties;
        private GridView fPropertiesView;
    
        static DLSearchLookUpEdit()
        {
            RepositoryItemDLSearchLookUpEdit.RegisterDLGridLookUpEdit();
        }

        public DLSearchLookUpEdit()
            : base()
        {
            Properties.LookUpPopupForm.FindTextBox.KeyPress += FindTextBox_KeyPress;
        }

        private void FindTextBox_KeyPress(object sender, System.Windows.Forms.KeyPressEventArgs e)
        {
            if (e.KeyChar == '\r')
            {
                //PopupSearchLookUpEditForm form = PopupForm;
                GridView gridView = Properties.View;
                if (gridView.RowCount == 1)
                    SendKeys.Send("{DOWN}{ENTER 2}");
                //{
                //    SendKeys.Send("{DOWN}");
                //    SendKeys.Send("{ENTER}");
                //    SendKeys.Send("{ENTER}");
                //    this.EditValue = gridView.GetRowCellValue(0, this.Properties.ValueMember);
                //    gridView.FocusedRowHandle = 0;
                //    this.ClosePopup();
                //    SendKeys.Send("{ENTER}");
                //}
            }
        }

        public override string EditorTypeName
        {
            get { return RepositoryItemDLSearchLookUpEdit.DLSearchLookUpEditName; }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public new RepositoryItemDLSearchLookUpEdit Properties
        {
            get { return base.Properties as RepositoryItemDLSearchLookUpEdit; }
        }

        private void InitializeComponent()
        {
            this.fProperties = new DevExpress.XtraEditors.Repository.RepositoryItemSearchLookUpEdit();
            this.fPropertiesView = new DevExpress.XtraGrid.Views.Grid.GridView();
            ((System.ComponentModel.ISupportInitialize)(this.fProperties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.fPropertiesView)).BeginInit();
            this.SuspendLayout();
            // 
            // fProperties
            // 
            this.fProperties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.fProperties.Name = "fProperties";
            this.fProperties.View = this.fPropertiesView;
            // 
            // fPropertiesView
            // 
            this.fPropertiesView.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.RowFocus;
            this.fPropertiesView.Name = "fPropertiesView";
            this.fPropertiesView.OptionsSelection.EnableAppearanceFocusedCell = false;
            this.fPropertiesView.OptionsView.ShowGroupPanel = false;
            ((System.ComponentModel.ISupportInitialize)(this.fProperties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.fPropertiesView)).EndInit();
            this.ResumeLayout(false);

        }
    }

    [UserRepositoryItem("RegisterDLGridLookUpEdit")]
    public class RepositoryItemDLSearchLookUpEdit : RepositoryItemSearchLookUpEdit
    {
        static RepositoryItemDLSearchLookUpEdit()
        {
            RegisterDLGridLookUpEdit();
        }
        public RepositoryItemDLSearchLookUpEdit()
            : base()
        {
        }

        public const string DLSearchLookUpEditName = "DLSearchLookUpEdit";
        public override string EditorTypeName
        {
            get { return DLSearchLookUpEditName; }
        }

        public SearchEditLookUpPopup LookUpPopupForm
        {
            get { return LookUpPopup; }
        }

        public static void RegisterDLGridLookUpEdit()
        {
            EditorRegistrationInfo.Default.Editors.Add(new EditorClassInfo(DLSearchLookUpEditName, typeof(DLSearchLookUpEdit), typeof(RepositoryItemDLSearchLookUpEdit), typeof(SearchLookUpEditBaseViewInfo), new ButtonEditPainter(), true));
        }
    }
}
