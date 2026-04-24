# Redag

Redag is an ASP.NET Core MVC real-estate website with a public-facing property/news site and an admin area for managing homepage content, properties, and news.

## Stack

- .NET 8
- ASP.NET Core MVC
- Entity Framework Core
- SQL Server

## Run locally

```powershell
dotnet restore .\Redag.sln
dotnet run --project .\Redag\Redag.csproj
```

## Required configuration

The project supports a local-only configuration file that is not committed to Git:

1. Copy `Redag/appsettings.Local.example.json` to `Redag/appsettings.Local.json`
2. Replace the placeholder values with your real credentials

You can also use environment variables instead of the local file.

Set these values before running the application:

- `ConnectionStrings__DefaultConnection`
- `Email__SmtpHost`
- `Email__SmtpPort`
- `Email__SmtpUsername`
- `Email__SmtpPassword`
- `Email__FromAddress`
- `Email__ToAddress`
- `Email__EnableSsl`

The committed `Redag/appsettings.json` file is intentionally sanitized for security. Use `Redag/appsettings.Local.json` or environment variables for real credentials.
