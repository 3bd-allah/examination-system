using exam_system.Common.Enums.User;
using exam_system.Domain.Entities.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace exam_system.Persistence.Configurations;

internal class ApplicationUserConfiguration : IEntityTypeConfiguration<ApplicationUser>
{
    public void Configure(EntityTypeBuilder<ApplicationUser> builder)
    {
        builder.Property(u => u.FullName)
               .IsRequired()
               .HasMaxLength(200);

        builder.Property(u => u.ImageUrl)
               .HasMaxLength(500);

        builder.Property(u => u.UserType)
               .HasConversion(
                    t => t.ToString(),
                    t => (UserTypes)Enum.Parse(typeof(UserTypes), t)
               );

        builder.Property(u => u.CreatedAt)
               .IsRequired();

        builder.HasMany(u => u.StudentDiplomaEnrollments)
               .WithOne(e => e.Student)
               .HasForeignKey(e => e.StudentId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(u => u.QuizAttempts)
               .WithOne(a => a.Student)
               .HasForeignKey(a => a.StudentId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
