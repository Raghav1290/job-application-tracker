# Job Application Tracker

A full-stack app for tracking job applications from saved to offer.

**Status:** early development. Sign-up, login and logout work, and the API keeps each user's applications private. The screens for managing applications come next.

## Stack

- React, TypeScript and Vite
- ASP.NET Core MVC controllers on .NET 10
- ASP.NET Core Identity with cookie login
- Entity Framework Core and MySQL
- xUnit

## How user data stays private

- Every API endpoint requires login unless it is explicitly marked as public.
- The owner of an application comes from the login cookie, never from the request.
- Every query is limited to the logged-in user. Asking for someone else's application returns 404.
- The login cookie is hidden from scripts and isn't sent by other sites.

[ApplicationPrivacyTests.cs](server/JobTracker.Api.Tests/ApplicationPrivacyTests.cs) checks these rules between two users.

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

After pulling changes that include a new migration, stop the API and run `dotnet tool restore`, then `dotnet ef database update --project server/JobTracker.Api -- --environment Development`.

The tests use SQLite, so they don't need MySQL.

The generated database password is kept in .NET user secrets, outside this repository.
