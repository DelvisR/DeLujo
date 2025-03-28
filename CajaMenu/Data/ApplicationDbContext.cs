using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace CajaMenu.Data;

public partial class ApplicationDbContext : DbContext
{
    public ApplicationDbContext()
    {
    }

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Actualizacion> Actualizacion { get; set; }

    public virtual DbSet<Area> Area { get; set; }

    public virtual DbSet<Bitacora> Bitacora { get; set; }

    public virtual DbSet<Caja> Caja { get; set; }

    public virtual DbSet<CartaMenu> CartaMenu { get; set; }

    public virtual DbSet<CartaMenuConfiguracion> CartaMenuConfiguracion { get; set; }

    public virtual DbSet<Categoria> Categoria { get; set; }

    public virtual DbSet<ClienteSuministrador> ClienteSuministrador { get; set; }

    public virtual DbSet<Configuracion> Configuracion { get; set; }

    public virtual DbSet<DeclaracionEfectivo> DeclaracionEfectivo { get; set; }

    public virtual DbSet<Excepcion> Excepcion { get; set; }

    public virtual DbSet<ExtraccionEfectivo> ExtraccionEfectivo { get; set; }

    public virtual DbSet<FondoCambio> FondoCambio { get; set; }

    public virtual DbSet<Inventario> Inventario { get; set; }

    public virtual DbSet<Ipv> Ipv { get; set; }

    public virtual DbSet<Licencia> Licencia { get; set; }

    public virtual DbSet<MenuItem> MenuItem { get; set; }

    public virtual DbSet<MonedaBilleteMenudo> MonedaBilleteMenudo { get; set; }

    public virtual DbSet<Movimiento> Movimiento { get; set; }

    public virtual DbSet<MovimientoDetalle> MovimientoDetalle { get; set; }

    public virtual DbSet<MovimientoDetalleFijo> MovimientoDetalleFijo { get; set; }

    public virtual DbSet<MovimientoDetalleReal> MovimientoDetalleReal { get; set; }

    public virtual DbSet<MovimientoFijo> MovimientoFijo { get; set; }

    public virtual DbSet<PedidoDeMateriasPrimas> PedidoDeMateriasPrimas { get; set; }

    public virtual DbSet<Permiso> Permiso { get; set; }

    public virtual DbSet<Producto> Producto { get; set; }

    public virtual DbSet<ProductoArea> ProductoArea { get; set; }

    public virtual DbSet<ProductoAreaCaja> ProductoAreaCaja { get; set; }

    public virtual DbSet<ProductoConformador> ProductoConformador { get; set; }

    public virtual DbSet<ProductoProceso> ProductoProceso { get; set; }

    public virtual DbSet<Provision> Provision { get; set; }

    public virtual DbSet<ResumeSeguridad> ResumeSeguridad { get; set; }

    public virtual DbSet<Rol> Rol { get; set; }

    public virtual DbSet<SysLayout> SysLayout { get; set; }

    public virtual DbSet<TablaSistema> TablaSistema { get; set; }

    public virtual DbSet<TipoArea> TipoArea { get; set; }

    public virtual DbSet<TipoBilleteMenudo> TipoBilleteMenudo { get; set; }

    public virtual DbSet<TipoMoneda> TipoMoneda { get; set; }

    public virtual DbSet<TipoMovimiento> TipoMovimiento { get; set; }

    public virtual DbSet<Trabajadores> Trabajadores { get; set; }

    public virtual DbSet<Turno> Turno { get; set; }

    public virtual DbSet<UnidadMedida> UnidadMedida { get; set; }

    public virtual DbSet<Usuario> Usuario { get; set; }

    public virtual DbSet<UsuarioCargo> UsuarioCargo { get; set; }

    public virtual DbSet<UsuarioRol> UsuarioRol { get; set; }

