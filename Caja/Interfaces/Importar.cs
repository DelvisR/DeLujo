using Caja.Herramientas;
using CajaComun;
using CajaComun.Datos;
using CajaComunWin.Herramientas;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using static DevExpress.Utils.Drawing.Helpers.NativeMethods;
using Telerik.WinControls.UI;
using Globales = Caja.Herramientas.Globales;
using System.Linq.Dynamic;

namespace Caja.Interfaces
{
    public partial class Importar : Form
    {
        private List<ImportExport> _movimientosEnFichero = new List<ImportExport>();
        private CajaDataContext dc = Globales.PantallaPrincipal.dc;

        public Importar()
        {
            InitializeComponent();

            TipoComboBoxEdit.Properties.Items.AddRange(Enumerado.EnumToList("CajaComun.TipoFichero", true).Select(s => s.Value).ToList());
            ImportarxtraOpenFileDialog.Filter = @"Ficheros comprimidos (*.zip)|*.zip";
            //Lima
            // esto es para la importación de movimientos desde el teléfono
            usuarioBindingSource.DataSource = dc.Usuario.Where(s => s.EstadoRegistro == (byte)EstadoRegistro.Activo);
            AreaBindingSource.DataSource = dc.Area.Where(s => s.EstadoRegistro == (byte)EstadoRegistro.Activo);
            MovBindingSource.DataSource = dc.TipoMovimiento.Where(s => s.EstadoRegistro == (byte)EstadoRegistro.Activo);
        }

