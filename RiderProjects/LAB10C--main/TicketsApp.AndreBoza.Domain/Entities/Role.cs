// 📄 Domain/Entities/Role.cs
namespace TicketsApp.AndreBoza.Domain.Entities
{
    public partial class Role
    {
        public Guid RoleId { get; set; }
        public string RoleName { get; set; } = null!;
        public DateTime? CreatedAt { get; set; }  // 👈 AGREGA ESTA LÍNEA

        public virtual ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
    }
}