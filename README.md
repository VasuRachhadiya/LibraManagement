# LibraManagement — Library Management System

A modern **ASP.NET Core 8.0 MVC** & **Entity Framework Core (SQLite)** library management workspace featuring catalog management, circulation/borrowing tracking, member directory, author profiles, and container deployment on Vercel.

## Features

- **Library Command Center (`Dashboard`)**: Live KPIs for catalog titles, shelf copies, active & overdue loans, community members, catalog valuation, genre breakdown bars, low-stock alerts with 1-click `+1 Copy` restocking, and recent circulation actions.
- **Book Catalog (`Books`)**: LINQ inner-join catalog view with search (title, author, ISBN, genre), multi-criteria filters (genre, publication year, stock availability), sorting, Grid/Table view switcher, quick stock +/- adjustment, 1-click **Borrow** checkout modal, and **CSV Export**.
- **Circulation Desk (`Loans`)**: Issue loans with automatic inventory decrement, track active/overdue/returned loans, auto-calculate late fines ($0.50/day), 1-click **Return** (restoring shelf copies), and **+7d Renew**.
- **Members & Authors Directories (`Members`, `Authors`)**: Full CRUD with membership tiers (`Standard`, `Student`, `Premium`), auto-generated membership codes (`LIB-XXXX`), borrowing history, and author publication lists.
- **Editorial UI & Dark Mode**: Responsive editorial design with persistent light/dark mode and confirmation modals.
- **Health Endpoint**: `GET /api/health` returning live database counts and status.

## Local Development

```bash
dotnet restore
dotnet run
```

Open `https://localhost:5001` or `http://localhost:5000`.

## Vercel Container Deployment

`Dockerfile.vercel` builds and runs the ASP.NET Core 8.0 application as an OCI container on Vercel Functions (`framework: "container"`), listening on `$PORT` (default `80`) and automatically initializing/seeding the SQLite database in `/tmp/library.db`.
