using exam_system.Common.Enums.Quiz;
using exam_system.Domain.Common;
using exam_system.Domain.Entities.Diplomas;
using exam_system.Domain.Interfaces;

namespace exam_system.Domain.Entities.Quizzes
{
    public class Quiz : BaseEntity, ISoftDeletable
    {
        public string Title { get; set; } = default!;
        public TimeSpan Duration { get; set; }
        public int PassScore { get; set; }
        public int? MaxAttempts { get; set; }
        public QuizStatus Status { get; set; } = QuizStatus.Draft;
        public string? Instructions { get; set; }


        public Guid DiplomaId { get; set; }
        public Diploma Diploma { get; set; } = default!;
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAt { get; set; }
    }
}
