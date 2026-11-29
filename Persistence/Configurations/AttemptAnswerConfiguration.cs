using exam_system.Domain.Entities.Attempts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace exam_system.Persistence.Configurations;

internal class AttemptAnswerConfiguration : IEntityTypeConfiguration<AttemptAnswer>
{
    public void Configure(EntityTypeBuilder<AttemptAnswer> builder)
    {
        builder.HasKey(a => a.Id);

        builder.Property(a => a.AnsweredAt)
               .IsRequired();

        builder.Property(a => a.IsDeleted)
               .HasDefaultValue(false);

        builder.HasOne<exam_system.Domain.Entities.Quizzes.QuizAttempt>()
               .WithMany(a => a.AttemptAnswers)
               .HasForeignKey(a => a.AttemptId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(a => a.Question)
               .WithMany()
               .HasForeignKey(a => a.QuestionId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(a => a.SelectedAnswerOpation)
               .WithMany()
               .HasForeignKey(a => a.SelectedOptionId)
               .IsRequired(false)
               .OnDelete(DeleteBehavior.SetNull);

        builder.HasIndex(a => new { a.AttemptId, a.QuestionId })
               .IsUnique();

        builder.HasQueryFilter(a => !a.IsDeleted);
    }
}
