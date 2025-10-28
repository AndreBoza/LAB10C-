// IMPORTANTE: Añade el 'using' de tu carpeta de configuración del Paso 5
using TicketsApp_AndreBoza.Configuration; 

var builder = WebApplication.CreateBuilder(args);

// 1. Llama a tu método de extensión para registrar TODOS los servicios
// (JWT, Swagger, DbContext, Repositorios, etc.)
builder.Services.AddApplicationServices(builder.Configuration);

var app = builder.Build();

// 2. Configura el pipeline de HTTP (el middleware)
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        // Esto hace que Swagger aparezca en la raíz (ej. http://localhost:xxxx/)
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "TicketsApp API V1");
        c.RoutePrefix = string.Empty; 
    });
}

app.UseHttpsRedirection();

// 3. Habilita la autenticación y autorización
// ¡El orden es importante! Authentication va ANTES que Authorization.
app.UseAuthentication(); 
app.UseAuthorization();  

app.MapControllers();

app.Run();