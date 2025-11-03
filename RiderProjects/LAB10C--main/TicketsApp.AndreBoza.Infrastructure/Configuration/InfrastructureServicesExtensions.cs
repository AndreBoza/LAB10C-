using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TicketsApp.AndreBoza.Application.Interfaces;
using TicketsApp.AndreBoza.Infrastructure.Context;
using TicketsApp.AndreBoza.Infrastructure.Repositories;

namespace TicketsApp.AndreBoza.Infrastructure.Configuration
{
    public static class InfrastructureServiceExtensions
    {
        public static IServiceCollection AddInfrastructureServices(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            // 🔹 Obtener la cadena de conexión
            var connectionString = configuration.GetConnectionString("DefaultConnection");

            // 🔹 Registrar el DbContext
            services.AddDbContext<TicketsAppDbContext>(options =>
                options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

            // 🔹 Registrar repositorios individuales
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<ITicketRepository, TicketRepository>();
            services.AddScoped<IRoleRepository, RoleRepository>();
            services.AddScoped<IUserRoleRepository, UserRoleRepository>();

            // 🔹 Registrar UnitOfWork
            services.AddScoped<IUnitOfWork, UnitOfWork>();

            return services;
        }
    }
}