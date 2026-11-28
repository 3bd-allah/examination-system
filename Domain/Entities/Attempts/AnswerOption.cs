using exam_system.Domain.Common;
using exam_system.Domain.Entities.Questions;

namespace exam_system.Domain.Entities.Attempts
{
    public class AnswerOption : BaseEntity<Guid>
    {

        public string Text { get; set; } = default!;
        public bool IsCorrect { get; set; }
        public Guid QuestionId { get; set; } = default!; // FK
        public Question Question { get; set; } = default!; // NP
    }
}
