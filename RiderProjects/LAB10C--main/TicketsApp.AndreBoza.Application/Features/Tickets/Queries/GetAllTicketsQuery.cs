using MediatR;
using TicketsApp.AndreBoza.Application.DTOs;
using System.Collections.Generic;

namespace TicketsApp.AndreBoza.Application.Features.Tickets.Queries
{
    
    public class GetAllTicketsQuery : IRequest<GetAllTicketsQueryResponse>
    {
        public string UserRole { get; set; } 
    }

   
    public class GetAllTicketsQueryResponse
    {
        public bool Success { get; set; }
        public IEnumerable<object> Tickets { get; set; } 
    }
}