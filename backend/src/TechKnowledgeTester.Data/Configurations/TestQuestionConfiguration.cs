using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TechKnowledgeTester.Models.Entities;

namespace TechKnowledgeTester.Data.Configurations;

internal sealed class TestQuestionConfiguration : IEntityTypeConfiguration<TestQuestion>
{
    public void Configure(EntityTypeBuilder<TestQuestion> builder)
    {
        builder.Property(question => question.Type).HasMaxLength(ColumnLengths.EnumText);
        builder.Property(question => question.Prompt).HasMaxLength(ColumnLengths.Prompt);
        builder.Property(question => question.Difficulty).HasMaxLength(ColumnLengths.EnumText);

        builder.HasIndex(question => new { question.TestId, question.Position }).IsUnique();

        builder.HasOne<Test>().WithMany(test => test.Questions).HasForeignKey(question => question.TestId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(question => question.Question).WithMany().HasForeignKey(question => question.QuestionId).OnDelete(DeleteBehavior.SetNull);
    }
}
