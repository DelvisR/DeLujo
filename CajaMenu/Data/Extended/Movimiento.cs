using CajaMenu.Models;
using Microsoft.EntityFrameworkCore;

namespace CajaMenu.Data
{
    public partial class Movimiento : IEntity
    {
        public void OnBeforeSaveChanges(ApplicationDbContext context, EntityState state)
        {
            var turno = context.Turno.FirstOrDefault(s => s.TurnoId == TurnoId);

            if (turno == null) return;

            if (turno is { Cerrado: true })
                throw new TurnoCerradoException("No se pueden realizar operaciones en un Turno cerrado.");

            if (state != EntityState.Deleted)
            {
                var fechaHora = turno.FechaInicio;

                var sqlDateTime = GetServerDateTime(context);

                fechaHora = new DateTime(fechaHora.Year, fechaHora.Month, fechaHora.Day, sqlDateTime.Hour, sqlDateTime.Minute, sqlDateTime.Second);

                FechaCreado = sqlDateTime;
                FechaModificado = sqlDateTime;
                FechaMovimiento = fechaHora;
            }

            if (state == EntityState.Added)
            {
                var tipoOperacion = TipoMovimiento?.TipoOperacion
                                    ?? context.TipoMovimiento.FirstOrDefault(s => s.TipoMovimientoId == this.TipoMovimientoId)?.TipoOperacion ?? 2;

                if (string.IsNullOrEmpty(NoMovimiento))
                    GenerarNumeroMovimientoPendiente(context, turno, tipoOperacion);

                if (CajaId != null && string.IsNullOrEmpty(NoVale))
                    GenerarNumeroVale(context, CajaId);
            }
        }

        private static DateTime GetServerDateTime(ApplicationDbContext context)
        {
            return context.Database.SqlQuery<DateTime>($"SELECT GETDATE();").AsEnumerable().FirstOrDefault();
        }

        private void GenerarNumeroMovimientoPendiente(ApplicationDbContext dc, Turno turno, byte tipoOperacion)
        {
            var operacion = Enum.GetName(typeof(TipoOperacion), tipoOperacion);

            var (prenumero, subEncabezado) = ObtenerUltimoMovimientoPendiente(dc, turno);

            var encabezado = operacion[..1] + subEncabezado;

            var consecutivoConfig = dc.Configuracion.SingleOrDefault()?.ConsecutivoMovimientoPendiente ?? 0;

            var consecutivo = Math.Max(prenumero, consecutivoConfig) + 1;

            var numeroFinal = encabezado + consecutivo.ToString().PadLeft(6, '0');

            this.NoMovimiento = numeroFinal;
        }

        public (int, string) ObtenerUltimoMovimientoPendiente(ApplicationDbContext dc, Turno turno)
        {
            var fecha = turno.FechaInicio;
            var subEncabezado = "P" + fecha.ToString("yy");

            var prenumero = dc.Movimiento.Where(w => w.EstadoRegistro != (byte)CajaMenu.Models.EstadoRegistro.Activo
                                                     && w.NoMovimiento.Substring(1, 3) == subEncabezado)
                .Max(m => m.NoMovimiento.Substring(4, 6));

            if (prenumero != null)
                return (int.Parse(prenumero), subEncabezado);

            return (0, subEncabezado);
        }

        void GenerarNumeroVale(ApplicationDbContext dc, int? cajaId)
        {
            var ultVale = dc.Movimiento.Where(s => s.CajaId == cajaId).Max(s => s.NoVale);

            var nv = "C" + (dc.Caja.FirstOrDefault(s => s.CajaId == cajaId)?.NoCaja ?? 0).ToString("00")
                         + (ultVale == null ? 1 : int.Parse(ultVale.Substring(3, 7)) + 1).ToString().PadLeft(7, '0');

            NoVale = nv;
        }
    }
}
