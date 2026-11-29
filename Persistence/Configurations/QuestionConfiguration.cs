using exam_system.Domain.Entities.Questions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace exam_system.Persistence.Configurations;

internal class QuestionConfiguration : IEntityTypeConfiguration<Question>
{
    public void Configure(EntityTypeBuilder<Question> builder)
    {
        builder.HasKey(q => q.Id);

        builder.Property(q => q.QuestionText)
               .IsRequired()
               .HasMaxLength(2000);

        builder.Property(q => q.Explanation)
               .HasMaxLength(2000);

        builder.Property(q => q.IsDeleted)
               .HasDefaultValue(false);

        builder.Property(q => q.OrderIndex)
               .IsRequired();

        builder.HasOne(q => q.Quiz)
               .WithMany()
               .HasForeignKey(q => q.QuizId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasQueryFilter(q => !q.IsDeleted);
    }
}
