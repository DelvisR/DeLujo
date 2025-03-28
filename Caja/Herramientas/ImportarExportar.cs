using CajaComun;
using CajaComun.Datos;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using static Caja.Herramientas.EncriptaDesencripta;
using TipoFichero = CajaComun.TipoFichero;

namespace Caja.Herramientas
{
    public class ImportarExportar
    {

        #region Comun

        /// <summary>
        /// Genera el ficheroZip la informacion del ficheroZip para que descargue el cliente
        /// </summary>
        /// <param name="directorioTemporalSalvas">Direccion del directorio temporal de salvas</param>
        /// <param name="tipoFichero"></param>
        /// <returns>Devuelve la informacion del ficheroZip de salva creado</returns>
        private static FileInfo GenerarFicheroComprimidoSalvar(string directorioTemporalSalvas, TipoFichero tipoFichero)
        {
            var archivoZipInfo = directorioTemporalSalvas + tipoFichero + "_" + DateTime.Now.ToString("dd_MM_yyyy-HH_mm") + ".zip";

            CompressHelper.ArchiveDirectorysWithPassword(archivoZipInfo, new[] { directorioTemporalSalvas });

            return new FileInfo(archivoZipInfo);
        }
        /// <summary>
        /// LIma Generar Fichero salva sin encriptar
        /// </summary>
        /// <param name="directorioTemporalSalvas"></param>
        /// <param name="tipoFichero"></param>
        /// <returns></returns>
        private static FileInfo GenerarFicheroComprimidoSalvarSinEnciptar(string directorioTemporalSalvas, TipoFichero tipoFichero)
        {
            var archivoZipInfo = directorioTemporalSalvas + tipoFichero + "_" + DateTime.Now.ToString("dd_MM_yyyy-HH_mm") + ".dat";

            
           // CompressHelper.ArchiveDirectorysSinEncripta(archivoZipInfo, new[] { directorioTemporalSalvas });

            return new FileInfo(archivoZipInfo);
        }
        private static void ChequearInformacion(IReadOnlyCollection<ImportExport> movimientos)
        {
            using (var dc = new CajaDataContext())
            {
                var tiposMovimientos = dc.TipoMovimiento.Select(a => a.TipoMovimientoId).ToList();

                if (!movimientos.All(m => tiposMovimientos.Contains(m.TipoMovimientoId)))
                    throw new CajaException("Existen Tipos de Movimientos que no se encuentran en el nomenclador.");

                var areas = dc.Area.Select(a => a.AreaId).ToList();

                if (!movimientos.All(m => (m.EnviaId == 0 || areas.Contains(m.EnviaId)) && (m.RecibeId == 0 || areas.Contains(m.RecibeId))))
                    throw new CajaException("Existen áreas que no se encuentran en el nomenclador.");

                if (!movimientos.SelectMany(m => m.Detalles.Select(d => new { d.AreaId, d.AreaSolicitudId })).Distinct()
                        .All(a => areas.Contains(a.AreaId) && areas.Contains(a.AreaSolicitudId)))
                    throw new CajaException("Existen áreas que no se encuentran en el nomenclador.");

                var productos = movimientos.SelectMany(m => m.Detalles.Select(d => d.ProductoId)).Distinct().ToList();

                var todosProductos = dc.Producto.Select(p => p.ProductoId).ToList();

                if (productos.Except(todosProductos).Any())
                    throw new CajaException("Existen Productos que no se encuentran en el nomenclador.");
            }
        }

        #endregion

        #region SalvaNomencladores

        public static void ExportarNomencladores(string caminoExporta)
        {
            var tablaExporta = SqlHelper.ObtenerTablasNomencladoresEnOrden();

            var directorioTemporal = AppHelper.CrearDirectorioTemporal();

            try
            {
                var ficheroComprimido = ObtenerFicheroSalva(directorioTemporal, tablaExporta, TipoFichero.Nomencladores);

                if (ficheroComprimido == null) return;

                var destino = Path.Combine(caminoExporta, ficheroComprimido.Name);

                ficheroComprimido.CopyTo(destino, true);

                DataHelper.EscribirBitacora(OperacionesDatos.Adicionar, "Se realizó una Exportación de Nomencladores");
            }
            finally
            {
                AppHelper.EliminarDirectorioTemporal(directorioTemporal);
            }
        }

