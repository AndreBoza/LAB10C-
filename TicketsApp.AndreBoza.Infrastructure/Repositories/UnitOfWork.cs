using TicketsApp.AndreBoza.Application.Interfaces;
using TicketsApp.AndreBoza.Infrastructure.Context;

namespace TicketsApp.AndreBoza.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly TicketsAppDbContext _context;
        public IUserRepository Users { get; private set; }
        public ITicketRepository Tickets { get; private set; } // <-- TE FALTABA ESTA LÍNEA

        public UnitOfWork(TicketsAppDbContext context)
        {
            _context = context;
            Users = new UserRepository(_context);
            Tickets = new TicketRepository(_context); // <-- TE FALTABA ESTA LÍNEA
        }

        public async Task<int> SaveAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}