using MediatR;

namespace TicketsApp.AndreBoza.Application.Features.Auth.Commands
{
    public class RegisterCommand : IRequest<RegisterCommandResponse>
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public string Email { get; set; }
        public string Role { get; set; }
    }
    
    public class RegisterCommandResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public string ErrorMessage { get; set; }
    }
}