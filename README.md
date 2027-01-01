# Job Application Tracker

A full-stack app for tracking job applications from saved to offer.

**Status:** early development. The React client, .NET API and MySQL connection are in place. Login and application management come next.

## Stack

- React, TypeScript and Vite
- ASP.NET Core MVC controllers on .NET 10
- Entity Framework Core and MySQL
- xUnit

## Run locally

You need a .NET SDK that can build .NET 10, Node.js and MySQL, with `mysql` on your PATH.

1. Set up the database. MySQL will ask for your admin password.

   ```powershell
   powershell -ExecutionPolicy Bypass -File scripts/setup-database.ps1
   ```

2. Start the API.

   ```powershell
   dotnet run --project server/JobTracker.Api --launch-profile http
   ```

3. In another terminal, start the client, then open http://localhost:5173.

   ```powershell
   cd client
   npm install
   npm run dev
   ```

## Test

```powershell
dotnet test JobTracker.slnx
```

The tests use SQLite, so they don't need MySQL.

The generated database password is kept in .NET user secrets, outside this repository.
