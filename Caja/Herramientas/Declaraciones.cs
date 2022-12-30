using System;
using System.Drawing;
using System.Linq;
using Caja.Interfaces;
using CajaComun.Datos;
using DevExpress.LookAndFeel;

namespace Caja.Herramientas
{
    #region VARIABLES GLOBALES

    public static class Globales
    {
        public static bool EstaViolada { get; set; }

        //public static string EsPrueba { get; set; }
        public static string Fecha { get; set; }
        public static byte NoCajaPorDefecto { get; set; }
        
        public static Principal PantallaPrincipal { get; set; }

        public static Turno Turno 
        { 
            get { return CajaComun.GlobalesComunes.TurnoActual; }
            set
            {
                CajaComun.GlobalesComunes.TurnoActual = value;

                if (PantallaPrincipal !=null)
                {
                    PantallaPrincipal.FechaInicioTurnoLabel.Text = value != null
                                                                       ? "Turno: " + Turno.Descripcion + " (" + Turno.FechaInicio.ToString("ddd, d MMM yyyy h:mm t") + ")"
                                                                       : String.Empty;
                    if (value!=null && !String.IsNullOrEmpty(value.Cajas))
                    {
                        var cajasIds = value.Cajas.Split(new[] { ',', ' ' }, StringSplitOptions.RemoveEmptyEntries).Select(n => Convert.ToInt32(n)).ToList();
                        var cajasDescripcion = new CajaDataContext().Caja.Where(s => cajasIds.Contains(s.CajaId)).Select(s => s.Descripcion).ToList().Aggregate((s, next) => s + ", " + next);
                        PantallaPrincipal.CajaToolTipController.SetToolTip(PantallaPrincipal.FechaInicioTurnoLabel, "Turno Limitado a Caja(s): " + cajasDescripcion);
                    }
                    else
                        PantallaPrincipal.CajaToolTipController.SetToolTip(PantallaPrincipal.FechaInicioTurnoLabel, "");

                    PantallaPrincipal.CreaMenu();
                }
            }
        }

        public static CajaComun.Datos.Caja NoCaja
        {
            get { return CajaComun.GlobalesComunes.CajaActual; }
            set
            {
                CajaComun.GlobalesComunes.CajaActual = value;

                if (PantallaPrincipal != null)
                {
                    PantallaPrincipal.CajaLabel.Text = value != null
                                                                       ? "Caja: " + NoCaja.NoCaja + " <<" + NoCaja.Descripcion + ">>"
                                                                       : String.Empty;
                    PantallaPrincipal.CreaMenu();
                }
            }
        }

        public static string Version
        {
            get { return AssemblyAttributeAccessors.AssemblyCompany + ". Versión " + AssemblyAttributeAccessors.AssemblyVersion; }
        }

        //public static UserLookAndFeel MsBoxLook(string skinName = "McSkin")
        //{
        //    return new UserLookAndFeel(null) { UseDefaultLookAndFeel = false, SkinName = skinName };
        //}
    }

    #endregion

    #region Estructuras adicionales
    
    public struct Pedidos
    {
        public int ProductoId { get; set; }
        public int AreaId { get; set; }
        public string area { get; set; }
        public string caja { get; set; }
        public string codigo { get; set; }
        public string descripcion { get; set; }
        public string um { get; set; }
        public decimal PrecioCosto { get; set; }
        public decimal Precio { get; set; }
        public decimal CantidadProducto { get; set; }
        public decimal Porciento { get; set; }
    }

    public class ComboDataItem
    {
        private byte valor;
        private string texto = "";
        private Image imagen;

        public ComboDataItem(byte valor, string texto, Image imagen)
        {
            this.valor = valor;
            this.texto = texto;
            this.imagen = imagen;
        }

        public byte Valor
        {
            get { return valor; }
        }

        public string Texto
        {
            get { return texto; }
        }

        public Image Imagen
        {
            get { return imagen; }
        }
    }

    public struct Ventas
    {
        public bool Factura { get; set; }
        public string Caja { get; set; }
        public decimal Propina { get; set; }
        public decimal Descuento { get; set; }
        public string Area { get; set; }
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public decimal Precio { get; set; }
        public decimal Cantidad { get; set; }
        public decimal Importe { get; set; }
    }

    public struct ProductosVentas
    {
        public string Area { get; set; }
        public string TipoArea { get; set; }
        public string CodigoProducto { get; set; }
        public string Um { get; set; }
        public decimal PrecioVenta { get; set; }
        public decimal Cantidad { get; set; }
    }
    public struct InventarioCompras
    {
        public string NombreArea { get; set; }
        public string Categoria { get; set; }
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public string UM { get; set; }
        public decimal PrecioCosto { get; set; }
        public decimal PrecioVenta { get; set; }
        public decimal Cantidad { get; set; }
        public decimal CantidadInicial { get; set; }
        public decimal PromedioVenta { get; set; }
        public decimal StockMax { get; set; }
        public decimal StockMin { get; set; }
        public decimal PuntoPedido { get; set; }
        public decimal CantidadPedido { get; set; }
        public int Dias { get; set; }

    }

    #endregion
}
