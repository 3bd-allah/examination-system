using exam_system.Common.Enums.User;
using exam_system.Domain.Entities.Diplomas;
using exam_system.Domain.Entities.Quizzes;
using Microsoft.AspNetCore.Identity;

namespace exam_system.Domain.Entities.Identity
{
    public class ApplicationUser : IdentityUser<Guid>
    {

        public string FullName { get; set; } = default!;
        public string? ImageUrl { get; set; }
        public UserTypes UserType { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<DiplomaEnrollment> StudentDiplomaEnrollments { get; set; } = new HashSet<DiplomaEnrollment>();

        public ICollection<QuizAttempt> QuizAttempts { get; set; } = new HashSet<QuizAttempt>();


    }
}
