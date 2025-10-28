using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

// --- IMPORTANTE ---
// Añade el 'using' de la configuración de Infraestructura que creaste en el Paso 4
using TicketsApp.AndreBoza.Infrastructure.Configuration; 

// El namespace debe coincidir con el nombre de tu proyecto API y la carpeta
namespace TicketsApp_AndreBoza.Configuration 
{
    public static class ServiceRegistrationExtensions
    {
        public static IServiceCollection AddApplicationServices(
            this IServiceCollection services, 
            IConfiguration configuration)
        {
            // 1. Llama a la configuración de la capa de Infraestructura
            // (Aquí se registra el DbContext y los repositorios)
            services.AddInfrastructureServices(configuration);
            
            // 2. Aquí registrarías los servicios de tu capa de Aplicación
            // (Ejemplo: services.AddScoped<ITicketService, TicketService>();)
            
            // 3. Agrega Controladores
            services.AddControllers();

            // 4. Configuración de JWT (Autenticación)
            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,
                        ValidIssuer = configuration["JwtSettings:Issuer"],
                        ValidAudience = configuration["JwtSettings:Audience"],
                        IssuerSigningKey = new SymmetricSecurityKey(
                            Encoding.UTF8.GetBytes(configuration["JwtSettings:Key"] ?? string.Empty))
                    };
                });
            
            // 5. Configuración de Swagger (Documentación)
            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen(options =>
            {
                options.SwaggerDoc("v1", new OpenApiInfo { Title = "TicketsApp API", Version = "v1" });

                // Esto agrega el botón "Authorize" en Swagger para enviar el token JWT
                options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Type = SecuritySchemeType.ApiKey,
                    Scheme = "Bearer",
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header,
                    Description = "Ingresa 'Bearer' [espacio] y luego tu token. Ejemplo: 'Bearer 12345abcdef'"
                });
                
                options.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference
                            {
                                Type = ReferenceType.SecurityScheme,
                                Id = "Bearer"
                            }
                        },
                        new string[] {}
                    }
                });
            });

            return services;
        }
    }
}