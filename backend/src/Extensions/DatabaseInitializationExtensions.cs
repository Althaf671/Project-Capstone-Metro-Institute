using Handcraft.Api.Infrastructures.Identity;
using Handcraft.Api.Infrastructures.Persistance;
using Microsoft.EntityFrameworkCore;

namespace Handcraft.Api.Extensions;

internal static class DatabaseInitializationExtensions
{
    public static async Task InitializeDevelopmentDataAsync(this WebApplication app)
    {
        if (!app.Environment.IsDevelopment())
        {
            return;
        }

        using var scope = app.Services.CreateScope();

        var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        await dbContext.Database.MigrateAsync();

        var identitySeeder = scope.ServiceProvider.GetRequiredService<IdentitySeeder>();
        await identitySeeder.SeedAsync();
    }
}
