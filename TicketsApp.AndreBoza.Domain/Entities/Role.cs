using System;
using System.Collections.Generic;
using TicketsApp.AndreBoza.Domain.Entities;

namespace TicketsApp.AndreBoza.Infrastructure;

public partial class Role
{
    public Guid RoleId { get; set; }

    public string RoleName { get; set; } = null!;

    public virtual ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
}
