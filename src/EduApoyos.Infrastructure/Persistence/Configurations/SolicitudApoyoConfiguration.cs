using EduApoyos.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EduApoyos.Infrastructure.Persistence.Configurations;

public class SolicitudApoyoConfiguration : IEntityTypeConfiguration<SolicitudApoyo>
{
    public void Configure(EntityTypeBuilder<SolicitudApoyo> builder)
    {
        builder.ToTable("SolicitudesApoyo");

        builder.HasKey(s => s.Id);

        builder.Property(s => s.TipoApoyo)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Property(s => s.MontoSolicitado)
            .IsRequired()
            .HasPrecision(18, 2);

        builder.Property(s => s.Descripcion)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(s => s.Estado)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Property(s => s.FechaSolicitud)
            .IsRequired();

        builder.Property(s => s.FechaActualizacion)
            .IsRequired();

        // Indice No Agrupado (Requerimiento 4.2 punto 3)
        builder.HasIndex(s => new { s.Estado, s.FechaSolicitud })
            .HasDatabaseName("IX_SolicitudesApoyo_Estado_FechaSolicitud");

        // Relaciones
        builder.HasOne(s => s.Estudiante)
            .WithMany(e => e.Solicitudes)
            .HasForeignKey(s => s.EstudianteId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(s => s.Asesor)
            .WithMany(u => u.SolicitudesGestionadas)
            .HasForeignKey(s => s.AsesorId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
