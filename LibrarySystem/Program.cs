using Microsoft.EntityFrameworkCore;
using LibrarySystem.Data;
using LibrarySystem.Extensions;

namespace LibrarySystem
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            // Inversion of Control (IoC) Dependency Injection
            builder.Services.AddControllers();

            builder.Services.AddServices(builder.Configuration);

            var app = builder.Build();

            #region Session 02 - Migration & Seeding
            // Automatic Migration + data seeding
            using (var scope = app.Services.CreateScope())
            {
                var services = scope.ServiceProvider;
                var logger = services.GetRequiredService<ILogger<Program>>();
                try
                {
                    var dbContext = services.GetRequiredService<ApplicationDbContext>();
                    await dbContext.Database.MigrateAsync();
                    await LibraryContextSeeding.SeedAsync(dbContext);
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "An error occurred while migrating / seeding the database.");
                }
            }
            #endregion

            // Configure the HTTP request pipeline.
            app.UseSwagger();
            app.UseSwaggerUI();

            app.UseHttpsRedirection();

            app.UseAuthorization();

            app.MapControllers();

            await app.RunAsync();
        }
    }
}
