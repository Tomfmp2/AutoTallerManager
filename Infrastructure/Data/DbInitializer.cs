using Application.Abstractions;
using Domain.Constants;
using Domain.Entities;
using Infrastructure.Data.Context;
using Infrastructure.Data.Seed;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace Infrastructure.Data;

/// <summary>Deja la base lista al arrancar: migraciones, catálogos, administrador y, si se pide, datos de ejemplo.</summary>
public class DbInitializer
{
    private const string AdminEmailUser = "admin";
    private const string AdminEmailDomain = "autotallermanager.com";

    private readonly AutoTallerDbContext _db;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IConfiguration _configuration;

    public DbInitializer(AutoTallerDbContext db, IPasswordHasher passwordHasher, IConfiguration configuration)
    {
        _db = db;
        _passwordHasher = passwordHasher;
        _configuration = configuration;
    }

    public async Task InitializeAsync()
    {
        var demo = bool.TryParse(_configuration["Seed:Demo"], out var enabled) && enabled;

        await _db.Database.MigrateAsync();
        _db.SkipAudit = true;
        await SeedCatalogsAsync();
        await SeedAdminAsync(_configuration["Seed:AdminPassword"] ?? (demo ? DemoData.Password : null));
        if (demo)
            await new DemoData(_db, _passwordHasher).SeedAsync();
    }

    private async Task SeedCatalogsAsync()
    {
        // Primero, porque todo lo que se guarde después queda auditado con estas acciones.
        if (!await _db.AuditActionTypes.AnyAsync())
        {
            _db.AuditActionTypes.AddRange(Catalogs.AuditActions.Select(name => new AuditActionType { Name = name }));
            await _db.SaveChangesAsync();
        }

        await SyncOrderStatusesAsync();

        if (!await _db.Roles.AnyAsync())
            _db.Roles.AddRange(Catalogs.Roles.Select(r => new Role { Name = r.Name, Description = r.Description }));
        if (!await _db.MechanicSpecialties.AnyAsync())
            _db.MechanicSpecialties.AddRange(
                Catalogs.Specialties.Select(s => new MechanicSpecialty { Name = s.Name, Description = s.Description }));
        if (!await _db.ServiceTypes.AnyAsync())
            _db.ServiceTypes.AddRange(Catalogs.ServiceTypes.Select(s =>
                new ServiceType { Name = s.Name, EstimatedDurationHours = s.Hours, PricePerHour = s.PricePerHour }));
        if (!await _db.PaymentMethods.AnyAsync())
            _db.PaymentMethods.AddRange(Catalogs.PaymentMethods.Select(name => new PaymentMethod { Name = name }));
        if (!await _db.DocumentTypes.AnyAsync())
            _db.DocumentTypes.AddRange(Catalogs.DocumentTypes.Select(d => new DocumentType { Code = d.Code, Name = d.Name }));
        if (!await _db.VehicleColors.AnyAsync())
            _db.VehicleColors.AddRange(Catalogs.VehicleColors.Select(name => new VehicleColor { ColorName = name }));
        if (!await _db.VehicleModels.AnyAsync())
            await AddVehicleModelsAsync();
        if (!await _db.Parts.AnyAsync())
            await AddPartsAsync();

        await _db.SaveChangesAsync();
    }

    /// <summary>Los estados son parte del programa: en una base antigua se corrigen los que cambiaron.</summary>
    private async Task SyncOrderStatusesAsync()
    {
        var existing = await _db.OrderStatuses.ToDictionaryAsync(s => s.Name);
        foreach (var status in Catalogs.OrderStatuses)
        {
            if (existing.TryGetValue(status.Name, out var current))
                (current.IsFinal, current.Description) = (status.IsFinal, status.Description);
            else
                _db.OrderStatuses.Add(new OrderStatus { Name = status.Name, IsFinal = status.IsFinal, Description = status.Description });
        }
        await _db.SaveChangesAsync();
    }

    private async Task AddVehicleModelsAsync()
    {
        var brands = await _db.VehicleBrands.ToDictionaryAsync(b => b.BrandName);
        foreach (var (brandName, models) in Catalogs.VehicleModels)
        {
            var brand = brands.GetValueOrDefault(brandName) ?? new VehicleBrand { BrandName = brandName };
            _db.VehicleModels.AddRange(models.Select(name => new VehicleModel { Brand = brand, ModelName = name }));
        }
    }

    private async Task AddPartsAsync()
    {
        var categories = await _db.PartCategories.ToDictionaryAsync(c => c.Name);
        foreach (var name in Catalogs.PartCategories.Where(name => !categories.ContainsKey(name)))
            _db.PartCategories.Add(categories[name] = new PartCategory { Name = name });

        _db.Parts.AddRange(Catalogs.Parts.Select(p => new Part
        {
            Category = categories[p.Category],
            Code = p.Code,
            Description = p.Description,
            PartBrand = p.Brand,
            UnitPrice = p.Price,
            Stock = p.Stock,
            MinimumStock = p.Minimum,
            StorageLocation = p.Location
        }));
    }

    private async Task SeedAdminAsync(string? password)
    {
        if (await _db.Users.IgnoreQueryFilters().AnyAsync())
            return;
        if (string.IsNullOrWhiteSpace(password))
            throw new InvalidOperationException(
                "Falta la contraseña del primer administrador. Defínela en Seed__AdminPassword o activa los datos de ejemplo con Seed__Demo=true.");

        _db.Users.Add(new User
        {
            PasswordHash = _passwordHasher.Hash(password),
            Person = new Person
            {
                FirstName = "Administrador",
                LastName = "del taller",
                Emails =
                {
                    new PersonEmail { EmailUser = AdminEmailUser, EmailDomain = new EmailDomain { Domain = AdminEmailDomain }, IsPrimary = true, IsVerified = true }
                }
            },
            UserRoles = { new UserRole { Role = await _db.Roles.FirstAsync(r => r.Name == RoleNames.Admin) } }
        });
        await _db.SaveChangesAsync();
    }
}
