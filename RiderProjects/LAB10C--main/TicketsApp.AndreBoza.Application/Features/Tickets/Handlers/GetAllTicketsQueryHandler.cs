using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TicketsApp.AndreBoza.Application.DTOs;
using TicketsApp.AndreBoza.Application.Features.Tickets.Queries;
using TicketsApp.AndreBoza.Application.Interfaces;

namespace TicketsApp.AndreBoza.Application.Features.Tickets.Handlers
{
    
    public class GetAllTicketsQueryHandler : IRequestHandler<GetAllTicketsQuery, GetAllTicketsQueryResponse>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetAllTicketsQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<GetAllTicketsQueryResponse> Handle(GetAllTicketsQuery request, CancellationToken cancellationToken)
        {
            try
            {
               
                var allTickets = await _unitOfWork.Tickets.GetAllTicketsAsync();

                
                if (request.UserRole == "Admin")
                {
                    
                    var adminView = allTickets.Select(t => new TicketDetailDto
                    {
                        TicketId = t.TicketId,
                        UserId = t.UserId,
                        Title = t.Title,
                        Description = t.Description,
                        Status = t.Status,
                        CreatedAt = t.CreatedAt,
                        ClosedAt = t.ClosedAt
                    }).ToList();

                    return new GetAllTicketsQueryResponse
                    {
                        Success = true,
                        Tickets = adminView
                    };
                }
                else
                {
                    // User ve solo resumen
                    var userView = allTickets.Select(t => new TicketSummaryDto
                    {
                        Title = t.Title,
                        Description = t.Description
                    }).ToList();

                    return new GetAllTicketsQueryResponse
                    {
                        Success = true,
                        Tickets = userView
                    };
                }
            }
            catch (Exception ex)
            {
                return new GetAllTicketsQueryResponse
                {
                    Success = false,
                    Tickets = new List<object>()
                };
            }
        }
    }
}