using MediatR;
using TicketsApp.AndreBoza.Application.Features.Auth.Commands;
using TicketsApp.AndreBoza.Application.Interfaces;
using TicketsApp.AndreBoza.Domain.Entities;

namespace TicketsApp.AndreBoza.Application.Features.Tickets.Handlers
{
    public class RegisterCommandHandler : IRequestHandler<RegisterCommand, RegisterCommandResponse>
    {
        private readonly IUnitOfWork _unitOfWork;

        public RegisterCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<RegisterCommandResponse> Handle(RegisterCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var existingUser = await _unitOfWork.Users.GetUserByUsernameAsync(request.Username);
                if (existingUser != null)
                {
                    return new RegisterCommandResponse
                    {
                        Success = false,
                        ErrorMessage = "El nombre de usuario ya existe."
                    };
                }

                var roleName = request.Role ?? "User";
                var role = await _unitOfWork.Roles.GetRoleByNameAsync(roleName);
                if (role == null)
                {
                    return new RegisterCommandResponse
                    {
                        Success = false,
                        ErrorMessage = $"El rol '{roleName}' no existe."
                    };
                }

                // 3. Crear el usuario
                var user = new User
                {
                    UserId = Guid.NewGuid(),
                    Username = request.Username,
                    Email = request.Email,
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
                    CreatedAt = DateTime.UtcNow
                };

                // 4. Asignar el rol al usuario
                var userRole = new UserRole
                {
                    UserId = user.UserId,
                    RoleId = role.RoleId,
                    AssignedAt = DateTime.UtcNow
                };

                // 5. Guardar en la base de datos
                await _unitOfWork.Users.AddUserAsync(user);
                await _unitOfWork.UserRoles.AddUserRoleAsync(userRole);
                await _unitOfWork.SaveAsync();

                return new RegisterCommandResponse
                {
                    Success = true,
                    Message = "Usuario registrado exitosamente"
                };
            }
            catch (Exception ex)
            {
                return new RegisterCommandResponse
                {
                    Success = false,
                    ErrorMessage = $"Error al registrar usuario: {ex.Message}"
                };
            }
        }
    }
}