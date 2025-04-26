using Caja.Controles;
using Caja.Herramientas;
using Caja.Informes;
using CajaComun;
using CajaComun.Datos;
using DevExpress.LookAndFeel;
using DevExpress.Utils.Menu;
using DevExpress.XtraEditors;
using DevExpress.XtraReports.UI;
using DevExpress.XtraSplashScreen;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Telerik.WinControls.UI;
using Inventario = CajaComun.Datos.Inventario;
using IPV = CajaComun.Datos.IPV;
using Movimiento = CajaComun.Datos.Movimiento;
using SalvaRestaura = CajaComun.SalvaRestaura;

namespace Caja.Interfaces
{

    public partial class IPVS : CajaForm
    {
        private Turno _turno;
        private bool _areasComun = true;
        private bool _cerrando;
        private List<DatosIPV> ipv = new List<DatosIPV>();
        private CajaDataContext dc = new CajaDataContext();
        private IQueryable<Area> areas;
        private bool cargado;

        public IPVS()
        {
            InitializeComponent();

            IPVLayoutMRUEdit.PivotControl = IPVPivotGridControl;
            IPVLayoutMRUEdit.DContext = dc;

            IPVPivotGridControl.OptionsDataField.EnableFilteringByData = true;
        }

        public IPVS(Turno turno, bool areasComun, CajaDataContext cajaDataContext, bool cerrando = true)
        {
            _turno = turno;
            _areasComun = areasComun;
            dc = cajaDataContext;
            _cerrando = cerrando;

            InitializeComponent();
        }

        private void ActualizarDatosGridIPV()
        {
            //var dlg = new WaitDialog("Obteniendo Información", "Por favor espere...", "Office 2007 Pink");

            if (cargado)
                CajaComunWin.Herramientas.ApplicationHelper.Wait(Globales.PantallaPrincipal, "Obteniendo Información", "Por favor espere...", true);

            if (_turno.Cerrado)
                IPVPivotGridControl.DataSource = new CajaDataContext().IPV.Where(s => s.TurnoId == _turno.TurnoId);
            else
            {
                ////todas las que estan en Detalle mov
                //var areas1 = dc.MovimientoDetalle.Where(s => ((_turno.TurnoId == 0 && !s.Movimiento.Turno.Cerrado) || s.Movimiento.TurnoId == _turno.TurnoId) && s.Movimiento.EstadoRegistro != (byte)EstadoRegistro.Pendiente && s.Movimiento.EstadoRegistro != (byte)EstadoRegistro.Borrado).Select(s => s.Area);
                ////todas las que se le hace doble anotación
                //var areas2 = dc.MovimientoDetalle.Where(w => ((_turno.TurnoId == 0 && !w.Movimiento.Turno.Cerrado) || w.Movimiento.TurnoId == _turno.TurnoId) && w.Movimiento.EstadoRegistro != (byte)EstadoRegistro.Pendiente && w.Movimiento.EstadoRegistro != (byte)EstadoRegistro.Borrado && w.Movimiento.TipoMovimiento.TipoOperacion == (byte)TipoOperacion.Salida
                //                                                && w.Movimiento.TipoMovimiento.Nomenclador == (byte)TipoNomenclador.Area
                //                                                && w.Movimiento.AreaRecibe != null && w.Movimiento.AreaRecibe.EsInterna).Select(s => s.Movimiento.AreaRecibe);
                //areas = areas1.Union(areas2).Distinct();

                //var areasIpv = areas.Where(s => !s.Comun || s.Comun == _areasComun).Select(s => s.AreaId).ToArray();

                areas = dc.Area.Where(s => s.EsInterna);

                var areasIpv = areas.Where(s => !s.Comun || s.Comun == _areasComun).Select(s => s.AreaId).ToArray();

                ipv = Inventario.ObtenerIPV(_turno.TurnoId, areasIpv);

                IPVPivotGridControl.DataSource = ipv;
            }

            IPVPivotGridControl.BestFit();

            CerrarTurnoButton.Visible = _cerrando && _turno.TurnoId != 0 && !_turno.Cerrado && ipv.Any() && ipv.GroupBy(s => new { s.Area, s.Codigo }).Select(g => g.Sum(s => s.Cantidad)).All(s => s >= 0);

            CajaComunWin.Herramientas.ApplicationHelper.CloseWait();
        }

        private void ImprimirExcelButton_Click(object sender, EventArgs e)
        {
            DevExpressHelper.ShowPreview(IPVPivotGridControl, "IPV", true);
        }

