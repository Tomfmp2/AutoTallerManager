using Application.Abstractions;
using Domain.Constants;
using Domain.Entities;
using Domain.Rules;
using Infrastructure.Data.Context;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data.Seed;

/// <summary>
/// Un taller en marcha para probar la aplicación: una cuenta por rol, órdenes en cada estado y un año de historia.
/// Las personas y las placas son inventadas. No se debe activar en un taller real: las contraseñas son públicas.
/// </summary>
internal class DemoData
{
    public const string Password = "Taller2026*";

    private const string StaffDomain = "autotallermanager.com";
    private const string CustomerDomain = "example.com";
    private const int PastOrders = 26;

    private readonly AutoTallerDbContext _db;
    private readonly string _passwordHash;

    private Dictionary<string, Role> _roles = [];
    private Dictionary<string, EmailDomain> _domains = [];
    private Dictionary<string, OrderStatus> _statuses = [];
    private Dictionary<string, ServiceType> _services = [];
    private Dictionary<string, Part> _parts = [];
    private Dictionary<string, MechanicSpecialty> _specialties = [];
    private Dictionary<string, VehicleModel> _models = [];
    private Dictionary<string, VehicleColor> _colors = [];
    private List<PaymentMethod> _paymentMethods = [];

    public DemoData(AutoTallerDbContext db, IPasswordHasher passwordHasher)
    {
        _db = db;
        _passwordHash = passwordHasher.Hash(Password);
    }

