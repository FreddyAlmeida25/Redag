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

Set these values before running the application:

- `ConnectionStrings__DefaultConnection`
- `Email__SmtpHost`
- `Email__SmtpPort`
- `Email__SmtpUsername`
- `Email__SmtpPassword`
- `Email__FromAddress`
- `Email__ToAddress`
- `Email__EnableSsl`

You can provide them with environment variables or by overriding the values in `Redag/appsettings.json` for your local environment.
