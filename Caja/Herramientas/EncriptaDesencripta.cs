using CajaComun;
using CajaComun.Datos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
//using Microsoft.SqlServer.Management.Common;
//using Microsoft.SqlServer.Management.Smo;

namespace Caja.Herramientas
{
    public class EncriptaDesencripta
    {
        public class RespuestaActualizacion
        {
            public TipoResultado tipoResultado;
            //public string[] sistemasActualizados;
            public string nombreScript;
            public List<string> tablasActualizadas;
            public TipoFichero TipoFichero;
            public string mensaje;
            public string[][] estadoScripts;
        }

        public class RespuestaEncryptacionActulizaciones
        {
            public TipoResultado tipoResultado;
            public byte[] binEncryptacion;
            public TipoFichero tipoFichero;
            public string mensaje;
        }

        public enum TipoResultado
        {
            Correcto, Error
        }

        public enum TipoFichero
        {
            Simple, Multiple, Incorrecto
        }

        public static RespuestaEncryptacionActulizaciones GenerarFicheroSqlEncriptado(string archivo, string directorioTemporalSalvas,
                                                         string llaveSeguridad, string ficheroOriginal)
        {
            if (archivo.Substring(archivo.Length - 4, 4) != ".sql")
            {
                var respuesta = new RespuestaEncryptacionActulizaciones()
                {
                    tipoResultado = TipoResultado.Error,
                    tipoFichero = TipoFichero.Simple,
                    mensaje = @"El tipo del archivo a procesar no es correcto."

                };
                return respuesta;

            }

            if (!Directory.Exists(directorioTemporalSalvas))
                Directory.CreateDirectory(directorioTemporalSalvas);

            var uploadedFile = Path.Combine(directorioTemporalSalvas, archivo);

            if (File.Exists(uploadedFile))
                File.Delete(uploadedFile);
            File.Copy(ficheroOriginal, uploadedFile);
            archivo = archivo.Substring(0, archivo.Length - 4);

            var direccionFicheroSqlEncriptado = archivo + ".egds";
            var directorioFinal = Path.Combine(Path.GetDirectoryName(ficheroOriginal), archivo + ".egds");
            SalvarFicheroSqlEncriptado(uploadedFile, direccionFicheroSqlEncriptado, llaveSeguridad, directorioFinal);
            var bin = File.ReadAllBytes(directorioFinal);
            var respuestaA = new RespuestaEncryptacionActulizaciones()
            {
                tipoResultado = TipoResultado.Correcto,
                tipoFichero = TipoFichero.Simple,
                binEncryptacion = bin,
                mensaje = @"Encriptación de actualizacion realizada con éxito."

            };
            File.Delete(direccionFicheroSqlEncriptado);
            return respuestaA;

        }

        private static void SalvarFicheroSqlEncriptado(string direccionFicheroSql, string direccionFicheroSalva,
                                                       string llaveSeguridad, string directorioFinal)
        {

            var datosSqlPLano = File.ReadAllLines(direccionFicheroSql);
            var datosSqlEcriptados = new string[datosSqlPLano.Length + 1];

            for (int i = 0; i < datosSqlPLano.Length; i++)
            {
                datosSqlEcriptados[i] = SalvaRestauraSeguridad.TDESCypher(datosSqlPLano[i], llaveSeguridad);
            }

            var hashSeguridad = SalvaRestauraSeguridad.Hassher(string.Join("\n", datosSqlEcriptados, 0, datosSqlEcriptados.Length - 1));
            datosSqlEcriptados[datosSqlEcriptados.Length - 1] = hashSeguridad;
            var camino = AppHelper.DevolverCaminoDocumentosComunes();
            direccionFicheroSalva = Path.Combine(camino, direccionFicheroSalva);
            File.WriteAllLines(direccionFicheroSalva, datosSqlEcriptados);
            //Si exite el ficchero loo borro

            if (File.Exists(directorioFinal))
                File.Delete(directorioFinal);
            File.Copy(direccionFicheroSalva, directorioFinal);

        }

