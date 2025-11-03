using Microsoft.EntityFrameworkCore;
using TicketsApp.AndreBoza.Application.Interfaces;
using TicketsApp.AndreBoza.Domain.Entities;
using TicketsApp.AndreBoza.Infrastructure.Context;

namespace TicketsApp.AndreBoza.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly TicketsAppDbContext _context;
        public UserRepository(TicketsAppDbContext context) { _context = context; }

        public async Task<User?> GetUserByIdAsync(Guid userId)
        {
            return await _context.Users.FindAsync(userId);
        }

        public async Task<User> GetUserByUsernameAsync(string username)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.Username == username);
        }

        public async Task AddUserAsync(User user)
        {
            await _context.Users.AddAsync(user);
        }
        
        // --- MÉTODOS CORREGIDOS/AÑADIDOS ---

        // 'Update' y 'Delete' usualmente no son 'async' en el repositorio.
        // Solo marcan el estado de la entidad para que el UnitOfWork
        // pueda guardarlos con 'SaveAsync()'.
        
        public void UpdateUser(User user)
        {
            _context.Users.Update(user);
        }

        public void DeleteUser(User user)
        {
            _context.Users.Remove(user);
        }
        
        // --- FIN DE LA CORRECCIÓN ---
    }
}