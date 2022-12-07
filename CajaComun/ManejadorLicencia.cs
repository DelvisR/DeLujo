using System;
using System.IO;
using System.Linq;
using CajaComun.Datos;
using Newtonsoft.Json;

namespace CajaComun
{
    public enum ResultadoChequeoLicencia
    {
        LicenciaCaducada,
        LicenciaInvalida,
        LicenciaValida,
        LicenciaValidaFuturo,
        ErrorChequeandoLicencia
    }

    public static class ManejadorLicencia
    {
        private static string CargaDatosLicenciaDesdeFichero(string serialpath)
        {
            var stringLicencia = File.ReadAllText(serialpath);

            if (!string.IsNullOrEmpty(stringLicencia)) return stringLicencia;

            try
            {
                Logger.Error("El fichero de licencia está dañado o no se pudo cargar por problemas de permisos.");
            }
            catch (Exception)
            {
                //Problemas con Logger
            }
            throw new Exception("El fichero de licencia está dañado o no se pudo cargar por problemas de permisos.");
        }

        public static string ChequearParametrosDeLicencia(/*Configuracion entConfig, */Serial serial)
        {
            try
            {
                // Chequeando si esta paga la licencia.
                if (serial.State != SerialState.Paid)
                {
                    try
                    {
                        Logger.Error("La licencia proporcionada no ha sido pagada aún.");
                    }
                    catch (Exception)
                    {
                        //Problemas con Logger
                    }
                    return "La licencia proporcionada no ha sido pagada aún.";
                }

                // Chequeando el nombre de la entidad.
                //if (entConfig.NombreCentro.Replace(" ", "") != serial.Entity.Replace(" ", ""))
                //{
                //    try
                //    {
                //        Logger.Error("La licencia proporcionada es para una empresa diferente.");
                //    }
                //    catch (Exception)
                //    {
                //        //Problemas con Logger
                //    }
                //    return "La licencia proporcionada es para una empresa diferente.";
                //}

                // Chequeando si el token del servidor.
                if (!serial.SToken.Select(s => s.Replace(" ", "")).Contains(ManagerPcIdentifier.ServerValue()))
                {
                    try
                    {
                        Logger.Error("La licencia proporcionada es para un servidor diferente al que esta utilizando.");
                    }
                    catch (Exception)
                    {
                        //Problemas con Logger
                    }
                    return "La licencia proporcionada es para un servidor diferente al que esta utilizando.";
                }

                // Chequeando si tiene periodo de prueba.
                if (serial.ExtentionDays <= 0 && serial.Years <= 0)
                {
                    try
                    {
                        Logger.Error("La licencia proporcionada no tiene período de vida.");
                    }
                    catch (Exception)
                    {
                        //Problemas con Logger
                    }
                    return "La licencia proporcionada no tiene período de vida.";
                }

                var currentDate = DateTime.Now.Date;

                //TODO: Eliminar cuando termine los test unitarios
                //Para el TestUnitario.
                //currentDate = currentDate.AddYears(10).AddDays(94);

                //Chequeando si la licencia aun no se pude utilizar.
                if (currentDate < serial.StartDate.Date)
                {
                    try
                    {
                        Logger.Error($"La licencia proporcionada es válida a partir de la fecha {serial.StartDate.ToShortDateString()}.");
                    }
                    catch (Exception)
                    {
                        //Problemas con Logger
                    }
                    return $"La licencia proporcionada es válida a partir de la fecha {serial.StartDate.ToShortDateString()}.";
                }

                // Chequeando si no ha expirado.
                if (currentDate >= serial.StartDate.Date &&
                    currentDate < serial.StartDate.Date.AddYears(serial.Years).AddDays(serial.ExtentionDays).Date)
                {
                    var annosValida = serial.StartDate.AddYears(serial.Years).Date;

                    var diasFinalizar = annosValida.Subtract(currentDate).Days;

                    if (diasFinalizar < 60 && diasFinalizar > 30)
                    {
                        try
                        {
                            Logger.Error($"La licencia proporcionada está a menos de dos meses de expirar, solo le restan ({diasFinalizar}) días para entrar en el tiempo de prórroga concidere obtener una nueva.");
                        }
                        catch (Exception)
                        {
                            //Problemas con Logger
                        }
                        return $"La licencia proporcionada está a menos de dos meses de expirar, solo le restan ({diasFinalizar}) días para entrar en el tiempo de prórroga concidere obtener una nueva.";
                    }

                    if (diasFinalizar >= 1 && diasFinalizar < 30)
                    {
                        try
                        {
                            Logger.Error($"La licencia proporcionada está a menos de un mes de expirar, solo le restan ({diasFinalizar}) días para entrar en el tiempo de prórroga concidere obtener una nueva.");
                        }
                        catch (Exception)
                        {
                            //Problemas con Logger
                        }
                        return $"La licencia proporcionada está a menos de un mes de expirar, solo le restan ({diasFinalizar}) días para entrar en el tiempo de prórroga concidere obtener una nueva.";
                    }

                    var prorroga = annosValida.AddDays(serial.ExtentionDays).Date;

                    if (currentDate <= annosValida) return null;

                    // Chequeando que la licencia sea de prueba
                    var mensaje = serial.Years == 0
                            ? $"La licencia que esta utilizando es de prueba y solo le restan ({prorroga.Subtract(currentDate).Days}) días para inhabilitar el Sistema."
                        : $"La licencia proporcionada ha expirado, actualmente se encuentra en su período de prórroga y solo le restan ({prorroga.Subtract(currentDate).Days}) días para inhabilitar el Sistema.";
                    try
                    {
                        Logger.Error(string.Format(mensaje, prorroga.Subtract(currentDate).Days));
                    }
                    catch (Exception)
                    {
                        //Problemas con Logger
                    }
                    return mensaje;
                }
                try
                {
                    Logger.Error("La licencia proporcionada ha expirado.");
                }
                catch (Exception)
                {
                    //Problemas con Logger
                }
                return "La licencia proporcionada ha expirado.";
            }
            catch (Exception ex)
            {
                try
                {
                    Logger.Error("Error tratando de chequear los datos de la licencia. Error Real: " + ex.Message);
                }
                catch (Exception)
                {
                    //Problemas con Logger
                }
                throw new Exception("Error tratando de chequear los datos de la licencia.", ex);
            }
        }

