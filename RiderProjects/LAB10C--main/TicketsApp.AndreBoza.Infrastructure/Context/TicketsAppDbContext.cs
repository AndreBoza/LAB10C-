using System;
using Microsoft.EntityFrameworkCore;
using TicketsApp.AndreBoza.Domain.Entities;

namespace TicketsApp.AndreBoza.Infrastructure.Context
{
    public partial class TicketsAppDbContext : DbContext
    {
        public TicketsAppDbContext(DbContextOptions<TicketsAppDbContext> options)
            : base(options)
        {
        }

        // 🔹 Tablas del dominio
        public virtual DbSet<Response> Responses { get; set; }
        public virtual DbSet<Role> Roles { get; set; }
        public virtual DbSet<Ticket> Tickets { get; set; }
        public virtual DbSet<User> Users { get; set; }
        public virtual DbSet<UserRole> UserRoles { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Configuración general
            modelBuilder
                .UseCollation("utf8mb4_general_ci")
                .HasCharSet("utf8mb4");

            // 📦 Tabla: roles
            modelBuilder.Entity<Role>(entity =>
            {
                entity.HasKey(e => e.RoleId).HasName("PRIMARY");

                entity.ToTable("roles");

                entity.HasIndex(e => e.RoleName).IsUnique();

                // ✅ Cambiamos de binary(16) a Guid con conversión explícita
                entity.Property(e => e.RoleId)
                    .HasColumnName("role_id")
                    .HasColumnType("binary(16)")
                    .HasConversion(
                        v => v.ToByteArray(),
                        v => new Guid(v));

                entity.Property(e => e.RoleName)
                    .HasMaxLength(50)
                    .HasColumnName("role_name");

                entity.Property(e => e.CreatedAt)
                    .HasDefaultValueSql("current_timestamp(6)")
                    .HasColumnType("datetime(6)")
                    .HasColumnName("created_at");
            });

            // 📦 Tabla: users
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.UserId).HasName("PRIMARY");

                entity.ToTable("users");

                entity.HasIndex(e => e.Email).IsUnique();
                entity.HasIndex(e => e.Username).IsUnique();

                entity.Property(e => e.UserId)
                    .HasColumnName("user_id")
                    .HasColumnType("binary(16)")
                    .HasConversion(
                        v => v.ToByteArray(),
                        v => new Guid(v));

                entity.Property(e => e.Username)
                    .HasMaxLength(100)
                    .HasColumnName("username");

                entity.Property(e => e.Email)
                    .HasMaxLength(150)
                    .HasColumnName("email");

                entity.Property(e => e.PasswordHash)
                    .HasMaxLength(255)
                    .HasColumnName("password_hash");

                entity.Property(e => e.CreatedAt)
                    .HasDefaultValueSql("current_timestamp(6)")
                    .HasColumnType("datetime(6)")
                    .HasColumnName("created_at");
            });

            // 📦 Tabla: tickets
            modelBuilder.Entity<Ticket>(entity =>
            {
                entity.HasKey(e => e.TicketId).HasName("PRIMARY");

                entity.ToTable("tickets");

                entity.HasIndex(e => e.UserId, "user_id"); // <-- Esta línea ya estaba

                entity.Property(e => e.TicketId).HasColumnName("ticket_id");
                entity.Property(e => e.ClosedAt)
                    .HasColumnType("timestamp")
                    .HasColumnName("closed_at");
                entity.Property(e => e.CreatedAt)
                    .HasDefaultValueSql("current_timestamp()")
                    .HasColumnType("timestamp")
                    .HasColumnName("created_at");
                entity.Property(e => e.Description)
                    .HasColumnType("text")
                    .HasColumnName("description");
                entity.Property(e => e.Status)
                    .HasDefaultValueSql("'abierto'")
                    .HasColumnType("enum('abierto','en_proceso','cerrado')")
                    .HasColumnName("status");
                entity.Property(e => e.Title)
                    .HasMaxLength(255)
                    .HasColumnName("title");

                // --- ¡ESTA ES LA LÍNEA CLAVE QUE FALTABA! ---
                entity.Property(e => e.UserId).HasColumnName("user_id");
                // --- FIN DE LA CORRECCIÓN ---

                entity.HasOne(d => d.User).WithMany(p => p.Tickets)
                    .HasForeignKey(d => d.UserId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("tickets_ibfk_1");
            });

            // 📦 Tabla: responses
            modelBuilder.Entity<Response>(entity =>
            {
                entity.HasKey(e => e.ResponseId).HasName("PRIMARY");

                entity.ToTable("responses");

                entity.HasIndex(e => e.ResponderId);
                entity.HasIndex(e => e.TicketId);

                entity.Property(e => e.ResponseId)
                    .HasColumnName("response_id")
                    .HasColumnType("binary(16)")
                    .HasConversion(
                        v => v.ToByteArray(),
                        v => new Guid(v));

                entity.Property(e => e.Message)
                    .HasColumnType("text")
                    .HasColumnName("message");

                entity.Property(e => e.CreatedAt)
                    .HasDefaultValueSql("current_timestamp(6)")
                    .HasColumnType("datetime(6)")
                    .HasColumnName("created_at");

                entity.HasOne(d => d.Responder)
                    .WithMany(p => p.Responses)
                    .HasForeignKey(d => d.ResponderId)
                    .HasConstraintName("responses_ibfk_2");

                entity.HasOne(d => d.Ticket)
                    .WithMany(p => p.Responses)
                    .HasForeignKey(d => d.TicketId)
                    .HasConstraintName("responses_ibfk_1");
            });

            // 📦 Tabla: user_roles
            modelBuilder.Entity<UserRole>(entity =>
            {
                entity.HasKey(e => new { e.UserId, e.RoleId }).HasName("PRIMARY");

                entity.ToTable("user_roles");

                entity.HasIndex(e => e.RoleId);

                entity.Property(e => e.UserId)
                    .HasColumnName("user_id")
                    .HasColumnType("binary(16)")
                    .HasConversion(
                        v => v.ToByteArray(),
                        v => new Guid(v));

                entity.Property(e => e.RoleId)
                    .HasColumnName("role_id")
                    .HasColumnType("binary(16)")
                    .HasConversion(
                        v => v.ToByteArray(),
                        v => new Guid(v));

                entity.Property(e => e.AssignedAt)
                    .HasDefaultValueSql("current_timestamp(6)")
                    .HasColumnType("datetime(6)")
                    .HasColumnName("assigned_at");

                entity.HasOne(d => d.User)
                    .WithMany(p => p.UserRoles)
                    .HasForeignKey(d => d.UserId)
                    .HasConstraintName("user_roles_ibfk_1");

                entity.HasOne(d => d.Role)
                    .WithMany(p => p.UserRoles)
                    .HasForeignKey(d => d.RoleId)
                    .HasConstraintName("user_roles_ibfk_2");
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
