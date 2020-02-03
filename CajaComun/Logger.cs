using System;
using System.Net;
using NLog;

namespace CajaComun
{
    /// <summary>
    /// Clase para el uso de NLog para el seguimiento de trazas de desarrollo y errores de sistema.
    /// </summary>
    public class Logger
    {
        /// <summary>
        /// Instancia para la gestion de logs.
        /// </summary>
        private static readonly NLog.Logger Log = InitializeLog();

        /// <summary>
        /// Metodo para inicialiar la clase de gestion de logs.
        /// </summary>
        /// <returns></returns>
        private static NLog.Logger InitializeLog()
        {
            SetupInvalidCerts();
            return LogManager.GetCurrentClassLogger();
        }

        /// <summary>
        /// Provee un metodo para permitir el uso de servidores SMTP con certificados SSL inválidos.
        /// NOTA: Esto es una vulnerabilidad debido a que pueden existir ataques de (Man-In-The-Middle).
        /// Pero hasta ahora no se ha podido resolver el tema de la validación de los certificados en Artex.
        /// </summary>
        private static void SetupInvalidCerts()
        {
            ServicePointManager.ServerCertificateValidationCallback = (s, certificate, chain, sslPolicyErrors) => true;
        }

        /// <summary>
        /// Permite generar una entrada de tipo INFO al registro de trazas.
        /// </summary>
        /// <param name="input">Objeto o valor a loggear.</param>
        public static void Info(object input)
        {
            Log.Info(input);
        }

        /// <summary>
        /// Permite generar una entrada de tipo INFO al registro de trazas.
        /// </summary>
        /// <typeparam name="TArgument"></typeparam>
        /// <param name="message">Mensaje a mostrar</param>
        /// <param name="argument">Objeto o valor a loggear.</param>
        public static void Info<TArgument>(string message, TArgument argument)
        {
            Log.Info(message, argument);
        }

        /// <summary>
        /// Permite generar una entrada de tipo DEBUG al registro de trazas.
        /// </summary>
        /// <param name="input">Objeto o valor a loggear.</param>
        public static void Debug(object input)
        {
            Log.Debug(input);
        }

        /// <summary>
        /// Permite generar una entrada de tipo DEBUG al registro de trazas.
        /// </summary>
        /// <typeparam name="TArgument"></typeparam>
        /// <param name="message">Mensaje a mostrar</param>
        /// <param name="argument">Objeto o valor a loggear.</param>
        public static void Debug<TArgument>(string message, TArgument argument)
        {
            Log.Debug(message, argument);
        }

        /// <summary>
        /// Permite generar una entrada de tipo WARM al registro de trazas.
        /// </summary>
        /// <param name="input">Objeto o valor a loggear.</param>
        public static void Warn(object input)
        {
            Log.Warn(input);
        }

        /// <summary>
        /// Permite generar una entrada de tipo WARM al registro de trazas. 
        /// Este método permite visualizar una excepción en toda su magnitud.
        /// </summary>
        /// <param name="exception">Excepción a loggear.</param>
        public static void Warn(Exception exception)
        {
            Log.Warn(exception);
        }

        /// <summary>
        /// Permite generar una entrada de tipo ERROR al registro de trazas.
        /// </summary>
        /// <param name="input">Objeto o valor a loggear.</param>
        public static void Error(object input)
        {
            Log.Error(input);
        }

        /// <summary>
        /// Permite generar una entrada de tipo ERROR al registro de trazas. 
        /// Este método permite visualizar una excepción en toda su magnitud.
        /// </summary>
        /// <param name="exception">Excepción a loggear.</param>
        public static void Error(Exception exception)
        {
            Log.Error(exception);
        }
    }
}