    public async Task SeedAsync()
    {
        if (await _db.Customers.IgnoreQueryFilters().AnyAsync())
            return;
        await LoadCatalogsAsync();

        // Personal
        var chief = Account("Andrés", "Salazar", "jefe", StaffDomain, "3000000001", RoleNames.Mechanic,
            SpecialtyNames.WorkshopChief, "Mecánico automotriz general");
        var camila = Account("Camila", "Ríos", "mecanico", StaffDomain, "3000000002", RoleNames.Mechanic,
            "Mecánico de frenos", "Mecánico de motor");
        var jorge = Account("Jorge", "Pardo", "mecanico2", StaffDomain, "3000000003", RoleNames.Mechanic,
            "Mecánico eléctrico automotriz");
        var reception = Account("Valentina", "Mora", "recepcion", StaffDomain, "3000000004", RoleNames.Receptionist);
        Account("Ricardo", "Peña", "contador", StaffDomain, "3000000005", RoleNames.Accountant);

        // Clientes. Don Hernán lo registró recepción y no tiene cuenta: su aprobación la da por teléfono.
        var laura = Customer(Account("Laura", "Gómez", "cliente", CustomerDomain, "3000000010", RoleNames.Customer).Person!);
        var mateo = Customer(Account("Mateo", "Quintero", "mateo", CustomerDomain, "3000000011", RoleNames.Customer).Person!);
        var sofia = Customer(Account("Sofía", "Cárdenas", "sofia", CustomerDomain, "3000000012", RoleNames.Customer).Person!);
        var hernan = Customer(PersonWith("Hernán", "Vargas", "hernan", CustomerDomain, "3000000013"));

        var logan = Vehicle(laura, "Logan", "Naranja", "KTR482", 2019, 68_400);
        var picanto = Vehicle(laura, "Picanto", "Blanco", "FHX917", 2021, 31_200);
        var duster = Vehicle(laura, "Duster", "Gris Oscuro", "JQM305", 2017, 104_800);
        var mazda = Vehicle(mateo, "Mazda3", "Rojo", "GZL628", 2020, 52_300);
        var spark = Vehicle(mateo, "Spark", "Azul", "DWP143", 2015, 121_700);
        var hilux = Vehicle(sofia, "Hilux", "Blanco", "LNB756", 2022, 40_900);
        var swift = Vehicle(sofia, "Swift", "Rojo", "MRC290", 2018, 77_500);
        var tracker = Vehicle(hernan, "Tracker", "Negro", "HVT534", 2016, 98_600);
        var versa = Vehicle(hernan, "Versa", "Plateado", "BSJ871", 2019, 63_000);

        AddHistory([logan, mazda, hilux, tracker, spark, swift, versa, duster], [camila, jorge], reception);

        // Hoy: una orden en cada paso del recorrido
        Order(picanto, "Cambio de Aceite y Filtro", OrderStatusNames.Pending, Workday(1, 9),
            "Le toca el cambio de aceite de los 30.000 km.");

        Order(swift, "Sistema Eléctrico", OrderStatusNames.Scheduled, Workday(1, 8),
            "La luz de la batería se prende al frenar.").Mechanic = camila;

        var underReview = Order(versa, "Cambio de Suspensión", OrderStatusNames.UnderReview, Workday(0, 8),
            "Suena un golpe seco adelante cuando paso un resalto.", reception);
        underReview.Mechanic = jorge;
        Diagnose(underReview, jorge, "Amortiguadores delanteros sin gas y bujes de tijera rotos. Hay que cambiar los dos lados.", 4,
            ("SUS-001", 2), ("SUS-004", 2));

        var diagnosed = Order(spark, "Reparación Motor", OrderStatusNames.Diagnosed, Workday(0, 7),
            "Se recalienta en trancones.");
        diagnosed.Mechanic = camila;
        Diagnose(diagnosed, chief, "La bomba de agua gotea por el empaque. Se cambia la bomba y el refrigerante.", 3,
            ("MOT-002", 1), ("LUB-005", 1));
        TakeParts(diagnosed, ("MOT-002", 1), ("LUB-005", 1));

        var quoted = Order(logan, "Cambio de Frenos", OrderStatusNames.AwaitingApproval, Workday(0, 8),
            "Chilla al frenar y el pedal se va muy abajo.");
        quoted.Mechanic = camila;
        Diagnose(quoted, chief, "Pastillas delanteras gastadas y líquido de frenos vencido. Los discos están bien.", 3,
            ("FRE-001", 1), ("LUB-004", 1));
        TakeParts(quoted, ("FRE-001", 1), ("LUB-004", 1));
        Quote(quoted, 3);
        Notify(quoted, "Factura lista", "La factura de tu vehículo KTR482 espera tu aprobación.");

        var approved = Order(tracker, "Aire Acondicionado", OrderStatusNames.AwaitingPayment, Workday(-1, 10),
            "El aire no enfría.", reception);
        approved.Mechanic = jorge;
        Diagnose(approved, chief, "Fuga en una manguera, ya sellada. Falta recargar el gas.", 2, ("AIR-001", 1));
        TakeParts(approved, ("AIR-001", 1));
        Quote(approved, 2).PaymentStatus = InvoiceStatusNames.Approved;

        var inProgress = Order(duster, "Cambio de Embrague", OrderStatusNames.InProgress, Workday(-1, 8),
            "El embrague patina en subida.");
        inProgress.Mechanic = camila;
        Diagnose(inProgress, chief, "Disco de embrague gastado. Se cambia el kit completo.", 5, ("TRA-001", 1), ("TRA-003", 2));
        TakeParts(inProgress, ("TRA-001", 1), ("TRA-003", 2));
        Pay(Quote(inProgress, 5), 4);
        inProgress.ActualStartDate = DateTime.UtcNow.AddMinutes(-80);
        inProgress.EstimatedDeliveryDate = WorkshopSchedule.AddWorkingHours(inProgress.ActualStartDate.Value, 5);
        Report(inProgress, camila, "Caja abajo y disco viejo afuera. El volante del motor está en buen estado.", DateTime.UtcNow.AddMinutes(-20));

        var completed = Order(mazda, "Alineación y Balanceo", OrderStatusNames.Completed, Workday(-1, 14),
            "Se va para la derecha en autopista.");
        completed.Mechanic = jorge;
        Diagnose(completed, chief, "Solo necesita alineación y balanceo de las cuatro ruedas.", 2);
        Pay(Quote(completed, 2), 0);
        completed.ActualStartDate = DateTime.UtcNow.AddHours(-4);
        completed.EstimatedDeliveryDate = DateTime.UtcNow.AddHours(-2);
        completed.WorkPerformed = "Alineación y balanceo de las cuatro ruedas. Se probó en vía y ya no se desvía.";
        Report(completed, jorge, $"Trabajo terminado: {completed.WorkPerformed}", DateTime.UtcNow.AddHours(-2));
        Notify(completed, "Tu vehículo está listo", "Terminamos el trabajo del vehículo GZL628. Ya puedes pasar a recogerlo.");

        Order(hilux, "Revisión Previa a Viaje", OrderStatusNames.NoShow, Workday(-6, 9), "Viajamos a la costa el fin de semana.");
        Order(hilux, "Latonería y Pintura", OrderStatusNames.Cancelled, Workday(-3, 7), "Rayón en la puerta trasera.")
            .AddObservation("Rechazada por el taller: la cabina de pintura está ocupada hasta fin de mes.");

        // Dos repuestos por debajo del mínimo, para que se vea el aviso de inventario
        _parts["BAT-003"].Stock = 1;
        _parts["ELE-001"].Stock = 1;

        await _db.SaveChangesAsync();
    }

