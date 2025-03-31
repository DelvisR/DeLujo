using CajaComun.Datos;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization;

namespace CajaComun
{
    public class CajaException : Exception
    {
        /// <summary>
        /// Just create the exception
        /// </summary>
        public CajaException()
            : base()
        {
        }

        /// <summary>
        /// Create the exception with description
        /// </summary>
        /// <param name="message">Exception description</param>
        public CajaException(String message)
            : base(message)
        {
        }

        /// <summary>
        /// Create the exception with description and inner cause
        /// </summary>
        /// <param name="message">Exception description</param>
        /// <param name="innerException">Exception inner cause</param>
        public CajaException(String message, Exception innerException)
            : base(message, innerException)
        {
        }

        /// <summary>
        /// Create the exception from serialized data.
        /// Usual scenario is when exception is occured somewhere on the remote workstation
        /// and we have to re-create/re-throw the exception on the local machine
        /// </summary>
        /// <param name="info">Serialization info</param>
        /// <param name="context">Serialization context</param>
        protected CajaException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }
    }

    public class LicenciaException : Exception
    {
        /// <summary>
        /// Just create the exception
        /// </summary>
        public LicenciaException()
            : base()
        {
        }

        /// <summary>
        /// Create the exception with description
        /// </summary>
        /// <param name="message">Exception description</param>
        public LicenciaException(String message)
            : base(message)
        {
        }

        /// <summary>
        /// Create the exception with description and inner cause
        /// </summary>
        /// <param name="message">Exception description</param>
        /// <param name="innerException">Exception inner cause</param>
        public LicenciaException(String message, Exception innerException)
            : base(message, innerException)
        {
        }

        /// <summary>
        /// Create the exception from serialized data.
        /// Usual scenario is when exception is occured somewhere on the remote workstation
        /// and we have to re-create/re-throw the exception on the local machine
        /// </summary>
        /// <param name="info">Serialization info</param>
        /// <param name="context">Serialization context</param>
        protected LicenciaException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }
    }

    #region Enumerados

    public class ActivoAttribute : Attribute
    {
        public bool Activo { get; set; }

        public ActivoAttribute(bool activo)
        {
            Activo = activo;
        }
    }

    [DataObject]
    public static class Enumerado
    {
        /// <summary>
        /// Devuelve el valor del Atributo Activo del valor del enumerado
        /// Si no tiene dicho atributo devuelve True.
        /// </summary>
        /// <param name="value">valor del enumerado Ej. TipoAcceso.Lectura</param>
        /// <returns></returns>
        public static bool ActiveValue(this Enum value)
        {
            var fi = value.GetType().GetField(value.ToString());

            var attributes = (ActivoAttribute[])fi.GetCustomAttributes(typeof(ActivoAttribute), false);

            return !(attributes.Length > 0) || attributes[0].Activo;
        }

        /// <summary>
        /// Devuelve el valor del Atributo Description del valor del enumerado
        /// Si no tiene dicho atributo devuelve el valor convertido a cadena.
        /// </summary>
        /// <param name="value">valor del enumerado Ej. TipoAcceso.Lectura</param>
        /// <returns></returns>
        public static string StringValue(this Enum value)
        {
            FieldInfo fi = value.GetType().GetField(value.ToString());

            if (fi == null) return String.Empty;

            var attributes = (DescriptionAttribute[])fi.GetCustomAttributes(typeof(DescriptionAttribute), false);

            return (attributes.Length > 0) ? attributes[0].Description : value.ToString();
        }

        /// <summary>
        /// Devuelve el valor del Enumerado (String), si el Enumerado tiene el Atributo Description puesto, devuelve el valor del atributo.
        /// Si hay algún error en el nombre del Enumerado o el valor fuera del rango de los posibles valores del Enumerado devuelve String.Empty
        /// </summary>
        /// <param name="enumer">Enumerado del Tipo FullPath Ejemplo: "Zeus.Comun.EstadoNomenclador", "Zeus.Comun.GruposBalanceGeneral"</param>
        /// <param name="value">valor del Enumerado. Ejemplo: "0", "1", etc</param>
        /// <returns></returns>
        public static string StringValue(string enumer, string value)
        {
            var enu = Type.GetType(enumer);

            if (enu == null) return String.Empty;

            var val = Enum.Parse(enu, value) as Enum;

            return val.StringValue();
        }

        /// <summary>
        /// Se le entra el nombre en forma de cadena de un enumerado y Devuelve una lista de KeyValuePair que luego 
        /// puede ser usado como datasource 
        /// de cualquier Combobox,  ejemplo:  DevolverEnumarado.EnumToList("Zeus.Comun.EstadoNomenclador", true)
        /// Original por Delvis
        /// </summary>
        /// <param name="enumer">Ej.: "Zeus.Comun.EstadoNomenclador"</param>
        /// <param name="soloActivos">Solo devuelve los Enumerados que tienen atributo activo</param>
        /// <returns>Lista de KeyValuePair con Propiedades: Value y Key</returns>
        [DataObjectMethod(DataObjectMethodType.Select, true)]
        public static List<KeyValuePair<byte, string>> EnumToList(String enumer, bool soloActivos)
        {

            var enu = Type.GetType(enumer);

            if (enu != null)
            {
                var enumerados = (from Enum valor in Enum.GetValues(enu) where !soloActivos || valor.ActiveValue() select new { valor, nombre = valor.StringValue() });

                return enumerados.Select(enumerado => new KeyValuePair<byte, string>(Convert.ToByte(enumerado.valor), enumerado.nombre)).ToList();
            }

            return new List<KeyValuePair<byte, string>>();
        }
    }

    public enum EstadoRegistro : byte
    {
        Activo = 1,
        Borrado = 2,
        Inactivo = 3,
        [Activo(false)]
        Modificado = 4,
        [Activo(false)]
        Pendiente = 5,
        [Activo(false)]
        NoVisible = 6
    }

    public enum TipoFichero : byte
    {
        Nomencladores,
        Ventas,
        Transferencias,
        Teléfono
    }

    public enum PagoSegun : byte
    {
        IngresosArea = 1,
        IngresosTotales = 2,
        UtilidadArea = 3,
        UtilidadTotal = 4,
    }
    public enum TipoNotificacion : byte
    {
        Ninguna,
        Informacion,
        Ok,
        Alerta,
        Error
    }

    public enum TipoPermiso : byte
    {
        Lectura = 1,
        [Description("Modificación")]
        Modificacion
    }

    public enum TipoClienteSuministrador : byte
    {
        Cliente = 1,
        Suministrador,
        Ambos
    }

    public enum TipoNomenclador : byte
    {
        [Description("Ninguna")]
        Ninguno = 0,
        Area,
        Suministrador,
        Cliente
    }

    public enum TipoBilleteMenudo : byte
    {
        Billetes = 1,
        Menudo
    }

    public enum TipoOperacion : byte
    {
        Entrada = 1,
        Salida = 2,
    }

    public enum OperacionesDatos : byte
    {
        Ninguno = 0,
        Eliminar = 1,
        Adicionar = 2,
        Modificar = 3,
        Otros = 4
    }

    public enum TipoRedondeo : byte
    {
        Predeterminado,
        Superior,
        [Description("Superior Múltiplo Cercano a 0.05")]
        SuperiorCercano05,
        Inferior,
        [Description("Inferior Múltiplo Cercano a 0.05")]
        InferiorCercano05
    }

    /// <summary>
    /// Condición que debe cumplir un menú para poder estar activo (Necesita que exista una Apertura, Necesita que exista un Cierre, etc
    /// </summary>
    public enum AperturaCierre : byte
    {
        Nada,
        Apertura,
        Cierre
    }

    [Flags]
    public enum TipoSubmit : byte
    {
        Directo = 0,
        SinCamposControl = 1,
        SinBitacora = 2,
        CamposControlyBitacora = 4,
        SinCamposControlNiBitacora = SinCamposControl | SinBitacora
    }

    public enum GrupoEstadoResultado : byte
    {
        Ninguno = 0,
        Ingresos,
        Minoraciones,
        Costos,
        Gastos
    }
    #endregion

    public static class GlobalesComunes
    {
        //public static bool ChequearSeguridad { get; set; }
        //public static bool ChequearLicencia { get; set; }

        public static Usuario UsuarioActual
        {
            get { return _usuarioActual ?? new CajaDataContext().Usuario.FirstOrDefault(s => s.UsuarioId == 0); }
            set => _usuarioActual = value;
        }

        public static Turno TurnoActual { get; set; }

        public static Caja CajaActual { get; set; }

        private static string _sqlServer;
        private static Usuario _usuarioActual;

        public static string SqlServer
        {
            get => string.IsNullOrEmpty(_sqlServer) ? @"." : _sqlServer;
            set => _sqlServer = value;
        }
    }

    #region Otras Estructuras
    public struct DatosIPV
    {
        public int TurnoId { get; set; }
        public int AreaId { get; set; }
        public string Area { get; set; }
        public string Categoria { get; set; }
        public int ProductoId { get; set; }
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public string UM { get; set; }
        public decimal PrecioCosto { get; set; }
        public string Movimiento { get; set; }
        public decimal Cantidad { get; set; }
        public int Orden { get; set; }
    }

    public struct ProductosParaVenta
    {
        public Area Area { get; set; }
        public Area AreaSolicitud { get; set; }
        public Producto Producto { get; set; }
        public decimal Costo { get; set; }
        public decimal Cantidad { get; set; }
    }

    #endregion
}
