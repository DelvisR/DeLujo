using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using CajaComun;
using CajaComun.Datos;
//using Ionic.Utils.Zip;
using DevExpress.Compression;


namespace Caja.Herramientas
{
    public class ImportarExportar
    {
        #region SalvaNomencladores
        public static void ExportarNomenclador(int nomenclador, string caminoExporta)
        {
            var dc = new CajaDataContext();
            var tablas = dc.TablaDependencia.Where(w => w.TablaID == nomenclador).Select(s=> s.TablaSistemaDependencia.Tabla).ToList();
            var tablaOrigen=dc.TablaDependencia.Where(w => w.TablaID == nomenclador).Select(s=> s.TablaSistema.Tabla).ToList();
            tablas.AddRange(tablaOrigen);
            var tablaExporta = tablas.ToArray();
            var directorioTemporal = AppHelper.DevolverCaminoDocumentosComunes() + @"\" +GlobalesComunes.UsuarioActual.NombreUsuario  + "_" + Guid.NewGuid()+ @"\";
            //byte[] binaryInfo;
            string caminoFichero;
             try
             {
                 var tipo = Enumerado.StringValue("CajaComun.ExportarImportar", nomenclador.ToString());
                 caminoFichero = ObtenerFicheroSalva(tipo, directorioTemporal, tablaExporta, false);
                 //binaryInfo = File.ReadAllBytes(caminoFichero);
                 var ficheroExporta = tipo + "_" + DateTime.Now.ToString("dd_MM_yyyy") + ".zip";
                 if (File.Exists(caminoExporta + @"\" + ficheroExporta))
                 {
                     File.Delete(caminoExporta + @"\" + ficheroExporta);
                 }
                 File.Copy(caminoFichero, caminoExporta + @"\" + ficheroExporta);
            }
             finally
             {
                 EliminarArchivosTemporales(directorioTemporal);
             }
               
             //Response  .Clear();
             //Response.ContentType = "application/octet-stream";
             //Response.AddHeader("content-disposition", "attachment; filename=" + caminoFichero.Split('\\').Last());
             //Response.BinaryWrite(binaryInfo);
             //Response.Flush();
             //Response.End();
        }
        /// <summary>
        /// Exporta ficheros de nomencladores, aplicandole un algoritmo de seguridad
        /// Autor: Jose Alexis Hndez, jaricardo@artex.cu
        /// </summary>
        /// <param name="tipo">Tipo fichero a salvar, se usa para generar el formato del nombre del fichero</param>
        /// <param name="directorioTemporalSalvas">La direccion del directorio de salvas temporales, se crea si no existe, se usa como area de intercambio para generar el fichero final a salvar y luego se eliminia</param>
        /// <param name="nombresFicherosSalvar">Los nombres de las tablas de nomencladores salvar </param>
        /// <returns>Devuelve una secuencia binaria que representa un fichero comprimido con todos los datos de los ficheros exportados</returns>
        public static string ObtenerFicheroSalva(string  tipo, string directorioTemporalSalvas, string[] nombresFicherosSalvar, bool sistemaExternoB)
        {
            if (nombresFicherosSalvar.Any(s => Globales.EstaViolada))
            {
                return "";
            }

            if (!Directory.Exists(directorioTemporalSalvas))
            {
                Directory.CreateDirectory(directorioTemporalSalvas);
                //Directory.Delete(directorioTemporalSalvas);
            }
            
            foreach (var nombreFichero in nombresFicherosSalvar)
            {
                SalvarFicheroTabla(nombreFichero, directorioTemporalSalvas, sistemaExternoB);
            }
            var infoFichero = GenerarFicheroComprimidoSalvar(tipo, directorioTemporalSalvas);

            DataHelper.EscribirBitacora(OperacionesDatos.Adicionar, "Realizó una Exportación de [" + tipo.ToUpper() + "]");

            return infoFichero.FullName;
        }
        /// <summary>
        /// Salva un fichero con el contenido de una tabla
        /// Autor: Jose Alexis Hndez, jaricardo@artex.cu
        /// </summary>
        /// <param name="nombreTabla">Nombre de la tabla a salvar</param>
        /// <param name="caminoFichero">Direccion para almacenar el fichero</param>
        private static void SalvarFicheroTabla(String nombreTabla, string caminoFichero, bool sistemaExterno)
        {
            using (var contexto = new SqlConnection(DataHelper.ObtenerCadenaConexion()))
            {
                contexto.Open();

                //using (var comandoContar = new SqlCommand("SELECT COUNT(*) FROM " + nombreTabla, contexto))
                //{
                    //var cantRows = (int)comandoContar.ExecuteScalar();

                    var sqlText = "SELECT * FROM " + nombreTabla;

                    using (var comando = new SqlCommand(sqlText, contexto))
                    {
                        using (var tabla = new DataTable(nombreTabla))
                        {
                            using (var lector = comando.ExecuteReader())
                            {
                                tabla.Load(lector);
                                tabla.TableName = nombreTabla;

                                using (var datosTabla = new StringWriter())
                                {
                                    tabla.WriteXml(datosTabla, XmlWriteMode.WriteSchema);
                                    var datosCifrados = "";
                                    if (!sistemaExterno)
                                    {
                                        datosCifrados = ComprimirTexto(datosTabla.ToString());
                                        File.WriteAllText(caminoFichero + nombreTabla, datosCifrados, Encoding.UTF8);
                                    }
                                    else
                                    {
                                        datosCifrados = EncriptarSystemasExternos(datosTabla.ToString(), "key");
                                        File.WriteAllText(caminoFichero + nombreTabla, datosCifrados);
                                    }


                                    datosTabla.Close();
                                    datosTabla.Flush();
                                }
                                lector.Close();
                            }
                        }
                    }
                //}
                contexto.Close();
            }
        }
        /// <summary>
        /// Genera el fichero la informacion del fichero para que descargue el cliente
        /// Autor: Jose Alexis Hndez, jaricardo@artex.cu
        /// </summary>
        /// <param name="tipo">El tipo de salva a realizar</param>
        /// <param name="directorioTemporalSalvas">Direccion del directorio temporal de salvas</param>
        /// <returns>Devuelve la informacion del fichero de salva creado</returns>
        private static FileInfo GenerarFicheroComprimidoSalvar(string  tipo, string directorioTemporalSalvas)
        {
            var archivoZipInfo = directorioTemporalSalvas + tipo.ToUpper() + "_" + DateTime.Now.ToString("dd_MM_yyyy") + ".zip";

            //using (var zip = new ZipFile(archivoZipInfo))
            using (var zip = new ZipArchive())
            {
                //zip.AddDirectory(directorioTemporalSalvas, "");
                zip.AddDirectory(directorioTemporalSalvas,"/");
                //zip.TrimVolumeFromFullyQualifiedPaths = true;
                //zip.Save();
                zip.Save(archivoZipInfo);

                var nuevoArchivoSalva = new FileInfo(archivoZipInfo);

                return nuevoArchivoSalva;
            }
        }
       
        /// <summary>
        /// Obtiene los ficheros de salva completa del SGBD
        /// Autor: Jose Alexis Hndez, jaricardo@artex.cu
        /// </summary>
        /// <returns>Devulve una tabla con los datos de las salvas</returns>
        
        /// <summary>
        /// Comprime texto usango GZipStream
        /// </summary>
        /// <param name="textoComprimir"></param>
        /// <returns></returns>
        public static string ComprimirTexto(string textoComprimir)
        {
            return Convert.ToBase64String(Compress(Encoding.UTF8.GetBytes(textoComprimir)));
        }
        /// <summary>
        /// Descomprime un texto comprimido con GZipStream
        /// </summary>
        /// <param name="textoCompreso">Texto comprimido</param>
        /// <returns></returns>
        public static string DescomprimirTexto(string textoCompreso)
        {
            return Encoding.UTF8.GetString(Decompress(Convert.FromBase64String(textoCompreso)));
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
        public static string DesencriptarSystemasExternos(string textToDecrypt, string key)
        {
            RijndaelManaged rijndaelCipher = new RijndaelManaged();
            rijndaelCipher.Mode = CipherMode.CBC;
            rijndaelCipher.Padding = PaddingMode.PKCS7;

            rijndaelCipher.KeySize = 0x80;
            rijndaelCipher.BlockSize = 0x80;
            byte[] encryptedData = Convert.FromBase64String(textToDecrypt);
            byte[] pwdBytes = Encoding.UTF8.GetBytes(key);
            byte[] keyBytes = new byte[0x10];
            int len = pwdBytes.Length;
            if (len > keyBytes.Length)
            {
                len = keyBytes.Length;
            }
            Array.Copy(pwdBytes, keyBytes, len);
            rijndaelCipher.Key = keyBytes;
            rijndaelCipher.IV = keyBytes;
            byte[] plainText = rijndaelCipher.CreateDecryptor().TransformFinalBlock(encryptedData, 0, encryptedData.Length);
            return Encoding.UTF8.GetString(plainText);
        }

        public static string EncriptarSystemasExternos(string textToEncrypt, string key)
        {
            RijndaelManaged rijndaelCipher = new RijndaelManaged();
            rijndaelCipher.Mode = CipherMode.CBC;
            rijndaelCipher.Padding = PaddingMode.PKCS7;

            rijndaelCipher.KeySize = 0x80;
            rijndaelCipher.BlockSize = 0x80;
            byte[] pwdBytes = Encoding.UTF8.GetBytes(key);
            byte[] keyBytes = new byte[0x10];
            int len = pwdBytes.Length;
            if (len > keyBytes.Length)
            {
                len = keyBytes.Length;
            }
            Array.Copy(pwdBytes, keyBytes, len);
            rijndaelCipher.Key = keyBytes;
            rijndaelCipher.IV = keyBytes;
            ICryptoTransform transform = rijndaelCipher.CreateEncryptor();
            byte[] plainText = Encoding.UTF8.GetBytes(textToEncrypt);
            return Convert.ToBase64String(transform.TransformFinalBlock(plainText, 0, plainText.Length));
        }
        public static void EliminarArchivosTemporales(string directorioTemporalSalvas)
        {
            if (Directory.Exists(directorioTemporalSalvas))
            {
                Directory.Delete(directorioTemporalSalvas, true);
            }
        }
 #endregion SalvaNomencladores

 #region RestauraNomencladores

        public static string RestaurarNomencladores(string fichero, string directorioTemporal, string caminoFichero)
        {
            //if (ficheros.Any())
            //{
            //    throw new CajaException("No se ha encontrado ningún fichero para importar.");
            //}

            //var fichero = ficheros[0];

            //if (fichero.GetExtension() != ".zip")
            //{
            //    throw new CajaException("El tipo del fichero no es correcto.");
            //}
            if (Directory.Exists(directorioTemporal))
            {
                Directory.Delete(directorioTemporal);
            }
            Directory.CreateDirectory(directorioTemporal);
            var caminoDescarga = directorioTemporal + fichero;
            File.Copy(caminoFichero, caminoDescarga);
            //fichero.SaveAs(caminoDescarga, true);

            //var ficheroCompactado = ZipFile.Read(caminoDescarga);
            var ficheroCompactado = ZipArchive.Read(caminoDescarga);

            try
            {
                //ficheroCompactado.ExtractAll(directorioTemporal, true);
                ficheroCompactado.Extract(directorioTemporal, AllowFileOverwriteMode.Allow);
            }
            finally
            {
                //File.Delete(ficheroCompactado.Name);
                File.Delete(ficheroCompactado.FileName);
            }

            var ficherosImportar = Directory.GetFiles(directorioTemporal);

            using (var contexto = new CajaDataContext())
            {
                if (ficherosImportar.Any(f => contexto.TablaSistema.Count(n => n.Tabla == f.Split('\\').Last()) == 0))
                {
                    throw new CajaException("Uno o varios nomencladores a importar no pertenecen al sistema actual o no son correctos. Imposible realizar la importación.");
                }

                var nomencladores = ficherosImportar.Select(ObtenerTablaFicheroNomenclador).ToList();

                var resultado = "";

                foreach (var nomenclador in nomencladores)
                {
                    int actualizados;
                    int registrados;

                    var registroTabla = contexto.TablaSistema.SingleOrDefault(n => n.Tabla == nomenclador.TableName);
                    var nombreTabla = registroTabla != null ? registroTabla.Descripcion : nomenclador.TableName;
                    ImportarNomencladorABaseDatos(nomenclador, out actualizados, out registrados);
                    resultado += nombreTabla + ": <b>" + registrados + " registrado(s)</b> y <b>" +
                                 actualizados + " actualizado(s)</b><br><hr>";
                }
                EliminarArchivosTemporales(directorioTemporal);
                return resultado;
            }
        }
        /// <summary>
        /// Restaura los nomencladores, actualiza existentes o inserta nuevos
        /// Autor: Jose Alexis Hndez, jaricardo@artex.cu
        /// </summary>
        private static void ImportarNomencladorABaseDatos(DataTable datos, out int actualizados, out int agregados)
        {
            if (datos.Rows.Count == 0)
            {
                actualizados = 0;
                agregados = 0;
                return;
            }

            actualizados = 0;
            agregados = 0;

            using (var conexion = new SqlConnection(DataHelper.ObtenerCadenaConexion()))
            {
                conexion.Open();
                using (var transact = conexion.BeginTransaction())
                {
                    var adapter = new SqlDataAdapter
                    {
                        SelectCommand =new SqlCommand(CrearComandoSeleccionar(datos), conexion, transact),
                        InsertCommand =new SqlCommand(CrearComandoInsertar(datos), conexion, transact),
                        UpdateCommand =new SqlCommand(CrearComandoModificar(datos), conexion, transact)
                    };

                    try
                    {
                        SeguridadTabla.BloquearTabla(datos.TableName);

                        foreach (DataRow row in datos.Rows)
                        {
                            adapter.SelectCommand.Parameters.AddWithValue("@" + datos.Columns[0].ColumnName, row[0]);

                            foreach (DataColumn column in datos.Columns)
                            {
                                if (column.ColumnName.ToLower().Contains("insertentuseraccount") ||
                                    column.ColumnName.ToLower().Contains("updateentuseraccount"))
                                {
                                    adapter.InsertCommand.Parameters.AddWithValue("@" + column.ColumnName, GlobalesComunes.UsuarioActual.UsuarioId);
                                    adapter.UpdateCommand.Parameters.AddWithValue("@" + column.ColumnName, GlobalesComunes.UsuarioActual.UsuarioId);
                                }
                                else
                                {
                                    adapter.InsertCommand.Parameters.AddWithValue("@" + column.ColumnName,row[column]);
                                    adapter.UpdateCommand.Parameters.AddWithValue("@" + column.ColumnName,row[column]);
                                }
                            }
                            var reader = adapter.SelectCommand.ExecuteReader();

                            if (reader.Read())
                            {
                                reader.Close();
                                adapter.UpdateCommand.ExecuteNonQuery();
                                actualizados++;
                            }
                            else
                            {
                                reader.Close();
                                adapter.InsertCommand.ExecuteNonQuery();
                                agregados++;
                            }

                            adapter.InsertCommand.Parameters.Clear();
                            adapter.UpdateCommand.Parameters.Clear();
                            adapter.SelectCommand.Parameters.Clear();
                        }

                        transact.Commit();
                    }
                    catch (Exception)
                    {
                        transact.Rollback();
                        throw;
                    }
                    finally
                    {
                        SeguridadTabla.DesbloquearTabla(datos.TableName);
                    }
                }
            }
        }
        public static string CrearComandoSeleccionar(DataTable table)
        {
            // Select Command
            var selectCommand = "SELECT * FROM dbo." + table.TableName + " WHERE " + table.Columns[0].ColumnName +
                             " = @" + table.Columns[0].ColumnName;
            return selectCommand;
        }

        public static string CrearComandoInsertar(DataTable table)
        {
            // Insert Command
            var insertCommand = "SET IDENTITY_INSERT dbo." + table.TableName + " ON ";

            insertCommand += "INSERT INTO dbo." + table.TableName + "(";

            if (table.Columns.Count == 1)
            {
                insertCommand += table.Columns[0] + ") VALUES(@" + table.Columns[0] + ") ";
            }
            else
            {
                for (var i = 0; i < table.Columns.Count - 2; i++)
                    insertCommand += table.Columns[i].ColumnName + ", ";

                insertCommand += table.Columns[table.Columns.Count - 2].ColumnName + ") ";

                insertCommand += "VALUES(";

                for (var i = 0; i < table.Columns.Count - 2; i++) insertCommand += "@" + table.Columns[i].ColumnName + ", ";

                insertCommand += "@" + table.Columns[table.Columns.Count - 2].ColumnName + ") ";
            }

            insertCommand += "SET IDENTITY_INSERT dbo." + table.TableName + " OFF";

            return insertCommand;
        }

        //public static string CrearComandoInsertar(DataTable table, DataRowCollection collection, string nombreCampoPadre)
        //{
        //    var insertCommand = "SET IDENTITY_INSERT dbo." + table.TableName + " ON ";
        //    insertCommand += "INSERT INTO dbo." + table.TableName + "(";
        //    if (table.Columns.Count == 1)
        //    {
        //        insertCommand += table.Columns[0].ColumnName + ") ";
        //    }

        //    else
        //    {
        //        for (var i = 0; i < table.Columns.Count; i++)
        //        {
        //            if (table.Columns[i] == table.Columns[table.Columns.Count - 1])
        //            {
        //                insertCommand += table.Columns[i].ColumnName;
        //            }
        //            else
        //            {
        //                insertCommand += table.Columns[i].ColumnName + ", ";
        //            }
        //        }
        //        insertCommand += ")";
        //    }

        //    insertCommand += "VALUES";
        //    foreach (DataRow dataRow in collection )
        //    {
        //        if (dataRow == collection.  )
        //        {
        //            insertCommand += " (";
        //            for (int i = 0; i < dataRow.ItemArray.Length; i++)
        //            {
        //                if (i == dataRow.ItemArray.Length - 1)
        //                {
        //                    if (table.Columns[i].ColumnName == nombreCampoPadre)
        //                        insertCommand += "@" + nombreCampoPadre;
        //                    else
        //                        insertCommand += dataRow.ItemArray.GetFieldValue(table.Columns[i].ColumnName);
        //                }
        //                else
        //                {
        //                    if (table.Columns[i].ColumnName == nombreCampoPadre)
        //                        insertCommand += "@" + nombreCampoPadre + ",";
        //                    else
        //                        insertCommand += dataRow.ItemArray.GetFieldValue(table.Columns[i].ColumnName) + ",";
        //                }
        //            }
        //            insertCommand += ")";
        //        }
        //        else
        //        {
        //            insertCommand += " (";
        //            for (int i = 0; i < dataRow.ItemArray.Length; i++)
        //            {
        //                if (i == dataRow.ItemArray.Length - 1)
        //                {
        //                    if (table.Columns[i].ColumnName == nombreCampoPadre)
        //                        insertCommand += "@" + nombreCampoPadre;
        //                    else
        //                        insertCommand += dataRow.ItemArray.GetFieldValue(table.Columns[i].ColumnName);
        //                }
        //                else
        //                {
        //                    if (table.Columns[i].ColumnName == nombreCampoPadre)
        //                        insertCommand += "@" + nombreCampoPadre + ",";
        //                    else
        //                        insertCommand += dataRow.ItemArray.GetFieldValue(table.Columns[i].ColumnName) + ",";
        //                }
        //            }
        //            insertCommand += "),";
        //        }
        //    }

        //    insertCommand += "SET IDENTITY_INSERT dbo." + table.TableName + " OFF";

        //    return insertCommand;
        //}

        public static string CrearComandoModificar(DataTable table)
        {
            // Update Command
            var updateCommand = "";
            updateCommand += "UPDATE dbo." + table.TableName + " SET ";

            if (table.Columns.Count == 1)
            {
                updateCommand += table.Columns[0].ColumnName + " = @" + table.Columns[0].ColumnName + " ";
            }
            else
            {
                for (var i = 1; i < table.Columns.Count - 2; i++)
                    updateCommand += table.Columns[i].ColumnName + " = @" + table.Columns[i].ColumnName + " , ";

                updateCommand += table.Columns[table.Columns.Count - 2].ColumnName + " = @" + table.Columns[table.Columns.Count - 2].ColumnName + " ";
            }
            updateCommand += "WHERE " + table.Columns[0].ColumnName + " = @" + table.Columns[0].ColumnName;

            return updateCommand;
        }
        /// <summary>
        /// Obtiene una tabla a partir de un fichero de salvas de nomencladores
        /// Autor: Jose Alexis Hndez, jaricardo@artex.cu
        /// </summary>
        /// <param name="caminoFichero">Direccion del fichero</param>
        /// <returns></returns>
        private static DataTable ObtenerTablaFicheroNomenclador(string caminoFichero)
        {
            if (File.Exists(caminoFichero))
            {
                var nombreFichero = caminoFichero.Split('\\').Last();

                var contenido = File.ReadAllText(caminoFichero, Encoding.UTF8);

                using (var fuenteDt = new DataTable(nombreFichero))
                {
                    using (var lectorDt = new StringReader(DescomprimirTexto(contenido)))
                    {
                        fuenteDt.ReadXml(lectorDt);
                        //var control = TransferenciaUtiles.ObtenerControles(fuenteDt.TableName)[0];

                        IEnumerable<DataRow> query = fuenteDt.Select().AsEnumerable();

                        if (query.Any())
                        {

                          DataTable  resultadoDt = new DataTable();

                           resultadoDt = fuenteDt;
                          resultadoDt.TableName  = nombreFichero;
                          lectorDt.Close();
                           return resultadoDt;
                        }

                        lectorDt.Close();
                        return new DataTable(nombreFichero);
                    }
                }
            }

            throw new CajaException("La ruta especificada del fichero no existe.");
        }
    
        #endregion RestauraNomencladores
    }
}
