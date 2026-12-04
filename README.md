# EventFlow

> Turn event schedules and sessions into styled posters and programmes—ready to download or publish to a public catalogue.

[![.NET](https://img.shields.io/badge/.NET-ASP.NET%20Core%20MVC-512BD4?logo=dotnet&logoColor=white)](#tech-stack)
[![ORM](https://img.shields.io/badge/ORM-Entity%20Framework%20Core-512BD4)](#tech-stack)
[![Database](https://img.shields.io/badge/Database-SQL%20Server-CC2927?logo=microsoftsqlserver&logoColor=white)](#tech-stack)
[![Auth](https://img.shields.io/badge/Auth-ASP.NET%20Core%20Identity-0078D4)](#tech-stack)

## What It Does

EventFlow is built for organizing events and sessions and turning that structured event data into shareable materials:

* **Event & Session Management:** Create events, add sessions, and keep schedules organized in one place.
* **Custom PDF Generation:** Generate either **Poster PDFs** or **Programme PDFs** straight from your event data.
* **Poster Styling:** Pick between **Professional**, **Minimal**, and **Conference** poster styles before generating.
* **Instant Download or Cloud Publishing:** Download generated PDFs directly or push them to cloud storage.
* **Public Event Catalogue:** Let attendees and visitors browse and view published event documents in a public catalogue.
* **Access & Booking Guardrails:** Use Identity-backed restrictions so booking and management actions stay controlled.

## Tech Stack

| Layer | Technology | Role in EventFlow |
| :--- | :--- | :--- |
| **Web & UI** | ASP.NET Core MVC | Controllers, Razor views, routing, and request handling |
| **Data Access** | Entity Framework Core | `DbContext`, entity mappings, and database migrations |
| **Database** | SQL Server | Persistent storage for events, sessions, and documents |
| **Security** | ASP.NET Core Identity | User authentication and booking/access restrictions |
| **Document & Storage** | PDF Generator & Cloud Storage | Creating styled posters/programmes and publishing to the catalogue |

## Project Architecture

EventFlow uses a clean layered layout to separate core models, persistence, and web presentation:

* `Common` — Shared models, contracts, and cross-project helpers
* `DataAccess` — EF Core `EventContext`, configurations, and migrations
* `EventPlanner` — ASP.NET Core MVC application (`Controllers`, `Views`, `wwwroot`, `appsettings.json`)

## Quick Start

1. **Set up the connection string:** Add your SQL Server connection string in `EventPlanner/appsettings.json` (or .NET User Secrets).
2. **Apply migrations:** Run EF Core migrations to create the database schema:
   ```bash
   dotnet ef database update --project DataAccess --startup-project EventPlanner