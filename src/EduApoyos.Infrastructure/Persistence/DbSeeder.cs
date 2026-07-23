using EduApoyos.Domain.Entities;
using EduApoyos.Domain.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace EduApoyos.Infrastructure.Persistence;

public static class DbSeeder
{
    public static async Task SeedAsync(ApplicationDbContext context, IPasswordHasher<Usuario> passwordHasher, ILogger logger)
    {
        // 1. Asegurar que la base de datos exista; para SQL Server se aplican migraciones,
        //    mientras que para InMemory se usa EnsureCreated para evitar incompatibilidades.
        if (context.Database.IsRelational())
        {
            await context.Database.MigrateAsync();
        }
        else
        {
            await context.Database.EnsureCreatedAsync();
        }

        // Si ya hay usuarios, no hacemos seed
        if (await context.Usuarios.AnyAsync())
        {
            return;
        }

        // 2. Crear Asesor de prueba
        var advisor = new Usuario
        {
            Id = Guid.Parse("a8c9b208-8e6d-4720-bb62-0e24177c152a"),
            NombreCompleto = "Andrés Restrepo (Asesor)",
            Email = "asesor@eduapoyos.com".Trim().ToLowerInvariant(),
            Rol = RolUsuario.Asesor,
            FechaRegistro = DateTime.UtcNow.AddMonths(-3)
        };
        advisor.PasswordHash = passwordHasher.HashPassword(advisor, "Password123");

        // 3. Crear Estudiante de prueba
        var studentUser = new Usuario
        {
            Id = Guid.Parse("b1f5e27a-e490-4841-ba69-cb14e21a28a2"),
            NombreCompleto = "Mateo Gómez (Estudiante)",
            Email = "estudiante@eduapoyos.com".Trim().ToLowerInvariant(),
            Rol = RolUsuario.Estudiante,
            FechaRegistro = DateTime.UtcNow.AddMonths(-2)
        };
        studentUser.PasswordHash = passwordHasher.HashPassword(studentUser, "Password123");

        var studentProfile = new Estudiante
        {
            Id = Guid.Parse("f2e3791d-407b-402a-9b48-18e31a89c93a"),
            UsuarioId = studentUser.Id,
            NumeroDocumento = "1020304050",
            TipoDocumento = TipoDocumento.CC,
            ProgramaAcademico = "Ingeniería de Software",
            Semestre = 6
        };

        // 4. Crear solicitudes de apoyo de ejemplo
        // Solicitud 1: Beca alimentaria (Pendiente)
        var request1 = new SolicitudApoyo
        {
            Id = Guid.Parse("c1d53e7f-7128-4e89-b003-efda16acba01"),
            EstudianteId = studentProfile.Id,
            TipoApoyo = TipoApoyo.Beca,
            MontoSolicitado = 1500000,
            Descripcion = "Solicitud de Beca de Manutención y Alimentación para el semestre en curso.",
            Estado = EstadoSolicitud.Pendiente,
            FechaSolicitud = DateTime.UtcNow.AddDays(-6),
            FechaActualizacion = DateTime.UtcNow.AddDays(-6),
            AsesorId = null
        };

        var history1 = new HistorialEstado
        {
            Id = Guid.NewGuid(),
            SolicitudId = request1.Id,
            EstadoAnterior = EstadoSolicitud.Pendiente,
            EstadoNuevo = EstadoSolicitud.Pendiente,
            FechaCambio = DateTime.UtcNow.AddDays(-6),
            UsuarioId = studentUser.Id,
            Observacion = "Solicitud creada inicialmente por el estudiante."
        };

        // Solicitud 2: Crédito de matrícula (Aprobada)
        var request2 = new SolicitudApoyo
        {
            Id = Guid.Parse("c1d53e7f-7128-4e89-b003-efda16acba02"),
            EstudianteId = studentProfile.Id,
            TipoApoyo = TipoApoyo.Credito,
            MontoSolicitado = 4500000,
            Descripcion = "Crédito educativo solicitado para el pago del 100% de la matrícula del sexto semestre.",
            Estado = EstadoSolicitud.Aprobada,
            FechaSolicitud = DateTime.UtcNow.AddDays(-20),
            FechaActualizacion = DateTime.UtcNow.AddDays(-15),
            AsesorId = advisor.Id
        };

        var history2_1 = new HistorialEstado
        {
            Id = Guid.NewGuid(),
            SolicitudId = request2.Id,
            EstadoAnterior = EstadoSolicitud.Pendiente,
            EstadoNuevo = EstadoSolicitud.Pendiente,
            FechaCambio = DateTime.UtcNow.AddDays(-20),
            UsuarioId = studentUser.Id,
            Observacion = "Solicitud de crédito creada por el estudiante."
        };

        var history2_2 = new HistorialEstado
        {
            Id = Guid.NewGuid(),
            SolicitudId = request2.Id,
            EstadoAnterior = EstadoSolicitud.Pendiente,
            EstadoNuevo = EstadoSolicitud.EnRevision,
            FechaCambio = DateTime.UtcNow.AddDays(-18),
            UsuarioId = advisor.Id,
            Observacion = "Documentación de codeudores verificada correctamente. Pasa a estudio."
        };

        var history2_3 = new HistorialEstado
        {
            Id = Guid.NewGuid(),
            SolicitudId = request2.Id,
            EstadoAnterior = EstadoSolicitud.EnRevision,
            EstadoNuevo = EstadoSolicitud.Aprobada,
            FechaCambio = DateTime.UtcNow.AddDays(-15),
            UsuarioId = advisor.Id,
            Observacion = "Crédito educativo aprobado por el comité de apoyos institucionales."
        };

        // Solicitud 3: Subsidio de transporte (Rechazada)
        var request3 = new SolicitudApoyo
        {
            Id = Guid.Parse("c1d53e7f-7128-4e89-b003-efda16acba03"),
            EstudianteId = studentProfile.Id,
            TipoApoyo = TipoApoyo.Subsidio,
            MontoSolicitado = 400000,
            Descripcion = "Subsidio económico de transporte mensual por vivir a más de 15km del campus.",
            Estado = EstadoSolicitud.Rechazada,
            FechaSolicitud = DateTime.UtcNow.AddDays(-12),
            FechaActualizacion = DateTime.UtcNow.AddDays(-10),
            AsesorId = advisor.Id
        };

        var history3_1 = new HistorialEstado
        {
            Id = Guid.NewGuid(),
            SolicitudId = request3.Id,
            EstadoAnterior = EstadoSolicitud.Pendiente,
            EstadoNuevo = EstadoSolicitud.Pendiente,
            FechaCambio = DateTime.UtcNow.AddDays(-12),
            UsuarioId = studentUser.Id,
            Observacion = "Solicitud de subsidio creada por el estudiante."
        };

        var history3_2 = new HistorialEstado
        {
            Id = Guid.NewGuid(),
            SolicitudId = request3.Id,
            EstadoAnterior = EstadoSolicitud.Pendiente,
            EstadoNuevo = EstadoSolicitud.EnRevision,
            FechaCambio = DateTime.UtcNow.AddDays(-11),
            UsuarioId = advisor.Id,
            Observacion = "Revisión de certificado de residencia adjunto."
        };

        var history3_3 = new HistorialEstado
        {
            Id = Guid.NewGuid(),
            SolicitudId = request3.Id,
            EstadoAnterior = EstadoSolicitud.EnRevision,
            EstadoNuevo = EstadoSolicitud.Rechazada,
            FechaCambio = DateTime.UtcNow.AddDays(-10),
            UsuarioId = advisor.Id,
            Observacion = "La solicitud fue rechazada debido a que el estudiante reside dentro del perímetro urbano de cobertura gratuita de la alcaldía local."
        };

        // Guardar todo en la base de datos
        await context.Usuarios.AddRangeAsync(advisor, studentUser);
        await context.Estudiantes.AddAsync(studentProfile);
        await context.Solicitudes.AddRangeAsync(request1, request2, request3);
        await context.HistorialEstados.AddRangeAsync(history1, history2_1, history2_2, history2_3, history3_1, history3_2, history3_3);

        await context.SaveChangesAsync();
        var userCount = await context.Usuarios.CountAsync();
        logger.LogInformation("Seed finalizado. Usuarios en la base de datos: {Count}", userCount);
    }
}
