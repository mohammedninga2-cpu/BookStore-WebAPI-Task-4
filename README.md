# BookStore API

REST API for a bookstore built with ASP.NET Core Web API, Entity Framework Core and SQL Server, with JWT authentication on top of ASP.NET Core Identity.

## What's inside

- `Controllers/` - `Auth`, `Books`, `Authors`, `Categories`, `Orders`
- `DTOs/` - `BookDto`, `LoginDto`, `RegisterDto`
- `Models/` - `Book`, `Author`, `Category`, `Order`, `OrderItem`, `ApplicationUser`, `ApplicationDbContext`
- `Helpers/JwtService.cs` - issues the JWT tokens
- `Migrations/` - initial EF Core migration
- Swagger UI with a Bearer auth button

## Endpoints

| Route | Methods | Auth |
| --- | --- | --- |
| `/api/auth/register`, `/api/auth/login` | POST | anonymous |
| `/api/books` | GET, GET {id}, GET search, GET page, GET author/{id}, GET category/{id}, POST, PUT {id}, DELETE {id} | token required |
| `/api/authors` | GET, GET {id}, POST, PUT {id}, DELETE {id} | open |
| `/api/categories` | GET, GET {id}, POST, PUT {id}, DELETE {id} | open |
| `/api/orders` | GET, GET {id}, POST, DELETE {id} | open |

## Run it

1. Start a local SQL Server. The connection string in `appsettings.json` points at `Server=.` and database `BookStoreAPI_DB`.
2. Put your own JWT key in `appsettings.Development.json` or in user secrets. The key in this repo is a placeholder, not a real secret.
3. `dotnet ef database update`
4. `dotnet run`, then open `/swagger`.
5. Register a user, log in, copy the token into the Authorize button.

## Notes

- Only the `Books` endpoints are behind `[Authorize]` right now. Putting the rest behind tokens is the next step.
- Task 4 of a .NET course. It follows the SQL project and the EF Core task in my other repositories.
