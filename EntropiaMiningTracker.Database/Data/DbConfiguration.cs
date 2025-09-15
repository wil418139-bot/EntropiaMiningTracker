using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.IO;

namespace EntropiaMiningTracker.Database.Data
{
    public static class DbConfiguration
    {
        public static void AddMiningTrackerDatabase(this IServiceCollection services, string databasePath)
        {
            var dbPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "EntropiaMiningTracker",
                databasePath);

            // Ensure directory exists
            var dbDirectory = Path.GetDirectoryName(dbPath);
            if (!Directory.Exists(dbDirectory))
            {
                Directory.CreateDirectory(dbDirectory);
            }

            services.AddDbContext<MiningTrackerDbContext>(options =>
                options.UseSqlite($"Data Source={dbPath}"));
        }

        public static void EnsureDatabaseCreated(IServiceProvider serviceProvider)
        {
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<MiningTrackerDbContext>();
            context.Database.EnsureCreated();
        }
    }
}