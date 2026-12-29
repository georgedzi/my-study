using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TechKnowledgeTester.Models.Entities;

namespace TechKnowledgeTester.Data.Configurations;

internal sealed class DraftQuestionConfiguration : IEntityTypeConfiguration<DraftQuestion>
{
    public void Configure(EntityTypeBuilder<DraftQuestion> builder)
    {
        // Prompt has no limit here: one that is too long is kept, and reported as a problem to fix.
        builder.Property(draft => draft.Type).HasMaxLength(ColumnLengths.EnumText);
        builder.Property(draft => draft.Difficulty).HasMaxLength(ColumnLengths.EnumText);

        builder.ToTable(table => table.HasCheckConstraint("CK_DraftQuestions_Owner", "[ImportId] IS NOT NULL OR [RequestId] IS NOT NULL"));

        builder.HasOne<Question>().WithMany().HasForeignKey(draft => draft.DuplicateOfId).OnDelete(DeleteBehavior.SetNull);

        // Topic already reaches this table through Question, so TopicRepository deletes the drafts.
        builder.HasOne<Import>().WithMany(import => import.Drafts).HasForeignKey(draft => draft.ImportId).OnDelete(DeleteBehavior.NoAction);
        builder.HasOne<ClaudeRequest>().WithMany().HasForeignKey(draft => draft.RequestId).OnDelete(DeleteBehavior.NoAction);
        builder.HasOne(draft => draft.Source).WithMany().HasForeignKey(draft => draft.SourceId).OnDelete(DeleteBehavior.NoAction);
    }
}
