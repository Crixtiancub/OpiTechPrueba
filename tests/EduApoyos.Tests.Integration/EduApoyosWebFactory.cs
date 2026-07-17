using EduApoyos.Infrastructure.Persistence;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace EduApoyos.Tests.Integration;

public class EduApoyosWebFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            // Remover el DbContext registrado con SQL Server
            var descriptor = services.SingleOrDefault(d =>
                d.ServiceType == typeof(DbContextOptions<ApplicationDbContext>));
            if (descriptor != null)
                services.Remove(descriptor);

            // Registrar el DbContext con SQLite In-Memory para aislamiento de pruebas
            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseInMemoryDatabase("EduApoyosTestDb_" + Guid.NewGuid()));
        });

        builder.UseEnvironment("Testing");
    }
}
