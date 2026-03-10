using FAME.Modules.Identity.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FAME.Modules.Identity.Infrastructure;

public sealed class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
{
    public void Configure(EntityTypeBuilder<RefreshToken> builder)
    {
        builder.ToTable("refresh_tokens");

        builder.HasKey(r => r.Id);

        builder.HasIndex(r => r.Token)
            .IsUnique();

        builder.HasIndex(r => r.UserId);

        builder.HasIndex(r => new { r.UserId, r.Token });

        builder.Property(r => r.Token)
            .HasMaxLength(256)
            .IsRequired();

        builder.Property(r => r.CreatedByIp)
            .HasMaxLength(45);

        builder.Property(r => r.RevokedByIp)
            .HasMaxLength(45);

        builder.Property(r => r.ReplacedByToken)
            .HasMaxLength(256);

        builder.Property(r => r.RevokeReason)
            .HasMaxLength(256);
    }
}
