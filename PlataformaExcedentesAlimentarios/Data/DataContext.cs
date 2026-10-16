using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PlataformaExcedentesAlimentarios.Shared.Entities;

namespace PlataformaExcedentesAlimentarios.API.Data;

public class DataContext : IdentityDbContext<User, IdentityRole<string>, string>
{
    public DataContext(DbContextOptions<DataContext> options) : base(options)
    {
    }

    public DbSet<CategoriaAlimento> CategoriasAlimento { get; set; } = null!;
    public DbSet<Establecimiento> Establecimientos { get; set; } = null!;
    public DbSet<ExcedenteAlimentario> ExcedentesAlimentarios { get; set; } = null!;
    public DbSet<Solicitud> Solicitudes { get; set; } = null!;
    public DbSet<DetalleSolicitud> DetallesSolicitud { get; set; } = null!;
    public DbSet<RegistroEntrega> RegistrosEntrega { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Claves primarias
        modelBuilder.Entity<CategoriaAlimento>().HasKey(c => c.IdCategoriaAlimento);
        modelBuilder.Entity<Establecimiento>().HasKey(e => e.IdEstablecimiento);
        modelBuilder.Entity<ExcedenteAlimentario>().HasKey(x => x.IdExcedente);
        modelBuilder.Entity<Solicitud>().HasKey(s => s.IdSolicitud);
        modelBuilder.Entity<DetalleSolicitud>().HasKey(d => d.IdDetalleSolicitud);
        modelBuilder.Entity<RegistroEntrega>().HasKey(r => r.IdRegistroEntrega);

        // Índices únicos de negocio
        modelBuilder.Entity<CategoriaAlimento>().HasIndex(c => c.NombreCategoria).IsUnique();
        modelBuilder.Entity<Solicitud>().HasIndex(s => s.CodigoSolicitud).IsUnique();

        // Índice compuesto único para permitir varias sedes de un mismo NIT
        modelBuilder.Entity<Establecimiento>()
            .HasIndex(e => new { e.Nit, e.CodigoSede })
            .IsUnique();

        // Restricción única: una solicitud no puede repetir el mismo excedente
        modelBuilder.Entity<DetalleSolicitud>()
            .HasIndex(d => new { d.IdSolicitud, d.IdExcedente })
            .IsUnique();

        // Relación 1:1 estricta: Solicitud <-> RegistroEntrega
        modelBuilder.Entity<RegistroEntrega>()
            .HasIndex(r => r.IdSolicitud)
            .IsUnique();

        modelBuilder.Entity<RegistroEntrega>()
            .HasOne(r => r.Solicitud)
            .WithOne(s => s.RegistroEntrega)
            .HasForeignKey<RegistroEntrega>(r => r.IdSolicitud)
            .OnDelete(DeleteBehavior.Restrict);

        // Relaciones 1:N
        modelBuilder.Entity<Establecimiento>()
            .HasOne(e => e.User)
            .WithMany(u => u.Establecimientos)
            .HasForeignKey(e => e.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Solicitud>()
            .HasOne(s => s.User)
            .WithMany(u => u.Solicitudes)
            .HasForeignKey(s => s.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ExcedenteAlimentario>()
            .HasOne(x => x.Establecimiento)
            .WithMany(e => e.ExcedentesAlimentarios)
            .HasForeignKey(x => x.IdEstablecimiento)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ExcedenteAlimentario>()
            .HasOne(x => x.CategoriaAlimento)
            .WithMany(c => c.ExcedentesAlimentarios)
            .HasForeignKey(x => x.IdCategoriaAlimento)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<DetalleSolicitud>()
            .HasOne(d => d.Solicitud)
            .WithMany(s => s.DetallesSolicitud)
            .HasForeignKey(d => d.IdSolicitud)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<DetalleSolicitud>()
            .HasOne(d => d.ExcedenteAlimentario)
            .WithMany(x => x.DetallesSolicitud)
            .HasForeignKey(d => d.IdExcedente)
            .OnDelete(DeleteBehavior.Restrict);
    }
}