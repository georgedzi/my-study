using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TechKnowledgeTester.Models.Entities;

namespace TechKnowledgeTester.Data.Configurations;

internal sealed class AttemptAnswerConfiguration : IEntityTypeConfiguration<AttemptAnswer>
{
    public void Configure(EntityTypeBuilder<AttemptAnswer> builder)
    {
        builder.Property(answer => answer.GradedBy).HasMaxLength(ColumnLengths.EnumText);

        builder.HasIndex(answer => new { answer.AttemptId, answer.TestQuestionId }).IsUnique();

        builder.HasOne<Attempt>().WithMany(attempt => attempt.Answers).HasForeignKey(answer => answer.AttemptId).OnDelete(DeleteBehavior.Cascade);

        // Test already cascades here through Attempt.
        builder.HasOne<TestQuestion>().WithMany().HasForeignKey(answer => answer.TestQuestionId).OnDelete(DeleteBehavior.NoAction);
    }
}
