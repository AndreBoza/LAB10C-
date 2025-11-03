using MediatR;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using TicketsApp.AndreBoza.Application.Features.Auth.Commands;
using TicketsApp.AndreBoza.Application.Interfaces;
using TicketsApp.AndreBoza.Domain.Entities;

namespace TicketsApp.AndreBoza.Application.Features.Auth.Handlers
{
    // Handler: contiene la LÓGICA DE NEGOCIO para hacer login
    public class LoginCommandHandler : IRequestHandler<LoginCommand, LoginCommandResponse>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IConfiguration _configuration;

        public LoginCommandHandler(IUnitOfWork unitOfWork, IConfiguration configuration)
        {
            _unitOfWork = unitOfWork;
            _configuration = configuration;
        }

        public async Task<LoginCommandResponse> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            try
            {
                // 1. Buscar el usuario
                var user = await _unitOfWork.Users.GetUserByUsernameAsync(request.Username);

                // 2. Verificar credenciales
                if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
                {
                    return new LoginCommandResponse
                    {
                        Success = false,
                        ErrorMessage = "Credenciales inválidas."
                    };
                }

                // 3. Obtener los roles del usuario
                var roles = await _unitOfWork.UserRoles.GetRolesForUserAsync(user.UserId);

                // 4. Generar el token JWT
                var token = GenerateJwtToken(user, roles);

                return new LoginCommandResponse
                {
                    Success = true,
                    Token = token
                };
            }
            catch (Exception ex)
            {
                return new LoginCommandResponse
                {
                    Success = false,
                    ErrorMessage = $"Error al iniciar sesión: {ex.Message}"
                };
            }
        }

        // Método privado para generar el token JWT
        private string GenerateJwtToken(User user, IEnumerable<Role> roles)
        {
            var key = _configuration["JwtSettings:Key"] ?? string.Empty;
            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Username),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim("uid", user.UserId.ToString())
            };

            // Agregar los roles como claims
            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role.RoleName));
            }

            var token = new JwtSecurityToken(
                issuer: _configuration["JwtSettings:Issuer"],
                audience: _configuration["JwtSettings:Audience"],
                claims: claims,
                expires: DateTime.Now.AddHours(1),
                signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}