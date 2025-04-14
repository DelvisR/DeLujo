using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data.Linq;
using System.Linq;
using System.Linq.Dynamic;

namespace CajaComun.Datos
{
    public partial class Movimiento
    {
        //Estos métodos limpian el objeto de la Relación para que no de el Error
        //ForeignKeyReferenceAlreadyHasValueException
        public void LimpiarAreaEnviaRecibe()
        {
            _Area = default(EntityRef<Area>);
            _Area1 = default(EntityRef<Area>);
        }

        public void LimpiarClienteSuministradorEnviaRecibe()
        {
            _ClienteSuministradorEnvia = default(EntityRef<ClienteSuministrador>);
            _ClienteSuministradorRecibe = default(EntityRef<ClienteSuministrador>);
        }

        public void LimpiarClienteSuministradorRecibe()
        {
            _ClienteSuministradorRecibe = default(EntityRef<ClienteSuministrador>);
        }

        public bool EnviaHasLoadedOrAssignedValue()
        {
            return _ClienteSuministradorEnvia.HasLoadedOrAssignedValue || _Area.HasLoadedOrAssignedValue;
        }

        public bool RecibeHasLoadedOrAssignedValue()
        {
            return _ClienteSuministradorRecibe.HasLoadedOrAssignedValue || _Area1.HasLoadedOrAssignedValue;
        }

        public void LimpiarEnvia()
        {
            _ClienteSuministradorEnvia = default(EntityRef<ClienteSuministrador>);
            _Area = default(EntityRef<Area>);
        }

        public void LimpiarRecibe()
        {
            _ClienteSuministradorRecibe = default(EntityRef<ClienteSuministrador>);
            _Area1 = default(EntityRef<Area>);
        }




        //public override void BeforeSubmit(CajaDataContext dc, System.Data.Linq.ChangeAction action)
        //{
        //    if (action == ChangeAction.Update && dc.Movimiento.GetOriginalEntityState(this).EstadoRegistro != EstadoRegistro
        //                                      && EstadoRegistro == (byte)CajaComun.EstadoRegistro.Activo)
        //    {
        //        NoMovimiento = GenerarNumeroMovimiento(TipoMovimientoId, false);
        //    }
        //}

        partial void OnValidate(ChangeAction action)
        {
            //using (var dc = new CajaDataContext())
            //{
            //     if (dc.Movimiento.Any())
            //     {
            //         var movimientoCajero = dc.Movimiento.Where(w => w.ModificadoPorUsuarioId == Globales.UsuarioActual.UsuarioId);
            //         if (movimientoCajero.Any() && movimientoCajero.Max(m => m.FechaModificado) > AppHelper.ObtenerFechaServerSql(dc))
            //             throw new CajaException("La fecha y hora de la máquina están alterada o no coinciden con la fecha de los movientos");

            //     }
            //}

            if (action == ChangeAction.Insert)
            {
                var turno = new CajaDataContext().Turno.FirstOrDefault(t => t.TurnoId == this.TurnoId);

                if (turno != null && turno.Cerrado)
                    throw new CajaException("No se pueden realizar operaciones en un Turno cerrado.");

                if (string.IsNullOrEmpty(NoMovimiento))
                    GenerarNumeroMovimientoPendiente();

                if (CajaId != null && string.IsNullOrEmpty(NoVale))
                    GenerarNumeroVale(CajaId);

                if (Cantidad == null) Cantidad = 0;
            }

        }

        void GenerarNumeroVale(int? cajaId)
        {
            var dc = this.GetContext() as CajaDataContext;

            var ultVale = dc.Movimiento.Where(s => s.CajaId == cajaId).Max(s => s.NoVale);

            var nv = "C" + dc.Caja.FirstOrDefault(s => s.CajaId == cajaId).NoCaja.ToString("00")
                     + (ultVale == null ? 1 : int.Parse(ultVale.Substring(3, 7)) + 1).ToString().PadLeft(7, '0');

            NoVale = nv;
        }

        public static Movimiento CrearNuevoMovimientoVenta(CajaDataContext dc)
        {
            var cajaActual = AppHelper.ObtenerCajaActual();
            var turnoActual = AppHelper.ObtenerTurnoActual();
            var usuarioActual = AppHelper.ObtenerUsuarioActual();

            var vales = dc.Movimiento.Where(s => s.EstadoRegistro == (byte)CajaComun.EstadoRegistro.Pendiente && s.TipoMovimiento.EnCaja
                                        && s.CajaId == cajaActual.CajaId
                                        && s.TurnoId == turnoActual.TurnoId
                                        && (usuarioActual.UsuarioId == 0 || s.CreadoPorUsuarioId == usuarioActual.UsuarioId))
                                        .OrderBy(s => s.Documento).ToList();

            var nroVale = vales.Count + 1;

            var nombreVale = (!string.IsNullOrEmpty(cajaActual.NombreVale) ? cajaActual.NombreVale : "Vale") + " ";

            while (vales.Exists(v => v.Documento == (nombreVale + nroVale)))
            {
                nroVale++;
            }

            return new Movimiento
            {
                Documento = nombreVale + nroVale,
                TurnoId = turnoActual.TurnoId,
                CajaId = cajaActual.CajaId,
                TipoMovimientoId = dc.Configuracion.FirstOrDefault().MovimientoVentaId,
                EnviaId = cajaActual.AreaId,
                FechaMovimiento = DateHelper.ObtenerFechaTurnoHoraActual(dc, turnoActual),
                Cantidad = 0,
                EstadoRegistro = (byte)CajaComun.EstadoRegistro.Pendiente
            };
        }

