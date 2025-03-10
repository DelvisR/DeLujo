using CajaComun;
using CajaComun.Datos;
using CajaComunWin.Herramientas;
using DevExpress.XtraEditors;
using QRCoder;
using System;
using System.Linq;
using System.Windows.Forms;
using Globales = Caja.Herramientas.Globales;

namespace Caja.Interfaces
{
    public partial class GenerarQR : Form
    {
        private CajaDataContext dc = Globales.PantallaPrincipal.dc;
        private System.Drawing.Bitmap qrCodeImage;

        public GenerarQR()
        {
            InitializeComponent();

            cajaBindingSource.DataSource = dc.Caja.Where(s => s.EstadoRegistro == (byte)EstadoRegistro.Activo);

        }

        private void CajaLookUpEdit_EditValueChanged(object sender, EventArgs e)
        {
            ObtenerQR();
        }

        private void ObtenerQR()
        {
            var baseUrl = urlText.Text.Trim();

            if (!baseUrl.EndsWith("/")) baseUrl += "/";

            var textToEncode = baseUrl + "menu/" + CajaLookUpEdit.EditValue;

            QRCodeGenerator qrGenerator = new QRCodeGenerator();
            QRCodeData qrCodeData = qrGenerator.CreateQrCode(textToEncode, QRCodeGenerator.ECCLevel.Q);
            QRCode qrCode = new QRCode(qrCodeData);

            // Crear el código QR como un bitmap
            qrCodeImage = qrCode.GetGraphic(25);

            var logoConf = dc.Configuracion.FirstOrDefault()?.Logo;

            // Cargar el logotipo
            System.Drawing.Bitmap logo = logoConf == null
                ? Properties.Resources.DeLujo
                : ImagenHelper.ByteArrayToBitmap(logoConf);

            // Calcular las dimensiones y la posición del logotipo
            int logoX = (qrCodeImage.Width - logo.Width) / 2;
            int logoY = (qrCodeImage.Height - logo.Height) / 2;

            // Insertar el logotipo en el centro del código QR
            using (System.Drawing.Graphics g = System.Drawing.Graphics.FromImage(qrCodeImage))
            {
                g.DrawImage(logo, logoX, logoY, logo.Width, logo.Height);
            }

            QRPpictureBox.Image = qrCodeImage;
        }

        private void ExportButton_Click(object sender, EventArgs e)
        {
            var negocio = dc.Configuracion.FirstOrDefault()?.NombreCentro ?? "DeLujo";

            ExportxtraSaveFileDialog.FileName = $"{negocio}-QR-Caja-{CajaLookUpEdit.Text}.png";

            if (ExportxtraSaveFileDialog.ShowDialog(this) != DialogResult.OK) return;

            var caminoExporta = ExportxtraSaveFileDialog.FileName;

            try
            {
                using (new Wait(Globales.PantallaPrincipal, "Salvando QR", "Por favor espere...", true))
                {
                    // Guardar la imagen QR con el logotipo
                    qrCodeImage.Save(caminoExporta, System.Drawing.Imaging.ImageFormat.Png);

                }

                XtraMessageBox.Show(CajaComunWin.Herramientas.Globales.MsBoxLook(), "QR exportado correctamente.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (CajaException exception)
            {
                XtraMessageBox.Show(CajaComunWin.Herramientas.Globales.MsBoxLook(), exception.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void urlText_EditValueChanged(object sender, EventArgs e)
        {
            ObtenerQR();
        }
    }
}
