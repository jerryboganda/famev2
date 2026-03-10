using FAME.Modules.Content.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FAME.Modules.Content.Infrastructure;

public sealed class CmsPageConfiguration : IEntityTypeConfiguration<CmsPage>
{
    public void Configure(EntityTypeBuilder<CmsPage> builder)
    {
        builder.ToTable("cms_pages");
        builder.HasKey(p => p.Id);

        builder.Property(p => p.Title).HasMaxLength(500).IsRequired();
        builder.Property(p => p.Slug).HasMaxLength(500).IsRequired();
        builder.Property(p => p.Body).HasColumnType("text").IsRequired();
        builder.Property(p => p.MetaDescription).HasMaxLength(500);
        builder.Property(p => p.Status).HasConversion<string>().HasMaxLength(50);

        builder.HasIndex(p => p.Slug).IsUnique();
        builder.HasIndex(p => p.Status);
    }
}

public sealed class BlogPostConfiguration : IEntityTypeConfiguration<BlogPost>
{
    public void Configure(EntityTypeBuilder<BlogPost> builder)
    {
        builder.ToTable("blog_posts");
        builder.HasKey(b => b.Id);

        builder.Property(b => b.Title).HasMaxLength(500).IsRequired();
        builder.Property(b => b.Slug).HasMaxLength(500).IsRequired();
        builder.Property(b => b.Excerpt).HasMaxLength(1000).IsRequired();
        builder.Property(b => b.Body).HasColumnType("text").IsRequired();
        builder.Property(b => b.FeaturedImageUrl).HasMaxLength(1000);
        builder.Property(b => b.MetaDescription).HasMaxLength(500);
        builder.Property(b => b.Status).HasConversion<string>().HasMaxLength(50);
        builder.Property(b => b.AuthorName).HasMaxLength(300);
        builder.Property(b => b.Tags).HasMaxLength(1000);

        builder.HasIndex(b => b.Slug).IsUnique();
        builder.HasIndex(b => b.Status);
        builder.HasIndex(b => b.AuthorId);
    }
}

public sealed class FaqConfiguration : IEntityTypeConfiguration<Faq>
{
    public void Configure(EntityTypeBuilder<Faq> builder)
    {
        builder.ToTable("faqs");
        builder.HasKey(f => f.Id);

        builder.Property(f => f.Question).HasMaxLength(1000).IsRequired();
        builder.Property(f => f.Answer).HasColumnType("text").IsRequired();
        builder.Property(f => f.Category).HasMaxLength(200).IsRequired();

        builder.HasIndex(f => f.Category);
        builder.HasIndex(f => f.IsPublished);
    }
}
