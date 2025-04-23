using System.Drawing;

namespace CajaMenu.Helpers
{

    using System.IO;

    public static class ImagenHelper
    {
        private const int OleHeaderSize = 78; // Tamaño del encabezado OLE (ajusta según sea necesario)

        public static Image GetImageFromBytes(byte[] bytes)
        {
            if (bytes == null || bytes.Length == 0)
            {
                return null;
            }

            try
            {
                int count;
                int start;

                if (IsOleContainer(bytes))
                {
                    count = bytes.Length - OleHeaderSize;
                    start = OleHeaderSize;
                }
                else
                {
                    count = bytes.Length;
                    start = 0;
                }

                // Usar MemoryStream con 'using' para garantizar la liberación de recursos
                using (var stream = new MemoryStream(bytes, start, count))
                {
                    return Image.FromStream(stream);
                }
            }
            catch
            {
                // Captura cualquier excepción y devuelve null si ocurre un error
                return null;
            }
        }

        private static bool IsOleContainer(byte[] bytes)
        {
            // Verifica si el byte array contiene un encabezado OLE
            if (bytes.Length < OleHeaderSize)
            {
                return false;
            }

            // Ejemplo básico: verifica si los primeros bytes coinciden con un encabezado OLE
            // Puedes ajustar esta lógica según tus necesidades específicas
            return bytes[0] == 0xD0 && bytes[1] == 0xCF && bytes[2] == 0x11 && bytes[3] == 0xE0;
        }
    }
}
