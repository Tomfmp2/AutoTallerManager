# AutoTallerManager

[![CI](https://github.com/Tomfmp2/AutoTallerManager-/actions/workflows/ci.yml/badge.svg)](https://github.com/Tomfmp2/AutoTallerManager-/actions/workflows/ci.yml)

Lleva el trabajo de un taller de carros, de la cita a la factura. El cliente pide la cita, el mecánico diagnostica, el jefe de taller lo revisa, recepción cobra y el carro vuelve con su dueño. Cada quien entra con su cuenta y ve lo que le toca.

API en C# con .NET 10 y PostgreSQL. Web en React y TypeScript.

![El cliente revisa la factura antes de aprobarla](docs/cliente.png)

## Verlo funcionando

Solo hace falta Docker.

```bash
git clone https://github.com/Tomfmp2/AutoTallerManager-.git
cd AutoTallerManager-
docker compose up --build
```

Abre <http://localhost:8085>. Trae un taller de ejemplo con 36 órdenes, al menos una en cada estado. La contraseña es `Taller2026*` para todas las cuentas:

| Cuenta | Qué puede probar |
| --- | --- |
| `cliente@example.com` | Aprobar o rechazar la factura de su Renault Logan y pedir otra cita |
| `jefe@autotallermanager.com` | Asignar mecánico a una cita y aprobar un diagnóstico |
| `mecanico@autotallermanager.com` | Diagnosticar un carro y terminar una reparación |
| `recepcion@autotallermanager.com` | Generar facturas, cobrar y entregar |
| `contador@autotallermanager.com` | Ver lo cobrado y lo que falta por cobrar |
| `admin@autotallermanager.com` | Todo lo de recepción, las cuentas y el historial de cambios |

Para borrar los datos y empezar de nuevo: `docker compose down -v`.

## El recorrido de una orden

```mermaid
stateDiagram-v2
    state "Diagnóstico listo" as Lista
    state "En revisión" as Revision
    state "Por aprobar" as Aprobar
    state "Esperando pago" as Pago
    state "En proceso" as Proceso
    [*] --> Pendiente: el cliente pide la cita
    Pendiente --> Programada: el jefe asigna mecánico
    Programada --> Revision: el mecánico diagnostica
    Revision --> Lista: el jefe aprueba
    Lista --> Aprobar: recepción genera la factura
    Aprobar --> Revision: el cliente la rechaza
    Aprobar --> Pago: el cliente la aprueba
    Pago --> Proceso: recepción registra el pago
    Proceso --> Completada: el mecánico termina
    Completada --> Entregada
```

Hasta el pago, la orden se puede cancelar; si el cliente no llega a la cita, se cierra. Los pasos permitidos están en un solo archivo, [`OrderWorkflow.cs`](Domain/Rules/OrderWorkflow.cs), y ninguna pantalla puede saltárselos.

![El jefe de taller corrige el diagnóstico del mecánico](docs/jefe-de-taller.png)

![Historial de cambios: quién, cuándo y qué decía antes](docs/historial.png)

En el taller se usa con el teléfono en la mano, así que todas las pantallas funcionan también ahí:

<img src="docs/telefono.png" width="260" alt="La reparación en curso vista desde el teléfono del mecánico">

## Decisiones

- **Los repuestos salen del inventario al pagar, no al cotizar.** Cada repuesto lleva un número de versión: si dos órdenes quieren el último a la vez, solo un pago se guarda y la otra factura sigue sin cobrar.
- **El historial de cambios se guarda en la misma transacción que el cambio.** Lo escribe el `DbContext`, así que ningún caso de uso puede olvidarlo. Contraseñas y tokens nunca se copian ahí.
- **La sesión no queda al alcance de JavaScript.** El token dura 15 minutos y vive en memoria. El que lo renueva va en una cookie `HttpOnly`, sirve una sola vez, y en la base solo se guarda su huella SHA-256.
- **Los permisos los decide la API.** La web oculta lo que no te toca, pero hay pruebas de qué rol entra a qué ruta y de cuáles son públicas.
- **La entrega estimada cuenta horas de taller abierto.** Un trabajo de cinco horas que empieza a las 3 p. m. se promete para el día siguiente.
- **Las citas se interpretan en hora de Colombia** y se guardan en UTC, sin depender de dónde esté el servidor.

## El código

```text
Domain/          Entidades y reglas: estados, horario y cálculo de la factura
Application/     Un caso de uso por carpeta, con su validación
Infrastructure/  PostgreSQL, sesiones, Google y datos de ejemplo
Api/             Rutas, permisos y límites de peticiones
Web/             React, TypeScript y Tailwind
Tests/           Pruebas unitarias y de integración
```

Las dependencias apuntan hacia `Domain`, que no conoce ni la base de datos ni la web.

## Desarrollo

Con .NET 10, Node 24 y Docker:

```bash
docker compose up -d db          # PostgreSQL en el puerto 5440
dotnet run --project Api         # API en http://localhost:5219, con Swagger en /swagger
cd Web && npm ci && npm run dev  # Web en http://localhost:5173
```

```bash
dotnet test                      # 61 pruebas; necesita Docker
```

Las de integración levantan su propio PostgreSQL y recorren la API por HTTP: una orden completa, cinco pagos a la vez de la misma factura, la matriz de permisos y las sesiones.

## Configuración

Se pasa por variables de entorno o `appsettings.json`.

| Variable | Para qué |
| --- | --- |
| `ConnectionStrings__DefaultConnection` | Conexión a PostgreSQL |
| `Jwt__Key` | Clave de las sesiones, de 32 caracteres o más. Si falta, se crea una al arrancar y las sesiones terminan al reiniciar |
| `Seed__AdminPassword` | Contraseña del primer administrador en una instalación real |
| `Seed__Demo` | `true` carga el taller de ejemplo |
| `Google__ClientId` | Muestra «Entrar con Google». Sin ella, el botón no aparece |
| `Session__AllowHttp` | `true` solo para abrirlo sin HTTPS en tu equipo |

## Lo que no hace

- El pago se registra a mano: no hay pasarela.
- La factura es un documento interno, no la factura electrónica de la DIAN.
- Los avisos salen dentro del programa; no envía correos.
