using exam_system.Domain.Entities.Attempts;
using exam_system.Domain.Entities.Options;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace exam_system.Persistence.Configurations;

internal class AttemptResultConfiguration : IEntityTypeConfiguration<AttemptResult>
{
    public void Configure(EntityTypeBuilder<AttemptResult> builder)
    {
        builder.HasKey(r => r.Id);

        builder.Property(r => r.IsDeleted)
               .HasDefaultValue(false);

        builder.HasOne(r => r.QuizAttempt)
               .WithMany()
               .HasForeignKey(r => r.AttemptId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(r => r.Question)
               .WithMany()
               .HasForeignKey(r => r.QuestionId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Option>()
               .WithMany()
               .HasForeignKey(r => r.StudentAnswerOptionId)
               .IsRequired(false)
               .OnDelete(DeleteBehavior.NoAction);

        builder.HasOne<Option>()
               .WithMany()
               .HasForeignKey(r => r.CorrectAnswerOptionId)
               .IsRequired(false)
               .OnDelete(DeleteBehavior.NoAction);

        builder.HasQueryFilter(r => !r.IsDeleted);
    }
}
