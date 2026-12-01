using exam_system.Domain.Common;
using exam_system.Domain.Interfaces;

namespace exam_system.Domain.Entities.Identity;

public class OtpCode : BaseEntity, IAuditable, ISoftDeletable
{
    public Guid UserId { get; set; }
    public string Email { get; set; } = string.Empty;
    public string CodeHash { get; set; } = string.Empty;

    public bool IsUsed { get; set; }
    public bool IsResend{ get; set; }
    
    public int AttemptCount { get; set; }
    public DateTime ExpiresAt { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime? DeletedAt { get; set;}
}
