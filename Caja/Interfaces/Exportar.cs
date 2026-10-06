using Caja.Herramientas;
using CajaComun;
using CajaComun.Datos;
using CajaComunWin.Herramientas;
using DevExpress.XtraEditors;
using System;
using System.Collections;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Globales = Caja.Herramientas.Globales;

namespace Caja.Interfaces
{

    public partial class Exportar : Form
    {
        private CajaDataContext dc = Globales.PantallaPrincipal.dc;

        public Exportar()
        {
            InitializeComponent();

            TipoComboBoxEdit.Properties.Items.AddRange(Enumerado.EnumToList("CajaComun.TipoFichero", true).Select(s => s.Value).ToList());

            cajasBindingSource.DataSource = dc.Caja.Where(s => s.EstadoRegistro == (byte)EstadoRegistro.Activo)
                .Select(s => new { s.CajaId, s.NoCaja, s.Descripcion, s.Area.NombreArea });
        }

        private void ExportarRadButton_Click(object sender, EventArgs e)
        {
            var seleccion = Enum.Parse(typeof(TipoFichero), TipoComboBoxEdit.SelectedItem.ToString());

            if ((seleccion.Equals(TipoFichero.Ventas) || seleccion.Equals(TipoFichero.Transferencias)) && !OpcionCheckedComboBoxEdit.Properties.Items.GetCheckedValues().Any())
            {
                XtraMessageBox.Show(CajaComunWin.Herramientas.Globales.MsBoxLook(), "¡¡ Debe seleccionar al menos un Elemento para exportar !!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (seleccion.Equals(TipoFichero.Teléfono) && CajaLookUpEdit.EditValue == null)
            {
                XtraMessageBox.Show(CajaComunWin.Herramientas.Globales.MsBoxLook(), "¡¡ Debe seleccionar una Caja para exportar !!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                CajaLookUpEdit.Focus();
                return;
            }

            if (ExportxtraFolderBrowserDialog.ShowDialog(this) != DialogResult.OK ||
                ExportxtraFolderBrowserDialog.SelectedPath == string.Empty) return;

            var caminoExporta = ExportxtraFolderBrowserDialog.SelectedPath;

            try
            {
                using (new Wait(Globales.PantallaPrincipal, "Exportando Información", "Por favor espere...", true))
                {
                    switch (seleccion)
                    {
                        case TipoFichero.Nomencladores:
                            ImportarExportar.ExportarNomencladores(caminoExporta);
                            break;
                        case TipoFichero.Ventas:
                            var turnos = OpcionCheckedComboBoxEdit.Properties.Items.GetCheckedValues().Cast<int>().ToList();
                            if (VentaATelefonoCheckEdit.Checked)
                                ImportarExportar.ExportarVentasTelefono(caminoExporta, turnos);
                            else
                                ImportarExportar.ExportarVentas(caminoExporta, turnos);
                            break;
                        case TipoFichero.Transferencias:
                            var transferencias = OpcionCheckedComboBoxEdit.Properties.Items.GetCheckedValues().Cast<int>().ToList();
                            ImportarExportar.ExportarTransferencias(caminoExporta, transferencias);
                            break;
                        case TipoFichero.Teléfono:
                            ImportarExportar.ExportarTelefono(caminoExporta, (int)CajaLookUpEdit.EditValue, CajaLookUpEdit.Text, ConInventarioTelefonoCheckEdit.Checked);
                            break;
                        default:
                            throw new ArgumentOutOfRangeException();
                    }

                }

                XtraMessageBox.Show(CajaComunWin.Herramientas.Globales.MsBoxLook(), "Proceso de Exportación realizado.", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (CajaException exception)
            {
                XtraMessageBox.Show(CajaComunWin.Herramientas.Globales.MsBoxLook(), exception.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private IEnumerable ObtenerTurnos()
        {
            return new CajaDataContext().Turno.Where(s => VentaATelefonoCheckEdit.Checked || s.Cerrado)
                .OrderBy(t => t.Cerrado).ThenByDescending(s => s.FechaCierre)
                .Select(s => new
                {
                    Id = s.TurnoId,
                    Descripcion = $"{s.Descripcion} ({(s.Cerrado ? "Cerrado -> " + s.FechaCierre : "Abierto -> " + s.FechaInicio)})"
                }).ToList();
        }

        private void TipoComboBoxEdit_SelectedIndexChanged(object sender, EventArgs e)
        {
            var seleccion = Enum.Parse(typeof(TipoFichero), TipoComboBoxEdit.SelectedItem.ToString());

            VentaATelefonoCheckEdit.Checked = false;
            ConInventarioTelefonoCheckEdit.Checked = false;

            OpcionLabel.Visible = OpcionCheckedComboBoxEdit.Visible = seleccion.Equals(TipoFichero.Ventas) || seleccion.Equals(TipoFichero.Transferencias);

            VentaATelefonoCheckEdit.Visible = seleccion.Equals(TipoFichero.Ventas);
            ConInventarioTelefonoCheckEdit.Visible = seleccion.Equals(TipoFichero.Teléfono);

            cajaLabel.Visible = CajaLookUpEdit.Visible = seleccion.Equals(TipoFichero.Teléfono);

            if (OpcionLabel.Visible)
            {
                OpcionLabel.Text = seleccion.Equals(TipoFichero.Ventas) ? "Turno(s):" : "Transf(s):";

                OpcionCheckedComboBoxEdit.Properties.DataSource = seleccion.Equals(TipoFichero.Ventas)
                   ? ObtenerTurnos()
                   : new CajaDataContext().Movimiento
                       .Where(s => s.EstadoRegistro == (byte)EstadoRegistro.Activo &&
                                   s.TipoMovimiento.TipoOperacion == (byte)TipoOperacion.Salida &&
                                   s.TipoMovimiento.Nomenclador == (byte)TipoNomenclador.Area)
                       .OrderByDescending(s => s.FechaMovimiento).ThenByDescending(s => s.NoMovimiento).ToList()
                       .Select(s => new
                       {
                           Id = s.MovimientoId,
                           Descripcion = $"{s.NoMovimiento} ({s.FechaMovimiento:dd/MM/yyyy h:mm t}) Envía: {s.AreaEnvia.Abreviatura}, Recibe: {s.AreaRecibe.Abreviatura}"
                       });

                OpcionCheckedComboBoxEdit.Refresh();

                OpcionCheckedComboBoxEdit.Properties.PopupFormSize = new Size(seleccion.Equals(TipoFichero.Transferencias) ? 550 : 0, 0);
            }
        }

        private void VentaATelefonoCheckEdit_CheckedChanged(object sender, EventArgs e)
        {
            OpcionCheckedComboBoxEdit.Properties.DataSource = ObtenerTurnos();
        }
    }
}
