using exam_system.Common.Enums.Attempt;
using exam_system.Domain.Common;
using exam_system.Domain.Entities.Attempts;
using exam_system.Domain.Entities.Identity;
using exam_system.Domain.Interfaces;

namespace exam_system.Domain.Entities.Quizzes
{
    public class QuizAttempt : BaseEntity, ISoftDeletable
    {
        public Guid QuizId { get; set; }
        public Guid StudentId { get; set; } = default!;
        public AttemptStatus Status { get; set; } = AttemptStatus.InProgress;
        public DateTime StartedAt { get; set; } = DateTime.UtcNow;

        public DateTime SubmittedAt { get; set; }
        public double Score { get; set; }
        public bool IsPassed { get; set; }

        public Quiz Quiz { get; set; } = default!;
        public ApplicationUser Student { get; set; } = default!;
        public ICollection<AttemptAnswer> AttemptAnswers { get; set; } = new HashSet<AttemptAnswer>();
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAt { get; set; }
    }
}
