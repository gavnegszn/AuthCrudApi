using AuthCrudApi.Models;
using Microsoft.EntityFrameworkCore;

namespace AuthCrudApi.Data;

/// <summary>
/// Provides a production-safe, idempotent database migration and seed routine.
/// </summary>
public static class DbInitializer
{
    /// <summary>
    /// Applies pending Entity Framework migrations and seeds initial catalog data if empty.
    /// </summary>
    public static async Task InitializeAsync(IServiceProvider serviceProvider, CancellationToken cancellationToken = default)
    {
        using var scope = serviceProvider.CreateScope();
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("DbInitializer");
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        try
        {
            var pendingMigrations = (await context.Database.GetPendingMigrationsAsync(cancellationToken)).ToList();
            if (pendingMigrations.Count > 0)
            {
                logger.LogInformation("Applying {Count} pending database migration(s)...", pendingMigrations.Count);
                await context.Database.MigrateAsync(cancellationToken);
                logger.LogInformation("Database migrations applied successfully.");
            }
            else
            {
                logger.LogInformation("Database schema is up to date.");
            }

            if (!await context.Products.AnyAsync(cancellationToken))
            {
                var now = DateTime.UtcNow;
                var seedProducts = new List<Product>
                {
                    new()
                    {
                        Name = "Mechanical Keyboard Pro",
                        Description = "Compact 75% hot-swappable mechanical keyboard with tactile switches and PBT keycaps.",
                        Category = "Peripherals",
                        Price = 129.99m,
                        StockQuantity = 35,
                        CreatedAtUtc = now
                    },
                    new()
                    {
                        Name = "4K USB-C Studio Monitor",
                        Description = "27-inch IPS UHD display with 99% sRGB accuracy and 90W power delivery.",
                        Category = "Displays",
                        Price = 449.00m,
                        StockQuantity = 14,
                        CreatedAtUtc = now
                    },
                    new()
                    {
                        Name = "Ergonomic Wireless Mouse",
                        Description = "Dual-mode Bluetooth and 2.4GHz mouse with precision optical sensor.",
                        Category = "Peripherals",
                        Price = 69.50m,
                        StockQuantity = 52,
                        CreatedAtUtc = now
                    },
                    new()
                    {
                        Name = "NVMe Thunderbolt SSD 2TB",
                        Description = "Portable rugged solid-state drive with up to 2800 MB/s read speeds.",
                        Category = "Storage",
                        Price = 189.00m,
                        StockQuantity = 24,
                        CreatedAtUtc = now
                    },
                    new()
                    {
                        Name = "Noise-Cancelling Headphones",
                        Description = "Over-ear studio headphones with adaptive ANC and 40-hour battery life.",
                        Category = "Audio",
                        Price = 259.00m,
                        StockQuantity = 19,
                        CreatedAtUtc = now
                    }
                };

                await context.Products.AddRangeAsync(seedProducts, cancellationToken);
                await context.SaveChangesAsync(cancellationToken);
                logger.LogInformation("Seeded {Count} initial catalog products.", seedProducts.Count);
            }
        }
        catch (Exception ex)
        {
            // Do not crash the web host at startup if the database is temporarily unavailable;
            // /health will report the database state cleanly.
            logger.LogError(ex, "An error occurred while migrating or seeding the database.");
        }
    }
}