    public virtual DbSet<View1> View1 { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlServer("Name=ConnectionStrings:DefaultConnection");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.UseCollation("Modern_Spanish_CI_AS");

        modelBuilder.Entity<Actualizacion>(entity =>
        {
            entity.Property(e => e.ActualizacionId).HasColumnName("ActualizacionID");
            entity.Property(e => e.EstadoRegistro).HasDefaultValue((byte)1);
            entity.Property(e => e.FechaCreado)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.FechaModificado)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.NombreFicheroActualizacion).HasMaxLength(150);
            entity.Property(e => e.Version)
                .IsRowVersion()
                .IsConcurrencyToken();
        });

        modelBuilder.Entity<Area>(entity =>
        {
            entity.HasKey(e => e.AreaId).HasName("PK_AreaID");

            entity.Property(e => e.Abreviatura).HasMaxLength(20);
            entity.Property(e => e.Codigo)
                .HasMaxLength(10)
                .HasDefaultValueSql("((0))");
            entity.Property(e => e.Comun).HasComment("Si el área es comun comparte su inventario con las demás áreas");
            entity.Property(e => e.ConsecutivoFactura).HasMaxLength(6);
            entity.Property(e => e.EsInterna)
                .HasDefaultValue(true)
                .HasComment("1-Interna; 0-Externa");
            entity.Property(e => e.EstadoRegistro)
                .HasDefaultValue((byte)1)
                .HasComment("Activo = 1, Borrado = 2, Inactivo = 3, Modificado = 4, Pendiente = 5, NoVisible=6");
            entity.Property(e => e.FechaCreado)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.FechaModificado)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.ImprimeVale).HasComment("Si imprime el vale de solicitud de los productos");
            entity.Property(e => e.NombreArea).HasMaxLength(50);
            entity.Property(e => e.NombreImpresora).HasMaxLength(50);
            entity.Property(e => e.PagoIngresoUtilidad)
                .HasDefaultValue((byte)0)
                .HasComment("Si el pago es según los ingresos brutos o utilidad");
            entity.Property(e => e.PorcientoPagar)
                .HasDefaultValue(0m)
                .HasComment("Porciento a pagar de salario a los trabajadores según el ingreso o la utilidad")
                .HasColumnType("decimal(10, 2)");
            entity.Property(e => e.TamanoPapel).HasMaxLength(25);
            entity.Property(e => e.Version)
                .IsRowVersion()
                .IsConcurrencyToken();

            entity.HasOne(d => d.TipoArea).WithMany(p => p.Area)
                .HasForeignKey(d => d.TipoAreaId)
                .HasConstraintName("FK_Area_TipoArea");
        });

        modelBuilder.Entity<Bitacora>(entity =>
        {
            entity.Property(e => e.BitacoraId).HasColumnName("BitacoraID");
            entity.Property(e => e.Accion).HasMaxLength(15);
            entity.Property(e => e.FechaCreado)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Version)
                .IsRowVersion()
                .IsConcurrencyToken();
        });

        modelBuilder.Entity<Caja>(entity =>
        {
            entity.Property(e => e.AbrirCajonAutomatico).HasComment("Si se dispara la secuencia de Apertura del Cajon de Forma automática cuando se cobra o se hace Declaración de Efectivo");
            entity.Property(e => e.AreaId).HasComment("Área principal de la caja");
            entity.Property(e => e.Descripcion).HasMaxLength(20);
            entity.Property(e => e.EstadoRegistro)
                .HasDefaultValue((byte)1)
                .HasComment("Activo = 1, Borrado = 2, Inactivo = 3, Modificado = 4, Pendiente = 5, NoVisible=6");
            entity.Property(e => e.FechaCreado)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.FechaModificado)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.ImporteCobrarMultimonedaEnVale)
                .HasDefaultValue(true)
                .HasComment("Cuando se imprime en vale al Cliente, si se muestra o no el importe a cobrar convertido en otras monedas");
            entity.Property(e => e.ImpresoraVale).HasMaxLength(50);
            entity.Property(e => e.ImprimeVale)
                .HasDefaultValue(true)
                .HasComment("Si imprime el vale por defecto o no");
            entity.Property(e => e.ImprimirAntesDeCobrar).HasComment("Se activa si desea obligar que el cajero imprima las Solicitudes al área antes de cobrar");
            entity.Property(e => e.InventarioDeAreasComunes).HasDefaultValue(true);
            entity.Property(e => e.NombreVale)
                .HasMaxLength(15)
                .HasDefaultValue("Vale");
            entity.Property(e => e.PermiteLlevar)
                .HasDefaultValue(true)
                .HasComment("Se habilita la posibilidad de definir las cantidades del producto para llevar (para empaquetarlo) ");
            entity.Property(e => e.PorcientoPropina)
                .HasDefaultValue(10m)
                .HasColumnType("decimal(5, 2)");
            entity.Property(e => e.SobreGiraInventario).HasDefaultValue(true);
            entity.Property(e => e.ValeDetallado).HasComment("Se detallan todos los productos en el orden que se entran. Si falso se resumen las cantidades de los productos");
            entity.Property(e => e.Version)
                .IsRowVersion()
                .IsConcurrencyToken();

            entity.HasOne(d => d.Area).WithMany(p => p.Caja)
                .HasForeignKey(d => d.AreaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Caja_Area");
        });

        modelBuilder.Entity<CartaMenu>(entity =>
        {
            entity.Property(e => e.Costo).HasColumnType("decimal(13, 5)");
            entity.Property(e => e.EstadoRegistro)
                .HasDefaultValue((byte)1)
                .HasComment("Activo = 1, Borrado = 2, Inactivo = 3, Modificado = 4, Pendiente = 5, NoVisible=6");
            entity.Property(e => e.FechaCreado)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.FechaModificado)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Mostrar).HasDefaultValue(true);
            entity.Property(e => e.Version)
                .IsRowVersion()
                .IsConcurrencyToken();

            entity.HasOne(d => d.Area).WithMany(p => p.CartaMenuArea)
                .HasForeignKey(d => d.AreaId)
                .HasConstraintName("FK_CartaMenu_Area");

            entity.HasOne(d => d.AreaSolicitud).WithMany(p => p.CartaMenuAreaSolicitud)
                .HasForeignKey(d => d.AreaSolicitudId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_CartaMenu_AreaSolicitud");

            entity.HasOne(d => d.Caja).WithMany(p => p.CartaMenu)
                .HasForeignKey(d => d.CajaId)
                .HasConstraintName("FK_CartaMenu_Caja");

            entity.HasOne(d => d.Producto).WithMany(p => p.CartaMenu)
                .HasForeignKey(d => d.ProductoId)
                .HasConstraintName("FK_CartaMenu_Producto");
        });

        modelBuilder.Entity<CartaMenuConfiguracion>(entity =>
        {
            entity.HasKey(e => e.CartaMenuConfId);

            entity.Property(e => e.EstadoRegistro)
                .HasDefaultValue((byte)1)
                .HasComment("Activo = 1, Borrado = 2, Inactivo = 3, Modificado = 4, Pendiente = 5, NoVisible=6");
            entity.Property(e => e.FechaCreado)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.FechaModificado)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Horario)
                .HasMaxLength(100)
                .HasDefaultValueSql("((0))");
            entity.Property(e => e.Siguenos).HasMaxLength(100);
            entity.Property(e => e.SubTitulo).HasMaxLength(40);
            entity.Property(e => e.Telefono)
                .HasMaxLength(50)
                .HasDefaultValueSql("((0))");
            entity.Property(e => e.Titulo).HasMaxLength(20);
            entity.Property(e => e.Version)
                .IsRowVersion()
                .IsConcurrencyToken();

            entity.HasOne(d => d.Caja).WithMany(p => p.CartaMenuConfiguracion)
                .HasForeignKey(d => d.CajaId)
                .HasConstraintName("FK_CartaMenuConfiguracion_Caja");
        });

        modelBuilder.Entity<Categoria>(entity =>
        {
            entity.Property(e => e.EstadoRegistro)
                .HasDefaultValue((byte)1)
                .HasComment("Activo = 1, Borrado = 2, Inactivo = 3, Modificado = 4, Pendiente = 5, NoVisible=6");
            entity.Property(e => e.FechaCreado)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.FechaModificado)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Nombre).HasMaxLength(25);
            entity.Property(e => e.OrdenMenu).HasDefaultValue(1);
            entity.Property(e => e.Version)
                .IsRowVersion()
                .IsConcurrencyToken();
        });

        modelBuilder.Entity<ClienteSuministrador>(entity =>
        {
            entity.Property(e => e.CantidadAcumulada)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Codigo)
                .HasMaxLength(11)
                .HasDefaultValueSql("((0))");
            entity.Property(e => e.Direccion).HasMaxLength(500);
            entity.Property(e => e.EstadoRegistro)
                .HasDefaultValue((byte)1)
                .HasComment("Activo = 1, Borrado = 2, Inactivo = 3, Modificado = 4, Pendiente = 5, NoVisible=6");
            entity.Property(e => e.FechaCreado)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.FechaModificado)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Identificacion).HasMaxLength(20);
            entity.Property(e => e.Nombre).HasMaxLength(100);
            entity.Property(e => e.Telefono).HasMaxLength(15);
            entity.Property(e => e.Tipo)
                .HasDefaultValue((byte)3)
                .HasComment("1-Cliente, 2-Suministrador, 3-Ambos");
            entity.Property(e => e.Version)
                .IsRowVersion()
                .IsConcurrencyToken();
        });

        modelBuilder.Entity<Configuracion>(entity =>
        {
            entity.HasKey(e => e.ConfiguracionId).HasName("PK_ConfiguracionID");

            entity.Property(e => e.BloquearFondoCambioSiMovimiento).HasDefaultValue(true);
            entity.Property(e => e.CaminoSalva)
                .HasMaxLength(300)
                .HasDefaultValue("C:\\DeLujo\\Salvas");
            entity.Property(e => e.CaracteresPorRenglon).HasDefaultValue((byte)40);
            entity.Property(e => e.ConsecutivoMovimientoPendiente).HasDefaultValue(1);
            entity.Property(e => e.Direccion).HasMaxLength(200);
            entity.Property(e => e.EstadoRegistro)
                .HasDefaultValue((byte)1)
                .HasComment("Activo = 1, Borrado = 2, Inactivo = 3, Modificado = 4, Pendiente = 5, NoVisible=6");
            entity.Property(e => e.FacturaCuentaBancariaNombre).HasMaxLength(100);
            entity.Property(e => e.FacturaCuentaBancariaNumero).HasMaxLength(50);
            entity.Property(e => e.FacturaDireccion).HasMaxLength(300);
            entity.Property(e => e.FacturaEncabezado).HasMaxLength(300);
            entity.Property(e => e.FacturaModeloBasico).HasDefaultValue(true);
            entity.Property(e => e.FacturaNit)
                .HasMaxLength(50)
                .HasColumnName("FacturaNIT");
            entity.Property(e => e.FacturaOtros).HasMaxLength(150);
            entity.Property(e => e.FacturaTelefono).HasMaxLength(50);
            entity.Property(e => e.FechaCreado)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.FechaModificado)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.GenerarCodigoProducto).HasDefaultValue(true);
            entity.Property(e => e.ImprimirNoValeEnTicket)
                .HasDefaultValue(true)
                .HasComment("Imprime o no el No del Vale en el Ticket del Cliente o de Solicitud");
            entity.Property(e => e.Lema)
                .HasMaxLength(200)
                .HasDefaultValue("Eslogan del Centro");
            entity.Property(e => e.ModificarFechaMovimiento).HasComment("Si se permite modificar la fecha del movimiento cuando se está realizando o se fija a la fecha de inicio del turno (por defecto)");
            entity.Property(e => e.MonedaBaseId).HasComment("Moneda Base de los Inventarios, precios, etc");
            entity.Property(e => e.MovimientoVentaId).HasDefaultValue(-1);
            entity.Property(e => e.NivelSuperior).HasDefaultValue(true);
            entity.Property(e => e.NombreCentro)
                .HasMaxLength(100)
                .HasDefaultValue("Nombre del Centro");
            entity.Property(e => e.NombreRecargo)
                .HasMaxLength(50)
                .HasDefaultValue("Propina");
            entity.Property(e => e.PieVale).HasMaxLength(40);
            entity.Property(e => e.RedondearEfectivo)
                .HasDefaultValue((byte)2)
                .HasComment("0-Por Defecto, 1-Superior, 2-Superior Múltiplo Cercano a 0.05, 3-Inferior, 4-Inferior Múltiplo Cercano a 0.05");
            entity.Property(e => e.RedondearOtraMoneda)
                .HasDefaultValue((byte)2)
                .HasComment("0-Por Defecto, 1-Superior, 2-Superior Múltiplo Cercano a 0.05, 3-Inferior, 4-Inferior Múltiplo Cercano a 0.05");
            entity.Property(e => e.RedondearPropina)
                .HasDefaultValue((byte)1)
                .HasComment("0-Por Defecto, 1-Superior, 2-Superior Múltiplo Cercano a 0.05, 3-Inferior, 4-Inferior Múltiplo Cercano a 0.05");
            entity.Property(e => e.RedondearVuelto)
                .HasDefaultValue((byte)4)
                .HasComment("0-Por Defecto, 1-Superior, 2-Superior Múltiplo Cercano a 0.05, 3-Inferior, 4-Inferior Múltiplo Cercano a 0.05");
            entity.Property(e => e.SobreGiraInventario).HasDefaultValue(true);
            entity.Property(e => e.Telefono).HasMaxLength(200);
            entity.Property(e => e.TiempoReposicionInventario).HasDefaultValue((byte)1);
            entity.Property(e => e.UsarImpresoraEnServer).HasComment("Si es Sí, las impresiones se basan en las impresoras conectadas al Servidor donde corre el Sistema. Si es Web al server de IIS.  Se recomienda entonces poner los nombres de las impresoras con caminos de red. Ej. \\\\NombrePC\\NombreImpresoraCompratida o usando el IP de la PC.");
            entity.Property(e => e.Version)
                .IsRowVersion()
                .IsConcurrencyToken();

            entity.HasOne(d => d.Area).WithMany(p => p.Configuracion)
                .HasForeignKey(d => d.AreaId)
                .HasConstraintName("FK_Configuracion_Area");

            entity.HasOne(d => d.MonedaBase).WithMany(p => p.Configuracion)
                .HasForeignKey(d => d.MonedaBaseId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Configuracion_TipoMoneda");

            entity.HasOne(d => d.MovimientoVenta).WithMany(p => p.ConfiguracionMovimientoVenta)
                .HasForeignKey(d => d.MovimientoVentaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Configuracion_TipoMovimiento");

            entity.HasOne(d => d.TipoMovimientoProvision).WithMany(p => p.ConfiguracionTipoMovimientoProvision)
                .HasForeignKey(d => d.TipoMovimientoProvisionId)
                .HasConstraintName("FK_Configuracion_TipoMovimiento1");
        });

        modelBuilder.Entity<DeclaracionEfectivo>(entity =>
        {
            entity.Property(e => e.EstadoRegistro)
                .HasDefaultValue((byte)1)
                .HasComment("Activo = 1, Borrado = 2, Inactivo = 3, Modificado = 4, Pendiente = 5, NoVisible=6");
            entity.Property(e => e.FechaCreado)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.FechaModificado)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Version)
                .IsRowVersion()
                .IsConcurrencyToken();

            entity.HasOne(d => d.Caja).WithMany(p => p.DeclaracionEfectivo)
                .HasForeignKey(d => d.CajaId)
                .HasConstraintName("FK_DeclaracionEfectivo_Caja");

            entity.HasOne(d => d.MonedaBilleteMenudo).WithMany(p => p.DeclaracionEfectivo)
                .HasForeignKey(d => d.MonedaBilleteMenudoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_DeclaracionEfectivo_MonedaBilleteMenudo");

            entity.HasOne(d => d.Turno).WithMany(p => p.DeclaracionEfectivo)
                .HasForeignKey(d => d.TurnoId)
                .HasConstraintName("FK_DeclaracionEfectivo_Turno");
        });

        modelBuilder.Entity<Excepcion>(entity =>
        {
            entity.Property(e => e.FechaCreado)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Version)
                .IsRowVersion()
                .IsConcurrencyToken();
        });

        modelBuilder.Entity<ExtraccionEfectivo>(entity =>
        {
            entity.Property(e => e.EstadoRegistro)
                .HasDefaultValue((byte)1)
                .HasComment("Activo = 1, Borrado = 2, Inactivo = 3, Modificado = 4, Pendiente = 5, NoVisible=6");
            entity.Property(e => e.FechaCreado)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.FechaModificado)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Nota).HasMaxLength(250);
            entity.Property(e => e.Valor).HasColumnType("decimal(8, 2)");
            entity.Property(e => e.Version)
                .IsRowVersion()
                .IsConcurrencyToken();

            entity.HasOne(d => d.Caja).WithMany(p => p.ExtraccionEfectivo)
                .HasForeignKey(d => d.CajaId)
                .HasConstraintName("FK_ExtraccionEfectivo_Caja");

            entity.HasOne(d => d.TipoMoneda).WithMany(p => p.ExtraccionEfectivo)
                .HasForeignKey(d => d.TipoMonedaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ExtraccionEfectivo_TipoMoneda");

            entity.HasOne(d => d.Turno).WithMany(p => p.ExtraccionEfectivo)
                .HasForeignKey(d => d.TurnoId)
                .HasConstraintName("FK_ExtraccionEfectivo_Turno");
        });

        modelBuilder.Entity<FondoCambio>(entity =>
        {
            entity.Property(e => e.EstadoRegistro)
                .HasDefaultValue((byte)1)
                .HasComment("Activo = 1, Borrado = 2, Inactivo = 3, Modificado = 4, Pendiente = 5, NoVisible=6");
            entity.Property(e => e.FechaCreado)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.FechaModificado)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Valor).HasColumnType("decimal(8, 2)");
            entity.Property(e => e.Version)
                .IsRowVersion()
                .IsConcurrencyToken();

            entity.HasOne(d => d.Caja).WithMany(p => p.FondoCambio)
                .HasForeignKey(d => d.CajaId)
                .HasConstraintName("FK_FondoCambio_Caja");

            entity.HasOne(d => d.TipoMoneda).WithMany(p => p.FondoCambioNavigation)
                .HasForeignKey(d => d.TipoMonedaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_FondoCambio_TipoMoneda");

            entity.HasOne(d => d.Turno).WithMany(p => p.FondoCambio)
                .HasForeignKey(d => d.TurnoId)
                .HasConstraintName("FK_FondoCambio_Turno");
        });

        modelBuilder.Entity<Inventario>(entity =>
        {
            entity.HasIndex(e => new { e.AreaId, e.ProductoId }, "IX_Inventario").IsUnique();

            entity.Property(e => e.Cantidad).HasColumnType("decimal(15, 5)");
            entity.Property(e => e.CantidadInicial).HasColumnType("decimal(15, 5)");
            entity.Property(e => e.CantidadRebajada).HasColumnType("decimal(15, 5)");
            entity.Property(e => e.EstadoRegistro)
                .HasDefaultValue((byte)1)
                .HasComment("Activo = 1, Borrado = 2, Inactivo = 3, Modificado = 4, Pendiente = 5, NoVisible=6");
            entity.Property(e => e.FechaCreado)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.FechaModificado)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Version)
                .IsRowVersion()
                .IsConcurrencyToken();

            entity.HasOne(d => d.Area).WithMany(p => p.Inventario)
                .HasForeignKey(d => d.AreaId)
                .HasConstraintName("FK_Inventario_Area");

            entity.HasOne(d => d.Producto).WithMany(p => p.Inventario)
                .HasForeignKey(d => d.ProductoId)
                .HasConstraintName("FK_Inventario_Producto");
        });

        modelBuilder.Entity<Ipv>(entity =>
        {
            entity.ToTable("IPV");

            entity.Property(e => e.Area).HasMaxLength(20);
            entity.Property(e => e.Cantidad).HasColumnType("decimal(15, 5)");
            entity.Property(e => e.Categoria).HasMaxLength(50);
            entity.Property(e => e.Codigo).HasMaxLength(25);
            entity.Property(e => e.EstadoRegistro)
                .HasDefaultValue((byte)5)
                .HasComment("Activo = 1, Borrado = 2, Inactivo = 3, Modificado = 4, Pendiente = 5, NoVisible=6");
            entity.Property(e => e.FechaCreado)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.FechaModificado)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Movimiento).HasMaxLength(20);
            entity.Property(e => e.Nombre).HasMaxLength(50);
            entity.Property(e => e.PrecioCosto).HasColumnType("decimal(13, 5)");
            entity.Property(e => e.Um)
                .HasMaxLength(5)
                .HasColumnName("UM");
            entity.Property(e => e.Version)
                .IsRowVersion()
                .IsConcurrencyToken();

            entity.HasOne(d => d.Turno).WithMany(p => p.Ipv)
                .HasForeignKey(d => d.TurnoId)
                .HasConstraintName("FK_IPV_Turno");
        });

        modelBuilder.Entity<Licencia>(entity =>
        {
            entity.HasKey(e => e.LicenciaId)
                .HasName("PK_TLicencia")
                .HasFillFactor(90);

            entity.Property(e => e.LicenciaId)
                .ValueGeneratedNever()
                .HasColumnName("LicenciaID");
            entity.Property(e => e.Version)
                .IsRowVersion()
                .IsConcurrencyToken();
        });

        modelBuilder.Entity<MenuItem>(entity =>
        {
            entity.Property(e => e.AperturaCierre).HasComment("0-Nada, 1-Necesita Apertura, 2-Necesita Cierre");
            entity.Property(e => e.Descripcion).HasMaxLength(100);
            entity.Property(e => e.EstadoRegistro).HasComment("Activo = 1, Borrado = 2, Inactivo = 3, Modificado = 4, Pendiente = 5, NoVisible=6");
            entity.Property(e => e.FechaCreado).HasColumnType("datetime");
            entity.Property(e => e.FechaModificado).HasColumnType("datetime");
            entity.Property(e => e.NombreMenu).HasMaxLength(30);
            entity.Property(e => e.Pantalla).HasMaxLength(30);
            entity.Property(e => e.Parametro)
                .HasMaxLength(250)
                .HasComment("Si el Contructor de la pantalla tiene un parámetro de entrada se pueden especificar aqui");
            entity.Property(e => e.Version)
                .IsRowVersion()
                .IsConcurrencyToken();

            entity.HasOne(d => d.Padre).WithMany(p => p.InversePadre)
                .HasForeignKey(d => d.PadreId)
                .HasConstraintName("FK_MenuItem_MenuItem");
        });

        modelBuilder.Entity<MonedaBilleteMenudo>(entity =>
        {
            entity.Property(e => e.EstadoRegistro)
                .HasDefaultValue((byte)1)
                .HasComment("Activo = 1, Borrado = 2, Inactivo = 3, Modificado = 4, Pendiente = 5, NoVisible=6");
            entity.Property(e => e.FechaCreado)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.FechaModificado)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Version)
                .IsRowVersion()
                .IsConcurrencyToken();

            entity.HasOne(d => d.TipoBilleteMenudo).WithMany(p => p.MonedaBilleteMenudo)
                .HasForeignKey(d => d.TipoBilleteMenudoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MonedaBilleteMenudo_TipoBilleteMenudo");

            entity.HasOne(d => d.TipoMoneda).WithMany(p => p.MonedaBilleteMenudo)
                .HasForeignKey(d => d.TipoMonedaId)
                .HasConstraintName("FK_MonedaBilleteMenudo_TipoMoneda");
        });

        modelBuilder.Entity<Movimiento>(entity =>
        {
            entity.HasKey(e => e.MovimientoId).HasName("PK_MovimientoID");

            entity.Property(e => e.Cantidad)
                .HasComment("Cantidad Total que se va a procesar del ProductoProcesoId (Produccion en Proceso)")
                .HasColumnType("decimal(15, 5)");
            entity.Property(e => e.Descuento).HasColumnType("decimal(13, 5)");
            entity.Property(e => e.Documento).HasMaxLength(50);
            entity.Property(e => e.EstadoRegistro)
                .HasDefaultValue((byte)5)
                .HasComment("Activo = 1, Borrado = 2, Inactivo = 3, Modificado = 4, Pendiente = 5, NoVisible=6");
            entity.Property(e => e.FechaCreado)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.FechaModificado)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.FechaMovimiento)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.NoFactura).HasMaxLength(50);
            entity.Property(e => e.NoMovimiento).HasMaxLength(50);
            entity.Property(e => e.NoVale)
                .HasMaxLength(15)
                .HasComment("Nro Consecutivo del Vale por Caja");
            entity.Property(e => e.ProductoProcesoId).HasComment("Producto que se Descompone en Otros, esto es para la Produccion en Proceso");
            entity.Property(e => e.Propina).HasColumnType("decimal(13, 5)");
            entity.Property(e => e.Version)
                .IsRowVersion()
                .IsConcurrencyToken();

            entity.HasOne(d => d.Caja).WithMany(p => p.Movimiento)
                .HasForeignKey(d => d.CajaId)
                .HasConstraintName("FK_Movimiento_Caja");

            entity.HasOne(d => d.Envia).WithMany(p => p.MovimientoEnvia)
                .HasForeignKey(d => d.EnviaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Movimiento_Area");

            entity.HasOne(d => d.EnviaNavigation).WithMany(p => p.MovimientoEnviaNavigation)
                .HasForeignKey(d => d.EnviaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Movimiento_ClienteSuministrador1");

            entity.HasOne(d => d.ProductoProceso).WithMany(p => p.Movimiento)
                .HasForeignKey(d => d.ProductoProcesoId)
                .HasConstraintName("FK_Movimiento_ProductoProceso");

            entity.HasOne(d => d.Recibe).WithMany(p => p.MovimientoRecibe)
                .HasForeignKey(d => d.RecibeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Movimiento_Area1");

            entity.HasOne(d => d.RecibeNavigation).WithMany(p => p.MovimientoRecibeNavigation)
                .HasForeignKey(d => d.RecibeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Movimiento_ClienteSuministrador2");

            entity.HasOne(d => d.TipoMovimiento).WithMany(p => p.Movimiento)
                .HasForeignKey(d => d.TipoMovimientoId)
                .HasConstraintName("FK_Movimiento_TipoMovimiento");

            entity.HasOne(d => d.Turno).WithMany(p => p.Movimiento)
                .HasForeignKey(d => d.TurnoId)
                .HasConstraintName("FK_Movimiento_Turno");
        });

        modelBuilder.Entity<MovimientoDetalle>(entity =>
        {
            entity.HasKey(e => e.MovimientoDetalleId).HasName("PK_MovimientoDetalleID");

            entity.Property(e => e.CantidadEmpaque)
                .HasComment("Cantidad de unidades que se empacan para llevar")
                .HasColumnType("decimal(15, 5)");
            entity.Property(e => e.CantidadInventario)
                .HasComment("Canridad que existe en el inventario al agregar dicho renglón")
                .HasColumnType("decimal(15, 5)");
            entity.Property(e => e.CantidadInventarioDestino)
                .HasComment("Canridad que existe en el inventario al agregar dicho renglón")
                .HasColumnType("decimal(15, 5)");
            entity.Property(e => e.CantidadProducto).HasColumnType("decimal(15, 5)");
            entity.Property(e => e.CantidadProductoDestino).HasColumnType("decimal(15, 5)");
            entity.Property(e => e.EstadoRegistro)
                .HasDefaultValue((byte)5)
                .HasComment("Activo = 1, Borrado = 2, Inactivo = 3, Modificado = 4, Pendiente = 5, NoVisible=6");
            entity.Property(e => e.FechaCreado)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.FechaModificado)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Precio).HasColumnType("decimal(13, 5)");
            entity.Property(e => e.PrecioCosto).HasColumnType("decimal(13, 5)");
            entity.Property(e => e.PrecioCostoAnterior).HasColumnType("decimal(13, 5)");
            entity.Property(e => e.Version)
                .IsRowVersion()
                .IsConcurrencyToken();

            entity.HasOne(d => d.Area).WithMany(p => p.MovimientoDetalleArea)
                .HasForeignKey(d => d.AreaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MovimientoDetalle_Area");

            entity.HasOne(d => d.AreaSolicitud).WithMany(p => p.MovimientoDetalleAreaSolicitud)
                .HasForeignKey(d => d.AreaSolicitudId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MovimientoDetalle_AreaSolicitud");

            entity.HasOne(d => d.Movimiento).WithMany(p => p.MovimientoDetalle)
                .HasForeignKey(d => d.MovimientoId)
                .HasConstraintName("FK_MovimientoDetalle_Movimiento");

            entity.HasOne(d => d.ProductoDestino).WithMany(p => p.MovimientoDetalleProductoDestino)
                .HasForeignKey(d => d.ProductoDestinoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MovimientoDetalle_ProductoDestino");

            entity.HasOne(d => d.Producto).WithMany(p => p.MovimientoDetalleProducto)
                .HasForeignKey(d => d.ProductoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MovimientoDetalle_Producto");
        });

        modelBuilder.Entity<MovimientoDetalleFijo>(entity =>
        {
            entity.HasKey(e => e.MovimientoDetalleFijoId).HasName("PK_MovimientoDetalleFijoID");

            entity.Property(e => e.CantidadEmpaque)
                .HasComment("Cantidad de unidades que se empacan para llevar")
                .HasColumnType("decimal(15, 5)");
            entity.Property(e => e.CantidadInventario)
                .HasComment("Canridad que existe en el inventario al agregar dicho renglón")
                .HasColumnType("decimal(15, 5)");
            entity.Property(e => e.CantidadProducto).HasColumnType("decimal(15, 5)");
            entity.Property(e => e.EstadoRegistro)
                .HasDefaultValue((byte)5)
                .HasComment("Activo = 1, Borrado = 2, Inactivo = 3, Modificado = 4, Pendiente = 5, NoVisible=6");
            entity.Property(e => e.FechaCreado)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.FechaModificado)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Precio).HasColumnType("decimal(13, 5)");
            entity.Property(e => e.PrecioCosto).HasColumnType("decimal(13, 5)");
            entity.Property(e => e.PrecioCostoAnterior).HasColumnType("decimal(13, 5)");
            entity.Property(e => e.Version)
                .IsRowVersion()
                .IsConcurrencyToken();

            entity.HasOne(d => d.Area).WithMany(p => p.MovimientoDetalleFijoArea)
                .HasForeignKey(d => d.AreaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MovimientoDetalleFijo_Area");

            entity.HasOne(d => d.AreaSolicitud).WithMany(p => p.MovimientoDetalleFijoAreaSolicitud)
                .HasForeignKey(d => d.AreaSolicitudId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MovimientoDetalleFijo_AreaSolicitud");

            entity.HasOne(d => d.MovimientoFijo).WithMany(p => p.MovimientoDetalleFijo)
                .HasForeignKey(d => d.MovimientoFijoId)
                .HasConstraintName("FK_MovimientoDetalleFijo_MovimientoFijo");

            entity.HasOne(d => d.ProductoDestino).WithMany(p => p.MovimientoDetalleFijoProductoDestino)
                .HasForeignKey(d => d.ProductoDestinoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MovimientoDetalleFijo_ProductoDestino");

            entity.HasOne(d => d.Producto).WithMany(p => p.MovimientoDetalleFijoProducto)
                .HasForeignKey(d => d.ProductoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MovimientoDetalleFijo_Producto");
        });

        modelBuilder.Entity<MovimientoDetalleReal>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_MovimientoDetalleRealID");

            entity.Property(e => e.Area).HasMaxLength(20);
            entity.Property(e => e.Caja).HasMaxLength(50);
            entity.Property(e => e.Cantidad).HasColumnType("decimal(15, 5)");
            entity.Property(e => e.Categoria).HasMaxLength(25);
            entity.Property(e => e.Costo).HasColumnType("decimal(13, 5)");
            entity.Property(e => e.Documento).HasMaxLength(50);
            entity.Property(e => e.Envia).HasMaxLength(100);
            entity.Property(e => e.EstadoRegistro)
                .HasDefaultValue((byte)1)
                .HasComment("Activo = 1, Borrado = 2, Inactivo = 3, Modificado = 4, Pendiente = 5, NoVisible=6");
            entity.Property(e => e.FechaCreado)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.FechaModificado)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.FechaMovimiento).HasColumnType("datetime");
            entity.Property(e => e.NoMovimiento).HasMaxLength(50);
            entity.Property(e => e.NoVale).HasMaxLength(15);
            entity.Property(e => e.Nombre).HasMaxLength(50);
            entity.Property(e => e.Operacion).HasMaxLength(25);
            entity.Property(e => e.Precio).HasColumnType("decimal(13, 5)");
            entity.Property(e => e.Producto).HasMaxLength(25);
            entity.Property(e => e.Recibe).HasMaxLength(100);
            entity.Property(e => e.TipoMovimiento).HasMaxLength(50);
            entity.Property(e => e.Turno).HasMaxLength(100);
            entity.Property(e => e.Um)
                .HasMaxLength(5)
                .HasColumnName("UM");
            entity.Property(e => e.Usuario).HasMaxLength(20);
            entity.Property(e => e.Version)
                .IsRowVersion()
                .IsConcurrencyToken();

            entity.HasOne(d => d.Padre).WithMany(p => p.InversePadre)
                .HasForeignKey(d => d.PadreId)
                .HasConstraintName("FK_MovimientoDetalleReal_MovimientoDetalleReal");

            entity.HasOne(d => d.TurnoNavigation).WithMany(p => p.MovimientoDetalleReal)
                .HasForeignKey(d => d.TurnoId)
                .HasConstraintName("FK_MovimientoDetalleReal_Turno");
        });

        modelBuilder.Entity<MovimientoFijo>(entity =>
        {
            entity.HasKey(e => e.MovimientoFijoId).HasName("PK_MovimientoFijoID");

            entity.Property(e => e.Cantidad)
                .HasDefaultValue(0m)
                .HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Descuento).HasColumnType("decimal(13, 5)");
            entity.Property(e => e.Documento).HasMaxLength(50);
            entity.Property(e => e.EstadoRegistro)
                .HasDefaultValue((byte)5)
                .HasComment("Activo = 1, Borrado = 2, Inactivo = 3, Modificado = 4, Pendiente = 5, NoVisible=6");
            entity.Property(e => e.FechaCreado)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.FechaModificado)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.FechaMovimiento)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.NoMovimiento).HasMaxLength(50);
            entity.Property(e => e.NoVale)
                .HasMaxLength(15)
                .HasComment("Nro Consecutivo del Vale por Caja");
            entity.Property(e => e.Propina).HasColumnType("decimal(13, 5)");
            entity.Property(e => e.Version)
                .IsRowVersion()
                .IsConcurrencyToken();

            entity.HasOne(d => d.Caja).WithMany(p => p.MovimientoFijo)
                .HasForeignKey(d => d.CajaId)
                .HasConstraintName("FK_MovimientoFijo_Caja");

            entity.HasOne(d => d.ModificadoPorUsuario).WithMany(p => p.MovimientoFijo)
                .HasForeignKey(d => d.ModificadoPorUsuarioId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MovimientoFijo_Usuario");

            entity.HasOne(d => d.Recibe).WithMany(p => p.MovimientoFijo)
                .HasForeignKey(d => d.RecibeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_MovimientoFijo_AreRecibe");

            entity.HasOne(d => d.TipoMovimiento).WithMany(p => p.MovimientoFijo)
                .HasForeignKey(d => d.TipoMovimientoId)
                .HasConstraintName("FK_MovimientoFijo_TipoMovimiento");

            entity.HasOne(d => d.Turno).WithMany(p => p.MovimientoFijo)
                .HasForeignKey(d => d.TurnoId)
                .HasConstraintName("FK_MovimientoFijo_Turno");
        });

        modelBuilder.Entity<PedidoDeMateriasPrimas>(entity =>
        {
            entity.HasNoKey();

            entity.Property(e => e.Cantidad).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.EstadoRegistro)
                .HasDefaultValue((byte)5)
                .HasComment("Activo = 1, Borrado = 2, Inactivo = 3, Modificado = 4, Pendiente = 5, NoVisible=6");
            entity.Property(e => e.FechaCreado)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.FechaModificado)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.PedidoId).ValueGeneratedOnAdd();
            entity.Property(e => e.Porciento).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.PrecioCosto).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.PrecioVenta).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Version)
                .IsRowVersion()
                .IsConcurrencyToken();

            entity.HasOne(d => d.Caja).WithMany()
                .HasForeignKey(d => d.CajaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PedidoDeMateriasPrimas_Caja");

            entity.HasOne(d => d.Producto).WithMany()
                .HasForeignKey(d => d.ProductoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PedidoDeMateriasPrimas_Producto");
        });

        modelBuilder.Entity<Permiso>(entity =>
        {
            entity.ToTable(tb => tb.HasComment("Establece los permisos a las opciones del menú de cada Rol"));

            entity.Property(e => e.EstadoRegistro)
                .HasDefaultValue((byte)1)
                .HasComment("Activo = 1, Borrado = 2, Inactivo = 3, Modificado = 4, Pendiente = 5, NoVisible=6");
            entity.Property(e => e.FechaCreado)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.FechaModificado)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.TipoPermiso)
                .HasDefaultValue((byte)1)
                .HasComment("1-Lectura, 2-Edición");
            entity.Property(e => e.Version)
                .IsRowVersion()
                .IsConcurrencyToken();

            entity.HasOne(d => d.MenuItem).WithMany(p => p.Permiso)
                .HasForeignKey(d => d.MenuItemId)
                .HasConstraintName("FK_Permiso_MenuItem");

            entity.HasOne(d => d.Rol).WithMany(p => p.Permiso)
                .HasForeignKey(d => d.RolId)
                .HasConstraintName("FK_Permiso_Rol");
        });

        modelBuilder.Entity<Producto>(entity =>
        {
            entity.Property(e => e.Abreviatura).HasMaxLength(25);
            entity.Property(e => e.Codigo).HasMaxLength(25);
            entity.Property(e => e.Descripcion).HasMaxLength(255);
            entity.Property(e => e.EstadoRegistro)
                .HasDefaultValue((byte)1)
                .HasComment("Activo = 1, Borrado = 2, Inactivo = 3, Modificado = 4, Pendiente = 5, NoVisible=6");
            entity.Property(e => e.FechaCreado)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.FechaModificado)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.MuestraTeclaCaliente).HasDefaultValue(true);
            entity.Property(e => e.Nombre).HasMaxLength(50);
            entity.Property(e => e.ParaLaVenta).HasDefaultValue(true);
            entity.Property(e => e.PrecioCosto).HasColumnType("decimal(13, 5)");
            entity.Property(e => e.PrecioVenta).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.Topado).HasComment("Si el precio está topado y no se puede modificar");
            entity.Property(e => e.Version)
                .IsRowVersion()
                .IsConcurrencyToken();

            entity.HasOne(d => d.Categoria).WithMany(p => p.Producto)
                .HasForeignKey(d => d.CategoriaId)
                .HasConstraintName("FK_Producto_Categoria");

            entity.HasOne(d => d.UnidadMedida).WithMany(p => p.Producto)
                .HasForeignKey(d => d.UnidadMedidaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Producto_UnidadMedida");
        });

        modelBuilder.Entity<ProductoArea>(entity =>
        {
            entity.HasIndex(e => new { e.ProductoId, e.AreaId }, "IX_ProductoArea").IsUnique();

            entity.Property(e => e.EstadoRegistro)
                .HasDefaultValue((byte)1)
                .HasComment("Activo = 1, Borrado = 2, Inactivo = 3, Modificado = 4, Pendiente = 5, NoVisible=6");
            entity.Property(e => e.FechaCreado)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.FechaModificado)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Version)
                .IsRowVersion()
                .IsConcurrencyToken();

            entity.HasOne(d => d.Area).WithMany(p => p.ProductoAreaArea)
                .HasForeignKey(d => d.AreaId)
                .HasConstraintName("FK_ProductoArea_Area");

            entity.HasOne(d => d.AreaSolicitud).WithMany(p => p.ProductoAreaAreaSolicitud)
                .HasForeignKey(d => d.AreaSolicitudId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ProductoArea_AreaSolicitud");

            entity.HasOne(d => d.Producto).WithMany(p => p.ProductoArea)
                .HasForeignKey(d => d.ProductoId)
                .HasConstraintName("FK_ProductoArea_Producto");
        });

        modelBuilder.Entity<ProductoAreaCaja>(entity =>
        {
            entity.ToTable(tb => tb.HasComment("Especifica los Productos Compuestos a qué Caja se limita su venta"));

            entity.HasIndex(e => new { e.ProductoAreaId, e.CajaId }, "IX_ProductoAreaCaja").IsUnique();

            entity.Property(e => e.EstadoRegistro)
                .HasDefaultValue((byte)1)
                .HasComment("Activo = 1, Borrado = 2, Inactivo = 3, Modificado = 4, Pendiente = 5, NoVisible=6");
            entity.Property(e => e.FechaCreado)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.FechaModificado)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Version)
                .IsRowVersion()
                .IsConcurrencyToken();

            entity.HasOne(d => d.Caja).WithMany(p => p.ProductoAreaCaja)
                .HasForeignKey(d => d.CajaId)
                .HasConstraintName("FK_ProductoAreaCaja_Caja");

            entity.HasOne(d => d.ProductoArea).WithMany(p => p.ProductoAreaCaja)
                .HasForeignKey(d => d.ProductoAreaId)
                .HasConstraintName("FK_ProductoAreaCaja_ProductoArea");
        });

        modelBuilder.Entity<ProductoConformador>(entity =>
        {
            entity.HasKey(e => e.ProductoConformadorId).HasName("PK_ProductosConformadores");

            entity.Property(e => e.Cantidad).HasColumnType("decimal(15, 5)");
            entity.Property(e => e.EstadoRegistro)
                .HasDefaultValue((byte)1)
                .HasComment("Activo = 1, Borrado = 2, Inactivo = 3, Modificado = 4, Pendiente = 5, NoVisible=6");
            entity.Property(e => e.FechaCreado)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.FechaModificado)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Version)
                .IsRowVersion()
                .IsConcurrencyToken();

            entity.HasOne(d => d.Componente).WithMany(p => p.ProductoConformadorComponente)
                .HasForeignKey(d => d.ComponenteId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ProductoConformador_Componente");

            entity.HasOne(d => d.Producto).WithMany(p => p.ProductoConformadorProducto)
                .HasForeignKey(d => d.ProductoId)
                .HasConstraintName("FK_ProductoConformador_Producto");

            entity.HasOne(d => d.UnidadMedida).WithMany(p => p.ProductoConformador)
                .HasForeignKey(d => d.UnidadMedidaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ProductoConformador_UnidadMedida");
        });

        modelBuilder.Entity<ProductoProceso>(entity =>
        {
            entity.Property(e => e.Descripcion).HasMaxLength(50);
            entity.Property(e => e.EstadoRegistro)
                .HasDefaultValue((byte)1)
                .HasComment("Activo = 1, Borrado = 2, Inactivo = 3, Modificado = 4, Pendiente = 5, NoVisible=6");
            entity.Property(e => e.FechaCreado)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.FechaModificado)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.PorcientoDescongelacion).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.PorcientoMerma).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.PorcientoOtros).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.Version)
                .IsRowVersion()
                .IsConcurrencyToken();

            entity.HasOne(d => d.Producto).WithMany(p => p.ProductoProcesoProducto)
                .HasForeignKey(d => d.ProductoId)
                .HasConstraintName("FK_ProductoProceso_Producto");

            entity.HasOne(d => d.ProductoMerma).WithMany(p => p.ProductoProcesoProductoMerma)
                .HasForeignKey(d => d.ProductoMermaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ProductoProceso_ProductoMerma");
        });

        modelBuilder.Entity<Provision>(entity =>
        {
            entity.Property(e => e.Ajuste).HasColumnType("decimal(15, 2)");
            entity.Property(e => e.Cantidad).HasColumnType("decimal(15, 5)");
            entity.Property(e => e.EstadoRegistro)
                .HasDefaultValue((byte)1)
                .HasComment("Activo = 1, Borrado = 2, Inactivo = 3, Modificado = 4, Pendiente = 5, NoVisible=6");
            entity.Property(e => e.FechaCreado)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.FechaModificado)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Porciento).HasColumnType("decimal(6, 2)");
            entity.Property(e => e.PrecioCosto).HasColumnType("decimal(13, 5)");
            entity.Property(e => e.PrecioVenta).HasColumnType("decimal(13, 5)");
            entity.Property(e => e.Version)
                .IsRowVersion()
                .IsConcurrencyToken();

            entity.HasOne(d => d.Area).WithMany(p => p.Provision)
                .HasForeignKey(d => d.AreaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Provision_Area");

            entity.HasOne(d => d.Caja).WithMany(p => p.Provision)
                .HasForeignKey(d => d.CajaId)
                .HasConstraintName("FK_Provision_Caja");

            entity.HasOne(d => d.Producto).WithMany(p => p.Provision)
                .HasForeignKey(d => d.ProductoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Provision_Producto");
        });

        modelBuilder.Entity<ResumeSeguridad>(entity =>
        {
            entity.HasKey(e => e.SeguridadId).HasName("PK_ENTSeguridad");

            entity.Property(e => e.SeguridadId).HasColumnName("SeguridadID");
            entity.Property(e => e.Version)
                .IsRowVersion()
                .IsConcurrencyToken();
        });

        modelBuilder.Entity<Rol>(entity =>
        {
            entity.Property(e => e.Descripcion).HasMaxLength(250);
            entity.Property(e => e.EstadoRegistro)
                .HasDefaultValue((byte)1)
                .HasComment("Activo = 1, Borrado = 2, Inactivo = 3, Modificado = 4, Pendiente = 5, NoVisible=6");
            entity.Property(e => e.FechaCreado)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.FechaModificado)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Nombre).HasMaxLength(50);
            entity.Property(e => e.Version)
                .IsRowVersion()
                .IsConcurrencyToken();
        });

        modelBuilder.Entity<SysLayout>(entity =>
        {
            entity.ToTable("sys_Layout");

            entity.Property(e => e.Control).HasMaxLength(50);
            entity.Property(e => e.Name).HasMaxLength(50);
        });

        modelBuilder.Entity<TablaSistema>(entity =>
        {
            entity.HasKey(e => e.TablaId).HasName("PK_ENTTabla");

            entity.HasIndex(e => e.Tabla, "IX_ENTTabla").IsUnique();

            entity.Property(e => e.TablaId).HasColumnName("TablaID");
            entity.Property(e => e.Campo1).HasMaxLength(100);
            entity.Property(e => e.Campo2).HasMaxLength(100);
            entity.Property(e => e.Descripcion).HasMaxLength(100);
            entity.Property(e => e.Tabla).HasMaxLength(50);
            entity.Property(e => e.Version)
                .IsRowVersion()
                .IsConcurrencyToken();
        });

        modelBuilder.Entity<TipoArea>(entity =>
        {
            entity.Property(e => e.Codigo).HasMaxLength(10);
            entity.Property(e => e.Descripcion).HasMaxLength(50);
            entity.Property(e => e.EstadoRegistro)
                .HasDefaultValue((byte)1)
                .HasComment("Activo = 1, Borrado = 2, Inactivo = 3, Modificado = 4, Pendiente = 5, NoVisible=6");
            entity.Property(e => e.FechaCreado)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.FechaModificado)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Version)
                .IsRowVersion()
                .IsConcurrencyToken();
        });

        modelBuilder.Entity<TipoBilleteMenudo>(entity =>
        {
            entity.HasKey(e => e.TipoBilleteMenudoId).HasName("PK_MonedaDenominacion");

            entity.Property(e => e.Abreviatura).HasMaxLength(5);
            entity.Property(e => e.EstadoRegistro)
                .HasDefaultValue((byte)1)
                .HasComment("Activo = 1, Borrado = 2, Inactivo = 3, Modificado = 4, Pendiente = 5, NoVisible=6");
            entity.Property(e => e.FechaCreado)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.FechaModificado)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Nombre).HasMaxLength(30);
            entity.Property(e => e.Tipo)
                .HasDefaultValue((byte)1)
                .HasComment("1-Billete, 2-Menudo");
            entity.Property(e => e.Valor).HasColumnType("money");
            entity.Property(e => e.Version)
                .IsRowVersion()
                .IsConcurrencyToken();
        });

        modelBuilder.Entity<TipoMoneda>(entity =>
        {
            entity.Property(e => e.Abreviatura).HasMaxLength(5);
            entity.Property(e => e.EstadoRegistro)
                .HasDefaultValue((byte)1)
                .HasComment("Activo = 1, Borrado = 2, Inactivo = 3, Modificado = 4, Pendiente = 5, NoVisible=6");
            entity.Property(e => e.FechaCreado)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.FechaModificado)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.FondoCambio)
                .HasComment("Fondo para Cambio predeterminado de dicha moneda")
                .HasColumnType("decimal(8, 2)");
            entity.Property(e => e.Foranea).HasDefaultValue(true);
            entity.Property(e => e.IndiceConversion)
                .HasDefaultValue(1m)
                .HasComment("Índice de Conversión con respecto a la Moneda Base")
                .HasColumnType("decimal(10, 5)");
            entity.Property(e => e.Nombre).HasMaxLength(20);
            entity.Property(e => e.Version)
                .IsRowVersion()
                .IsConcurrencyToken();
        });

        modelBuilder.Entity<TipoMovimiento>(entity =>
        {
            entity.Property(e => e.Abreviatura).HasMaxLength(20);
            entity.Property(e => e.Agrupado).HasComment("Se agrupa con los demás Tipos que tienen esta característica");
            entity.Property(e => e.AlCosto)
                .HasDefaultValue(true)
                .HasComment("Si el movimiento se realiza a Precio de Costo");
            entity.Property(e => e.Color).HasDefaultValue(16777215);
            entity.Property(e => e.EnCaja).HasComment("Sólo se puden Efecturar por la Caja Registradora");
            entity.Property(e => e.EstadoRegistro)
                .HasDefaultValue((byte)1)
                .HasComment("Activo = 1, Borrado = 2, Inactivo = 3, Modificado = 4, Pendiente = 5, NoVisible=6");
            entity.Property(e => e.FechaCreado)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.FechaModificado)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.GrupoEstadoResultado).HasComment("0-Ninguno, 1-Ingresos, Minoraciones, Costos, Gastos");
            entity.Property(e => e.IngresaEfectivo).HasComment("Si necesito cobrar");
            entity.Property(e => e.MovimientoContrarioId).HasComment("Tipo de movimiento Contrario para cuando se hacen exportaciones e importaciones");
            entity.Property(e => e.Nombre).HasMaxLength(50);
            entity.Property(e => e.Nomenclador)
                .HasDefaultValue((byte)1)
                .HasComment("1-Área; 2-Cliente/Proveedor");
            entity.Property(e => e.Pondera).HasComment("Pondera el Precio de Costo del Producto");
            entity.Property(e => e.Prefijo)
                .HasMaxLength(1)
                .HasComment("Prefijo para los consecutivos de los movimientos");
            entity.Property(e => e.TipoOperacion)
                .HasDefaultValue((byte)1)
                .HasComment("1-Entrada, 2-Salida, 3-Traslados");
            entity.Property(e => e.Version)
                .IsRowVersion()
                .IsConcurrencyToken();

            entity.HasOne(d => d.MovimientoContrario).WithMany(p => p.InverseMovimientoContrario)
                .HasForeignKey(d => d.MovimientoContrarioId)
                .HasConstraintName("FK_TipoMovimiento_TipoMovimiento");
        });

        modelBuilder.Entity<Trabajadores>(entity =>
        {
            entity.HasKey(e => e.TrabajadorId);

            entity.Property(e => e.Apellido).HasMaxLength(50);
            entity.Property(e => e.CarnetIdent)
                .HasMaxLength(20)
                .HasColumnName("CarnetIDent");
            entity.Property(e => e.EstadoRegistro)
                .HasDefaultValue((byte)1)
                .HasComment("Activo = 1, Borrado = 2, Inactivo = 3, Modificado = 4, Pendiente = 5, NoVisible=6");
            entity.Property(e => e.FechaCreado)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.FechaModificado)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Nombre).HasMaxLength(50);
            entity.Property(e => e.PagoSegun)
                .HasDefaultValue((byte)1)
                .HasComment("Realizar el pago según los ingresos del área o del negocio");
            entity.Property(e => e.SalarioMin)
                .HasComment("Salario mínino a pagar según los ingresos obtenidos, si los ingresos es menor q el salario min se le paga el min")
                .HasColumnType("decimal(10, 2)");
            entity.Property(e => e.Version)
                .IsRowVersion()
                .IsConcurrencyToken();

            entity.HasOne(d => d.Area).WithMany(p => p.Trabajadores)
                .HasForeignKey(d => d.AreaId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Trabajadores_Area");

            entity.HasOne(d => d.Cargo).WithMany(p => p.Trabajadores)
                .HasForeignKey(d => d.CargoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Trabajadores_UsuarioCargo");
        });

        modelBuilder.Entity<Turno>(entity =>
        {
            entity.Property(e => e.Cajas).HasMaxLength(50);
            entity.Property(e => e.Cerrado).HasComment("0");
            entity.Property(e => e.Descripcion).HasMaxLength(50);
            entity.Property(e => e.EstadoRegistro)
                .HasDefaultValue((byte)1)
                .HasComment("Activo = 1, Borrado = 2, Inactivo = 3, Modificado = 4, Pendiente = 5, NoVisible=6");
            entity.Property(e => e.FechaCierre).HasColumnType("datetime");
            entity.Property(e => e.FechaCreado)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.FechaInicio)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.FechaModificado)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Version)
                .IsRowVersion()
                .IsConcurrencyToken();
        });

        modelBuilder.Entity<UnidadMedida>(entity =>
        {
            entity.Property(e => e.Abreviatura).HasMaxLength(5);
            entity.Property(e => e.EstadoRegistro)
                .HasDefaultValue((byte)1)
                .HasComment("Activo = 1, Borrado = 2, Inactivo = 3, Modificado = 4, Pendiente = 5, NoVisible=6");
            entity.Property(e => e.FechaCreado)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.FechaModificado)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Nombre).HasMaxLength(20);
            entity.Property(e => e.Version)
                .IsRowVersion()
                .IsConcurrencyToken();
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.UsuarioId).HasName("PK_Usuarios");

            entity.Property(e => e.Correo).HasMaxLength(50);
            entity.Property(e => e.Direccion).HasMaxLength(200);
            entity.Property(e => e.EstadoRegistro)
                .HasDefaultValue((byte)1)
                .HasComment("Activo = 1, Borrado = 2, Inactivo = 3, Modificado = 4, Pendiente = 5, NoVisible=6");
            entity.Property(e => e.FechaCreado)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.FechaModificado)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.NombreCompleto).HasMaxLength(50);
            entity.Property(e => e.NombreUsuario).HasMaxLength(20);
            entity.Property(e => e.Telefono).HasMaxLength(50);
            entity.Property(e => e.Version)
                .IsRowVersion()
                .IsConcurrencyToken();

            entity.HasOne(d => d.UsuarioCargo).WithMany(p => p.Usuario)
                .HasForeignKey(d => d.UsuarioCargoId)
                .HasConstraintName("FK_Usuario_UsuarioCargo");
        });

        modelBuilder.Entity<UsuarioCargo>(entity =>
        {
            entity.Property(e => e.Codigo).HasMaxLength(5);
            entity.Property(e => e.EstadoRegistro)
                .HasDefaultValue((byte)1)
                .HasComment("Activo = 1, Borrado = 2, Inactivo = 3, Modificado = 4, Pendiente = 5, NoVisible=6");
            entity.Property(e => e.FechaCreado)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.FechaModificado)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.NombreCargo).HasMaxLength(50);
            entity.Property(e => e.Version)
                .IsRowVersion()
                .IsConcurrencyToken();
        });

        modelBuilder.Entity<UsuarioRol>(entity =>
        {
            entity.Property(e => e.EstadoRegistro)
                .HasDefaultValue((byte)1)
                .HasComment("Activo = 1, Borrado = 2, Inactivo = 3, Modificado = 4, Pendiente = 5, NoVisible=6");
            entity.Property(e => e.FechaCreado)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.FechaModificado)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Version)
                .IsRowVersion()
                .IsConcurrencyToken();

            entity.HasOne(d => d.Rol).WithMany(p => p.UsuarioRol)
                .HasForeignKey(d => d.RolId)
                .HasConstraintName("FK_UsuarioRol_Rol");

            entity.HasOne(d => d.Usuario).WithMany(p => p.UsuarioRol)
                .HasForeignKey(d => d.UsuarioId)
                .HasConstraintName("FK_UsuarioRol_Usuario");
        });

        modelBuilder.Entity<View1>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("View_1");

            entity.Property(e => e.CantidadProducto).HasColumnType("decimal(15, 5)");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
