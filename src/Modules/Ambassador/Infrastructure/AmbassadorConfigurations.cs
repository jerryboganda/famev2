using FAME.Modules.Ambassador.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FAME.Modules.Ambassador.Infrastructure;

internal sealed class ReferralCodeConfiguration : IEntityTypeConfiguration<ReferralCode>
{
    public void Configure(EntityTypeBuilder<ReferralCode> builder)
    {
        builder.ToTable("referral_codes");

        builder.HasKey(r => r.Id);
        builder.Property(r => r.Code).HasMaxLength(50).IsRequired();
        builder.Property(r => r.Description).HasMaxLength(500);
        builder.Property(r => r.CommissionPercentage).HasPrecision(5, 2);
        builder.Property(r => r.DiscountPercentage).HasPrecision(5, 2);
        builder.Property(r => r.Status).HasConversion<string>().HasMaxLength(20);

        builder.HasIndex(r => r.Code).IsUnique();
        builder.HasIndex(r => r.AmbassadorUserId);
        builder.HasIndex(r => r.Status);
    }
}

internal sealed class ReferralConversionConfiguration : IEntityTypeConfiguration<ReferralConversion>
{
    public void Configure(EntityTypeBuilder<ReferralConversion> builder)
    {
        builder.ToTable("referral_conversions");

        builder.HasKey(c => c.Id);
        builder.Property(c => c.ReferredUserEmail).HasMaxLength(256);
        builder.Property(c => c.OrderAmount).HasPrecision(18, 2);
        builder.Property(c => c.Status).HasConversion<string>().HasMaxLength(20);
        builder.Property(c => c.Notes).HasMaxLength(1000);

        builder.HasIndex(c => c.ReferralCodeId);
        builder.HasIndex(c => c.ReferredUserId);
        builder.HasIndex(c => c.Status);
    }
}

internal sealed class CommissionConfiguration : IEntityTypeConfiguration<Commission>
{
    public void Configure(EntityTypeBuilder<Commission> builder)
    {
        builder.ToTable("commissions");

        builder.HasKey(c => c.Id);
        builder.Property(c => c.Amount).HasPrecision(18, 2);
        builder.Property(c => c.Currency).HasMaxLength(10).IsRequired();
        builder.Property(c => c.Status).HasConversion<string>().HasMaxLength(20);
        builder.Property(c => c.PaymentReference).HasMaxLength(200);

        builder.HasIndex(c => c.AmbassadorUserId);
        builder.HasIndex(c => c.ReferralConversionId);
        builder.HasIndex(c => c.Status);
    }
}