        private void ExportarRadButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(PathButtonEdit.Text))
            {
                XtraMessageBox.Show(CajaComunWin.Herramientas.Globales.MsBoxLook(), "¡¡ Debe seleccionar un fichero !!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                PathButtonEdit.Focus();
                return;
            }

            var seleccion = Enum.Parse(typeof(TipoFichero), TipoComboBoxEdit.SelectedItem.ToString());

            if (!seleccion.Equals(TipoFichero.Nomencladores) && AppHelper.ObtenerTurnoActual() == null)
            {
                XtraMessageBox.Show(CajaComunWin.Herramientas.Globales.MsBoxLook(), "¡¡ Debe tener un turno abierto para realizar esta importación !!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (seleccion.Equals(TipoFichero.Transferencias) && !MovsCheckedComboBoxEdit.Properties.Items.GetCheckedValues().Any())
            {
                XtraMessageBox.Show(CajaComunWin.Herramientas.Globales.MsBoxLook(), "¡¡ Debe seleccionar al menos un Elemento para Importar !!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                MovsCheckedComboBoxEdit.Focus();
                return;
            }

            try
            {
                var resultado = "";

                using (new Wait(Globales.PantallaPrincipal, "Importando Información", "Por favor espere...", true))
                {
                    switch (seleccion)
                    {
                        case TipoFichero.Nomencladores:
                            resultado = ImportarExportar.RestaurarNomencladores(PathButtonEdit.Text);
                            break;
                        case TipoFichero.Ventas:
                            ImportarExportar.ImportarVentas(PathButtonEdit.Text);
                            break;
                        case TipoFichero.Transferencias:
                            var transferencias = MovsCheckedComboBoxEdit.Properties.Items.GetCheckedValues().Cast<string>().ToList();
                            var movs = _movimientosEnFichero.Where(s => transferencias.Contains(s.NoMovimiento)).ToList();
                            ImportarExportar.ImportarTransferencias(movs);
                            break;
                        case TipoFichero.ParaTeléfono:
                            var areaid = AreaLookUpEdit.GetColumnValue("AreaId").ToString();
                            var Usuid = UsuLookUpEdit.GetColumnValue("UsuarioId").ToString();
                            var TipoMid = MovLookUpEdit.GetColumnValue("TipoMovimientoId").ToString();
                            ImportarExportar.ImportarVentasTelefono(PathButtonEdit.Text, int.Parse(Usuid), int.Parse(areaid), int.Parse(TipoMid));
                            break;
                        default:
                            throw new ArgumentOutOfRangeException();
                    }
                }

                var msg = "<b>Proceso de Importación realizado</b>." + (resultado != "" ? "<br><br>" + resultado : "");

                XtraMessageBox.Show(CajaComunWin.Herramientas.Globales.MsBoxLook(), msg, "Información", MessageBoxButtons.OK, MessageBoxIcon.Information, DefaultBoolean.True);

            }
            catch (CajaException exception)
            {
                XtraMessageBox.Show(CajaComunWin.Herramientas.Globales.MsBoxLook(), exception.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PathButtonEdit_ButtonClick(object sender, DevExpress.XtraEditors.Controls.ButtonPressedEventArgs e)
        {
            ShowOpenFileDialog();
        }

        private void PathButtonEdit_Click(object sender, EventArgs e)
        {
            ShowOpenFileDialog();
        }

        void ShowOpenFileDialog()
        {
            if (ImportarxtraOpenFileDialog.ShowDialog() == DialogResult.OK)
            {
                // Get the path of specified file.
                PathButtonEdit.Text = ImportarxtraOpenFileDialog.FileName;

                if (MovsLabel.Visible)
                {
                    try
                    {
                        _movimientosEnFichero = ImportarExportar.ObtenerTransferenciasdesdeFichero(PathButtonEdit.Text);

                        var areas = Area.ObtenerTodos().ToDictionary(s => s.AreaId, s => s.Abreviatura);

                        MovsCheckedComboBoxEdit.Properties.DataSource = _movimientosEnFichero.OrderByDescending(s => s.Fecha).ThenByDescending(s => s.NoMovimiento)
                            .Select(s => new
                            {
                                Id = s.NoMovimiento,
                                Descripcion = $"{s.NoMovimiento} ({s.Fecha:dd/MM/yyyy h:mm t}) Envía: {areas[s.EnviaId]}, Recibe: {areas[s.RecibeId]}"
                            });

                        MovsCheckedComboBoxEdit.Refresh();

                        MovsCheckedComboBoxEdit.Properties.PopupFormSize = new Size(550, 0);
                    }
                    catch (CajaException exception)
                    {
                        PathButtonEdit.Text = "";
                        ImportarxtraOpenFileDialog.FileName = "";

                        _movimientosEnFichero = new List<ImportExport>();

                        MovsCheckedComboBoxEdit.EditValue = null;
                        MovsCheckedComboBoxEdit.RefreshEditValue();
                        MovsCheckedComboBoxEdit.Properties.DataSource = null;
                        MovsCheckedComboBoxEdit.Refresh();

                        XtraMessageBox.Show(CajaComunWin.Herramientas.Globales.MsBoxLook(), exception.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void TipoComboBoxEdit_SelectedIndexChanged(object sender, EventArgs e)
        {
            PathButtonEdit.Text = "";
            ImportarxtraOpenFileDialog.FileName = "";

            var seleccion = Enum.Parse(typeof(TipoFichero), TipoComboBoxEdit.SelectedItem.ToString());

            MovsLabel.Visible = MovsCheckedComboBoxEdit.Visible = seleccion.Equals(TipoFichero.Transferencias);
            // esto es para la importación de movimientos desde el teléfono
            UsuLabel.Visible=AreaLabel.Visible=MovLabel.Visible = seleccion.Equals(TipoFichero.ParaTeléfono);
            UsuLookUpEdit.Visible= AreaLookUpEdit.Visible= MovLookUpEdit.Visible = seleccion.Equals(TipoFichero.ParaTeléfono);
            if (seleccion.Equals(TipoFichero.ParaTeléfono))
                ImportarxtraOpenFileDialog.Filter= @"Ficheros xml (*.xml)|*.xml";
            else
                ImportarxtraOpenFileDialog.Filter = @"Ficheros comprimidos (*.zip)|*.zip";

        }

    }
}