        public static RespuestaActualizacion EjecutarActualizacion(string archivo, string llaveSeguridad, string directorioOriginal)
        {
            var camino = AppHelper.DevolverCaminoDocumentosComunes() + "\\_" + Guid.NewGuid();
            var directorioTemporalSalvas = Path.Combine(camino, "");

            try
            {
                if (Path.GetExtension(archivo) == ".egds")
                {
                    var uploadedFile = Path.Combine(directorioTemporalSalvas, archivo);

                    if (!Directory.Exists(directorioTemporalSalvas))
                        Directory.CreateDirectory(directorioTemporalSalvas);

                    if (File.Exists(uploadedFile))
                        File.Delete(uploadedFile);

                    File.Copy(directorioOriginal, uploadedFile);
                    archivo = archivo.Substring(0, archivo.Length - 5);
                    var direccionFicheroSqlPlano = Path.Combine(directorioTemporalSalvas, archivo + ".sql");
                    SalvarFicheroSqlPlano(direccionFicheroSqlPlano, uploadedFile, llaveSeguridad);
                    var respuestaActulizacion = EjecutarActualizacion(direccionFicheroSqlPlano, uploadedFile, llaveSeguridad, true);

                    return respuestaActulizacion;
                }

                if (Path.GetExtension(archivo) == ".pegds")
                {
                    var resultado = new RespuestaActualizacion();
                    var uploadedFile = Path.Combine(directorioTemporalSalvas, archivo);

                    if (!Directory.Exists(directorioTemporalSalvas))
                        Directory.CreateDirectory(directorioTemporalSalvas);

                    if (File.Exists(uploadedFile))
                        File.Delete(uploadedFile);

                    File.Copy(directorioOriginal, uploadedFile);
                    //var zip = Ionic.Utils.Zip.ZipFile.Read(uploadedFile);
                    var zip = DevExpress.Compression.ZipArchive.Read(uploadedFile);
                    ////borrar todos los que vienen en el compactado antes de descompactar.
                    //var borrarTodos = string.Empty;
                    //foreach (var ficherosEncriptados in zip)
                    //{
                    //    borrarTodos = Path.Combine(directorioTemporalSalvas, ficherosEncriptados.FileName);
                    //    File.Delete(borrarTodos);
                    //}

                    //zip.ExtractAll(directorioTemporalSalvas);
                    zip.Extract(directorioTemporalSalvas);

                    //File.Delete(zip.Name);
                    File.Delete(zip.FileName);

                    var nombresArchivosRestaurarDesordenado = Directory.GetFiles(directorioTemporalSalvas);
                    var nombresArchivosRestaurar = new SortedList<int, string>();

                    foreach (var nombre in nombresArchivosRestaurarDesordenado)
                    {
                        var soloNombre = nombre.Split('\\').Last();

                        int orderKey;
                        int.TryParse(soloNombre.Split('_').First(), out orderKey);
                        if (orderKey == 0)
                            return new RespuestaActualizacion
                            {
                                TipoFichero = TipoFichero.Incorrecto,
                                mensaje = "Error en nombre de script, valor: " + soloNombre,
                                tipoResultado = TipoResultado.Error
                            };

                        nombresArchivosRestaurar.Add(orderKey, nombre);
                    }

                    resultado.estadoScripts = new string[nombresArchivosRestaurar.Count()][];
                    resultado.tablasActualizadas = new List<string>();
                    var estadoPtr = 0;
                    for (var i = nombresArchivosRestaurar.First().Key; i <= nombresArchivosRestaurar.Last().Key; i++)
                    {
                        RespuestaActualizacion respuesta;

                        try
                        {
                            var sqlPlano = DevolverFicheroSqlPlano(nombresArchivosRestaurar[i], llaveSeguridad);
                            respuesta = EjecutarSqlPlano(sqlPlano, nombresArchivosRestaurar[i].Split('\\').Last());
                        }
                        catch (Exception e)
                        {
                            return new RespuestaActualizacion
                            {
                                TipoFichero = TipoFichero.Incorrecto,
                                mensaje = "Ocurrió una excepción en el proceso de actualizacion. Detalles: " + e.Message + " detected on script: " + nombresArchivosRestaurar[i].Split('\\').Last(),
                                tipoResultado = TipoResultado.Error
                            };
                        }
                        finally
                        {
                            File.Delete(nombresArchivosRestaurar[i]);
                        }

                        resultado.estadoScripts[estadoPtr++] = new[]
                                                          {
                                                             respuesta.nombreScript,
                                                             respuesta.tipoResultado.ToString(),
                                                             respuesta.mensaje
                                                         };
                    }

                    resultado.mensaje = @"-----------------------------------------------------------------------------------------" + "\r" + "\n";

                    foreach (var estadoScript in resultado.estadoScripts)
                    {
                        if (estadoScript[1].ToLower() != TipoResultado.Correcto.ToString().ToLower())
                            resultado.mensaje += @"Fichero: " + estadoScript[0] + ",  Ejecución: " + estadoScript[1] + ", Actualización: " + estadoScript[2] + "\r" + "\n";
                        else
                            resultado.mensaje += @"Fichero: " + estadoScript[0] + ",  Ejecución: " + estadoScript[1] + ", Actualización: " + estadoScript[2] + "\r" + "\n";
                    }

                    resultado.mensaje += @"-----------------------------------------------------------------------------------------";
                    resultado.TipoFichero = TipoFichero.Multiple;
                    return resultado;
                }

                return new RespuestaActualizacion
                {
                    TipoFichero = TipoFichero.Incorrecto,
                    mensaje = "El tipo del fichero no es el correcto",
                    tipoResultado = TipoResultado.Error
                };
            }
            finally
            {
                if (Directory.Exists(directorioTemporalSalvas))
                    Directory.Delete(directorioTemporalSalvas, true);
            }
        }

