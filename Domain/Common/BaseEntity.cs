namespace exam_system.Domain.Common;

public abstract class BaseEntity 
{
    public Guid Id { get; private set; }

    protected BaseEntity()
    {
        Id = Guid.CreateVersion7();
    }

}