        /// <summary>
        /// Exporta ficheros de nomencladores, aplicandole un algoritmo de seguridad
        /// </summary>
        /// <param name="directorioTemporalSalvas">La direccion del directorio de salvas temporales, se crea si no existe, se usa como area de intercambio para generar el ficheroZip final a salvar y luego se eliminia</param>
        /// <param name="nombresFicherosSalvar">Los nombres de las tablas de nomencladores salvar </param>
        /// <param name="tipoFichero"></param>
        /// <returns>Devuelve una secuencia binaria que representa un ficheroZip comprimido con todos los datos de los ficheros exportados</returns>
        public static FileInfo ObtenerFicheroSalva(string directorioTemporalSalvas, List<string> nombresFicherosSalvar, TipoFichero tipoFichero)
        {
            if (nombresFicherosSalvar.Any(s => Globales.EstaViolada))
            {
                return null;
            }

            var orden = 1;

            foreach (var nombreFichero in nombresFicherosSalvar)
            {
                SalvarFicheroTabla(nombreFichero, directorioTemporalSalvas, orden++);
            }

            var infoFichero = GenerarFicheroComprimidoSalvar(directorioTemporalSalvas, tipoFichero);

            return infoFichero;
        }

        /// <summary>
        /// Salva un ficheroZip con el contenido de una tabla
        /// </summary>
        /// <param name="nombreTabla">Nombre de la tabla a salvar</param>
        /// <param name="caminoFichero">Direccion para almacenar el ficheroZip</param>
        /// <param name="orden">Consecutivo del orden de los ficheros</param>
        private static void SalvarFicheroTabla(string nombreTabla, string caminoFichero, int orden)
        {
            using (var contexto = new SqlConnection(DataHelper.ObtenerCadenaConexion()))
            {
                contexto.Open();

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

                                var datosCifrados = StringHelper.CompressString(datosTabla.ToString());

                                var nombreFichero = $"{orden.ToString().PadLeft(4, '0')}_{nombreTabla}";

                                File.WriteAllText($"{caminoFichero}{nombreFichero}", datosCifrados, Encoding.UTF8);

                                datosTabla.Close();
                                datosTabla.Flush();
                            }
                            lector.Close();
                        }
                    }
                }
                contexto.Close();
            }
        }


        #endregion SalvaNomencladores

        #region RestauraNomencladores

        public static string RestaurarNomencladores(string ficheroZip)
        {
            var directorioTemporal = AppHelper.CrearDirectorioTemporal();

            try
            {
                CompressHelper.ExtractZipFileWithPassword(ficheroZip, directorioTemporal);

                var ficherosImportar = Directory.GetFiles(directorioTemporal);

                if (ficherosImportar.Length == 0)
                    throw new CajaException("El fichero seleccionado no tiene información de actualización de Nomencladores.");

                using (var dc = new CajaDataContext())
                {
                    var nombresFichero = ficherosImportar.Select(f => f.Split('\\').Last().Split('_').Last()).ToList();

                    var tablasSistema = dc.TablaSistema.Where(s => s.EsNomenclador)
                        .ToDictionary(s => s.Tabla, s => s.Descripcion);

                    if (nombresFichero.Except(tablasSistema.Select(s => s.Key)).Any())
                    {
                        throw new CajaException("Uno o varios nomencladores a importar no pertenecen al sistema actual o no son correctos. Imposible realizar la importación.");
                    }

                    var nomencladores = ficherosImportar.OrderBy(i => i.Split('\\').Last())
                        .Select(ObtenerTablaFicheroNomenclador).ToList();

                    var resultado = "";

                    foreach (var nomenclador in nomencladores)
                    {
                        ImportarNomencladorABaseDatos(nomenclador, out var actualizados, out var registrados);

                        if (actualizados > 0 || registrados > 0)
                            resultado += "<b>" + tablasSistema[nomenclador.TableName] + "</b>: " + registrados + " registrado(s) y " +
                                     actualizados + " actualizado(s)<br>";
                    }

                    DataHelper.EscribirBitacora(OperacionesDatos.Modificar, "Se realizó una Actualización de Nomencladores");

                    return resultado;
                }
            }
            finally
            {
                AppHelper.EliminarDirectorioTemporal(directorioTemporal);
            }
        }


        private static SqlDbType GetDbType(DataTable schema, string columnName)
        {
            foreach (DataRow col in schema.Rows)
            {
                if (col[0].Equals(columnName))
                    return (SqlDbType)(int)col["ProviderType"];
            }

            return SqlDbType.NVarChar;
        }

        /// <summary>
        /// Restaura los nomencladores, actualiza existentes o inserta nuevos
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
                        SelectCommand = new SqlCommand(CrearComandoSeleccionar(datos), conexion, transact),
                        InsertCommand = new SqlCommand(CrearComandoInsertar(datos), conexion, transact),
                        UpdateCommand = new SqlCommand(CrearComandoModificar(datos), conexion, transact)
                    };

                    try
                    {
                        SeguridadTabla.BloquearTabla(datos.TableName);

                        foreach (DataRow row in datos.Rows)
                        {
                            adapter.SelectCommand.Parameters.AddWithValue("@" + datos.Columns[0].ColumnName, row[0]);

                            var reader = adapter.SelectCommand.ExecuteReader();

                            foreach (DataColumn column in datos.Columns)
                            {
                                if (column.ColumnName.ToLower().Contains("creadoporusuarioid") || column.ColumnName.ToLower().Contains("modificadoporusuarioid"))
                                {
                                    adapter.InsertCommand.Parameters.AddWithValue("@" + column.ColumnName, GlobalesComunes.UsuarioActual.UsuarioId);
                                    adapter.UpdateCommand.Parameters.AddWithValue("@" + column.ColumnName, GlobalesComunes.UsuarioActual.UsuarioId);
                                }
                                else
                                {
                                    adapter.InsertCommand.Parameters.AddWithValue("@" + column.ColumnName, row[column]);
                                    adapter.UpdateCommand.Parameters.AddWithValue("@" + column.ColumnName, row[column]);

                                    if (row.IsNull(column.ColumnName))
                                    {
                                        var sqlDbType = GetDbType(reader.GetSchemaTable(), column.ColumnName);

                                        adapter.InsertCommand.Parameters["@" + column.ColumnName].SqlDbType = sqlDbType;
                                        adapter.UpdateCommand.Parameters["@" + column.ColumnName].SqlDbType = sqlDbType;
                                    }
                                }
                            }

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
        /// Obtiene una tabla a partir de un ficheroZip de salvas de nomencladores
        /// </summary>
        /// <param name="caminoFichero">Direccion del ficheroZip</param>
        /// <returns></returns>
        private static DataTable ObtenerTablaFicheroNomenclador(string caminoFichero)
        {
            var nombreFichero = caminoFichero.Split('\\').Last().Split('_').Last();

            var contenido = File.ReadAllText(caminoFichero, Encoding.UTF8);

            using (var fuenteDt = new DataTable(nombreFichero))
            {
                using (var lectorDt = new StringReader(StringHelper.DeCompressString(contenido)))
                {
                    fuenteDt.ReadXml(lectorDt);

                    var query = fuenteDt.Select().AsEnumerable();

                    if (query.Any())
                    {
                        using (var resultadoDt = fuenteDt)
                        {
                            resultadoDt.TableName = nombreFichero;
                            lectorDt.Close();
                            return resultadoDt;
                        }
                    }

                    lectorDt.Close();
                    return new DataTable(nombreFichero);
                }
            }
        }

        #endregion RestauraNomencladores

        #region Ventas

        public static void ExportarVentas(string caminoExporta, List<int> turnos)
        {
            var directorioTemporal = AppHelper.CrearDirectorioTemporal();

            try
            {
                var ficheroComprimido = ObtenerFicheroVentas(directorioTemporal, turnos);

                if (ficheroComprimido == null) return;

                var destino = Path.Combine(caminoExporta, ficheroComprimido.Name);

                ficheroComprimido.CopyTo(destino, true);

                DataHelper.EscribirBitacora(OperacionesDatos.Adicionar, "Se realizó una Exportación de Ventas");
            }
            finally
            {
                AppHelper.EliminarDirectorioTemporal(directorioTemporal);
            }
        }

        private static FileInfo ObtenerFicheroVentas(string directorioTemporalSalvas, List<int> turnos)
        {
            using (var dc = new CajaDataContext())
            {
                var ventas = dc.Movimiento
                    .Where(s => turnos.Contains(s.TurnoId)
                                && s.TipoMovimiento.IngresaEfectivo && s.TipoMovimiento.TipoOperacion == 2 /* SALIDAS */
                                && s.EstadoRegistro != (int)EstadoRegistro.Pendiente
                                && s.EstadoRegistro != (int)EstadoRegistro.Borrado)
                    .GroupBy(s => new
                    {
                        Fecha = s.FechaMovimiento.Date,
                        s.TipoMovimientoId,
                        s.EnviaId
                    })
                    .Select(s => new ImportExport
                    {
                        Fecha = s.Key.Fecha,
                        TipoMovimientoId = s.Key.TipoMovimientoId,
                        Propina = s.Sum(q => q.Propina),
                        Descuento = s.Sum(q => q.Descuento),
                        EnviaId = s.Key.EnviaId,
                        Detalles = s.SelectMany(q => q.MovimientoDetalle)
                            .GroupBy(t => new { t.AreaId, t.AreaSolicitudId, t.ProductoId, t.PrecioCosto, t.Precio })
                            .Select(i => new DetalleImportExport
                            {
                                AreaId = i.Key.AreaId,
                                AreaSolicitudId = i.Key.AreaSolicitudId,
                                ProductoId = i.Key.ProductoId,
                                PrecioCosto = i.Key.PrecioCosto,
                                Precio = i.Key.Precio,
                                Cantidad = i.Sum(j => j.CantidadProducto)
                            }).ToList()
                    });

                if (!ventas.Any()) throw new CajaException("No existen ventas para exportar...!!!");

                var datosCifrados = StringHelper.CompressString(JsonConvert.SerializeObject(ventas, Formatting.None,
                    new IsoDateTimeConverter { DateTimeFormat = "yyyy-MM-dd HH:mm:ss.sss" }));

                File.WriteAllText($"{directorioTemporalSalvas}Resumen_Ventas", datosCifrados, Encoding.UTF8);
            }

            var infoFichero = GenerarFicheroComprimidoSalvar(directorioTemporalSalvas, TipoFichero.Ventas);

            return infoFichero;
        }

        //Importar Ventas
        public static void ImportarVentas(string ficheroZip)
        {
            var directorioTemporal = AppHelper.CrearDirectorioTemporal();

            try
            {
                CompressHelper.ExtractZipFileWithPassword(ficheroZip, directorioTemporal);

                var ficherosImportar = Directory.GetFiles(directorioTemporal);

                if (ficherosImportar.Length == 0 || !ficherosImportar[0].Contains("Resumen_Ventas"))
                    throw new CajaException("El fichero Zip seleccionado no tiene información de ventas.");

                var contenido = StringHelper.DeCompressString(File.ReadAllText(ficherosImportar[0], Encoding.UTF8));

                var movimientos = JsonConvert.DeserializeObject<List<ImportExport>>(contenido);

                ChequearInformacion(movimientos);

                Movimiento.CrearMovimientosDesdeImportacion(movimientos);

                DataHelper.EscribirBitacora(OperacionesDatos.Adicionar, "Se realizó una Importación de Ventas");
            }
            finally
            {
                AppHelper.EliminarDirectorioTemporal(directorioTemporal);
            }
        }
        /// <summary>
        /// Lima, importar las ventas generadas en el telefono
        /// </summary>
        /// <param name="ficheroZip"></param>
        /// <exception cref="CajaException"></exception>
        public static void ImportarVentasTelefono(string ficheroZip, int usuarioId, int areaId, int tipoMovId)
        {
            var directorioTemporal = AppHelper.CrearDirectorioTemporal();

            try
            {
                //CompressHelper.ExtractZipFileWithPassword(ficheroZip, directorioTemporal);
                var ficherosImportar = new FileInfo(ficheroZip);
                //infoFichero.CopyTo(directorioTemporal,true);
                //var ficherosImportar = Directory.GetFiles(directorioTemporal);
                
                if (ficherosImportar.Length == 0 || !ficherosImportar.Name.Contains("ventas"))
                    throw new CajaException("El fichero xml seleccionado no tiene información de ventas.");

                var contenido = StringHelper.DeCompressString(File.ReadAllText(ficherosImportar.Name, Encoding.UTF8));

                var movimientos = JsonConvert.DeserializeObject<List<DetalleImportTelefono>>(contenido);

               Movimiento.CrearMovimientosDesdeImportacionTelefono(movimientos, areaId,usuarioId,tipoMovId);

                DataHelper.EscribirBitacora(OperacionesDatos.Adicionar, "Se realizó una Importación de Ventas desde un fichero de teléfono");
            }
            finally
            {
                AppHelper.EliminarDirectorioTemporal(directorioTemporal);
            }
        }
        #endregion

        #region Transferencias
        /// <summary>
        /// lima
        /// </summary>
        /// <param name="nombreTabla"></param>
        /// <param name="caminoFichero"></param>
        /// <param name="Obtener los datos de los productos a exportar para el teléfono"></param>
        private static FileInfo SalvarFicheroTelefono(string caminoFichero, TipoFichero tipoFichero)
        {
            string destino;
            var directorioTemporal = AppHelper.CrearDirectorioTemporal();
            var nombreFichero = "001_Producto";
            using (var contexto = new SqlConnection(DataHelper.ObtenerCadenaConexion()))
            {
                contexto.Open();

                /// var sqlText = "SELECT dbo.Producto.CategoriaId, dbo.Categoria.Nombre, dbo.Producto.Codigo, dbo.Producto.Nombre AS Expr1, dbo.Producto.Abreviatura, dbo.Producto.PrecioCosto, dbo.Producto.PrecioVenta FROM dbo.Categoria INNER JOIN dbo.Producto ON dbo.Categoria.CategoriaId = dbo.Producto.CategoriaId";
                var sqlText = "SELECT dbo.Producto.CategoriaId, dbo.Categoria.Nombre, dbo.Producto.ProductoId, dbo.Producto.Nombre AS NomProducto, dbo.Producto.PrecioVenta, dbo.Inventario.Cantidad" +
                    " FROM  dbo.Producto INNER JOIN dbo.Inventario ON dbo.Producto.ProductoId = dbo.Inventario.ProductoId INNER JOIN dbo.Categoria ON dbo.Producto.CategoriaId = dbo.Categoria.CategoriaId " +
                    " WHERE  (dbo.Producto.ParaLaVenta = 1) " +
                    " ORDER BY dbo.Categoria.Nombre, NomProducto";
                var nombreTabla = "Producto.xml";
                
                var orden = 1;
                for (int i = 1; i < 2; i++)
                {
                    orden = i;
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

                                 //   var datosCifrados = StringHelper.CompressString(datosTabla.ToString());

                                    nombreFichero = $"{orden.ToString().PadLeft(4, '0')}_{nombreTabla}";

                                    File.WriteAllText($"{caminoFichero}{nombreFichero}", datosTabla.ToString(), Encoding.UTF8);
                                
                                    datosTabla.Close();
                                    datosTabla.Flush();
                                }
                                lector.Close();
                            }
                                ;
                        }
                    }

                    //sqlText = "SELECT [ProductoId],[CategoriaId],[Codigo],[Nombre],[Abreviatura],[Descripcion],[UnidadMedidaId],[PrecioCosto],[PrecioVenta]  FROM [Producto] ";
                    //nombreTabla = "Producto";

                }
                contexto.Close();
            }
            var infoFichero =  new  FileInfo(caminoFichero+nombreFichero);// GenerarFicheroComprimidoSalvarSinEnciptar(caminoFichero, tipoFichero);
            return infoFichero;

        }

        /// <summary>
        /// Lima
        /// </summary>
        /// <param name="caminoExporta"></param>
        /// 
        public static void ExportarTelefono(string caminoExporta)
        {
            var directorioTemporal = AppHelper.CrearDirectorioTemporal();
            
            try
            {
                var ficheroComprimidoNomencladores = SalvarFicheroTelefono(directorioTemporal, TipoFichero.ParaTeléfono);
                var destino = Path.Combine(caminoExporta, ficheroComprimidoNomencladores.Name);
                ficheroComprimidoNomencladores.CopyTo(destino, true);
                //    var tablaExporta = SqlHelper.ObtenerTablasNomencladoresEnOrden();

                //    var ficheroComprimidoNomencladores =
                //                ObtenerFicheroSalva(directorioTemporal, tablaExporta, TipoFichero.Nomencladores);

                //    string destino;

                //    if (ficheroComprimidoNomencladores != null)
                //    {
                //        destino = Path.Combine(caminoExporta, ficheroComprimidoNomencladores.Name);

                //        ficheroComprimidoNomencladores.CopyTo(destino, true);
                //    }

                 AppHelper.VaciarDirectorio(directorioTemporal);

                //    var obtenerFicheroTransferencias = ObtenerFicheroTransferencias(directorioTemporal, transferencias);

                //    if (obtenerFicheroTransferencias == null) return;

                //    destino = Path.Combine(caminoExporta, obtenerFicheroTransferencias.Name);

                //    obtenerFicheroTransferencias.CopyTo(destino, true);

                DataHelper.EscribirBitacora(OperacionesDatos.Adicionar, "Se realizó una Exportación para teléfono");
            }
            finally
            {
                AppHelper.EliminarDirectorioTemporal(directorioTemporal);
            }
        }
        public static void ExportarTransferencias(string caminoExporta, List<int> transferencias)
        {
            var directorioTemporal = AppHelper.CrearDirectorioTemporal();

            try
            {
                var tablaExporta = SqlHelper.ObtenerTablasNomencladoresEnOrden();

                var ficheroComprimidoNomencladores = ObtenerFicheroSalva(directorioTemporal, tablaExporta, TipoFichero.Nomencladores);

                string destino;

                if (ficheroComprimidoNomencladores != null)
                {
                    destino = Path.Combine(caminoExporta, ficheroComprimidoNomencladores.Name);

                    ficheroComprimidoNomencladores.CopyTo(destino, true);
                }

                AppHelper.VaciarDirectorio(directorioTemporal);

                var obtenerFicheroTransferencias = ObtenerFicheroTransferencias(directorioTemporal, transferencias);

                if (obtenerFicheroTransferencias == null) return;

                destino = Path.Combine(caminoExporta, obtenerFicheroTransferencias.Name);

                obtenerFicheroTransferencias.CopyTo(destino, true);

                DataHelper.EscribirBitacora(OperacionesDatos.Adicionar, "Se realizó una Exportación Nomencladores y Transferencia");
            }
            finally
            {
                AppHelper.EliminarDirectorioTemporal(directorioTemporal);
            }
        }

        private static FileInfo ObtenerFicheroTransferencias(string directorioTemporalSalvas, List<int> transferencias)
        {
            using (var dc = new CajaDataContext())
            {
                var aTransferir = dc.Movimiento
                    .Where(s => transferencias.Contains(s.MovimientoId))
                    .Select(s => new ImportExport
                    {
                        NoMovimiento = s.NoMovimiento,
                        Documento = s.Documento,
                        Fecha = s.FechaMovimiento,
                        TipoMovimientoId = s.TipoMovimientoId,
                        EnviaId = s.EnviaId,
                        RecibeId = s.RecibeId,
                        Detalles = s.MovimientoDetalle
                            .Select(i => new DetalleImportExport
                            {
                                AreaId = s.RecibeId,
                                AreaSolicitudId = s.RecibeId,
                                ProductoId = i.ProductoId,
                                PrecioCosto = i.PrecioCosto,
                                Precio = i.Precio,
                                Cantidad = i.CantidadProducto
                            }).ToList()
                    });

                var datosCifrados = StringHelper.CompressString(JsonConvert.SerializeObject(aTransferir, Formatting.None,
                    new IsoDateTimeConverter { DateTimeFormat = "yyyy-MM-dd HH:mm:ss.sss" }));

                File.WriteAllText($"{directorioTemporalSalvas}Transferencia", datosCifrados, Encoding.UTF8);
            }

            var infoFichero = GenerarFicheroComprimidoSalvar(directorioTemporalSalvas, TipoFichero.Transferencias);

            return infoFichero;
        }

        //Importar Ventas
        public static List<ImportExport> ObtenerTransferenciasdesdeFichero(string ficheroZip)
        {
            var directorioTemporal = AppHelper.CrearDirectorioTemporal();

            try
            {
                CompressHelper.ExtractZipFileWithPassword(ficheroZip, directorioTemporal);

                var ficherosImportar = Directory.GetFiles(directorioTemporal);

                if (ficherosImportar.Length == 0 || !ficherosImportar[0].Contains("Transferencia"))
                    throw new CajaException("El fichero Zip seleccionado no tiene información de Transferencias.");

                var contenido = StringHelper.DeCompressString(File.ReadAllText(ficherosImportar[0], Encoding.UTF8));

                var movimientos = JsonConvert.DeserializeObject<List<ImportExport>>(contenido);

                return movimientos;
            }
            finally
            {
                AppHelper.EliminarDirectorioTemporal(directorioTemporal);
            }
        }

        public static void ImportarTransferencias(List<ImportExport> movimientos)
        {
            ChequearInformacion(movimientos);

            //busco movimiento contrario del que viene
            var tiposMovs = TipoMovimiento.ObtenerTodos();

            movimientos.ForEach(m =>
            {
                var tipoMov = tiposMovs.FirstOrDefault(t => t.TipoMovimientoId == m.TipoMovimientoId);

                if (tipoMov?.MovimientoContrarioId == null)
                    throw new CajaException($"El Tipo de Movimiento '{tipoMov?.Abreviatura}' del movimiento {m.NoMovimiento} no tiene definido un movimiento Contrario.");

                m.TipoMovimientoId = (int)tipoMov.MovimientoContrarioId;

                m.Documento = m.NoMovimiento;
            });

            Movimiento.CrearMovimientosDesdeImportacion(movimientos);

            DataHelper.EscribirBitacora(OperacionesDatos.Adicionar, "Se realizó una Importación de Transferencias.");
        }

        #endregion

        #region Exportar Ventas al Versat
        //Lima
        public static void ExportarVentasVersat(string dirWin, string consecutivo, List<ProductosVentas> listaProducto)
        {
            //Encabezado
            var fechamovimiento = DateTime.Now;
            dirWin += @"\B" + consecutivo + ".Fac";
            if (File.Exists(dirWin))
            {//Borrar el ficheroZip para crearlo de nuevo
                File.Delete(dirWin);
            }

            var sw = new StreamWriter(dirWin);
            // if()
            // sw.WriteLine("CLyD.2003*");
            sw.WriteLine("Numero=" + consecutivo);
            sw.WriteLine("MC=Moneda Nacional");
            sw.WriteLine("OM=Moneda Convertible");
            sw.WriteLine("Fecha=" + fechamovimiento.ToShortDateString());
            sw.WriteLine("Entidad=0001"); //**Entidad
            sw.WriteLine("Concepto=001");//**Concepto
            sw.WriteLine("Comercial=" + GlobalesComunes.UsuarioActual.NombreUsuario); // GARCIA GUERRA
            sw.WriteLine("CtaBancoMC=40596112769003");
            sw.WriteLine("CtaBancoOM=");
            sw.WriteLine("Forma=EFECTIVO");
            sw.WriteLine("Operacion=VENTAS EN EFECTIVOS"); //****Poner siempre esta operacion
            sw.WriteLine("Observacion=venta del dia" + fechamovimiento.Day.ToString() + "/" + fechamovimiento.Month.ToString());
            sw.WriteLine("MA=");
            sw.WriteLine("CtoArancel=");
            sw.WriteLine("PorcientoAra=0");
            sw.WriteLine("Talon=001");
            sw.WriteLine("VtaCadena=0");
            sw.WriteLine("NomHecho=" + GlobalesComunes.UsuarioActual.NombreUsuario);
            sw.WriteLine("CargoHecho=Especialista Comercial");
            sw.WriteLine("CIHecho=");
            sw.WriteLine("NomJA=");
            sw.WriteLine("CIJA=");
            sw.WriteLine("NomTra=");
            sw.WriteLine("Chapa=");
            sw.WriteLine("LicTra=");
            sw.WriteLine("CITra=");
            sw.WriteLine("NomCliente="); sw.WriteLine("CargoCliente=");
            sw.WriteLine("CICliente=");
            sw.WriteLine("[Detalle]");
            //Lisstado de los productos de la factura |
            //voy a convertir las cantidades a int pues esto es para tiendas solamente hay q ver para los centros culturales
            foreach (var prod in listaProducto)
            {
                sw.WriteLine(prod.Area.Trim() + "|" + prod.TipoArea.Trim() + "|" + prod.CodigoProducto.Trim() + "|" + prod.Um.Trim() + "|" +
                                Convert.ToInt32(prod.Cantidad).ToString() + "|0|0|0|0|0|" + decimal.Round(prod.PrecioVenta, 2).ToString() + "|");
            }
            sw.WriteLine("[PieFirma]"); sw.Close();
            //fecha = fecha.AddMonths(int.Parse(esprueba));
            //esprueba = "1";
            ////string fechaCad = fecha.Day.ToString() + "/" + fecha.Month.ToString() + "/" + fecha.Year;
            //sw.WriteLine(serial + "|" + nombreserver + "|" + fecha.ToBinary() + "|" + esprueba + "|" + nroCaja + "| Katy");
            //sw.Close();
        }

        #endregion
    }


}
