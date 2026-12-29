using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TechKnowledgeTester.Models.Entities;

namespace TechKnowledgeTester.Data.Configurations;

internal sealed class TestConfiguration : IEntityTypeConfiguration<Test>
{
    private const int NameLength = 200;

    public void Configure(EntityTypeBuilder<Test> builder)
    {
        builder.Property(test => test.Name).HasMaxLength(NameLength);
        builder.Property(test => test.Origin).HasMaxLength(ColumnLengths.EnumText);

        // Topic already reaches TestQuestion through Question, so TopicRepository deletes the tests.
        builder.HasOne<Topic>().WithMany().HasForeignKey(test => test.TopicId).OnDelete(DeleteBehavior.NoAction);
    }
}
