# Kleinunternehmer WPF Client

.NET 8 WPF desktop client for the [Kleinunternehmer](https://github.com/zonkie/kleinunternehmer-web) project and the included Rest-API.

## Current functionality

The WPF client mirrors the major web workflows:

- Dashboard/report JSON
- Contacts
  - list
  - create
  - delete
- Products
  - list
  - create
  - delete
- Invoices
  - list
  - create draft
  - finalize
  - open PDF
  - create correction/storno
- Orders
  - list
  - create
  - convert to invoice
- Payments
  - list
  - create
- Stocks
  - list stock movements
  - open web stock management
- Admin
  - users list
  - roles list
  - permissions list
  - create role
  - create permission
  - open full web access management
- Settings / Archive
  - company settings JSON
  - open settings/logo upload
  - open archive
  - create GoBD export
  - create API token

## Requirements

- Windows
- .NET 8 SDK

## Run
```powershell
cd wpf-client/Kleinunternehmer.Client dotnet run
```

## Authentication

Create an API token in the web UI:
```
http://localhost:8086/settings/api-tokens
```

Then paste it into the WPF login window.

## Notes

Some workflows intentionally open the web UI because they are better handled there:

- logo upload
- rich document archive browsing
- full stock movement form
- detailed role/permission assignment

The WPF client now covers the operational day-to-day workflows and uses the same API as the web UI.