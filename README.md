# Cinema API

A full-stack cinema reservation system with an ASP.NET Core Web API backend and a React frontend.

## Overview

This application allows users to browse movie sessions, select seats, and make reservations. It features role-based access control with Admin and User roles.

## Tech Stack

**Backend:**
- ASP.NET Core (.NET 10)
- Entity Framework Core with PostgreSQL
- ASP.NET Core Identity for authentication

**Frontend:**
- React 19 with Vite
- React Router for navigation
- Bootstrap 5 for styling

## Features

- User registration and authentication
- Browse cinemas, auditoriums, and movie sessions
- Interactive seat selection and reservation
- Admin panel for managing users, sessions, and auditoriums

## Getting Started

### Prerequisites
- .NET 10 SDK
- Node.js (v18+)
- PostgreSQL database

### Backend Setup
```bash
cd cinema-api
dotnet restore
dotnet ef database update
dotnet run
```

### Frontend Setup
```bash
cd cinema-frontend
npm install
npm run dev
```

The frontend runs at `http://localhost:5173` and connects to the API.

## Project Structure

```
├── cinema-api/          # ASP.NET Core Web API
│   ├── Controllers/     # API endpoints
│   ├── Models/          # Entity models and DTOs
│   ├── Data/            # Database context and seed data
│   └── Migrations/      # EF Core migrations
├── cinema-frontend/     # React application
│   └── src/
│       ├── components/  # Reusable components
│       ├── pages/       # Page components
│       └── context/     # React context providers
└── wwwroot/             # Static files
```

## Potential Cleanup Items

The following items could be cleaned up or improved:

1. **Root-level `package.json`** - Contains only an axios dependency that appears unused at the root level. The frontend has its own package.json.

2. **`ScaffoldingReadMe.txt`** - Auto-generated scaffolding file that can be removed.

3. **`CinemaApp.sln`** - Solution file references `CinemaApp.csproj` in the root, but the project is in `cinema-api/`. Consider moving or updating the solution file.

4. **Unused imports in model files** - Some models import `Humanizer` and `System.Reflection.Metadata` which may not be used (e.g., `Seat.cs`, `Reservation.cs`).

5. **`Relations.drawio`** - Database diagram file. Consider moving to a `docs/` folder if keeping it for documentation.

6. **Frontend README** - The `cinema-frontend/README.md` contains the default Vite template text rather than project-specific information.