        public static Movimiento ObtenerUltimoMovimientoVenta(CajaDataContext dc)
        {
            var cajaActual = AppHelper.ObtenerCajaActual();
            var turnoActual = AppHelper.ObtenerTurnoActual();

            return dc.Movimiento.Where(s => (s.EstadoRegistro == (byte)CajaComun.EstadoRegistro.Activo || s.EstadoRegistro == (byte)CajaComun.EstadoRegistro.Modificado)
                                                    && s.TipoMovimiento.EnCaja
                                                    && s.CajaId == cajaActual.CajaId
                                                    && s.TurnoId == turnoActual.TurnoId)
                                    .OrderByDescending(s => s.FechaModificado).FirstOrDefault();
        }

        public static (int, string) ObtenerUltimoMovimientoPendiente(CajaDataContext dc)
        {
            var turno = AppHelper.ObtenerTurnoActual();
            var fecha = turno?.FechaInicio ?? AppHelper.ObtenerFechaServerSql(dc);
            var subEncabezado = "P" + fecha.ToString("yy");

            var prenumero = dc.Movimiento.Where(w => w.EstadoRegistro != (byte)CajaComun.EstadoRegistro.Activo
                                                && w.NoMovimiento.Substring(1, 3) == subEncabezado)
                              .Max(m => m.NoMovimiento.Substring(4, 6));

            if (prenumero != null)
                return (int.Parse(prenumero), subEncabezado);

            return (0, subEncabezado);
        }
        /// <summary>
        /// Generar el número del movimiento Pendiente
        /// </summary>
        /// <returns></returns>
        private void GenerarNumeroMovimientoPendiente()
        {
            var dc = this.GetContext() as CajaDataContext;

            var operacion = Enumerado.StringValue("CajaComun.TipoOperacion", this.TipoMovimiento.TipoOperacion.ToString());

            var (prenumero, subEncabezado) = ObtenerUltimoMovimientoPendiente(dc);

            var encabezado = operacion.Substring(0, 1) + subEncabezado;

            var consecutivoConfig = Configuracion.ObtenerConsecutivoMovimientoPendiente();

            var consecutivo = Math.Max(prenumero, consecutivoConfig) + 1;

            var numeroFinal = encabezado + consecutivo.ToString().PadLeft(6, '0');

            this.NoMovimiento = numeroFinal;
        }

        /// <summary>
        /// Generar Número mov fijo
        /// </summary>
        /// <param name="dc"></param>
        /// <param name="movimientos"></param>
        /// <returns></returns>
        void EstablecesNoMovimiento(CajaDataContext dc, IEnumerable<Movimiento> movimientos)
        {
            var operacion = Enumerado.StringValue("CajaComun.TipoOperacion", this.TipoMovimiento.TipoOperacion.ToString());
            var turno = AppHelper.ObtenerTurnoActual();
            var fecha = turno?.FechaInicio ?? AppHelper.ObtenerFechaServerSql(dc);
            var encabezado = operacion.Substring(0, 1) + fecha.ToString("yy");
            string numeroFinal;
            var prenumero = movimientos.Where(w => w.NoMovimiento.Substring(0, 3) == encabezado).Max(m => m.NoMovimiento);
            if (prenumero == null)
            {
                numeroFinal = encabezado + "000001";
            }
            else
            {
                var numeroCadena = (int.Parse(prenumero.Substring(3, 6)) + 1).ToString();
                numeroFinal = encabezado + numeroCadena.PadLeft(6, '0');
            }
            this.NoMovimiento = numeroFinal;

            if (this.TipoMovimiento.Factura)
                EstablecerNoFactura(movimientos, fecha.ToString("yy"));
        }

        private void EstablecerNoFactura(IEnumerable<Movimiento> movimientos, string anyo)
        {
            string numeroFinal;
            string encabezado = "F" + anyo;
            var prenumero = movimientos.Where(w => w.NoFactura != null && w.NoFactura.Substring(0, 3) == encabezado).Max(m => m.NoFactura);
            if (prenumero == null)
            {
                numeroFinal = encabezado + "000001";
            }
            else
            {
                var numeroCadena = (int.Parse(prenumero.Substring(3, 6)) + 1).ToString();
                numeroFinal = encabezado + numeroCadena.PadLeft(6, '0');
            }
            this.NoFactura = numeroFinal;
        }

