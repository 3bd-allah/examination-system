using exam_system.Domain.Common;
using exam_system.Domain.Entities.Questions;
using exam_system.Domain.Entities.Quizzes;

namespace exam_system.Domain.Entities.Attempts
{
    public class AttemptResult : BaseEntity<Guid>
    {

        public Guid AttemptId { get; set; }
        public Guid QuestionId { get; set; }

        public Guid? StudentAnswerOptionId { get; set; }
        public Guid? CorrectAnswerOptionId { get; set; }

        public bool IsCorrect { get; set; }

        public QuizAttempt QuizAttempt { get; set; } = null!;
        public Question Question { get; set; } = null!;
    }
}
