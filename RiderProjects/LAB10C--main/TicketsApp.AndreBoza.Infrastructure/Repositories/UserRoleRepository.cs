using Microsoft.EntityFrameworkCore;
using TicketsApp.AndreBoza.Application.Interfaces;
using TicketsApp.AndreBoza.Domain.Entities;
using TicketsApp.AndreBoza.Infrastructure.Context;

namespace TicketsApp.AndreBoza.Infrastructure.Repositories
{
    public class UserRoleRepository : IUserRoleRepository
    {
        private readonly TicketsAppDbContext _context;

        public UserRoleRepository(TicketsAppDbContext context)
        {
            _context = context;
        }

        public async Task AddUserRoleAsync(UserRole userRole)
        {
            await _context.UserRoles.AddAsync(userRole);
        }

        public async Task<IEnumerable<Role>> GetRolesForUserAsync(Guid userId)
        {
            return await _context.UserRoles
                .Where(ur => ur.UserId == userId)
                .Include(ur => ur.Role)
                .Select(ur => ur.Role)
                .ToListAsync();
        }
    }
}