using MediatR;

namespace TicketsApp.AndreBoza.Application.Features.Auth.Commands
{
    public class LoginCommand : IRequest<LoginCommandResponse>
    {
        public string Username { get; set; }
        public string Password { get; set; }
    }
    
    public class LoginCommandResponse
    {
        public bool Success { get; set; }
        public string Token { get; set; }
        public string ErrorMessage { get; set; }
    }
}