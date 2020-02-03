using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;

namespace CajaComun
{
    /// <summary>
    /// Clase para obtener los datos de la versión de Zeus
    /// </summary>
    public static class VersionHelper
    {
        /// <summary>
        /// Versión del sistema especificada en VersionInfo.cs.
        /// </summary>
        public static string Version { get; private set; }

        /// <summary>
        /// Fecha de versión del sistema especificada en VersionInfo.cs.
        /// </summary>
        public static DateTime VersionDate { get; set; }

        /// <summary>
        /// Fecha de compilación del sistema.
        /// </summary>
        public static DateTime BuildDate { get; private set; }

        /// <summary>
        /// Constructor de la clase de versión de Zeus.
        /// </summary>
        static VersionHelper()
        {
            var assembly = Assembly.GetCallingAssembly();
            if (assembly == null || assembly.Location == null)
                throw new ApplicationException("Imposible leer ubicación de la biblioteca principal!");

            var fileVersionInfo = FileVersionInfo.GetVersionInfo(assembly.Location);
            Version = fileVersionInfo.FileVersion;

            var productVersion = fileVersionInfo.ProductVersion;
            var lastPart = productVersion.Split('.').Last();
            VersionDate = DateTime.ParseExact(lastPart, "yyMMdd", new DateTimeFormatInfo());

            BuildDate = assembly.GetLinkerTime();
        }

        /// <summary>
        /// Permite obtener la fecha de compilación de una biblioteca de clases mediante el encabezado PE.
        /// http://stackoverflow.com/questions/1600962/displaying-the-build-date/15502932#15502932
        /// </summary>
        /// <param name="assembly">Ensamblado para obtener la fecha de compilación.</param>
        /// <param name="target">Información de zona horaria.</param>
        /// <returns></returns>
        private static DateTime GetLinkerTime(this Assembly assembly, TimeZoneInfo target = null)
        {
            var filePath = assembly.Location;
            const int cPeHeaderOffset = 60;
            const int cLinkerTimestampOffset = 8;

            var buffer = new byte[2048];

            using (var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read))
                stream.Read(buffer, 0, 2048);

            var offset = BitConverter.ToInt32(buffer, cPeHeaderOffset);
            var secondsSince1970 = BitConverter.ToInt32(buffer, offset + cLinkerTimestampOffset);
            var epoch = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);

            var linkTimeUtc = epoch.AddSeconds(secondsSince1970);

            var tz = target ?? TimeZoneInfo.Local;
            var localTime = TimeZoneInfo.ConvertTimeFromUtc(linkTimeUtc, tz);

            return localTime;
        }
    }
}