    private async Task LoadCatalogsAsync()
    {
        _roles = await _db.Roles.ToDictionaryAsync(r => r.Name);
        _domains = await _db.EmailDomains.ToDictionaryAsync(d => d.Domain);
        _statuses = await _db.OrderStatuses.ToDictionaryAsync(s => s.Name);
        _services = await _db.ServiceTypes.ToDictionaryAsync(s => s.Name);
        _parts = await _db.Parts.ToDictionaryAsync(p => p.Code);
        _specialties = await _db.MechanicSpecialties.ToDictionaryAsync(s => s.Name);
        _models = await _db.VehicleModels.ToDictionaryAsync(m => m.ModelName);
        _colors = await _db.VehicleColors.ToDictionaryAsync(c => c.ColorName);
        _paymentMethods = await _db.PaymentMethods.OrderBy(m => m.Id).ToListAsync();
    }

    /// <summary>Un año de órdenes entregadas, una cada dos semanas, para que las gráficas tengan qué mostrar.</summary>
    private void AddHistory(Vehicle[] vehicles, User[] mechanics, User receptionist)
    {
        (string Service, string Request, string Work, int Hours, (string Code, int Quantity)[] Parts)[] jobs =
        [
            ("Cambio de Aceite y Filtro", "Cambio de aceite.", "Aceite y filtro nuevos. Niveles revisados.", 1, [("LUB-002", 1), ("FIL-001", 1)]),
            ("Cambio de Frenos", "Vibra al frenar.", "Discos y pastillas delanteras nuevas.", 3, [("FRE-003", 2), ("FRE-001", 1)]),
            ("Mantenimiento Preventivo", "Revisión de los 50.000 km.", "Bujías y filtros cambiados. Frenos y suspensión en buen estado.", 2, [("MOT-003", 1), ("FIL-004", 1)]),
            ("Sistema Eléctrico", "No prende en las mañanas.", "Batería nueva. El alternador carga bien.", 2, [("BAT-001", 1)]),
            ("Reparación Motor", "Le toca la correa de repartición.", "Kit de distribución y bomba de agua nuevos.", 6, [("MOT-001", 1), ("MOT-002", 1)])
        ];

        for (var i = 1; i <= PastOrders; i++)
        {
            var (service, request, work, hours, parts) = jobs[i % jobs.Length];
            var scheduled = Workday(-14 * i, 8 + i % 3);
            var mechanic = mechanics[i % mechanics.Length];

            var order = Order(vehicles[i % vehicles.Length], service, OrderStatusNames.Delivered, scheduled, request, receptionist);
            order.Mechanic = mechanic;
            Diagnose(order, mechanic, work, hours, parts).CreatedAt = scheduled.AddMinutes(30);
            TakeParts(order, parts);
            order.WorkPerformed = work;
            order.ActualStartDate = scheduled.AddHours(1);
            order.EstimatedDeliveryDate = scheduled.AddHours(1 + hours);
            order.ActualDeliveryDate = scheduled.AddHours(2 + hours);
            Report(order, mechanic, $"Trabajo terminado: {work}", scheduled.AddHours(1 + hours));

            var invoice = Quote(order, hours);
            invoice.InvoiceDate = scheduled.AddMinutes(45);
            Pay(invoice, i);
        }
    }

    private User Account(
        string firstName, string lastName, string emailUser, string emailDomain, string phone, string role, params string[] specialties)
    {
        var user = new User
        {
            Person = PersonWith(firstName, lastName, emailUser, emailDomain, phone),
            PasswordHash = _passwordHash,
            UserRoles = { new UserRole { Role = _roles[role] } }
        };
        foreach (var name in specialties)
            user.UserSpecialties.Add(new UserSpecialty { MechanicSpecialty = _specialties[name] });
        _db.Users.Add(user);
        return user;
    }