        /// <summary>
        /// Permite definir según el tipo de movimiento y el campo EnvíaId o RecibeId si se refiere a un área o no
        /// </summary>
        /// <param name="tipoMovimiento"></param>
        /// <param name="campo"></param>
        /// <returns></returns>
        public static bool EsArea(TipoMovimiento tipoMovimiento, string campo)
        {
            if ((campo == "RecibeId" && tipoMovimiento.TipoOperacion == (byte)TipoOperacion.Entrada) ||
                (campo == "EnviaId" && tipoMovimiento.TipoOperacion == (byte)TipoOperacion.Salida))
                return true;

            return tipoMovimiento.Nomenclador == (byte)TipoNomenclador.Area;
        }

        /// <summary>
        /// Permite definir según el tipo de movimiento y el campo EnvíaId o RecibeId si se refiere a un Suministrador o no
        /// </summary>
        /// <param name="tipoMovimiento"></param>
        /// <param name="campo"></param>
        /// <returns></returns>
        public static bool EsEntidad(TipoMovimiento tipoMovimiento, string campo)
        {
            if (tipoMovimiento.Nomenclador == (byte)TipoNomenclador.Suministrador
                && ((campo == "RecibeId" && tipoMovimiento.TipoOperacion == (byte)TipoOperacion.Salida) ||
                    (campo == "EnviaId" && tipoMovimiento.TipoOperacion == (byte)TipoOperacion.Entrada)))
                return true;

            return false;
        }

        //Procesa los detalles buscando sus componentes de forma recursiva y el área al que pertenece
        //private static void ProcesarDetalles(CajaDataContext dc, Movimiento movimiento, Action<CajaDataContext, int, int, decimal, byte, bool, decimal> method)
        private static void ProcesarDetalles(CajaDataContext dc, Movimiento movimiento, List<Inventario> inventarios, List<Producto> productos, Action<CajaDataContext, List<Inventario>, List<Producto>, int, int, decimal, byte, bool, decimal> method)
        {
            foreach (var md in movimiento.MovimientoDetalle.Where(p => !p.Producto.NoInventariado))
            {
                if (md.Producto.Componentes.Any(s => s.ProductoPrimario.EstadoRegistro == (byte)CajaComun.EstadoRegistro.Activo) && dc.ProductoArea.Any(s => s.ProductoId == md.ProductoId && s.AreaId == md.AreaId)) //Si es un producto conformado en dicha área
                    foreach (var componente in md.Producto.Componentes.Where(s => s.ProductoPrimario.EstadoRegistro == (byte)CajaComun.EstadoRegistro.Activo && !s.ProductoPrimario.NoInventariado).ObtenerComponentes(dc, md.Area))
                        method(dc, inventarios, productos, md.AreaId, componente.Key.ProductoId, componente.Value * md.CantidadProducto, movimiento.TipoMovimiento.TipoOperacion, movimiento.TipoMovimiento.Pondera, md.PrecioCosto);
                else
                    method(dc, inventarios, productos, md.AreaId, md.ProductoId, md.CantidadProducto, movimiento.TipoMovimiento.TipoOperacion, movimiento.TipoMovimiento.Pondera, md.PrecioCosto);

                //Si es una doble anotación la proceso en el area recibe como una entrada
                //Lima: le agregué q el tipo de movimiento no fuera de gastos para q no hiciera entrada en el área q recibe
                //Ahora le agregué q si es no inventariado no lo entre
                if (md.Movimiento.TipoMovimiento.TipoOperacion == (byte)TipoOperacion.Salida
                                                && md.Movimiento.TipoMovimiento.Nomenclador == (byte)TipoNomenclador.Area
                                                && md.Movimiento.AreaRecibe != null && md.Movimiento.AreaRecibe.EsInterna
                                                && md.Movimiento.TipoMovimiento.GrupoEstadoResultado != (byte)GrupoEstadoResultado.Gastos
                                                && !md.Producto.NoInventariado)
                    if (md.ProductoDestino.Componentes.Any(s => s.ProductoPrimario.EstadoRegistro == (byte)CajaComun.EstadoRegistro.Activo) && dc.ProductoArea.Any(s => s.ProductoId == md.ProductoDestinoId && s.AreaId == md.Movimiento.RecibeId)) //Si es un producto conformado en dicha área
                        foreach (var componente in md.ProductoDestino.Componentes.Where(s => s.ProductoPrimario.EstadoRegistro == (byte)CajaComun.EstadoRegistro.Activo && !s.ProductoPrimario.NoInventariado).ObtenerComponentes(dc, md.Movimiento.AreaRecibe))
                            method(dc, inventarios, productos, md.Movimiento.RecibeId, componente.Key.ProductoId, componente.Value * (md.Movimiento.TipoMovimientoId == -1 ? md.CantidadProductoDestino : md.CantidadProducto)
                                , (byte)TipoOperacion.Entrada, md.Movimiento.TipoMovimientoId == -1, 0);
                    else
                        method(dc, inventarios, productos, md.Movimiento.RecibeId, md.ProductoDestinoId, md.Movimiento.TipoMovimientoId == -1 ? md.CantidadProductoDestino : md.CantidadProducto
                                , (byte)TipoOperacion.Entrada, md.Movimiento.TipoMovimientoId == -1
                                , md.Movimiento.TipoMovimientoId == -1 ? md.PrecioCosto : md.ProductoDestino.PrecioCosto); //Si es conversión uso cantidades y Costo del producto destino, 
                                                                                                                           //sino el del movimiento.
            }
        }

