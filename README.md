# **Warehouse Control System (WCS) \- Core Routing Engine 🏭**

A high-performance, event-driven Warehouse Control System (WCS) MVP built with **.NET 9**. This project simulates the core routing engine of an automated warehouse, making sub-millisecond physical routing decisions (O(1) complexity) using Graph Theory and publishing them asynchronously via a Pub/Sub architecture.

## **🏗️ System Architecture**

The system is designed as a distributed choreography of microservices, decoupled by **RabbitMQ** to ensure high availability and zero-latency routing physical calculations.

* **Client Gateway (API):** REST endpoint representing an external ERP/WMS registering incoming boxes and their final physical destinations.  
* **Routing Engine:** The algorithmic brain. Maintains an in-memory graph representation of the warehouse topology. It listens to PLC laser scans and instantly calculates the next optimal diversion using O(1) dictionary lookups.  
* **PLC Emulator:** Simulates the physical plant (conveyor belts, lasers, and diversion rollers) by generating telemetry data and physical events.  
* **Telemetry Worker:** Applies the *Wire-Tap* pattern. Subscribes to all physical events (Scans) and algorithmic decisions (Diverts) and persists the audit trail to SQL Server asynchronously using Entity Framework Core 9, without impacting the latency of the physical plant.

## **🚀 Quick Start (Zero-Friction Deployment)**

The entire ecosystem (Messaging Broker, Database, and 4 Microservices) is fully containerized. You can boot the virtual plant with a single command.

### **Prerequisites**

* Docker & Docker Compose installed.

### **Run the System**

1. Clone the repository:  
   git clone \[https://github.com/your-username/eda\_project1.git\](https://github.com/your-username/eda\_project1.git)  
   cd eda\_project1

2. Build and boot the infrastructure:  
   docker-compose up \--build \-d

### **Observe the Magic**

Once the containers are healthy, the **PLC Emulator** will automatically start generating physical boxes.

**1\. Live Logs:** Watch the microservices interact in real-time:

docker-compose logs \-f routing-engine plc-emulator

**2\. Asynchronous Telemetry Audit:** The Telemetry Worker automatically applied EF Core Migrations and is persisting the flow. You can verify the data directly inside the SQL Server container:

docker exec \-it wcs-sqlserver /opt/mssql-tools18/bin/sqlcmd \-U sa \-P "WcsSuperSecret\!2026" \-C \-Q "USE WcsTelemetryDb; SELECT TOP 5 EventType, Barcode, ZoneId FROM TelemetryLogs ORDER BY Timestamp DESC;"

**3\. Inject Manual Boxes (Swagger):**

Navigate to http://localhost:5000/swagger to manually register a box using the API and watch the system route it instantly.

## **🛠️ Tech Stack & Patterns**

* **Framework:** .NET 9.0 (C\# 13\)  
* **Architecture:** Event-Driven Architecture (EDA), Microservices.  
* **Messaging:** MassTransit, RabbitMQ (Pub/Sub, Wire-Tap).  
* **Persistence:** Entity Framework Core 9.0, SQL Server 2022\.  
* **DevOps:** Docker Compose, Healthchecks, Environment Variable Injection.