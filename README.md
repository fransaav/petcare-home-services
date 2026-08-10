# PetCare Home Services - Modular Monolith (Sesión 3)

![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?style=flat&logo=dotnet)
![SQL Server](https://img.shields.io/badge/SQL_Server-2022-CC292B?style=flat&logo=microsoftsqlserver)
![Docker](https://img.shields.io/badge/Docker-Ready-2496ED?style=flat&logo=docker)

Bienvenido al repositorio de **PetCare Home Services**. Este proyecto representa el hito arquitectónico de la **Sesión 3**, donde hemos evolucionado desde un monolito acoplado hacia un **Monolito Modular Estricto**, estableciendo *Bounded Contexts* con aislamiento de datos. Esta arquitectura prepara el terreno para una futura extracción a microservicios.

## 🚀 Tecnologías Utilizadas

* **Framework:** .NET 10 (ASP.NET Core Web API)
* **ORM:** Entity Framework Core (Code-First con esquemas aislados)
* **Base de Datos:** Microsoft SQL Server (vía Docker)
* **Seguridad:** ASP.NET Core Identity
* **Arquitectura:** Monolito Modular Estricto (Proyectos por Dominio, DbContext por Módulo).

## 📦 Características Implementadas (Casos de Uso)

El monolito cubre el 100% de los requerimientos iniciales de negocio:

1. **Gestión de Perfiles y Mascotas:**
   * Creación de perfiles de mascotas considerando manejos especiales (`SpecialRequirements`).
   * Subida de registros de vacunación (Implementado mediante `IFileStorageService` preparado para evolución a Cloud Storage).
2. **Gestión de Reservas y Agenda:**
   * Reservas de servicios específicos (Veterinaria, Paseo, Grooming) con modalidad a domicilio.
   * **Calendario Dinámico:** Validación estricta de solapamiento de horarios y disponibilidad según la agenda de cada proveedor (`ProviderSchedule`).
   * Operaciones del proveedor (Aceptar, Completar, Rechazar reservas).
3. **Pagos y Promociones:**
   * Abstracción de pasarela de pagos (`IPaymentGatewayService`) lista para integrar Stripe/MercadoPago.
   * Motor de **Promociones (Nacionales y Locales)** con cálculo dinámico del precio final (`FinalPrice`) en base al alcance geográfico (`City`).
4. **Logística y Notificaciones:**
   * Sistema de **Notificaciones Síncronas** para confirmaciones y cambios de estado (Estructurado para evolucionar a *Domain Events* o *Outbox Pattern*).
   * **Servicios Geoespaciales:** Delegación de mapeo de rutas (Client-Side Routing) persistiendo coordenadas exactas (`Latitude`, `Longitude`) para ahorro de costos de API de Mapas en el servidor.

## 🏗️ Estructura del Proyecto (Bounded Contexts)

La solución ha abandonado las capas genéricas en favor de una segmentación por dominio estricta, lo que garantiza el aislamiento a nivel de compilación y datos:

* `PetCare.Api`: API Gateway / Host principal que delega a los módulos correspondientes.
* `PetCare.Modules`: Contiene los **Bounded Contexts** físicamente aislados en sus propios proyectos `.csproj`. Cada módulo gestiona su propia lógica y base de datos:
  * `Identity`: Gestión de perfiles y autenticación (Schema: `identity`).
  * `Pets`: Registros de mascotas (Schema: `pets`).
  * `Providers`: Disponibilidad y tarifas (Schema: `providers`).
  * `Booking`: Ciclo de vida de las citas (Schema: `booking`).
  * `Billing`: Pagos y transacciones (Schema: `billing`).
  * `Promotions`: Motor de marketing (Schema: `promotions`).
* `PetCare.BuildingBlocks`: Shared Kernel para utilidades transversales e interfaces base.

## 🛠️ Cómo Ejecutar el Proyecto (Local)

### Prerrequisitos
* [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) instalado.
* [Docker Desktop](https://www.docker.com/products/docker-desktop) en ejecución.
* EF Core CLI (`dotnet tool install --global dotnet-ef`).

### Pasos
1. **Levantar la Base de Datos:**
   ```bash
   cd Backend
   docker-compose up -d
   ```
   *Nota: La base de datos corre en el puerto `14333` para evitar conflictos locales.*

2. **Aplicar Migraciones:**
   ```bash
   dotnet ef database update --project PetCare.Infrastructure/PetCare.Infrastructure.csproj --startup-project PetCare.Api/PetCare.Api.csproj
   ```

3. **Ejecutar la API:**
   ```bash
   cd PetCare.Api
   dotnet run
   ```

4. **Explorar (Documentación API):**
   Visita `https://localhost:7196/scalar/v1` (o el puerto que asigne tu consola) para interactuar con los endpoints mediante la nueva interfaz de **Scalar**, una alternativa moderna y más limpia a Swagger UI.

---
*Este proyecto es parte del máster en Microservicios, Arquitectura Orientada a Eventos y Cloud-Native.*
