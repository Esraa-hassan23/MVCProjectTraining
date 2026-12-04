using Microsoft.EntityFrameworkCore;
using MVC02.Context;
using MVC02.DataSeeding;

namespace MVC02.Extensions
{
    public static class ProgramExtensions
    {
        public static async Task MigrateAndSeedAsync(this WebApplication app)
        {
            //seeding data registeration
            var scope = app.Services.CreateScope();

            var dbContext = scope.ServiceProvider.GetRequiredService<GymDbContext>();

            var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

            //applymigration on pending ones

            var pending = (await dbContext.Database.GetPendingMigrationsAsync()).ToList();

            if (pending.Count > 0)
            {
                logger.LogInformation($"Apply {pending.Count} Migrations");
                await dbContext.Database.MigrateAsync();
            }

            //filepath

            var SeedPath = Path.Combine(app.Environment.ContentRootPath, "wwwroot", "files");

            await GymDataSeeding.SeedData(dbContext, SeedPath, logger);
        }
    }
}
