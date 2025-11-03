// 📄 Domain/Entities/User.cs
namespace TicketsApp.AndreBoza.Domain.Entities
{
    public partial class User
    {
        public Guid UserId { get; set; }
        public string Username { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string PasswordHash { get; set; } = null!;
        public DateTime? CreatedAt { get; set; }  // 👈 AGREGA ESTA LÍNEA

        public virtual ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
        public virtual ICollection<Response> Responses { get; set; } = new List<Response>();
        public virtual ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
    }
}