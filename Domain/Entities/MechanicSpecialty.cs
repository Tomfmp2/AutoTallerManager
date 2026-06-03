using Domain.Common;
using System.Collections.Generic;

namespace Domain.Entities;

public class MechanicSpecialty : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;

    // Navegación
    public ICollection<UserSpecialty> UserSpecialties { get; set; } = new List<UserSpecialty>();
}
