<div align="center">

# LapShop E-Commerce

**A laptop and electronics store built as a layered ASP.NET Core 8 application: a customer storefront, a role-protected admin area and a JWT-secured JSON API over SQL Server.**

![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?style=flat-square&logo=dotnet&logoColor=white)
![ASP.NET Core MVC](https://img.shields.io/badge/ASP.NET_Core-MVC-512BD4?style=flat-square&logo=dotnet&logoColor=white)
![EF Core](https://img.shields.io/badge/EF_Core-8.0-512BD4?style=flat-square&logo=dotnet&logoColor=white)
![SQL Server](https://img.shields.io/badge/SQL_Server-CC2927?style=flat-square&logo=microsoftsqlserver&logoColor=white)
![Identity](https://img.shields.io/badge/Identity-cookie_auth-3B82F6?style=flat-square)
![JWT](https://img.shields.io/badge/API-JWT-000000?style=flat-square&logo=jsonwebtokens&logoColor=white)
![Swagger](https://img.shields.io/badge/Swagger-OpenAPI-85EA2D?style=flat-square&logo=swagger&logoColor=black)

</div>

## Contents

- [What it does](#what-it-does)
- [Features](#features)
- [Tech stack](#tech-stack)
- [Architecture](#architecture)
- [Database](#database)
- [API endpoints](#api-endpoints)
- [Getting started](#getting-started)
- [Project structure](#project-structure)
- [Notes](#notes)
- [Author](#author)

## What it does

LapShop is a full e-commerce web app for a computer store, written in C# with ASP.NET Core MVC and Entity Framework Core on SQL Server. Shoppers browse a catalogue of laptops and accessories, open a product page with its full hardware specs, and fill a cart that survives between requests. Staff sign in to a separate admin area to manage categories and items, and the same data is exposed through a small JSON API with JWT authentication and Swagger documentation.

The point of the project is the layering: presentation, business logic and persistence live in three separate projects, and the controllers never touch the database directly.

## Features

### Storefront

- **Home page** with a hero slider, category strip and four product sections (free delivery, all items, recommendations for you, new arrivals) read from the database views
- **Product page** with an image gallery, the full hardware spec sheet (processor, GPU, RAM, hard disk, screen size and resolution, weight, operating system) and a row of price-based recommendations
- **Collection page** with the theme's filter sidebar layout
- **Cookie cart**: add to cart, quantity update, line totals and order total, persisted in a 7-day cookie
- **Accounts** on ASP.NET Core Identity: register (new users get the `Customer` role automatically), login, logout, forgot password and access denied pages
- **Order flow**: cart to checkout with a confirmation page, and an invoice builder in `OrderController`

### Admin area (`/admin`)

- **Dashboard** page
- **Categories** (`Admin` role only): list, create and edit with image upload, soft delete
- **Items** (`Admin` and `Data Entery`): list, search by category, create and edit with category, item type and operating system dropdowns and image upload, soft delete

### API

- **Item endpoints**: read all items, one item, items by category, create or update, soft delete
- **JWT login endpoint** that issues a signed bearer token
- **Swagger UI** served at the site root, generated from the XML documentation file
- Every response is wrapped in a consistent `ApiResponse` envelope (`Data`, `Errors`, `StatusCode`)

## Tech stack

| Layer | Technology | Version |
| --- | --- | --- |
| Runtime | .NET | 8.0 (`net8.0`) |
| Web | ASP.NET Core MVC, Razor views | 8.0 |
| ORM | Entity Framework Core, EF Core SQL Server | 8.0.0 |
| Database | SQL Server via `Microsoft.Data.SqlClient` | 5.1.3 |
| Auth | ASP.NET Core Identity (cookie) and JWT bearer | 8.0.0 |
| Tokens | `System.IdentityModel.Tokens.Jwt` | 6.34.0 |
| API docs | Swashbuckle (Swagger / OpenAPI) | 8.0.0 |
| Serialization | Newtonsoft.Json | 13.0.1 |
| Caching | `Microsoft.Extensions.Caching.Memory` | 8.0.1 |

## Architecture

Three projects, one direction of dependency: the web project references the business layer, and the business layer references the domain model. Nothing points back.

```mermaid
flowchart TB
    Browser(["Browser"])

    subgraph Web["LapShop (ASP.NET Core 8 MVC)"]
        Views["Razor views<br/>storefront and admin area"]
        Controllers["Controllers<br/>MVC · Admin · API"]
        Views --> Controllers
    end

    subgraph Business["BLL (business layer)"]
        Services["Services<br/>ICategories · Iitems · IitemTypes · IOs<br/>IItemImages · ISalesInvoice · ISalesInvoiceItems"]
        Context["LapShopContext<br/>EF Core · Identity"]
        Services --> Context
    end

    subgraph Model["Domains"]
        Entities["Tb* entities · Vw* read models"]
    end

    Browser --> Views
    Controllers --> Services
    Context --> Entities
    Context --> SQL[("SQL Server · LapShop")]
```

**Request flow.** A controller takes the request, calls a service through its interface, and the service talks to `LapShopContext`. Reads for display go through the `Vw*` classes, which map to database views that already join what a page needs; writes go through the `Tb*` entities.

**Services** are registered in one place, `AddBussinesInBll()` in `Common/ModularBussinesLogicLayer.cs`, which also configures Identity (password rules, unique email) and the application cookie (login path, access denied path, 12-hour sliding expiry).

**Deletes are soft.** A record is flagged by setting `CurrentState` to `0`, and every read filters on `CurrentState == 1`.

## Database

The context is an `IdentityDbContext<AppUser>` mapped to a SQL Server database called `LapShop`.

- **18 entity classes** in `Domains`, one per table: `TbItem`, `TbCategory`, `TbItemType`, `TbItemImage`, `TbItemDiscount`, `TbO`, `TbCustomer`, `TbSupplier`, `TbSalesInvoice`, `TbSalesInvoiceItem`, `TbPurchaseInvoice`, `TbPurchaseInvoiceItem`, `TbCashTransacion`, `TbBusinessInfo`, `TbSlider`, `TbSettings`, `TbForms`, `TbPermisions`
- **4 read models** over database views: `VwItem`, `VwItemCategory`, `VwItemsOutOfInvoice`, `VwSalesInvoice`
- **Identity tables** added by the context, with `FirstName` and `LastName` on the user and `RolePermissions` on the role
- **Mapping** is Fluent API in `LapShopContext` (table names, indexes, relationships), and the item entity carries the hardware spec columns the product page renders
- **Migrations**: `AddSettings`, `AspNetUsers`, `UserFelid`

## API endpoints

| Method | Endpoint | Description |
| --- | --- | --- |
| GET | `/api/Items` | All active items |
| GET | `/api/Items/{id}` | A single item by id |
| GET | `/api/Items/category/{categoryId}` | Items in a category |
| POST | `/api/Items` | Create or update an item |
| DELETE | `/api/Items/{id}` | Soft delete an item |
| POST | `/api/Login` | Returns a JWT for valid credentials |

## Getting started

**Requirements**

- .NET 8 SDK
- SQL Server (LocalDB, Express or a full instance)
- Visual Studio 2022 17.14+ if you want to open `LapShop.slnx`, which uses the newer XML solution format

> The solution file lists the business project as `BLL/BLL.csproj`, while the folder in this repository is still `ClassLibrary1`. Until that folder is renamed, build and run the web project directly with the commands below.

**1. Clone**

```bash
git clone https://github.com/Omarahmed722/LapShop.ECommerce.git
cd LapShop.ECommerce
```

**2. Point it at your SQL Server**

`LapShop/appsettings.json` ships with a local default:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=.;Database=LapShop;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

Replace `Server=.` with your own instance name.

**3. Add the JWT settings**

`Program.cs` and the API login endpoint read `Jwt:Key`, `Jwt:Issuer` and `Jwt:Audience` from configuration, and the repository does not contain that section yet. Add it (user secrets, or `appsettings.Development.json`) before you use the API:

```json
"Jwt": {
  "Key": "<a long random signing key>",
  "Issuer": "LapShop",
  "Audience": "LapShop"
}
```

**4. Prepare the database**

The context maps onto an existing schema, so the `Tb*` tables and the four `Vw*` views have to exist in the `LapShop` database first. The included migrations then add the Identity tables and the settings changes:

```bash
dotnet ef database update --project ClassLibrary1 --startup-project LapShop
```

**5. Create the roles**

The app expects these role names, and only `Customer` is assigned automatically (on registration):

- `Admin` for the whole admin area
- `Data Entery` for item management without categories
- `Customer` for shoppers

**6. Run**

```bash
dotnet run --project LapShop/LapShop.csproj
```

The HTTP profile listens on `http://localhost:5197` and HTTPS on `https://localhost:7210`. Swagger UI is served at the site root.

## Project structure

```
LapShop.ECommerce/
├── Domains/                       Entity and view classes (Tb*, Vw*)
├── ClassLibrary1/                 Business layer, project file BLL.csproj
│   ├── BL/                        Service interfaces and implementations
│   ├── Common/                    DI registration (AddBussinesInBll)
│   ├── Global/                    Global usings
│   ├── Migrations/                EF Core migrations
│   ├── AppUser.cs                 Identity user
│   ├── ApplicationRole.cs         Identity role
│   └── LapShopContext.cs          DbContext and Fluent API mapping
├── LapShop/                       Web application
│   ├── APIControllor/             API controllers (Items, Login, Values)
│   ├── Areas/admin/               Admin area, controllers and views
│   ├── Controllers/               Storefront controllers (Home, Items, Order, Users)
│   ├── Filter/                    Action filters
│   ├── ModelVM/                   View models
│   ├── Resources/                 Localized resource files
│   ├── Utilites/                  Image upload helper
│   ├── Views/                     Razor views
│   ├── wwwroot/                   Storefront theme, admin theme, uploaded images
│   ├── appsettings.json           Configuration
│   └── Program.cs                 Startup: EF Core, Identity, JWT, Swagger, session
├── LapShop.slnx                   Solution file
└── README.md
```

## Notes

- The cart lives in a JSON cookie (`Cart`, 7 days), not in the database.
- Both MVC routes are registered with `RequireAuthorization()`, so every page, including the account pages, expects a signed-in user. Remove that call while you work on the storefront anonymously.
- Order persistence is scaffolded in `OrderController.SaveOredr` but no action calls it yet, and the admin dashboard and collection page use static markup.
- The storefront uses Identity cookie authentication; the API login endpoint issues JWTs for the API controllers.

## Author

**Omar Ahmed** is a computer science student at Shorouk Academy in Cairo and a .NET developer working in C#, ASP.NET Core and SQL Server.

[![GitHub](https://img.shields.io/badge/GitHub-Omarahmed722-181717?style=flat-square&logo=github&logoColor=white)](https://github.com/Omarahmed722)
[![LinkedIn](https://img.shields.io/badge/LinkedIn-omarsoftwareengineer-0A66C2?style=flat-square&logo=linkedin&logoColor=white)](https://www.linkedin.com/in/omarsoftwareengineer)
