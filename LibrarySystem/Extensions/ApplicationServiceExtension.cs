using Microsoft.EntityFrameworkCore;
using LibrarySystem.Data;
using LibrarySystem.Data.Interceptors;
using LibrarySystem.Helper;
using LibrarySystem.Middlewares;
using LibrarySystem.Repositories;
using LibrarySystem.Services;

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
                options.UseSqlServer(configuration.GetConnectionString("DefaultSqlConnection"))
                       .AddInterceptors(new SoftDeleteInterceptor(), new CreatedAtInterceptor(), new ModifiedAtInterceptor()));

            services.AddAutoMapper(cfg =>
            {
                cfg.AddProfile<BookProfile>();
                cfg.AddProfile<AuthorProfile>();
            });

            #region Session 03 - Repository / Service patterns
            services.AddScoped<IAuthorRepository, AuthorRepository>();

            services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

            services.AddScoped<IAuthorService, AuthorService>();
            #endregion

            #region Session 04 - Middlewares
            // IMiddleware implementations are resolved from DI
            services.AddTransient<RequestIdHeaderMiddleware>();
            #endregion

            return services;
        }
    }
}
