using Caja.Informes;
using CajaComun;
using CajaComun.Datos;
using CajaComunWin.Herramientas;
using DevExpress.LookAndFeel;
using DevExpress.XtraEditors;
using DevExpress.XtraReports.UI;
using System;
using System.Linq;
using System.Windows.Forms;

namespace Caja.Interfaces
{
    public partial class CartaMenu : Form
    {
        private CajaDataContext dc = new CajaDataContext();

        public CartaMenu()
        {
            InitializeComponent();
        }

        private void CartaMenu_Load(object sender, EventArgs e)
        {
            CartaMenuGridControl.DContext = dc;

            cajaBindingSource.DataSource = dc.Caja
                .Where(s => s.EstadoRegistro == (byte)EstadoRegistro.Activo)
                .Select(s => new { s.CajaId, s.NoCaja, s.Descripcion });

        }

        private void CajaLookUpEdit_EditValueChanged(object sender, EventArgs e)
        {
            Cursor = Cursors.WaitCursor;
            RefrescarData();
            GenerarButton.Enabled = true;
            ConfiguracionButton.Enabled = true;
            Cursor = Cursors.Default;
        }

        private void GenerarButton_Click(object sender, EventArgs e)
        {
            if (XtraMessageBox.Show(CajaComunWin.Herramientas.Globales.MsBoxLook(),
                    "¿Confirma que desea borrar menú actual y obtener uno actualizado?", "Confirmación",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) ==
                DialogResult.Yes)
            {
                using (new Wait(Caja.Herramientas.Globales.PantallaPrincipal, "Obteniendo Carta Menú", "Por favor espere...", true))
                {
                    GenerarDatosDeCaja((int)CajaLookUpEdit.EditValue);
                }

                XtraMessageBox.Show(CajaComunWin.Herramientas.Globales.MsBoxLook(), "Carta menú actualizada para la Caja seleccionada.", "Información");

            }
        }

        private void GenerarDatosDeCaja(int cajaId)
        {
            var caja = dc.Caja.FirstOrDefault(s => s.CajaId == cajaId);

            if (caja != null)
            {
                var inventariados = dc.Inventario
                    .Where(s => (s.AreaId == caja.AreaId || (caja.InventarioDeAreasComunes && s.Area.Comun))
                                && s.Producto.ParaLaVenta && s.Producto.EstadoRegistro == (byte)EstadoRegistro.Activo)
                    .Select(s => new
                    {
                        s.AreaId,
                        AreaSolicitudId = s.AreaId,
                        s.ProductoId,
                        Costo = s.Producto.PrecioCosto,
                        TieneExistencia = s.Cantidad > 0
                    }).ToList();

                var compuestos = dc.ProductoArea.Where(s =>
                        (s.AreaId == caja.AreaId || (caja.InventarioDeAreasComunes && s.Area.Comun))
                        && (!s.ProductoAreaCaja.Any() || s.ProductoAreaCaja.Any(c => c.CajaId == caja.CajaId))
                        && s.Producto.ParaLaVenta && s.Producto.EstadoRegistro == (byte)EstadoRegistro.Activo)
                    .ToList()
                    .Where(s => !inventariados.Exists(i =>
                                    i.ProductoId == s.ProductoId && caja.AreaId == s.AreaId))
                    .Select(s => new
                    {
                        s.AreaId,
                        s.AreaSolicitudId,
                        s.ProductoId,
                        s.Costo,
                        TieneExistencia = s.Cantidad > 0
                    }).ToList();

                var noInventariados = dc.Producto
                    .Where(s => s.ParaLaVenta && s.EstadoRegistro == (byte)EstadoRegistro.Activo
                                              && s.NoInventariado && !s.ProductoArea.Any())
                    .Select(s => new
                    {
                        caja.AreaId,
                        AreaSolicitudId = caja.AreaId,
                        s.ProductoId,
                        Costo = s.PrecioCosto,
                        TieneExistencia = false
                    }).ToList();

                var ds = inventariados.Union(compuestos).Union(noInventariados)
                    .Select(s => new CajaComun.Datos.CartaMenu
                    {
                        CajaId = cajaId,
                        AreaId = s.AreaId,
                        AreaSolicitudId = s.AreaSolicitudId,
                        ProductoId = s.ProductoId,
                        Costo = s.Costo,
                        TieneExistencia = s.TieneExistencia,
                        Mostrar = s.TieneExistencia
                    }).ToList();

                DataHelper.ActualizarCamposControl(ds);

                try
                {
                    SeguridadTabla.BloquearTabla("CartaMenu");

                    dc.ExecuteCommand($"DELETE FROM CartaMenu WHERE CajaId = {cajaId}");

                    dc.BulkInsertAll<CajaComun.Datos.CartaMenu>(ds);

                    RefrescarData();
                }
                finally
                {
                    SeguridadTabla.DesbloquearTabla("CartaMenu");
                }

            }
        }

        private void RefrescarData()
        {
            CartaMenuBindingSource.DataSource = dc.CartaMenu.Where(s => s.CajaId == (int)CajaLookUpEdit.EditValue)
                .OrderBy(s => s.Caja.Descripcion).ThenBy(s => s.Area.NombreArea)
                .ThenBy(s => s.AreaSolicitud.NombreArea).ThenBy(s => s.Producto.Categoria.Descripcion)
                .ThenBy(s => s.Producto.Nombre);
            CartaMenuGridView.BestFitColumns();
        }

        private void PreciosSimpleButton_Click(object sender, EventArgs e)
        {
            var report = new MenuXtraReport("Listado Oficial de Precios");
            var printTool = new ReportPrintTool(report);
            printTool.ShowRibbonPreviewDialog(this, UserLookAndFeel.Default);
        }

        private void MenuSimpleButton_Click(object sender, EventArgs e)
        {
            var report = new MenuXtraReport("Menú");
            var printTool = new ReportPrintTool(report);
            printTool.ShowRibbonPreviewDialog(this, UserLookAndFeel.Default);
        }

        private void ConfiguracionButton_Click(object sender, EventArgs e)
        {
            var confFrm = new CartaMenuConfiguracion((int)CajaLookUpEdit.EditValue) { Owner = this };
            confFrm.ShowDialog();
            confFrm.Dispose();
        }
    }
}
