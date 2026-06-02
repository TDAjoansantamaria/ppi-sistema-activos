using Microsoft.EntityFrameworkCore;
using MiProyectoMVC.Models;

namespace MiProyectoMVC.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        public DbSet<MantenimientoActivo> MantenimientosActivos { get; set; }

        public DbSet<Usuario> Usuarios { get; set; }

        public DbSet<Activo> Activos { get; set; }

        public DbSet<AsignacionActivo> AsignacionesActivos { get; set; }

        public DbSet<TipoActivo> TiposActivos { get; set; }

        public DbSet<Aplicacion> Aplicaciones { get; set; }

        public DbSet<ActaEntrega> ActasEntrega { get; set; }

        public DbSet<ActaEntregaActivo> ActasEntregaActivos { get; set; }

        public DbSet<ActaEntregaSoftware> ActasEntregaSoftware { get; set; }

        public DbSet<UsuarioSistema> UsuariosSistema { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Activo>()
                .HasIndex(a => a.CodigoInterno)
                .IsUnique();

            modelBuilder.Entity<TipoActivo>()
                .HasIndex(t => t.Nombre)
                .IsUnique();

            modelBuilder.Entity<TipoActivo>()
                .HasIndex(t => t.Prefijo)
                .IsUnique();

            modelBuilder.Entity<Aplicacion>()
                .HasIndex(a => a.Nombre)
                .IsUnique();

            modelBuilder.Entity<AsignacionActivo>()
                .HasOne(a => a.Usuario)
                .WithMany()
                .HasForeignKey(a => a.UsuarioId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<AsignacionActivo>()
                .HasOne(a => a.Activo)
                .WithMany()
                .HasForeignKey(a => a.ActivoId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ActaEntrega>()
                .HasOne(a => a.Usuario)
                .WithMany()
                .HasForeignKey(a => a.UsuarioId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ActaEntregaActivo>()
                .HasOne(a => a.ActaEntrega)
                .WithMany(a => a.Activos)
                .HasForeignKey(a => a.ActaEntregaId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ActaEntregaActivo>()
                .HasOne(a => a.AsignacionActivo)
                .WithMany()
                .HasForeignKey(a => a.AsignacionActivoId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ActaEntregaActivo>()
                .HasOne(a => a.Activo)
                .WithMany()
                .HasForeignKey(a => a.ActivoId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ActaEntregaSoftware>()
                .HasOne(a => a.ActaEntrega)
                .WithMany(a => a.Software)
                .HasForeignKey(a => a.ActaEntregaId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ActaEntregaSoftware>()
                .HasOne(a => a.Aplicacion)
                .WithMany()
                .HasForeignKey(a => a.AplicacionId)
                .OnDelete(DeleteBehavior.Restrict);

                modelBuilder.Entity<MantenimientoActivo>()
                .HasOne(m => m.Activo)
                .WithMany()
                .HasForeignKey(m => m.ActivoId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<TipoActivo>().HasData(
                new TipoActivo { Id = 1, Nombre = "MONITOR", Prefijo = "M", UltimoConsecutivo = 0, Digitos = 3, Habilitado = true, FechaCreacion = new DateTime(2026, 1, 1) },
                new TipoActivo { Id = 2, Nombre = "BASE PC", Prefijo = "PC", UltimoConsecutivo = 0, Digitos = 3, Habilitado = true, FechaCreacion = new DateTime(2026, 1, 1) },
                new TipoActivo { Id = 3, Nombre = "COMPUTADOR PORTÁTIL", Prefijo = "LAP", UltimoConsecutivo = 0, Digitos = 3, Habilitado = true, FechaCreacion = new DateTime(2026, 1, 1) },
                new TipoActivo { Id = 4, Nombre = "DIADEMA", Prefijo = "DIA", UltimoConsecutivo = 0, Digitos = 3, Habilitado = true, FechaCreacion = new DateTime(2026, 1, 1) },
                new TipoActivo { Id = 5, Nombre = "IMPRESORA", Prefijo = "IMP", UltimoConsecutivo = 0, Digitos = 3, Habilitado = true, FechaCreacion = new DateTime(2026, 1, 1) },
                new TipoActivo { Id = 6, Nombre = "LICENCIA OFFICE", Prefijo = "OFF", UltimoConsecutivo = 0, Digitos = 3, Habilitado = true, FechaCreacion = new DateTime(2026, 1, 1) },
                new TipoActivo { Id = 7, Nombre = "LICENCIA SAP", Prefijo = "SAP", UltimoConsecutivo = 0, Digitos = 3, Habilitado = true, FechaCreacion = new DateTime(2026, 1, 1) },
                new TipoActivo { Id = 8, Nombre = "CORREO ELECTRÓNICO", Prefijo = "COR", UltimoConsecutivo = 0, Digitos = 3, Habilitado = true, FechaCreacion = new DateTime(2026, 1, 1) },
                new TipoActivo { Id = 9, Nombre = "OTRA APLICACIÓN", Prefijo = "APP", UltimoConsecutivo = 0, Digitos = 3, Habilitado = true, FechaCreacion = new DateTime(2026, 1, 1) }
            );

            modelBuilder.Entity<Aplicacion>().HasData(
                new Aplicacion { Id = 1, Nombre = "MICROSOFT OFFICE", Categoria = "SOFTWARE LICENCIADO", RequiereUsuario = false, RequiereCorreo = false, RequiereVersion = true, RequiereSerial = true, Habilitado = true, FechaCreacion = new DateTime(2026, 1, 1) },
                new Aplicacion { Id = 2, Nombre = "ANTIVIRUS", Categoria = "SOFTWARE LICENCIADO", RequiereUsuario = false, RequiereCorreo = false, RequiereVersion = true, RequiereSerial = false, Habilitado = true, FechaCreacion = new DateTime(2026, 1, 1) },
                new Aplicacion { Id = 3, Nombre = "SAP BUSINESS ONE", Categoria = "APLICACIONES CORPORATIVAS", RequiereUsuario = true, RequiereCorreo = false, RequiereVersion = false, RequiereSerial = false, Habilitado = true, FechaCreacion = new DateTime(2026, 1, 1) },
                new Aplicacion { Id = 4, Nombre = "CORREO ELECTRÓNICO", Categoria = "APLICACIONES CORPORATIVAS", RequiereUsuario = false, RequiereCorreo = true, RequiereVersion = false, RequiereSerial = false, Habilitado = true, FechaCreacion = new DateTime(2026, 1, 1) },
                new Aplicacion { Id = 5, Nombre = "USUARIO DE RED", Categoria = "APLICACIONES CORPORATIVAS", RequiereUsuario = true, RequiereCorreo = false, RequiereVersion = false, RequiereSerial = false, Habilitado = true, FechaCreacion = new DateTime(2026, 1, 1) },
                new Aplicacion { Id = 6, Nombre = "LABELTRAXX", Categoria = "APLICACIONES CORPORATIVAS", RequiereUsuario = true, RequiereCorreo = false, RequiereVersion = false, RequiereSerial = false, Habilitado = true, FechaCreacion = new DateTime(2026, 1, 1) },
                new Aplicacion { Id = 7, Nombre = "ADOBE READER DC", Categoria = "SOFTWARE LIBRE AUTORIZADO", RequiereUsuario = false, RequiereCorreo = false, RequiereVersion = false, RequiereSerial = false, Habilitado = true, FechaCreacion = new DateTime(2026, 1, 1) },
                new Aplicacion { Id = 8, Nombre = "FORTICLIENT VPN", Categoria = "SOFTWARE LIBRE AUTORIZADO", RequiereUsuario = true, RequiereCorreo = false, RequiereVersion = false, RequiereSerial = false, Habilitado = true, FechaCreacion = new DateTime(2026, 1, 1) },
                new Aplicacion { Id = 9, Nombre = "CONEXIÓN REMOTA", Categoria = "SOFTWARE LIBRE AUTORIZADO", RequiereUsuario = false, RequiereCorreo = false, RequiereVersion = false, RequiereSerial = false, Habilitado = true, FechaCreacion = new DateTime(2026, 1, 1) }
            );

            modelBuilder.Entity<UsuarioSistema>()
                .HasIndex(u => u.NombreUsuario)
                .IsUnique();

            modelBuilder.Entity<UsuarioSistema>()
                .HasIndex(u => u.Correo)
                .IsUnique();

            modelBuilder.Entity<UsuarioSistema>()
                .HasOne(u => u.Usuario)
                .WithMany()
                .HasForeignKey(u => u.UsuarioId)
                .OnDelete(DeleteBehavior.Restrict);

        }
    }
}