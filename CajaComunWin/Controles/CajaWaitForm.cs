using System;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.Utils.Drawing;
using DevExpress.Utils.Text;
using DevExpress.XtraWaitForm;

namespace CajaComunWin.Controles
{
    public partial class CajaWaitForm : WaitForm
    {
        public CajaWaitForm()
        {
            InitializeComponent();
        }

        public CajaWaitForm(Form parentForm, string caption, string description)
        {
            InitializeComponent();
            SetCaption(caption);
            SetDescription(description);
            base.Show(parentForm);
            this.Refresh();
        }

        void UpdateWidth()
        {
            var ginfo = new GraphicsInfo();
            ginfo.AddGraphics(null);
            var captionWidth = TextUtils.GetStringSize(ginfo.Graphics, progressPanel1.Caption,
                progressPanel1.AppearanceCaption.Font, StringFormat.GenericDefault, 0).Width;
            var descriptionWidth = TextUtils.GetStringSize(ginfo.Graphics, progressPanel1.Description,
                progressPanel1.AppearanceDescription.Font, StringFormat.GenericDefault, 0).Width;
            var width = Math.Max(captionWidth, descriptionWidth) + progressPanel1.ImageSize.Width + 45;
            Width = width;
        }

        #region Overrides

        public override void SetCaption(string caption)
        {
            base.SetCaption(caption);
            this.progressPanel1.Caption = caption;
            UpdateWidth();
        }
        public override void SetDescription(string description)
        {
            base.SetDescription(description);
            this.progressPanel1.Description = description;
            UpdateWidth();
        }
        public override void ProcessCommand(Enum cmd, object arg)
        {
            base.ProcessCommand(cmd, arg);
        }

        #endregion

        public enum WaitFormCommand
        {
        }
    }
}