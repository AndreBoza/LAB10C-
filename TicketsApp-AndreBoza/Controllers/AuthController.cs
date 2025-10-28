using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using TicketsApp.AndreBoza.Application.DTOs; // <-- El DTO que creaste
using TicketsApp.AndreBoza.Application.Interfaces; // <-- El IUnitOfWork que creaste
using TicketsApp.AndreBoza.Domain.Entities; // <-- Las entidades de tu BD
using BCrypt.Net; // <-- El paquete que instalaste

namespace TicketsApp_AndreBoza.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IConfiguration _config;

        // Inyectamos el UnitOfWork (para la BD) y la Configuración (para leer el appsettings.json)
        public AuthController(IUnitOfWork unitOfWork, IConfiguration config)
        {
            _unitOfWork = unitOfWork;
            _config = config;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto registerDto)
        {
            var existingUser = await _unitOfWork.Users.GetUserByUsernameAsync(registerDto.Username);
            if (existingUser != null)
            {
                return BadRequest("El nombre de usuario ya existe.");
            }

            var user = new User
            {
                UserId = Guid.NewGuid(), // ¡Generamos un UUID (Guid)!
                Username = registerDto.Username,
                Email = registerDto.Email,
                // Encriptamos la contraseña
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(registerDto.Password),
                CreatedAt = DateTime.UtcNow // Tu tabla tiene este campo
            };

            await _unitOfWork.Users.AddUserAsync(user);
            await _unitOfWork.SaveAsync(); // Guardamos en la BD

            return Ok(new { message = "Usuario registrado exitosamente" });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto loginDto)
        {
            var user = await _unitOfWork.Users.GetUserByUsernameAsync(loginDto.Username);

            // Verificamos si el usuario existe Y si la contraseña encriptada coincide
            if (user == null || !BCrypt.Net.BCrypt.Verify(loginDto.Password, user.PasswordHash))
            {
                return Unauthorized("Credenciales inválidas.");
            }

            // Si todo está OK, generamos el token
            var token = GenerateJwtToken(user);

            return Ok(new { token = token });
        }

        private string GenerateJwtToken(User user)
        {
            // Leemos la configuración del appsettings.json
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["JwtSettings:Key"]));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            // Creamos los "Claims" (información dentro del token)
            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Username),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim("uid", user.UserId.ToString()) // Guardamos el ID del usuario (como Guid)
                // Nota: Para los roles, necesitarías consultar la tabla 'user_roles'
            };

            var token = new JwtSecurityToken(
                issuer: _config["JwtSettings:Issuer"],
                audience: _config["JwtSettings:Audience"],
                claims: claims,
                expires: DateTime.Now.AddHours(1), // El token expira en 1 hora
                signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}