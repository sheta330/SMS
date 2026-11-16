using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using SMS.Infrastructure.Persistence;

namespace SMS.API;

public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var config = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: true)
            .AddJsonFile("appsettings.Development.json", optional: true)
            .AddEnvironmentVariables()
            .Build();

        var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
        var cs = config.GetConnectionString("DefaultConnection")
            ?? "Host=localhost;Port=5432;Database=sms;Username=postgres;Password=postgres";

        optionsBuilder.UseSqlServer(cs);

        // Design-time: use no-op tenant/current user
        return new AppDbContext(optionsBuilder.Options, new Infrastructure.Services.TenantContext(), new Infrastructure.Services.CurrentUserService(new Microsoft.AspNetCore.Http.HttpContextAccessor()));
    }
}

