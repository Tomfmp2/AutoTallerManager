using Application.Abstractions;

namespace Application.Common;

public static class CustomerExtensions
{
    /// <summary>Vehículos que hoy son del cliente con esta cuenta.</summary>
    public static IQueryable<int> OwnedVehicleIds(this IApplicationDbContext db, int userId) =>
        db.VehicleOwnerHistories
            .Where(h => h.EndDate == null && db.Users.Any(u => u.Id == userId && u.PersonId == h.Customer!.PersonId))
            .Select(h => h.VehicleId);
}
