// using TicketsApp.AndreBoza.Infrastructure; // <-- ¡ERROR! Esta línea se elimina.
using TicketsApp.AndreBoza.Domain.Entities;

namespace TicketsApp.AndreBoza.Application.Interfaces
{
    // IUnitOfWork ahora expone todos los repositorios que tu app necesita.
    public interface IUnitOfWork : IDisposable
    {
        IUserRepository Users { get; }
        ITicketRepository Tickets { get; }
        // Aquí agregarías IRoleRepository, IResponseRepository, etc.

        Task<int> SaveAsync();
    }

    // IUserRepository ahora está más completo (CRUD)
    public interface IUserRepository
    {
        Task<User> GetUserByIdAsync(Guid userId);
        Task<User> GetUserByUsernameAsync(string username);
        Task AddUserAsync(User user);
        void UpdateUser(User user); // 'Update' y 'Delete' usualmente no son async
        void DeleteUser(User user);
    }

    // Interfaz para tus Tickets (basado en nuestro paso anterior)
    public interface ITicketRepository
    {
        Task<Ticket> GetTicketByIdAsync(Guid ticketId);
        Task<IEnumerable<Ticket>> GetAllTicketsAsync();
        Task AddTicketAsync(Ticket ticket);
        void UpdateTicket(Ticket ticket);
        void DeleteTicket(Ticket ticket);
    }
}