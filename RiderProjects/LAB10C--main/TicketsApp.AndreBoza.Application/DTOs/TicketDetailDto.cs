using System;

namespace TicketsApp.AndreBoza.Application.DTOs
{
    // DTO para Admin: muestra TODOS los detalles del ticket
    public class TicketDetailDto
    {
        public Guid TicketId { get; set; }
        public Guid UserId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? ClosedAt { get; set; }
    }
}