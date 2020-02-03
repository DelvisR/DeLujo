using System;
using System.Collections.Generic;
using System.Data.Linq;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Windows.Forms;
using CajaComun;
using CajaComun.Datos;
using CajaComunWin.Controles;
using CajaComunWin.Herramientas;
using CajaTools.Reportes;
using DevExpress.LookAndFeel;
using DevExpress.Utils.Menu;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraPivotGrid;
using DevExpress.XtraSplashScreen;
using Telerik.WinControls.UI;

namespace CajaTools
{
    public partial class Provision : Form
    {
        public static CajaDataContext dc = new CajaDataContext();

        public Provision()
        {
            InitializeComponent();

            var salir = false;

            if (!dc.Turno.Any(s => !s.Cerrado))
            {
                XtraMessageBox.Show(Globales.MsBoxLook(), "No existen Turnos abiertos.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                salir = true;
            } 
            else if (!dc.Configuracion.Any())
            {
                XtraMessageBox.Show(Globales.MsBoxLook(), "No existe Configuración definida.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                salir = true;
            }
            else if (dc.Configuracion.FirstOrDefault().ProcesarMovimientoAlMomento)
            {
                XtraMessageBox.Show(Globales.MsBoxLook(), "Para poder utilizar esta opción debe tener Deshabilitado el \"Procesamiento de Movimientos al Momento\" de la configuración.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                salir = true;
            }
            
            if (salir)
            {
                var proc = Process.GetCurrentProcess();
                proc.Kill();
                return;
            }

            repositoryItemSpinEdit1.Enter += repositoryItem_EnterMouseUp;
            repositoryItemSpinEdit1.MouseUp += repositoryItem_EnterMouseUp;

            var turnos = dc.Turno.Where(t => !t.Cerrado).Select(s => new RadListDataItem((s.Descripcion + " (" + s.FechaInicio + ")"), s.TurnoId)).ToList();

            TurnoRadDropDownList.Items.AddRange(turnos);

            TurnoRadDropDownList.SelectedIndex = 0;
            
            TurnoRadDropDownList.DropDownListElement.ListElement.Font = new Font("Segoe UI", 12f);
            TurnoRadDropDownList.ListElement.ItemHeight = 30;

            AprovisionLayoutMRUEdit.PivotControl = DLUtilPivotGridControl;
            AprovisionLayoutMRUEdit.DContext = dc;

            if (!dc.Provision.Any())
                ActualizarDatosVentasGrid();
            else
            {
                MovimientoDetalleBindingSource.DataSource = dc.Provision;
                DLUtilPivotGridControl.Refresh();
            }

            Left = Top = 0;
            Width = Screen.PrimaryScreen.WorkingArea.Width;
            Height = Screen.PrimaryScreen.WorkingArea.Height;

            DLUtilPivotGridControl.OptionsDataField.EnableFilteringByData = true;
            DLUtilPivotGridControl.BestFit();
        }

        private void repositoryItem_EnterMouseUp(object sender, EventArgs e)
        {
            (sender as TextEdit).SelectAll(); 
        }
        
        private void ActualizarDatosVentasGrid()
        {
            dc.Refresh(RefreshMode.OverwriteCurrentValues);
            
            var turnoId = (int)TurnoRadDropDownList.SelectedValue;

            var data = dc.MovimientoDetalle.Where(w => w.Movimiento.TipoMovimiento.IngresaEfectivo 
                                                        && w.Movimiento.TipoMovimiento.TipoOperacion == (byte)TipoOperacion.Salida
                                                        && w.Movimiento.EstadoRegistro == (byte)EstadoRegistro.Modificado
                                                        && w.Movimiento.TurnoId == turnoId);

            var provision = data.GroupBy(s => new { s.Movimiento.CajaId, s.AreaId, s.ProductoId, s.PrecioCosto, s.Precio })
                .Select(s => new
                {
                    s.Key.CajaId,
                    s.Key.AreaId,
                    s.Key.ProductoId,
                    PrecioVenta = s.Key.Precio,
                    Cantidad = s.Sum(c => c.CantidadProducto),
                    Porciento = 0,
                    s.Key.PrecioCosto
                }).ToList();

            dc.Provision.DeleteAllOnSubmit(dc.Provision);
            dc.SubmitChanges(TipoSubmit.SinBitacora);

            dc.Provision.InsertAllOnSubmit(provision.Select(s => new CajaComun.Datos.Provision
                                                                    {
                                                                        CajaId = s.CajaId,
                                                                        AreaId = s.AreaId,
                                                                        ProductoId = s.ProductoId,
                                                                        PrecioVenta = s.PrecioVenta,
                                                                        PrecioCosto = s.PrecioCosto,
                                                                        Cantidad = s.Cantidad
                                                                    }));
            dc.SubmitChanges(TipoSubmit.SinBitacora);

            MovimientoDetalleBindingSource.DataSource = dc.Provision.ToList();
            //ProvisionPivotGridControl.RefreshData();
            DLUtilPivotGridControl.Refresh();
        }

        private void FiltrarButton_Click(object sender, EventArgs e)
        {
            if (XtraMessageBox.Show(Globales.MsBoxLook(),
                "Perdera los Datos introducidos hasta el momento. ¿Está seguro que desea proceder?",
                "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;                      

            using (new Wait(this, "Obteniendo Datos", "Por favor espere...", true))
            {
                ActualizarDatosVentasGrid();
            }
        }

        private void GenerarButton_Click(object sender, EventArgs e)
        {
            var turnoId = (int)TurnoRadDropDownList.SelectedValue;

            var provision = dc.Provision.Where(s => s.Porciento != 0 && decimal.Truncate(s.Cantidad * s.Porciento / 100) != 0);
            var datos = provision.Select(s => new Ajuste
                                                        {
                                                            CajaId = s.CajaId,
                                                            AreaId = s.AreaId,
                                                            ProductoId = s.ProductoId,
                                                            PrecioCosto = s.PrecioCosto,
                                                            PrecioVenta = s.PrecioVenta,
                                                            Cantidad = s.Ajuste
                                                        }).ToList();

            var conf = dc.Configuracion.FirstOrDefault();

            if (datos.Any())
            {
                if (XtraMessageBox.Show(Globales.MsBoxLook(), "¿Está seguro que desea Proceder?",
                "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;

                ApplicationHelper.Wait(this, "Haciendo magia", "Por favor espere...", true);

                try
                {
                    //Realizo Salva para por si
                    SalvaRestaura.Salvar();

                    //Abro transacción
                    using (var transaction = TransactionHelper.CreateTransactionScope())
                    {
                        //movimientos que se pueden procesar
                        var movimientoDetalles = dc.MovimientoDetalle.Where(w => w.Movimiento.TipoMovimiento.IngresaEfectivo
                                                        && w.Movimiento.TipoMovimiento.TipoOperacion == (byte)TipoOperacion.Salida
                                                        && w.Movimiento.EstadoRegistro == (byte)EstadoRegistro.Modificado
                                                        && w.Movimiento.TurnoId == turnoId).ToList();

                        foreach (var ajuste in datos/*.AsParallel().WithMergeOptions(ParallelMergeOptions.FullyBuffered)*/)
                        {
                            var detalles = movimientoDetalles.Where(s => s.Movimiento.CajaId == ajuste.CajaId && s.AreaId == ajuste.AreaId 
                                                    && s.ProductoId == ajuste.ProductoId && s.PrecioCosto == ajuste.PrecioCosto 
                                                    && s.Precio == ajuste.PrecioVenta);
                           
                            foreach (var detalle in detalles)
                            {
                                var cant = detalle.CantidadProducto > ajuste.Cantidad
                                    ? ajuste.Cantidad
                                    : Math.Abs(detalle.CantidadProducto) > ajuste.Cantidad
                                        ? -ajuste.Cantidad
                                        : detalle.CantidadProducto;

                                if ((detalle.CantidadProducto - cant) == 0)
                                {
                                    dc.MovimientoDetalle.DeleteOnSubmit(detalle);
                                }
                                else
                                    detalle.CantidadProducto -= cant;

                                ajuste.Cantidad -= cant;

                                if (ajuste.Cantidad == 0) break; 
                            }

                        }

                        dc.SubmitChanges(TipoSubmit.SinCamposControlNiBitacora);

                        var movimientos = dc.Movimiento.Where(s=> s.TipoMovimiento.IngresaEfectivo
                                                                    && s.TipoMovimiento.TipoOperacion == (byte)TipoOperacion.Salida
                                                                    && s.EstadoRegistro == (byte)EstadoRegistro.Modificado
                                                                    && s.TurnoId == turnoId);

                        dc.Movimiento.DeleteAllOnSubmit(movimientos.Where(s => !s.MovimientoDetalle.Any()));

                        dc.SubmitChanges(TipoSubmit.SinCamposControlNiBitacora);

                        //Recalculo la propina
                        foreach (var movimiento in movimientos)
                        {
                            if (movimiento.Propina > 0)
                            {
                                var total = movimiento.MovimientoDetalle.Sum(s => s.CantidadProducto*s.Precio);
                                var propina = (total * movimiento.Caja.PorcientoPropina / 100).Redondear(conf.RedondearPropina);

                                //if (movimiento.Propina != propina)
                                    movimiento.Propina = propina;
                            }
                        }

                        //Limpio la declaración de Efectivo
                        dc.DeclaracionEfectivo.DeleteAllOnSubmit(dc.DeclaracionEfectivo.Where(de => de.TurnoId == turnoId));

                        //Limpio las Extracciones de Efectivo
                        dc.ExtraccionEfectivo.DeleteAllOnSubmit(dc.ExtraccionEfectivo.Where(de => de.TurnoId == turnoId));

                        dc.SubmitChanges(TipoSubmit.SinCamposControlNiBitacora);

                        //mostrar reporte

                        transaction.Complete();
                        
                        transaction.Dispose();

                        dc.ExecuteCommand(string.Format("ALTER DATABASE {0} SET RECOVERY SIMPLE;DBCC SHRINKFILE ({1},0);", DataHelper.ObtenerCatalogo(), DataHelper.ObtenerLogDelDataContext(dc)));

                        ApplicationHelper.CloseWait();

                        using (new Wait(this, "Refrescando Datos", "Por favor espere...", true))
                        {
                            ActualizarDatosVentasGrid();
                        }

                        XtraMessageBox.Show(Globales.MsBoxLook(), "Proceso concluido.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    }
                }
                catch (Exception ex)
                {
                    ApplicationHelper.CloseWait();

                    throw new CajaException(ex.Message, ex);
                }
            }
            else
                XtraMessageBox.Show(Globales.MsBoxLook(), "Nada que hacer!!!", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ImprimirExcelButton_Click(object sender, EventArgs e)
        {
            CajaPrintableComponentLink.Component = DLUtilPivotGridControl;

            CajaPrintableComponentLink.Landscape = true;

            CajaPrintableComponentLink.CreateDocument();

            CajaPrintableComponentLink.ShowRibbonPreviewDialog(UserLookAndFeel.Default);
        }

        private void DLUtilPivotGridControl_ShowingEditor(object sender, CancelPivotCellEditEventArgs e)
        {
            var editor = e.RepositoryItem as RepositoryItemSpinEdit;
            if (editor != null)
            {
                editor.MinValue = 0;
                editor.MaxValue = e.DataField == fieldAjuste ? (decimal) e.GetCellValue(fieldCantidad) : 100;
            }
        }

        private void ProvisionPivotGridControl_EditValueChanged(object sender, EditValueChangedEventArgs e)
        {
            var ds = e.CreateDrillDownDataSource();

            var editValue = Convert.ToDecimal(e.Editor.EditValue);

            if (e.DataField == fieldAjuste)
            {
                var cantidad = (decimal)e.GetCellValue(fieldCantidad);
                editValue = cantidad == 0 ? 0 : decimal.Ceiling(editValue / cantidad * 100);
            }

            if (ds.RowCount > 0)
            {
                for (var i = 0; i < ds.RowCount; i++)
                {
                    ds[i][fieldPorciento] = editValue;
                    ds[i][fieldAjuste] = decimal.Floor(Convert.ToDecimal(ds[i][fieldCantidad])*editValue/100);
                }
            }
            
            dc.SubmitChanges(TipoSubmit.SinBitacora);
            DLUtilPivotGridControl.RefreshData();
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            SplashScreenManager.CloseForm(false);
            Enabled = true;
        }

        private void IPVRadButton_Click(object sender, EventArgs e)
        {
            ApplicationHelper.Wait(this, "Obteniendo IPV", "Por favor espere...", true);

            var turnoId = (int)TurnoRadDropDownList.SelectedValue;

            var ipvreponer = new IPVReponer(dc, turnoId);
            ipvreponer.ShowDialog(this);
        }

        private void Provision_Activated(object sender, EventArgs e)
        {
            Enabled = true;
        }

        private void Button_ToolTipTextNeeded(object sender, Telerik.WinControls.ToolTipTextNeededEventArgs e)
        {
            switch (((Telerik.WinControls.UI.RadButtonElement)sender).Text)
            {
                case "&Obtener":
                    e.ToolTipText = "Obtiene las ventas reales efectuadas en el turno";
                    break;
                case "&IPV":
                    e.ToolTipText = "Obtiene el IPV según ajustes realizados previo a la confirmación";
                    break;
                case "&Confirmar":
                    e.ToolTipText = "Confirmar ajustes realizados";
                    break;
                case "Im&primir":
                    e.ToolTipText = "Imprime los vales de ventas consecutivos";
                    break;
                case "&Ver":
                    e.ToolTipText = "Muestra el Informe del resultado";
                    break;
            }
            using (var graphics = this.CreateGraphics())
            {
                var rowSize = graphics.MeasureString(e.ToolTipText, this.Font).ToSize();
                //e.Offset = new Size(-e.ToolTipText.Length, 0);
                e.Offset = new Size(-rowSize.Width, 0);
            }
        }

        private void ImprimirValesButton_Click(object sender, EventArgs e)
        {
            var imprimir = new ImprimirVales((int)TurnoRadDropDownList.SelectedValue);

            imprimir.ShowDialog(this);
        }
    }

    class Ajuste
    {
        public int? CajaId { get; set; }
        public int AreaId { get; set; }
        public int ProductoId { get; set; }
        public decimal PrecioCosto { get; set; }
        public decimal PrecioVenta { get; set; }
        public decimal Cantidad { get; set; }
    }

    
}
