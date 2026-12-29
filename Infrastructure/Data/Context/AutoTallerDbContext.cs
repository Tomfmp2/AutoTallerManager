using System.Reflection;
using Application.Abstractions;
using Domain.Entities;
using Domain.Common;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data.Context;

public class AutoTallerDbContext : DbContext, IApplicationDbContext
{
    private readonly ICurrentUserService _currentUser;
    private Dictionary<string, int>? _auditActionIds;

    public AutoTallerDbContext(DbContextOptions<AutoTallerDbContext> options, ICurrentUserService currentUser) : base(options)
    {
        _currentUser = currentUser;
    }

    /// <summary>Lo usa solo la carga inicial: los catálogos no son cambios que alguien haya hecho.</summary>
    internal bool SkipAudit { get; set; }

    public DbSet<DocumentType> DocumentTypes => Set<DocumentType>();
    public DbSet<EmailDomain> EmailDomains => Set<EmailDomain>();
    public DbSet<PhoneCode> PhoneCodes => Set<PhoneCode>();
    public DbSet<VehicleBrand> VehicleBrands => Set<VehicleBrand>();
    public DbSet<VehicleColor> VehicleColors => Set<VehicleColor>();
    public DbSet<PartCategory> PartCategories => Set<PartCategory>();
    public DbSet<ServiceType> ServiceTypes => Set<ServiceType>();
    public DbSet<OrderStatus> OrderStatuses => Set<OrderStatus>();
    public DbSet<PaymentMethod> PaymentMethods => Set<PaymentMethod>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<AuditActionType> AuditActionTypes => Set<AuditActionType>();

    public DbSet<Person> Persons => Set<Person>();
    public DbSet<PersonDocument> PersonDocuments => Set<PersonDocument>();
    public DbSet<PersonEmail> PersonEmails => Set<PersonEmail>(); 
    public DbSet<PersonPhone> PersonPhones => Set<PersonPhone>();

    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<User> Users => Set<User>();
    public DbSet<UserRole> UserRoles => Set<UserRole>();
    public DbSet<MechanicSpecialty> MechanicSpecialties => Set<MechanicSpecialty>();
    public DbSet<UserSpecialty> UserSpecialties => Set<UserSpecialty>();

    public DbSet<VehicleModel> VehicleModels => Set<VehicleModel>();
    public DbSet<Vehicle> Vehicles => Set<Vehicle>();
    public DbSet<VehicleOwnerHistory> VehicleOwnerHistories => Set<VehicleOwnerHistory>();
    public DbSet<VehiclePhoto> VehiclePhotos => Set<VehiclePhoto>();

    public DbSet<Part> Parts => Set<Part>();
    public DbSet<ServiceOrder> ServiceOrders => Set<ServiceOrder>();
    public DbSet<ServiceOrderReport> ServiceOrderReports => Set<ServiceOrderReport>();
    public DbSet<ServiceOrderReportPart> ServiceOrderReportParts => Set<ServiceOrderReportPart>();
    public DbSet<ServiceOrderPart> ServiceOrderParts => Set<ServiceOrderPart>();
    public DbSet<Invoice> Invoices => Set<Invoice>();
    public DbSet<InvoiceDetail> InvoiceDetails => Set<InvoiceDetail>();
    public DbSet<Audit> Audits => Set<Audit>();
    public DbSet<Notification> Notifications => Set<Notification>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
    }

    /// <summary>
    /// Guarda los cambios junto con su registro de auditoría: quién, cuándo y qué decía antes.
    /// Son dos escrituras en una transacción porque el id de una fila nueva solo existe después de insertarla.
    /// </summary>
    public override async Task<int> SaveChangesAsync(
        bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
    {
        foreach (var entry in ChangeTracker.Entries<BaseEntity>().Where(e => e.State == EntityState.Modified))
        {
            if (entry.Metadata.FindProperty(nameof(User.LastModifiedAt)) is not null)
                entry.Property(nameof(User.LastModifiedAt)).CurrentValue = DateTime.UtcNow;
        }

        List<PendingAudit> pending = SkipAudit ? [] : AuditTrail.Capture(ChangeTracker);
        if (pending.Count == 0)
            return await base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);

        await using var transaction = Database.CurrentTransaction is null
            ? await Database.BeginTransactionAsync(cancellationToken)
            : null;

        var written = await base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
        _auditActionIds ??= await AuditActionTypes.ToDictionaryAsync(t => t.Name, t => t.Id, cancellationToken);
        Audits.AddRange(pending.Select(p => new Audit
        {
            UserId = _currentUser.UserId,
            AuditActionTypeId = _auditActionIds[p.Action],
            AffectedEntity = p.Entity.GetType().Name,
            AffectedRecordId = p.Entity.Id,
            PreviousValues = p.Before,
            NewValues = p.After
        }));
        await base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);

        if (transaction is not null)
            await transaction.CommitAsync(cancellationToken);
        return written;
    }
}
