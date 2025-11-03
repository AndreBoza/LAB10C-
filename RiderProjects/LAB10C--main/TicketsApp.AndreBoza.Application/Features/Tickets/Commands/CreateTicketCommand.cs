using MediatR;
using System;

namespace TicketsApp.AndreBoza.Application.Features.Tickets.Commands
{

    public class CreateTicketCommand : IRequest<CreateTicketCommandResponse>
    {
        public string Title { get; set; }
        public string Description { get; set; }
    }

  
    public class CreateTicketCommandResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public Guid TicketId { get; set; }
    }
}