        public static RespuestaActualizacion EjecutarSqlPlano(string[] sqlText, string nombreScript)
        {
            if (!sqlText[0].StartsWith("--"))
            {
                return new RespuestaActualizacion { tipoResultado = TipoResultado.Error, mensaje = "Cabecera no encontrada.", TipoFichero = TipoFichero.Simple, nombreScript = nombreScript };
            }

            var cabeceraActualizacion = sqlText[0].TrimStart('-').Split(';');

            int result;

            if (cabeceraActualizacion.Count() != 3 || !(int.TryParse(cabeceraActualizacion[0], out result) || cabeceraActualizacion[0] == "*"))
            {
                return new RespuestaActualizacion { tipoResultado = TipoResultado.Error, mensaje = "Cabecera incorrecta.", TipoFichero = TipoFichero.Simple, nombreScript = nombreScript };
            }
            using (var contexto = new CajaDataContext())
            {

                var actualizacionConsec = 0;
                if (contexto.Actualizacion.Count() != 0)
                    actualizacionConsec = contexto.Actualizacion.Max(a => a.NumeroActualizacion);

                if (cabeceraActualizacion[0] != "*")
                {
                    if (int.Parse(cabeceraActualizacion[0]) != actualizacionConsec + 1)
                    {
                        return new RespuestaActualizacion { tipoResultado = TipoResultado.Error, mensaje = "Sequencia incorrecta.", TipoFichero = TipoFichero.Simple, nombreScript = nombreScript };
                    }
                }

                EjecutarSql(string.Join("\n", sqlText), nombreScript, cabeceraActualizacion[2].Replace(" ", "").Split(','));

                if (cabeceraActualizacion[0] != "*")
                {

                    var actualizacionLog = new Actualizacion
                    {
                        NumeroActualizacion = int.Parse(cabeceraActualizacion[0]),
                        NombreFicheroActualizacion = nombreScript,
                        Descripcion = cabeceraActualizacion[1]
                    };

                    try
                    {
                        contexto.Actualizacion.InsertOnSubmit(actualizacionLog);
                        contexto.SubmitChanges();
                    }
                    finally
                    {
                    }
                }
            }

            return new RespuestaActualizacion
            {
                TipoFichero = TipoFichero.Simple,
                mensaje = "Actualización realizada con éxito.",
                tablasActualizadas = cabeceraActualizacion[2].Split(',').ToList(),
                tipoResultado = TipoResultado.Correcto,
                nombreScript = nombreScript
            };
        }

