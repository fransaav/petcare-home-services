# PetCare Home Services - Cloud-Native Operations & CQRS (Sesión 8)

![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?style=flat&logo=dotnet)
![SQL Server](https://img.shields.io/badge/SQL_Server-2022-CC292B?style=flat&logo=microsoftsqlserver)
![Docker](https://img.shields.io/badge/Docker-Ready-2496ED?style=flat&logo=docker)
![RabbitMQ](https://img.shields.io/badge/RabbitMQ-Event%20Bus-FF6600?style=flat&logo=rabbitmq)
![YARP](https://img.shields.io/badge/YARP-API%20Gateway-512BD4?style=flat&logo=dotnet)
![MediatR](https://img.shields.io/badge/MediatR-CQRS-512BD4?style=flat&logo=dotnet)

Bienvenido al repositorio de **PetCare Home Services**. Este proyecto representa el hito arquitectónico de la **Sesión 8 (Cloud-Native Operations & Selection)**. Hemos evolucionado nuestro ecosistema distribuido implementando el patrón **CQRS (Command Query Responsibility Segregation)** para separar estrictamente las operaciones de lectura y escritura, preparando el terreno para escalar los modelos de forma independiente y optimizar el rendimiento.

## 🚀 Tecnologías Utilizadas

* **Framework:** .NET 10 (ASP.NET Core Web API)
* **API Gateway:** YARP (Yet Another Reverse Proxy)
* **Message Broker:** RabbitMQ (vía Docker)
* **Message Bus Abstraction:** MassTransit v8 (Pub/Sub, Sagas)
* **CQRS / Mediator:** MediatR
* **ORM:** Entity Framework Core (Code-First)
* **Base de Datos:** Microsoft SQL Server (vía Docker, Múltiples bases de datos lógicas)
* **Arquitectura:** Distributed Architecture & Cloud-Native Operations (CQRS, Gateway Routing, Docker Compose)

## 📦 Características de Integración Implementadas

1. **Implementación de CQRS (Novedad Sesión 8):**
   * El módulo de **Booking (Reservas)** ha sido refactorizado para separar estrictamente comandos y consultas utilizando **MediatR**.
   * **Write Model (Commands):** Validaciones complejas, cálculo de reglas de negocio y mutación del estado son encapsulados en *Command Handlers*.
   * **Read Model (Queries):** Optimizados para la lectura utilizando proyecciones y Entity Framework Core con `AsNoTracking()`.
   * Los controladores (`ServiceBookingsController`) ahora son adaptadores extremadamente delgados que únicamente despachan comandos y consultas.

2. **Extracción Física del Monolito:**
   * El módulo de **Billing (Facturación/Pagos)** opera como un microservicio independiente (`PetCare.Services.Billing.Api`).
   * Eliminación de dependencias síncronas entre el monolito y el nuevo microservicio.

3. **Aislamiento de Datos (Data Isolation):**
   * El monolito opera sobre su base de datos principal, mientras que el nuevo microservicio de Billing opera sobre una base de datos lógica dedicada (`PetCare_BillingDb`).

4. **Comunicación por Eventos y Orquestación (Sagas):**
   * El monolito actúa como Orquestador usando `MassTransit StateMachine`.
   * Envía comandos asíncronos a través de RabbitMQ hacia el microservicio de Billing para procesar pagos de reservas.

5. **API Gateway:**
   * Un único punto de acceso (`PetCare.ApiGateway`) construido con YARP.
   * Enrutamiento transparente hacia los backends subyacentes (Monolito o microservicio de Billing) basado en patrones de rutas de las URL (ej. `/api/payments/**`).

## 🏗️ Estructura del Proyecto

La solución cuenta con tres unidades de despliegue principales y un paquete compartido:

* `PetCare.ApiGateway`: **API Gateway**. Punto de entrada (Reverse Proxy) que oculta la topología interna.
* `PetCare.Api`: **Core Backend (Monolith)**. Alberga los módulos de `Booking`, `Identity`, `Pets`, `Providers` y `Promotions`.
* `PetCare.Services.Billing.Api`: **Billing Microservice**. Nuevo servicio independiente de despliegue y escalamiento exclusivo para pagos y facturación.
* `PetCare.BuildingBlocks`: Shared Kernel para utilidades transversales (incluye los contratos de Eventos y Comandos compartidos).
* `Diagrams/`: Contiene los diagramas C4 y de secuencia.

## 🛠️ Cómo Ejecutar el Proyecto (Local)

### Prerrequisitos
* [Docker Desktop](https://www.docker.com/products/docker-desktop) instalado y en ejecución.

### Pasos
1. **Levantar toda la infraestructura (BD, Rabbit, Monolito, Billing, Gateway):**
   Abre una terminal en el directorio raíz del backend y construye/levanta los contenedores:
   ```bash
   cd Backend
   docker-compose up --build -d
   ```
   *Nota: La primera ejecución descargará y construirá las imágenes de .NET. SQL Server expone el puerto `14333`, RabbitMQ el `15672` (panel admin), y el API Gateway expone su puerto (`5000`) hacia tu máquina.*

2. **Probar el API Gateway:**
   Todas las peticiones pasan por el puerto `5000`.
   - Llama a `http://localhost:5000/api/servicebookings` (Se enrutará al Monolito, ejecutando la Query de MediatR).
   - Llama a `http://localhost:5000/api/payments` (Se enrutará al microservicio Billing).

3. **Ver logs de un contenedor (Opcional):**
   ```bash
   docker logs petcare_api_gateway -f
   ```

---
*Este proyecto es parte del máster en Microservicios, Arquitectura Orientada a Eventos y Cloud-Native.*
