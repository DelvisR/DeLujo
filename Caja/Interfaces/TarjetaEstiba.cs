using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Caja.Controles;
using Caja.Herramientas;
using CajaComun;
using CajaComun.Datos;
using CajaComunWin.Herramientas;
using DevExpress.Skins;
using DevExpress.Utils;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Views.Grid.ViewInfo;
using Globales = Caja.Herramientas.Globales;
using Inventario = CajaComun.Datos.Inventario;
using Movimiento = CajaComun.Datos.Movimiento;

namespace Caja.Interfaces
{
    public partial class TarjetaEstiba : Form
    {
        private CajaDataContext dc = new CajaDataContext();

        private struct Estiba
        {
            public int Id { get; set; }            
            public int MovimientoId { get; set; }
            public string TipoMovimiento { get; set; }
            public string NoDoc { get; set; }
            public string DocOrigen { get; set; }
            public DateTime Fecha { get; set; }
            public decimal Costo { get; set; }
            //public decimal InvInicial { get; set; }
            public decimal Entrada { get; set; }
            public decimal Salida { get; set; }
            public decimal InvFinal { get; set; }
            public string EnviaRecibe { get; set; }
            public string Usuario { get; set; }
        }
        
        public TarjetaEstiba()
        {
            if (!HayInventario())
                throw new CajaException("No existen Movimientos de Productos");

            InitializeComponent();
           

            var currentSkin = GridSkins.GetSkin(TarjetaGridControl.LookAndFeel.ActiveLookAndFeel);
            var element = currentSkin[GridSkins.SkinViewCaption];
            element.Color.BackColor = Color.DarkSeaGreen;
        }
        private bool HayInventario()
        {
            var fecha= dc.Movimiento.ToList();
            return fecha.Count>0;
        }
       private void TarjetaEstiba_Load(object sender, EventArgs e)
        {
            FDesderadDateTimePicker.Value = dc.Movimiento.Min(f => f.FechaModificado); 
            FHastaradDateTimePicker.Value = dc.Movimiento.Max(f => f.FechaModificado);
            //FHastaradDateTimePicker.Value = Globales.Turno == null ? AppHelper.ObtenerFechaServerSql(dc) : Globales.Turno.FechaInicio;

            InventarioBindingSource.DataSource = dc.Inventario;
       }

        private void ImprimirExcelButton_Click(object sender, EventArgs e)
        {
            DevExpressHelper.ShowPreview(TarjetaGridControl, "Tarjeta de Estiba", true);
        }

