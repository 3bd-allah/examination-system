using exam_system.Domain.Common;
using exam_system.Domain.Interfaces;

namespace exam_system.Domain.Entities.Options
{
    public class Option : BaseEntity, ISoftDeletable
    {
        public string Text { get; set; } = default!;
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAt { get; set; }
    }
}
