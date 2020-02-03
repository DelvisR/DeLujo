using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Caja.Controles;
using Caja.Herramientas;
using CajaComun;
using CajaComun.Datos;
using CajaComunWin.Herramientas;
using DevExpress.Utils.Menu;
using DevExpress.XtraEditors;
using DevExpress.XtraPivotGrid;
using Telerik.WinControls.UI;
using Globales = Caja.Herramientas.Globales;

namespace Caja.Interfaces
{
    public partial class Provision : Form
    {
        private CajaDataContext dc = new CajaDataContext();

        public Provision()
        {
            InitializeComponent();
            repositoryItemCalcEdit1.Enter += repositoryItemCalcEdit1_Enter;
            repositoryItemCalcEdit1.MouseUp += repositoryItemCalcEdit1_Enter;

            var turnos = dc.Turno.OrderBy(t => t.Cerrado).ThenByDescending(s => s.FechaCierre).Select(s => new RadListDataItem((s.Descripcion + " (" + (s.Cerrado ? "Cerrado -> " + s.FechaCierre : "Abierto -> " + s.FechaInicio) + ")"), s.TurnoId)).ToList();

            TurnoRadDropDownList.Items.AddRange(turnos);
            TurnoRadDropDownList.Items.Insert(0, new RadListDataItem { Value = 0, Text = "Según Filtro Fecha" });

            TurnoRadDropDownList.SelectedIndex = 0;

            TurnoRadDropDownList.DropDownListElement.ListElement.Font = new Font("Segoe UI", 12f);
            TurnoRadDropDownList.ListElement.ItemHeight = 30;

            var fecha = AppHelper.ObtenerFechaServerSql(dc);

            FDesdeVtasDateTimePicker.Value = Globales.Turno != null ? Globales.Turno.FechaInicio : fecha;

            FHastaVtaDateTimePicker.Value = dc.Movimiento.Any() ? dc.Movimiento.Max(f => f.FechaModificado) : fecha;

            AprovisionLayoutMRUEdit.PivotControl = ProvisionPivotGridControl;
            AprovisionLayoutMRUEdit.DContext = dc;

            if (!dc.Provision.Any())
                ActualizarDatosVentasGrid();
            else
                MovimientoDetalleBindingSource.DataSource = dc.Provision;

            ProvisionPivotGridControl.OptionsDataField.EnableFilteringByData = true;

        }

        void repositoryItemCalcEdit1_Enter(object sender, EventArgs e)
        {
            (sender as TextEdit).SelectAll();
        }
        
        private void ActualizarDatosVentasGrid()
        {
            var data = dc.MovimientoDetalle.Where(w => w.Movimiento.TipoMovimiento.IngresaEfectivo 
                                                        && w.Movimiento.TipoMovimiento.TipoOperacion == (byte)TipoOperacion.Salida
                                                        && w.Movimiento.EstadoRegistro != (byte)EstadoRegistro.Pendiente
                                                        && w.Movimiento.EstadoRegistro != (byte)EstadoRegistro.Borrado 
                                                        && !w.Producto.NoInventariado);

            var turnoId = (int)TurnoRadDropDownList.SelectedValue;

            if (turnoId == 0)
            {
                var fechaDesde = FDesdeVtasDateTimePicker.Value;
                var fechaHasta = FHastaVtaDateTimePicker.Value;

                data = data.Where(w => w.Movimiento.FechaModificado >= fechaDesde && w.Movimiento.FechaModificado <= fechaHasta);
            }
            else
                data = data.Where(s => s.Movimiento.TurnoId == turnoId);

            var provision = data.GroupBy(s => new { s.Movimiento.CajaId, s.AreaId, s.ProductoId, s.PrecioCosto, s.Precio })
                .Select(s => new
                {
                    s.Key.CajaId,
                    s.Key.AreaId,
                    s.Key.ProductoId,
                    PrecioVenta = s.Key.Precio,
                    Cantidad = s.Sum(c => c.CantidadProducto * (c.Movimiento.TipoMovimiento.TipoOperacion == (byte)TipoOperacion.Entrada ? -1 : 1)),
                    Porciento = 0,
                    s.Key.PrecioCosto
                }).ToList();

            dc.Provision.DeleteAllOnSubmit(dc.Provision);
            dc.SubmitChanges(TipoSubmit.SinBitacora);

            dc.Provision.InsertAllOnSubmit(provision.Select(s => new CajaComun.Datos.Provision { CajaId = s.CajaId, AreaId = s.AreaId, ProductoId = s.ProductoId, PrecioVenta = s.PrecioVenta, PrecioCosto = s.PrecioCosto, Cantidad = s.Cantidad }));
            dc.SubmitChanges(TipoSubmit.SinBitacora);

            MovimientoDetalleBindingSource.DataSource = dc.Provision.ToList();
            //ProvisionPivotGridControl.RefreshData();
            ProvisionPivotGridControl.Refresh();


            if (provision.Any())
                DataHelper.EscribirBitacora(OperacionesDatos.Otros, "Se generó nuevo conjunto de datos para Provisión.");
        }

