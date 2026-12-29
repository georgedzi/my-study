using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TechKnowledgeTester.Models.Entities;

namespace TechKnowledgeTester.Data.Configurations;

internal sealed class AttemptConfiguration : IEntityTypeConfiguration<Attempt>
{
    /// <summary>A test has at most one attempt in progress, and any number that have ended.</summary>
    private const string InProgressOnly = "[Status] = N'in-progress'";

    public void Configure(EntityTypeBuilder<Attempt> builder)
    {
        builder.Property(attempt => attempt.Status).HasMaxLength(ColumnLengths.EnumText);

        builder.HasIndex(attempt => attempt.TestId).IsUnique().HasFilter(InProgressOnly);

        builder.HasOne<Test>().WithMany().HasForeignKey(attempt => attempt.TestId).OnDelete(DeleteBehavior.Cascade);
    }
}
