using CajaComun.Datos;
using DevExpress.Compression;
using Microsoft.AspNet.SignalR;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.Linq;
using System.Data.Linq.Mapping;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Printing;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Linq.Dynamic;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Transactions;
using System.Web;
using System.Windows.Forms;
using ZipArchive = DevExpress.Compression.ZipArchive;

namespace CajaComun
{
    #region AppHelper

    public static class AppHelper
    {
        public static string CrearDirectorioTemporal()
        {
            var directorioTemporal = Path.Combine(Path.GetTempPath(), GlobalesComunes.UsuarioActual.NombreUsuario + "_" + Guid.NewGuid() + "/");

            if (!Directory.Exists(directorioTemporal))
            {
                Directory.CreateDirectory(directorioTemporal);
            }

            return directorioTemporal;
        }

        public static void EliminarDirectorioTemporal(string directorioTemporal)
        {
            if (Directory.Exists(directorioTemporal))
            {
                Directory.Delete(directorioTemporal, true);
            }
        }

        public static void VaciarDirectorio(string path)
        {
            var di = new DirectoryInfo(path);

            foreach (var file in di.GetFiles())
            {
                file.Delete();
            }
            foreach (var dir in di.GetDirectories())
            {
                dir.Delete(true);
            }
        }

        public static string DevolverCaminoDocumentosComunes()
        {
            return Environment.GetFolderPath(Environment.SpecialFolder.CommonDocuments);
        }

        public static string DevolverCaminoMisDocumentos()
        {
            return Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
        }

        public static string DevolverValorLicencia()
        {
            //string dirWin = DevolverCaminoDocumentosComunes();
            var dirWin = Environment.SystemDirectory;
            dirWin += @"\CSyP.dll";

            if (!File.Exists(dirWin)) return null;

            var sr = new StreamReader(dirWin);

            var valor = sr.ReadLine().Trim();
            sr.Close();
            return StringHelper.DeCompressString(valor);
        }

        public static bool IsWeb()
        {
            return !string.IsNullOrEmpty(HttpRuntime.AppDomainAppVirtualPath);
            //return !System.Diagnostics.Process.GetCurrentProcess().ProcessName.Contains("Caja");
        }

        public static string ObtenerSqlServer()
        {
            return IsWeb() ? (string)HttpContext.Current.Session["sqlServer"] : GlobalesComunes.SqlServer;
        }

        public static Usuario ObtenerUsuarioActual()
        {
            return IsWeb() ? (Usuario)HttpContext.Current.Session["UsuarioActual"] : GlobalesComunes.UsuarioActual;
        }

        public static Turno ObtenerTurnoActual()
        {
            return IsWeb() ? (Turno)HttpContext.Current.Session["TurnoActual"] : GlobalesComunes.TurnoActual;
        }

        public static Caja ObtenerCajaActual()
        {
            return IsWeb() ? (Caja)HttpContext.Current.Session["CajaActual"] : GlobalesComunes.CajaActual;
        }

        //public static bool ChequearLicencia()
        //{
        //    return !IsWeb() && GlobalesComunes.ChequearLicencia;
        //}

        //public static bool ChequearSeguridad()
        //{
        //    return !IsWeb() && GlobalesComunes.ChequearSeguridad;
        //}

        public static DateTime ObtenerFechaServerSql(DataContext dc = null)
        {
            if (dc != null)
                return dc.ExecuteQuery<DateTime>("SELECT getdate()").FirstOrDefault();

            using (var dbContext = new CajaDataContext())
            {
                return dbContext.ExecuteQuery<DateTime>("SELECT getdate()").FirstOrDefault();
            }
        }
    }

    #endregion

    #region CompressHelper

    public enum EncryptCompressType
    {
        Aes128 = 2,
        Aes192 = 3,
        Aes256 = 4,
        PkZip = 1,
        None = 0
    }
    /// <summary>
    /// Lima, Comprimir fichero sin encriptat
    /// </summary>

    public static class CompressHelper
    {
        const string zipPassword = "adGhXnWhmfxHSHpyFMmf7Wn5WlkQDr2+J8LoPwlUwkMy29H+WaqTBMrvNKxgs+vDhIdzd4MSFOafJwjXMekw8A==";

        public static void ArchiveDirectorysWithPassword(string destinationPathFile, string[] pathFoldes, EncryptCompressType encryptCompressType = EncryptCompressType.Aes128)
        {
            using (var archive = new ZipArchive())
            {
                archive.EncryptionType = (EncryptionType)(int)encryptCompressType;
                archive.Password = zipPassword;
                foreach (var folder in pathFoldes)
                {
                    archive.AddDirectory(folder, "/");
                }
                archive.Save(destinationPathFile);
            }
        }
        public static void ArchiveDirectorysSinEncripta(string destinationPathFile, string[] pathFoldes /*, EncryptCompressType encryptCompressType = EncryptCompressType.Aes128*/)
        {
            using (var archive = new ZipArchive())
            {
                //archive.EncryptionType = (EncryptionType)(int)encryptCompressType;
                //archive.Password = zipPassword;
                foreach (var folder in pathFoldes)
                {
                    archive.AddDirectory(folder, "/");
                }
                archive.Save(destinationPathFile);
            }
        }

        public static void ExtractZipFileWithPassword(string path, string destinationPathFile, EncryptCompressType encryptCompressType = EncryptCompressType.Aes128)
        {
            try
            {
                using (var archive = ZipArchive.Read(path, Encoding.Default, false))
                {
                    archive.EncryptionType = (EncryptionType)(int)encryptCompressType;
                    archive.Password = zipPassword;
                    archive.Extract(destinationPathFile);

                }
            }
            catch (BadArchiveException)
            {
                throw new CajaException("El archivo seleccionado no es un fichero zip válido.");
            }
            catch (WrongPasswordException)
            {
                throw new CajaException("El archivo no es un fichero de importación válido.");
            }
            catch (FieldAccessException)
            {
                throw new CajaException("No tiene permisos suficientes para descomprimir el archivo.");
            }
            catch (FileNotFoundException)
            {
                throw new CajaException("El archivo que intenta extraer no se encuentra en la ruta especificada.");
            }
            catch (Exception ex)
            {
                throw new CajaException("Error tratando de descomprimir el archivo.", ex);
            }
        }

    }

    #endregion

    #region ImagenHelper

    public static class ImagenHelper
    {

        private const int OleHeaderSize = 78;

        public static Image LoadImage(Type type, string name)
        {
            Stream stream = Assembly.GetAssembly(type).GetManifestResourceStream(name)
                ?? throw new NullReferenceException("Cannot find " + name);

            return new Bitmap(stream);
        }

        public static Bitmap ByteArrayToBitmap(byte[] byteArray)
        {
            using (var ms = new MemoryStream(byteArray))
            {
                // Crea un Bitmap desde el MemoryStream
                var bitmap = new Bitmap(ms);
                return bitmap;
            }
        }

        public static Image GetImageFromBytes(byte[] bytes)
        {
            if (bytes == null || bytes.Length == 0)
            {
                return null;
            }

            Image result;
            MemoryStream stream = null;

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

                stream = new MemoryStream(bytes, start, count);
                result = Image.FromStream(stream);
            }
            catch
            {
                result = null;
            }
            finally
            {
                stream?.Close();
            }
            return result;
        }

        private static bool IsOleContainer(byte[] imageData)
        {
            return (imageData != null
                    && imageData[0] == 0x15
                    && imageData[1] == 0x1C);
        }

        public static byte[] ImgToByte(Image imagen)
        {
            var ms = new MemoryStream();
            imagen.Save(ms, System.Drawing.Imaging.ImageFormat.Gif);
            return ms.ToArray();
        }

        public static byte[] GetBytesFromFile(string fullFilePath)
        {
            if (!File.Exists(fullFilePath))
            {
                return null;
            }

            var fileStream = File.OpenRead(fullFilePath);
            try
            {
                var bytes = new byte[fileStream.Length];
                fileStream.Read(bytes, 0, Convert.ToInt32(fileStream.Length));
                fileStream.Close();
                return bytes;
            }
            catch
            {
                return null;
            }
            finally
            {
                fileStream.Close();
            }
        }

        public static Image Resize(this Image img, int minsize)
        {
            var size = img.Size;
            if (size.Width >= size.Height)
            {
                // Could be: if (size.Height < minsize) size.Height = minsize;
                size.Height = minsize;
                size.Width = (size.Height * img.Width + img.Height - 1) / img.Height;
            }
            else
            {
                size.Width = minsize;
                size.Height = (size.Width * img.Height + img.Width - 1) / img.Width;
            }
            return new Bitmap(img, size);
        }

        /// <summary>
        /// Method to resize and convert the image.
        /// </summary>
        /// <param name="image">Bitmap image.</param>
        /// <param name="maxWidth">resize width.</param>
        /// <param name="maxHeight">resize height.</param>
        public static Bitmap Resize(this Image image, int maxWidth, int maxHeight)
        {
            // Get the image's original width and height
            var originalWidth = image.Width;
            var originalHeight = image.Height;

            // To preserve the aspect ratio
            var ratioX = (float)maxWidth / (float)originalWidth;
            var ratioY = (float)maxHeight / (float)originalHeight;
            var ratio = Math.Min(ratioX, ratioY);

            // New width and height based on aspect ratio
            var newWidth = (int)(originalWidth * ratio);
            var newHeight = (int)(originalHeight * ratio);

            // Convert other formats (including CMYK) to RGB.
            var newImage = new Bitmap(newWidth, newHeight, PixelFormat.Format24bppRgb);

            // Draws the image in the specified size with quality mode set to HighQuality
            using (var graphics = Graphics.FromImage(newImage))
            {
                graphics.CompositingQuality = CompositingQuality.HighQuality;
                graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                graphics.SmoothingMode = SmoothingMode.HighQuality;
                graphics.DrawImage(image, 0, 0, newWidth, newHeight);
            }

            return newImage;
        }

        /// <summary>
        /// Method to resize, convert and save the image.
        /// </summary>
        /// <param name="image">Bitmap image.</param>
        /// <param name="maxWidth">resize width.</param>
        /// <param name="maxHeight">resize height.</param>
        /// <param name="quality">quality setting value.</param>
        /// <param name="filePath">file path.</param>      
        public static void Save(Bitmap image, int maxWidth, int maxHeight, int quality, string filePath)
        {
            // Get the image's original width and height
            var originalWidth = image.Width;
            var originalHeight = image.Height;

            // To preserve the aspect ratio
            var ratioX = (float)maxWidth / (float)originalWidth;
            var ratioY = (float)maxHeight / (float)originalHeight;
            var ratio = Math.Min(ratioX, ratioY);

            // New width and height based on aspect ratio
            var newWidth = (int)(originalWidth * ratio);
            var newHeight = (int)(originalHeight * ratio);

            // Convert other formats (including CMYK) to RGB.
            var newImage = new Bitmap(newWidth, newHeight, PixelFormat.Format24bppRgb);

            // Draws the image in the specified size with quality mode set to HighQuality
            using (var graphics = Graphics.FromImage(newImage))
            {
                graphics.CompositingQuality = CompositingQuality.HighQuality;
                graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                graphics.SmoothingMode = SmoothingMode.HighQuality;
                graphics.DrawImage(image, 0, 0, newWidth, newHeight);
            }

            // Get an ImageCodecInfo object that represents the JPEG codec.
            var imageCodecInfo = GetEncoderInfo(ImageFormat.Jpeg);

            // Create an Encoder object for the Quality parameter.
            var encoder = System.Drawing.Imaging.Encoder.Quality;

            // Create an EncoderParameters object. 
            var encoderParameters = new EncoderParameters(1);

            // Save the image as a JPEG file with quality level.
            var encoderParameter = new EncoderParameter(encoder, quality);
            encoderParameters.Param[0] = encoderParameter;
            newImage.Save(filePath, imageCodecInfo, encoderParameters);
        }

