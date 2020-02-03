using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Caja.Herramientas;
using Caja.Properties;
using DevExpress.LookAndFeel;
using DevExpress.Skins;
using DevExpress.Utils;
using DevExpress.Utils.Drawing;
using DevExpress.XtraEditors;

namespace Caja.Controles
{
    public class WaitDialog : XtraForm
    {
        private Font boldFont;
        private string caption;
        private Font font;
        private PictureBox pic;
        private string title;

        public WaitDialog()
            : this("")
        {
            
        }

        public WaitDialog(string caption)
            : this(caption, "")
        {
        }

        public WaitDialog(string caption, string title)
            : this(caption, title, null, null)
        {
        }
        
        public WaitDialog(string caption, string title, Form parent)
            : this(caption, title, parent, null)
        {
        }

        public WaitDialog(string caption, string title, Font captionFont, Font titleFont)
            : this(caption, title, null, captionFont, titleFont, null)
        {
        }

        public WaitDialog(string caption, string title, Form parent, Font captionFont, Font titleFont)
            : this(caption, title, parent, captionFont, titleFont, null)
        {
        }

        public WaitDialog(string caption, string title, string themeName = null)
            : this(caption, title, null, null, null, themeName, null)
        {
        }

        public WaitDialog(string caption, string title, Font captionFont, Font titleFont, string themeName = null)
            : this(caption, title, null, captionFont, titleFont, themeName, null)
        {
        }

        public WaitDialog(string caption, string title, Form parent, Font captionFont, Font titleFont,
            string themeName = null)
            : this(caption, title, parent, captionFont, titleFont, themeName, null)
        {
        }

        public WaitDialog(string caption, string title, Form parent, Font captionFont = null, Font titleFont = null,
            string themeName = null, Image image = null)
        {
            this.caption = "";
            this.title = "";
            this.caption = caption;
            this.title = (title == "") ? "Loading Data. Please Wait." : title;
            this.pic = new PictureBox();
            base.FormBorderStyle = FormBorderStyle.None;
            base.ControlBox = false;

            //base.ClientSize = size;
            if (parent == null)
            {
                base.StartPosition = FormStartPosition.CenterScreen;
            }
            else
            {
                base.StartPosition = FormStartPosition.Manual;
                base.Left = parent.Left + ((parent.Width - base.Width)/2);
                base.Top = parent.Top + ((parent.Height - base.Height)/2);
            }
            base.ShowInTaskbar = false;
            base.TopMost = true;
            base.Paint += this.WaitDialogPaint;

            this.boldFont = captionFont;
            this.font = titleFont;

            DevExpress.UserSkins.BonusSkins.Register();
            this.LookAndFeel.UseDefaultLookAndFeel = false;
            this.LookAndFeel.SkinName = themeName ?? "Office 2007 Pink";

            this.pic.Size = new Size(0x20, 0x20);

            using (Bitmap bmp = new Bitmap(20, 20))
            {
                using (Graphics g = Graphics.FromImage(bmp))
                using (StringFormat sf = new StringFormat())
                {
                    sf.Alignment = sf.LineAlignment = StringAlignment.Center;
                    sf.Trimming = StringTrimming.EllipsisCharacter;
                    int titleWidth = (int) g.MeasureString(title, BoldFont, 800, sf).Width;
                    int captionWidth = (int) g.MeasureString(Caption, RegularFont, 800, sf).Width;
                    int titleHeight = (int) g.MeasureString(title, BoldFont, 800, sf).Height;
                    int captionHeight = (int) g.MeasureString(Caption, RegularFont, 800, sf).Height;

                    ClientSize = new Size(Math.Max(captionWidth, titleWidth) + 70,
                        Math.Max(captionHeight, titleHeight) + 70);
                }
            }

            this.pic.Location = new Point(8, (base.ClientSize.Height/2) - 0x10);
            this.pic.Image = image ?? Resources.Wait_Cuadros;
            pic.SizeMode = PictureBoxSizeMode.Zoom;
            base.Controls.Add(this.pic);
            base.Show();
            this.Refresh();
        }

        public string GetCaption()
        {
            return this.Caption;
        }

        protected override void OnClosing(CancelEventArgs e)
        {
            this.pic.Image = null;
            this.boldFont = null;
            this.font = null;
            base.OnClosing(e);
        }

        public void SetCaption(string newCaption)
        {
            this.Caption = newCaption;
        }

        private void WaitDialogPaint(object sender, PaintEventArgs e)
        {
            Rectangle clipRectangle = e.ClipRectangle;
            GraphicsCache cache = new GraphicsCache(e);
            using (StringFormat format = new StringFormat())
            {
                Brush solidBrush =
                    cache.GetSolidBrush(LookAndFeelHelper.GetSystemColor(base.LookAndFeel, SystemColors.WindowText));
                format.Alignment = format.LineAlignment = StringAlignment.Center;
                format.Trimming = StringTrimming.EllipsisCharacter;
                if (base.LookAndFeel.ActiveLookAndFeel.ActiveStyle == ActiveLookAndFeelStyle.Skin)
                {
                    ObjectPainter.DrawObject(cache, new SkinTextBorderPainter(base.LookAndFeel),
                        new BorderObjectInfoArgs(null, clipRectangle, null));
                }
                else
                {
                    ControlPaint.DrawBorder3D(e.Graphics, clipRectangle, Border3DStyle.RaisedInner);
                }
                clipRectangle.X += 30;
                clipRectangle.Width -= 30;
                clipRectangle.Height /= 3;
                clipRectangle.Y += clipRectangle.Height/2;
                e.Graphics.DrawString(this.title, this.BoldFont, solidBrush, clipRectangle, format);
                clipRectangle.Y += clipRectangle.Height;
                e.Graphics.DrawString(this.caption, this.RegularFont, solidBrush, clipRectangle, format);
                cache.Dispose();
            }
        }

        public override bool AllowFormSkin
        {
            get { return false; }
        }

        private Font BoldFont
        {
            get
            {
                return this.boldFont ??
                       (this.boldFont = new Font(AppearanceObject.DefaultFont.FontFamily, 12f, FontStyle.Bold));
            }
        }

        public string Caption
        {
            get { return this.caption; }
            set
            {
                this.caption = value;
                this.Refresh();
            }
        }

        private Font RegularFont
        {
            get
            {
                return this.font ??
                       (this.font = new Font(AppearanceObject.DefaultFont.FontFamily, 12f, FontStyle.Regular));
            }
        }
    }
}