        public static RespuestaActualizacion EjecutarActualizacion(string archivo, string directorioTemporalSalvas, string llaveSeguridad, bool asi)
        {
            var sqlPlano = File.ReadAllLines(archivo, Encoding.UTF8);
            var reader = new StreamReader(archivo);
            var s = reader.ReadToEnd();
            reader.Close();

            if (!sqlPlano[0].StartsWith("--"))
            {
                return new RespuestaActualizacion { tipoResultado = TipoResultado.Error, mensaje = "Cabecera no encontrada.", TipoFichero = TipoFichero.Simple, nombreScript = archivo.Split('\\').Last() };
            }

            var cabeceraActualizacion = sqlPlano[0].TrimStart('-').Split(';');

            int result;

            if (cabeceraActualizacion.Count() != 3 || !(int.TryParse(cabeceraActualizacion[0], out result) || cabeceraActualizacion[0] == "*"))
            {
                return new RespuestaActualizacion { tipoResultado = TipoResultado.Error, mensaje = "Cabecera incorrecta.", TipoFichero = TipoFichero.Simple, nombreScript = archivo.Split('\\').Last() };
            }

            using (var contexto = new CajaDataContext())
            {
                var actualizacionConsec = 0;
                if (contexto.Actualizacion.Count() != 0)
                    actualizacionConsec = contexto.Actualizacion.Max(a => a.NumeroActualizacion);

                if (cabeceraActualizacion[0] != "*")
                {
                    if (int.Parse(cabeceraActualizacion[0]) != actualizacionConsec + 1)
                    {
                        return new RespuestaActualizacion { tipoResultado = TipoResultado.Error, mensaje = "Secuencia incorrecta.", TipoFichero = TipoFichero.Simple, nombreScript = archivo.Split('\\').Last() };
                    }
                }

                //EjecutarSql(string.Join("\n", sqlPlano), archivo.Split('\\').Last(), cabeceraActualizacion[2].Replace(" ", "").Split(','));
                EjecutarSql(s, archivo.Split('\\').Last(), cabeceraActualizacion[2].Replace(" ", "").Split(','));

                if (cabeceraActualizacion[0] != "*")
                {

                    var actualizacionLog = new Actualizacion()
                    {
                        NumeroActualizacion = int.Parse(cabeceraActualizacion[0]),
                        NombreFicheroActualizacion = archivo.Split('\\').Last(),
                        Descripcion = cabeceraActualizacion[1]
                    };
                    try
                    {
                        contexto.Actualizacion.InsertOnSubmit(actualizacionLog);
                        contexto.SubmitChanges();

                    }
                    finally
                    {
                    }
                }
            }

            return new RespuestaActualizacion
            {
                TipoFichero = TipoFichero.Simple,
                mensaje = "Actualización realizada con éxito.",
                tablasActualizadas = cabeceraActualizacion[2].Split(',').ToList(),
                tipoResultado = TipoResultado.Correcto,
                nombreScript = archivo.Split('\\').Last()
            };
        }

