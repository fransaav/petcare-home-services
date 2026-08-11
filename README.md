# PetCare Home Services - Microservices Deep Dive (Sesión 6)

![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?style=flat&logo=dotnet)
![SQL Server](https://img.shields.io/badge/SQL_Server-2022-CC292B?style=flat&logo=microsoftsqlserver)
![Docker](https://img.shields.io/badge/Docker-Ready-2496ED?style=flat&logo=docker)
![RabbitMQ](https://img.shields.io/badge/RabbitMQ-Event%20Bus-FF6600?style=flat&logo=rabbitmq)

Bienvenido al repositorio de **PetCare Home Services**. Este proyecto representa el hito arquitectónico de la **Sesión 6 (Microservices Deep Dive: Splitting the Monolith, Bounded Contexts, and Data Isolation)**. Hemos evolucionado nuestro sistema desde un Monolito Modular con Event-Driven Architecture hacia un ecosistema **Distribuido**, realizando la extracción física de un dominio crítico en su propio microservicio.

## 🚀 Tecnologías Utilizadas

* **Framework:** .NET 10 (ASP.NET Core Web API)
* **Message Broker:** RabbitMQ (vía Docker)
* **Message Bus Abstraction:** MassTransit v8 (Pub/Sub, Sagas)
* **ORM:** Entity Framework Core (Code-First)
* **Base de Datos:** Microsoft SQL Server (vía Docker, Múltiples bases de datos lógicas)
* **Arquitectura:** Arquitectura Distribuida (Monolito Core + Microservicio Extraído)

## 📦 Características de Integración Implementadas (Sesión 6)

1. **Extracción Física del Monolito:**
   * El módulo de **Billing (Facturación/Pagos)** ha sido extraído físicamente del Monolito Core hacia su propio microservicio independiente (`PetCare.Services.Billing.Api`).
   * Eliminación de dependencias síncronas (controladores y DbContexts) entre el monolito y el nuevo microservicio.

2. **Aislamiento de Datos (Data Isolation):**
   * El monolito opera sobre su base de datos principal, mientras que el nuevo microservicio de Billing opera sobre una base de datos lógica dedicada (`PetCare_BillingDb`).
   * No existen uniones (JOINs) transaccionales entre los datos del monolito y Billing; toda la consistencia es asíncrona.

3. **Comunicación por Eventos y Orquestación (Sagas):**
   * El monolito (módulo `Booking`) actúa como Orquestador usando `MassTransit StateMachine`.
   * El monolito envía comandos (`ProcessPaymentCommand`) a través de RabbitMQ hacia el microservicio de Billing.
   * El microservicio de Billing procesa de forma aislada y publica eventos (`PaymentProcessedEvent`) de vuelta al Bus para que el Orquestador continúe el flujo de la reserva.

## 🏗️ Estructura del Proyecto

La solución ahora es distribuida. Cuenta con dos unidades de despliegue principales y paquetes compartidos:

* `PetCare.Api`: **Core Backend (Monolith)**. API Gateway y Host principal. Alberga los módulos de `Booking`, `Identity`, `Pets`, `Providers` y `Promotions`.
* `PetCare.Services.Billing.Api`: **Billing Microservice**. Nuevo servicio independiente de despliegue y escalamiento exclusivo para pagos y facturación.
* `PetCare.BuildingBlocks`: Shared Kernel para utilidades transversales (incluye los contratos de Eventos y Comandos compartidos).
* `Diagrams/`: Contiene los diagramas C4 (C1, C2, C3) y diagramas de secuencia/estados en formato PlantUML detallando la arquitectura y la Saga de Reservas.

## 🛠️ Cómo Ejecutar el Proyecto (Local)

### Prerrequisitos
* [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) instalado.
* [Docker Desktop](https://www.docker.com/products/docker-desktop) en ejecución.

### Pasos
1. **Levantar la Infraestructura (BD y RabbitMQ):**
   ```bash
   cd Backend
   docker-compose up -d
   ```
   *Nota: SQL Server corre en el puerto `14333` y RabbitMQ expone su panel de administración en `15672`.*

2. **Ejecutar el Core Backend (Monolito):**
   En una terminal:
   ```bash
   cd Backend/PetCare.Api
   dotnet run
   ```

3. **Ejecutar el Microservicio de Billing:**
   En otra terminal:
   ```bash
   cd Backend/PetCare.Services.Billing.Api
   dotnet run
   ```

4. **Explorar (Documentación API):**
   Visita las URLs generadas en consola para ambas APIs y accede a `/scalar/v1` para interactuar con los endpoints de manera visual a través de Scalar.

---
*Este proyecto es parte del máster en Microservicios, Arquitectura Orientada a Eventos y Cloud-Native.*