        /// <summary>
        /// Calcular la Tarjeta de Estiba
        /// </summary>
        private void ActualizaEstiba()
        {
            //borrar el grid
            TarjetaGridControl.DataSource = "";

            var view = ProductosearchLookUpEdit.Properties.View;
            var inventario = view.GetFocusedRow() as Inventario;


            var resultado = new List<Estiba>();

            //parto de la cantidad inicial fijada por el ultimo cierre
            var cantReferencia = inventario.CantidadInicial;

            //Busco todos los movimientos cerrados desde la fecha inicial y los recorro en orden inverso
            var movimientosCerrados = dc.MovimientoDetalleReal.Where(s => s.TurnoCerrado && s.FechaMovimiento >= FDesderadDateTimePicker.Value).OrderByDescending(s => s.Id).ToList();

            foreach (var mov in movimientosCerrados.Where(s => s.ProductoId == inventario.ProductoId && s.AreaId == inventario.AreaId)
                                           .GroupBy(s => new { s.Id, s.MovimientoId, s.TipoMovimiento, s.NoMovimiento, s.Usuario, s.Costo, s.Documento, s.FechaMovimiento, s.Operacion, s.Envia, s.Recibe })
                                           .Select(s => new { s.Key.Id, s.Key.MovimientoId, s.Key.TipoMovimiento, s.Key.NoMovimiento, s.Key.Usuario, s.Key.Costo, s.Key.Documento, s.Key.Operacion, s.Key.FechaMovimiento, s.Key.Envia, s.Key.Recibe, Cantidad = s.Sum(q => q.Cantidad) }))
            {
                var entradas = mov.Operacion == "Entrada" ? mov.Cantidad : 0;
                var salidas = mov.Operacion == "Salida" ? mov.Cantidad : 0;
                var invInicial = cantReferencia - entradas + salidas;
                
                resultado.Add(new Estiba
                                  {
                                      Id = mov.Id,
                                      MovimientoId = mov.MovimientoId,
                                      TipoMovimiento = mov.TipoMovimiento,
                                      Usuario =  mov.Usuario,
                                      NoDoc = mov.NoMovimiento,
                                      DocOrigen = mov.Documento,
                                      Costo = mov.Costo,
                                      Fecha = mov.FechaMovimiento,
                                      InvFinal = cantReferencia,
                                      Entrada = entradas,
                                      Salida = salidas,
                                      EnviaRecibe = mov.Operacion == "Entrada" ? mov.Envia : mov.Recibe
                });

                cantReferencia = invInicial;
            }

            //Pongo Caption de la View
            TarEstibaGridView.ViewCaption = "Área: " + inventario.Area.Abreviatura + "      Producto: " + inventario.Producto.Codigo + " - " + inventario.Producto.Nombre + "      Costo: " + inventario.Producto.PrecioCosto + "      Saldo Inicial: " + cantReferencia.ToString("# ### ### ##0.00000");
            //Establezco nuevamente la cantidad de donde parto para recorrer los mov no cerrados
            cantReferencia = inventario.CantidadInicial;

            //Busco todos los movimientos sin cerrar de los turnos abiertos
            var movimientosActuales = dc.MovimientoDetalleReal.Where(s => !s.TurnoCerrado 
                                                                && s.FechaMovimiento >= FDesderadDateTimePicker.Value
                                                                && s.FechaMovimiento <= FHastaradDateTimePicker.Value).OrderBy(s => s.Id).ToList(); 
            
            var usuarios = dc.Usuario.Select(s => new KeyValuePair<int, string>(s.UsuarioId, s.NombreUsuario)).ToList();
            
            Movimiento.ObtenerMovimientosArbol(FDesderadDateTimePicker.Value, FHastaradDateTimePicker.Value, usuarios, ref movimientosActuales);

            foreach (var mov in movimientosActuales.Where(s => s.ProductoId == inventario.ProductoId && s.AreaId == inventario.AreaId)
                                           .GroupBy(s => new { s.Id, s.MovimientoId, s.TipoMovimiento, s.NoMovimiento, s.Usuario, s.Costo, s.Documento, s.FechaMovimiento, s.Operacion, s.Envia, s.Recibe })
                                           .Select(s => new { s.Key.Id, s.Key.MovimientoId, s.Key.TipoMovimiento, s.Key.NoMovimiento, s.Key.Usuario, s.Key.Costo, s.Key.Documento, s.Key.Operacion, s.Key.FechaMovimiento, s.Key.Envia, s.Key.Recibe, Cantidad = s.Sum(q => q.Cantidad) }))
            {
                var entradas = mov.Operacion == "Entrada" ? mov.Cantidad : 0;
                var salidas = mov.Operacion == "Salida" ? mov.Cantidad : 0;
                var invFinal = cantReferencia + entradas - salidas;

                resultado.Add(new Estiba
                {
                    Id = mov.Id,
                    MovimientoId = mov.MovimientoId,
                    TipoMovimiento = mov.TipoMovimiento,
                    Usuario = mov.Usuario,
                    NoDoc = mov.NoMovimiento,
                    DocOrigen = mov.Documento,
                    Costo = mov.Costo,
                    Fecha = mov.FechaMovimiento,
                    Entrada = entradas,
                    Salida = salidas,
                    InvFinal = invFinal,
                    EnviaRecibe = mov.Operacion == "Entrada" ? mov.Envia : mov.Recibe
                });
                
                cantReferencia = invFinal;
            }

            //Filtro el resultado descartando todos los movimientos que quedan por fuera de la fecha máxima suministrada
            TarjetaGridControl.DataSource = resultado.Where(s => s.Fecha <= FHastaradDateTimePicker.Value).OrderBy(s=>s.Id);

            TarEstibaGridView.BestFitColumns(true);
        }

        private void FiltrarButton_Click(object sender, EventArgs e)
        {
            using (new Wait(Globales.PantallaPrincipal, "Obteniendo Datos", "Por favor espere...", true))
            {
                ActualizaEstiba();
            }
        }

        private void Button_ToolTipTextNeeded(object sender, Telerik.WinControls.ToolTipTextNeededEventArgs e)
        {
            switch (((Telerik.WinControls.UI.RadButtonElement)sender).Text)
            {
                case "&Filtrar":
                    e.ToolTipText = "Muestra el Informe con el rango de fechas seleccionadas";
                    break;
                case "&Imprimir":
                    e.ToolTipText = "Muestra el Informe en Vista Previa listo para Imprimir";
                    break;
            }
            using (var graphics = this.CreateGraphics())
            {
                var rowSize = graphics.MeasureString(e.ToolTipText, this.Font).ToSize();
                //e.Offset = new Size(-e.ToolTipText.Length, 0);
                e.Offset = new Size(-rowSize.Width, 0);
            }
        }

        private void ProductosearchLookUpEdit_EditValueChanged(object sender, EventArgs e)
        {
            FiltrarButton.Enabled = true;
        }


        private void TarEstibaGridView_Click(object sender, EventArgs e)
        {
            var ee = e as MouseEventArgs;
            var view = sender as GridView;
            var hInfo = view.CalcHitInfo(ee.X, ee.Y);
            if (hInfo.InRowCell && hInfo.Column.ColumnEdit == repositoryItemHyperLinkEdit1)
            {
                var cellValue = view.GetRowCellValue(hInfo.RowHandle, "MovimientoId");

                var movimiento = dc.Movimiento.FirstOrDefault(m => m.MovimientoId == (int) cellValue);

                if (movimiento != null)
                    DevExpressHelper.ImprimirMovimiento(this, dc, movimiento);
            }
        }
    }
}
