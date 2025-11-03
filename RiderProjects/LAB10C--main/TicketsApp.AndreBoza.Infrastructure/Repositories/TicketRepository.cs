using Microsoft.EntityFrameworkCore;
using TicketsApp.AndreBoza.Application.Interfaces;
using TicketsApp.AndreBoza.Domain.Entities;
using TicketsApp.AndreBoza.Infrastructure.Context;

namespace TicketsApp.AndreBoza.Infrastructure.Repositories
{
    public class TicketRepository : ITicketRepository
    {
        private readonly TicketsAppDbContext _context;
        public TicketRepository(TicketsAppDbContext context) { _context = context; }

        public async Task<IEnumerable<Ticket>> GetAllTicketsAsync()
        {
            return await _context.Tickets.ToListAsync();
        }

        public async Task AddTicketAsync(Ticket ticket)
        {
            await _context.Tickets.AddAsync(ticket);
        }

        // --- MÉTODOS CORREGIDOS/AÑADIDOS ---

        public async Task<Ticket> GetTicketByIdAsync(Guid ticketId)
        {
            // FindAsync es la forma más eficiente de buscar por Primary Key
            return await _context.Tickets.FindAsync(ticketId);
        }

        public void UpdateTicket(Ticket ticket)
        {
            // Marca la entidad como 'Modified'
            _context.Tickets.Update(ticket);
        }

        public void DeleteTicket(Ticket ticket)
        {
            // Marca la entidad como 'Deleted'
            _context.Tickets.Remove(ticket);
        }

        // --- FIN DE LA CORRECCIÓN ---
    }
}