        private void IPVxAreaButton_Click(object sender, EventArgs e)
        {
            var ds = ipv.GroupBy(s => new { s.Area, s.Codigo, s.Nombre, s.UM }).Select(s => new
            {
                s.Key.Area,
                s.Key.Codigo,
                Producto = s.Key.Nombre,
                s.Key.UM,
                Cantidad = s.Sum(q => q.Cantidad)
            }).OrderBy(s => s.Producto);

            var rpt = new IPVxAreaBlancoReport
            {
                DataSource = ds,
                IPVbindingSource = { DataSource = ds.Select(s => new { s.Area }).Distinct().OrderBy(s => s.Area) },
                FilterString = "?AreaParameter = \'\"\"\' Or [Area] = ?AreaParameter"
            };

            var printTool = new ReportPrintTool(rpt);

            // Invoke the Print Preview form modally,  
            // and load the report document into it. 
            printTool.ShowRibbonPreviewDialog(this, UserLookAndFeel.Default);
            //printTool.ShowPreviewDialog(this, UserLookAndFeel.Default);

        }

        private void IPV_Load(object sender, EventArgs e)
        {
            var turnos = dc.Turno.OrderBy(t => t.Cerrado).ThenByDescending(s => s.FechaCierre).Select(s => new RadListDataItem((s.Descripcion + " (" + (s.Cerrado ? "Cerrado -> " + s.FechaCierre : "Abierto -> " + s.FechaInicio) + ")"), s)).ToList();
            TurnoRadDropDownList.Items.AddRange(turnos);
            TurnoRadDropDownList.Items.Insert(0, new RadListDataItem { Value = new Turno { TurnoId = 0 }, Text = "Ver Todo" });

            AreaComunCheckEdit.Checked = _areasComun;

            AreaComunCheckEdit.CheckedChanged += AreaComunCheckEdit_CheckedChanged;

            TurnoRadDropDownList.SelectedValue = _turno ?? TurnoRadDropDownList.Items[0].Value;

            cargado = true;

            Left = Top = 0;
            Width = Screen.PrimaryScreen.WorkingArea.Width;
            Height = Screen.PrimaryScreen.WorkingArea.Height;
        }

        private void TurnoRadDropDownList_SelectedIndexChanged(object sender, Telerik.WinControls.UI.Data.PositionChangedEventArgs e)
        {
            _turno = TurnoRadDropDownList.SelectedValue as Turno;

            AreaComunCheckEdit.Visible = !_turno.Cerrado && _turno.TurnoId != 0;

            ActualizarDatosGridIPV();
        }

