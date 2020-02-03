using System;
using System.Linq;
using System.Linq.Dynamic;
using System.Windows.Forms;
using Caja.Herramientas;
using CajaComun;
using CajaComun.Datos;
using DevExpress.XtraEditors;
using Telerik.WinControls;

namespace Caja.Interfaces
{
    public partial class CerrarTurno : Telerik.WinControls.UI.ShapedForm
    {
        private CajaDataContext dc;

        private Turno turno;

        //private bool tablasRelacionadasVacias;

        public CerrarTurno(CajaDataContext _dc, Turno _turno)
        {
            dc = _dc;

            turno = _turno;

            InitializeComponent();

            //var fechaMinima = turno.FechaInicio; //Asumo que no hice nada con el turno iniciado

            //var type = Type.GetType("CajaComun.Datos.Turno");

            //if (type != null)
            //{
            //    // busco todas las tablas que utilizan el turno
            //    var entitySets = type.ObtenerEntitySetDependientes();

            //    //Busco de cada tabla el maximo valor de la fecha de Modificada para obtener la fecha más actual de trabajo
            //    var fechas = (from entitySet in entitySets where (int)turno.GetFieldValue(entitySet).GetFieldValue("Count") > 0 select (DateTime)dc.GetTableByName(entitySet).Max("FechaModificado") into fecha select fecha).ToList();

            //    //Si hay registros asumo que el minimo valor a escoger en el cierre es la ultima fecha que se trabajó con algo referido al turno y le sumo 1 minuto
            //    if (fechas.Any())
            //    {
            //        fechas.Add(fechaMinima); // agrego la fecha de inicio para comparar
            //        fechaMinima = fechas.Max();
            //    }
            //    //else
            //    //    tablasRelacionadasVacias = true; //Las tablas relacionadas no tienen artículos relacionados con el turno
            //}

            //CerrarTurnoDateEdit.Properties.MinValue = fechaMinima.AddMinutes(1);
            //CerrarTurnoDateEdit.EditValue = AppHelper.ObtenerFechaServerSql(dc);

            var fecha = turno.FechaInicio; //Asumo no hice nada en el turno
            if (dc.Movimiento.Any(s => s.TurnoId == turno.TurnoId))
                fecha = dc.Movimiento.Max(s => s.FechaMovimiento).AddMinutes(1);

            CerrarTurnoDateEdit.Properties.MinValue = fecha;
            CerrarTurnoDateEdit.EditValue = fecha;
        }

        private void AceptarButton_Click(object sender, EventArgs e)
        {
            //var salvar = false;

            //tablasRelacionadasVacias = tablasRelacionadasVacias || !turno.Movimiento.Any();
            ////Verifico que el turno no tiene movimientos confirmados, solo pendientes
            //var todosMovimientosPendientes = turno.Movimiento.Count == turno.Movimiento.Count(s => s.EstadoRegistro == (byte)EstadoRegistro.Pendiente);

            //if ((tablasRelacionadasVacias || todosMovimientosPendientes))
            //    if (XtraMessageBox.Show(CajaComunWin.Herramientas.Globales.MsBoxLook(),"El Turno abierto " + (tablasRelacionadasVacias ? "no tuvo Movimientos" : "tiene todos sus Movimientos sin confirmar") + ".\n\n¿Desea eliminarlo en vez de Cerrarlo?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
            //    {
            //        dc.Turno.DeleteOnSubmit(turno);

            //        salvar = true;

            //    }
            //    else
            //        return;
            //else 
            if (XtraMessageBox.Show(CajaComunWin.Herramientas.Globales.MsBoxLook(), "¿Confirma que desea Cerrar el Turno abierto?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
            {
                //si hay movimientos pendientes pregunto si los kiere deshechar.
                var movimientosPendientes = dc.Movimiento.Where(w => w.TurnoId == turno.TurnoId && w.EstadoRegistro == (byte) EstadoRegistro.Pendiente);
                if (movimientosPendientes.Any(mp => mp.MovimientoDetalle.Any()))
                    if (XtraMessageBox.Show(CajaComunWin.Herramientas.Globales.MsBoxLook(), "Existen Movimientos pendientes de Confirmar.¿Desea Cerrar de todos modos?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
                        return;

                ////Realizo Salva para por si
                //SalvaRestaura.Salvar("Cierre_Turno_" + turno.Descripcion);

                ////Elimino vales vacíos
                //dc.Movimiento.DeleteAllOnSubmit(movimientosPendientes.Where(s=>!s.MovimientoDetalle.Any())); //Borro los movimientos pendientes sin detalles
                ////Elimino lógico los que no están vacíos
                //foreach (var movimientosPendiente in movimientosPendientes.Where(s => s.MovimientoDetalle.Any()))
                //        movimientosPendiente.EstadoRegistro = (byte)EstadoRegistro.Borrado;

                turno.FechaCierre = (DateTime) CerrarTurnoDateEdit.EditValue;
                //turno.Cerrado = true;
                //turno.EstadoRegistro = (byte)EstadoRegistro.Activo;

                //    salvar = true;
                //}

                //if (salvar)
                //{
                //    dc.SubmitChanges();

                DialogResult = DialogResult.OK;
            
                Close();
            }
        }

        private void Button_ToolTipTextNeeded(object sender, Telerik.WinControls.ToolTipTextNeededEventArgs e)
        {
            switch (((Telerik.WinControls.UI.RadButtonElement)sender).Text)
            {
                case "&Cerrar":
                    e.ToolTipText = "Confirma el Cierre del Turno";
                    break;
                case "Cance&lar":
                    e.ToolTipText = "Cancelar Cierre";
                    break;
            }
        }
    }
}
