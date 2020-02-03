using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using Caja.Controles;
using Caja.Herramientas;
using CajaComun.Datos;
using CajaComunWin.Herramientas;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using Telerik.WinControls.UI;
using Globales = Caja.Herramientas.Globales;

namespace Caja.Interfaces
{
    public partial class ExportarVentas : Form
    {
        private CajaDataContext dc = new CajaDataContext();
        public ExportarVentas()
        {
            InitializeComponent();
        }

        //private void ExaminarButton_Click(object sender, EventArgs e)
        //{
        //    var openFileDialog = new OpenFileDialog();
        //    if (openFileDialog.ShowDialog() == DialogResult.OK)
        //    {
        //        FicherotextBox.Text = openFileDialog.FileName;
        //        //openFileDialog.Filter = "CSV document(*.csv)|*.csv";
        //        fichero = openFileDialog.SafeFileName;
        //    }
        //    //if (Path.GetExtension(openFileDialog.FileName) != ".csv")
        //    //    XtraMessageBox.Show(CajaComunWin.Herramientas.Globales.MsBoxLook(), "Debe de seleccionar un archivo correcto.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //}
        private void EncriptaradButton_Click(object sender, EventArgs e)
        {
            var turno = TurnoRadDropDownList.SelectedValue as Turno;
            var textoMsg = "Se exportaron las ventas de la Áreas.. a los documentos:"+ "\r" + "\n";
            using (new Wait(Globales.PantallaPrincipal, "Exportando Ventas", "Por favor espere...", true))
            {
                var turnoId= turno.TurnoId;
                //buscar todas las ventas del turno
                var ventas =
                    dc.MovimientoDetalle.Where(w => w.Movimiento.TurnoId == turnoId && w.Movimiento.TipoMovimiento.IngresaEfectivo)
                        .GroupBy(g => new
                                          {g.Area,
                                              g.Producto,g.Precio
                                          })
                        .Select(s => new ProductosVentas
                                         {
                                            Area =s.Key.Area.Codigo,
                                            TipoArea = s.Key.Area.TipoArea.Codigo,
                                            Um = s.Key.Producto.UnidadMedida.Abreviatura,
                                            CodigoProducto = s.Key.Producto.Codigo,
                                            Cantidad = s.Sum(sm=> sm.CantidadProducto),
                                            PrecioVenta = s.Key.Precio
                                         }).ToList().OrderBy(o=> o.Area);
                 var areas = ventas.GroupBy(g => new { g.Area }).Select(s=> new {s.Key.Area}).ToList().OrderBy(o=> o.Area);
                    foreach (var area in areas)
                    {
                        //coger el consecutivo del área
                        var firstOrDefault = dc.Area.FirstOrDefault(w => w.Codigo == area.Area);
                        var consecutivo = firstOrDefault != null && firstOrDefault.ConsecutivoFactura == null ? "00" : firstOrDefault.ConsecutivoFactura;
                        var tamConsecutivo = consecutivo.Length;
                        consecutivo = (int.Parse(consecutivo) + 1).ToString().PadLeft(tamConsecutivo,'0');
                        var areaconsecutivo = area.Area.Trim()+ consecutivo.Trim() +turno.FechaInicio.Year.ToString().Substring(2, 2).Trim();
                        var areaSel = area.Area;
                        List<ProductosVentas> productosVentase = new List<ProductosVentas>();
                        productosVentase =ventas.Where(w => w.Area == areaSel).ToList();  
                        //Mandar a crear la factura
                        var fichero = dc.Configuracion.FirstOrDefault().CaminoExportacion;
                        Utilidades.ExportarVentas(fichero, areaconsecutivo, productosVentase );
                        var texto = "Área-" + area.Area.Trim() + "- Exportacion:B" + areaconsecutivo + "\r" + "\n";
                        textoMsg = textoMsg + texto;
                        //actualizar el consecutivo en el area
                        var areaCon = new Area();
                        areaCon = dc.Area.FirstOrDefault(w => w.Codigo == area.Area);areaCon.ConsecutivoFactura = consecutivo;
                        dc.SubmitChanges();
                    }
            }

            XtraMessageBox.Show(CajaComunWin.Herramientas.Globales.MsBoxLook(), textoMsg);
        }

        private void ExportarVentas_Load(object sender, EventArgs e)
        {
            var turnos = dc.Turno.OrderByDescending(o=> o.FechaInicio).Select(s => new RadListDataItem((s.Descripcion + " (Fecha -> " + s.FechaInicio + ")"), s)).ToList();
            TurnoRadDropDownList.Items.AddRange(turnos);
            
            }
    }
}
