using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using TicketsApp.AndreBoza.Application.Features.Tickets.Commands;
using TicketsApp.AndreBoza.Application.Features.Tickets.Queries;

namespace TicketsApp_AndreBoza.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] 
    public class TicketsController : ControllerBase
    {
        private readonly IMediator _mediator;

       
        public TicketsController(IMediator mediator)
        {
            _mediator = mediator;
        }

      
        [HttpGet]
        public async Task<IActionResult> GetAllTickets()
        {
            
            var userRole = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Role)?.Value ?? "User";
            
            var query = new GetAllTicketsQuery
            {
                UserRole = userRole
            };
            var response = await _mediator.Send(query);
            if (!response.Success)
            {
                return BadRequest(new { message = "Error al obtener tickets" });
            }

            return Ok(response.Tickets);
        }

        [HttpPost]
        public async Task<IActionResult> CreateTicket([FromBody] CreateTicketCommand command)
        {

            var response = await _mediator.Send(command);


            if (!response.Success)
            {
                return BadRequest(new { message = response.Message });
            }

            return Ok(new { message = response.Message, ticketId = response.TicketId });
        }
    }
}