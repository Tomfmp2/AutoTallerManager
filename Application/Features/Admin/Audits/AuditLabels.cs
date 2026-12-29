using Domain.Entities;

namespace Application.Features.Admin.Audits;

/// <summary>Nombres con los que se muestra el historial. Lo que no está aquí sale con su nombre interno.</summary>
internal static class AuditLabels
{
    private static readonly Dictionary<string, string> Entities = new()
    {
        [nameof(ServiceOrder)] = "Orden",
        [nameof(ServiceOrderPart)] = "Repuesto de una orden",
        [nameof(ServiceOrderReport)] = "Informe",
        [nameof(ServiceOrderReportPart)] = "Repuesto de un informe",
        [nameof(Invoice)] = "Factura",
        [nameof(InvoiceDetail)] = "Concepto de factura",
        [nameof(Part)] = "Repuesto",
        [nameof(Vehicle)] = "Vehículo",
        [nameof(VehicleOwnerHistory)] = "Dueño de un vehículo",
        [nameof(Customer)] = "Cliente",
        [nameof(User)] = "Cuenta",
        [nameof(UserRole)] = "Rol de una cuenta",
        [nameof(Person)] = "Persona",
        [nameof(PersonEmail)] = "Correo",
        [nameof(EmailDomain)] = "Dominio de correo"
    };

    private static readonly Dictionary<string, string> Fields = new()
    {
        [nameof(ServiceOrder.OrderStatusId)] = "Estado",
        [nameof(ServiceOrder.MechanicId)] = "Mecánico",
        [nameof(ServiceOrder.ReceptionistId)] = "Recepción",
        [nameof(ServiceOrder.ServiceTypeId)] = "Servicio",
        [nameof(ServiceOrder.VehicleId)] = "Vehículo",
        [nameof(ServiceOrder.EntryDate)] = "Ingreso",
        [nameof(ServiceOrder.ScheduledDate)] = "Cita",
        [nameof(ServiceOrder.EstimatedDeliveryDate)] = "Entrega estimada",
        [nameof(ServiceOrder.ActualStartDate)] = "Inicio del trabajo",
        [nameof(ServiceOrder.ActualDeliveryDate)] = "Entrega",
        [nameof(ServiceOrder.WorkPerformed)] = "Trabajo",
        [nameof(ServiceOrder.Observations)] = "Observaciones",
        [nameof(ServiceOrderReport.ServiceOrderId)] = "Orden",
        [nameof(ServiceOrderReport.ReportText)] = "Texto",
        [nameof(ServiceOrderReport.IsDiagnostic)] = "Es diagnóstico",
        [nameof(ServiceOrderReport.EstimatedHours)] = "Horas estimadas",
        [nameof(ServiceOrderPart.PartId)] = "Repuesto",
        [nameof(ServiceOrderPart.Quantity)] = "Cantidad",
        [nameof(ServiceOrderPart.AppliedUnitPrice)] = "Precio aplicado",
        [nameof(Invoice.InvoiceNumber)] = "Número",
        [nameof(Invoice.InvoiceDate)] = "Fecha",
        [nameof(Invoice.PaymentStatus)] = "Estado del pago",
        [nameof(Invoice.PaymentMethodId)] = "Método de pago",
        [nameof(Invoice.LaborCost)] = "Mano de obra",
        [nameof(Invoice.Subtotal)] = "Subtotal",
        [nameof(Invoice.Taxes)] = "IVA",
        [nameof(Invoice.Total)] = "Total",
        [nameof(InvoiceDetail.InvoiceId)] = "Factura",
        [nameof(InvoiceDetail.Concept)] = "Concepto",
        [nameof(Part.Code)] = "Código",
        [nameof(Part.Description)] = "Descripción",
        [nameof(Part.PartBrand)] = "Marca",
        [nameof(Part.PartCategoryId)] = "Categoría",
        [nameof(Part.StorageLocation)] = "Ubicación",
        [nameof(Part.Stock)] = "Existencias",
        [nameof(Part.MinimumStock)] = "Mínimo",
        [nameof(Part.UnitPrice)] = "Precio",
        [nameof(Vehicle.LicensePlate)] = "Placa",
        [nameof(Vehicle.ModelId)] = "Modelo",
        [nameof(Vehicle.ColorId)] = "Color",
        [nameof(Vehicle.Year)] = "Año",
        [nameof(Vehicle.Mileage)] = "Kilometraje",
        [nameof(Vehicle.Notes)] = "Notas",
        [nameof(VehicleOwnerHistory.CustomerId)] = "Cliente",
        [nameof(VehicleOwnerHistory.StartDate)] = "Desde",
        [nameof(Customer.AddressStreet)] = "Dirección",
        [nameof(Customer.AddressCity)] = "Ciudad",
        [nameof(Person.FirstName)] = "Nombre",
        [nameof(Person.LastName)] = "Apellido",
        [nameof(Person.Phone)] = "Teléfono",
        [nameof(Person.DateOfBirth)] = "Nacimiento",
        [nameof(UserRole.UserId)] = "Cuenta",
        [nameof(UserRole.RoleId)] = "Rol",
        [nameof(PersonEmail.PersonId)] = "Persona",
        [nameof(PersonEmail.EmailUser)] = "Usuario del correo",
        [nameof(PersonEmail.EmailDomainId)] = "Dominio",
        [nameof(PersonEmail.IsPrimary)] = "Principal",
        [nameof(PersonEmail.IsVerified)] = "Verificado",
        [nameof(User.IsActive)] = "Activo"
    };

    public static string Entity(string name) => Entities.GetValueOrDefault(name, name);

    public static string Field(string name) => Fields.GetValueOrDefault(name, name);
}
