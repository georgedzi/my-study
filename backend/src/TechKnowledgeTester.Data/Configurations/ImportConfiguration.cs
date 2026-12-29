using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TechKnowledgeTester.Models.Entities;

namespace TechKnowledgeTester.Data.Configurations;

internal sealed class ImportConfiguration : IEntityTypeConfiguration<Import>
{
    public void Configure(EntityTypeBuilder<Import> builder)
    {
        builder.Property(import => import.Status).HasMaxLength(ColumnLengths.EnumText);

        builder.HasOne<Topic>().WithMany().HasForeignKey(import => import.TopicId).OnDelete(DeleteBehavior.Cascade);
    }
}