        public static bool ChequearLicenciaExistente()
        {
            using (var dc = new CajaDataContext())
            {
                try
                {
                    if (dc.Mapping.GetTables().All(e => e.TableName != "dbo.Licencia"))
                        throw new Exception("Necesita actualizar sus scripts para poder utilizar el Sistema.");

                    var licencia = dc.Licencia.FirstOrDefault();
                    if (licencia == null)
                        throw new Exception("Necesita actualizar sus scripts para poder utilizar el Sistema.");

                    Serial serial;
                    try
                    {
                        var dataSign =
                            TransferUtils.GetObjectFronJsonString(CompressHelper.DeCompressString(licencia.SegundoDato))
                                .ToObject<DataSign>();

                        serial = TransferUtils.GetObjectFronJsonString(ManagerCrypto.CheckSignAndDecrypt(dataSign,
                            CompressHelper.DeCompressString(licencia.UltimoDato),
                            CompressHelper.DeCompressString(licencia.PrimerDato))).ToObject<Serial>();
                    }
                    catch (Exception)
                    {
                        try
                        {
                            licencia.SegundoDato = "";
                            dc.SubmitChanges(TipoSubmit.SinCamposControlNiBitacora);
                        }
                        catch (Exception ex)
                        {
                            try
                            {
                                Logger.Error("Error tratando de blanquear la licencia. Error Real: " + ex.Message);
                            }
                            catch (Exception)
                            {
                                //Problemas con Logger
                            }
                            throw new Exception(
                                "La licencia actual está dañada y no se pudo borrar por favor contacte su informático.");
                        }
                        try
                        {
                            Logger.Error("La licencia actual está dañada.");
                        }
                        catch (Exception)
                        {
                            //Problemas con Logger
                        }

                        return false;
                    }

                    //// Obteniendo los datos de la entidad actual.
                    //var entConfig = dc.Configuracion.FirstOrDefault();
                    //if (entConfig == null)
                    //{
                    //    try
                    //    {
                    //        Logger.Error("No existe configuración en su entidad. Contacte a su informático.");
                    //    }
                    //    catch (Exception)
                    //    {
                    //        //Problemas con Logger
                    //    }

                    //    throw new Exception("No existe configuración en su entidad. Contacte a su informático.");
                    //}

                    try
                    {
                        var estadoLicencia = ChequearParametrosDeLicencia(/*entConfig,*/ serial);

                        if (!string.IsNullOrEmpty(estadoLicencia) && !estadoLicencia.Contains("prórroga") &&
                            !estadoLicencia.Contains("prueba"))
                            throw new LicenciaException(estadoLicencia);
                    }
                    catch (LicenciaException)
                    {
                        throw;
                    }
                    catch (Exception ex)
                    {
                        try
                        {
                            Logger.Error(ex.Message);
                        }
                        catch (Exception)
                        {
                            //Problemas con Logger
                        }
                        throw new Exception(ex.Message);
                    }

                    // Chequeando fecha actual contra ultimo uso.
                    var currentDate = DateTime.Now.Date;
                    if (string.IsNullOrEmpty(licencia.Dato))
                    {
                        try
                        {
                            licencia.Dato =
                                CompressHelper.CompressString(TransferUtils.GetJsonStringFromObject(currentDate));
                            dc.SubmitChanges(TipoSubmit.SinCamposControlNiBitacora);
                        }
                        catch (Exception ex)
                        {
                            try
                            {
                                Logger.Error("Error tratando de cargar el ultimo uso de la licencia. Error Real: " +
                                             ex.Message);
                            }
                            catch (Exception)
                            {
                                //Problemas con Logger
                            }
                        }

                        return true;
                    }

                    DateTime lastUse;
                    try
                    {
                        lastUse = JsonConvert.DeserializeObject<DateTime>(CompressHelper.DeCompressString(licencia.Dato));
                    }
                    catch (Exception ex)
                    {
                        try
                        {
                            Logger.Error("Error tratando de cargar el ultimo uso de la licencia. Error Real: " +
                                         ex.Message);
                        }
                        catch (Exception)
                        {
                            //Problemas con Logger
                        }

                        try
                        {
                            licencia.Dato =
                                CompressHelper.CompressString(TransferUtils.GetJsonStringFromObject(currentDate));
                            dc.SubmitChanges(TipoSubmit.SinCamposControlNiBitacora);
                        }
                        catch (Exception currentDateEx)
                        {
                            try
                            {
                                Logger.Error("Error tratando de cargar el ultimo uso de la licencia. Error Real: " +
                                             currentDateEx.Message);
                            }
                            catch (Exception)
                            {
                                //Problemas con Logger
                            }
                        }

                        return true;
                    }

                    if (lastUse.Date > currentDate.Date)
                    {
                        Logger.Error($"La fecha del servidor no es la correcta para utilizar la licencia proporcionada. Fecha Actual: {currentDate.Date}, último uso: {lastUse.Date}.");
                        throw new Exception($"La fecha del servidor no es la correcta para utilizar la licencia proporcionada. Fecha Actual: {currentDate.Date}, último uso: {lastUse.Date}.");
                    }

                    try
                    {
                        licencia.Dato = CompressHelper.CompressString(TransferUtils.GetJsonStringFromObject(currentDate));
                        dc.SubmitChanges(TipoSubmit.SinCamposControlNiBitacora);
                    }
                    catch (Exception ex)
                    {
                        try
                        {
                            Logger.Error("Error tratando de guardar el ultimo uso de la licencia. Error Real: " +
                                         ex.Message);
                        }
                        catch (Exception)
                        {
                            //Problemas con Logger
                        }
                    }

                    return true;
                }
                catch (LicenciaException ex)
                {
                    Logger.Error(ex);
                    throw;
                }
                catch (Exception ex)
                {
                    Logger.Error(ex);

                    throw new Exception("Error tratando de chequear la licencia." + Environment.NewLine + ex.Message);
                }
            }
        }

