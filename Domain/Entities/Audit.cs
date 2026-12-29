using Domain.Common;

namespace Domain.Entities;

public class Audit : BaseEntity
{
    /// <summary>Es null cuando el cambio lo hizo el propio sistema o alguien sin sesión, como en el registro.</summary>
    public int? UserId { get; set; }
    public int AuditActionTypeId { get; set; }
    public string AffectedEntity { get; set; } = string.Empty;
    public int AffectedRecordId { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    public string? Description { get; set; }
    public string? PreviousValues { get; set; }
    public string? NewValues { get; set; }

    // Navegacion
    public User? User { get; set; }
    public AuditActionType? AuditActionType { get; set; }
}