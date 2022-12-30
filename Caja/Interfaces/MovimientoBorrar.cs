using System;
using System.Collections.Generic;
using System.Data.Linq;
using System.Linq;
using System.Linq.Dynamic;
using System.Windows.Forms;
using Caja.Controles;
using CajaComun;
using CajaComun.Datos;
using CajaComunWin.Herramientas;
using DevExpress.XtraEditors;
using Telerik.WinControls.UI;
using Globales = Caja.Herramientas.Globales;

namespace Caja.Interfaces
{
    public partial class MovimientoBorrar : ShapedForm
    {
        private CajaDataContext dc = new CajaDataContext();

        public MovimientoBorrar()
        {
            InitializeComponent();
        }

        private void AceptarButton_Click(object sender, EventArgs e)
        {
            var incluirProductos = false;

            if (TurnoRadDropDownList.SelectedValue != null || CompactarcheckEdit.Checked || LogcheckEdit.Checked)
            {
                if (XtraMessageBox.Show(CajaComunWin.Herramientas.Globales.MsBoxLook(), "¿Confirma que desea ejecutar las acciones seleccionadas?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
                {
                    if (TurnoRadDropDownList.SelectedValue.Equals(-1))
                    {
                        incluirProductos = XtraMessageBox.Show(CajaComunWin.Herramientas.Globales.MsBoxLook(), "¿Eliminar Productos e Inventarios?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes;
                    }

                    using (new Wait(Globales.PantallaPrincipal, "Realizando Mantenimiento", "Por favor espere...", true))
                    {
                        //Realizo Salva para por si
                        SalvaRestaura.Salvar("Antes_Mtto_");

                        if (TurnoRadDropDownList.SelectedValue.Equals(-1))
                        {
                            Globales.Turno = null;

                            DataHelper.LimpiarTodoSistema(incluirProductos);
                        }
                        var tablasModificadas = new List<string>();

                        if (TurnoRadDropDownList.SelectedValue != null)
                        {
                            var turno = TurnoRadDropDownList.SelectedValue as Turno;

                            if (turno != null)
                            {
                                //Busco todas las tablas que pueden ser borradas en Cascada
                                var tablasDependientes = DataHelper.ObtenerTablasDependientes(turno.GetType()).Distinct().ToList();

                                //Busco todas las tablas que pueden ser borradas en Cascada
                                tablasModificadas.AddRange(new[] { "Turno", "Bitacora" });

                                if (tablasDependientes.Any())
                                    tablasModificadas.AddRange(tablasDependientes.Select(type => type.GetRealTableName()).ToList());

                                try
                                {
                                    SeguridadTabla.BloquearTabla(tablasModificadas.ToArray());

                                    var fecha = turno.FechaCierre.Value.ToString("yyyy/MM/dd HH:mm:59");

                                    dc.ExecuteCommand("DELETE FROM Turno WHERE (Cerrado = 1) AND (FechaCierre <= CONVERT(DATETIME, {0}, 20))", fecha); //20 es yyyy/MM/dd HH:mm:ss
                                    dc.ExecuteCommand("DELETE FROM Bitacora WHERE (FechaCreado <= CONVERT(DATETIME, {0}, 20))", fecha);
                                    dc.ExecuteCommand("DELETE FROM Excepcion WHERE (FechaCreado <= CONVERT(DATETIME, {0}, 20))", fecha);
                                    //dc.Mantenimiento(fecha);
                                    //dc.Turno.DeleteAllOnSubmit(dc.Turno.Where(w => w.FechaCierre <= turno.FechaCierre));
                                    //dc.Bitacora.DeleteAllOnSubmit(dc.Bitacora.Where(b => b.FechaCreado <= turno.FechaCreado));
                                    //dc.SubmitChanges(TipoSubmit.SinBitacora);
                                    DataHelper.EscribirBitacora(OperacionesDatos.Otros, "Se realizó Mantenimiento a la base de Datos");

                                }
                                finally
                                {
                                    SeguridadTabla.DesbloquearTabla(tablasModificadas.ToArray());
                                }
                                //Compactar la bd
                                //SalvaRestaura.EjecutarComandoSql("CHECKPOINT;");
                                //SalvaRestaura.EjecutarComandoSql("DBCC SHRINKFILE (Caja);");
                                //SalvaRestaura.EjecutarComandoSql("DBCC SHRINKFILE (Caja_Log);");
                                dc.ExecuteCommand("CHECKPOINT");
                                //Aseguro que todas las páginas de datos en cache se salven a la BD.
                                dc.ExecuteCommand(string.Format("ALTER DATABASE {0} SET RECOVERY SIMPLE;DBCC SHRINKDATABASE({0},0)", DataHelper.ObtenerCatalogo())); //Reduzco tamaño de la BD
                            }

                            CargarDatos();
                        }

                        if (CompactarcheckEdit.Checked)
                        {
                            dc.ExecuteCommand("CHECKPOINT;");
                            dc.ExecuteCommand(string.Format("ALTER DATABASE {0} SET RECOVERY SIMPLE;DBCC SHRINKFILE ({1});", DataHelper.ObtenerCatalogo(), DataHelper.ObtenerCatalogoDelDataContext(dc)));
                        }

                        if (LogcheckEdit.Checked)
                        {
                            dc.ExecuteCommand("CHECKPOINT;");
                            //dc.ExecuteCommand(string.Format("DBCC SHRINKFILE ({0}_Log);", DataHelper.ObtenerCatalogo()));
                            dc.ExecuteCommand(string.Format("ALTER DATABASE {0} SET RECOVERY SIMPLE;DBCC SHRINKFILE ({1},0);", DataHelper.ObtenerCatalogo(), DataHelper.ObtenerLogDelDataContext(dc)));
                        }

                        //Rectifico el campo EnUso de TablaSistema
                        tablasModificadas = dc.TablaSistema.Where(tablaSistema => tablaSistema.EnUso != 0).Select(s => s.Tabla).ToList();

                        if (tablasModificadas.Any())
                        {
                            try
                            {
                                SeguridadTabla.BloquearTabla(tablasModificadas.ToArray());

                                foreach (var tablaSistema in dc.TablaSistema.Where(tablaSistema => tablaSistema.EnUso != 0))
                                {
                                    tablaSistema.EnUso = 1;
                                }

                                dc.SubmitChanges(TipoSubmit.Directo);
                            }
                            finally
                            {
                                SeguridadTabla.DesbloquearTabla(tablasModificadas.ToArray());
                            }
                        }
                    }

                    XtraMessageBox.Show(CajaComunWin.Herramientas.Globales.MsBoxLook(), "Proceso de Mantenimiento concluido.", "Información");
                }
            }
            else
                XtraMessageBox.Show(CajaComunWin.Herramientas.Globales.MsBoxLook(), "¡Nada que hacer!", "Información");
        }

        private void MovimientoBorrar_Load(object sender, EventArgs e)
        {
            CargarDatos();
        }

        private void CargarDatos()
        {
            TurnoRadDropDownList.Items.Clear();

            var turnos = dc.Turno.Where(W => W.Cerrado).OrderByDescending(s => s.FechaCierre).Select(s => new RadListDataItem((s.Descripcion + " (Cerrado -> " + s.FechaCierre + ")"), s)).ToList();
            if (turnos.Any())
            {
                TurnoRadDropDownList.Items.AddRange(turnos);
                // TurnoRadDropDownList.SelectedValue = TurnoRadDropDownList.Items[0].Value;
            }
            //else
            //{
            //    AceptarButton.Enabled = false;
            //}
            TurnoRadDropDownList.Items.Add(new RadListDataItem("Inicializar TODO el Sistema desde 0 !!!!", -1));
        }
    }
}
