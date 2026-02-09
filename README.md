# Cinema API

A full-stack cinema reservation system with an ASP.NET Core Web API backend and a React frontend.

## Overview
This application allows users to browse movie sessions, select seats, and make reservations. It features role-based access control with Admin and User roles.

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

***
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