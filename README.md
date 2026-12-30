# ClinicManagement

A multi-tier desktop clinic management system built with **C# (.NET 10)**, **WPF**, and **SQL Server**, engineered with clean architectural boundaries, asynchronous data access, and Dependency Injection.

---

## Overview & Purpose

**ClinicManagement** is designed to digitize and streamline daily clinical operations—managing patient demographics, doctor profiles and specializations, appointment lifecycles, electronic medical records, prescriptions, and billing transactions.

Beyond functional clinic management, the project serves as an architectural reference implementation demonstrating strict separation of concerns, state-machine business rule enforcement, raw ADO.NET performance optimizations, and testable multi-tier design without heavy ORM overhead.

---

## Current Features

* **Patient & Doctor Management:** Full CRUD operations with pagination (`PageSize` / `Offset`), soft-activation status (`IsActive`), national ID validation, and automatic transactional coordination with shared person records (`TransactionScope`).
* **Appointment Scheduling & State Machine:** Enforces valid lifecycle transitions (`Pending`, `Confirmed`, `Completed`, `Canceled`, `Rescheduled`, `NoShow`), time-based guards, and prevents cancellation/rescheduling if a medical record already exists.
* **Electronic Medical Records (EMR):** Links clinical diagnoses, descriptions, and notes directly to confirmed or completed appointments (one-to-one enforcement).
* **Digital Prescriptions:** Tracks prescribed medications, dosage, frequency, treatment duration, and special instructions while preventing duplicate medication entries per medical record.
* **Billing & Payment Tracking:** Supports multiple payment methods, payment status transitions (`Paid`, `Voided`, `Refunded`) with mandatory audit notes on voids, and appointment-status validation.
* **Lookup & Reference Data:** Manages countries, medical specializations, medications, and payment methods with strict duplicate checks and input normalization.

---

## Roadmap & UI Status

- [x] Database, DAL & BLL for all core modules
- [x] WPF UI — Patients & Doctors Management
- [ ] WPF UI — Appointments Scheduling
- [ ] WPF UI — Medical Records & Prescriptions
- [ ] WPF UI — Billing & Payments

---

## Architecture
![ClinicManagement Layered Architecture](Docs/architecture.svg)

### Key Architectural Decisions
* **Encapsulated Data Access (`internal` DAL):** Concrete DAL classes are marked `internal` and exposed exclusively through `public` interfaces (`IDAL`) registered via `AddDataAccessServices()`. The UI layer cannot bypass business rules to query the database directly.
* **High-Performance ADO.NET:** Uses `SqlDataReader` with `CommandBehavior.SequentialAccess`, `CommandBehavior.SingleRow`, cached column ordinals via `readonly record struct`, and explicit `SqlParameter` types/lengths to prevent SQL Server plan-cache pollution.
* **End-to-End Async & Cancellation:** Every database and business operation supports `async`/`await` with `CancellationToken` propagation.
---

## Database Schema

The relational database is normalized into 11 core tables enforcing referential integrity, unique constraints, and status check constraints across patients, doctors, appointments, clinical records, prescriptions, and payments:

![ClinicManagement Entity-Relationship Diagram](Docs/database-schema.svg)
---

## Solution Structure & Projects

| Project | Layer / Role | Why It Was Used |
| :--- | :--- | :--- |
| **`ClinicManagement.DTO`** | Domain Data Contracts | Holds lightweight Data Transfer Objects (`PatientDTO`, `AppointmentDTO`, etc.), domain enums, and field length constants (`MaxLength`). Shared across all layers without introducing circular dependencies. |
| **`ClinicManagement.Database`** | SQL Server Database Project (`.sqlproj`) | Version-controls the relational schema, foreign keys, check constraints, views, and stored procedures (`usp_*`), compiling into a deployable `.dacpac`. |
| **`ClinicManagement.DataAccess`** | Persistence Layer (DAL) | Isolates all SQL Server communication using parameterized stored procedures and manual reader-to-DTO mapping, keeping SQL logic out of business rules. |
| **`ClinicManagement.BusinessLogic`** | Domain & Service Layer (BLL) | Centralizes input normalization, string length validation (`ValidationHelper`), appointment/payment state transitions, and multi-entity transactions. |
| **`ClinicManagement.WPF`** | Presentation Layer & Composition Root | Provides the Windows desktop interface and configures the root `IServiceProvider` in `App.xaml.cs` to resolve windows and services cleanly. |

---

## Tech Stack & Libraries

### Core Technologies
* **Language:** C# (Modern syntax: primary constructors, `readonly record struct`, pattern matching, file-scoped namespaces)
* **Runtime & UI Framework:** .NET 10 (`net10.0` / `net10.0-windows`) & Windows Presentation Foundation (WPF)
* **Database Engine:** Microsoft SQL Server (T-SQL Stored Procedures & Views)
* **Package Management:** NuGet Central Package Management (`Directory.Packages.props`)

### NuGet Libraries
* **`Microsoft.Data.SqlClient`:** Official modern ADO.NET provider for high-performance asynchronous SQL Server execution.
* **`Microsoft.Extensions.DependencyInjection`:** Lightweight Inversion of Control container used in the WPF Composition Root to manage service lifetimes (`Scoped` / `Transient`).
* **`Microsoft.Extensions.DependencyInjection.Abstractions`:** Allows `DataAccess` and `BusinessLogic` to expose `IServiceCollection` extension methods without coupling to a specific DI container implementation.
* **`System.Configuration.ConfigurationManager`:** Reads database connection strings securely from `App.config`.
* **`System.Security.Cryptography.Pkcs`:** Required cryptographic support dependency for `Microsoft.Data.SqlClient`.
- **`CommunityToolkit.Mvvm`:** Source-generated MVVM helpers (`ObservableObject`, `[ObservableProperty]`, `[RelayCommand]`) for clean, boilerplate-free ViewModels.
---

## Prerequisites
Before building and running **ClinicManagement**, ensure your environment meets the following requirements:

* **Operating System:** Windows 10 or Windows 11 (required for WPF desktop runtime)
* **SDK:** [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
* **Database Server:** Microsoft SQL Server (2019 or later, Express/Developer/LocalDB)
* **IDE & Tooling (Recommended):** Visual Studio 2026 (with **.NET desktop development** and **Data storage and processing** workloads for `.sqlproj` publishing) or `SqlPackage` CLI

---

## Getting Started

1. **Clone the repository:**
	```bash
	git clone https://github.com/abdulhadi01000/ClinicManagement.git
	cd ClinicManagement
	```

2. **Deploy the Database:**
   Publish `ClinicManagement.Database` (`.sqlproj` / `.dacpac`) to your local SQL Server instance.

3. **Configure Connection String:**
   Update the connection string inside `ClinicManagement.WPF/App.config` to point to your SQL Server instance.

4. **Build and Run:**
	```bash
	dotnet build
	dotnet run --project ClinicManagement.WPF
	```