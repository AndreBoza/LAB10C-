using TicketsApp.AndreBoza.Domain.Entities;

namespace TicketsApp.AndreBoza.Application.Interfaces
{
    // 🔹 Define los contratos de repositorios y unidad de trabajo
    public interface IUnitOfWork : IDisposable
    {
        IUserRepository Users { get; }
        ITicketRepository Tickets { get; }
        IRoleRepository Roles { get; }
        IUserRoleRepository UserRoles { get; }

        Task<int> SaveAsync();
    }

    // 🔹 Repositorio de Usuarios
    public interface IUserRepository
    {
        Task<User> GetUserByIdAsync(Guid userId);
        Task<User> GetUserByUsernameAsync(string username);
        Task AddUserAsync(User user);
        void UpdateUser(User user);
        void DeleteUser(User user);
    }

    // 🔹 Repositorio de Tickets
    public interface ITicketRepository
    {
        Task<Ticket> GetTicketByIdAsync(Guid ticketId);
        Task<IEnumerable<Ticket>> GetAllTicketsAsync();
        Task AddTicketAsync(Ticket ticket);
        void UpdateTicket(Ticket ticket);
        void DeleteTicket(Ticket ticket);
    }

    // 🔹 Repositorio de Roles
    public interface IRoleRepository
    {
        Task<Role> GetRoleByNameAsync(string roleName);
    }

    // 🔹 Repositorio de relación Usuario-Rol
    public interface IUserRoleRepository
    {
        Task AddUserRoleAsync(UserRole userRole);
        Task<IEnumerable<Role>> GetRolesForUserAsync(Guid userId);
    }
}