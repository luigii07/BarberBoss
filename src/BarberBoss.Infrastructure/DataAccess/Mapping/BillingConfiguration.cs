using BarberBoss.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BarberBoss.Infrastructure.DataAccess.Mapping;

public class BillingConfiguration : IEntityTypeConfiguration<Billing>
{
    public void Configure(EntityTypeBuilder<Billing> builder)
    {
        builder
            .ToTable("billings");

        builder
            .HasKey(billing => billing.Id);

        builder
            .Property(billing => billing.Date)
            .HasColumnName("data")
            .HasColumnType("date")
            .IsRequired();

        builder
            .Property(billing => billing.BarberName)
            .HasColumnName("barber_name")
            .HasColumnType("varchar(150)")
            .IsRequired();

        builder
            .Property(billing => billing.ClientName)
            .HasColumnName("client_name")
            .IsRequired();

        builder
            .Property(billing => billing.ServiceName)
            .HasColumnName("service_name")
            .HasColumnType("varchar(150)")
            .IsRequired();

        builder
            .Property(billing => billing.Amount)
            .HasColumnName("amount")
            .HasColumnType("decimal(10,2)")
            .IsRequired();

        builder
            .Property(billing => billing.PaymentMethod)
            .HasColumnName("payment_method")
            .HasColumnType("int")
            .IsRequired();

        builder
            .Property(billing => billing.Status)
            .HasColumnName("status")
            .HasColumnType("int")
            .IsRequired();

        builder
            .Property(billing => billing.Notes)
            .HasColumnName("notes")
            .HasColumnType("varchar(500)");

        builder
            .Property(billing => billing.CreatedAt)
            .HasColumnName("created_at")
            .HasColumnType("timestamp")
            .IsRequired();

        builder
            .Property(billing => billing.UpdatedAt)
            .HasColumnName("updated_at")
            .HasColumnType("timestamp")
            .IsRequired();

        builder
            .Property(billing => billing.UserId)
            .HasColumnName("user_id")
            .HasColumnType("char(36)")
            .IsRequired();

        builder
            .HasOne(billing => billing.User)
            .WithMany(user => user.Billings)
            .HasForeignKey(billing => billing.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
