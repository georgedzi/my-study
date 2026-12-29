using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TechKnowledgeTester.Models.Entities;

namespace TechKnowledgeTester.Data.Configurations;

internal sealed class TopicConfiguration : IEntityTypeConfiguration<Topic>
{
    private const int NameLength = 100;
    private const int DescriptionLength = 1000;

    public void Configure(EntityTypeBuilder<Topic> builder)
    {
        builder.Property(topic => topic.Name).HasMaxLength(NameLength);
        builder.Property(topic => topic.NameKey).HasMaxLength(NameLength);
        builder.Property(topic => topic.Description).HasMaxLength(DescriptionLength);

        builder.HasIndex(topic => topic.NameKey).IsUnique();
    }
}
