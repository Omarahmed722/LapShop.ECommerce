# LapShop

An e-commerce web application for a laptop and electronics store, built with **ASP.NET Core 8 MVC** and **Entity Framework Core 8** on **SQL Server**. It contains a customer-facing storefront, a role-protected admin area for managing catalog data, and a small JSON API documented with Swagger.

Repository: [github.com/Omarahmed722/LapShop.ECommerce](https://github.com/Omarahmed722/LapShop.ECommerce)

## Features

**Storefront**

- Home page with a hero slider, category strip and product sections (all items, recommended products, new arrivals, free delivery items)
- Product listing page with a filter layout
- Product details page with image gallery, full hardware specs (processor, GPU, RAM, storage, screen size and resolution, weight, OS) and price-based recommendations
- Cookie-based shopping cart: add to cart, quantity increment, cart page with line totals and order total
- Customer accounts with ASP.NET Core Identity: register, login, logout, forgot password page, access denied page

**Admin area** (`/admin`, protected by role)

- Dashboard page
- Categories: list, create, edit, delete (soft delete) and image upload
- Items: list, filter by category, create, edit with dropdowns for categories, item types and operating systems, image upload

**API**

- Item endpoints (all items, item by id, items by category, create, delete)
- JWT login endpoint that issues a signed bearer token
- Swagger UI served at the site root, generated from the XML documentation file

## Tech stack

| Area | Technology | Version |
| --- | --- | --- |
| Framework | ASP.NET Core MVC | .NET 8 (`net8.0`) |
| ORM | Entity Framework Core + EF Core SQL Server | 8.0.0 |
| Database | SQL Server (Microsoft.Data.SqlClient) | 5.1.3 |
| Auth | ASP.NET Core Identity + JWT bearer | 8.0.0 |
| Tokens | System.IdentityModel.Tokens.Jwt | 6.34.0 |
| API docs | Swashbuckle.AspNetCore | 8.0.0 |
| Serialization | Newtonsoft.Json | 13.0.1 |
| Caching | Microsoft.Extensions.Caching.Memory | 8.0.1 |

## Solution structure

The solution (`LapShop.slnx`) is split into three projects:

- **`Domains`** - the persistence model: entity classes for the tables (`TbItem`, `TbCategory`, `TbItemType`, `TbO`, `TbItemImage`, `TbItemDiscount`, `TbCustomer`, `TbSalesInvoice`, `TbSalesInvoiceItem`, `TbPurchaseInvoice`, `TbPurchaseInvoiceItem`, `TbSupplier`, `TbCashTransacion`, `TbBusinessInfo`, `TbSlider`, `TbSettings`) and read-only classes for the database views (`VwItem`, `VwItemCategory`, `VwItemsOutOfInvoice`, `VwSalesInvoice`).
- **`ClassLibrary1`** - the business layer (the project file is `BLL.csproj`, and the namespaces inside it are `BLL`, `BLL.BL` and `BLL.Common`): the `LapShopContext` (EF Core `IdentityDbContext<AppUser>` with the Fluent API mapping, indexes and relationships), the Identity types `AppUser` and `ApplicationRole`, the service interfaces and their implementations (`ICategories`, `Iitems`, `IitemTypes`, `IOs`, `IItemImages`, `ISalesInvoice`, `ISalesInvoiceItems`), the DI registration (`AddBussinesInBll`) and the EF Core migrations.
- **`LapShop`** - the web application: MVC controllers and Razor views, the `admin` area, the API controllers, `Program.cs` wiring (EF Core, Identity, JWT, Swagger, session), and the static assets under `wwwroot`.

Requests flow as controller -> business service interface -> `LapShopContext` -> SQL Server. Views read from the `Vw*` view classes for display and use the `Tb*` entities for writes. Deletes are soft: records are flagged through `CurrentState` instead of being removed.

## Database

The model is mapped to a SQL Server database named `LapShop`, with the tables above plus the four views used for reads (`VwItems`, `VwItemCategories`, `VwItemsOutOfInvoice`, `VwSalesInvoices`). Identity tables (`AspNetUsers`, `AspNetRoles`, and the related tables) are added by `IdentityDbContext<AppUser>`, with `FirstName` and `LastName` on the user and `RolePermissions` on the role.

Three migrations are included in the `ClassLibrary1` project: `AddSettings`, `AspNetUsers` and `UserFelid`.

## API endpoints

| Method | Route | Description |
| --- | --- | --- |
| GET | `/api/Items` | All active items |
| GET | `/api/Items/{id}` | One item by id |
| GET | `/api/Items/category/{categoryId}` | Items in a category |
| POST | `/api/Items` | Create or update an item |
| DELETE | `/api/Items/{id}` | Soft delete an item |
| POST | `/api/Login` | Returns a JWT for a valid user |

Responses are wrapped in an `ApiResponse` object with `Data`, `Errors` and `StatusCode`.

## Getting started

**Requirements**

- .NET 8 SDK
- SQL Server (LocalDB, Express or a full instance)
- Visual Studio 2022 17.14+ if you want to open `LapShop.slnx`, which is the newer XML solution format. With an older SDK or IDE, build the web project directly: `dotnet build LapShop/LapShop.csproj`.

**1. Clone the repository**

```bash
git clone https://github.com/Omarahmed722/LapShop.ECommerce.git
cd LapShop.ECommerce
```

**2. Set the connection string**

`LapShop/appsettings.json` points at a local instance:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=.;Database=LapShop;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

Change `Server` to your own instance name.

**3. Add the JWT settings**

`Program.cs` and the login endpoint read `Jwt:Key`, `Jwt:Issuer` and `Jwt:Audience` from configuration, and the repository's `appsettings.json` does not contain that section yet. Add it before running, for example in `appsettings.Development.json` or with user secrets:

```json
"Jwt": {
  "Key": "<a long random signing key>",
  "Issuer": "LapShop",
  "Audience": "LapShop"
}
```

**4. Prepare the database**

The context is mapped to an existing database schema, so the `Tb*` tables and the four `Vw*` views need to exist in the `LapShop` database first. The included migrations then cover the Identity tables and the settings changes:

```bash
dotnet ef database update --project ClassLibrary1 --startup-project LapShop
```

**5. Create the roles**

The admin area and the registration flow depend on these role names:

- `Admin` - full admin access
- `Data Entery` - item management without editing categories
- `Customer` - assigned automatically on registration

**6. Run it**

```bash
dotnet run --project LapShop
```

The HTTP profile listens on `http://localhost:5197` (HTTPS on `https://localhost:7210`). Swagger UI is served at the site root.

## Project structure

```
LapShop.ECommerce/
├── Domains/                     Entity and view classes (Tb*, Vw*)
├── ClassLibrary1/               Business layer (BLL.csproj)
│   ├── BL/                      Service interfaces and implementations
│   ├── Common/                  DI registration (AddBussinesInBll)
│   ├── Global/                  Global usings
│   ├── Migrations/              EF Core migrations
│   ├── AppUser.cs               Identity user
│   ├── ApplicationRole.cs       Identity role
│   └── LapShopContext.cs        EF Core DbContext and Fluent API mapping
├── LapShop/                     Web application
│   ├── APIControllor/           API controllers (Items, Login, Values)
│   ├── Areas/admin/             Admin area (controllers and views)
│   ├── Controllers/             Storefront controllers (Home, Items, Order, Users)
│   ├── Filter/                  Action filters
│   ├── ModelVM/                 View models
│   ├── Resources/               Localized resource files
│   ├── Utilites/                Image upload helper
│   ├── Views/                   Razor views
│   ├── wwwroot/                 Frontend theme, admin theme, uploaded images
│   ├── appsettings.json         Configuration
│   └── Program.cs               Application startup
├── LapShop.slnx                 Solution file
└── README.md
```

## Notes

- Cart state is kept in a JSON-serialized cookie (`Cart`, 7 days), not in the database.
- The storefront uses Identity cookie authentication; the API login endpoint issues JWTs for the API controllers.
- Order persistence is scaffolded in `OrderController` (an invoice and its line items are built) but is not yet connected to a controller action.
