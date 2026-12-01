using Domain.Entities.Payments;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Data.Configs;

public class PaymentConfig : IEntityTypeConfiguration<Payment>
{
    public void Configure(EntityTypeBuilder<Payment> builder)
    {
        builder.ToTable("payments");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.CustomerId).IsRequired();
        builder.Property(x => x.OrderId).IsRequired();
        builder.Property(x => x.Method).IsRequired();
        builder.Property(x => x.Network);
        builder.Property(x => x.PayerPhone).HasMaxLength(20);
        builder.Property(x => x.AmountPesewas).IsRequired();
        builder.Property(x => x.ProviderReference).HasMaxLength(100);
        builder.Property(x => x.Status).IsRequired();

        builder.HasIndex(x => x.ProviderReference).IsUnique();

        builder.HasOne(x => x.Customer)
            .WithMany(x => x.Payments)
            .HasForeignKey(x => x.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Order)
            .WithMany(x => x.Payments)
            .HasForeignKey(x => x.OrderId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(x => x.CreatedOn).IsRequired();
        builder.Property(x => x.ModifiedOn);
    }
}
