using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Caja.Herramientas;
using CajaComun;
using CajaComunWin.Herramientas;

namespace Caja.Controles
{
    public partial class frmShowErrorMessage : Form
    {
        public frmShowErrorMessage()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Here I am overriding Paint method of form object
        /// and set it's background color as gradient. Here I am
        /// using LinearGradientBrush class object to make gradient
        /// color which comes in System.Drawing.Drawing2D namespace.
        /// </summary>
        /// <param name="e"></param>
        protected override void OnPaint(PaintEventArgs e)
        {
            Rectangle rect = this.ClientRectangle;
            LinearGradientBrush brush = new LinearGradientBrush(rect, Color.SkyBlue, Color.AliceBlue, 60);
            e.Graphics.FillRectangle(brush, rect);
            base.OnPaint(e);
        }

        #region Overloaded Show message to display message box.

        /// <summary>
        /// Show method is overloaded which is used to display message
        /// and this is static method so that we don't need to create 
        /// object of this class to call this method.
        /// </summary>
        /// <param name="messageText"></param>
        internal static DialogResult Show(string messageText, string details)
        {
            var frmMessage = new frmShowErrorMessage
                                 {
                                     lblMessageText = {Text = messageText}, 
                                     DetallestextBox = {Text = details}
                                 };
            WinApi.SetDialogSizes(frmMessage, frmMessage.lblMessageText, messageText);
            return frmMessage.ShowDialog();
        }

        internal static DialogResult Show(string messageText, string messageTitle, string details)
        {
            var frmMessage = new frmShowErrorMessage
                                 {
                                     Text = messageTitle,
                                     lblMessageText = {Text = messageText},
                                     DetallestextBox = {Text = details}
                                 };
            WinApi.SetDialogSizes(frmMessage, frmMessage.lblMessageText, messageText);
            return frmMessage.ShowDialog();
        }

        #endregion

        private void frmShowMessage_Shown(object sender, EventArgs e)
        {
            Abortarbutton.Focus();
        }

        private void Detallesbutton_Click(object sender, EventArgs e)
        {
            pnlShowMessage.Anchor = lblMessageText.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            DetallestextBox.Location = new Point(DetallestextBox.Location.X, pnlShowMessage.Location.Y + pnlShowMessage.Size.Height + 3);
            DetallestextBox.Visible = !DetallestextBox.Visible;
            
            if (!DetallestextBox.Visible)
            {
                Size = new Size(Size.Width, Size.Height - DetallestextBox.Size.Height);
            }

            Detallesbutton.Text = !DetallestextBox.Visible ? "Ver &Detalles >>" : "<< Ocultar &Detalles";
        }
    }
}
