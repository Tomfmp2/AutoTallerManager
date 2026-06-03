using Microsoft.EntityFrameworkCore;
using Infrastructure.Data.Context;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Domain.Entities;
using Infrastructure;
using System;

var builder = new ConfigurationBuilder().AddJsonFile("C:\\Users\\Usuario\\TomDev\\Campus\\CSharp\\AutoTallerManager\\Api\\appsettings.json");
var config = builder.Build();
var services = new ServiceCollection();
services.AddInfrastructureServices(config);
var sp = services.BuildServiceProvider();
var context = sp.GetRequiredService<AutoTallerDbContext>();
Console.WriteLine("Specialties: " + context.MechanicSpecialties.Count());
