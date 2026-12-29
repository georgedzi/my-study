using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TechKnowledgeTester.Models.Entities;

namespace TechKnowledgeTester.Data.Configurations;

internal sealed class QuestionConfiguration : IEntityTypeConfiguration<Question>
{
    /// <summary>A SHA-256 hash written in hexadecimal.</summary>
    private const int FingerprintLength = 64;

    public void Configure(EntityTypeBuilder<Question> builder)
    {
        builder.Property(question => question.Type).HasMaxLength(ColumnLengths.EnumText);
        builder.Property(question => question.Prompt).HasMaxLength(ColumnLengths.Prompt);
        builder.Property(question => question.Difficulty).HasMaxLength(ColumnLengths.EnumText);
        builder.Property(question => question.Fingerprint).HasMaxLength(FingerprintLength);

        builder.HasIndex(question => new { question.TopicId, question.Type });
        builder.HasIndex(question => new { question.TopicId, question.Fingerprint });

        builder.HasOne<Topic>().WithMany(topic => topic.Questions).HasForeignKey(question => question.TopicId).OnDelete(DeleteBehavior.Cascade);

        // Topic already cascades here. Sources are only deleted with their topic.
        builder.HasOne(question => question.Source).WithMany().HasForeignKey(question => question.SourceId).OnDelete(DeleteBehavior.NoAction);
    }
}