        /// <summary>
        /// Method to get encoder infor for given image format.
        /// </summary>
        /// <param name="format">Image format</param>
        /// <returns>image codec info.</returns>
        private static ImageCodecInfo GetEncoderInfo(ImageFormat format)
        {
            return ImageCodecInfo.GetImageDecoders().SingleOrDefault(c => c.FormatID == format.Guid);
        }
    }

    #endregion

    #region DataHelper

    public static class DataHelper
    {
        /// <summary>
        /// Obtiene un listado de Cambios Realizados según un conjunto de cambios de un DataContext
        /// </summary>
        /// <param name="dc"></param>
        /// <param name="conjuntoCambios"></param>
        /// <param name="camposBitacora"></param>
        /// <returns></returns>
        public static void CrearBitacoraConCambios(CajaDataContext dc, List<DataContextChangeSet> conjuntoCambios, params string[] camposBitacora)
        {
            var tempBitacora = new List<Bitacora>();

            foreach (var cambio in conjuntoCambios)
            {
                var entity = cambio.Entity;

                var entityType = entity.GetType();

                var msg = "Se " + (cambio.Tipo == ChangeAction.Insert ? "insertó" : cambio.Tipo == ChangeAction.Update ? "modificó" : "eliminó") +
                          " un registro en la tabla " + entity.GetRealTableName();

                if (cambio.Tipo != ChangeAction.Insert)
                {
                    //Inserto la llave primaria
                    var keyFieldName = entityType.GetPrimaryKeyName();
                    if (keyFieldName != string.Empty)
                    {
                        var keyFieldValue = entity.GetFieldValue(keyFieldName);
                        if (keyFieldValue != null)
                            msg += ". " + keyFieldName + " = " + keyFieldValue;
                    }
                }

                if (cambio.Tipo == ChangeAction.Update)
                {
                    //Se registran todos los cambios que existieron en los campos
                    foreach (var modifiedData in cambio.ModifyProperties)
                    {
                        var originalValue = modifiedData.OriginalValue != null ? modifiedData.OriginalValue.ToString() : "Vacío";
                        var currentValue = modifiedData.CurrentValue != null ? modifiedData.CurrentValue.ToString() : "Vacío";

                        if (originalValue != currentValue)
                        {
                            msg += ". Campo '" + modifiedData.Member.Name + "': " + originalValue + " -> " + currentValue;
                        }
                    }
                }
                else if (camposBitacora != null)
                    //Escribo valores de los campos adicionales suministrados
                    foreach (var campo in camposBitacora)
                    {
                        var fieldValue = entity.GetFieldValue(campo);
                        if (fieldValue != null)
                            msg += ", " + campo + ": " + fieldValue;
                    }

                var bitacora = new Bitacora
                {
                    Accion = Enum.GetName(typeof(OperacionesDatos), (cambio.Tipo == ChangeAction.Insert ? OperacionesDatos.Adicionar : cambio.Tipo == ChangeAction.Update ? OperacionesDatos.Modificar : OperacionesDatos.Eliminar)),
                    Descripcion = msg
                };

                tempBitacora.Add(bitacora);
            }

            ActualizarCamposControl(tempBitacora);

            dc.Bitacora.InsertAllOnSubmit(tempBitacora);
        }

        public static void ActualizarCamposControl(IEnumerable<object> entities, bool insertando = true)
        {
            var idUsuario = AppHelper.ObtenerUsuarioActual().UsuarioId;

            var fecha = AppHelper.ObtenerFechaServerSql();

            foreach (var entity in entities)
                ActualizarCamposControl(entity, idUsuario, fecha, insertando);
        }

        /// <summary>
        /// Asigna los valores de los 5 campos de control. Note que para el correcto
        /// funcionamiento cada campo tiene que tener el nombre igual a la constante
        /// correspondiente en esta clase.
        /// </summary>
        /// <param name="entity">El objeto a asignarle los valores</param>
        /// <param name="fecha"></param>
        /// <param name="insertando">Si es true asigna los campos relacionados con la insercion</param>
        /// <param name="idUsuario"></param>
        public static void ActualizarCamposControl(dynamic entity, int idUsuario, DateTime fecha, bool insertando = false)
        {
            // estado informacion
            if (entity.GetType().GetProperty("EstadoRegistro") != null && Convert.ToInt32(entity.EstadoRegistro) == 0)
                entity.EstadoRegistro = (int)EstadoRegistro.Activo;

            // inserción
            if (insertando)
            {
                if (entity.GetType().GetProperty("FechaCreado") != null)
                    entity.FechaCreado = fecha;

                if (entity.GetType().GetProperty("CreadoPorUsuarioId") != null && Convert.ToInt32(entity.CreadoPorUsuarioId) == null)
                    entity.CreadoPorUsuarioId = idUsuario;
            }

            // actualización
            if (entity.GetType().GetProperty("FechaModificado") != null)
                entity.FechaModificado = fecha;

            if (entity.GetType().GetProperty("ModificadoPorUsuarioId") != null)
                entity.ModificadoPorUsuarioId = idUsuario;
        }

        /// <summary>
        /// Obtiene dado una lista de Tipos las tablas que dependen de ellos en forma de Cascada
        /// Se llama al método de forma recursiva
        /// </summary>
        /// <param name="types"></param>
        /// <returns></returns>
        public static List<Type> ObtenerTablasDependientes(List<Type> types)
        {
            var resultEntities = new List<Type>();

            foreach (var type in types)
            {
                resultEntities.AddRange(type.GetProperties().Where(p => p.PropertyType.Name.StartsWith("EntitySet") &&
                                                                    p.PropertyType.GetGenericArguments()[0].SeBorraEnCascadaCon(type))
                                                                    .Select(p => p.PropertyType.GetGenericArguments()[0]));
            }

            if (resultEntities.Any())
                resultEntities.AddRange(ObtenerTablasDependientes(resultEntities));

            return resultEntities;
        }

        public static List<Type> ObtenerTablasDependientes(Type type)
        {
            var resultEntities = new List<Type>();

            resultEntities.AddRange(type.GetProperties().Where(p => p.PropertyType.Name.StartsWith("EntitySet") &&
                                                                p.PropertyType.GetGenericArguments()[0].SeBorraEnCascadaCon(type))
                                                                .Select(p => p.PropertyType.GetGenericArguments()[0]));
            if (resultEntities.Any())
                resultEntities.AddRange(ObtenerTablasDependientes(resultEntities));

            return resultEntities;
        }

        /// <summary>
        /// Obtiene nombre de los Campos EntitySet de una Clase del DataContext
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public static string[] ObtenerEntitySetDependientes(this Type type)
        {
            return type.GetProperties().Where(p => p.PropertyType.Name.StartsWith("EntitySet")).Select(p => p.Name).ToArray();
        }

        /// <summary>
        /// Devuelve si un objeto Entity está usado por otra entidad de la que ella depende
        /// </summary>
        /// <param name="entidad"></param>
        /// <returns></returns>
        public static bool TieneDatosLasTablasRelacionadas(this object entidad)
        {
            return entidad.GetType().ObtenerEntitySetDependientes()
                    .Select(entityStr => entidad.GetFieldValue(entityStr) as IEnumerable)
                    .Any(entity => entity != null && entity.AsQueryable().Any());
        }

        ///// <summary>
        ///// Obtiene un listado de Cambios Realizados según un conjunto de cambios de un DataContext
        ///// </summary>
        ///// <param name="conjuntoCambios"></param>
        ///// <param name="camposBitacora"></param>
        ///// <returns></returns>
        //public static List<KeyValuePair<ChangeAction, string>> ObtenerBitacora(List<DataContextChangeSet> conjuntoCambios, params string[] camposBitacora)
        //{
        //    var registroBitacora = new List<KeyValuePair<ChangeAction, string>>();

        //    foreach (var cambio in conjuntoCambios)
        //    {
        //        var entity = cambio.Entity;

        //        var entityType = entity.GetType();

        //        var msg = "Se " + (cambio.Tipo == ChangeAction.Insert ? "insertó" : cambio.Tipo == ChangeAction.Update ? "modificó" : "eliminó") +
        //                  " un registro en la tabla " + entity.GetRealTableName();

        //        var keyFieldName = entityType.GetPrimaryKeyName();
        //        if (keyFieldName != String.Empty)
        //        {
        //            var keyFieldValue = entity.GetFieldValue(keyFieldName);
        //            if (keyFieldValue != null)
        //                msg += ". " + keyFieldName + " = " + keyFieldValue;
        //        }

        //        if (cambio.Tipo == ChangeAction.Update)
        //        {
        //            //Se registran todos los cambios que existieron en los campos
        //            foreach (var modifiedData in cambio.ModifyProperties)
        //            {
        //                var originalValue = modifiedData.OriginalValue != null ? modifiedData.OriginalValue.ToString() : "Vacío";
        //                var currentValue = modifiedData.CurrentValue != null ? modifiedData.CurrentValue.ToString() : "Vacío";

        //                if (originalValue != currentValue)
        //                {
        //                    msg += ". Campo '" + modifiedData.Member.Name + "': " + originalValue + " -> " + currentValue;
        //                }
        //            }
        //        }
        //        else if (camposBitacora != null)
        //            //Escribo valores de los campos adicionales suministrados
        //            foreach (var campo in camposBitacora)
        //            {
        //                var fieldValue = entity.GetFieldValue(campo);
        //                if (fieldValue != null)
        //                    msg += ", " + campo + ": " + fieldValue;
        //            }

        //        registroBitacora.Add(new KeyValuePair<ChangeAction, string>(cambio.Tipo, msg));
        //    }

        //    return registroBitacora;
        //}

        /// <summary>
        /// Método para escribir en bitácora la operación realizada
        /// </summary>
        /// <param name="operacion">La operación que se realizó</param>
        /// <param name="descripcion">Descripcion de la operacion realizada, puede escribir hasta 500 caracteres</param>
        /// <param name="cdc"></param>
        public static void EscribirBitacora(OperacionesDatos operacion, string descripcion, CajaDataContext cdc = null)
        {
            var dc = cdc ?? new CajaDataContext();

            try
            {
                SeguridadTabla.BloquearTabla("Bitacora");

                //dc.Connection.Open();
                //dc.Transaction = dc.Connection.BeginTransaction(System.Data.IsolationLevel.Serializable);

                var bitacora = new Bitacora
                {
                    Accion = Enum.GetName(typeof(OperacionesDatos), operacion),
                    Descripcion = descripcion,
                    FechaCreado = AppHelper.ObtenerFechaServerSql(dc),
                    CreadoPorUsuarioId = AppHelper.ObtenerUsuarioActual().UsuarioId
                };

                dc.Bitacora.InsertOnSubmit(bitacora);
                dc.SubmitChanges(TipoSubmit.Directo);
                //dc.Transaction.Commit();
            }
            //catch (Exception ex)
            //{
            //    dc.Transaction.Rollback();
            //    throw new Exception(ex.Message, ex);
            //}
            finally
            {
                //if (dc.Connection.State != ConnectionState.Closed)
                //    dc.Connection.Close();

                if (cdc == null) //si no pasaron ningun DataContext
                    ((IDisposable)dc).Dispose();


                SeguridadTabla.DesbloquearTabla("Bitacora");
            }

        }

        public static void EscribirBitacora(List<KeyValuePair<ChangeAction, string>> list)
        {
            using (var dc = new CajaDataContext())
            {
                try
                {
                    SeguridadTabla.BloquearTabla("Bitacora");

                    dc.Connection.Open();
                    dc.Transaction = dc.Connection.BeginTransaction(System.Data.IsolationLevel.Serializable);

                    dc.Bitacora.InsertAllOnSubmit(list.Select(s => new Bitacora
                    {
                        Accion = Enum.GetName(typeof(ChangeAction), s.Key),
                        Descripcion = s.Value
                    }));

                    dc.SubmitChanges(TipoSubmit.SinBitacora);
                    dc.Transaction.Commit();
                }
                catch (Exception ex)
                {
                    dc.Transaction.Rollback();
                    throw new Exception(ex.Message, ex);
                }
                finally
                {
                    if (dc.Connection.State != ConnectionState.Closed)
                        dc.Connection.Close();

                    SeguridadTabla.DesbloquearTabla("Bitacora");
                }
            }
        }

        public static string ObtenerCadenaConexion()
        {
            var connection = "Data Source=.\\sqlexpress;Initial Catalog=DeLujo;User ID=delujo;Password=delujo;Persist Security Info=True";

            var confConnection = System.Configuration.ConfigurationManager.ConnectionStrings["DeLujoConnectionString"];

            if (confConnection != null)
                connection = (new SqlConnectionStringBuilder(confConnection.ConnectionString) { UserID = "delujo", Password = "delujo" }).ConnectionString;

            return connection;
        }

        public static string ObtenerCatalogo()
        {
            var bd = "delujo";

            var confConnection = System.Configuration.ConfigurationManager.ConnectionStrings["DeLujoConnectionString"];

            if (confConnection != null)
                bd = (new SqlConnectionStringBuilder(confConnection.ConnectionString) { UserID = "delujo", Password = "delujo" }).InitialCatalog;

            return bd;
        }

        /// <summary>
        /// Obtiene el nombre "lógico" del fichero de la BD
        /// </summary>
        /// <param name="dc"></param>
        /// <returns></returns>
        public static string ObtenerCatalogoDelDataContext(CajaDataContext dc)
        {
            var res = dc.ExecuteQuery<string>("select name from sys.database_files where type = 0").ToList();

            return res.Any() ? res.First() : string.Empty;
        }

        /// <summary>
        /// Obtiene el nombre "lógico" del fichero log de la BD
        /// </summary>
        /// <param name="dc"></param>
        /// <returns></returns>
        public static string ObtenerLogDelDataContext(CajaDataContext dc)
        {
            var res = dc.ExecuteQuery<string>("select name from sys.database_files where type = 1").ToList();

            return res.Any() ? res.First() : string.Empty;
        }

        public static string GetCadenaConexionMaster()
        {
            var connection = "Data Source=.\\sqlexpress;Initial Catalog=master;User ID=delujo;Password=delujo;Persist Security Info=True";

            var confConnection = System.Configuration.ConfigurationManager.ConnectionStrings["DeLujoConnectionString"];

            if (confConnection != null)
                connection = (new SqlConnectionStringBuilder(confConnection.ConnectionString) { InitialCatalog = "master", UserID = "delujo", Password = "delujo" }).ConnectionString;

            return connection;
            //return "Data Source=" + (AppHelper.ObtenerSqlServer() ?? @".\sqlexpress") + ";Initial Catalog=master;User ID=caja;Password=caja;";
            //return "Data Source=" + (AppHelper.ObtenerSqlServer() ?? @".\sqlexpress") + ";Initial Catalog=master;Persist Security Info=True;User ID=caja;Password=caja;";
        }

        public static void LimpiarTodoSistema(bool incluirProductos, bool incluirInventarios)
        {
            using (var dc = new CajaDataContext())
            {
                dc.ExecuteCommand("DELETE FROM Turno");

                if (incluirProductos)
                {
                    dc.ExecuteCommand("DELETE FROM Producto");
                }
                else
                {
                    if (incluirInventarios)
                    {
                        dc.ExecuteCommand("DELETE FROM Inventario");
                    }

                    dc.ExecuteCommand("DELETE FROM Provision");
                    dc.ExecuteCommand("DELETE FROM PedidoDeMateriasPrimas");
                }

                dc.ExecuteCommand("DELETE FROM Bitacora");
                dc.ExecuteCommand("DELETE FROM Excepcion");

                dc.ExecuteCommand("UPDATE Configuracion set ConsecutivoMovimientoPendiente = 0");

                //Reseteo los Identity a todas las tablas vacías
                dc.ExecuteCommand("EXEC sp_MSForEachTable 'IF OBJECTPROPERTY(object_id(''?''), ''TableHasIdentity'') = 1 AND (SELECT COUNT(*) FROM ?) = 0 DBCC CHECKIDENT(''?'', RESEED, 0)'");
            }
        }

        private static bool EventTypeFilter(System.Reflection.PropertyInfo p)
        {
            if (Attribute.GetCustomAttribute(p, typeof(AssociationAttribute)) is AssociationAttribute attribute)
            {
                return !attribute.IsForeignKey;
            }

            return true;
        }

        private static object GetPropertyValue(object o)
        {
            if (o == null)
                return DBNull.Value;
            return o;
        }

        public static void BulkInsertAll<T>(this System.Data.Linq.DataContext dataContext, IEnumerable<T> entities)
        {
            var tableName = "";
            try
            {
                entities = entities.ToArray();

                var cs = dataContext.Connection.ConnectionString;
                var conn = new SqlConnection(cs);

                conn.Open();

                var t = typeof(T);

                var tableAttribute = (TableAttribute)t.GetCustomAttributes(typeof(TableAttribute), false).Single();

                tableName = tableAttribute.Name.Replace("dbo.", "");

                var bulkCopy = new SqlBulkCopy(conn)
                {
                    DestinationTableName = tableAttribute.Name
                };

                var properties = t.GetProperties().Where(EventTypeFilter).ToArray();
                var table = new System.Data.DataTable();

                foreach (var property in properties)
                {
                    var propertyType = property.PropertyType;

                    if (propertyType.IsGenericType && propertyType.GetGenericTypeDefinition() == typeof(Nullable<>))
                    {
                        propertyType = Nullable.GetUnderlyingType(propertyType);
                    }

                    table.Columns.Add(new System.Data.DataColumn(property.Name, propertyType));
                }

                foreach (var entity in entities)
                {
                    table.Rows.Add(properties.Select(property => GetPropertyValue(property.GetValue(entity, null)))
                        .ToArray());
                }

                SeguridadTabla.BloquearTabla(tableName);

                bulkCopy.WriteToServer(table);
                conn.Close();
            }
            catch (Exception ex)
            {
                Logger.Error(ex);
                throw;
            }
            finally
            {
                SeguridadTabla.DesbloquearTabla(tableName);
            }
        }
    }

    #endregion

    #region SqlHelper

    internal class TableDependency
    {
        public string Tabla { get; set; }
        public string Depende { get; set; }

    }

    internal class TableTree
    {
        public string Table { get; set; }
        public List<TableTree> Dependencies { get; set; } = new List<TableTree>();
    }

    public class SqlHelper
    {
        private static readonly CajaDataContext Dc = new CajaDataContext();

        private static readonly List<TableDependency> AllDependencies = Dc
            .ExecuteQuery<TableDependency>("SELECT DISTINCT Tabla = OBJECT_NAME(parent_object_id), Depende = OBJECT_NAME(referenced_object_id) FROM sys.foreign_keys")
            .ToList();

        public static List<string> ObtenerTablasNomencladoresEnOrden()
        {
            var tablasNomencladores = new List<KeyValuePair<int, string>>();

            var nomencladores = Dc.TablaSistema.Where(ts => ts.EsNomenclador).Select(ts => ts.Tabla).ToList();

            foreach (var tableTree in nomencladores.Select(n => new TableTree { Table = n }))
            {
                GetTableTreeDependencies(tableTree);

                AddRecursiveTables(tablasNomencladores, tableTree);
            }

            return tablasNomencladores.OrderBy(t => t.Key).GroupBy(t => t.Value)
                .Select(t => t.Key).ToList();
        }

        private static IEnumerable<string> GetTableDependencies(string tableName)
        {
            return AllDependencies.Where(s => s.Tabla == tableName)
                .Select(s => s.Depende).Distinct().Where(r => r != tableName).ToList();
        }

        private static void GetTableTreeDependencies(TableTree tableTree)
        {
            var dependencies = GetTableDependencies(tableTree.Table);

            tableTree.Dependencies.AddRange(dependencies.Select(d => new TableTree { Table = d }));

            foreach (var d in tableTree.Dependencies)
            {
                GetTableTreeDependencies(d);
            }
        }

        private static void AddRecursiveTables(ICollection<KeyValuePair<int, string>> tablas, TableTree tableTree, int nivel = 1000)
        {
            tablas.Add(new KeyValuePair<int, string>(nivel, tableTree.Table));

            foreach (var tabla in tableTree.Dependencies)
            {
                AddRecursiveTables(tablas, tabla, nivel - 1);
            }
        }
    }

    #endregion

    #region StringHelper

    public static class StringHelper
    {
        public static string ReplaceWholeWord(this string input, string oldValue, string newValue, RegexOptions options = RegexOptions.None)
        {
            var pattern = $@"\b{oldValue}\b";
            return Regex.Replace(input, pattern, newValue, options);
        }

        public static string PadLeft(this string source, int totalWidth, string paddingString)
        {
            var result = source;
            for (int i = 0; i < totalWidth - source.Length; i++)
            {
                result = paddingString + result;
            }

            return result;
        }

        /// <summary>
        /// Obtiene los últimos 'cantidad' caracteres de la cadena desde la derecha.
        /// </summary>
        public static string Right(this string cadena, int cantidad)
        {
            if (string.IsNullOrEmpty(cadena) || cantidad <= 0) return string.Empty;

            int inicio = Math.Max(0, cadena.Length - cantidad);
            int longitud = Math.Min(cantidad, cadena.Length);

            return cadena.Substring(inicio, longitud);
        }

        /// <summary>
        /// Obtiene los primeros 'cantidad' caracteres de la cadena desde la izquierda.
        /// </summary>
        public static string Left(this string cadena, int cantidad)
        {
            if (string.IsNullOrEmpty(cadena) || cantidad <= 0) return string.Empty;

            int longitud = Math.Min(cantidad, cadena.Length);

            return cadena.Substring(0, longitud);
        }

        public static string[] GetStringRows(string str)
        {
            if (string.IsNullOrEmpty(str)) return null;

            var messageRows = str.Split(new char[] { '\n' }, StringSplitOptions.None);
            return messageRows;
        }

        public static string GetMd5Hash(string input)
        {
            // Create a new instance of the MD5CryptoServiceProvider object.
            var md5Hasher = MD5.Create();

            // Convert the input string to a byte array and compute the hash.
            byte[] data = md5Hasher.ComputeHash(Encoding.Default.GetBytes(input));

            // Create a new Stringbuilder to collect the bytes
            // and create a string.
            var sBuilder = new StringBuilder();

            // Loop through each byte of the hashed data 
            // and format each one as a hexadecimal string.
            for (int i = 0; i < data.Length; i++)
            {
                sBuilder.Append(data[i].ToString("x2"));
            }

            // Return the hexadecimal string.
            return sBuilder.ToString();
        }

        public static string CompressString(string text)
        {
            var buffer = Encoding.UTF8.GetBytes(text);
            var ms = new MemoryStream();
            using (var zip = new GZipStream(ms, CompressionMode.Compress, true))
            {
                zip.Write(buffer, 0, buffer.Length);
            }
            ms.Position = 0;
            var compressed = new byte[ms.Length];
            ms.Read(compressed, 0, compressed.Length);
            var gzBuffer = new byte[compressed.Length + 4];
            Buffer.BlockCopy(compressed, 0, gzBuffer, 4, compressed.Length);
            Buffer.BlockCopy(BitConverter.GetBytes(buffer.Length), 0, gzBuffer, 0, 4);
            return Convert.ToBase64String(gzBuffer);
        }

        public static string DeCompressString(string text)
        {
            var gzBuffer = Convert.FromBase64String(text);
            using (var ms = new MemoryStream())
            {
                var msgLength = BitConverter.ToInt32(gzBuffer, 0);
                ms.Write(gzBuffer, 4, gzBuffer.Length - 4);
                var buffer = new byte[msgLength];
                ms.Position = 0;
                using (var zip = new GZipStream(ms, CompressionMode.Decompress))
                {
                    zip.Read(buffer, 0, buffer.Length);
                }
                return Encoding.UTF8.GetString(buffer);
            }
        }
    }

    #endregion

    #region NumericHelper

    public static class NumericHelper
    {
        public static decimal Redondear(this decimal valor, byte tipoRedondeo)
        {
            var valorRedondeado = valor;

            switch (tipoRedondeo)
            {
                case (byte)TipoRedondeo.Superior:
                    valorRedondeado = Decimal.Ceiling(valor);
                    break;
                case (byte)TipoRedondeo.SuperiorCercano05:
                    valorRedondeado = Ceiling(valor, 0.05m);
                    break;
                case (byte)TipoRedondeo.Inferior:
                    valorRedondeado = Decimal.Floor(valor);
                    break;
                case (byte)TipoRedondeo.InferiorCercano05:
                    valorRedondeado = Floor(valor, 0.05m);
                    break;
            }

            return valorRedondeado;
        }

        /// <summary>
        /// Rounds a number up to the nearest multiple of significance. Ceiling(2.16, 0.05) = 2.20
        /// </summary>
        /// <param name="value"></param>
        /// <param name="significance"></param>
        /// <returns></returns>
        public static double Ceiling(this double value, double significance)
        {
            if ((value % significance) != 0)
            {
                return ((int)(value / significance) * significance) + significance;
            }

            return value;
        }

        /// <summary>
        /// Round a number down to the nearest multiple of significance. Floor(2.16, 0.05) = 2.15
        /// </summary>
        /// <param name="value"></param>
        /// <param name="significance"></param>
        /// <returns></returns>
        public static double Floor(this double value, double significance)
        {
            if ((value % significance) != 0)
            {
                return ((int)(value / significance) * significance);
            }

            return value;
        }

        /// <summary>
        /// Rounds a number up to the nearest multiple of significance. Ceiling(2.16, 0.05) = 2.20
        /// </summary>
        /// <param name="value"></param>
        /// <param name="significance"></param>
        /// <returns></returns>
        public static decimal Ceiling(this decimal value, decimal significance)
        {
            if ((value % significance) != 0)
            {
                return ((int)(value / significance) * significance) + significance;
            }

            return value;
        }

        /// <summary>
        /// Round a number down to the nearest multiple of significance. Floor(2.16, 0.05) = 2.15
        /// </summary>
        /// <param name="value"></param>
        /// <param name="significance"></param>
        /// <returns></returns>
        public static decimal Floor(this decimal value, decimal significance)
        {
            if ((value % significance) != 0)
            {
                return ((int)(value / significance) * significance);
            }

            return value;
        }
    }

    #endregion

    #region DateHelper

    public static class DateHelper
    {
        public static DateTime ObtenerFechaTurnoHoraActual(CajaDataContext dc, Turno turno)
        {
            var sqlDateTime = AppHelper.ObtenerFechaServerSql(dc);

            var fecha = turno.FechaInicio;

            if (dc.Movimiento.Any(s => s.TurnoId == turno.TurnoId))
                fecha = dc.Movimiento.Max(s => s.FechaMovimiento);

            return new DateTime(fecha.Year, fecha.Month, fecha.Day, sqlDateTime.Hour, sqlDateTime.Minute, sqlDateTime.Second);
        }
    }

    #endregion

    #region ComunExceptionHelper

    public static class ComunExceptionHelper
    {
        public static void AgregarException(string msg)
        {
            var commandText = string.Format("INSERT INTO Excepcion(Descripcion) VALUES ('{0}')", msg.Replace("'", "\""));
            var cnn = new SqlConnection(DataHelper.ObtenerCadenaConexion());
            var cmd = new SqlCommand { CommandText = commandText, CommandType = CommandType.Text, Connection = cnn };

            try
            {
                cnn.Open();
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new Exception("Ha ocurrido un error no controlado por el Sistema. Detalles: \n" + ex.Message, ex);
            }
            finally
            {
                cnn.Close();
            }
        }

        public static void MostrarComunException(string msg)
        {
            if (AppHelper.IsWeb())
                EnviarNotificacionWeb(msg);
            else
                MessageBox.Show(msg, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        public static void EnviarNotificacionWeb(string msg)
        {
            var context = GlobalHost.ConnectionManager.GetHubContext<NotificationHub>();
            context.Clients.All.showAlert(msg.Replace("\n", "<br/>"));
        }
    }

    #endregion

    #region Seguridad

    public class SeguridadTabla
    {
        /// <summary>
        /// * Calculo el total del valor de la version de la tabla q me enviaron
        /// </summary>
        /// <returns></returns>
        public static long CalcularValor(string tabla)
        {
            using (var cnn = new SqlConnection(DataHelper.ObtenerCadenaConexion()))
            {
                var cmd = new SqlCommand
                {
                    CommandText = "select sum(cast(version as bigint)) as total from " + tabla,
                    CommandType = CommandType.Text,
                    Connection = cnn,
                    CommandTimeout = 3600
                };

                cnn.Open();

                var result = cmd.ExecuteReader();

                result.Read();

                var resultadoConsulta = result["total"].ToString();

                return string.IsNullOrEmpty(resultadoConsulta) ? 0 : long.Parse(resultadoConsulta);
            }
        }

        public static long CalcularValor(DataContext dc, string tabla)
        {
            return dc.ExecuteQuery<long>("Select IsNull(Sum(CONVERT(BigInt,Version)),0) From " + tabla).FirstOrDefault();
        }

        /* MÉTODO BLOQUEAR TABLA CENTRALIZADO */
        public static void BloquearTabla(params string[] tablas)
        {
            return;
            //using (var dc = new CajaDataContext())
            //{
            //    try
            //    {
            //        dc.Connection.Open();
            //        dc.Transaction = dc.Connection.BeginTransaction(); //Inicio una transacción del tipo IsolationLevel.ReadCommitted
            //        //Por defecto DataContext la crea IsolationLevel.ReadUncommitted (Sin bloqueos)
            //        var filtro = tablas.Contains("*")
            //            ? string.Empty
            //            : " WHERE Tabla in (" + string.Join(",", tablas.Select(t => string.Format("'{0}'", t))) + ")";

            //        dc.ExecuteCommand("UPDATE TablaSistema SET EnUso = EnUso + 1" + filtro); //escribo y bloqueo

            //        EscribirSeguridadNomenclador(dc); //Como ya está bloqueado los demas tienen que esperar

            //        dc.Transaction.Commit();

            //    }
            //    catch (Exception ex)
            //    {
            //        dc.Transaction.Rollback();
            //        throw new Exception(ex.Message, ex);
            //    }
            //    finally
            //    {
            //        if (dc.Connection.State != ConnectionState.Closed)
            //            dc.Connection.Close();
            //    }
            //}
        }

        /*FIN MÉTODO BLOQUEAR TABLA CENTRALIZADO*/

        /* MÉTODO DESBLOQUEAR TABLA CENTRALIZADO */
        public static void DesbloquearTabla(params string[] tablas)
        {
            return;
            //using (var dc = new CajaDataContext())
            //{
            //    try
            //    {
            //        dc.Connection.Open();
            //        dc.Transaction = dc.Connection.BeginTransaction(); //Inicio una transacción del tipo IsolationLevel.ReadCommitted
            //        //Por defecto DataContext la crea IsolationLevel.ReadUncommitted (Sin bloqueos)
            //        var filtro = tablas.Contains("*")
            //            ? string.Empty
            //            : " AND Tabla in (" + string.Join(",", tablas.Select(t => string.Format("'{0}'", t))) + ")";

            //        //Obtengo las tablas que puedo desbloquear, para esto bloqueo para que nadie las toque (WITH (XLOCK)
            //        var tablasAfectadas = dc.ExecuteQuery<string>("SELECT Tabla FROM TablaSistema WITH (XLOCK) WHERE EnUso-1 >=0" + filtro).ToList();
            //        //Como ya está bloqueado los demas tienen que esperar
            //        if (tablasAfectadas.Any())
            //        {
            //            foreach (var tabla in dc.TablaSistema.Where(s => tablasAfectadas.Contains(s.Tabla) && (s.EnUso - 1) == 0))
            //            {
            //                var seguridad = ObtenerSeguridad(dc, tabla).Split('|');
            //                dc.ExecuteCommand("UPDATE TablaSistema SET Campo1 = '" + seguridad[0] + "', Campo2 = '" + seguridad[1] + "' WHERE Tabla = '" + tabla.Tabla + "'");
            //            }

            //            filtro = " AND Tabla in (" + string.Join(",", tablasAfectadas.Select(t => string.Format("'{0}'", t))) + ")";

            //            dc.ExecuteCommand("UPDATE TablaSistema SET EnUso = EnUso - 1 WHERE EnUso-1 >=0" + filtro);

            //            EscribirSeguridadNomenclador(dc);
            //        }
            //        dc.Transaction.Commit(); //Aunque no tenga nada que hacer debo completar la transacción para que desbloquee la tabla si es que estaba bloqueada
            //    }
            //    catch (Exception ex)
            //    {
            //        dc.Transaction.Rollback();
            //        throw new Exception(ex.Message, ex);
            //    }
            //    finally
            //    {
            //        if (dc.Connection.State != ConnectionState.Closed)
            //            dc.Connection.Close();
            //    }
            //}
        }

        /* FIN MÉTODO DESBLOQUEAR TABLA CENTRALIZADO */

        private static string ObtenerSeguridad(DataContext dc, TablaSistema nomenclador)
        {
            if (nomenclador == null) return "|";

            // Calculo la suma CRC de la tabla seleccionada
            var sumaCrc = CalcularValor(dc, nomenclador.Tabla);

            return StringHelper.GetMd5Hash((sumaCrc + nomenclador.TablaID).ToString()) + "|" +
                   StringHelper.GetMd5Hash((sumaCrc + nomenclador.Tabla.Length).ToString());
        }

        private static void PonerSeguridad(DataContext dc, TablaSistema nomenclador)
        {
            if (nomenclador == null) return;

            // Calculo la suma CRC de la tabla seleccionada
            var seguridad = ObtenerSeguridad(dc, nomenclador).Split('|');

            nomenclador.Campo1 = seguridad[0];
            nomenclador.Campo2 = seguridad[1];
        }/// <summary>
         /// Ponerle seguridad a todas las tablas
         /// </summary>
         /// <returns></returns>
        public static void PonerSeguridadTodoSistema(params string[] tablas)
        {
            using (var dc = new CajaDataContext())
            {
                var listaTablas = dc.TablaSistema.Where(w => !tablas.Any() || tablas.Contains(w.Tabla));

                foreach (var nomenclador in listaTablas)
                {
                    PonerSeguridad(dc, nomenclador);
                }

                dc.SubmitChanges();

                EscribirSeguridadNomenclador(dc);
            }
        }

        /// <summary>
        ///  Escribo la seguridad de la tabla ENTNomenclador
        /// </summary>
        /// <param name="dc"></param>
        private static void EscribirSeguridadNomenclador(DataContext dc)
        {
            dc.ExecuteCommand("IF (SELECT COUNT(*) FROM ResumeSeguridad) = 0 BEGIN INSERT ResumeSeguridad (Seguridad) VALUES (SQUARE((Select IsNull(Sum(CONVERT(BigInt,Version)),0) From TablaSistema))/2) END ELSE BEGIN UPDATE ResumeSeguridad SET Seguridad = SQUARE((Select IsNull(Sum(CONVERT(BigInt,Version)),0) From TablaSistema))/2 END");
        }
    }

    #endregion Seguridad

    #region SalvaRestaura

    public class SalvaRestaura
    {
        //public static void  restaurar(string archivo)
        //{
        //    var connection = new SqlConnection(DataHelper.ObtenerCadenaConexion());

        //    var serverConn = new ServerConnection(connection);

        //    var server = new Server(serverConn);
        //    var restaura = new Restore { Database = serverConn.DatabaseName, Action = RestoreActionType.Database, ReplaceDatabase = true };
        //    server.KillAllProcesses(connection.Database);
        //    restaura.Devices.Add(new BackupDeviceItem { DeviceType = DeviceType.File, Name = archivo });
        //    restaura.SqlRestore(server);
        //    SqlConnection.ClearAllPools();
        //}

        public static bool Restaurar(string backUpFile, ref string textoResultado)
        {
            var cadenaConexion = DataHelper.ObtenerCadenaConexion() + ";Connect Timeout=1;Max Pool Size=1;Connection Lifetime=10;";
            //            var cadenaConexion = DataHelper.ObtenerCadenaConexion() + ";Trusted_Connection=True;Connect Timeout=1;Max Pool Size=1;Connection Lifetime=10;";

            var databaseName = new SqlConnectionStringBuilder(cadenaConexion).InitialCatalog;

            string dataFile = "", logFile = "";

            var resultado = false;

            if (GetFileRestored(cadenaConexion, databaseName, backUpFile, ref dataFile, ref logFile, ref textoResultado))
            {
                var commands = PrepareCommand("RestoreFinall.sql", databaseName, backUpFile, ref textoResultado);

                if (commands != null)
                {
                    commands = commands.Replace("%OldData%", dataFile).Replace("%OldLog%", logFile);

                    resultado = ExecuteSqlCommand(cadenaConexion, commands, ref textoResultado);
                }
            }

            return resultado;
        }

        static bool GetFileRestored(string connectionString, string databaseName, string backUpFile, ref string dataFile, ref string logFile, ref string textoResultado)
        {
            var connection = new SqlConnection(connectionString);
            var cmd = connection.CreateCommand();

            cmd.CommandText = PrepareCommand("Restore.sql", databaseName, backUpFile, ref textoResultado);

            try
            {

                connection.Open();

                var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    if (reader.GetString(2) == "D")
                        dataFile = reader.GetString(0);
                    else
                        logFile = reader.GetString(0);
                }

                reader.Close();

                (reader as IDisposable).Dispose();

            }
            catch (SqlException ex)
            {
                textoResultado = "Error de SQL.\nDetalles:\n" + ex.Message;
                return false;
            }
            catch (Exception ex)
            {
                textoResultado = "Error detectado.\nDetalles:\n" + ex.Message;
                return false;
            }
            finally
            {
                if (connection.State == ConnectionState.Open)
                    connection.Close();

                cmd.Dispose();

                connection.Dispose();

            }

            return true;
        }

        private static string PrepareCommand(string name, string databaseName, string backUpFile, ref string textoResultado)
        {
            var commands = LoadSqlFromAssembly(name, ref textoResultado);

            if (commands == null)
                return null;

            commands = commands.Replace("%Database%", databaseName);

            commands = commands.Replace("%DatabasePath%", "\\");

            commands = commands.Replace("%BackUpPath%", backUpFile);

            return commands;

        }

        private static bool ExecuteSqlCommand(string connectionString, string commands, ref string textoResultado)
        {

            var connection = new SqlConnection(connectionString);
            var cmd = connection.CreateCommand();

            cmd.CommandText = commands;

            cmd.CommandTimeout = 0;

            try
            {

                connection.Open();

                cmd.ExecuteNonQuery();

            }
            catch (SqlException ex)
            {
                textoResultado = "Error de SQL.\nDetalles:\n" + ex.Message;
                return false;
            }
            catch (Exception ex)
            {
                textoResultado = "Error detectado.\nDetalles:\n" + ex.Message;
                return false;
            }
            finally
            {

                if (connection.State == ConnectionState.Open)
                    connection.Close();

                cmd.Dispose();

                connection.Dispose();

                SqlConnection.ClearAllPools();
            }

            return true;
        }

        static string LoadSqlFromAssembly(string name, ref string textoResultado)
        {
            var stream = typeof(SalvaRestaura).Assembly.GetManifestResourceStream(typeof(SalvaRestaura), "SQL." + name);

            if (stream == null)
            {
                textoResultado = "Ha ocurrido un error interno.";

                return null;
            }

            var reader = new StreamReader(stream);

            var s = reader.ReadToEnd();

            reader.Close();

            return s;

        }

        public static void Salvar(string text = "")
        {
            using (var dc = new CajaDataContext())
            {
                var bd = DataHelper.ObtenerCatalogo();
                //dc.ExecuteCommand("CHECKPOINT"); //Aseguro que todas las páginas de datos en cache se salven a la BD.
                //dc.ExecuteCommand(String.Format("DBCC SHRINKDATABASE({0})", bd)); //Reduzco tamaño de la BD
                var archivo = Path.Combine(CaminoSalva(), FicheroDeSalva(text)).Replace("'", "`");
                //dc.ExecuteCommand(String.Format("BACKUP DATABASE {0} TO DISK= '{1}' WITH FORMAT;", bd, archivo));
                var query = $"BACKUP DATABASE {bd} TO DISK= '{archivo}' WITH NOFORMAT, INIT,  NAME = 'DeLujo-Full Database Backup', SKIP, NOREWIND, NOUNLOAD, STATS = 10;";
                dc.ExecuteCommand(query);

                DataHelper.EscribirBitacora(OperacionesDatos.Otros, "Se realizó una Salva de la Base de Datos en el fichero: " + archivo);
            }
        }

        public static string CaminoSalva()
        {
            using (var dc = new CajaDataContext())
            {
                var configuracion = dc.Configuracion.FirstOrDefault();
                var camino = configuracion != null && !string.IsNullOrEmpty(configuracion.CaminoSalva)
                                 ? configuracion.CaminoSalva
                                 : Path.Combine(Application.StartupPath, "Salvas");
                try
                {
                    if (!Directory.Exists(camino))
                        Directory.CreateDirectory(camino);

                    return camino;
                }
                catch
                {
                    return Path.Combine(Application.StartupPath, "Salvas");
                }
            }
        }

        public static string NombreCentro(CajaDataContext dc)
        {

            var configuracion = dc.Configuracion.FirstOrDefault();

            return configuracion == null || string.IsNullOrEmpty(configuracion.NombreCentro)
                             ? string.Empty
                             : configuracion.NombreCentro.Trim().Replace(' ', '_');
        }



        private static string FicheroDeSalva(string text = "")
        {
            using (var dc = new CajaDataContext())
            {
                return "DeLujo_Salva_" + NombreCentro(dc) + "_" + Environment.MachineName + "_" + text + AppHelper.ObtenerFechaServerSql(dc).ToString("dd_MM_yyyy_HH_mm"); //+".zip";
            }
        }

        public static DataTable ObtenenerFicherosSalvaSGBD()
        {
            try
            {
                //var camino = CaminoSalva();
                //var directorioSalvas = camino.Substring(0, camino.Length - 1);

                var salvas = new DataTable();

                salvas.Columns.Add("Fecha", typeof(DateTime));
                salvas.Columns.Add("Salva", typeof(string));

                var archivosSalvas = Directory.GetFiles(CaminoSalva());

                foreach (var archivo in archivosSalvas)
                {

                    salvas.Rows.Add(File.GetCreationTime(archivo), archivo);

                }

                salvas.DefaultView.Sort = "Fecha DESC";

                return salvas;
            }
            catch (Exception)
            {
                return new DataTable();
            }
        }
    }
    #endregion SalvaRestaura

    #region PrintHelper

    public static class PrintHelper
    {
        #region Imprimir Texto Plano

        #region Clase para generar ticket

        // La clase "CreaTicket" tiene varios metodos para imprimir con diferentes formatos (izquierda, derecha, centrado, desripcion precio,etc), a
        // continuacion se muestra el metodo con ejemplo de parametro que acepta, longitud maxima y un ejemplo de como imprimira, esta clase esta 
        // basada en una impresora Epson de matriz de puntos con impresion maxima de 40 caracteres por renglon
        // METODO                                      MAX_LONG                        EJEMPLOS
        //--------------------------------------------------------------------------------------------------------------------------
        // TextoIzquierda("Empleado 1")                    40                      Empleado 1      
        // TextoDerecha("Caja 1")                          40                                                        Caja 1
        // TextoCentro("Ticket")                           40                                         Ticket   
        // TextoExtremos("Fecha 6/1/2011","Hora:13:25")     18 y 18                 Fecha 6/1/2011                Hora:13:25
        // EncabezadoVenta()                                n/a                     Articulo        Can    P.Unit    Importe
        // LineasGuion()                                    n/a                     ----------------------------------------
        // AgregaArticulo("Aspirina","2",45.25,90.5)        16,3,10,11              Aspirina          2    $45.25     $90.50
        // LineasTotales()                                  n/a                                                ----------
        // AgregaTotales("Subtotal",235.25)                 25 y 15                Subtotal                         $235.25
        // LineasAsterisco()                                n/a                     ****************************************
        // LineasIgual()                                    n/a                     ========================================
        // CortaTicket()
        // AbreCajon()
        public class CreaTicket
        {
            //public TipImpresora TipoImpresora = new TipImpresora();
            private string ticket = "";
            private string parte1, parte2;
            private string impresora = ""; // nombre exacto de la impresora como esta en el panel de control
            private int max, cort;

            private readonly StringBuilder cadenaImpresion = new StringBuilder();

            public string TipoImpresora
            {
                get { return impresora; }
                set { impresora = value; }
            }

            public bool EnLote { get; set; }

            public string NombreDocumento { get; set; }

            public void LineasGuion()
            {
                ticket = "----------------------------------------\n"; // agrega lineas separadoras -
                SendStringToPrinter(ticket); // imprime linea
            }

            public void LineasCorte()
            {
                ticket = "-    -    -    -    -    -    -    -   -\n"; // agrega lineas separadoras -
                SendStringToPrinter(ticket); // imprime linea
            }

            public void LineasAsterisco()
            {
                ticket = "****************************************\n"; // agrega lineas separadoras *
                SendStringToPrinter(ticket); // imprime linea
            }

            public void LineasIgual()
            {
                ticket = "========================================\n"; // agrega lineas separadoras =
                SendStringToPrinter(ticket); // imprime linea
            }

            public void LineasTotales()
            {
                ticket = "                             -----------\n";
                // agrega lineas de total
                SendStringToPrinter(ticket); // imprime linea
            }

            public void LineasTotalesIgual()
            {
                ticket = "                             ===========\n";
                // agrega lineas de total
                SendStringToPrinter(ticket); // imprime linea
            }

            public void EncabezadoVenta()
            {
                ticket = "Producto        Can    Precio    Importe\n"; // agrega lineas de  encabezados
                SendStringToPrinter(ticket); // imprime texto
            }

            public void EncabezadoArea()
            {
                ticket = "Producto                        Cantidad\n"; // agrega lineas de  encabezados
                //ticket = "Producto                      Cant  Llev\n"; // agrega lineas de  encabezados
                SendStringToPrinter(ticket); // imprime texto
            }

            public void EncabezadoAreaLlevar()
            {
                ticket = "Producto                      Cant  Llev\n"; // agrega lineas de  encabezados
                SendStringToPrinter(ticket); // imprime texto
            }

            public void TextoIzquierda(string par1) // agrega texto a la izquierda
            {
                var cad = par1;
                while (cad.Length > 0)
                {
                    var subCad = cad.Substring(0, cad.Length > 40 ? 40 : cad.Length);
                    ticket = subCad.Trim() + "\n";
                    SendStringToPrinter(ticket); // imprime texto
                    cad = cad.Remove(0, subCad.Length);
                }
                //max = par1.Length;
                //if (max > 40) // **********
                //{
                //    cort = max - 40;
                //    parte1 = par1.Remove(40, cort); // si es mayor que 40 caracteres, lo corta
                //}
                //else
                //{
                //    parte1 = par1;
                //} // **********
                //ticket = parte1 + "\n";
                //SendStringToPrinter(ticket); // imprime texto
            }

            public void TextoDerecha(string par1)
            {
                ticket = "";
                max = par1.Length;
                if (max > 40) // **********
                {
                    cort = max - 40;
                    parte1 = par1.Remove(40, cort); // si es mayor que 40 caracteres, lo corta
                }
                else
                {
                    parte1 = par1;
                } // **********
                max = 40 - par1.Length; // obtiene la cantidad de espacios para llegar a 40
                for (int i = 0; i < max; i++)
                {
                    ticket += " "; // agrega espacios para alinear a la derecha
                }
                ticket += parte1 + "\n"; //Agrega el texto
                SendStringToPrinter(ticket); // imprime texto
            }

            public void TextoCentro(string par1)
            {
                ticket = "";
                max = par1.Length;
                if (max > 40) // **********
                {
                    cort = max - 40;
                    parte1 = par1.Remove(40, cort); // si es mayor que 40 caracteres, lo corta
                }
                else
                {
                    parte1 = par1;
                } // **********
                max = (int)(40 - parte1.Length) / 2; // saca la cantidad de espacios libres y divide entre dos
                for (int i = 0; i < max; i++) // **********
                {
                    ticket += " "; // Agrega espacios antes del texto a centrar
                } // **********
                ticket += parte1 + "\n";
                SendStringToPrinter(ticket); // imprime texto
            }

            public void TextoExtremos(string par1, string par2)
            {
                max = par1.Length;
                if (max > 18) // **********
                {
                    cort = max - 18;
                    parte1 = par1.Remove(18, cort); // si par1 es mayor que 18 lo corta
                }
                else
                {
                    parte1 = par1;
                } // **********
                ticket = parte1; // agrega el primer parametro
                max = par2.Length;
                if (max > 18) // **********
                {
                    cort = max - 18;
                    parte2 = par2.Remove(18, cort); // si par2 es mayor que 18 lo corta
                }
                else
                {
                    parte2 = par2;
                }
                max = 40 - (parte1.Length + parte2.Length);
                for (int i = 0; i < max; i++) // **********
                {
                    ticket += " "; // Agrega espacios para poner par2 al final
                } // **********
                ticket += parte2 + "\n"; // agrega el segundo parametro al final
                SendStringToPrinter(ticket); // imprime texto
            }

            public void AgregaTotales(string par1, double total)
            {
                max = par1.Length;
                if (max > 25) // **********
                {
                    cort = max - 25;
                    parte1 = par1.Remove(25, cort); // si es mayor que 25 lo corta
                }
                else
                {
                    parte1 = par1;
                } // **********
                ticket = parte1;
                parte2 = total.ToString("$#,##0.##");
                max = 40 - (parte1.Length + parte2.Length);
                for (int i = 0; i < max; i++) // **********
                {
                    ticket += " "; // Agrega espacios para poner el valor de moneda al final
                } // **********
                ticket += parte2 + "\n";
                SendStringToPrinter(ticket); // imprime texto
            }

            public void AgregaArticulo(string par1, double cant, double precio, double total)
            {
                int nombreprod = 11;
                //if (cant.ToString("$#,##0.##").Trim().Length <= 6 && precio.ToString("$#,##0.##").Trim().Length <= 10 && total.ToString("$#,##0.##").Trim().Length <= 11) // valida que cant precio y total esten dentro de rango
                if (cant.ToString().Trim().Length <= 8 && precio.ToString("#,##0.00").Trim().Length <= 10)
                {
                    max = par1.Length;
                    if (max > nombreprod) // **********
                    {
                        cort = max - nombreprod;
                        parte1 = par1.Remove(nombreprod, cort); // corta a 16 la descripcion del articulo
                    }
                    else
                    {
                        parte1 = par1;
                    } // **********
                    ticket = parte1; // agrega articulo
                    max = (8 - cant.ToString().Length) + (nombreprod - parte1.Length);
                    for (int i = 0; i < max; i++) // **********
                    {
                        ticket += " "; // Agrega espacios para poner el valor de cantidad
                    }
                    ticket += cant.ToString(); // agrega cantidad
                    max = 10 - (precio.ToString("#,##0.00").Length);
                    for (int i = 0; i < max; i++) // **********
                    {
                        ticket += " "; // Agrega espacios
                    } // **********
                    ticket += precio.ToString("#,##0.00"); // agrega precio
                    max = 11 - (total.ToString("#,##0.00").Length);
                    for (int i = 0; i < max; i++) // **********
                    {
                        ticket += " "; // Agrega espacios
                    } // **********
                    ticket += total.ToString("#,##0.00") + "\n"; // agrega precio
                    SendStringToPrinter(ticket); // imprime texto
                }
                else
                {
                    // imprime texto
                    SendStringToPrinter("Error, valor fuera de rango\n");
                }
            }

            public void AgregaArticulo(string par1, double cant)
            {

                int nombreprod = 36;
                if (cant.ToString().Trim().Length <= 5)
                {
                    max = par1.Length;
                    if (max > nombreprod) // **********
                    {
                        cort = max - nombreprod;
                        parte1 = par1.Remove(nombreprod, cort); // corta a 35 la descripcion del articulo
                    }
                    else
                    {
                        parte1 = par1;
                    }
                    ticket = parte1; // agrega articulo
                    max = (4 - cant.ToString().Length) + (nombreprod - parte1.Length);
                    for (int i = 0; i < max; i++) // **********
                    {
                        ticket += " "; // Agrega espacios para poner el valor de cantidad
                    }
                    ticket += cant + "\n"; // agrega cantidad

                    SendStringToPrinter(ticket); // imprime texto
                }
                else
                {
                    SendStringToPrinter("Error, valor fuera de rango\n");
                    // imprime texto
                }
            }

            public void AgregaArticulo(string par1, double cant1, double cant2)
            {

                int nombreprod = 30;
                //if (cant.ToString("$#,##0.##").Trim().Length <= 6 && precio.ToString("$#,##0.##").Trim().Length <= 10 && total.ToString("$#,##0.##").Trim().Length <= 11) // valida que cant precio y total esten dentro de rango
                if (cant1.ToString().Trim().Length <= 5 && cant2.ToString().Trim().Length <= 5)
                {
                    max = par1.Length;
                    if (max > nombreprod) // **********
                    {
                        cort = max - nombreprod;
                        parte1 = par1.Remove(nombreprod, cort); // corta a 16 la descripcion del articulo
                    }
                    else
                    {
                        parte1 = par1;
                    } // **********
                    ticket = parte1; // agrega articulo
                    max = (4 - cant1.ToString().Length) + (nombreprod - parte1.Length);
                    for (int i = 0; i < max; i++) // **********
                    {
                        ticket += " "; // Agrega espacios para poner el valor de cantidad
                    }
                    ticket += cant1.ToString(); // agrega cantidad
                    max = (6 - cant2.ToString().Length);
                    for (int i = 0; i < max; i++) // **********
                    {
                        ticket += " "; // Agrega espacios
                    } // **********
                    ticket += cant2 + "\n"; // agrega precio
                    //max = 10 - (total.ToString().Length);
                    //for (int i = 0; i < max; i++)                // **********
                    //{
                    //    ticket += " ";                           // Agrega espacios
                    //}                                            // **********
                    //ticket += total.ToString("$#,##0.##") + "\n"; // agrega precio

                    SendStringToPrinter(ticket); // imprime texto
                }
                else
                {
                    SendStringToPrinter("Error, valor fuera de rango\n");
                    // imprime texto
                }
            }

            //public void CortaTicket()
            //{
            //    string corte = "\x1B" + "m"; // caracteres de corte
            //    string avance = "\x1B" + "d" + "\x09"; // avanza 9 renglones
            //    SendStringToPrinter(avance); // avanza
            //    SendStringToPrinter(corte); // corta
            //}

            public void CortaTicket()
            {
                string corte = "\x1B" + "m"; // caracteres de corte
                string avance = "\x1B" + "d" + "\x06"; // avanza n renglones
                SendStringToPrinter(avance); // avanza
                SendStringToPrinter(corte); // corta
            }

            public void CortaTicketArea()
            {
                string corte = "\x1B" + "m"; // caracteres de corte
                string avance = "\x1B" + "d" + "\x02"; // avanza n renglones
                SendStringToPrinter(avance); // avanza
                SendStringToPrinter(corte); // corta
            }

            public void AbreCajon()
            {
                string cajon0 = "\x1B" + "p" + "\x00" + "\x0F" + "\x96"; // caracteres de apertura cajon 0
                //string cajon1 = "\x1B" + "p" + "\x01" + "\x0F" + "\x96"; // caracteres de apertura cajon 1
                SendStringToPrinter(cajon0); // abre cajon0
                //RawPrinterHelper.SendStringToPrinter(impresora, cajon1); // abre cajon1
            }

            public void SendStringToPrinter(string cadena)
            {
                if (EnLote)
                    cadenaImpresion.Append(cadena);
                else
                    Task.Factory.StartNew(() => RawPrinterHelper.SendStringToPrinter(TipoImpresora, cadena, NombreDocumento))
                        .ContinueWith(t =>
                        {
                            var msg = t.Exception.InnerException.Message + Environment.NewLine + t.Exception.InnerException.StackTrace; ComunExceptionHelper.MostrarComunException(msg);
                        }, TaskContinuationOptions.OnlyOnFaulted);
            }

            public void ImprimirLote()
            {
                Task.Factory.StartNew(() => RawPrinterHelper.SendStringToPrinter(TipoImpresora, cadenaImpresion.ToString(), NombreDocumento))
                    .ContinueWith(t =>
                    {
                        var msg = t.Exception.InnerException.Message + Environment.NewLine + t.Exception.InnerException.StackTrace;
                        ComunExceptionHelper.MostrarComunException(msg);
                    }, TaskContinuationOptions.OnlyOnFaulted);
            }
        }

        #endregion

        #region Clase para enviar a impresora texto plano

        public class RawPrinterHelper
        {
            // Structure and API declarions:
            [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi)]
            public class DOCINFOA
            {
                [MarshalAs(UnmanagedType.LPStr)]
                public string pDocName;
                [MarshalAs(UnmanagedType.LPStr)]
                public string pOutputFile;
                [MarshalAs(UnmanagedType.LPStr)]
                public string pDataType;
            }

            [DllImport("winspool.Drv", EntryPoint = "OpenPrinterA", SetLastError = true, CharSet = CharSet.Ansi,
                ExactSpelling = true, CallingConvention = CallingConvention.StdCall)]
            public static extern bool OpenPrinter([MarshalAs(UnmanagedType.LPStr)] string szPrinter, out IntPtr hPrinter,
                                                  IntPtr pd);

            [DllImport("winspool.Drv", EntryPoint = "ClosePrinter", SetLastError = true, ExactSpelling = true,
                CallingConvention = CallingConvention.StdCall)]
            public static extern bool ClosePrinter(IntPtr hPrinter);

            [DllImport("winspool.Drv", EntryPoint = "StartDocPrinterA", SetLastError = true, CharSet = CharSet.Ansi,
                ExactSpelling = true, CallingConvention = CallingConvention.StdCall)]
            public static extern bool StartDocPrinter(IntPtr hPrinter, Int32 level,
                                                      [In, MarshalAs(UnmanagedType.LPStruct)] DOCINFOA di);

            [DllImport("winspool.Drv", EntryPoint = "EndDocPrinter", SetLastError = true, ExactSpelling = true,
                CallingConvention = CallingConvention.StdCall)]
            public static extern bool EndDocPrinter(IntPtr hPrinter);

            [DllImport("winspool.Drv", EntryPoint = "StartPagePrinter", SetLastError = true, ExactSpelling = true,
                CallingConvention = CallingConvention.StdCall)]
            public static extern bool StartPagePrinter(IntPtr hPrinter);

            [DllImport("winspool.Drv", EntryPoint = "EndPagePrinter", SetLastError = true, ExactSpelling = true,
                CallingConvention = CallingConvention.StdCall)]
            public static extern bool EndPagePrinter(IntPtr hPrinter);

            [DllImport("winspool.Drv", EntryPoint = "WritePrinter", SetLastError = true, ExactSpelling = true,
                CallingConvention = CallingConvention.StdCall)]
            public static extern bool WritePrinter(IntPtr hPrinter, IntPtr pBytes, Int32 dwCount, out Int32 dwWritten);

            // SendBytesToPrinter()
            // When the function is given a printer name and an unmanaged array
            // of bytes, the function sends those bytes to the print queue.
            // Returns true on success, false on failure.
            public static bool SendBytesToPrinter(string szPrinterName, IntPtr pBytes, Int32 dwCount, string docName = "Caja RAW Documento")
            {
                var di = new DOCINFOA();
                var bSuccess = false; // Assume failure unless you specifically succeed.

                di.pDocName = docName;
                di.pDataType = "RAW";

                // Open the printer.
                if (OpenPrinter(szPrinterName.Normalize(), out IntPtr hPrinter, IntPtr.Zero))
                {
                    // Start a document.
                    if (StartDocPrinter(hPrinter, 1, di))
                    {
                        // Start a page.
                        if (StartPagePrinter(hPrinter))
                        {
                            // Write your bytes.
                            bSuccess = WritePrinter(hPrinter, pBytes, dwCount, out _);
                            EndPagePrinter(hPrinter);
                        }
                        EndDocPrinter(hPrinter);
                    }
                    ClosePrinter(hPrinter);
                }
                // If you did not succeed, GetLastError may give more information
                // about why not.
                if (bSuccess == false)
                {
                    //var dwError = Marshal.GetLastWin32Error();
                    //Marshal.ThrowExceptionForHR(dwError);
                    throw new CajaException("Ha ocurrido un error en el proceso de Impresión del Documento: \"" + docName + "\". \n\nDetalles: \n\n" + Marshal.GetExceptionForHR(Marshal.GetHRForLastWin32Error()).Message);
                }
                return bSuccess;
            }

            public static bool SendStringToPrinter(string szPrinterName, string szString, string docName = "Caja RAW Documento")
            {
                IntPtr pBytes;
                Int32 dwCount;
                // How many characters are in the string?
                dwCount = szString.Length;
                // Assume that the printer is expecting ANSI text, and then convert
                // the string to ANSI text.
                pBytes = Marshal.StringToCoTaskMemAnsi(szString);
                // Send the converted ANSI string to the printer.
                var result = SendBytesToPrinter(szPrinterName, pBytes, dwCount, docName);
                Marshal.FreeCoTaskMem(pBytes);
                return result;
            }


            public static bool SendToPrinter(string szPrinterName, string szString, string docName = "Caja RAW Documento")
            {
                IntPtr pBytes;
                Int32 dwCount;
                // How many characters are in the string?
                dwCount = szString.Length;
                // Assume that the printer is expecting ANSI text, and then convert
                // the string to ANSI text.
                pBytes = Marshal.StringToCoTaskMemAnsi(szString);
                // Send the converted ANSI string to the printer.
                var result = SendBytesToPrinter(szPrinterName, pBytes, dwCount, docName);
                Marshal.FreeCoTaskMem(pBytes);
                return result;
            }
        }

        #endregion

        #endregion

        #region Tickets usando impresión desde el Servidor. Clase System.Drawing.Printing.PrintDocument

        public class Ticket
        {
            readonly ArrayList headerLines = new ArrayList();
            readonly ArrayList subHeaderLines = new ArrayList();
            readonly ArrayList items = new ArrayList();
            readonly ArrayList totales = new ArrayList();
            readonly ArrayList footerLines = new ArrayList();
            private Image headerImage = null;

            int count = 0;

            int maxChar = 40;
            int maxCharDescription = 25;

            int imageHeight = 0;

            float leftMargin = 0;
            readonly float topMargin = 3;

            string fontName = "Lucida Console";
            int fontSize = 9;

            Font printFont = null;
            readonly SolidBrush myBrush = new SolidBrush(Color.Black);

            Graphics gfx = null;

            string line;

            string nombreDocumento = "Caja Documento";

            private string _itemHeader = "CANT?DESCRIPCION?IMPORTE";

            public Ticket()
            {

            }

            public Image HeaderImage
            {
                get { return headerImage; }
                set { if (headerImage != value) headerImage = value; }
            }

            public string ItemHeader
            {
                get { return _itemHeader; }
                set { _itemHeader = value; }
            }

            public int MaxChar
            {
                get { return maxChar; }
                set { if (value != maxChar) maxChar = value; }
            }

            public int MaxCharDescription
            {
                get { return maxCharDescription; }
                set { if (value != maxCharDescription) maxCharDescription = value; }
            }

            public int FontSize
            {
                get { return fontSize; }
                set { if (value != fontSize) fontSize = value; }
            }

            public string FontName
            {
                get { return fontName; }
                set { if (value != fontName) fontName = value; }
            }

            public string NombreDocumento
            {
                get { return nombreDocumento; }
                set { nombreDocumento = value; }
            }

            public string Impresora { get; set; }

            public void AddHeaderLine(string line)
            {
                headerLines.Add(line);
            }

            public void AddSubHeaderLine(string line)
            {
                subHeaderLines.Add(line);
            }

            public void AddItem(string cantidad, string item, string price)
            {
                var newItem = new OrderItem('?');
                items.Add(newItem.GenerateItem(cantidad, item, price));
            }

            public void AddTotal(string name, string price)
            {
                var newTotal = new OrderTotal('?');
                totales.Add(newTotal.GenerateTotal(name, price));
            }

            public void AddFooterLine(string line)
            {
                footerLines.Add(line);
            }

            private string AlignRightText(int lenght)
            {
                var espacios = "";
                var spaces = maxChar - lenght;
                for (var x = 0; x < spaces; x++)
                    espacios += " ";
                return espacios;
            }

            private string DottedLine()
            {
                var dotted = "";
                for (var x = 0; x < maxChar; x++)
                    dotted += "-";
                return dotted;
            }

            public bool PrinterExists(string impresora)
            {
                return PrinterSettings.InstalledPrinters.Cast<string>().Any(strPrinter => impresora == strPrinter);
            }

            public void PrintTicketEnHilo()
            {
                Task.Factory.StartNew(PrintTicket)
                    .ContinueWith(t =>
                    {
                        ComunExceptionHelper.MostrarComunException(t.Exception.InnerException.Message);
                    }, TaskContinuationOptions.OnlyOnFaulted);
            }

            public void PrintTicket()
            {
                printFont = new Font(fontName, fontSize, FontStyle.Regular);
                var pr = new PrintDocument { DocumentName = NombreDocumento, PrinterSettings = { PrinterName = Impresora } };
                pr.PrintPage += Pr_PrintPage;
                pr.Print();
            }

            public void PrintTicket(string impresora, string nombreDocumento = "Caja Documento")
            {
                printFont = new Font(fontName, fontSize, FontStyle.Regular);
                var pr = new PrintDocument { DocumentName = nombreDocumento, PrinterSettings = { PrinterName = impresora } };
                pr.PrintPage += Pr_PrintPage;
                pr.Print();


            }

            private void Pr_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
            {
                e.Graphics.PageUnit = GraphicsUnit.Millimeter;
                gfx = e.Graphics;

                DrawImage();
                DrawHeader();
                DrawSubHeader();
                DrawItemHeader();
                DrawItems();
                DrawTotales();
                DrawFooter();

                if (headerImage != null)
                {
                    HeaderImage.Dispose();
                    headerImage.Dispose();
                }
            }

            private float YPosition()
            {
                return topMargin + (count * printFont.GetHeight(gfx) + imageHeight);
            }

            private void DrawImage()
            {
                if (headerImage != null)
                {
                    try
                    {
                        gfx.DrawImage(headerImage, new Point((int)leftMargin, (int)YPosition()));
                        double height = ((double)headerImage.Height / 58) * 15;
                        imageHeight = (int)Math.Round(height) + 3;
                    }
                    catch (Exception)
                    {
                    }
                }
            }

            private void DrawHeader()
            {
                foreach (string header in headerLines)
                {
                    if (header.Length > maxChar)
                    {
                        int currentChar = 0;
                        int headerLenght = header.Length;

                        while (headerLenght > maxChar)
                        {
                            line = header.Substring(currentChar, maxChar);
                            gfx.DrawString(line, printFont, myBrush, leftMargin, YPosition(), new StringFormat());

                            count++;
                            currentChar += maxChar;
                            headerLenght -= maxChar;
                        }
                        line = header;
                        gfx.DrawString(line.Substring(currentChar, line.Length - currentChar), printFont, myBrush, leftMargin, YPosition(), new StringFormat());
                        count++;
                    }
                    else
                    {
                        line = header;
                        gfx.DrawString(line, printFont, myBrush, leftMargin, YPosition(), new StringFormat());

                        count++;
                    }
                }
                //DrawEspacio();
            }

            private void DrawSubHeader()
            {
                foreach (string subHeader in subHeaderLines)
                {
                    if (subHeader.Length > maxChar)
                    {
                        int currentChar = 0;
                        int subHeaderLenght = subHeader.Length;

                        while (subHeaderLenght > maxChar)
                        {
                            line = subHeader;
                            gfx.DrawString(line.Substring(currentChar, maxChar), printFont, myBrush, leftMargin, YPosition(), new StringFormat());

                            count++;
                            currentChar += maxChar;
                            subHeaderLenght -= maxChar;
                        }
                        line = subHeader;
                        gfx.DrawString(line.Substring(currentChar, line.Length - currentChar), printFont, myBrush, leftMargin, YPosition(), new StringFormat());
                        count++;
                    }
                    else
                    {
                        line = subHeader;

                        gfx.DrawString(line, printFont, myBrush, leftMargin, YPosition(), new StringFormat());

                        count++;

                        line = DottedLine();

                        gfx.DrawString(line, printFont, myBrush, leftMargin, YPosition(), new StringFormat());

                        count++;
                    }
                }
                //DrawEspacio();
            }

            private void DrawItemHeader()
            {
                var itemHeaders = ItemHeader.Split('?');
                var line = itemHeaders[0].PadRight(6) + itemHeaders[1].PadRight(maxCharDescription) + itemHeaders[2].PadLeft(9);
                gfx.DrawString(line, printFont, myBrush, leftMargin, YPosition(), new StringFormat());

                count++;
                //DrawEspacio();
            }

            private void DrawItems()
            {
                var ordIt = new OrderItem('?');

                //gfx.DrawString("CANT  DESCRIPCION           IMPORTE", printFont, myBrush, leftMargin, YPosition(), new StringFormat());

                //count++;
                //DrawEspacio();

                foreach (string item in items)
                {
                    line = ordIt.GetItemCantidad(item);

                    gfx.DrawString(line, printFont, myBrush, leftMargin, YPosition(), new StringFormat());

                    line = ordIt.GetItemPrice(item);
                    line = AlignRightText(line.Length) + line;

                    gfx.DrawString(line, printFont, myBrush, leftMargin, YPosition(), new StringFormat());

                    string name = ordIt.GetItemName(item);

                    leftMargin = 0;
                    if (name.Length > maxCharDescription)
                    {
                        int currentChar = 0;
                        int itemLenght = name.Length;

                        while (itemLenght > maxCharDescription)
                        {
                            line = ordIt.GetItemName(item);
                            gfx.DrawString("      " + line.Substring(currentChar, maxCharDescription), printFont, myBrush, leftMargin, YPosition(), new StringFormat());

                            count++;
                            currentChar += maxCharDescription;
                            itemLenght -= maxCharDescription;
                        }

                        line = ordIt.GetItemName(item);
                        gfx.DrawString("      " + line.Substring(currentChar, line.Length - currentChar), printFont, myBrush, leftMargin, YPosition(), new StringFormat());
                        count++;
                    }
                    else
                    {
                        gfx.DrawString("      " + ordIt.GetItemName(item), printFont, myBrush, leftMargin, YPosition(), new StringFormat());

                        count++;
                    }
                }

                leftMargin = 0;
                //DrawEspacio();
                line = DottedLine();

                gfx.DrawString(line, printFont, myBrush, leftMargin, YPosition(), new StringFormat());

                count++;
                //DrawEspacio();
            }

            private void DrawTotales()
            {
                var ordTot = new OrderTotal('?');

                foreach (string total in totales)
                {
                    line = ordTot.GetTotalCantidad(total);
                    line = AlignRightText(line.Length) + line;

                    gfx.DrawString(line, printFont, myBrush, leftMargin, YPosition(), new StringFormat());
                    leftMargin = 0;

                    line = "      " + ordTot.GetTotalName(total);
                    gfx.DrawString(line, printFont, myBrush, leftMargin, YPosition(), new StringFormat());
                    count++;
                }
                leftMargin = 0;
                if (totales.Count > 0) DrawEspacio();
                //DrawEspacio();
            }

            private void DrawFooter()
            {
                foreach (string footer in footerLines)
                {
                    if (footer.Length > maxChar)
                    {
                        int currentChar = 0;
                        int footerLenght = footer.Length;

                        while (footerLenght > maxChar)
                        {
                            line = footer;
                            gfx.DrawString(line.Substring(currentChar, maxChar).Trim(), printFont, myBrush, leftMargin, YPosition(), new StringFormat());

                            count++;
                            currentChar += maxChar;
                            footerLenght -= maxChar;
                        }
                        line = footer;
                        gfx.DrawString(line.Substring(currentChar, line.Length - currentChar), printFont, myBrush, leftMargin, YPosition(), new StringFormat());
                        count++;
                    }
                    else
                    {
                        line = footer;
                        gfx.DrawString(line, printFont, myBrush, leftMargin, YPosition(), new StringFormat());

                        count++;
                    }
                }
                leftMargin = 0;
                if (footerLines.Count > 0) DrawEspacio();
            }

            private void DrawEspacio()
            {
                line = "";

                gfx.DrawString(line, printFont, myBrush, leftMargin, YPosition(), new StringFormat());

                count++;
            }
        }

        public class OrderItem
        {
            readonly char[] delimitador = new char[] { '?' };

            public OrderItem(char delimit)
            {
                delimitador = new char[] { delimit };
            }

            public string GetItemCantidad(string orderItem)
            {
                string[] delimitado = orderItem.Split(delimitador);
                return delimitado[0];
            }

            public string GetItemName(string orderItem)
            {
                string[] delimitado = orderItem.Split(delimitador);
                return delimitado[1];
            }

            public string GetItemPrice(string orderItem)
            {
                string[] delimitado = orderItem.Split(delimitador);
                return delimitado[2];
            }

            public string GenerateItem(string cantidad, string itemName, string price)
            {
                return cantidad + delimitador[0] + itemName + delimitador[0] + price;
            }
        }

        public class OrderTotal
        {
            readonly char[] delimitador = new char[] { '?' };

            public OrderTotal(char delimit)
            {
                delimitador = new char[] { delimit };
            }

            public string GetTotalName(string totalItem)
            {
                string[] delimitado = totalItem.Split(delimitador);
                return delimitado[0];
            }

            public string GetTotalCantidad(string totalItem)
            {
                string[] delimitado = totalItem.Split(delimitador);
                return delimitado[1];
            }

            public string GenerateTotal(string totalName, string price)
            {
                return totalName + delimitador[0] + price;
            }
        }

        #endregion

        #region Otras opciones de Impresion

        public static void ImprimirVale(Movimiento vale, decimal propina, bool reImprimir = false, bool cobrando = false, decimal pagado = 0m, decimal vuelto = 0m, decimal tasaConversion = 0, string monedaConversion = "")
        {
            using (var dc = new CajaDataContext())
            {
                var configuracion = dc.Configuracion.FirstOrDefault();
                var cajero = dc.Usuario.FirstOrDefault(s => s.UsuarioId == vale.ModificadoPorUsuarioId);

                if (configuracion == null || cajero == null) return;

                if (configuracion.UsarImpresoraEnServer)
                    ImprimirValeServer(configuracion, vale.Caja.ImpresoraVale, cajero.NombreUsuario, vale, propina, reImprimir, cobrando, pagado, vuelto, tasaConversion, monedaConversion);
                else
                    ImprimirValeRAW(configuracion, vale.Caja.ImpresoraVale, cajero.NombreUsuario, vale, propina, reImprimir, cobrando, pagado, vuelto, tasaConversion, monedaConversion);
            }
        }

        public static void ImprimirResumenVales(int turnoId, string fromVale, string toVale, string impresora, int[] tiposMovimientos)
        {
            using (var dc = new CajaDataContext())
            {
                var configuracion = dc.Configuracion.FirstOrDefault()
                    ?? throw new Exception("No está definida la configuración");

                var vales = dc.Movimiento.Where(s => s.TurnoId == turnoId && s.CajaId != null && s.EstadoRegistro != (byte)EstadoRegistro.Pendiente
                                                     && tiposMovimientos.Contains(s.TipoMovimientoId)).ToList()
                                         .Where(s => string.CompareOrdinal(s.NoVale, fromVale) >= 0 && string.CompareOrdinal(s.NoVale, toVale) <= 0)
                    .Where(s => s.MovimientoDetalle.GroupBy(q => q.ProductoId)
                                                   .Select(r => new { CantidadProducto = r.Sum(p => p.CantidadProducto) })
                                                   .Any(p => p.CantidadProducto > 0));

                foreach (var vale in vales)
                {
                    if (configuracion.UsarImpresoraEnServer)
                        ImprimirValeServer(configuracion, impresora, vale.ModificadoPorUsuario.NombreUsuario, vale, vale.Propina, false, false, 0m, 0m, 0, "");
                    else
                        ImprimirValeRAW(configuracion, impresora, vale.ModificadoPorUsuario.NombreUsuario, vale, vale.Propina, false, false, 0m, 0m, 0, "", false, false, false);
                }
            }
        }

        private static void ImprimirValeRAW(Configuracion configuracion, string tipoImpresora, string nombreCajero, Movimiento vale, decimal propina = 0m,
                                            bool reImprimir = false, bool cobrando = false, decimal pagado = 0m, decimal vuelto = 0m, decimal tasaConversion = 0,
                                            string monedaConversion = "", bool cortePapel = true, bool imprimirHora = true, bool imprimirNegativos = true)
        {
            var ticket = new CreaTicket
            {
                TipoImpresora = tipoImpresora,
                EnLote = true,
                NombreDocumento = string.Format("Caja: {0} - Vale: {1} - Cajero: {2} - {3}",
                                                   vale.Caja.Descripcion,
                                                   vale.NoVale,
                                                   nombreCajero,
                                                   vale.Documento.Trim())
            };

            //if (!reImprimir) ticket.AbreCajon();  //abre el cajon
            var prodParaImprimir = vale.MovimientoDetalle
                .Where(m => m.EstadoRegistro != (byte)EstadoRegistro.Borrado)
                .GroupBy(o => new { o.Producto, o.Precio })
                .Select(s => new
                {
                    s.Key.Producto,
                    s.Key.Precio,
                    CantidadProducto = s.Sum(p => p.CantidadProducto)
                })
                .Where(s => s.CantidadProducto != 0)
                .Where(s => imprimirNegativos || s.CantidadProducto > 0)
                .ToArray();

            if (!string.IsNullOrEmpty(configuracion.NombreCentro))
                ticket.TextoCentro(configuracion.NombreCentro);
            if (!string.IsNullOrEmpty(configuracion.Lema))
                ticket.TextoCentro(configuracion.Lema);
            ticket.TextoExtremos(vale.Documento.Trim(), "Cajero: " + nombreCajero);

            if (vale.TipoMovimiento.AlCosto)
                ticket.TextoCentro("<< " + vale.TipoMovimiento.Abreviatura + " >>");

            if (reImprimir)
                ticket.TextoCentro("<<< REIMPRESO >>>");

            ticket.LineasGuion(); // imprime una linea de guiones
            ticket.EncabezadoVenta(); // imprime encabezados
            double total = 0;
            foreach (var prod in prodParaImprimir)
            {
                ticket.AgregaArticulo(/*prod.Producto.Codigo + ' ' + */prod.Producto.Abreviatura, Convert.ToDouble(prod.CantidadProducto), Convert.ToDouble(prod.Precio), Convert.ToDouble(prod.CantidadProducto * prod.Precio)); //imprime una linea de descripcion
                total += Convert.ToDouble(prod.CantidadProducto * prod.Precio);
            }

            if (propina > 0)
            {
                //Ticket1.AgregaArticulo("--- Propina ---", 1, propina, propina); //imprime propina
                ticket.TextoExtremos(configuracion.NombreRecargo + " (" + vale.Caja.PorcientoPropina.ToString("##0.##") + "%) ---", propina.ToString("#,##0.00"));
                total += Convert.ToDouble(propina);
            }

            ticket.LineasTotales(); // imprime linea 
            ticket.AgregaTotales("A Pagar", total); // imprime linea con total

            if (vale.Caja.ImporteCobrarMultimonedaEnVale && tasaConversion != 0)
            {
                var totalConvertido = ((decimal)(total - Convert.ToDouble(vale.Descuento)) / tasaConversion).Redondear(configuracion.RedondearOtraMoneda);
                ticket.AgregaTotales("  En " + monedaConversion, Convert.ToDouble(totalConvertido)); // imprime linea con total
            }

            if (vale.Descuento > 0)
            {
                ticket.AgregaTotales("Descuento", Convert.ToDouble(vale.Descuento));
                ticket.AgregaTotales("Total", total - Convert.ToDouble(vale.Descuento)); // imprime linea con total
            }

            if (cobrando)
            {
                ticket.AgregaTotales("Pagado", Convert.ToDouble(pagado)); // imprime linea con total
                ticket.AgregaTotales("Vuelto", Convert.ToDouble(vuelto)); // imprime linea con total
            }
            ticket.LineasGuion(); // imprime una linea de guiones
            if (!string.IsNullOrEmpty(configuracion.PieVale))
                ticket.TextoCentro(configuracion.PieVale);
            //Ticket1.TextoCentro(" ");

            var fecha = imprimirHora ? vale.FechaModificado.ToString("d/MM/yyyy h:mm t") : vale.FechaModificado.ToString("d/MM/yyyy");

            ticket.TextoExtremos(configuracion.ImprimirNoValeEnTicket ? "Vale: " + vale.NoVale : string.Empty, fecha);

            if (cortePapel)
                ticket.CortaTicket(); // corta el ticket
            else
                ticket.LineasCorte();

            ticket.ImprimirLote();
        }

        private static void ImprimirValeServer(Configuracion configuracion, string tipoImpresora, string nombreCajero, Movimiento vale, decimal propina, bool reImprimir, bool cobrando, decimal pagado, decimal vuelto, decimal tasaConversion, string monedaConversion)
        {
            var ticket = new Ticket
            {
                Impresora = tipoImpresora,
                NombreDocumento = string.Format("Caja: {0} - Vale: {1} - Cajero: {2} - {3}",
                                                   vale.Caja.Descripcion,
                                                   vale.NoVale,
                                                   nombreCajero,
                                                   vale.Documento.Trim()),
                MaxChar = configuracion.CaracteresPorRenglon,
                MaxCharDescription = configuracion.CaracteresPorRenglon - 15

            };

            //if (!reImprimir) ticket.AbreCajon();  //abre el cajon
            var prodParaImprimir = vale.MovimientoDetalle
               .Where(m => m.EstadoRegistro != (byte)EstadoRegistro.Borrado)
               .GroupBy(o => new { o.Producto, o.Precio })
               .Select(s => new
               {
                   s.Key.Producto,
                   s.Key.Precio,
                   CantidadProducto = s.Sum(p => p.CantidadProducto)
               })
               .Where(s => s.CantidadProducto != 0)
               .ToArray();

            if (configuracion.LogoTicket != null)
                ticket.HeaderImage = ImagenHelper.GetImageFromBytes(configuracion.LogoTicket); //esta propiedad no es obligatoria

            if (!string.IsNullOrEmpty(configuracion.NombreCentro))
                ticket.AddHeaderLine(configuracion.NombreCentro.PadLeft((configuracion.CaracteresPorRenglon + configuracion.NombreCentro.Length) / 2)); //centrado

            if (!string.IsNullOrEmpty(configuracion.Lema))
                ticket.AddHeaderLine(configuracion.Lema.PadLeft((configuracion.CaracteresPorRenglon + configuracion.Lema.Length) / 2)); //centrado

            if (vale.TipoMovimiento.AlCosto)
            {
                var line = "<< " + vale.TipoMovimiento.Abreviatura + " >>";
                ticket.AddHeaderLine(line.PadLeft((configuracion.CaracteresPorRenglon + line.Length) / 2)); //centrado
            }

            if (reImprimir)
                ticket.AddHeaderLine("<<< REIMPRESO >>>".PadLeft((configuracion.CaracteresPorRenglon + 17) / 2)); //centrado

            var valeCajero = vale.Documento.Trim();
            valeCajero += ("Cajero: " + nombreCajero).PadLeft(configuracion.CaracteresPorRenglon - valeCajero.Length);
            ticket.AddSubHeaderLine(valeCajero); //extremos

            decimal total = 0;
            foreach (var prod in prodParaImprimir)
            {
                ticket.AddItem(prod.CantidadProducto.ToString("0"), prod.Producto.Abreviatura, (prod.CantidadProducto * prod.Precio).ToString("#,##0.00")); //imprime una linea de descripcion
                total += prod.CantidadProducto * prod.Precio;
            }

            if (propina > 0)
            {
                ticket.AddItem("", configuracion.NombreRecargo + " (" + vale.Caja.PorcientoPropina.ToString("##0.##") + "%)", propina.ToString("#,##0.00"));
                total += propina;
            }

            ticket.AddTotal("A Pagar", total.ToString("#,##0.00")); // imprime linea con total

            if (vale.Caja.ImporteCobrarMultimonedaEnVale && tasaConversion != 0)
            {
                var totalConvertido = ((total - vale.Descuento) / tasaConversion).Redondear(configuracion.RedondearOtraMoneda);
                ticket.AddTotal("  En " + monedaConversion, totalConvertido.ToString("#,##0.00")); // imprime linea con total
            }

            if (vale.Descuento > 0)
            {
                ticket.AddTotal("Descuento", vale.Descuento.ToString("#,##0.00"));
                ticket.AddTotal("Total", (total - vale.Descuento).ToString("#,##0.00")); // imprime linea con total
            }

            if (cobrando)
            {
                ticket.AddTotal("Pagado", pagado.ToString("#,##0.00")); // imprime linea con total
                ticket.AddTotal("Vuelto", vuelto.ToString("#,##0.00")); // imprime linea con total
            }

            if (!string.IsNullOrEmpty(configuracion.PieVale))
                ticket.AddFooterLine(configuracion.PieVale.PadLeft((configuracion.CaracteresPorRenglon + configuracion.PieVale.Length) / 2)); //centrado

            //ticket.AddFooterLine("".PadRight(configuracion.CaracteresPorRenglon, '-')); //agrego una linea

            var valeFecha = configuracion.ImprimirNoValeEnTicket ? "Vale: " + vale.NoVale : string.Empty;
            valeFecha += vale.FechaModificado.ToString("d/MM/yyyy h:mm t").PadLeft(configuracion.CaracteresPorRenglon - valeFecha.Length);
            ticket.AddFooterLine(valeFecha);

            ticket.PrintTicketEnHilo();
        }

        //public static void ImprimirVale(Movimiento vale)
        //{
        //    var configuracion = new CajaDataContext().Configuracion.FirstOrDefault();

        //    if (configuracion == null) return;

        //    var ticket = new CreaTicket
        //                     {
        //                         TipoImpresora = vale.Caja.ImpresoraVale, 
        //                         EnLote = true,
        //                         NombreDocumento = string.Format("Caja: {0} - Vale: {1} - Cajero: {2} - {3}",
        //                                                            vale.Caja.Descripcion,
        //                                                            vale.NoVale, 
        //                                                            vale.ModificadoPorUsuario.NombreUsuario, 
        //                                                            vale.Documento.Trim())
        //                     };

        //    var prodParaImprmir = vale.MovimientoDetalle
        //        .Where(m => m.EstadoRegistro != (byte)EstadoRegistro.Borrado)
        //        .OrderBy(o => o.FechaModificado)
        //        .Select(s => new
        //        {
        //            s.Producto,
        //            s.CantidadProducto,
        //        }).ToArray();

        //    ticket.TextoCentro(configuracion.NombreCentro);
        //    ticket.TextoCentro(configuracion.Lema); // imprime en el centro "Venta mostrador"
        //    ticket.TextoExtremos(vale.Documento.Trim(), "Cajero: " + vale.ModificadoPorUsuario.NombreUsuario);

        //    if (vale.TipoMovimiento.AlCosto)
        //        ticket.TextoCentro("<< " + vale.TipoMovimiento.Abreviatura + " >>");

        //    ticket.TextoCentro("<<< REIMPRESO >>>");
        //    ticket.LineasGuion(); // imprime una linea de guiones
        //    ticket.EncabezadoVenta(); // imprime encabezados
        //    double total = 0;
        //    foreach (var prod in prodParaImprmir)
        //    {
        //        ticket.AgregaArticulo(/*prod.Producto.Codigo + ' ' + */prod.Producto.Abreviatura, Convert.ToDouble(prod.CantidadProducto), Convert.ToDouble(prod.Producto.PrecioVenta), Convert.ToDouble(prod.CantidadProducto * prod.Producto.PrecioVenta)); //imprime una linea de descripcion
        //        total += Convert.ToDouble(prod.CantidadProducto * prod.Producto.PrecioVenta);
        //    }

        //    if (vale.Propina > 0)
        //    {
        //        //Ticket1.AgregaArticulo("--- Propina ---", 1, propina, propina); //imprime propina
        //        ticket.TextoExtremos(configuracion.NombreRecargo + " (" + vale.Caja.PorcientoPropina + "%) ---", vale.Propina.ToString("#,##0.00"));
        //        total += Convert.ToDouble(vale.Propina);
        //    }

        //    ticket.LineasTotales(); // imprime linea 
        //    ticket.AgregaTotales("A Pagar", total); // imprime linea con total

        //    if (vale.Descuento > 0)
        //    {
        //        ticket.AgregaTotales("Descuento", Convert.ToDouble(vale.Descuento));
        //        ticket.AgregaTotales("Total", total - Convert.ToDouble(vale.Descuento)); // imprime linea con total
        //    }

        //    ticket.LineasGuion(); // imprime una linea de guiones
        //    ticket.TextoCentro(configuracion.PieVale); // imprime en el centro "Venta mostrador"
        //    //Ticket1.TextoCentro(" ");
        //    ticket.TextoExtremos(configuracion.ImprimirNoValeEnTicket ? "Vale: " + vale.NoVale : string.Empty, vale.FechaModificado.ToString("d/MM/yyyy h:mm t"));

        //    ticket.CortaTicket(); // corta el ticket

        //    ticket.ImprimirLote();
        //}

        struct ProductoAImprimir
        {
            public Producto Producto { get; set; }
            public decimal Cantidad { get; set; }
            public decimal CantidadEmpaque { get; set; }
        }

        public static void ImprimirPorArea(CajaDataContext dc, Movimiento vale, bool cancelando = false)
        {
            //var ticket = new PrintHelper.CreaTicket{EnLote = true};

            var configuracion = dc.Configuracion.FirstOrDefault();

            if (configuracion == null) return;

            var prodParaImprimir = vale.MovimientoDetalle
                .Where(m => m.AreaSolicitud.ImprimeVale)
                .Where(m => (cancelando && (m.EstadoRegistro == (byte)EstadoRegistro.Activo || m.EstadoRegistro == (byte)EstadoRegistro.Modificado))
                             || (!cancelando && m.EstadoRegistro == (byte)EstadoRegistro.Pendiente))
                .OrderBy(o => o.FechaModificado)
                .GroupBy(g => new
                {
                    Area = g.AreaSolicitud,
                    g.Producto

                })
                .Select(s => new
                {
                    s.Key.Area,
                    s.Key.Producto,
                    canProd = s.Sum(c => c.CantidadProducto),
                    canLlevar = s.Sum(c => c.CantidadEmpaque)
                }).ToArray();

            if (!prodParaImprimir.Any()) return;

            foreach (var area in prodParaImprimir.Select(s => s.Area).Distinct())
            {
                var productos = prodParaImprimir.Where(s => s.Area.AreaId == area.AreaId)
                                                .Select(s => new ProductoAImprimir { Producto = s.Producto, Cantidad = s.canProd, CantidadEmpaque = s.canLlevar });

                if (configuracion.UsarImpresoraEnServer)
                    ImprimirPorAreaServer(configuracion, area, vale, productos, cancelando);
                else
                    ImprimirPorAreaRAW(configuracion, area, vale, productos, cancelando);
            }

            foreach (var prod in vale.MovimientoDetalle.Where(m => m.Area.ImprimeVale && m.EstadoRegistro == (byte)EstadoRegistro.Pendiente))
            {
                prod.EstadoRegistro = (byte)EstadoRegistro.Activo;
            }

            dc.SubmitChanges();
        }

        public static void ImprimirProductoEnArea(CajaDataContext dc, MovimientoDetalle movimientoDetalle)
        {
            var configuracion = dc.Configuracion.FirstOrDefault();

            if (configuracion == null) return;

            var productos = new List<ProductoAImprimir>
            {
                new ProductoAImprimir
                {
                    Cantidad = movimientoDetalle.CantidadProducto,
                    CantidadEmpaque = movimientoDetalle.CantidadEmpaque,
                    Producto = movimientoDetalle.Producto
                }
            };

            if (configuracion.UsarImpresoraEnServer)
                ImprimirPorAreaServer(configuracion, movimientoDetalle.AreaSolicitud, movimientoDetalle.Movimiento, productos, false, movimientoDetalle.EstadoRegistro == (byte)EstadoRegistro.Modificado);
            else
                ImprimirPorAreaRAW(configuracion, movimientoDetalle.AreaSolicitud, movimientoDetalle.Movimiento, productos, false, movimientoDetalle.EstadoRegistro == (byte)EstadoRegistro.Modificado);

            //var ticket = new PrintHelper.CreaTicket
            //{
            //    TipoImpresora = movimientoDetalle.AreaSolicitud.NombreImpresora,
            //    EnLote = true,
            //    NombreDocumento = string.Format("Caja: {0} - Vale: {1} - Area: {2} - Entregar a: {3}",
            //                                          movimientoDetalle.Movimiento.Caja.Descripcion,
            //                                          valeActual.NoVale,
            //                                          movimientoDetalle.AreaSolicitud.NombreArea,
            //                                          valeActual.Documento)
            //};

            //ticket.TextoDerecha("Caja # " + Globales.NoCaja.NoCaja + " (" + Globales.NoCaja.Descripcion + " )");
            //ticket.TextoCentro(movimientoDetalle.AreaSolicitud.NombreArea.ToUpper());
            //ticket.TextoExtremos("Entregar a:", valeActual.Documento.ToUpper());
            //if (movimientoDetalle.EstadoRegistro == (byte)EstadoRegistro.Modificado) //Se está reimprimiendo
            //    ticket.TextoCentro("<<< REIMPRESO >>>");
            //ticket.LineasGuion();
            //if (movimientoDetalle.Movimiento.Caja.PermiteLlevar)
            ////Si permite llevar imprimo una columna con la cantidad a llevar
            //{
            //    ticket.EncabezadoAreaLlevar(); // imprime encabezados
            //    ticket.AgregaArticulo(movimientoDetalle.Producto.Codigo + ' ' + movimientoDetalle.Producto.Abreviatura,
            //                            Convert.ToDouble(movimientoDetalle.CantidadProducto),
            //                            Convert.ToDouble(movimientoDetalle.CantidadEmpaque)); //imprime una linea de descripcion
            //}
            //else
            //{
            //    ticket.EncabezadoArea(); // imprime encabezados
            //    ticket.AgregaArticulo(movimientoDetalle.Producto.Codigo + ' ' + movimientoDetalle.Producto.Abreviatura,
            //                            Convert.ToDouble(movimientoDetalle.CantidadProducto)); //imprime una linea de descripcion
            //}
            //if (!String.IsNullOrEmpty(valeActual.Notas))
            //{
            //    ticket.TextoIzquierda(" ");
            //    ticket.TextoIzquierda("Nota: " + valeActual.Notas.Trim());
            //}
            //ticket.LineasGuion();
            //ticket.TextoExtremos(configuracion.ImprimirNoValeEnTicket ? "Vale: " + valeActual.NoVale : string.Empty, valeActual.FechaModificado.ToString("d/MM/yyyy h:mm t"));
            //ticket.CortaTicket(); // corta el ticket

            //ticket.ImprimirLote();
        }

        private static void ImprimirPorAreaRAW(Configuracion configuracion, Area area, Movimiento vale, IEnumerable<ProductoAImprimir> productos, bool cancelando = false, bool reimprimiendo = false)
        {
            var ticket = new CreaTicket
            {
                EnLote = true,
                TipoImpresora = area.NombreImpresora,
                NombreDocumento = string.Format("Caja: {0} - Vale: {1} - Area: {2} - Entregar a: {3}",
                                                  vale.Caja.Descripcion,
                                                  vale.NoVale,
                                                  area.NombreArea,
                                                  vale.Documento)
            };
            ticket.TextoDerecha("Caja # " + vale.Caja.NoCaja + " (" + vale.Caja.Descripcion + ")");
            ticket.TextoCentro(area.NombreArea.ToUpper());
            ticket.TextoExtremos("Entregar a:", vale.Documento.ToUpper());
            if (cancelando)
                ticket.TextoCentro("<<< CANCELADO >>>");
            if (reimprimiendo) //Se está reimprimiendo
                ticket.TextoCentro("<<< REIMPRESO >>>");
            ticket.LineasGuion();
            if (vale.Caja.PermiteLlevar)
                ticket.EncabezadoAreaLlevar(); // imprime encabezados
            else
                ticket.EncabezadoArea();

            foreach (var prod in productos)
            {
                if (vale.Caja.PermiteLlevar)
                    ticket.AgregaArticulo(prod.Producto.Codigo + ' ' + prod.Producto.Abreviatura, Convert.ToDouble(prod.Cantidad), Convert.ToDouble(prod.CantidadEmpaque));
                else
                    ticket.AgregaArticulo(prod.Producto.Codigo + ' ' + prod.Producto.Abreviatura, Convert.ToDouble(prod.Cantidad));
            }

            if (!string.IsNullOrEmpty(vale.Notas))
            {
                ticket.TextoIzquierda(" ");
                ticket.TextoIzquierda("Notas: " + vale.Notas.Trim());
            }
            ticket.LineasGuion();
            ticket.TextoExtremos(configuracion.ImprimirNoValeEnTicket ? "Vale: " + vale.NoVale : string.Empty, vale.FechaModificado.ToString("d/MM/yyyy h:mm t"));
            ticket.CortaTicket(); // corta el ticket

            ticket.ImprimirLote();
        }

        private static void ImprimirPorAreaServer(Configuracion configuracion, Area area, Movimiento vale, IEnumerable<ProductoAImprimir> productos, bool cancelando = false, bool reimprimiendo = false)
        {
            var ticket = new Ticket
            {
                Impresora = area.NombreImpresora,
                NombreDocumento = string.Format("Caja: {0} - Vale: {1} - Area: {2} - Entregar a: {3}",
                                                  vale.Caja.Descripcion,
                                                  vale.NoVale,
                                                  area.NombreArea,
                                                  vale.Documento),
                MaxChar = configuracion.CaracteresPorRenglon,
                MaxCharDescription = configuracion.CaracteresPorRenglon - (vale.Caja.PermiteLlevar ? 15 : 6)
            };

            ticket.AddHeaderLine(("Caja # " + vale.Caja.NoCaja + " (" + vale.Caja.Descripcion + ")").PadLeft(configuracion.CaracteresPorRenglon)); //a la derecha
            ticket.AddHeaderLine(area.NombreArea.ToUpper().PadLeft((configuracion.CaracteresPorRenglon + area.NombreArea.Length) / 2)); //centrado

            var line = "Entregar a: ";
            line += vale.Documento.ToUpper().PadLeft(configuracion.CaracteresPorRenglon - line.Length);
            ticket.AddSubHeaderLine(line); //en los extremos

            if (cancelando)
                ticket.AddSubHeaderLine("<<< CANCELADO >>>".PadLeft((configuracion.CaracteresPorRenglon + 17) / 2)); //centrado

            if (reimprimiendo)
                ticket.AddSubHeaderLine("<<< REIMPRESO >>>".PadLeft((configuracion.CaracteresPorRenglon + 17) / 2)); //centrado

            ticket.ItemHeader = vale.Caja.PermiteLlevar ? "CANT?PRODUCTO?LLEVAR" : "CANT?PRODUCTO?";

            foreach (var prod in productos)
                ticket.AddItem(prod.Cantidad.ToString("0"), prod.Producto.Codigo + ' ' + prod.Producto.Abreviatura,
                                vale.Caja.PermiteLlevar ? prod.CantidadEmpaque.ToString("0") : "");

            if (!string.IsNullOrEmpty(vale.Notas))
            {
                ticket.AddFooterLine("");
                ticket.AddFooterLine("Notas: " + vale.Notas.Trim());
                ticket.AddFooterLine("");
            }

            //ticket.AddFooterLine("".PadRight(configuracion.CaracteresPorRenglon, '-')); //agrego una linea
            line = configuracion.ImprimirNoValeEnTicket ? "Vale: " + vale.NoVale : string.Empty;
            line += vale.FechaModificado.ToString("d/MM/yyyy h:mm t").PadLeft(configuracion.CaracteresPorRenglon - line.Length);
            ticket.AddFooterLine(line);
            //ticket.CortaTicket(); // corta el ticket

            ticket.PrintTicketEnHilo();
        }

        #endregion
    }

    #endregion

    #region ObjectCopier
    /// <summary>
    /// Reference Article http://www.codeproject.com/KB/tips/SerializedObjectCloner.aspx
    /// Provides a method for performing a deep copy of an object.
    /// Binary Serialization is used to perform the copy.
    /// </summary>
    public static class ObjectCopier
    {
        /// <summary>
        /// Perform a deep Copy of the object.
        /// </summary>
        /// <typeparam name="T">The type of object being copied.</typeparam>
        /// <param name="source">The object instance to copy.</param>
        /// <returns>The copied object.</returns>
        public static T CloneSerializableObject<T>(this T source)
        {
            if (!typeof(T).IsSerializable)
            {
                throw new ArgumentException("The type must be serializable.", "source");
            }

            // Don't serialize a null object, simply return the default for that object
            if (source == null)
            {
                return default;
            }

            IFormatter formatter = new BinaryFormatter();
            Stream stream = new MemoryStream();
            using (stream)
            {
                formatter.Serialize(stream, source);
                stream.Seek(0, SeekOrigin.Begin);
                return (T)formatter.Deserialize(stream);
            }
        }

        /// <summary>
        /// Clones a object via shallow copy
        /// </summary>
        /// <typeparam name="T">Object Type to Clone</typeparam>
        /// <param name="obj">Object to Clone</param>
        /// <returns>New Object reference</returns>
        public static T MemberwiseClone<T>(this T obj) where T : class
        {
            if (obj == null) return null;
            MethodInfo inst = obj.GetType().GetMethod("MemberwiseClone", BindingFlags.Instance | BindingFlags.NonPublic);
            if (inst != null)
                return (T)inst.Invoke(obj, null);

            return null;
        }
    }

    #endregion

    #region Transactions

    public class TransactionHelper
    {
        public static TransactionScope CreateTransactionScope()
        {
            var transactionOptions = new TransactionOptions
            {
                IsolationLevel = System.Transactions.IsolationLevel.ReadCommitted,
                Timeout = TransactionManager.MaximumTimeout
            };
            return new TransactionScope(TransactionScopeOption.Required, transactionOptions);
        }

        public static void OverrideMaximumTimeout(double minutes)
        {
            //TransactionScope inherits a *maximum* timeout from Machine.config.  There's no way to override it from
            //code unless you use reflection.  Hence this code!
            //TransactionManager._cachedMaxTimeout
            var type = typeof(TransactionManager);
            var cachedMaxTimeout = type.GetField("_cachedMaxTimeout", BindingFlags.NonPublic | BindingFlags.Static);
            cachedMaxTimeout.SetValue(null, true);

            //TransactionManager._maximumTimeout
            var maximumTimeout = type.GetField("_maximumTimeout", BindingFlags.NonPublic | BindingFlags.Static);
            maximumTimeout.SetValue(null, TimeSpan.FromMinutes(minutes));

            //MessageBox.Show(string.Format("DEBUG SUCCESS!!  Maximum Timeout for transactions is '{0}'", TransactionManager.MaximumTimeout.ToString()));
        }
    }

    #endregion

    //    #region RuntimePolicyHelper

    //    public static class RuntimePolicyHelper
    //    {
    //        public static bool LegacyV2RuntimeEnabledSuccessfully { get; private set; }

    //        static RuntimePolicyHelper()
    //        {
    //            var clrRuntimeInfo = (ICLRRuntimeInfo)RuntimeEnvironment.GetRuntimeInterfaceAsObject(Guid.Empty, typeof(ICLRRuntimeInfo).GUID);
    //            try
    //            {
    //                clrRuntimeInfo.BindAsLegacyV2Runtime();
    //                LegacyV2RuntimeEnabledSuccessfully = true;
    //            }
    //            catch (COMException)
    //            {
    //                // This occurs with an HRESULT meaning 
    //                // "A different runtime was already bound to the legacy CLR version 2 activation policy."
    //                LegacyV2RuntimeEnabledSuccessfully = false;
    //            }
    //        }

    //        [ComImport]
    //        [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    //        [Guid("BD39D1D2-BA2F-486A-89B0-B4B0CB466891")]
    //        private interface ICLRRuntimeInfo
    //        {
    //            void xGetVersionString();
    //            void xGetRuntimeDirectory();
    //            void xIsLoaded();
    //            void xIsLoadable();
    //            void xLoadErrorString();
    //            void xLoadLibrary();
    //            void xGetProcAddress();
    //            void xGetInterface();
    //            void xSetDefaultStartupFlags();
    //            void xGetDefaultStartupFlags();

    //            [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
    //            void BindAsLegacyV2Runtime();
    //        }
    //    }
    //#endregion
}
