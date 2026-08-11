# PetCare Home Services - Advanced Distributed Architectures (Sesión 7)

![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?style=flat&logo=dotnet)
![SQL Server](https://img.shields.io/badge/SQL_Server-2022-CC292B?style=flat&logo=microsoftsqlserver)
![Docker](https://img.shields.io/badge/Docker-Ready-2496ED?style=flat&logo=docker)
![RabbitMQ](https://img.shields.io/badge/RabbitMQ-Event%20Bus-FF6600?style=flat&logo=rabbitmq)
![YARP](https://img.shields.io/badge/YARP-API%20Gateway-512BD4?style=flat&logo=dotnet)

Bienvenido al repositorio de **PetCare Home Services**. Este proyecto representa el hito arquitectónico de la **Sesión 7 (Advanced Distributed Architectures)**. Hemos evolucionado nuestro ecosistema distribuido incorporando un **API Gateway (YARP)** como punto único de entrada y hemos migrado la orquestación de la ejecución local a una configuración 100% **Cloud-Native** mediante Docker Compose.

## 🚀 Tecnologías Utilizadas

* **Framework:** .NET 10 (ASP.NET Core Web API)
* **API Gateway:** YARP (Yet Another Reverse Proxy)
* **Message Broker:** RabbitMQ (vía Docker)
* **Message Bus Abstraction:** MassTransit v8 (Pub/Sub, Sagas)
* **ORM:** Entity Framework Core (Code-First)
* **Base de Datos:** Microsoft SQL Server (vía Docker, Múltiples bases de datos lógicas)
* **Arquitectura:** Distributed Architecture & Cloud-Native Operations (Gateway Routing, Docker Compose)

## 📦 Características de Integración Implementadas (Sesión 7)

1. **Extracción Física del Monolito:**
   * El módulo de **Billing (Facturación/Pagos)** ha sido extraído físicamente del Monolito Core hacia su propio microservicio independiente (`PetCare.Services.Billing.Api`).
   * Eliminación de dependencias síncronas (controladores y DbContexts) entre el monolito y el nuevo microservicio.

2. **Aislamiento de Datos (Data Isolation):**
   * El monolito opera sobre su base de datos principal, mientras que el nuevo microservicio de Billing opera sobre una base de datos lógica dedicada (`PetCare_BillingDb`).
   * No existen uniones (JOINs) transaccionales entre los datos del monolito y Billing; toda la consistencia es asíncrona.

3. **Comunicación por Eventos y Orquestación (Sagas):**
   * El monolito (módulo `Booking`) actúa como Orquestador usando `MassTransit StateMachine`.
   * El monolito envía comandos a través de RabbitMQ hacia el microservicio de Billing, el cual responde de manera asíncrona.

4. **API Gateway (Novedad Sesión 7):**
   * Introducción de un único punto de acceso (`PetCare.ApiGateway`) construido con YARP.
   * Enrutamiento transparente hacia los backends subyacentes (Monolito o microservicio de Billing) basado en patrones de rutas de las URL (ej. `/api/payments/**`).
   * Despliegue contenerizado unificado bajo Docker Compose utilizando resolución de nombres DNS internos.

## 🏗️ Estructura del Proyecto

La solución ahora es Cloud-Native. Cuenta con tres unidades de despliegue y paquetes compartidos:

* `PetCare.ApiGateway`: **API Gateway**. Punto de entrada (Reverse Proxy) que oculta la topología interna.
* `PetCare.Api`: **Core Backend (Monolith)**. Alberga los módulos de `Booking`, `Identity`, `Pets`, `Providers` y `Promotions`.
* `PetCare.Services.Billing.Api`: **Billing Microservice**. Nuevo servicio independiente de despliegue y escalamiento exclusivo para pagos y facturación.
* `PetCare.BuildingBlocks`: Shared Kernel para utilidades transversales (incluye los contratos de Eventos y Comandos compartidos).
* `Diagrams/`: Contiene los diagramas C4 (C1, C2, C3) y diagramas de secuencia/estados en formato PlantUML detallando la arquitectura y la Saga de Reservas.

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
   *Nota: La primera ejecución descargará y construirá las imágenes de .NET. SQL Server expone el puerto `14333`, RabbitMQ el `15672` (panel admin), y el API Gateway es el único servicio Web que expone su puerto (`5000`) hacia tu máquina.*

2. **Probar el API Gateway:**
   Todas las peticiones ahora pasan por el puerto `5000`.
   - Llama a `http://localhost:5000/api/pets` (Se ruteará al Monolito).
   - Llama a `http://localhost:5000/api/payments` (Se ruteará al microservicio Billing).

3. **Ver logs de un contenedor (Opcional):**
   ```bash
   docker logs petcare_api_gateway -f
   ```

---
*Este proyecto es parte del máster en Microservicios, Arquitectura Orientada a Eventos y Cloud-Native.*
