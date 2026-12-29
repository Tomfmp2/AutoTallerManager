using Domain.Constants;
using Domain.Entities;
using Infrastructure.Data.Context;

namespace Infrastructure.Data.Seed;

/// <summary>Datos que el taller necesita para trabajar desde el primer arranque.</summary>
internal static class Catalogs
{
    public static readonly string[] AuditActions = [AuditTrail.Created, AuditTrail.Updated, AuditTrail.Deleted];

    public static readonly (string Name, string Description)[] Roles =
    [
        (RoleNames.Admin, "Administrador del sistema con acceso total"),
        (RoleNames.Mechanic, "Mecánico responsable de reparaciones"),
        (RoleNames.Receptionist, "Gestión de clientes, citas y recepción"),
        (RoleNames.Accountant, "Gestión financiera y facturación"),
        (RoleNames.Customer, "Propietario del vehículo")
    ];

    public static readonly OrderStatus[] OrderStatuses =
    [
        new() { Name = OrderStatusNames.Pending, Description = "Cita pedida, a la espera de que el jefe de taller la confirme" },
        new() { Name = OrderStatusNames.Scheduled, Description = "Cita confirmada con mecánico asignado" },
        new() { Name = OrderStatusNames.UnderReview, Description = "El jefe de taller revisa el diagnóstico del mecánico" },
        new() { Name = OrderStatusNames.Diagnosed, Description = "Diagnóstico listo para cotizar" },
        new() { Name = OrderStatusNames.AwaitingApproval, Description = "Cotización enviada al cliente" },
        new() { Name = OrderStatusNames.AwaitingPayment, Description = "El cliente aprobó y falta el pago" },
        new() { Name = OrderStatusNames.InProgress, Description = "Pago confirmado, el vehículo está en reparación" },
        new() { Name = OrderStatusNames.Completed, Description = "Trabajo terminado, el cliente puede recogerlo" },
        new() { Name = OrderStatusNames.Delivered, IsFinal = true, Description = "Vehículo entregado al cliente" },
        new() { Name = OrderStatusNames.Cancelled, IsFinal = true, Description = "Orden cancelada" },
        new() { Name = OrderStatusNames.NoShow, IsFinal = true, Description = "El cliente no llegó a la cita" }
    ];

    public static readonly (string Name, string Description)[] Specialties =
    [
        ("Mecánico automotriz general", "Motores, transmisión, frenos, suspensión (todo el vehículo)"),
        ("Mecánico eléctrico automotriz", "Sistemas eléctricos, baterías, alternadores, arranque, cableado"),
        ("Mecánico electrónico automotriz", "Computadoras vehiculares, sensores, sistemas de inyección, OBDII"),
        ("Mecánico de frenos", "Sistema de frenos ABS, discos, pastillas, líquido"),
        ("Mecánico de alineación y balanceo", "Ruedas, suspensión, dirección, geometría"),
        ("Mecánico de aire acondicionado", "Sistema de climatización, refrigerante, compresores"),
        ("Mecánico de transmisión/cajas", "Caja manual, automática, CVT, embrague"),
        ("Mecánico de motor", "Motor interno, pistones, culata, correa de tiempo"),
        ("Mecánico de vehículos eléctricos/híbridos", "Baterías de alta voltaje, motores eléctricos, sistemas de propulsión"),
        ("Mecánico de vehículos pesados", "Camiones, buses, tractocamiones"),
        ("Mecánico de motocicletas", "Motores de 2 ruedas"),
        ("Técnico electromecánico automotriz", "Combina mecánica + electricidad + electrónica"),
        (SpecialtyNames.WorkshopChief, "Gestiona operaciones completas del taller, diagnostica problemas difíciles"),
        ("Coordinador de servicio", "Coordina flujo de trabajo, asigna tareas a mecánicos")
    ];

