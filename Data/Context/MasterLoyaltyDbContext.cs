
using Microsoft.EntityFrameworkCore;
using MasterLoyalty.Entitys.Models;

namespace MasterLoyalty.Data.Context
{
   public class MasterLoyaltyDbContext : DbContext
   {
      public MasterLoyaltyDbContext(DbContextOptions<MasterLoyaltyDbContext> options) : base(options)
      {
      }

      public DbSet<Cliente> Clientes => Set<Cliente>();
      public DbSet<Tienda> Tiendas => Set<Tienda>();
      public DbSet<Articulo> Articulos => Set<Articulo>();
      public DbSet<ArticuloTienda> ArticuloTienda => Set<ArticuloTienda>();
      public DbSet<ClienteArticulo> ClienteArticulo => Set<ClienteArticulo>();
      public DbSet<Carrito> Carritos => Set<Carrito>();
      public DbSet<CarritoDetalle> CarritoDetalle => Set<CarritoDetalle>();
      public DbSet<VentaHistorial> VentaHistorial { get; set; }

      protected override void OnModelCreating(ModelBuilder modelBuilder)
      {
         base.OnModelCreating(modelBuilder);

         // CLIENTES
         modelBuilder.Entity<Cliente>(entity =>
         {
            entity.ToTable("Clientes");
            entity.HasKey(e => e.ClienteId);

            entity.Property(e => e.Nombre).HasMaxLength(100).IsRequired();
            entity.Property(e => e.Apellidos).HasMaxLength(150).IsRequired();
            entity.Property(e => e.Direccion).HasMaxLength(250).IsRequired();
            entity.Property(e => e.Correo).HasMaxLength(150).IsRequired();
            entity.Property(e => e.PasswordHash).HasMaxLength(255).IsRequired();
            entity.Property(e => e.Rol)
            .HasMaxLength(30)
            .HasDefaultValue("Cliente")
            .IsRequired();

            entity.Property(e => e.FechaRegistro).HasDefaultValueSql("SYSDATETIME()");

            entity.HasIndex(e => e.Correo).IsUnique();
         });

         // TIENDAS
         modelBuilder.Entity<Tienda>(entity =>
         {
            entity.ToTable("Tiendas");
            entity.HasKey(e => e.TiendaId);

            entity.Property(e => e.Sucursal).HasMaxLength(150).IsRequired();
            entity.Property(e => e.Direccion).HasMaxLength(250).IsRequired();
         });

         // ARTICULOS
         modelBuilder.Entity<Articulo>(entity =>
         {
            entity.ToTable("Articulos");
            entity.HasKey(e => e.ArticuloId);

            entity.Property(e => e.Codigo).HasMaxLength(50).IsRequired();
            entity.Property(e => e.Descripcion).HasMaxLength(250).IsRequired();
            entity.Property(e => e.Precio).HasPrecision(18, 2);
            entity.Property(e => e.Imagen).HasMaxLength(500);

            entity.Property(e => e.Stock).HasDefaultValue(0);

            entity.HasIndex(e => e.Codigo).IsUnique();
         });

         // ARTICULO - TIENDA
         modelBuilder.Entity<ArticuloTienda>(entity =>
         {
            entity.ToTable("ArticuloTienda");
            entity.HasKey(e => e.ArticuloTiendaId);

            entity.Property(e => e.Fecha).HasDefaultValueSql("SYSDATETIME()");

            entity.Property(e => e.Stock).HasDefaultValue(0);

            entity.HasIndex(e => new { e.ArticuloId, e.TiendaId }).IsUnique();

            entity.HasOne(e => e.Articulo)
                   .WithMany(e => e.ArticulosTiendas)
                   .HasForeignKey(e => e.ArticuloId)
                   .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Tienda)
                   .WithMany(e => e.ArticulosTiendas)
                   .HasForeignKey(e => e.TiendaId)
                   .OnDelete(DeleteBehavior.Restrict);
         });

         // CLIENTE - ARTICULO
         modelBuilder.Entity<ClienteArticulo>(entity =>
         {
            entity.ToTable("ClienteArticulo");
            entity.HasKey(e => e.ClienteArticuloId);

            entity.Property(e => e.Fecha).HasDefaultValueSql("SYSDATETIME()");

            entity.Property(e => e.PrecioUnitario).HasPrecision(18, 2);

            entity.HasOne(e => e.Cliente)
                   .WithMany(e => e.Compras)
                   .HasForeignKey(e => e.ClienteId)
                   .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Articulo)
                   .WithMany(e => e.Compras)
                   .HasForeignKey(e => e.ArticuloId)
                   .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.Tienda)
                  .WithMany()
                  .HasForeignKey(e => e.TiendaId)
                  .OnDelete(DeleteBehavior.Restrict);
         });

         // CARRITOS
         modelBuilder.Entity<Carrito>(entity =>
         {
            entity.ToTable("Carritos");
            entity.HasKey(e => e.CarritoId);

            entity.Property(e => e.FechaCreacion).HasDefaultValueSql("SYSDATETIME()");

            entity.Property(e => e.Estado)
                   .HasMaxLength(20)
                   .HasDefaultValue("Activo")
                   .IsRequired();

            entity.HasOne(e => e.Cliente)
                   .WithMany(e => e.Carritos)
                   .HasForeignKey(e => e.ClienteId)
                   .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(c => c.Tienda)
                   .WithMany()
                   .HasForeignKey(c => c.TiendaId)
                   .OnDelete(DeleteBehavior.Restrict);
         });

         // DETALLE DEL CARRITO
         modelBuilder.Entity<CarritoDetalle>(entity =>
         {
            entity.ToTable("CarritoDetalle");
            entity.HasKey(e => e.CarritoDetalleId);

            entity.Property(e => e.PrecioUnitario).HasPrecision(18, 2);

            entity.HasIndex(e => new { e.CarritoId, e.ArticuloId }).IsUnique();

            entity.HasOne(e => e.Carrito)
                   .WithMany(e => e.Detalles)
                   .HasForeignKey(e => e.CarritoId)
                   .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Articulo)
                   .WithMany(e => e.CarritosDetalles)
                   .HasForeignKey(e => e.ArticuloId)
                   .OnDelete(DeleteBehavior.Restrict);
         });
         modelBuilder.Entity<VentaHistorial>(entity =>
         {
            entity.HasNoKey();
            entity.ToView("vw_HistorialVentas", "dbo");
         });
      }
   }
}
