# 
    AutoTallerManager

<div align="center">
  <img src="https://img.shields.io/badge/.NET-10.0-blue.svg" alt=".NET 10" />
  <img src="https://img.shields.io/badge/React-Vite-blue.svg" alt="React" />
  <img src="https://img.shields.io/badge/PostgreSQL-Database-blue.svg" alt="PostgreSQL" />
</div>

<br />

AutoTallerManager es una plataforma integral desarrollada para la administracion y operacion de talleres automotrices. El sistema esta compuesto por una API RESTful desarrollada bajo los principios de Clean Architecture en ASP.NET Core, y un cliente frontend moderno construido con React y Vite.

## Requisitos Previos

Para poder ejecutar este proyecto localmente, asegurese de tener el siguiente software instalado en su maquina:

* **.NET SDK 10.0:** Requerido para compilar y ejecutar el backend.
* **Node.js (v18 o superior):** Requerido para instalar dependencias y ejecutar el servidor de desarrollo del frontend.
* **PostgreSQL:** Requerido como motor de base de datos.
* **Git:** Requerido para clonar el repositorio.

---

## Configuracion de la Base de Datos

El sistema cuenta con una logica automatizada de migraciones y siembra de datos (seeding). No es necesario ejecutar scripts SQL manualmente; la aplicacion se encarga de crear la base de datos e insertar los catalogos y usuarios por defecto durante la primera ejecucion.

1. Abra su cliente de PostgreSQL (pgAdmin, psql, DBeaver).
2. Asegurese de que el servicio de PostgreSQL este en ejecucion.
3. El proyecto se conectara a la base de datos usando la cadena de conexion especificada en el backend.

---

## Instalacion y Ejecucion del Backend (API)

Siga estos pasos desde la raiz del proyecto para iniciar la API.

### 1. Clonar el repositorio

Si no lo ha hecho aun, clone el proyecto en su computadora:

```bash
git clone https://github.com/Tomfmp2/AutoTallerManager-.git
cd AutoTallerManager
```

### 2. Configurar Cadena de Conexion

Navegue al archivo de configuracion principal ubicado en la carpeta `Api`:
`Api/appsettings.json`

Verifique que el valor de `DefaultConnection` apunte correctamente a su servidor local de PostgreSQL. Un ejemplo de cadena de conexion valida es:

```json
"ConnectionStrings": {
  "DefaultConnection": "Host=localhost;Port=5432;Database=AutoTallerDB;Username=postgres;Password=tu_contraseña"
}
```

*Asegurese de cambiar "tu_contraseña" por la clave real de su servidor PostgreSQL local.*

### 3. Ejecutar el Servidor

En una terminal ubicada en la raiz del proyecto, ejecute el siguiente comando:

```bash
dotnet run --project Api/Api.csproj
```

**Resultado Esperado:**
El sistema compilara el proyecto, creara la base de datos en PostgreSQL si esta no existe, aplicara las tablas y llenara los datos iniciales. El servidor quedara expuesto en los puertos HTTP/HTTPS locales (por defecto `http://localhost:5219` o similar). La terminal debe indicar `Application started`.

---

## Instalacion y Ejecucion del Frontend (Cliente Desktop)

Siga estos pasos para iniciar la interfaz de usuario grafica. Necesitara abrir una nueva ventana de la terminal.

### 1. Navegar al directorio del Cliente

Abra una segunda terminal en la raiz del proyecto y navegue hacia el directorio del frontend:

```bash
cd Client.Desktop
```

### 2. Instalar Dependencias

Ejecute el comando de instalacion usando NPM para descargar los paquetes necesarios:

```bash
npm install
```

### 3. Iniciar el Servidor de Desarrollo

Una vez instaladas las dependencias, inicie la aplicacion de React usando Vite:

```bash
npm run dev
```

**Resultado Esperado:**
La terminal mostrara un enlace local (usualmente `http://localhost:5173`). Abra este enlace en su navegador web preferido para visualizar el panel de inicio de sesion de AutoTallerManager.

---

## Credenciales de Acceso por Defecto

En la primera ejecucion, la base de datos creara ciertos usuarios automaticamente para facilitar sus pruebas. Puede iniciar sesion en el Frontend utilizando las siguientes credenciales de administrador:

* **Correo:** admin@taller.com
* **Contrasena:** Admin123*

*(Nota: Estas credenciales fueron sembradas por la configuracion inicial. Si las modifico posteriormente, utilice sus credenciales actualizadas).*

---

## Estructura del Proyecto (Clean Architecture)

El proyecto backend se divide logicamente en capas independientes para facilitar su mantenimiento y evitar el acoplamiento:

* **Domain:** Entidades principales y logica pura del negocio (Ej. Vehiculos, Ordenes, Clientes).
* **Application:** Contiene los casos de uso, handlers, comandos y consultas (CQRS), validaciones e interfaces de repositorio.
* **Infrastructure:** Implementacion de Entity Framework Core, DbContext, migraciones, persistencia en BD y servicios externos.
* **Api:** Capa de presentacion, controladores RESTful, Middlewares (filtros de paginacion, interceptores) e inyeccion de dependencias.
* **Client.Desktop:** Capa de presentacion frontend (UI) desarrollada de manera desacoplada en React.

---

## Soporte y Comandos Adicionales

### Limpieza Completa (Reinicio de BD)

Si en algun momento desea limpiar completamente el sistema e iniciar de cero:

1. Detenga la ejecucion del comando `dotnet run`.
2. Conectese a PostgreSQL y elimine la base de datos `AutoTallerDB` usando `DROP DATABASE "AutoTallerDB";`.
3. Vuelva a ejecutar `dotnet run --project Api/Api.csproj`. El sistema la creara y volvera a insertar los datos sembrados originales.