    public static readonly (string Name, decimal Hours, decimal PricePerHour)[] ServiceTypes =
    [
        ("Mantenimiento Preventivo", 2.0m, 45000),
        ("Cambio de Aceite y Filtro", 1.0m, 40000),
        ("Alineación y Balanceo", 1.5m, 48000),
        ("Cambio de Frenos", 3.0m, 52000),
        ("Diagnóstico General", 1.5m, 35000),
        ("Reparación Motor", 6.0m, 55000),
        ("Sistema Eléctrico", 3.5m, 58000),
        ("Aire Acondicionado", 2.5m, 50000),
        ("Cambio de Suspensión", 4.0m, 53000),
        ("Latonería y Pintura", 8.0m, 60000),
        ("Cambio de Embrague", 5.0m, 55000),
        ("Revisión Previa a Viaje", 2.0m, 42000),
        ("Revisión General", 1.0m, 30000)
    ];

    public static readonly string[] PaymentMethods =
    [
        "Efectivo", "Tarjeta Crédito", "Tarjeta Débito", "Transferencia Bancaria", "NEQUI", "DaviPlata", "PSE"
    ];

    public static readonly string[] VehicleColors =
    [
        "Blanco", "Negro", "Rojo", "Azul", "Gris Plata", "Gris Oscuro", "Plateado",
        "Verde", "Beige", "Naranja", "Amarillo", "Marrón", "Bordó", "Blanco Perla"
    ];

    public static readonly Dictionary<string, string[]> VehicleModels = new()
    {
        ["Toyota"] = ["Corolla", "Camry", "Hilux", "RAV4", "Yaris", "Fortuner", "Land Cruiser", "Prius", "Etios", "Avanza"],
        ["Honda"] = ["Civic", "Accord", "CR-V", "HR-V", "Fit", "City", "Pilot", "Odyssey", "Ridgeline", "Jazz"],
        ["Chevrolet"] = ["Spark", "Onix", "Tracker", "Equinox", "Traverse", "Colorado", "Tahoe", "Captiva", "Cruze", "Blazer"],
        ["Renault"] = ["Logan", "Sandero", "Duster", "Stepway", "Koleos", "Kwid", "Captur", "Symbol", "Clio", "Megane"],
        ["Kia"] = ["Picanto", "Rio", "Cerato", "Sportage", "Sorento", "Carnival", "Telluride", "Stinger", "Soul", "Seltos"],
        ["Mazda"] = ["Mazda2", "Mazda3", "Mazda6", "CX-3", "CX-5", "CX-9", "CX-30", "MX-5", "BT-50", "CX-50"],
        ["Ford"] = ["Fiesta", "Focus", "Fusion", "Mustang", "Explorer", "Escape", "Ranger", "F-150", "EcoSport", "Edge"],
        ["Nissan"] = ["March", "Versa", "Sentra", "Altima", "Maxima", "X-Trail", "Pathfinder", "Frontier", "Murano", "Kicks"],
        ["Hyundai"] = ["i10", "i20", "Accent", "Elantra", "Tucson", "Santa Fe", "Creta", "Palisade", "Kona", "Venue"],
        ["Volkswagen"] = ["Polo", "Golf", "Jetta", "Passat", "Tiguan", "Touareg", "T-Cross", "T-Roc", "Amarok", "Virtus"],
        ["Suzuki"] = ["Alto", "Swift", "Baleno", "Vitara", "Jimny", "Ertiga", "Ciaz", "S-Cross", "Grand Vitara", "Ignis"],
        ["Fiat"] = ["Palio", "Siena", "Uno", "Cronos", "Pulse", "Toro", "Mobi", "Argo", "500", "Doblo"],
        ["Peugeot"] = ["106", "206", "207", "208", "308", "408", "3008", "5008", "Partner", "Expert"],
        ["BMW"] = ["Serie 1", "Serie 2", "Serie 3", "Serie 4", "Serie 5", "Serie 7", "X1", "X3", "X5", "X7"],
        ["Mercedes Benz"] = ["Clase A", "Clase C", "Clase E", "Clase S", "GLA", "GLC", "GLE", "GLB", "CLA", "AMG GT"]
    };

