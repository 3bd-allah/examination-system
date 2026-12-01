using exam_system.Common.Enums.Attempt;
using exam_system.Domain.Entities.Quizzes;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace exam_system.Persistence.Configurations;

internal class QuizAttemptConfiguration : IEntityTypeConfiguration<QuizAttempt>
{
    public void Configure(EntityTypeBuilder<QuizAttempt> builder)
    {
        builder.HasKey(a => a.Id);

        builder.Property(a => a.Status)
               .HasConversion(
                    s => s.ToString(),
                    s => (AttemptStatus)Enum.Parse(typeof(AttemptStatus), s)
               );

        builder.Property(a => a.Score)
               .HasColumnType("decimal(5,2)");

        builder.Property(a => a.StartedAt)
               .IsRequired();

        builder.Property(a => a.IsDeleted)
               .HasDefaultValue(false);

        builder.HasOne(a => a.Quiz)
               .WithMany()
               .HasForeignKey(a => a.QuizId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(a => a.Student)
               .WithMany(u => u.QuizAttempts)
               .HasForeignKey(a => a.StudentId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(a => a.AttemptAnswers)
               .WithOne()
               .HasForeignKey(aa => aa.AttemptId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasQueryFilter(a => !a.IsDeleted);
    }
}
