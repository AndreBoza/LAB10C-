using Microsoft.AspNetCore.Mvc;
using TicketsApp.AndreBoza.Application.Interfaces;
using Microsoft.AspNetCore.Authorization; // <-- ¡MUY IMPORTANTE para la seguridad!
using System.Security.Claims; // <-- ¡MUY IMPORTANTE para leer el token!
using TicketsApp.AndreBoza.Application.DTOs; // <-- El DTO que creaste
using TicketsApp.AndreBoza.Domain.Entities; // <-- Tu entidad Ticket

namespace TicketsApp_AndreBoza.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] // <-- ¡ESTO PROTEGE TODO EL CONTROLADOR CON UN CANDADO!
    public class TicketsController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public TicketsController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // GET: api/Tickets
        [HttpGet]
        public async Task<IActionResult> GetAllTickets()
        {
            var tickets = await _unitOfWork.Tickets.GetAllTicketsAsync();
            return Ok(tickets);
        }

        // POST: api/Tickets
        [HttpPost]
        public async Task<IActionResult> CreateTicket(CreateTicketDto createTicketDto)
        {
            // Obtenemos el UserId (el Guid) del token JWT que el usuario envió
            var userIdString = User.FindFirstValue("uid"); 
            if (string.IsNullOrEmpty(userIdString))
            {
                return Unauthorized("Token inválido o no contiene 'uid'.");
            }
            
            var ticket = new Ticket
            {
                TicketId = Guid.NewGuid(),
                UserId = Guid.Parse(userIdString), // Asignamos el ticket al usuario logueado
                Title = createTicketDto.Title,
                Description = createTicketDto.Description,
                Status = "abierto", // Tu BD tiene este campo
                CreatedAt = DateTime.UtcNow
            };
            
            await _unitOfWork.Tickets.AddTicketAsync(ticket);
            await _unitOfWork.SaveAsync();
            
            return Ok(new { message = "Ticket creado exitosamente" });
        }
    }
}