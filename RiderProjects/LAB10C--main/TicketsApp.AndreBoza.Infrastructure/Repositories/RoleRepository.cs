using Microsoft.EntityFrameworkCore;
using TicketsApp.AndreBoza.Application.Interfaces;
using TicketsApp.AndreBoza.Domain.Entities;
using TicketsApp.AndreBoza.Infrastructure.Context;

namespace TicketsApp.AndreBoza.Infrastructure.Repositories
{
    public class RoleRepository : IRoleRepository
    {
        private readonly TicketsAppDbContext _context;

        public RoleRepository(TicketsAppDbContext context)
        {
            _context = context;
        }

        public async Task<Role?> GetRoleByNameAsync(string roleName)
        {
            return await _context.Roles
                .FirstOrDefaultAsync(r => r.RoleName == roleName); // ✅ Cambio aquí
        }
    }
}