        private void FiltrarButton_Click(object sender, EventArgs e)
        {
            if (XtraMessageBox.Show(CajaComunWin.Herramientas.Globales.MsBoxLook(),
                "Perdera los Datos introducidos hasta el momento. ¿Está seguro que desea proceder?",
                "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;                      

            using (new Wait(this, "Obteniendo Datos", "Por favor espere...", true))
            {
                ActualizarDatosVentasGrid();
            }
        }

        private void GenerarButton_Click(object sender, EventArgs e)
        {
            var datos = dc.Provision.Where(s => s.Porciento != 0 && decimal.Truncate(s.Cantidad * s.Porciento / 100) != 0);

            if (datos.Any())
            {
                if (XtraMessageBox.Show(CajaComunWin.Herramientas.Globales.MsBoxLook(), "¿Está seguro que desea Generar el(los) Documento(s) de Provisión?",
                "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;

                CajaComunWin.Herramientas.ApplicationHelper.Wait(Globales.PantallaPrincipal, "Generando Provisión", "Por favor espere...", true);

                try
                {
                    //Abro transacción
                    using (var transaction = TransactionHelper.CreateTransactionScope())
                    {
                        var conf = dc.Configuracion.FirstOrDefault();

                        if (conf == null || conf.TipoMovimientoProvisionId == null)
                            throw new CajaException("No ha definido el Tipo de Movimiento de provisión en la Configuración.");

                        var tm = dc.TipoMovimiento.FirstOrDefault(s => s.TipoMovimientoId == conf.TipoMovimientoProvisionId);

                        Movimiento movimiento = null;

                        foreach (var cajaId in datos.Select(s => s.CajaId).Distinct())
                        {
                            if (cajaId != null) //Si tiene caja cojo el area ppal de la caja y el encabezado va una sola vez.
                            {
                                var caja = dc.Caja.FirstOrDefault(s => s.CajaId == cajaId);

                                movimiento = new Movimiento
                                {
                                    TipoMovimientoId = tm.TipoMovimientoId,
                                    CajaId = cajaId,
                                    NoVale = "Provisión",
                                    TurnoId = Globales.Turno.TurnoId,
                                    FechaMovimiento = DateHelper.ObtenerFechaTurnoHoraActual(dc, Globales.Turno),
                                    EnviaId = tm.TipoOperacion == (byte)TipoOperacion.Entrada ? 0 : caja.AreaId,
                                    RecibeId = tm.TipoOperacion == (byte)TipoOperacion.Entrada ? caja.AreaId : 0,
                                    EstadoRegistro = (byte)EstadoRegistro.Modificado
                                };

                                dc.Movimiento.InsertOnSubmit(movimiento);
                            }

                            foreach (var areaId in datos.Where(s => s.CajaId == cajaId).Select(s => s.AreaId).Distinct())
                            {
                                if (cajaId == null)
                                {
                                    movimiento = new Movimiento
                                    {
                                        TipoMovimientoId = tm.TipoMovimientoId,
                                        CajaId = cajaId,
                                        NoVale = "Provisión",
                                        TurnoId = Globales.Turno.TurnoId,
                                        FechaMovimiento = DateHelper.ObtenerFechaTurnoHoraActual(dc, Globales.Turno),
                                        EnviaId = tm.TipoOperacion == (byte)TipoOperacion.Entrada ? 0 : areaId,
                                        RecibeId = tm.TipoOperacion == (byte)TipoOperacion.Entrada ? areaId : 0,
                                        EstadoRegistro = (byte)EstadoRegistro.Modificado
                                    };

                                    dc.Movimiento.InsertOnSubmit(movimiento);
                                }

                                var detalles = datos.Where(s => s.CajaId == cajaId && s.AreaId == areaId).ToList()
                                    .Select(s => new MovimientoDetalle
                                    {
                                        AreaId = areaId,
                                        AreaSolicitudId = areaId,
                                        ProductoId = s.ProductoId,
                                        ProductoDestinoId = s.ProductoId,
                                        PrecioCosto = s.PrecioCosto,
                                        PrecioCostoAnterior = s.PrecioCosto,
                                        Precio = s.PrecioVenta,
                                        CantidadProducto = (s.Cantidad * s.Porciento / 100) > 0 ? decimal.Floor(s.Cantidad * s.Porciento / 100) : decimal.Ceiling(s.Cantidad * s.Porciento / 100)
                                    });

                                movimiento.MovimientoDetalle.AddRange(detalles);

                                dc.SubmitChanges(TipoSubmit.SinBitacora);
                            }

                        }

                        DataHelper.EscribirBitacora(OperacionesDatos.Otros, "Se generaron Movimientos para Provisión.");

                        CajaComunWin.Herramientas.ApplicationHelper.CloseWait();

                        transaction.Complete();

                        transaction.Dispose();

                        Globales.PantallaPrincipal.MostraNotificacion("<size=15> Documento(s) Generado(s) Correctamente. ", "<size=12><color=Blue>Información", TipoNotificacion.Informacion, 5);
                    }
                }
                catch (Exception ex)
                {
                    CajaComunWin.Herramientas.ApplicationHelper.CloseWait();

                    throw new CajaException(ex.Message, ex);
                }
            }
            else
                Globales.PantallaPrincipal.MostraNotificacion("<size=15> Nada que hacer!!! ", "<size=12><color=Blue>Información", TipoNotificacion.Alerta, 5);
        }

        private void ImprimirExcelButton_Click(object sender, EventArgs e)
        {
            DevExpressHelper.ShowPreview(ProvisionPivotGridControl, "Reporte de Aprovisionamiento", true);
        }

        private void ProvisionPivotGridControl_PopupMenuShowing(object sender, PopupMenuShowingEventArgs e)
        {
            e.Menu.Items.Add(new DXMenuItem("Ajustar Columnas al Contenido", BestFit_ItemClick)
            {
                BeginGroup = true,
                Image = Properties.Resources.fit
            });
        }

        private void BestFit_ItemClick(object sender, EventArgs e)
        {
            ProvisionPivotGridControl.BestFit();
        }

        private void ProvisionPivotGridControl_EditValueChanged(object sender, EditValueChangedEventArgs e)
        {
            var ds = e.CreateDrillDownDataSource();
            var editValue = Convert.ToDecimal(e.Editor.EditValue);

            if (ds.RowCount > 0)
            {
                for (int i = 0; i < ds.RowCount; i++)
                    ds[i][fieldPorciento] = editValue;
            }

            dc.SubmitChanges(TipoSubmit.SinBitacora);
            ProvisionPivotGridControl.RefreshData();
        }

        private void TurnoRadDropDownList_SelectedIndexChanged(object sender, Telerik.WinControls.UI.Data.PositionChangedEventArgs e)
        {
            var turnoId = (int)TurnoRadDropDownList.SelectedValue;

            FDesdeVtasDateTimePicker.Enabled = FHastaVtaDateTimePicker.Enabled = turnoId == 0;
        }
    }
}
