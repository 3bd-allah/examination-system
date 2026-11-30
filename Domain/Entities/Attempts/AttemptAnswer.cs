using exam_system.Domain.Common;
using exam_system.Domain.Entities.Options;
using exam_system.Domain.Entities.Questions;

namespace exam_system.Domain.Entities.Attempts
{
    public class AttemptAnswer : BaseEntity<Guid>
    {
        public Guid AttemptId { get; set; }
        public Guid QuestionId { get; set; }
        public Guid? SelectedOptionId { get; set; }
        public DateTime AnsweredAt { get; set; } = DateTime.UtcNow;

        public Question Question { get; set; } = default!;
        public Option? SelectedAnswerOpation { get; set; }
    }
}
