using Domain.Common;

namespace Domain.Entities;

public class PersonEmail : BaseEntity
{
    public int PersonId { get; set; }
    public int EmailDomainId { get; set; }
    public string EmailUser {  get; set; } = string.Empty;
    public bool IsPrimary { get; set; } = false;
    /// <summary>Consta de quién es: lo confirmó Google o la cuenta la creó un administrador. Ni el registro público ni recepción lo comprueban.</summary>
    public bool IsVerified { get; set; }

    // Navegacion 

    public Person? Person { get; set; }
    public EmailDomain? EmailDomain { get; set; }
}
