# InvoiceProcessor

Simple ASP.NET Core MVC app for basic invoice CRUD using SQLite and EF Core.

Quick start

1. Restore & build

```bash
dotnet build
```

2. Run

```bash
dotnet run --project InvoiceProcessor.csproj
```

Notes

- The repo contains an SQLite DB (`invoices.db`) used for development. If you don't want the DB tracked, it's now ignored by `.gitignore` and you can delete it.
- This is a small demo app; consider adding authentication and tests for production use.