        /// <summary>
        /// Realiza el Procesamiento de todos los Movimientos cuyo estado es Modificado.
        /// </summary>
        public static void HacerEfectivoMovimientos(int turnoId, CajaDataContext cdc = null, params int[] movimientos)
        {
            var dc = cdc ?? new CajaDataContext();

            var inventarios = dc.Inventario.ToList();
            var productos = dc.Producto.ToList();
            var movs = dc.Movimiento.ToList();
            var usuarios = dc.Usuario.Select(s => new KeyValuePair<int, string>(s.UsuarioId, s.NombreUsuario)).ToList();

            var movimientosAConfirmar = dc.Movimiento.Where(s => s.TurnoId == turnoId && s.EstadoRegistro == (byte)CajaComun.EstadoRegistro.Modificado
                                                                && (movimientos.Length == 0 || movimientos.Contains(s.MovimientoId)))
                                                    .OrderBy(s => s.FechaModificado).ToList();

            var ultimoAConfirmar = int.Parse(movimientosAConfirmar.Max(s => s.NoMovimiento.Substring(4, 6)) ?? "0");

            foreach (var movimiento in movimientosAConfirmar)
            {
                ProcesarDetalles(dc, movimiento, inventarios, productos, Inventario.ProcesarProductoInventario);

                if (movimiento.NoVale == null)
                    movimiento.NoVale = movimiento.NoMovimiento;

                //movimiento.NoMovimiento = GenerarNumeroMovimiento(movimiento, false);
                movimiento.EstablecesNoMovimiento(dc, movs);

                CrearMovimientosDetallesReales(dc, usuarios, turnoId, movimiento.MovimientoId);

                movimiento.EstadoRegistro = (byte)CajaComun.EstadoRegistro.Activo;
            }

            var config = dc.Configuracion.FirstOrDefault();

            var (ultimoPendiente, subEncab) = ObtenerUltimoMovimientoPendiente(dc);
            config.ConsecutivoMovimientoPendiente = Math.Max(ultimoAConfirmar, ultimoPendiente);

            dc.SubmitChanges(TipoSubmit.CamposControlyBitacora);

            if (cdc == null) //si no pasaron ningun DataContext
                ((IDisposable)dc).Dispose();
        }

        /// <summary>
        /// Actualiza las Cantidades Rebajadas por el Cierre de un turno
        /// </summary>
        public static void ActualizarCantidadesRebajadasEnInventario(int turnoId)
        {
            using (var dc = new CajaDataContext())
            {
                var inventarios = dc.Inventario.ToList();
                var productos = new List<Producto>();
                foreach (var movimiento in dc.Movimiento.Where(s => s.TurnoId == turnoId
                                                                && s.EstadoRegistro != (byte)CajaComun.EstadoRegistro.Pendiente
                                                                && s.EstadoRegistro != (byte)CajaComun.EstadoRegistro.Borrado))
                    ProcesarDetalles(dc, movimiento, inventarios, productos, Inventario.ActualizarCantidadesRebajadasInventario);

                dc.SubmitChanges(TipoSubmit.SinBitacora);
                DataHelper.EscribirBitacora(OperacionesDatos.Modificar, "Se actualizaron las Cantidades Procesadas del Inventario en el cierre del turno Id: " + turnoId);
            }
        }

