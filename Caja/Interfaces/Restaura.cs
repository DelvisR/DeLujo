using System;
using System.Drawing;
using System.Windows.Forms;
using Caja.Controles;
using Caja.Herramientas;
using CajaComun;
using CajaComun.Datos;
using CajaComunWin.Herramientas;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Grid;
using Telerik.WinControls;
using Globales = Caja.Herramientas.Globales;

namespace Caja.Interfaces
{
    public partial class Restaura : Form
    {
        public Restaura()
        {
            InitializeComponent();

            if (Globales.EstaViolada)
            {
                ControlBox = true;
                //frmRestaura.Refresh();
            }
            
            RestauraBindingSource.DataSource = SalvaRestaura.ObtenenerFicherosSalvaSGBD();
        }

        private void RestauraGridView_RowCellClick(object sender, RowCellClickEventArgs e)
        {
            if (e.Column.Name != "Restaurar" && e.Column.Name != "Eliminar") return;
            
            var view = sender as GridView;

            var fichero = view.GetFocusedRowCellValue("Salva").ToString();

            if (e.Column.Name == "Restaurar")
                EfectuarRestaura(fichero);

            if (e.Column.Name == "Eliminar")
            {
                if (XtraMessageBox.Show(CajaComunWin.Herramientas.Globales.MsBoxLook(),
                        "¿Confirma que desea Eliminar el fichero de Salva \n\"" + fichero + "\"?", "Confirmación",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
                {
                    using (new Wait(this, "Eliminando fichero de salva", "Por favor espere...", true))
                    {
                        System.IO.File.Delete(fichero);
                        RestauraBindingSource.DataSource = SalvaRestaura.ObtenenerFicherosSalvaSGBD();
                    }
                }
            }
        }

      private void EfectuarRestaura(string fichero)
      {
          if (XtraMessageBox.Show(CajaComunWin.Herramientas.Globales.MsBoxLook(),"¿Confirma que desea Restaurar con el fichero \n\"" + fichero + "\"?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
          {
              this.Hide();

              Application.DoEvents();

              bool ok;
              var textoResultado = string.Empty;

              using (new Wait(Globales.PantallaPrincipal, "Restaurando fichero", "Por favor espere...", true))
              {
                  ok = SalvaRestaura.Restaurar(fichero, ref textoResultado);
              }

              if (ok)
                  {
                      DataHelper.EscribirBitacora(OperacionesDatos.Otros, "Se realizó una Restaura de la Base de Datos del fichero: " + fichero);

                      if (Globales.PantallaPrincipal == null)
                          XtraMessageBox.Show(CajaComunWin.Herramientas.Globales.MsBoxLook(),"Fichero '" + fichero + "'\nRestaurado correctamente", "Información",
                                             MessageBoxButtons.OK, MessageBoxIcon.Information);
                      else
                      {
                          Globales.PantallaPrincipal.MostraNotificacion(
                              "<size=15>  Fichero '" + fichero + "' <br>   Restaurado correctamente",
                              "<size=12><color=Blue>Información", TipoNotificacion.Informacion, 5);

                          Globales.PantallaPrincipal.dc = new CajaDataContext();

                          Globales.Turno = null;
                          Globales.NoCaja = null;
                      }
                      Globales.EstaViolada = false;
                  }
                  else
                      XtraMessageBox.Show(CajaComunWin.Herramientas.Globales.MsBoxLook(),"Ocurrieron errores en el proceso de Restaura.\n" + textoResultado, "Error",
                                             MessageBoxButtons.OK, MessageBoxIcon.Error);

              this.Close();
          }
      }

       private void Restaura_FormClosing(object sender, FormClosingEventArgs e)
        {
           //Se chequea que me este cerrando la forma de Restaura y sigue la violación de los datos 
            if (Globales.EstaViolada)
                if (XtraMessageBox.Show(CajaComunWin.Herramientas.Globales.MsBoxLook(),this, "La base de datos está violada debe de realizar una restaura.\n\n¿Desea hacerla Sí/No?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.No)
                {
                    Globales.EstaViolada = false; // esto es para que me deje cerrarla con el Exit de la aplicación
                    Application.ExitThread();
                }
                else
                    e.Cancel = true;
        }

       private void ExaminarButton_Click(object sender, EventArgs e)
       {
           var openFileDialog = new OpenFileDialog ();

           if(openFileDialog.ShowDialog() == DialogResult.OK)
               EfectuarRestaura(openFileDialog.FileName);
       }
    }
}
