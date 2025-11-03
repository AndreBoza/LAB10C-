using TicketsApp.AndreBoza.Application.Interfaces;
using TicketsApp.AndreBoza.Infrastructure.Context;

namespace TicketsApp.AndreBoza.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly TicketsAppDbContext _context;

        public IUserRepository Users { get; }
        public ITicketRepository Tickets { get; }
        public IRoleRepository Roles { get; }
        public IUserRoleRepository UserRoles { get; }

        public UnitOfWork(
            TicketsAppDbContext context,
            IUserRepository users,
            ITicketRepository tickets,
            IRoleRepository roles,
            IUserRoleRepository userRoles)
        {
            _context = context;
            Users = users;
            Tickets = tickets;
            Roles = roles;
            UserRoles = userRoles;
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