        private static void CrearMovimientosDetallesReales(CajaDataContext dc, List<KeyValuePair<int, string>> usuarios, int turnoId, params int[] filtroMovimientos)
        {
            var movimientos = new List<MovimientoDetalleReal>();

            foreach (var md in dc.MovimientoDetalle.Where(m => m.Movimiento.TurnoId == turnoId && (filtroMovimientos.Length == 0 || filtroMovimientos.Contains(m.MovimientoId)))
                .GroupBy(g => new { g.Movimiento, g.Area, g.Producto, g.ProductoDestino, g.PrecioCosto, g.Precio })
                .Select(s => new { s.Key.Movimiento, s.Key.Area, s.Key.Producto, s.Key.ProductoDestino, s.Key.PrecioCosto, s.Key.Precio, Cantidad = s.Sum(g => g.CantidadProducto) })
                .Where(s => s.Cantidad != 0))
            {
                AgregarMovimientoArbol(dc, md.Movimiento, md.Area, md.Producto, usuarios, ref movimientos, md.PrecioCosto, md.Precio, md.Cantidad, true);

                //Agrego las Salidas que hacen doble anotación como entrada en el área Recibe
                if (md.Movimiento.TipoMovimiento.TipoOperacion == (byte)TipoOperacion.Salida
                                                    && md.Movimiento.TipoMovimiento.Nomenclador == (byte)TipoNomenclador.Area
                                                    && md.Movimiento.AreaRecibe != null && md.Movimiento.AreaRecibe.EsInterna
                                                    && md.Movimiento.TipoMovimiento.GrupoEstadoResultado != (byte)GrupoEstadoResultado.Gastos)
                    AgregarMovimientoArbol(dc, md.Movimiento, md.Movimiento.AreaRecibe, md.ProductoDestino, usuarios, ref movimientos
                        , md.Movimiento.TipoMovimientoId != -1 ? md.PrecioCosto : md.ProductoDestino.PrecioCosto, md.Precio, md.Cantidad, true, true);
                //Se tiene en cuenta que si el movimiento de Salida es conversión cojo el costo del producto destino, sino el costo del movimiento.
            }
        }

        /// <summary>
        /// Obtiene el origen de datos de los movimientos detallados incluyendo el producto compuesto y sus componentes
        /// </summary>
        /// <param name="fechaInicio">Fecha inicial</param>
        /// <param name="fechaFinal">Fecha Final</param>
        /// <param name="usuarios">Lista de Usuarios del Sistema</param>
        /// <param name="movimientos">Lista de Salida con los movimientos</param>
        /// <param name="incluirTodosLosMovimientos">¿Incluir los Movimientos Pendientes y Borrados?</param>
        /// <returns></returns>
        public static void ObtenerMovimientosArbol(DateTime fechaInicio, DateTime fechaFinal, List<KeyValuePair<int, string>> usuarios, ref List<MovimientoDetalleReal> movimientos, bool incluirTodosLosMovimientos = false)
        {
            //var movimientos = new List<MovimientoDetalleReal>();

            using (var dc = new CajaDataContext())
            {
                //Proceso los Movimientos de turnos NO cerrados y que cumplen el rango de fecha
                foreach (var md in dc.MovimientoDetalle.Where(m => m.Movimiento.EstadoRegistro != (byte)CajaComun.EstadoRegistro.Activo
                                                                && (incluirTodosLosMovimientos || m.Movimiento.EstadoRegistro == (byte)CajaComun.EstadoRegistro.Modificado)
                                                                && m.Movimiento.FechaModificado >= fechaInicio && m.Movimiento.FechaModificado <= fechaFinal)
                    .GroupBy(g => new { g.Movimiento, g.Area, g.Producto, g.ProductoDestino, g.PrecioCosto, g.Precio })
                    .Select(s => new { s.Key.Movimiento, s.Key.Area, s.Key.Producto, s.Key.ProductoDestino, s.Key.PrecioCosto, s.Key.Precio, Cantidad = s.Sum(g => g.CantidadProducto) })
                    .Where(s => s.Cantidad != 0))
                {
                    AgregarMovimientoArbol(dc, md.Movimiento, md.Area, md.Producto, usuarios, ref movimientos, md.PrecioCosto, md.Precio, md.Cantidad);

                    //Agrego las Salidas que hacen doble anotación como entrada en el área Recibe
                    if (md.Movimiento.TipoMovimiento.TipoOperacion == (byte)TipoOperacion.Salida
                                                        && md.Movimiento.TipoMovimiento.Nomenclador == (byte)TipoNomenclador.Area
                                                        && md.Movimiento.AreaRecibe != null && md.Movimiento.AreaRecibe.EsInterna
                                                        && md.Movimiento.TipoMovimiento.GrupoEstadoResultado != (byte)GrupoEstadoResultado.Gastos)
                        AgregarMovimientoArbol(dc, md.Movimiento, md.Movimiento.AreaRecibe, md.ProductoDestino, usuarios, ref movimientos, md.PrecioCosto, md.Precio, md.Cantidad, false, true);
                }
            }

            //return movimientos;
        }

        //private static void AgregarMovimientoArbol(CajaDataContext dc, Movimiento movimiento, Area area, Producto producto, ref List<MovimientoDetalleReal> movimientos, decimal costo, decimal precio, decimal cantidad, bool salvarEnBD = false, bool esDobleAnotacion = false, int padreId = -1)
        //{
        //    //Creamos el padre del producto
        //    var id = movimientos.Any() ? movimientos.Max(s => s.Id) + 1 : 1;

