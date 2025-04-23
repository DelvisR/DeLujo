using QRCoder;

public class QRCodeHelper
{
    /// <summary>
    /// Genera un código QR a partir de un string dado y lo retorna como un arreglo de bytes.
    /// </summary>
    /// <param name="tarjetaCredito">Número de tarjeta de crédito.</param>
    /// <param name="telefonoConfirmacion">Teléfono de confirmación.</param>
    /// <returns>Un arreglo de bytes que representa el código QR en formato PNG.</returns>
    public static byte[] GenerateQRCodeAsBytes(string tarjetaCredito, string telefonoConfirmacion)
    {
        // Construir el texto a codificar en el QR
        string textToEncode = $"TRANSFERMOVIL_ETECSA,TRANSFERENCIA,{tarjetaCredito},{telefonoConfirmacion},";

        // Crear el generador de códigos QR
        QRCodeGenerator qrGenerator = new QRCodeGenerator();
        QRCodeData qrCodeData = qrGenerator.CreateQrCode(textToEncode, QRCodeGenerator.ECCLevel.Q);

        // Usar PngByteQRCode para generar el código QR directamente como un arreglo de bytes
        PngByteQRCode qrCode = new PngByteQRCode(qrCodeData);
        return qrCode.GetGraphic(20); // 20 es el tamaño de los módulos del QR
    }
}