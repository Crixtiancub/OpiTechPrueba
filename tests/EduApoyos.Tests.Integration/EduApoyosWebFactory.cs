using EduApoyos.Domain.Entities;
using EduApoyos.Infrastructure.Persistence;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace EduApoyos.Tests.Integration;

public class EduApoyosWebFactory : WebApplicationFactory<Program>
{
    private static readonly InMemoryDatabaseRoot _inMemoryDatabaseRoot = new();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        builder.ConfigureServices(services =>
        {
            var dbContextDescriptors = services
                .Where(d => d.ServiceType == typeof(DbContextOptions<ApplicationDbContext>) || d.ServiceType == typeof(DbContextOptions))
                .ToList();

            foreach (var descriptor in dbContextDescriptors)
            {
                services.Remove(descriptor);
            }

            var appDbContextDescriptors = services
                .Where(d => d.ServiceType == typeof(ApplicationDbContext))
                .ToList();

            foreach (var descriptor in appDbContextDescriptors)
            {
                services.Remove(descriptor);
            }

            services.AddSingleton(_inMemoryDatabaseRoot);
            services.AddDbContext<ApplicationDbContext>((serviceProvider, options) =>
                options.UseInMemoryDatabase("EduApoyosTestDb", serviceProvider.GetRequiredService<InMemoryDatabaseRoot>()));

            using var sp = services.BuildServiceProvider();
            using var scope = sp.CreateScope();
            var seededContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var passwordHasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<Usuario>>();
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<EduApoyosWebFactory>>();

            DbSeeder.SeedAsync(seededContext, passwordHasher, logger).GetAwaiter().GetResult();
        });
    }
}