    private Person PersonWith(string firstName, string lastName, string emailUser, string emailDomain, string phone)
    {
        if (!_domains.TryGetValue(emailDomain, out var domain))
            _domains[emailDomain] = domain = new EmailDomain { Domain = emailDomain };
        return new Person
        {
            FirstName = firstName,
            LastName = lastName,
            Phone = phone,
            Emails = { new PersonEmail { EmailUser = emailUser, EmailDomain = domain, IsPrimary = true, IsVerified = true } }
        };
    }

    private Customer Customer(Person person)
    {
        var customer = new Customer { Person = person, AddressCity = "Bucaramanga" };
        _db.Customers.Add(customer);
        return customer;
    }

    private Vehicle Vehicle(Customer owner, string model, string color, string plate, int year, int mileage)
    {
        var vehicle = new Vehicle
        {
            Model = _models[model],
            Color = _colors[color],
            LicensePlate = plate,
            Year = year,
            Mileage = mileage,
            OwnerHistories = { new VehicleOwnerHistory { Customer = owner, StartDate = DateTime.UtcNow.AddYears(-1) } }
        };
        _db.Vehicles.Add(vehicle);
        return vehicle;
    }

    private ServiceOrder Order(
        Vehicle vehicle, string service, string status, DateTime scheduled, string request, User? receptionist = null)
    {
        var order = new ServiceOrder
        {
            Vehicle = vehicle,
            ServiceType = _services[service],
            OrderStatus = _statuses[status],
            Receptionist = receptionist,
            EntryDate = scheduled < DateTime.UtcNow ? scheduled : DateTime.UtcNow.AddHours(-3),
            ScheduledDate = scheduled,
            Observations = request
        };
        _db.ServiceOrders.Add(order);
        return order;
    }

    private ServiceOrderReport Diagnose(
        ServiceOrder order, User author, string text, int hours, params (string Code, int Quantity)[] parts)
    {
        var report = Report(order, author, text, DateTime.UtcNow.AddHours(-6));
        report.IsDiagnostic = true;
        report.EstimatedHours = hours;
        foreach (var (code, quantity) in parts)
            report.ReportParts.Add(new ServiceOrderReportPart { Part = _parts[code], Quantity = quantity, UnitPriceSnapshot = _parts[code].UnitPrice });
        order.WorkPerformed = text;
        return report;
    }

    private ServiceOrderReport Report(ServiceOrder order, User author, string text, DateTime createdAt)
    {
        var report = new ServiceOrderReport { ServiceOrder = order, Mechanic = author, ReportText = text, CreatedAt = createdAt };
        _db.ServiceOrderReports.Add(report);
        return report;
    }

    private void TakeParts(ServiceOrder order, params (string Code, int Quantity)[] parts)
    {
        foreach (var (code, quantity) in parts)
            order.ServiceOrderParts.Add(new ServiceOrderPart { Part = _parts[code], Quantity = quantity, AppliedUnitPrice = _parts[code].UnitPrice });
    }

    private int _invoiceCount;

    private Invoice Quote(ServiceOrder order, int hours)
    {
        order.Invoice = new Invoice { InvoiceNumber = $"FAC-DEMO-{++_invoiceCount:D4}" };
        order.Invoice.Quote(order, hours);
        return order.Invoice;
    }

    private void Pay(Invoice invoice, int paymentMethod)
    {
        invoice.PaymentStatus = InvoiceStatusNames.Paid;
        invoice.PaymentMethod = _paymentMethods[paymentMethod % _paymentMethods.Count];
    }

    private void Notify(ServiceOrder order, string title, string message)
    {
        var owner = order.Vehicle!.OwnerHistories.Single().Customer!.Person;
        var user = _db.Users.Local.Single(u => u.Person == owner);
        _db.Notifications.Add(new Notification { User = user, Title = title, Message = message });
    }

    /// <summary>Día de atención a tantos días de hoy, a esa hora de Colombia. Los fines de semana se corren al día hábil más cercano.</summary>
    private static DateTime Workday(int daysFromToday, int hour)
    {
        var step = daysFromToday > 0 ? 1 : -1;
        var day = WorkshopSchedule.ToLocal(DateTime.UtcNow).Date.AddDays(daysFromToday);
        while (day.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday)
            day = day.AddDays(step);
        return WorkshopSchedule.ToUtc(day.AddHours(hour));
    }
}
