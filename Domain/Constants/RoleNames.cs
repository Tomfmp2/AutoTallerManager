namespace Domain.Constants;

public static class RoleNames
{
    public const string Admin = "Admin";
    public const string Mechanic = "Mecanico";
    public const string Receptionist = "Recepcionista";
    public const string Accountant = "Contador";
    public const string Customer = "Cliente";

    // Combinaciones para los atributos [Authorize(Roles = ...)]
    public const string FrontDesk = Admin + "," + Receptionist;
    public const string Staff = Admin + "," + Receptionist + "," + Mechanic;
    public const string Billing = Admin + "," + Receptionist + "," + Accountant;
}
