using Caja.Herramientas;
using CajaComun;
using CajaComun.Datos;
using DevExpress.Data;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using System;
using System.Linq;
using System.Windows.Forms;

namespace Caja.Interfaces
{
    public partial class Turnos : Telerik.WinControls.UI.ShapedForm
    {
        private CajaDataContext dc = new CajaDataContext();

        private DateTime fechaInicio = DateTime.Now;

        public Turnos()
        {
            InitializeComponent();

            fechaInicio = AppHelper.ObtenerFechaServerSql(dc);

            TurnosGridControl.ForceInitialize();

            repositoryItemTextEdit3.Mask.EditMask = @"[^" + new string(System.IO.Path.GetInvalidFileNameChars()) + @"]+";
        }

        private void Turnos_Load(object sender, EventArgs e)
        {
            TurnosGridControl.DContext = dc;

            TurnosBindingSource.DataSource = dc.Turno.Where(t => !t.Cerrado).OrderBy(t => t.FechaInicio);

            cajaBindingSource.DataSource = dc.Caja.Where(s => s.EstadoRegistro == (byte)EstadoRegistro.Activo).OrderBy(s => s.Descripcion);

            var ultimoFecha = dc.Turno.Where(t => t.Cerrado).OrderByDescending(t => t.FechaCierre).FirstOrDefault();

            if (ultimoFecha != null)
            {
                //fechaInicio = ultimoFecha.FechaCierre.Value.AddMinutes(5);
                FechaRepositoryItemDateEdit.MinValue = ultimoFecha.FechaCierre.Value.AddMinutes(1);
            }


        }

        private void TurnosGridView_InitNewRow(object sender, DevExpress.XtraGrid.Views.Grid.InitNewRowEventArgs e)
        {
            var view = sender as GridView;

            view.SetFocusedRowCellValue("FechaInicio", fechaInicio);
            view.SetFocusedRowCellValue("FechaCierre", fechaInicio);
            view.SetFocusedRowCellValue("EstadoRegistro", (byte)EstadoRegistro.Pendiente);

        }

        private void TurnosGridView_ValidateRow(object sender, DevExpress.XtraGrid.Views.Base.ValidateRowEventArgs e)
        {
            var view = sender as GridView;

            view.ClearColumnErrors();

            if (string.IsNullOrEmpty(view.GetFocusedRowCellValue("Descripcion") as string))
            {
                e.Valid = false;
                view.SetColumnError(view.Columns["Descripcion"], "El valor no puede estar vacío");
            }
        }

        private void TurnosGridView_CustomRowCellEdit(object sender, CustomRowCellEditEventArgs e)
        {
            if (e.RowHandle == GridControl.NewItemRowHandle)
            {
                if (e.Column.Name == "colCerrar")
                    e.RepositoryItem = VacioRepositoryItemButtonEdit;
            }
            //else if (e.Column.Name == "colCerrar")
            //{
            //    var turno = TurnosGridView.GetFocusedRow() as Turno;

            //    var areas = ObtenerAreas(turno);

            //    e.RepositoryItem = (dc.Movimiento.Any(s => s.TipoMovimiento.EnCaja && s.EstadoRegistro == (byte)EstadoRegistro.Modificado) || dc.Inventario.Any(s => areas.Contains(s.AreaId) && s.Cantidad < 0)) 
            //                        ? CerrarDisableRepositoryItemButtonEdit
            //                        : CerrarTurnoRepositoryItemButtonEdit;
            //}
        }

        private void CerrarTurnoRepositoryItemButtonEdit_Click(object sender, EventArgs e)
        {
            var turno = TurnosGridView.GetFocusedRow() as Turno;

            //var areas = ObtenerAreas(turno);

            //if (dc.Inventario.Any(s=>areas.Contains(s.AreaId) && s.Cantidad < 0)) //Hay productos en negativo en el inventario
            //{
            //    XtraMessageBox.Show(CajaComunWin.Herramientas.Globales.MsBoxLook(),"El Inventario está descuadrado, no puede Cerrar Turno.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);

            //    return;
            //}

            CajaComunWin.Herramientas.ApplicationHelper.Wait(this, "Obteniendo IPV", "Por favor espere...", true);

            //Obtengo IPV para las áreas que estan en el turno, si hay mas de 1 turno solo saco las áreas que se asocian a las Cajas que vendieron en dicho turno
            //si hay solo 1 cierro todas las areas

            var ipvFrm = new IPVS(turno, TurnosGridView.DataRowCount == 1, dc);

            if (ipvFrm.ShowDialog() == DialogResult.OK)
            {
                if (Globales.Turno != null && (Globales.Turno.TurnoId == turno.TurnoId))
                    Globales.Turno = null;

                TurnosBindingSource.DataSource = dc.Turno.Where(t => !t.Cerrado).OrderBy(t => t.FechaInicio);
            }

            //var cerrarFrm = new CerrarTurno(dc, turno);

            //if (cerrarFrm.ShowDialog() == DialogResult.OK)
            //{
            //    if (Globales.Turno != null && (Globales.Turno.TurnoId == turno.TurnoId))
            //        Globales.Turno = null;

            //    TurnosBindingSource.DataSource = dc.Turno.Where(t => !t.Cerrado).OrderBy(t => t.FechaInicio);
            //}
        }

        private void TurnosGridView_ShowingEditor(object sender, System.ComponentModel.CancelEventArgs e)
        {
            var view = sender as GridView;

            if (view.FocusedColumn.Name == "colCerrar")
                return;

            var turno = view.GetRow(view.FocusedRowHandle);

            if (turno != null)
                e.Cancel = turno.TieneDatosLasTablasRelacionadas();

            //if (e.Cancel)
            //    Console.Beep();
        }

        private void Button_ToolTipTextNeeded(object sender, Telerik.WinControls.ToolTipTextNeededEventArgs e)
        {
            switch (((Telerik.WinControls.UI.RadButtonElement)sender).Text)
            {
                case "&Cerrar":
                    e.ToolTipText = "Cerrar esta pantalla";
                    break;
            }
        }

        private void TurnoContextMenuStrip_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {
            switch (e.ClickedItem.Tag.ToString())
            {
                case "1":
                    Globales.Turno = TurnosGridView.GetFocusedRow() as Turno;
                    //Si tengo una caja activa y no pertenece al turno lo desactivo
                    if (Globales.NoCaja != null && !string.IsNullOrEmpty(Globales.Turno.Cajas) && !Globales.Turno.Cajas.Split(new[] { ',', ' ' }, StringSplitOptions.RemoveEmptyEntries).Select(n => Convert.ToInt32(n)).ToList().Contains(Globales.NoCaja.CajaId))
                        Globales.NoCaja = null;
                    break;
                case "2":
                    Globales.Turno = null;
                    break;
            }
        }

        private void TurnosGridView_PopupMenuShowing(object sender, PopupMenuShowingEventArgs e)
        {
            if (e.MenuType == GridMenuType.Row && !(e.HitInfo.RowHandle < 0))
                TurnoContextMenuStrip.Show(MousePosition);
        }

        private void TurnosGridViewOnRowDeleted(object sender, RowDeletedEventArgs e)
        {
            if (Globales.Turno != null && Globales.Turno.TurnoId == ((Turno)e.Row).TurnoId)
                Globales.Turno = null;
        }
    }
}