        //    var mov = new MovimientoDetalleReal
        //               {
        //                   Id = id,
        //                   PadreId = padreId,
        //                   TipoMovimiento = movimiento.TipoMovimiento.Abreviatura,
        //                   Operacion = movimiento.TipoMovimiento.TipoOperacion == (byte)TipoOperacion.Salida && !esDobleAnotacion ? "Salida" : "Entrada",
        //                   Turno = movimiento.Turno == null ? string.Empty : movimiento.Turno.Descripcion + " (" + String.Format("{0:dd/MM/yyyy h:mm t}", movimiento.Turno.FechaInicio) + ")",
        //                   Caja = movimiento.Caja == null ? null : movimiento.Caja.NoCaja + " - " + movimiento.Caja.Descripcion,
        //                   MovimientoId = movimiento.MovimientoId,
        //                   NoMovimiento = movimiento.NoMovimiento,
        //                   NoVale = movimiento.NoVale,
        //                   AreaId = area.AreaId,
        //                   EnviaId = movimiento.EnviaId,
        //                   Envia = ObtenerEnvia(movimiento, area.Abreviatura),
        //                   RecibeId = movimiento.RecibeId,
        //                   Recibe = ObtenerRecibe(movimiento, area.Abreviatura),
        //                   FechaMovimiento = movimiento.FechaModificado,
        //                   Categoria = producto.Categoria.Nombre,
        //                   ProductoId = producto.ProductoId,
        //                   Producto = producto.Codigo,
        //                   Nombre = producto.Nombre,
        //                   UM = producto.UnidadMedida.Abreviatura,
        //                   Cantidad = cantidad,
        //                   Costo = costo,
        //                   Precio = precio,
        //                   Usuario = movimiento.ModificadoPorUsuario.NombreUsuario,
        //                   EstadoRegistro = movimiento.EstadoRegistro
        //               };

        //    if (salvarEnBD)
        //    {
        //        dc.MovimientoDetalleReal.InsertOnSubmit(mov);
        //        dc.SubmitChanges();
        //        id = mov.Id;
        //    }
        //    else
        //        movimientos.Add(mov);

        //    //Verificamos si es Compuesto para agregar sus componentes como hijos del anterior
        //    if (producto.Componentes.Any(s => s.ProductoPrimario.EstadoRegistro == (byte)EstadoNomenclador.Activo) && dc.ProductoArea.Any(s => s.ProductoId == producto.ProductoId && s.AreaId == area.AreaId))
        //    {
        //        foreach (var componente in producto.Componentes.Where(s => s.ProductoPrimario.EstadoRegistro == (byte)EstadoNomenclador.Activo))
        //            AgregarMovimientoArbol(dc, movimiento, area, componente.ProductoPrimario, ref movimientos, componente.ProductoPrimario.PrecioCosto, 0, componente.Cantidad * cantidad, salvarEnBD, esDobleAnotacion, id);
        //    }
        //}

        public static void AgregarMovimientoArbol(CajaDataContext dc, Movimiento movimiento, Area area, Producto producto, List<KeyValuePair<int, string>> usuarios, ref List<MovimientoDetalleReal> movimientos, decimal costo, decimal precio, decimal cantidad, bool salvarEnBD = false, bool esDobleAnotacion = false, MovimientoDetalleReal padre = null)
        {
            //Creamos el padre del producto
            var id = movimientos.Any() ? movimientos.Max(s => s.Id) + 1 : 1;

            var newPadre = new MovimientoDetalleReal
            {
                Id = id,
                Padre = padre,
                PadreId = padre?.Id,
                TipoMovimiento = movimiento.TipoMovimiento.Abreviatura,
                Agrupado = movimiento.TipoMovimiento.Agrupado,
                Operacion = movimiento.TipoMovimiento.TipoOperacion == (byte)TipoOperacion.Salida && !esDobleAnotacion ? "Salida" : "Entrada",
                TurnoId = movimiento.TurnoId,
                Turno = movimiento.Turno == null ? string.Empty : movimiento.Turno.Descripcion + $" ({movimiento.Turno.FechaInicio:dd/MM/yyyy h:mm t})",
                TurnoCerrado = movimiento.Turno != null && movimiento.Turno.Cerrado,
                Caja = movimiento.Caja == null ? null : movimiento.Caja.NoCaja + " - " + movimiento.Caja.Descripcion,
                MovimientoId = movimiento.MovimientoId,
                NoMovimiento = movimiento.NoMovimiento,
                NoVale = movimiento.NoVale,
                Documento = movimiento.Documento,
                AreaId = area.AreaId,
                Area = area.Abreviatura,
                EnviaId = movimiento.EnviaId,
                Envia = ObtenerEnvia(movimiento, area.Abreviatura),
                RecibeId = movimiento.RecibeId,
                Recibe = ObtenerRecibe(movimiento, area.Abreviatura),
                FechaMovimiento = movimiento.FechaMovimiento,
                Categoria = producto.Categoria.Nombre,
                ProductoId = producto.ProductoId,
                Producto = producto.Codigo,
                Nombre = producto.Nombre,
                UM = producto.UnidadMedida.Abreviatura,
                Cantidad = cantidad,
                Costo = costo,
                Precio = precio,
                NoInventariado = producto.NoInventariado,
                Usuario = usuarios.FirstOrDefault(s => s.Key == movimiento.ModificadoPorUsuarioId).Value,
                EstadoRegistro = salvarEnBD ? (byte)CajaComun.EstadoRegistro.Activo : movimiento.EstadoRegistro
            };

            if (salvarEnBD)
            {
                dc.MovimientoDetalleReal.InsertOnSubmit(newPadre);
                //dc.SubmitChanges();
                //id = newPadre.Id;
            }
            else
                movimientos.Add(newPadre);

            //Verificamos si es Inventariado y es Compuesto para agregar sus componentes como hijos del anterior
            if (!producto.NoInventariado && producto.Componentes.Any(s => s.ProductoPrimario.EstadoRegistro == (byte)CajaComun.EstadoRegistro.Activo) && dc.ProductoArea.Any(s => s.ProductoId == producto.ProductoId && s.AreaId == area.AreaId))
            {
                foreach (var componente in producto.Componentes.Where(s => s.ProductoPrimario.EstadoRegistro == (byte)CajaComun.EstadoRegistro.Activo))
                    AgregarMovimientoArbol(dc, movimiento, area, componente.ProductoPrimario, usuarios, ref movimientos, componente.ProductoPrimario.PrecioCosto, 0, componente.Cantidad * cantidad, salvarEnBD, esDobleAnotacion, newPadre);
            }
        }

