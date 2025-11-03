using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using TicketsApp.AndreBoza.Application.DTOs;
using TicketsApp.AndreBoza.Application.Interfaces;
using TicketsApp.AndreBoza.Domain.Entities;


namespace TicketsApp_AndreBoza.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IConfiguration _config;
        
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
                return BadRequest("El nombre de usuario ya existe.");

            var roleName = registerDto.Role ?? "User";
            var role = await _unitOfWork.Roles.GetRoleByNameAsync(roleName);
            if (role == null)
                return BadRequest($"El rol '{roleName}' no existe.");
            
            var user = new User
            {
                UserId = Guid.NewGuid(),
                Username = registerDto.Username,
                Email = registerDto.Email,
                // Usamos el nombre completo para evitar conflictos
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(registerDto.Password),
                CreatedAt = DateTime.UtcNow
            };
            
            var userRole = new UserRole
            {
                UserId = user.UserId,
                RoleId = role.RoleId,
                AssignedAt = DateTime.UtcNow
            };

            await _unitOfWork.Users.AddUserAsync(user);
            await _unitOfWork.UserRoles.AddUserRoleAsync(userRole);
            await _unitOfWork.SaveAsync();

            return Ok(new { message = "Usuario registrado exitosamente" });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto loginDto)
        {
            var user = await _unitOfWork.Users.GetUserByUsernameAsync(loginDto.Username);

            if (user == null || !BCrypt.Net.BCrypt.Verify(loginDto.Password, user.PasswordHash))
            {
                return Unauthorized("Credenciales inválidas.");
            }

            var roles = await _unitOfWork.UserRoles.GetRolesForUserAsync(user.UserId);
            var token = GenerateJwtToken(user, roles);
            
            return Ok(new { token = token });
        }

        // Toda la lógica de generación de token vuelve a vivir aquí
        private string GenerateJwtToken(User user, IEnumerable<Role> roles)
        {
            var key = _config["JwtSettings:Key"] ?? string.Empty;
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Username),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim("uid", user.UserId.ToString())
            };
            
            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role.RoleName));
            }

            var token = new JwtSecurityToken(
                issuer: _config["JwtSettings:Issuer"],
                audience: _config["JwtSettings:Audience"],
                claims: claims,
                expires: DateTime.Now.AddHours(1),
                signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
