using Microsoft.EntityFrameworkCore;
using LibrarySystem.Data;
using LibrarySystem.Extensions;
using LibrarySystem.Middlewares;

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

                    // Identity database (users / roles)
                    var authDbContext = services.GetRequiredService<AuthenticationDbContext>();
                    await authDbContext.Database.MigrateAsync();
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "An error occurred while migrating / seeding the database.");
                }
            }
            #endregion

            #region Session 04 - Middlewares
            // Order matters: the first middleware wraps all the others
            app.UseMiddleware<ExceptionHandlingMiddleware>();   // catches everything below it
            app.UseMiddleware<RequestTimingMiddleware>();
            app.UseMiddleware<RequestIdHeaderMiddleware>();
            app.UseMiddleware<RateLimitingMiddleware>();
            #endregion

            // Configure the HTTP request pipeline.
            app.UseSwagger();
            app.UseSwaggerUI();

            app.UseHttpsRedirection();

            app.UseCors(ApplicationServiceExtension.CorsPolicyName);

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllers();

            await app.RunAsync();
        }
    }
}
