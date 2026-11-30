using exam_system.Domain.Common;

namespace exam_system.Domain.Entities.Options
{
    public class Option : BaseEntity<Guid>
    {
        public string Text { get; set; } = default!;   
    }
}
