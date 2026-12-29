using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TechKnowledgeTester.Models.Entities;

namespace TechKnowledgeTester.Data.Configurations;

internal sealed class ClaudeRequestConfiguration : IEntityTypeConfiguration<ClaudeRequest>
{
    public void Configure(EntityTypeBuilder<ClaudeRequest> builder)
    {
        builder.Property(request => request.Kind).HasMaxLength(ColumnLengths.EnumText);
        builder.Property(request => request.Status).HasMaxLength(ColumnLengths.EnumText);

        builder.HasOne<Attempt>().WithMany().HasForeignKey(request => request.AttemptId).OnDelete(DeleteBehavior.Cascade);

        // Test already cascades here through Attempt, so TestRepository clears this link.
        builder.HasOne(request => request.Test).WithMany().HasForeignKey(request => request.TestId).OnDelete(DeleteBehavior.NoAction);

        // TopicRepository deletes the requests, after the drafts that belong to them.
        builder.HasOne<Topic>().WithMany().HasForeignKey(request => request.TopicId).OnDelete(DeleteBehavior.NoAction);
        builder.HasOne(request => request.Import).WithMany().HasForeignKey(request => request.ImportId).OnDelete(DeleteBehavior.NoAction);
    }
}
