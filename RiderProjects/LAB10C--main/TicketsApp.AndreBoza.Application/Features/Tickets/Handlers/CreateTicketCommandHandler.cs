using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;
using TicketsApp.AndreBoza.Application.Features.Tickets.Commands;
using TicketsApp.AndreBoza.Application.Interfaces;
using TicketsApp.AndreBoza.Domain.Entities;
using Microsoft.AspNetCore.Http; 
using System.Security.Claims; 
using System.Linq; 
namespace TicketsApp.AndreBoza.Application.Features.Tickets.Handlers
{
    public class CreateTicketCommandHandler : IRequestHandler<CreateTicketCommand, CreateTicketCommandResponse>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IHttpContextAccessor _httpContextAccessor; 

        
        public CreateTicketCommandHandler(IUnitOfWork unitOfWork, IHttpContextAccessor httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
            _httpContextAccessor = httpContextAccessor; 
        }

        public async Task<CreateTicketCommandResponse> Handle(CreateTicketCommand request, CancellationToken cancellationToken)
        {
            try
            {
                
                var userIdString = _httpContextAccessor.HttpContext?.User.Claims
                    .FirstOrDefault(c => c.Type == "uid")?.Value;
                
                if (string.IsNullOrEmpty(userIdString))
                {
                    return new CreateTicketCommandResponse
                    {
                        Success = false,
                        Message = "Token inválido o no contiene 'uid'."
                    };
                }
               

                var ticket = new Ticket
                {
                    TicketId = Guid.NewGuid(),
                    UserId = Guid.Parse((ReadOnlySpan<char>)userIdString!), // <-- 7. USA EL UserId DEL TOKEN
                    Title = request.Title,
                    Description = request.Description,
                    Status = "abierto",
                    CreatedAt = DateTime.UtcNow
                };

                await _unitOfWork.Tickets.AddTicketAsync(ticket);
                await _unitOfWork.SaveAsync();

                return new CreateTicketCommandResponse
                {
                    Success = true,
                    Message = "Ticket creado exitosamente",
                    TicketId = ticket.TicketId
                };
            }
            catch (Exception ex)
            {
                return new CreateTicketCommandResponse
                {
                    Success = false,
                    Message = $"Error al crear ticket: {ex.Message}"
                };
            }
        }
    }
}