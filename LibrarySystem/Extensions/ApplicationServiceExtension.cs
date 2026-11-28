using Microsoft.EntityFrameworkCore;
using LibrarySystem.Data;
using LibrarySystem.Helper;

namespace LibrarySystem.Extensions
{
    public static class ApplicationServiceExtension
    {
        public static IServiceCollection AddServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddOpenApi();
            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen();

            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("DefaultSqlConnection")));

            services.AddAutoMapper(cfg =>
            {
                cfg.AddProfile<BookProfile>();
            });

            return services;
        }
    }
}
