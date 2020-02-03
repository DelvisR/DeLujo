using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Caja.Herramientas;
using CajaComun;
using DevExpress.XtraWaitForm;

namespace Caja.Interfaces
{
    public partial class SalvaWaitForm : WaitForm
    {
        public SalvaWaitForm()
        {
            InitializeComponent();
        }

        #region Overrides

        public override void SetCaption(string caption)
        {
            base.SetCaption(caption);
            this.progressPanel1.Caption = caption;
        }
        public override void SetDescription(string description)
        {
            base.SetDescription(description);
            this.progressPanel1.Description = description;
        }
        public override void ProcessCommand(Enum cmd, object arg)
        {
            base.ProcessCommand(cmd, arg);
        }

        #endregion

        public enum WaitFormCommand
        {
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            timer1.Stop();
            SalvaRestaura.Salvar();
            Globales.PantallaPrincipal.MostraNotificacion("<size=15>  Salva realizada correctamente", "<size=12><color=Blue>Información", TipoNotificacion.Informacion, 5);
            this.Close();
        }

        private void SalvaWaitForm_Shown(object sender, EventArgs e)
        {
            timer1.Start();
        }
    }
}