using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TechKnowledgeTester.Models.Entities;

namespace TechKnowledgeTester.Data.Configurations;

internal sealed class SourceConfiguration : IEntityTypeConfiguration<Source>
{
    public void Configure(EntityTypeBuilder<Source> builder)
    {
        builder.Property(source => source.Kind).HasMaxLength(ColumnLengths.EnumText);
        builder.Property(source => source.Status).HasMaxLength(ColumnLengths.EnumText);

        builder.HasOne<Topic>().WithMany(topic => topic.Sources).HasForeignKey(source => source.TopicId).OnDelete(DeleteBehavior.Cascade);

        // Topic already cascades here. Imports are only deleted with their topic.
        builder.HasOne<Import>().WithMany(import => import.Sources).HasForeignKey(source => source.ImportId).OnDelete(DeleteBehavior.NoAction);
    }
}
