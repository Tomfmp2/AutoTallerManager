using Domain.Entities;
using Infrastructure.Data.Context;
using Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data;

public static class DbInitializer
{
    public static async Task InitializeAsync(AutoTallerDbContext context)
    {
        await context.Database.MigrateAsync();

        

        

        if (!context.Roles.Any())
        {
            context.Roles.AddRange(
                new Role { Name = "Admin", Description = "Administrador del sistema con acceso total" },
                new Role { Name = "Mecanico", Description = "MecÃ¡nico responsable de reparaciones" },
                new Role { Name = "Recepcionista", Description = "GestiÃ³n de clientes, citas y recepciÃ³n" },
                new Role { Name = "Contador", Description = "GestiÃ³n financiera y facturaciÃ³n" },
                new Role { Name = "Cliente", Description = "Propietario del vehÃ­culo" }
            );
            await context.SaveChangesAsync();
        }

        var adminRole = await context.Roles.FirstAsync(r => r.Name == "Admin");

        if (!context.MechanicSpecialties.Any())
        {
            context.MechanicSpecialties.AddRange(
                new MechanicSpecialty { Name = "MecÃ¡nico automotriz general", Description = "Motores, transmisiÃ³n, frenos, suspensiÃ³n (todo el vehÃ­culo)" },
                new MechanicSpecialty { Name = "MecÃ¡nico elÃ©ctrico automotriz", Description = "Sistemas elÃ©ctricos, baterÃ­as, alternadores, arranque, cableado" },
                new MechanicSpecialty { Name = "MecÃ¡nico electrÃ³nico automotriz", Description = "Computadoras vehiculares, sensores, sistemas de inyecciÃ³n, OBDII" },
                new MechanicSpecialty { Name = "MecÃ¡nico de frenos", Description = "Sistema de frenos ABS, discos, pastillas, lÃ­quido" },
                new MechanicSpecialty { Name = "MecÃ¡nico de alineaciÃ³n y balanceo", Description = "Ruedas, suspensiÃ³n, direcciÃ³n, geometrÃ­a" },
                new MechanicSpecialty { Name = "MecÃ¡nico de aire acondicionado", Description = "Sistema de climatizaciÃ³n, refrigerante, compresores" },
                new MechanicSpecialty { Name = "MecÃ¡nico de transmisiÃ³n/cajas", Description = "Caja manual, automÃ¡tica, CVT, embrague" },
                new MechanicSpecialty { Name = "MecÃ¡nico de motor", Description = "Motor interno, pistones, culata, correa de tiempo" },
                new MechanicSpecialty { Name = "MecÃ¡nico de vehÃ­culos elÃ©ctricos/hÃ­bridos", Description = "BaterÃ­as de alta voltaje, motores elÃ©ctricos, sistemas de propulsiÃ³n" },
                new MechanicSpecialty { Name = "MecÃ¡nico de vehÃ­culos pesados", Description = "Camiones, buses, tractocamiones" },
                new MechanicSpecialty { Name = "MecÃ¡nico de motocicletas", Description = "Motores de 2 ruedas" },
                new MechanicSpecialty { Name = "TÃ©cnico electromecÃ¡nico automotriz", Description = "Combina mecÃ¡nica + electricidad + electrÃ³nica" },
                new MechanicSpecialty { Name = "Jefe de taller", Description = "Gestiona operaciones completas del taller, diagnostica problemas difÃ­ciles" },
                new MechanicSpecialty { Name = "Coordinador de servicio", Description = "Coordina flujo de trabajo, asigna tareas a mecÃ¡nicos" }
            );
            await context.SaveChangesAsync();
        }


        var requiredStatuses = new[]
        {
            new OrderStatus { Name = "Pendiente", IsFinal = false, Description = "Orden registrada, esperando confirmaciÃ³n" },
            new OrderStatus { Name = "Programada", IsFinal = false, Description = "Cita agendada para fecha especÃ­fica" },
            new OrderStatus { Name = "DiagnosticoCompletado", IsFinal = false, Description = "MecÃ¡nico ha diagnosticado y enviado tiempo estimado" },
            new OrderStatus { Name = "EsperandoAprobacionCliente", IsFinal = false, Description = "Factura enviada al cliente para aprobaciÃ³n" },
            new OrderStatus { Name = "EsperandoPago", IsFinal = false, Description = "Cliente aprobÃ³ el trabajo, esperando confirmaciÃ³n de pago" },
            new OrderStatus { Name = "EnProceso", IsFinal = false, Description = "El vehÃ­culo estÃ¡ siendo atendido" },
            new OrderStatus { Name = "EnEsperaPiezas", IsFinal = false, Description = "Esperando llegada de repuestos" },
            new OrderStatus { Name = "Completada", IsFinal = true, Description = "Trabajo tÃ©cnico finalizado" },
            new OrderStatus { Name = "Entregada", IsFinal = true, Description = "VehÃ­culo entregado al cliente" },
            new OrderStatus { Name = "Cancelada", IsFinal = true, Description = "Orden cancelada por el cliente" },
            new OrderStatus { Name = "Incumplimiento", IsFinal = true, Description = "Cita vencida por incumplimiento (No asistiÃ³)" }
        };

        foreach (var rs in requiredStatuses)
        {
            if (!context.OrderStatuses.Any(s => s.Name == rs.Name))
            {
                context.OrderStatuses.Add(rs);
            }
        }
        await context.SaveChangesAsync();

        // Fix any orders stuck in Programada that already have a diagnostic report
        var diagnosticoStatus = await context.OrderStatuses.FirstOrDefaultAsync(s => s.Name == "DiagnosticoCompletado");
        var programadaStatus = await context.OrderStatuses.FirstOrDefaultAsync(s => s.Name == "Programada");
        
        if (diagnosticoStatus != null && programadaStatus != null)
        {
            var reports = await context.ServiceOrderReports
                .Where(r => r.IsDiagnostic)
                .Select(r => r.ServiceOrderId)
                .ToListAsync();

            var stuckOrders = await context.ServiceOrders
                .Where(o => o.OrderStatusId == programadaStatus.Id && reports.Contains(o.Id))
                .ToListAsync();

            foreach (var order in stuckOrders)
            {
                order.OrderStatusId = diagnosticoStatus.Id;
            }
            if (stuckOrders.Any())
            {
                await context.SaveChangesAsync();
            }
        }

        if (!context.ServiceTypes.Any())
        {
            context.ServiceTypes.AddRange(
               new ServiceType { Name = "Mantenimiento Preventivo", EstimatedDurationHours = 2.0m, PricePerHour = 45000 },
               new ServiceType { Name = "Cambio de Aceite y Filtro", EstimatedDurationHours = 1.0m, PricePerHour = 40000 },
               new ServiceType { Name = "AlineaciÃ³n y Balanceo", EstimatedDurationHours = 1.5m, PricePerHour = 48000 },
               new ServiceType { Name = "Cambio de Frenos", EstimatedDurationHours = 3.0m, PricePerHour = 52000 },
               new ServiceType { Name = "DiagnÃ³stico General", EstimatedDurationHours = 1.5m, PricePerHour = 35000 },
               new ServiceType { Name = "ReparaciÃ³n Motor", EstimatedDurationHours = 6.0m, PricePerHour = 55000 },
               new ServiceType { Name = "Sistema ElÃ©ctrico", EstimatedDurationHours = 3.5m, PricePerHour = 58000 },
               new ServiceType { Name = "Aire Acondicionado", EstimatedDurationHours = 2.5m, PricePerHour = 50000 },
               new ServiceType { Name = "Cambio de SuspensiÃ³n", EstimatedDurationHours = 4.0m, PricePerHour = 53000 },
               new ServiceType { Name = "LatonerÃ­a y Pintura", EstimatedDurationHours = 8.0m, PricePerHour = 60000 },
               new ServiceType { Name = "Cambio de Embrague", EstimatedDurationHours = 5.0m, PricePerHour = 55000 },
               new ServiceType { Name = "RevisiÃ³n Previa a Viaje", EstimatedDurationHours = 2.0m, PricePerHour = 42000 },
               new ServiceType { Name = "RevisiÃ³n General", EstimatedDurationHours = 1.0m, PricePerHour = 30000 }
           );
            await context.SaveChangesAsync();
        }
        else if (!context.ServiceTypes.Any(st => st.Name == "RevisiÃ³n General"))
        {
            context.ServiceTypes.Add(new ServiceType { Name = "RevisiÃ³n General", EstimatedDurationHours = 1.0m, PricePerHour = 30000 });
            await context.SaveChangesAsync();
        }
        if (!context.PaymentMethods.Any())
        {
            context.PaymentMethods.AddRange(
                new PaymentMethod { Name = "Efectivo" },
                new PaymentMethod { Name = "Tarjeta CrÃ©dito" },
                new PaymentMethod { Name = "Tarjeta DÃ©bito" },
                new PaymentMethod { Name = "Transferencia Bancaria" },
                new PaymentMethod { Name = "NEQUI" },
                new PaymentMethod { Name = "DaviPlata" },
                new PaymentMethod { Name = "PSE" }
            );
            await context.SaveChangesAsync();
        }
       
        if (!context.AuditActionTypes.Any())
        {
            context.AuditActionTypes.AddRange(
                new AuditActionType { Name = "CREATE" },
                new AuditActionType { Name = "UPDATE" },
                new AuditActionType { Name = "DELETE" },
                new AuditActionType { Name = "CANCEL" },
                new AuditActionType { Name = "STATUS_CHANGE" },
                new AuditActionType { Name = "LOGIN" },
                new AuditActionType { Name = "LOGOUT" },
                new AuditActionType { Name = "PRINT_INVOICE" },
                new AuditActionType { Name = "ASSIGN_MECHANIC" },
                new AuditActionType { Name = "UPLOAD_DOCUMENT" }
            );
            await context.SaveChangesAsync();
        }
        
        if (!context.VehicleBrands.Any())
        {
            context.VehicleBrands.AddRange(
                new VehicleBrand { BrandName = "Toyota" }, new VehicleBrand { BrandName = "Honda" },
                new VehicleBrand { BrandName = "Chevrolet" }, new VehicleBrand { BrandName = "Renault" },
                new VehicleBrand { BrandName = "Kia" }, new VehicleBrand { BrandName = "Mazda" },
                new VehicleBrand { BrandName = "Ford" }, new VehicleBrand { BrandName = "Nissan" },
                new VehicleBrand { BrandName = "Hyundai" }, new VehicleBrand { BrandName = "Volkswagen" },
                new VehicleBrand { BrandName = "Suzuki" }, new VehicleBrand { BrandName = "Fiat" },
                new VehicleBrand { BrandName = "Peugeot" }, new VehicleBrand { BrandName = "BMW" },
                new VehicleBrand { BrandName = "Mercedes Benz" }
            );
            await context.SaveChangesAsync();
        }
        
        if (!context.VehicleColors.Any())
        {
            context.VehicleColors.AddRange(
                new VehicleColor { ColorName = "Blanco" }, new VehicleColor { ColorName = "Negro" },
                new VehicleColor { ColorName = "Rojo" }, new VehicleColor { ColorName = "Azul" },
                new VehicleColor { ColorName = "Gris Plata" }, new VehicleColor { ColorName = "Gris Oscuro" },
                new VehicleColor { ColorName = "Plateado" }, new VehicleColor { ColorName = "Verde" },
                new VehicleColor { ColorName = "Beige" }, new VehicleColor { ColorName = "Naranja" },
                new VehicleColor { ColorName = "Amarillo" }, new VehicleColor { ColorName = "MarrÃ³n" },
                new VehicleColor { ColorName = "BordÃ³" }, new VehicleColor { ColorName = "Blanco Perla" }
            );
            await context.SaveChangesAsync();
        }

        // Seed vehicle models per brand
        if (!context.VehicleModels.Any())
        {
            var brands = await context.VehicleBrands.ToListAsync();
            var modelsByBrand = new Dictionary<string, string[]>
            {
                ["Toyota"]        = new[] { "Corolla", "Camry", "Hilux", "RAV4", "Yaris", "Fortuner", "Land Cruiser", "Prius", "Etios", "Avanza" },
                ["Honda"]         = new[] { "Civic", "Accord", "CR-V", "HR-V", "Fit", "City", "Pilot", "Odyssey", "Ridgeline", "Jazz" },
                ["Chevrolet"]     = new[] { "Spark", "Onix", "Tracker", "Equinox", "Traverse", "Colorado", "Tahoe", "Captiva", "Cruze", "Blazer" },
                ["Renault"]       = new[] { "Logan", "Sandero", "Duster", "Stepway", "Koleos", "Kwid", "Captur", "Symbol", "Clio", "Megane" },
                ["Kia"]           = new[] { "Picanto", "Rio", "Cerato", "Sportage", "Sorento", "Carnival", "Telluride", "Stinger", "Soul", "Seltos" },
                ["Mazda"]         = new[] { "Mazda2", "Mazda3", "Mazda6", "CX-3", "CX-5", "CX-9", "CX-30", "MX-5", "BT-50", "CX-50" },
                ["Ford"]          = new[] { "Fiesta", "Focus", "Fusion", "Mustang", "Explorer", "Escape", "Ranger", "F-150", "EcoSport", "Edge" },
                ["Nissan"]        = new[] { "March", "Versa", "Sentra", "Altima", "Maxima", "X-Trail", "Pathfinder", "Frontier", "Murano", "Kicks" },
                ["Hyundai"]       = new[] { "i10", "i20", "Accent", "Elantra", "Tucson", "Santa Fe", "Creta", "Palisade", "Kona", "Venue" },
                ["Volkswagen"]    = new[] { "Polo", "Golf", "Jetta", "Passat", "Tiguan", "Touareg", "T-Cross", "T-Roc", "Amarok", "Virtus" },
                ["Suzuki"]        = new[] { "Alto", "Swift", "Baleno", "Vitara", "Jimny", "Ertiga", "Ciaz", "S-Cross", "Grand Vitara", "Ignis" },
                ["Fiat"]          = new[] { "Palio", "Siena", "Uno", "Cronos", "Pulse", "Toro", "Mobi", "Argo", "500", "Doblo" },
                ["Peugeot"]       = new[] { "106", "206", "207", "208", "308", "408", "3008", "5008", "Partner", "Expert" },
                ["BMW"]           = new[] { "Serie 1", "Serie 2", "Serie 3", "Serie 4", "Serie 5", "Serie 7", "X1", "X3", "X5", "X7" },
                ["Mercedes Benz"] = new[] { "Clase A", "Clase C", "Clase E", "Clase S", "GLA", "GLC", "GLE", "GLB", "CLA", "AMG GT" },
            };

            foreach (var brand in brands)
            {
                if (modelsByBrand.TryGetValue(brand.BrandName, out var models))
                {
                    foreach (var modelName in models)
                    {
                        context.VehicleModels.Add(new VehicleModel
                        {
                            BrandId = brand.Id,
                            ModelName = modelName,
                            IsActive = true
                        });
                    }
                }
            }
            await context.SaveChangesAsync();
        }

        if (!context.PartCategories.Any())
        {
            context.PartCategories.AddRange(
                new PartCategory { Name = "Aceites y Lubricantes" }, new PartCategory { Name = "Filtros" },
                new PartCategory { Name = "Frenos" }, new PartCategory { Name = "SuspensiÃ³n y DirecciÃ³n" },
                new PartCategory { Name = "ElÃ©ctricos" }, new PartCategory { Name = "Motor" },
                new PartCategory { Name = "TransmisiÃ³n" }, new PartCategory { Name = "Aire Acondicionado" },
                new PartCategory { Name = "CarrocerÃ­a" }, new PartCategory { Name = "Luces e IluminaciÃ³n" },
                new PartCategory { Name = "NeumÃ¡ticos" }, new PartCategory { Name = "BaterÃ­as" }
            );
            await context.SaveChangesAsync();
        }
        
        if (!context.DocumentTypes.Any())
        {
            context.DocumentTypes.AddRange(
                new DocumentType { Code = "CC", Name = "CÃ©dula de CiudadanÃ­a" },
                new DocumentType { Code = "CE", Name = "CÃ©dula de ExtranjerÃ­a" },
                new DocumentType { Code = "NIT", Name = "NÃºmero de IdentificaciÃ³n Tributaria" },
                new DocumentType { Code = "PAS", Name = "Pasaporte" },
                new DocumentType { Code = "TI", Name = "Tarjeta de Identidad" }
            );
            await context.SaveChangesAsync();
        }
        if (!context.Users.Any())
        {
            var adminPerson = new Person
            {
                FirstName = "Admin",
                LastName = "System"
            };
            context.Persons.Add(adminPerson);
            await context.SaveChangesAsync();

            var passwordHasher = new PasswordHasher();
            var adminUser = new User
            {
                
                PersonId = adminPerson.Id,
               
                PasswordHash = passwordHasher.Hash("Admin123!")
            };
            context.Users.Add(adminUser);
            await context.SaveChangesAsync();
            // Le asignamos el rol
            context.UserRoles.Add(new UserRole
            {
                UserId = adminUser.Id,
                RoleId = adminRole.Id
            });
            await context.SaveChangesAsync();
        }

        // Asegurar que el dominio de email existe
        if (!context.EmailDomains.Any(d => d.Domain == "autotallermanager.com"))
        {
            context.EmailDomains.Add(new EmailDomain { Domain = "autotallermanager.com" });
            await context.SaveChangesAsync();
        }

        // Asegurar que el usuario Admin tenga su correo
        var admin = await context.Users.Include(u => u.Person).FirstOrDefaultAsync();
        if (admin != null && admin.Person != null && !context.PersonEmails.Any(pe => pe.PersonId == admin.PersonId))
        {
            var domain = await context.EmailDomains.FirstAsync(d => d.Domain == "autotallermanager.com");
            context.PersonEmails.Add(new PersonEmail
            {
                PersonId = admin.PersonId,
                EmailDomainId = domain.Id,
                EmailUser = "admin",
                IsPrimary = true
            });
            await context.SaveChangesAsync();
        }

        // ----------------------------------------------------
        // Seeder Extenso de Inventario (Partes / Repuestos)
        // ----------------------------------------------------
        if (!context.Parts.Any())
        {
            var categories = await context.PartCategories.ToDictionaryAsync(c => c.Name, c => c.Id);
            
            
            var catalog = new List<Part>
            {
                // Aceites y Lubricantes
                new Part { Code = "LUB-001", Description = "Aceite SintÃ©tico 5W-30 (GalÃ³n)", PartBrand = "Mobil 1", UnitPrice = 185000, Stock = 45, MinimumStock = 10, StorageLocation = "A1", PartCategoryId = categories["Aceites y Lubricantes"] },
                new Part { Code = "LUB-002", Description = "Aceite Semi-SintÃ©tico 10W-40 (GalÃ³n)", PartBrand = "Castrol", UnitPrice = 135000, Stock = 30, MinimumStock = 10, StorageLocation = "A1", PartCategoryId = categories["Aceites y Lubricantes"] },
                new Part { Code = "LUB-003", Description = "Aceite Mineral 20W-50 (Cuarto)", PartBrand = "Motul", UnitPrice = 25000, Stock = 100, MinimumStock = 20, StorageLocation = "A2", PartCategoryId = categories["Aceites y Lubricantes"] },
                new Part { Code = "LUB-004", Description = "LÃ­quido de Frenos DOT 4 (500ml)", PartBrand = "Bosch", UnitPrice = 28000, Stock = 60, MinimumStock = 15, StorageLocation = "A2", PartCategoryId = categories["Aceites y Lubricantes"] },
                new Part { Code = "LUB-005", Description = "Refrigerante Anticongelante Verde (GalÃ³n)", PartBrand = "Prestone", UnitPrice = 45000, Stock = 50, MinimumStock = 15, StorageLocation = "A3", PartCategoryId = categories["Aceites y Lubricantes"] },

                // Filtros
                new Part { Code = "FIL-001", Description = "Filtro de Aceite MetÃ¡lico EstÃ¡ndar", PartBrand = "Fram", UnitPrice = 22000, Stock = 120, MinimumStock = 30, StorageLocation = "B1", PartCategoryId = categories["Filtros"] },
                new Part { Code = "FIL-002", Description = "Filtro de Aire de Cabina (Polen)", PartBrand = "K&N", UnitPrice = 45000, Stock = 40, MinimumStock = 10, StorageLocation = "B1", PartCategoryId = categories["Filtros"] },
                new Part { Code = "FIL-003", Description = "Filtro de Combustible en LÃ­nea", PartBrand = "Motorcraft", UnitPrice = 35000, Stock = 55, MinimumStock = 15, StorageLocation = "B2", PartCategoryId = categories["Filtros"] },
                new Part { Code = "FIL-004", Description = "Filtro de Aire Motor Seco", PartBrand = "Mahle", UnitPrice = 38000, Stock = 80, MinimumStock = 20, StorageLocation = "B2", PartCategoryId = categories["Filtros"] },

                // Frenos
                new Part { Code = "FRE-001", Description = "Juego Pastillas de Freno Delanteras (CerÃ¡mica)", PartBrand = "Brembo", UnitPrice = 160000, Stock = 25, MinimumStock = 8, StorageLocation = "C1", PartCategoryId = categories["Frenos"] },
                new Part { Code = "FRE-002", Description = "Juego Zapatas de Freno Traseras", PartBrand = "Bosch", UnitPrice = 120000, Stock = 20, MinimumStock = 5, StorageLocation = "C1", PartCategoryId = categories["Frenos"] },
                new Part { Code = "FRE-003", Description = "Disco de Freno Ventilado Delantero", PartBrand = "TRW", UnitPrice = 210000, Stock = 15, MinimumStock = 4, StorageLocation = "C2", PartCategoryId = categories["Frenos"] },
                new Part { Code = "FRE-004", Description = "Cilindro Maestro de Freno", PartBrand = "Aisin", UnitPrice = 320000, Stock = 5, MinimumStock = 2, StorageLocation = "C2", PartCategoryId = categories["Frenos"] },

                // SuspensiÃ³n y DirecciÃ³n
                new Part { Code = "SUS-001", Description = "Amortiguador Delantero Gas", PartBrand = "Monroe", UnitPrice = 250000, Stock = 16, MinimumStock = 4, StorageLocation = "D1", PartCategoryId = categories["SuspensiÃ³n y DirecciÃ³n"] },
                new Part { Code = "SUS-002", Description = "Amortiguador Trasero Aceite", PartBrand = "KYB", UnitPrice = 210000, Stock = 18, MinimumStock = 4, StorageLocation = "D1", PartCategoryId = categories["SuspensiÃ³n y DirecciÃ³n"] },
                new Part { Code = "SUS-003", Description = "Terminal de DirecciÃ³n Izquierdo", PartBrand = "Moog", UnitPrice = 65000, Stock = 30, MinimumStock = 8, StorageLocation = "D2", PartCategoryId = categories["SuspensiÃ³n y DirecciÃ³n"] },
                new Part { Code = "SUS-004", Description = "Buje de Tijera Inferior", PartBrand = "Delphi", UnitPrice = 45000, Stock = 50, MinimumStock = 12, StorageLocation = "D2", PartCategoryId = categories["SuspensiÃ³n y DirecciÃ³n"] },
                new Part { Code = "SUS-005", Description = "Rodamiento de Rueda Delantero", PartBrand = "SKF", UnitPrice = 140000, Stock = 20, MinimumStock = 5, StorageLocation = "D3", PartCategoryId = categories["SuspensiÃ³n y DirecciÃ³n"] },

                // ElÃ©ctricos
                new Part { Code = "ELE-001", Description = "Alternador 12V 90A", PartBrand = "Valeo", UnitPrice = 580000, Stock = 4, MinimumStock = 2, StorageLocation = "E1", PartCategoryId = categories["ElÃ©ctricos"] },
                new Part { Code = "ELE-002", Description = "Motor de Arranque 1.2kW", PartBrand = "Denso", UnitPrice = 450000, Stock = 6, MinimumStock = 2, StorageLocation = "E1", PartCategoryId = categories["ElÃ©ctricos"] },
                new Part { Code = "ELE-003", Description = "Sensor de OxÃ­geno (Sonda Lambda)", PartBrand = "Bosch", UnitPrice = 185000, Stock = 15, MinimumStock = 4, StorageLocation = "E2", PartCategoryId = categories["ElÃ©ctricos"] },
                new Part { Code = "ELE-004", Description = "Bomba de Combustible ElÃ©ctrica", PartBrand = "Delphi", UnitPrice = 280000, Stock = 8, MinimumStock = 3, StorageLocation = "E2", PartCategoryId = categories["ElÃ©ctricos"] },

                // Motor
                new Part { Code = "MOT-001", Description = "Kit Banda de DistribuciÃ³n + Tensor", PartBrand = "Gates", UnitPrice = 320000, Stock = 10, MinimumStock = 3, StorageLocation = "F1", PartCategoryId = categories["Motor"] },
                new Part { Code = "MOT-002", Description = "Bomba de Agua con Empaque", PartBrand = "Aisin", UnitPrice = 195000, Stock = 12, MinimumStock = 3, StorageLocation = "F1", PartCategoryId = categories["Motor"] },
                new Part { Code = "MOT-003", Description = "Juego de BujÃ­as Iridium (x4)", PartBrand = "NGK", UnitPrice = 150000, Stock = 40, MinimumStock = 10, StorageLocation = "F2", PartCategoryId = categories["Motor"] },
                new Part { Code = "MOT-004", Description = "Bobina de Encendido", PartBrand = "Denso", UnitPrice = 135000, Stock = 25, MinimumStock = 6, StorageLocation = "F2", PartCategoryId = categories["Motor"] },
                new Part { Code = "MOT-005", Description = "Empaque Culata", PartBrand = "Fel-Pro", UnitPrice = 95000, Stock = 15, MinimumStock = 4, StorageLocation = "F3", PartCategoryId = categories["Motor"] },

                // TransmisiÃ³n
                new Part { Code = "TRA-001", Description = "Kit de Embrague (Prensa, Disco, Balinera)", PartBrand = "LUK", UnitPrice = 650000, Stock = 5, MinimumStock = 2, StorageLocation = "G1", PartCategoryId = categories["TransmisiÃ³n"] },
                new Part { Code = "TRA-002", Description = "Cilindro Esclavo de Embrague", PartBrand = "Sachs", UnitPrice = 145000, Stock = 8, MinimumStock = 2, StorageLocation = "G1", PartCategoryId = categories["TransmisiÃ³n"] },
                new Part { Code = "TRA-003", Description = "Aceite de TransmisiÃ³n Manual 75W-90 (Cuarto)", PartBrand = "Motul", UnitPrice = 42000, Stock = 30, MinimumStock = 10, StorageLocation = "G2", PartCategoryId = categories["TransmisiÃ³n"] },
                new Part { Code = "TRA-004", Description = "Junta HomocinÃ©tica (Punta Eje)", PartBrand = "SKF", UnitPrice = 180000, Stock = 12, MinimumStock = 3, StorageLocation = "G2", PartCategoryId = categories["TransmisiÃ³n"] },

                // BaterÃ­as
                new Part { Code = "BAT-001", Description = "BaterÃ­a Libre Mantenimiento 12V 42Ah", PartBrand = "Mac", UnitPrice = 250000, Stock = 15, MinimumStock = 5, StorageLocation = "H1", PartCategoryId = categories["BaterÃ­as"] },
                new Part { Code = "BAT-002", Description = "BaterÃ­a Alto DesempeÃ±o 12V 65Ah", PartBrand = "Bosch", UnitPrice = 380000, Stock = 10, MinimumStock = 3, StorageLocation = "H1", PartCategoryId = categories["BaterÃ­as"] },
                new Part { Code = "BAT-003", Description = "BaterÃ­a Start-Stop AGM 12V 70Ah", PartBrand = "Varta", UnitPrice = 650000, Stock = 4, MinimumStock = 1, StorageLocation = "H2", PartCategoryId = categories["BaterÃ­as"] },

                // NeumÃ¡ticos
                new Part { Code = "NEU-001", Description = "Llanta 185/65 R15 88H", PartBrand = "Michelin", UnitPrice = 320000, Stock = 20, MinimumStock = 8, StorageLocation = "I1", PartCategoryId = categories["NeumÃ¡ticos"] },
                new Part { Code = "NEU-002", Description = "Llanta 205/55 R16 91V", PartBrand = "Bridgestone", UnitPrice = 410000, Stock = 16, MinimumStock = 8, StorageLocation = "I1", PartCategoryId = categories["NeumÃ¡ticos"] },
                new Part { Code = "NEU-003", Description = "Llanta SUV 225/65 R17 102T", PartBrand = "Goodyear", UnitPrice = 580000, Stock = 12, MinimumStock = 4, StorageLocation = "I2", PartCategoryId = categories["NeumÃ¡ticos"] },
                new Part { Code = "NEU-004", Description = "Llanta Todo Terreno 265/70 R16", PartBrand = "BFGoodrich", UnitPrice = 750000, Stock = 8, MinimumStock = 4, StorageLocation = "I2", PartCategoryId = categories["NeumÃ¡ticos"] },

                // Aire Acondicionado
                new Part { Code = "AIR-001", Description = "Gas Refrigerante R134a (Cilindro 1kg)", PartBrand = "Dupont", UnitPrice = 110000, Stock = 10, MinimumStock = 3, StorageLocation = "J1", PartCategoryId = categories["Aire Acondicionado"] },
                new Part { Code = "AIR-002", Description = "Compresor de Aire Acondicionado", PartBrand = "Denso", UnitPrice = 950000, Stock = 2, MinimumStock = 1, StorageLocation = "J1", PartCategoryId = categories["Aire Acondicionado"] },

                // Luces e IluminaciÃ³n
                new Part { Code = "LUC-001", Description = "Bombillo HalÃ³geno H4 55/60W", PartBrand = "Osram", UnitPrice = 25000, Stock = 50, MinimumStock = 15, StorageLocation = "K1", PartCategoryId = categories["Luces e IluminaciÃ³n"] },
                new Part { Code = "LUC-002", Description = "Kit Bombillos LED H7 6000K", PartBrand = "Philips", UnitPrice = 180000, Stock = 20, MinimumStock = 5, StorageLocation = "K1", PartCategoryId = categories["Luces e IluminaciÃ³n"] },
                new Part { Code = "LUC-003", Description = "Foco Piloto Trasero T20 (x2)", PartBrand = "Bosch", UnitPrice = 15000, Stock = 40, MinimumStock = 10, StorageLocation = "K2", PartCategoryId = categories["Luces e IluminaciÃ³n"] },

                // CarrocerÃ­a
                new Part { Code = "CAR-001", Description = "Plumillas Limpiaparabrisas 22\"", PartBrand = "Valeo", UnitPrice = 35000, Stock = 40, MinimumStock = 10, StorageLocation = "L1", PartCategoryId = categories["CarrocerÃ­a"] },
                new Part { Code = "CAR-002", Description = "Grapas PlÃ¡sticas Retenedoras (x50)", PartBrand = "GenÃ©rico", UnitPrice = 20000, Stock = 30, MinimumStock = 10, StorageLocation = "L1", PartCategoryId = categories["CarrocerÃ­a"] },
                new Part { Code = "CAR-003", Description = "Espejo Retrovisor Lateral (Cristal)", PartBrand = "Alkar", UnitPrice = 65000, Stock = 15, MinimumStock = 5, StorageLocation = "L2", PartCategoryId = categories["CarrocerÃ­a"] }
            };

            context.Parts.AddRange(catalog);
            await context.SaveChangesAsync();
        }
    }
}





