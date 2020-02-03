using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic;
using Caja.Herramientas;
using CajaComun;
using CajaComun.Datos;
using FondoCambio = CajaComun.Datos.FondoCambio;

namespace Caja.Interfaces
{
    public partial class FondosCambio : Telerik.WinControls.UI.ShapedForm
    {
        private CajaDataContext dc = new CajaDataContext();

        private List<FondoCambio> fondos;

        public FondosCambio()
        {
            InitializeComponent();

            var conf = dc.Configuracion.FirstOrDefault();

            if (conf == null) return;

            fondos = dc.FondoCambio.Where(f => f.CajaId == Globales.NoCaja.CajaId && f.TurnoId == Globales.Turno.TurnoId).ToList();

            var caja = dc.Caja.FirstOrDefault(c => c.CajaId == Globales.NoCaja.CajaId);

            if (conf.BloquearFondoCambioSiMovimiento && caja.FondoCambio.Any() && caja.Movimiento.Any()) //Ya hay datos para dicha caja
            {
                FondoGridView.OptionsBehavior.Editable = false;
                AceptarButton.Enabled = false;
            }
            else
            {
                var yaHabiaFondo = fondos.Any();

                foreach (var m in dc.TipoMoneda.ToList().Where(f => f.EstadoRegistro == (byte)EstadoRegistro.Activo && !fondos.Exists(s => s.TipoMonedaId == f.TipoMonedaId)))
                {
                    fondos.Add(new FondoCambio
                                    {
                                        CajaId = Globales.NoCaja.CajaId,
                                        TurnoId = Globales.Turno.TurnoId,
                                        //TipoMoneda = m, Esto es lo ideal pero entonces LINQ autoinserta la fila en "FondoCambio"
                                        Moneda = m.Abreviatura,
                                        TipoMonedaId = m.TipoMonedaId,
                                        Valor = yaHabiaFondo ? 0 : m.FondoCambio
                                    });
                }
            }

            fondoCambioBindingSource.DataSource = fondos;
        }

        private void AceptarButton_Click(object sender, EventArgs e)
        {
            var fondosCambio = dc.FondoCambio.Where(f => f.CajaId == Globales.NoCaja.CajaId && f.TurnoId == Globales.Turno.TurnoId).ToList();
            
            var insertar = fondos.Where(f => f.Valor > 0 && !fondosCambio.Exists(fc => fc.TipoMonedaId == f.TipoMonedaId));
            var eliminar = fondos.Where(f => f.Valor == 0 && fondosCambio.Exists(fc => fc.TipoMonedaId == f.TipoMonedaId));
            
            dc.FondoCambio.InsertAllOnSubmit(insertar);
            dc.FondoCambio.DeleteAllOnSubmit(eliminar);

            dc.SubmitChanges();
        }

        private void Button_ToolTipTextNeeded(object sender, Telerik.WinControls.ToolTipTextNeededEventArgs e)
        {
            switch (((Telerik.WinControls.UI.RadButtonElement)sender).Text)
            {
                case "&Confirmar":
                    e.ToolTipText = "Confirma el fondo suministrado";
                    break;
                case "Ce&rrar":
                    e.ToolTipText = "Cancela y Cierra pantalla";
                    break;
            }
        }
    }
}
