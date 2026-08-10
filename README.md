# PetCare Home Services - Modular Monolith & Event-Driven Architecture (Sesión 4)

![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?style=flat&logo=dotnet)
![SQL Server](https://img.shields.io/badge/SQL_Server-2022-CC292B?style=flat&logo=microsoftsqlserver)
![Docker](https://img.shields.io/badge/Docker-Ready-2496ED?style=flat&logo=docker)
![RabbitMQ](https://img.shields.io/badge/RabbitMQ-Event%20Bus-FF6600?style=flat&logo=rabbitmq)

Bienvenido al repositorio de **PetCare Home Services**. Este proyecto representa el hito arquitectónico de la **Sesión 4 (Enterprise Integration & Messaging)**. Hemos evolucionado nuestro Monolito Modular Estricto para incorporar una topología de comunicación asíncrona (Event-Driven), garantizando *loose coupling* entre los Bounded Contexts mediante un Message Broker.

## 🚀 Tecnologías Utilizadas

* **Framework:** .NET 10 (ASP.NET Core Web API)
* **Message Broker:** RabbitMQ (vía Docker)
* **Message Bus Abstraction:** MassTransit v8 (Pub/Sub, Retries, Prefetching)
* **ORM:** Entity Framework Core (Code-First con esquemas aislados)
* **Base de Datos:** Microsoft SQL Server (vía Docker)
* **Seguridad:** ASP.NET Core Identity
* **Arquitectura:** Monolito Modular con Event-Driven Architecture (EDA).

## 📦 Características de Integración Implementadas (Sesión 4)

1. **Arquitectura Orientada a Eventos:**
   * Definición de contratos de integración (`IEvent`) en el Shared Kernel (`PetCare.BuildingBlocks`).
   * Eliminación del acoplamiento síncrono duro entre módulos clave.

2. **RabbitMQ y MassTransit:**
   * Contenedor de RabbitMQ con consola de Management integrada en el flujo local (`docker-compose`).
   * Configuración centralizada de **MassTransit** en el Host API.
   * Uso del patrón **Publisher/Subscriber**: El módulo de `Booking` publica `BookingCreatedEvent`, y el módulo de `Billing` está suscrito de forma independiente.

3. **Resiliencia y Nomenclatura (Bonus):**
   * Configuración de un *Endpoint Name Formatter* customizado (`CustomEndpointNameFormatter`) para usar el sufijo estandarizado `-queue` en lugar de `-event`.
   * Políticas de resiliencia configuradas directamente en el broker: `PrefetchCount = 16` y `UseMessageRetry (3 intentos)`.

## 🏗️ Estructura del Proyecto (Bounded Contexts)

La solución está segmentada físicamente en proyectos `.csproj`. Cada módulo gestiona su propia lógica y persistencia, y ahora se comunican de forma reactiva:

* `PetCare.Api`: API Gateway / Host principal que delega a los módulos correspondientes e inicializa la conexión a RabbitMQ.
* `PetCare.Modules`: 
  * `Booking`: **(Publisher)** Maneja el ciclo de vida de la reserva y emite eventos de dominio.
  * `Billing`: **(Consumer)** Escucha eventos de nuevas reservas para generar la facturación.
  * `Identity`, `Pets`, `Providers`, `Promotions`: Otros Bounded Contexts lógicos (esquemas independientes).
* `PetCare.BuildingBlocks`: Shared Kernel para utilidades transversales (incluye los contratos de Eventos como `BookingCreatedEvent`).

## 🛠️ Cómo Ejecutar el Proyecto (Local)

### Prerrequisitos
* [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) instalado.
* [Docker Desktop](https://www.docker.com/products/docker-desktop) en ejecución.
* EF Core CLI (`dotnet tool install --global dotnet-ef`).

### Pasos
1. **Levantar la Infraestructura (BD y RabbitMQ):**
   ```bash
   cd Backend
   docker-compose up -d
   ```
   *Nota: SQL Server corre en el puerto `14333` y RabbitMQ expone su panel de administración en `15672`.*

2. **Aplicar Migraciones (Si aplica):**
   ```bash
   dotnet ef database update --project PetCare.Infrastructure/PetCare.Infrastructure.csproj --startup-project PetCare.Api/PetCare.Api.csproj
   ```

3. **Ejecutar la API:**
   ```bash
   cd PetCare.Api
   dotnet run
   ```

4. **Explorar (Consola RabbitMQ):**
   Visita `http://localhost:15672` (Credenciales por defecto: `guest` / `guest`). Podrás observar la creación automática del *Exchange* `BookingCreatedEvent` y la cola ruteada `booking-created-queue`.

5. **Explorar (Documentación API):**
   Visita `https://localhost:7196/scalar/v1` para interactuar con los endpoints mediante Scalar.

---
*Este proyecto es parte del máster en Microservicios, Arquitectura Orientada a Eventos y Cloud-Native.*