        public static string ChequearYSalvarFicheroDeLicencia(string fichero)
        {
            using (var dc = new CajaDataContext())
            {
                try
                {
                    if (dc.Mapping.GetTables().All(e => e.TableName != "dbo.Licencia"))
                        return "Necesita actializar sus scripts para poder utilizar el Sistema.";

                    var licencia = dc.Licencia.FirstOrDefault();

                    if (licencia == null) return "Necesita actualizar sus scripts para poder utilizar el Sistema.";

                    var stringLicencia = string.Empty;

                    if (string.IsNullOrEmpty(stringLicencia))
                    {
                        try
                        {
                            stringLicencia = CargaDatosLicenciaDesdeFichero(fichero);
                        }
                        catch (Exception ex)
                        {
                            try
                            {
                                Logger.Error(ex.Message);
                            }
                            catch (Exception)
                            {
                                //Problemas con Logger
                            }
                            return ex.Message;
                        }
                    }

                    Serial serial;
                    try
                    {
                        var dataSign = TransferUtils.GetObjectFronJsonString(CompressHelper.DeCompressString(stringLicencia)).ToObject<DataSign>();
                        serial = TransferUtils.GetObjectFronJsonString(ManagerCrypto.CheckSignAndDecrypt(dataSign,
                                CompressHelper.DeCompressString(licencia.UltimoDato),
                                CompressHelper.DeCompressString(licencia.PrimerDato))).ToObject<Serial>();
                    }
                    catch (Exception)
                    {
                        try
                        {
                            Logger.Error("El fichero de licencia proporcionado está dañado o no es correcto.");
                        }
                        catch (Exception)
                        {
                            //Problemas con Logger
                        }
                        return "El fichero de licencia proporcionado está dañado o no es correcto.";
                    }

                    //// Obteniendo los datos de la entidad actual.
                    //var entConfig = dc.Configuracion.FirstOrDefault();
                    //if (entConfig == null)
                    //{
                    //    try
                    //    {
                    //        Logger.Error("No existe configuración en su entidad. Contacte a su informático.");
                    //    }
                    //    catch (Exception)
                    //    {
                    //        //Problemas con Logger
                    //    }

                    //    return "No existe configuración en su entidad. Contacte a su informático.";
                    //}

                    try
                    {
                        var estadoLicencia = ChequearParametrosDeLicencia(/*entConfig,*/ serial);

                        if (!string.IsNullOrEmpty(estadoLicencia) && !estadoLicencia.Contains("prórroga") && !estadoLicencia.Contains("prueba")) return estadoLicencia;

                        // Salvo y retorno que la licencia es valida.
                        licencia.SegundoDato = stringLicencia;
                        dc.SubmitChanges(TipoSubmit.SinCamposControlNiBitacora);
                        return null;
                    }
                    catch (Exception ex)
                    {
                        try
                        {
                            Logger.Error(ex.Message);
                        }
                        catch (Exception)
                        {
                            //Problemas con Logger
                        }
                        return ex.Message;
                    }
                }
                catch (Exception ex)
                {
                    Logger.Error(ex);
                    return "Error tratando de chequear la licencia.";
                }
            }
        }

        public static Serial ObtenerDatosLicencia()
        {
            try
            {
                using (var dc = new CajaDataContext())
                {
                    var licencia = dc.Licencia.FirstOrDefault();
                    if (licencia == null) return null;
                    var dataSign = TransferUtils.GetObjectFronJsonString(CompressHelper.DeCompressString(licencia.SegundoDato)).ToObject<DataSign>();
                    Serial serial = TransferUtils.GetObjectFronJsonString(ManagerCrypto.CheckSignAndDecrypt(dataSign,
                            CompressHelper.DeCompressString(licencia.UltimoDato),
                            CompressHelper.DeCompressString(licencia.PrimerDato))).ToObject<Serial>();
                    return serial;
                }
            }
            catch (Exception)
            {
                return null;
            }
        }
    }
}
