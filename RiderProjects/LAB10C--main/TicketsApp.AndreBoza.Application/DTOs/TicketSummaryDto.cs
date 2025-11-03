namespace TicketsApp.AndreBoza.Application.DTOs
{
    // DTO para User: muestra solo información básica del ticket
    public class TicketSummaryDto
    {
        public string Title { get; set; }
        public string Description { get; set; }
    }
}