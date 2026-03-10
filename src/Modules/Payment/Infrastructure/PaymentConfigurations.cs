using FAME.Modules.Payment.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FAME.Modules.Payment.Infrastructure;

internal sealed class PaymentOrderConfiguration : IEntityTypeConfiguration<PaymentOrder>
{
    public void Configure(EntityTypeBuilder<PaymentOrder> builder)
    {
        builder.ToTable("payment_orders");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.OrderNumber).HasMaxLength(50).IsRequired();
        builder.HasIndex(x => x.OrderNumber).IsUnique();

        builder.Property(x => x.StudentId).IsRequired();
        builder.HasIndex(x => x.StudentId);

        builder.Property(x => x.PlanId).IsRequired();

        builder.Property(x => x.AmountPkr).HasPrecision(12, 2);
        builder.Property(x => x.AmountUsd).HasPrecision(12, 2);
        builder.Property(x => x.DiscountAmount).HasPrecision(12, 2);
        builder.Property(x => x.Currency).HasMaxLength(3);

        builder.Property(x => x.Gateway)
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Property(x => x.Status)
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.HasIndex(x => x.Status);

        builder.Property(x => x.GatewayTransactionId).HasMaxLength(200);
        builder.Property(x => x.GatewayResponse).HasColumnType("text");
        builder.Property(x => x.FailureReason).HasMaxLength(1000);
        builder.Property(x => x.Notes).HasMaxLength(2000);

        builder.HasOne(x => x.Coupon)
            .WithMany()
            .HasForeignKey(x => x.CouponId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}

internal sealed class CouponConfiguration : IEntityTypeConfiguration<Coupon>
{
    public void Configure(EntityTypeBuilder<Coupon> builder)
    {
        builder.ToTable("coupons");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Code).HasMaxLength(50).IsRequired();
        builder.HasIndex(x => x.Code).IsUnique();

        builder.Property(x => x.Description).HasMaxLength(500);

        builder.Property(x => x.Type)
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Property(x => x.Value).HasPrecision(12, 2);
        builder.Property(x => x.MaxDiscountAmount).HasPrecision(12, 2);

        builder.HasIndex(x => new { x.IsActive, x.ValidFrom, x.ValidUntil });
    }
}
