using System;
using System.Linq;
using System.Windows.Forms;
using CajaComun;
using CajaComun.Datos;
using CajaComunWin.Herramientas;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;

namespace CajaTools
{
    public partial class ImprimirVales : Form
    {
        private int _turnoId;
        private CajaDataContext dc = new CajaDataContext();

        public ImprimirVales(int turnoId)
        {
            _turnoId = turnoId;

            InitializeComponent();

            var impresoras = dc.Movimiento.Where(s => s.TurnoId == _turnoId && s.CajaId != null)
                .Select(s => new
                {
                    Text = s.Caja.ImpresoraVale + " (Caja: " + s.Caja.Descripcion + ")",
                    Value = s.Caja.ImpresoraVale
                }).Distinct().ToList();

            impresoras.AddRange(dc.Movimiento.Where(s => s.TurnoId == _turnoId && s.CajaId != null)
                .Select(s => new
                {
                    Text = s.AreaEnvia.NombreImpresora + " (Área: " + s.AreaEnvia.NombreArea + ")",
                    Value = s.AreaEnvia.NombreImpresora
                }).Distinct());
            
            if (impresoras.Any())
            {
                ImpresoraLookUpEdit.Properties.DataSource = impresoras;

                ImpresoraLookUpEdit.EditValue = impresoras.FirstOrDefault().Value;
            }

            var vales = dc.Movimiento.Where(s => s.TurnoId == _turnoId && s.CajaId != null && s.EstadoRegistro != (byte)EstadoRegistro.Pendiente)
                                               .OrderBy(s => s.NoVale).ToList();

            if (vales.Any())
            {
                var valesD = vales
                    .Select(s => new {Text = s.NoVale + " - " + s.FechaModificado.ToString("g"), s.NoVale}).ToList();
                var valesH = vales
                    .Select(s => new {Text = s.NoVale + " - " + s.FechaModificado.ToString("g"), s.NoVale}).ToList();

                DesdeLookUpEdit.Properties.DataSource = valesD;

                DesdeLookUpEdit.EditValue = vales.FirstOrDefault().NoVale;

                HastaLookUpEdit.Properties.DataSource = valesH;

                HastaLookUpEdit.EditValue = vales.LastOrDefault().NoVale;

                var tiposMovimientos = vales.Select(s => new {s.TipoMovimientoId, TM = s.TipoMovimiento.Nombre})
                    .Distinct()
                    .OrderBy(s => s.TM)
                    .Select(s => new CheckedListBoxItem(s.TipoMovimientoId, s.TM, CheckState.Checked))
                    .ToArray();

                this.Ventas_CheckedComboBoxEdit.Properties.Items.AddRange(tiposMovimientos);
            }

        }

        private void ImprimirValesButton_Click(object sender, EventArgs e)
        {
            if (DesdeLookUpEdit.EditValue == null || HastaLookUpEdit.EditValue == null || !Ventas_CheckedComboBoxEdit.Properties.Items.GetCheckedValues().Any())
                XtraMessageBox.Show(Globales.MsBoxLook(), "Debe seleccionar un vale de inicio y un vale final y al menos un Tipo de Movimiento de venta.",
                    "Información", MessageBoxButtons.OK, MessageBoxIcon.Hand);
            else
                PrintHelper.ImprimirResumenVales(_turnoId, (string) DesdeLookUpEdit.EditValue,
                    (string) HastaLookUpEdit.EditValue,
                    (string)ImpresoraLookUpEdit.EditValue,
                    Ventas_CheckedComboBoxEdit.Properties.Items.GetCheckedValues().Cast<int>().ToArray());
        }
       
    }
}