        /// <summary>
        /// Ejecuta el contenido sql previamente cargado de un fichero
        /// </summary>
        public static void EjecutarSql(string sqlConsulta, string nombreScript, string[] tablasInvolucradas)
        {
            if (!ViolacionTabla.ExisteViolacionSistemaCompleto())
            {
                using (var connection = new SqlConnection(DataHelper.ObtenerCadenaConexion()))
                {
                    connection.Open();

                    var cmd = connection.CreateCommand();

                    // Start a local transaction.
                    var transaction = connection.BeginTransaction();

                    // Must assign both transaction object and connection 
                    // to Command object for a pending local transaction
                    cmd.Connection = connection;
                    cmd.Transaction = transaction;

                    cmd.CommandText = sqlConsulta.ReplaceWholeWord("go", "", RegexOptions.IgnoreCase);

                    try
                    {
                        SeguridadTabla.BloquearTabla(tablasInvolucradas);

                        cmd.ExecuteNonQuery();

                        transaction.Commit();
                    }
                    catch (Exception batchEx)
                    {
                        var errorText = string.Empty;

                        if (batchEx.InnerException != null)
                            errorText = batchEx.InnerException.Message + " detected on script: " + nombreScript;
                        else
                            errorText = batchEx.Message + " detected on script: " + nombreScript;

                        // Attempt to roll back the transaction. 
                        try
                        {
                            transaction.Rollback();
                        }
                        catch (Exception ex2)
                        {
                            // This catch block will handle any errors that may have occurred 
                            // on the server that would cause the rollback to fail, such as 
                            // a closed connection.
                            errorText += string.Format("\nRollback Exception Type: {0} \nMessage: {1}", ex2.GetType(), ex2.Message);
                        }

                        throw new Exception(errorText);
                    }
                    finally
                    {
                        SeguridadTabla.DesbloquearTabla(tablasInvolucradas);

                        if (connection.State == ConnectionState.Open)
                            connection.Close();

                        cmd.Dispose();

                        connection.Dispose();

                        //SqlConnection.ClearAllPools();
                    }
                }

                //USANDO EL DATACONTEXT
                //using (var dc = new CajaDataContext())
                //{
                //    try
                //    {
                //        dc.ExecuteCommand(sqlConsulta.Replace("GO", ""));

                //        SeguridadTabla.PonerSeguridad(tablasInvolucradas);
                //    }
                //    catch (Exception batchEx)
                //    {
                //        if (batchEx.InnerException != null)
                //        {
                //            throw new Exception(batchEx.InnerException.Message + " detected on script: " + nombreScript);
                //        }
                //        throw new Exception(batchEx.Message + " detected on script: " + nombreScript);
                //    }
                //}

                //USANDO SMO
                //using (var conn = new SqlConnection(DataHelper.ObtenerCadenaConexion()))
                //{
                //    var server = new Server(new ServerConnection(conn));
                //    server.ConnectionContext.BeginTransaction();
                //    try
                //    {
                //        server.ConnectionContext.ExecuteNonQuery(sqlConsulta);
                //        server.ConnectionContext.CommitTransaction();

                //        SeguridadTabla.PonerSeguridad(tablasInvolucradas);
                //    }
                //    catch (Exception batchEx)
                //    {
                //        server.ConnectionContext.RollBackTransaction();
                //        if (batchEx.InnerException != null)
                //        {
                //            throw new Exception(batchEx.InnerException.Message + " detected on script: " + nombreScript);
                //        }
                //        else
                //        {
                //            throw new Exception(batchEx.Message + " detected on script: " + nombreScript);
                //        }

                //    }
                //}
            }
        }

        private static string[] DevolverFicheroSqlPlano(string direccionFicheroSalva, string llaveSeguridad)
        {
            var datosSqlEncriptados = File.ReadAllLines(direccionFicheroSalva);

            var datosSqlPlanos = new string[datosSqlEncriptados.Length - 1];

            var hashSeguridadFichero = datosSqlEncriptados.Last();

            var joined = string.Join("\n", datosSqlEncriptados, 0, datosSqlEncriptados.Length - 1);

            var hashSeguridadDAtos = SalvaRestauraSeguridad.Hassher(joined);

            if (hashSeguridadFichero != hashSeguridadDAtos)
            {
                throw new CajaException("Error de violación de seguridad en el fichero");
            }

            for (var i = 0; i < datosSqlPlanos.Length; i++)
            {
                datosSqlPlanos[i] = SalvaRestauraSeguridad.TDESDCypher(datosSqlEncriptados[i], llaveSeguridad);
            }

            return datosSqlPlanos;
        }

