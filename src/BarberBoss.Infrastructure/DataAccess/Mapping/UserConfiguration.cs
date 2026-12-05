using BarberBoss.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BarberBoss.Infrastructure.DataAccess.Mapping;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder
            .ToTable("users");

        builder
            .HasKey(user => user.Id);

        builder
            .Property(user => user.Name)
            .HasColumnName("name")
            .HasColumnType("varchar(150)")
            .IsRequired();

        builder
            .Property(user => user.Email)
            .HasColumnName("email")
            .HasColumnType("varchar(255)")
            .IsRequired();

        builder
            .Property(user => user.Password)
            .HasColumnName("password")
            .HasColumnType("varchar(255)")
            .IsRequired();
        
        builder
            .Property(user => user.Role)
            .HasColumnName("role")
            .HasColumnType("varchar(50)")
            .IsRequired();
        
        builder
            .Property(user => user.CreatedAt)
            .HasColumnName("created_at")
            .HasColumnType("timestamp")
            .IsRequired();
        
        builder
            .Property(user => user.UpdatedAt)
            .HasColumnName("updated_at")
            .HasColumnType("timestamp")
            .IsRequired();

        builder
            .HasMany(user => user.Billings)
            .WithOne(billing => billing.User)
            .HasForeignKey(billing => billing.UserId);
    }
}
