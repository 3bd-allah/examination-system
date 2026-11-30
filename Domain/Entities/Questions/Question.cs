using exam_system.Domain.Common;
using exam_system.Domain.Interfaces;

namespace exam_system.Domain.Entities.Questions
{
    public class Question : BaseEntity, ISoftDeletable, IAuditable
    {
        public string QuestionText { get; set; } = null!;
        public string? Explanation { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAt { get; set; }
    }
}