        public static string ObtenerEnvia(Movimiento movimiento, string area)
        {
            switch (movimiento.TipoMovimiento.TipoOperacion)
            {
                case (byte)TipoOperacion.Entrada:
                    return movimiento.TipoMovimiento.Nomenclador == (byte)TipoNomenclador.Ninguno
                                ? string.Empty
                                : movimiento.TipoMovimiento.Nomenclador == (byte)TipoNomenclador.Area
                                      ? movimiento.AreaEnvia == null ? string.Empty : movimiento.AreaEnvia.Abreviatura
                                      : movimiento.ClienteSuministradorEnvia == null ? string.Empty : movimiento.ClienteSuministradorEnvia.Nombre;
                case (byte)TipoOperacion.Salida:
                    //envia = movimiento.AreaEnvia == null ? null : movimiento.AreaEnvia.Abreviatura;
                    return area;
            }
            return string.Empty;
        }

        public static bool EsFacturaMinorista(TipoMovimiento tipoMovimiento)
        {
            return tipoMovimiento.TipoOperacion == (byte)TipoOperacion.Salida
                   && tipoMovimiento.Factura
                   && tipoMovimiento.Nomenclador == (byte)TipoNomenclador.Ninguno;
        }

        public static string ObtenerRecibe(Movimiento movimiento, string area)
        {
            switch (movimiento.TipoMovimiento.TipoOperacion)
            {
                case (byte)TipoOperacion.Entrada:
                    //recibe = movimiento.AreaRecibe == null ? null : movimiento.AreaRecibe.Abreviatura;break;
                    return area;
                case (byte)TipoOperacion.Salida:
                    return movimiento.TipoMovimiento.Nomenclador == (byte)TipoNomenclador.Ninguno
                                 ? EsFacturaMinorista(movimiento.TipoMovimiento)
                                     ? movimiento.FacturaDetalle?.Cliente
                                     : string.Empty
                                 : movimiento.TipoMovimiento.Nomenclador == (byte)TipoNomenclador.Area
                                       ? movimiento.AreaRecibe == null ? string.Empty : movimiento.AreaRecibe.Abreviatura
                                      : movimiento.ClienteSuministradorRecibe == null ? string.Empty : movimiento.ClienteSuministradorRecibe.Nombre;
            }
            return string.Empty;
        }

        public static void CerrarTurnoEnMovimientosDetallesReales(CajaDataContext dc, int turnoId)
        {
            foreach (var movR in dc.MovimientoDetalleReal.Where(s => s.TurnoId == turnoId))
                movR.TurnoCerrado = true;

            dc.SubmitChanges(TipoSubmit.SinBitacora);
            DataHelper.EscribirBitacora(OperacionesDatos.Modificar, "Se cerró el Turno en los Movimientos Reales. Turno Id: " + turnoId);

        }

