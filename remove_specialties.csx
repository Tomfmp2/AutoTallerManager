using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Infrastructure.Data.Context;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Domain.Entities;
using Infrastructure;
using System.Threading.Tasks;

var builder = new ConfigurationBuilder().AddJsonFile("C:\\Users\\Usuario\\TomDev\\Campus\\CSharp\\AutoTallerManager\\Api\\appsettings.json");
var config = builder.Build();
var services = new ServiceCollection();
services.AddInfrastructureServices(config);
var sp = services.BuildServiceProvider();
var context = sp.GetRequiredService<AutoTallerDbContext>();

var toRemove = await context.MechanicSpecialties
    .Where(s => s.Name.Contains("lider") || s.Name.Contains("líder") || s.Name.Contains("lÃ­der") || s.Name.Contains("Supervisor"))
    .ToListAsync();

if (toRemove.Any())
{
    context.MechanicSpecialties.RemoveRange(toRemove);
    await context.SaveChangesAsync();
    Console.WriteLine($"Removed {toRemove.Count} specialties.");
}
else
{
    Console.WriteLine("No specialties found to remove.");
}
