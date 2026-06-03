namespace Domain.Entities;

public class UserSpecialty
{
    public int UserId { get; set; }
    public int MechanicSpecialtyId { get; set; }

    // Navegación
    public User? User { get; set; }
    public MechanicSpecialty? MechanicSpecialty { get; set; }
}