        public static void CrearMovimientosDesdeImportacion(List<ImportExport> movimientos)
        {
            var turnoActual = AppHelper.ObtenerTurnoActual();

            using (var dc = new CajaDataContext())
            {
                var fechaMov = DateHelper.ObtenerFechaTurnoHoraActual(dc, turnoActual);

                foreach (var m in movimientos)
                {
                    var movimiento = new Movimiento
                    {
                        TurnoId = turnoActual.TurnoId,
                        TipoMovimientoId = m.TipoMovimientoId,
                        FechaMovimiento = fechaMov,
                        Documento = m.Documento,
                        EnviaId = m.EnviaId,
                        RecibeId = (int)m.RecibeId,
                        Propina = m.Propina,
                        Descuento = m.Descuento,
                        EstadoRegistro = (byte)CajaComun.EstadoRegistro.Modificado
                    };

                    var detalles = m.Detalles.Select(d => new MovimientoDetalle
                    {
                        AreaId = d.AreaId,
                        AreaSolicitudId = d.AreaSolicitudId,
                        ProductoId = d.ProductoId,
                        ProductoDestinoId = d.ProductoId,
                        PrecioCosto = d.PrecioCosto,
                        PrecioCostoAnterior = d.PrecioCosto,
                        Precio = d.Precio,
                        CantidadProducto = d.Cantidad,
                        CantidadInventario = d.Cantidad
                    });

                    movimiento.MovimientoDetalle.AddRange(detalles);

                    dc.Movimiento.InsertOnSubmit(movimiento);
                }

                dc.SubmitChanges();
            }
        }

        /// <summary>
        /// Lima, importar los detalles de los movimientos, hechos en el teléfono.
        /// solo traigo los productos vendidos, creo aki la cabeza del movimiento
        /// </summary>
        /// <param name="ventas"></param>
        /// <param name="areaid"></param>
        /// <param name="usuarioId"></param>
        public static void CrearMovimientosDesdeImportacionTelefono(List<ImportTelefono> ventas, int areaid, int usuarioId)
        {
            using (var dc = new CajaDataContext())
            {
                // Chequear
                var productosEnVenta = from v in ventas
                                       join p in dc.Producto on v.ProductId equals p.ProductoId into pv
                                       from p in pv.DefaultIfEmpty()
                                       select new { p, v.TotalQuantity };

                if (productosEnVenta.Any(pv => pv.p == null))
                    throw new CajaException("Existen Productos que no se encuentran en el nomenclador.");

                var turnoActual = AppHelper.ObtenerTurnoActual();
                var fechaMov = DateHelper.ObtenerFechaTurnoHoraActual(dc, turnoActual);
                var doc = $"SA-{areaid}-{fechaMov.Year.ToString().Right(2)}-{fechaMov.Month}-{fechaMov.Day}";

                var movimiento = new Movimiento
                {
                    TurnoId = turnoActual.TurnoId,
                    TipoMovimientoId = dc.Configuracion.FirstOrDefault().MovimientoVentaId,
                    FechaMovimiento = fechaMov,
                    Documento = doc,
                    EnviaId = areaid,
                    Propina = 0,
                    Descuento = 0,
                    EstadoRegistro = (byte)CajaComun.EstadoRegistro.Modificado,
                    CreadoPorUsuarioId = usuarioId
                };

                var detalles = productosEnVenta.Select(pv => new MovimientoDetalle
                {
                    AreaId = areaid,
                    AreaSolicitudId = areaid,
                    ProductoId = pv.p.ProductoId,
                    ProductoDestinoId = pv.p.ProductoId,
                    PrecioCosto = pv.p.PrecioCosto,
                    PrecioCostoAnterior = pv.p.PrecioCosto,
                    Precio = pv.p.PrecioVenta,
                    CantidadProducto = pv.TotalQuantity,
                    CantidadInventario = pv.TotalQuantity
                });

                movimiento.MovimientoDetalle.AddRange(detalles);

                dc.Movimiento.InsertOnSubmit(movimiento);

                dc.SubmitChanges();
            }
        }
    }

    [Serializable]
    public class ImportExport
    {
        public DateTime Fecha { get; set; }
        public int TipoMovimientoId { get; set; }
        public decimal Propina { get; set; }
        public decimal Descuento { get; set; }
        public int EnviaId { get; set; } = 0;
        public int RecibeId { get; set; } = 0;
        public string NoMovimiento { get; set; }
        public string Documento { get; set; }
        public List<DetalleImportExport> Detalles { get; set; }
    }

    [Serializable]
    public class DetalleImportExport
    {
        public int AreaId { get; set; }
        public int AreaSolicitudId { get; set; }
        public int ProductoId { get; set; }
        public decimal PrecioCosto { get; set; }
        public decimal Precio { get; set; }
        public decimal Cantidad { get; set; }
    }

    [Serializable]
    public class ImportTelefono
    {
        [JsonProperty("productId")]
        public int ProductId { get; set; }

        [JsonProperty("totalQuantity")]
        public decimal TotalQuantity { get; set; }

        [JsonProperty("unitPrice")]
        public decimal UnitPrice { get; set; }
    }

}
