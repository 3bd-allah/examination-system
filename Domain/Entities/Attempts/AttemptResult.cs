using exam_system.Domain.Common;
using exam_system.Domain.Entities.Questions;
using exam_system.Domain.Entities.Quizzes;
using exam_system.Domain.Interfaces;

namespace exam_system.Domain.Entities.Attempts
{
    public class AttemptResult : BaseEntity, ISoftDeletable
    {

        public Guid AttemptId { get; set; }
        public Guid QuestionId { get; set; }

        public Guid? StudentAnswerOptionId { get; set; }
        public Guid? CorrectAnswerOptionId { get; set; }

        public bool IsCorrect { get; set; }

        public QuizAttempt QuizAttempt { get; set; } = null!;
        public Question Question { get; set; } = null!;
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAt { get; set; }
    }
}