    public static readonly (string Code, string Name)[] DocumentTypes =
    [
        ("CC", "Cédula de Ciudadanía"),
        ("CE", "Cédula de Extranjería"),
        ("NIT", "Número de Identificación Tributaria"),
        ("PAS", "Pasaporte"),
        ("TI", "Tarjeta de Identidad")
    ];

    public static readonly string[] PartCategories =
    [
        "Aceites y Lubricantes", "Filtros", "Frenos", "Suspensión y Dirección", "Eléctricos", "Motor",
        "Transmisión", "Aire Acondicionado", "Carrocería", "Luces e Iluminación", "Neumáticos", "Baterías"
    ];

    public static readonly (string Category, string Code, string Description, string Brand, decimal Price, int Stock, int Minimum, string Location)[] Parts =
    [
        ("Aceites y Lubricantes", "LUB-001", "Aceite Sintético 5W-30 (Galón)", "Mobil 1", 185000, 45, 10, "A1"),
        ("Aceites y Lubricantes", "LUB-002", "Aceite Semi-Sintético 10W-40 (Galón)", "Castrol", 135000, 30, 10, "A1"),
        ("Aceites y Lubricantes", "LUB-003", "Aceite Mineral 20W-50 (Cuarto)", "Motul", 25000, 100, 20, "A2"),
        ("Aceites y Lubricantes", "LUB-004", "Líquido de Frenos DOT 4 (500ml)", "Bosch", 28000, 60, 15, "A2"),
        ("Aceites y Lubricantes", "LUB-005", "Refrigerante Anticongelante Verde (Galón)", "Prestone", 45000, 50, 15, "A3"),
        ("Filtros", "FIL-001", "Filtro de Aceite Metálico Estándar", "Fram", 22000, 120, 30, "B1"),
        ("Filtros", "FIL-002", "Filtro de Aire de Cabina (Polen)", "K&N", 45000, 40, 10, "B1"),
        ("Filtros", "FIL-003", "Filtro de Combustible en Línea", "Motorcraft", 35000, 55, 15, "B2"),
        ("Filtros", "FIL-004", "Filtro de Aire Motor Seco", "Mahle", 38000, 80, 20, "B2"),
        ("Frenos", "FRE-001", "Juego Pastillas de Freno Delanteras (Cerámica)", "Brembo", 160000, 25, 8, "C1"),
        ("Frenos", "FRE-002", "Juego Zapatas de Freno Traseras", "Bosch", 120000, 20, 5, "C1"),
        ("Frenos", "FRE-003", "Disco de Freno Ventilado Delantero", "TRW", 210000, 15, 4, "C2"),
        ("Frenos", "FRE-004", "Cilindro Maestro de Freno", "Aisin", 320000, 5, 2, "C2"),
        ("Suspensión y Dirección", "SUS-001", "Amortiguador Delantero Gas", "Monroe", 250000, 16, 4, "D1"),
        ("Suspensión y Dirección", "SUS-002", "Amortiguador Trasero Aceite", "KYB", 210000, 18, 4, "D1"),
        ("Suspensión y Dirección", "SUS-003", "Terminal de Dirección Izquierdo", "Moog", 65000, 30, 8, "D2"),
        ("Suspensión y Dirección", "SUS-004", "Buje de Tijera Inferior", "Delphi", 45000, 50, 12, "D2"),
        ("Suspensión y Dirección", "SUS-005", "Rodamiento de Rueda Delantero", "SKF", 140000, 20, 5, "D3"),
        ("Eléctricos", "ELE-001", "Alternador 12V 90A", "Valeo", 580000, 4, 2, "E1"),
        ("Eléctricos", "ELE-002", "Motor de Arranque 1.2kW", "Denso", 450000, 6, 2, "E1"),
        ("Eléctricos", "ELE-003", "Sensor de Oxígeno (Sonda Lambda)", "Bosch", 185000, 15, 4, "E2"),
        ("Eléctricos", "ELE-004", "Bomba de Combustible Eléctrica", "Delphi", 280000, 8, 3, "E2"),
        ("Motor", "MOT-001", "Kit Banda de Distribución + Tensor", "Gates", 320000, 10, 3, "F1"),
        ("Motor", "MOT-002", "Bomba de Agua con Empaque", "Aisin", 195000, 12, 3, "F1"),
        ("Motor", "MOT-003", "Juego de Bujías Iridium (x4)", "NGK", 150000, 40, 10, "F2"),
        ("Motor", "MOT-004", "Bobina de Encendido", "Denso", 135000, 25, 6, "F2"),
        ("Motor", "MOT-005", "Empaque Culata", "Fel-Pro", 95000, 15, 4, "F3"),
        ("Transmisión", "TRA-001", "Kit de Embrague (Prensa, Disco, Balinera)", "LUK", 650000, 5, 2, "G1"),
        ("Transmisión", "TRA-002", "Cilindro Esclavo de Embrague", "Sachs", 145000, 8, 2, "G1"),
        ("Transmisión", "TRA-003", "Aceite de Transmisión Manual 75W-90 (Cuarto)", "Motul", 42000, 30, 10, "G2"),
        ("Transmisión", "TRA-004", "Junta Homocinética (Punta Eje)", "SKF", 180000, 12, 3, "G2"),
        ("Baterías", "BAT-001", "Batería Libre Mantenimiento 12V 42Ah", "Mac", 250000, 15, 5, "H1"),
        ("Baterías", "BAT-002", "Batería Alto Desempeño 12V 65Ah", "Bosch", 380000, 10, 3, "H1"),
        ("Baterías", "BAT-003", "Batería Start-Stop AGM 12V 70Ah", "Varta", 650000, 4, 1, "H2"),
        ("Neumáticos", "NEU-001", "Llanta 185/65 R15 88H", "Michelin", 320000, 20, 8, "I1"),
        ("Neumáticos", "NEU-002", "Llanta 205/55 R16 91V", "Bridgestone", 410000, 16, 8, "I1"),
        ("Neumáticos", "NEU-003", "Llanta SUV 225/65 R17 102T", "Goodyear", 580000, 12, 4, "I2"),
        ("Neumáticos", "NEU-004", "Llanta Todo Terreno 265/70 R16", "BFGoodrich", 750000, 8, 4, "I2"),
        ("Aire Acondicionado", "AIR-001", "Gas Refrigerante R134a (Cilindro 1kg)", "Dupont", 110000, 10, 3, "J1"),
        ("Aire Acondicionado", "AIR-002", "Compresor de Aire Acondicionado", "Denso", 950000, 2, 1, "J1"),
        ("Luces e Iluminación", "LUC-001", "Bombillo Halógeno H4 55/60W", "Osram", 25000, 50, 15, "K1"),
        ("Luces e Iluminación", "LUC-002", "Kit Bombillos LED H7 6000K", "Philips", 180000, 20, 5, "K1"),
        ("Luces e Iluminación", "LUC-003", "Foco Piloto Trasero T20 (x2)", "Bosch", 15000, 40, 10, "K2"),
        ("Carrocería", "CAR-001", "Plumillas Limpiaparabrisas 22\"", "Valeo", 35000, 40, 10, "L1"),
        ("Carrocería", "CAR-002", "Grapas Plásticas Retenedoras (x50)", "Genérico", 20000, 30, 10, "L1"),
        ("Carrocería", "CAR-003", "Espejo Retrovisor Lateral (Cristal)", "Alkar", 65000, 15, 5, "L2")
    ];
}
