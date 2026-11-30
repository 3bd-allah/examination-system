using exam_system.Common.Enums.Diploma;
using exam_system.Domain.Common;
using exam_system.Domain.Entities.Quizzes;
using exam_system.Domain.Interfaces;

namespace exam_system.Domain.Entities.Diplomas
{
    public class Diploma : BaseEntity, ISoftDeletable
    {

        public string Title { get; set; } = default!;
        public string? Description { get; set; }
        public DiplomaStatus Status { get; set; } = DiplomaStatus.Draft;

        public ICollection<Quiz> QuizzesQuizzes { get; set; } = new HashSet<Quiz>();
        public ICollection<DiplomaEnrollment> StudentDiplomaEnrollments { get; set; } = new HashSet<DiplomaEnrollment>();
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAt { get; set; }
    }
}