        /// <summary>
        /// Salva un fichero de sql plano a partir de uno encriptado con la herramienta para desarrolladores de ZeusArtex
        /// </summary>
        /// <param name="direccionFicheroSql"></param>
        /// <param name="direccionFicheroSalva"></param>
        /// <param name="llaveSeguridad"></param>
        private static void SalvarFicheroSqlPlano(string direccionFicheroSql, string direccionFicheroSalva,
                                                  string llaveSeguridad)
        {
            var datosSqlEncriptados = File.ReadAllLines(direccionFicheroSalva);
            var datosSqlPlanos = new string[datosSqlEncriptados.Length - 1];
            var hashSeguridadFichero = datosSqlEncriptados.Last();
            var joined = string.Join("\n", datosSqlEncriptados, 0, datosSqlEncriptados.Length - 1);
            var hashSeguridadDAtos = SalvaRestauraSeguridad.Hassher(joined);

            if (hashSeguridadFichero != hashSeguridadDAtos)
            {
                throw new CajaException("Error de violacion de seguridad en el fichero a cargar");
            }
            for (int i = 0; i < datosSqlPlanos.Length; i++)
            {
                datosSqlPlanos[i] = SalvaRestauraSeguridad.TDESDCypher(datosSqlEncriptados[i], llaveSeguridad);
            }

            File.WriteAllLines(direccionFicheroSql, datosSqlPlanos);
        }

        //#endregion
        #region SalvaRestaura Seguridad
        public class SalvaRestauraSeguridad
        {
            /// <summary>
            /// Metodo para crear Hash de seguridad de los contenidos del fichero
            /// </summary>
            /// <param name="content">Contenido a cifrar</param>
            /// <returns>Contenido cifrado</returns>
            public static string Hassher(string content)
            {
                using (var md5Hasher = MD5.Create())
                {
                    var data = md5Hasher.ComputeHash(Encoding.Default.GetBytes(content));
                    var builder = new StringBuilder();

                    for (var i = 0; i < data.Length; i++)
                    {
                        builder.Append(data[i].ToString("x2"));
                    }

                    return builder.ToString();
                }
            }

            /// <summary>
            /// Metodo para encryptar texto usando el algoritmo TDES
            /// </summary>
            /// <param name="text">El texto a ser cifrado</param>
            /// <param name="key">Llave para cifrar</param>
            /// <returns></returns>
            public static string TDESCypher(string text, string key)
            {
                //arreglo de bytes donde guardaremos la llave
                byte[] keyArray;
                //arreglo de bytes donde guardaremos el texto a encriptar
                byte[] Arreglo_a_Cifrar = Encoding.UTF8.GetBytes(text);

                //se utilizan las clases de encriptación del algoritmo MD5
                MD5CryptoServiceProvider hashmd5 = new MD5CryptoServiceProvider();
                //se guarda el hash de la llave
                keyArray = hashmd5.ComputeHash(Encoding.UTF8.GetBytes(key));

                hashmd5.Clear();

                //Algoritmo TDES
                TripleDESCryptoServiceProvider tdes = new TripleDESCryptoServiceProvider();

                tdes.Key = keyArray;
                tdes.Mode = CipherMode.ECB;
                tdes.Padding = PaddingMode.PKCS7;

                //se empieza con la transformación de la cadena
                ICryptoTransform cTransform = tdes.CreateEncryptor();

                //arreglo de bytes donde se guarda la cadena cifrada
                byte[] ArrayResultado = cTransform.TransformFinalBlock(Arreglo_a_Cifrar, 0, Arreglo_a_Cifrar.Length);

                tdes.Clear();

                //se regresa el resultado en forma de una cadena
                return Convert.ToBase64String(ArrayResultado, 0, ArrayResultado.Length);
            }


