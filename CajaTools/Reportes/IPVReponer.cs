using System;
using System.Collections.Generic;
using System.Drawing.Printing;
using System.Linq;
using System.Windows.Forms;
using CajaComun;
using CajaComun.Datos;
using CajaComunWin.Herramientas;
using DevExpress.LookAndFeel;
using DevExpress.Utils.Menu;
using DevExpress.XtraSplashScreen;

namespace CajaTools.Reportes
{

    public partial class IPVReponer : Form
    {
        public static List<DatosIPV> NewIpv;

        private CajaDataContext _dc;

        public IPVReponer(CajaDataContext dc, int turnoId)
        {
            InitializeComponent();

            _dc = dc;

            NewIpv = ObtenerIpv(turnoId);

            var reponer = new List<IpvReponerData>();

            var provision = dc.Provision.Where(s => s.Porciento != 0 && decimal.Truncate(s.Cantidad * s.Porciento / 100) != 0 && !s.Producto.NoInventariado);

            foreach (var item in provision)
            {
                if (item.Producto.Componentes.Any(s => s.ProductoPrimario.EstadoRegistro == (byte) EstadoRegistro.Activo) && dc.ProductoArea.Any(s => s.ProductoId == item.ProductoId && s.AreaId == item.AreaId)) //Es Compuesto para esa área y se desglosa
                {
                    reponer.AddRange(item.Producto.Componentes.Where(s => s.ProductoPrimario.EstadoRegistro == (byte) EstadoRegistro.Activo && !s.ProductoPrimario.NoInventariado).ObtenerComponentes(dc, item.Area).Select(
                            componente => new IpvReponerData
                            {
                                Area = item.Area,
                                Producto = componente.Key,
                                Cantidad = componente.Value * item.Ajuste
                            }));
                }
                else 
                    reponer.Add(new IpvReponerData
                    {
                        Area = item.Area,
                        Producto = item.Producto,
                        Cantidad = item.Ajuste
                    });
            }

            NewIpv.AddRange(reponer.GroupBy(s => new {s.Area, s.Producto}).Select(s => new DatosIPV
            {
                TurnoId = turnoId,
                AreaId = s.Key.Area.AreaId,
                Area = s.Key.Area.Abreviatura,
                Categoria = s.Key.Producto.Categoria.Nombre,
                ProductoId = s.Key.Producto.ProductoId,
                Codigo = s.Key.Producto.Codigo,
                Nombre = s.Key.Producto.Nombre,
                UM = s.Key.Producto.UnidadMedida.Abreviatura,
                PrecioCosto = s.Key.Producto.PrecioCosto,
                Movimiento = "Ajustado",
                Cantidad = s.Sum(q => q.Cantidad),
                Orden = 100
            }));
            
            DLUtilIPVReponerPivotGridControl.DataSource = NewIpv;

            DLUtilIPVReponerPivotGridControl.BestFit();

            //IPVPivotGridControl.Refresh();
            DLUtilIPVReponerPivotGridControl.OptionsDataField.EnableFilteringByData = true;

            IPVReponerLayoutMRUEdit.PivotControl = DLUtilIPVReponerPivotGridControl;
            IPVReponerLayoutMRUEdit.DContext = dc;

            Left = Top = 20;
            Width = Screen.PrimaryScreen.WorkingArea.Width-40;
            Height = Screen.PrimaryScreen.WorkingArea.Height-40;
        }

        private List<DatosIPV> ObtenerIpv(int turnoId)
        {
            //obtengo IPV
            //todas las que estan en Detalle mov
            var areas1 = _dc.MovimientoDetalle.Where(s => s.Movimiento.TurnoId == turnoId && s.Movimiento.EstadoRegistro != (byte)EstadoRegistro.Pendiente && s.Movimiento.EstadoRegistro != (byte)EstadoRegistro.Borrado).Select(s => s.Area);
            //todas las que se le hace doble anotación
            var areas2 = _dc.MovimientoDetalle.Where(w => w.Movimiento.TurnoId == turnoId && w.Movimiento.EstadoRegistro != (byte)EstadoRegistro.Pendiente && w.Movimiento.EstadoRegistro != (byte)EstadoRegistro.Borrado && w.Movimiento.TipoMovimiento.TipoOperacion == (byte)TipoOperacion.Salida
                                                         && w.Movimiento.TipoMovimiento.Nomenclador == (byte)TipoNomenclador.Area
                                                         && w.Movimiento.AreaRecibe != null && w.Movimiento.AreaRecibe.EsInterna).Select(s => s.Movimiento.AreaRecibe);
            var areas = areas1.Union(areas2).Distinct().Select(s => s.AreaId).ToArray();

            return Inventario.ObtenerIPV(turnoId, areas);
        }

        private void ImprimirExcelButton_Click(object sender, System.EventArgs e)
        {
            CajaPrintableComponentLink.Component = DLUtilIPVReponerPivotGridControl;

            CajaPrintableComponentLink.CreateDocument();

            CajaPrintableComponentLink.ShowRibbonPreviewDialog(UserLookAndFeel.Default);
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            SplashScreenManager.CloseForm(false);
            Owner.Enabled = false;
        }

        private void ReponerButton_Click(object sender, EventArgs e)
        {
            ApplicationHelper.Wait(this, "Procesando", "Por favor espere...", true);

            var reponer = new Reponer(_dc);
            reponer.ShowDialog(this);
        }

        private void IPVReponer_Activated(object sender, EventArgs e)
        {
            Enabled = true;
        }
    }

    class IpvReponerData
    {
        public Area Area { get; set; }
        public Producto Producto { get; set; }
        public decimal Cantidad { get; set; }
    }
}