        private void CerrarTurnoButton_Click(object sender, EventArgs e)
        {
            //Si va a Cerrar un turno, tiene otro abierto y quiere cerrar las áreas comunes
            if (AreaComunCheckEdit.Checked && dc.Turno.Count(t => !t.Cerrado) > 1 && XtraMessageBox.Show(CajaComunWin.Herramientas.Globales.MsBoxLook(), "Tiene más de un Turno Abierto y ha decidido Cerrar las áreas Comunes. ¿Está seguro de Cerrar las áreas Comunes con este Cierre de Turno?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
                return;

            //Si solo hay un turno abierto debo fijar inventario de las áreas comunes tambien
            var areasCerrar = dc.Turno.Count(t => !t.Cerrado) > 1
                ? areas.Where(s => !s.Comun || s.Comun == _areasComun).Select(s => s.AreaId).ToArray()
                : areas.Select(s => s.AreaId).ToArray();

            var cerrarFrm = new CerrarTurno(dc, _turno);

            if (cerrarFrm.ShowDialog() == DialogResult.OK)
            {
                //var dlg = new WaitDialog("Procesando Cierre", "Por favor espere...", "Office 2007 Pink" );
                CajaComunWin.Herramientas.ApplicationHelper.Wait(Globales.PantallaPrincipal, "Procesando Cierre", "Por favor espere...", true);

                //Realizo Salva para por si
                SalvaRestaura.Salvar("Cierre_Turno_" + _turno.Descripcion);

                //Elimino vales vacíos
                var movimientosPendientes = dc.Movimiento.Where(w => (w.Turno.Cerrado && (w.EstadoRegistro == (byte)EstadoRegistro.Pendiente || w.EstadoRegistro == (byte)EstadoRegistro.Modificado))
                                                                     || (w.TurnoId == _turno.TurnoId &&
                                                                         (w.EstadoRegistro == (byte)EstadoRegistro.Pendiente || (w.EstadoRegistro == (byte)EstadoRegistro.Borrado && w.CreadoPorUsuarioId == -1))));
                dc.Movimiento.DeleteAllOnSubmit(movimientosPendientes.Where(s => !s.MovimientoDetalle.Any())); //Borro los movimientos pendientes sin detalles

                ////Elimino lógico los que no están vacíos
                //foreach (var movimientosPendiente in movimientosPendientes.Where(s => s.CreadoPorUsuarioId != -1 && s.MovimientoDetalle.Any()))
                //    movimientosPendiente.EstadoRegistro = (byte)EstadoRegistro.Borrado;

                dc.SubmitChanges();

                try
                {
                    //Abro transacción
                    using (var transaction = TransactionHelper.CreateTransactionScope())
                    {
                        // Guardo IPV en BD para si luego quieren consultarlo
                        IPV.GuardarIPVBD(dc, ipv);

                        //Proceso los movimientos no confirmados
                        Movimiento.HacerEfectivoMovimientos(_turno.TurnoId, dc);

                        //// Actualizo el Inventario con lo que procesó el IPV 
                        //Inventario.ActualizarInventario(ipv);

                        //ACTUALIZO LAS CANTIDADES REBAJADAS POR EL CIERRE DE ESTE TURNO
                        //Movimiento.ActualizarCantidadesRebajadasEnInventario(_turno.TurnoId);
                        Inventario.ActualizarCantidadesProcesadasInventario(dc, ipv);

                        // Inicializo el inventario de las áreas que cerró
                        Inventario.FijarInventario(dc, _turno.TurnoId, areasCerrar);

                        //Movimiento.CrearMovimientosDetallesReales(_turno.TurnoId);
                        Movimiento.CerrarTurnoEnMovimientosDetallesReales(dc, _turno.TurnoId);

                        DialogResult = DialogResult.OK;

                        _turno.Cerrado = true;

                        _turno.EstadoRegistro = (byte)EstadoRegistro.Activo;

                        dc.SubmitChanges(TipoSubmit.CamposControlyBitacora);

                        CajaComunWin.Herramientas.ApplicationHelper.CloseWait();

                        transaction.Complete();

                        transaction.Dispose();

                        Globales.PantallaPrincipal.MostraNotificacion("<size=15>  Turno cerrado correctamente", "<size=12><color=Blue>Información", TipoNotificacion.Informacion, 5);
                    }
                }
                catch (Exception ex)
                {
                    CajaComunWin.Herramientas.ApplicationHelper.CloseWait();

                    //XtraMessageBox.Show(CajaComunWin.Herramientas.Globales.MsBoxLook(), "Ocurrió algún error realizando el Cierre del Turno.\n\nDetalles:\n\n" + ex, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    throw new Exception("Ocurrió algún error realizando el Cierre del Turno.", ex);
                }
                finally
                {
                    CajaComunWin.Herramientas.ApplicationHelper.CloseWait();
                }
            }
        }

        private void AreaComunCheckEdit_CheckedChanged(object sender, EventArgs e)
        {
            _areasComun = AreaComunCheckEdit.Checked;

            ActualizarDatosGridIPV();
        }

        private void IPVPivotGridControl_PopupMenuShowing(object sender, DevExpress.XtraPivotGrid.PopupMenuShowingEventArgs e)
        {
            e.Menu.Items.Add(new DXMenuItem("Ajustar Columnas al Contenido", BestFit_ItemClick) { BeginGroup = true, Image = Properties.Resources.fit });
        }

        private void BestFit_ItemClick(object sender, EventArgs e)
        {
            IPVPivotGridControl.BestFit();
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            SplashScreenManager.CloseForm(false);
        }

        private void Button_ToolTipTextNeeded(object sender, Telerik.WinControls.ToolTipTextNeededEventArgs e)
        {
            switch (((Telerik.WinControls.UI.RadButtonElement)sender).Text)
            {
                case "Cerrar Turno":
                    e.ToolTipText = "Cierra el turno actual";
                    break;
                case "Imprimir":
                    e.ToolTipText = "Imprimir todo el IPV";
                    break;
                case "IPVs":
                    e.ToolTipText = "Imprimir IPV Inicial en blanco por Áreas";
                    break;
            }
            using (var graphics = this.CreateGraphics())
            {
                var rowSize = graphics.MeasureString(e.ToolTipText, this.Font).ToSize();
                //e.Offset = new Size(-e.ToolTipText.Length, 0);
                e.Offset = new Size(-rowSize.Width, 0);
            }
        }


    }
}
