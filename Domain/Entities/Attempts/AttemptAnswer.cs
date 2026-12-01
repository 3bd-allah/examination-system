using exam_system.Domain.Common;
using exam_system.Domain.Entities.Options;
using exam_system.Domain.Entities.Questions;
using exam_system.Domain.Interfaces;

namespace exam_system.Domain.Entities.Attempts
{
    public class AttemptAnswer : BaseEntity, ISoftDeletable
    {
        public Guid AttemptId { get; set; }
        public Guid QuestionId { get; set; }
        public Guid? SelectedOptionId { get; set; }
        public DateTime AnsweredAt { get; set; } = DateTime.UtcNow;

        public Question Question { get; set; } = default!;
        public Option? SelectedAnswerOpation { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAt { get; set; }
    }
}
