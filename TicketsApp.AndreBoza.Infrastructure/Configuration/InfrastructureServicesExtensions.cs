using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TicketsApp.AndreBoza.Application.Interfaces;
using TicketsApp.AndreBoza.Infrastructure.Context; // <- Usa el Context generado
using TicketsApp.AndreBoza.Infrastructure.Repositories;

namespace TicketsApp.AndreBoza.Infrastructure.Configuration
{
    public static class InfrastructureServicesExtensions
    {
        public static IServiceCollection AddInfrastructureServices(
            this IServiceCollection services, 
            IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection");

            // ¡Esto registra el DbContext que generaste!
            services.AddDbContext<TicketsAppDbContext>(options =>
                options.UseMySql(connectionString, 
                    ServerVersion.AutoDetect(connectionString)));

            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IUnitOfWork, UnitOfWork>();

            return services;
        }
    }
}