using MediatR;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace TicketsApp.AndreBoza.Application.Configuration
{
    public static class ApplicationServicesExtensions
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            // Registrar MediatR (Forma 2: usando Assembly)
            // Esto escaneará automáticamente todos los Handlers en este ensamblado
            services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));

            // Si instalaste AutoMapper, descomenta esto:
            // services.AddAutoMapper(Assembly.GetExecutingAssembly());

            // Si instalaste FluentValidation, descomenta esto:
            // services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

            return services;
        }
    }
}