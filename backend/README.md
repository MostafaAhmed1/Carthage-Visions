# Carthage Visions backend (authoritative source)

This directory is the **only** backend source for this repository. Do not edit or reference any external backend checkout.

## Run locally

```bash
dotnet restore backend/ECommerceApp.sln
dotnet ef database update --project backend/ECommerceApp.Infrastructure --startup-project backend/ECommerceApp.API
dotnet run --project backend/ECommerceApp.API --urls http://localhost:5080
```

## Required environment variables

Never put production secrets in `appsettings*.json`. Supply them through environment variables (or user-secrets in development):

```bash
ConnectionStrings__DefaultConnection="Server=...;Database=...;User Id=...;Password=...;Encrypt=True;TrustServerCertificate=True;"
AuthSettings__SecretKey="a-long-random-secret"
EmailSettings__SmtpUsername="..."
EmailSettings__SmtpPassword="..."
EmailSettings__FromEmail="..."
EmailSettings__AdminEmail="..."
AmwalPay__MerchantId="..."
AmwalPay__TerminalId="..."
```

ASP.NET Core maps `__` to `:` (for example `ConnectionStrings__DefaultConnection` → `ConnectionStrings:DefaultConnection`).

## Contract map

The frontend checks its endpoint strings against a generated contract map:

```bash
npm run contracts:generate
npm run check:contracts
```

`backend/contract-map.json` and `docs/implementation-plan/CONTRACT-MAP.md` are generated artifacts; edit controllers/DTOs, then regenerate.
