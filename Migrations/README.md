# EF Core Migrations

Run these commands after installing .NET SDK:

```bash
# First time setup
dotnet ef migrations add InitialCreate --project ShippingAPI
dotnet ef database update --project ShippingAPI

# If seed data changes (e.g. after updating Materials)
dotnet ef migrations add UpdateSeedData --project ShippingAPI
dotnet ef database update --project ShippingAPI
```

Connection string is in `ShippingAPI/appsettings.json`:
```
Server=.;Database=ShippingDB;Trusted_Connection=True;TrustServerCertificate=True;
```