            public static string TDESDCypher(string text, string key)
            {
                byte[] keyArray;
                //convierte el texto en una secuencia de bytes
                byte[] Array_a_Descifrar = Convert.FromBase64String(text);

                //MD5 de la llave
                MD5CryptoServiceProvider hashmd5 = new MD5CryptoServiceProvider();

                keyArray = hashmd5.ComputeHash(Encoding.UTF8.GetBytes(key));

                hashmd5.Clear();

                TripleDESCryptoServiceProvider tdes = new TripleDESCryptoServiceProvider();

                tdes.Key = keyArray;
                tdes.Mode = CipherMode.ECB;
                tdes.Padding = PaddingMode.PKCS7;

                ICryptoTransform cTransform = tdes.CreateDecryptor();

                byte[] resultArray = cTransform.TransformFinalBlock(Array_a_Descifrar, 0, Array_a_Descifrar.Length);
                tdes.Clear();
                //se regresa en forma de cadena
                return Encoding.UTF8.GetString(resultArray);
            }

            #region proceso compresion y descompresion

            protected static Stream GetCompressionStream(Stream baseStream, CompressionMode mode)
            {
                // Create the stream variable that will perform compression/decompression
                // Return a GZip stream
                //if (CompressionType == "gzip")

                // Return a Deflate stream
                /*else if (CompressionType == "deflate")
                    zip = new DeflateStream(baseStream, mode, true);
                // Otherwise, return the base stream and data will simply be filtered through
                else
                    zip = new ZeroCompressionStream(baseStream, true);*/
                // Return the compression stream

                return new GZipStream(baseStream, mode, true);
            }

            public static long Compress(Stream input, Stream output)
            {

                // Create a buffer to transfer the data

                var buffer = new byte[1024];

                long totalBytes = 0;

                // Get the stream that will perform the decompression

                using (var zip = GetCompressionStream(output, CompressionMode.Compress))
                {

                    // Use the buffer to move data to the compression stream until complete

                    int bytesRead;

                    while ((bytesRead = input.Read(buffer, 0, buffer.Length)) > 0)
                    {
                        totalBytes += bytesRead;
                        zip.Write(buffer, 0, bytesRead);
                    }
                    // Close the compression stream
                    zip.Close();
                }

                // Return the total number of bytes of compressed data

                return totalBytes;
            }

            public static long Decompress(Stream input, Stream output)
            {
                // Create a buffer to transfer the data
                var buffer = new byte[1024];
                long totalBytes = 0;

                // Get the stream that will perform the decompression
                using (var zip = GetCompressionStream(input, CompressionMode.Decompress))
                {
                    // Use the buffer to move data to the compression stream until complete
                    int bytesRead;
                    while ((bytesRead = zip.Read(buffer, 0, buffer.Length)) > 0)
                    {
                        totalBytes += bytesRead;
                        output.Write(buffer, 0, bytesRead);
                    }
                    // Close the compression stream
                    zip.Close();
                }
                // Returns the total number of bytes of decompressed data
                return totalBytes;
            }

            public static byte[] Compress(byte[] data)
            {
                byte[] final;

                // Create a stream to hold the output
                using (MemoryStream output = new MemoryStream(), input = new MemoryStream(data))
                {
                    // Process the compression
                    Compress(input, output);

                    // Get the resultant data
                    final = output.ToArray();

                    // Close the underlying streams
                    input.Close();
                    output.Close();
                }

                // Convert the output stream to a byte array
                return final;
            }

            public static byte[] Decompress(byte[] gzipData)
            {
                byte[] final;

                // Create a stream to hold the output
                using (MemoryStream output = new MemoryStream(), input = new MemoryStream(gzipData))
                {
                    // Process the compression
                    Decompress(input, output);

                    // Get the resultant data
                    final = output.ToArray();

                    // Close the underlying streams
                    input.Close();
                    output.Close();
                }

                // Convert the output stream to a byte array
                return final;
            }
            #endregion
        }
        #endregion
    }
}
