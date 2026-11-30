using exam_system.Domain.Common;
using exam_system.Domain.Entities.Identity;
using exam_system.Domain.Interfaces;

namespace exam_system.Domain.Entities.Diplomas
{
    public class DiplomaEnrollment : BaseEntity, ISoftDeletable
    {
        public Guid StudentId { get; set; } = default!;
        public ApplicationUser Student { get; set; } = default!;
        public Guid DiplomaId { get; set; }

        public Diploma Diploma { get; set; } = default!;

        public DateTime EnrolledAt { get; set; } = DateTime.UtcNow;
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAt { get; set; }
    }
}
