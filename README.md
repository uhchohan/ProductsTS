# Harbor

A React TypeScript product catalog served on the same HTTPS origin as its ASP.NET Core API.

## Run on Windows
Install .NET 10 SDK or newer with the .NET 10 runtime, Windows PowerShell 5.1 or PowerShell 7 and SQL Server Express LocalDB. The distribution includes a compiled React client. For a source checkout or frontend changes use Node 24 and npm.

From the solution directory run:

```powershell
dotnet dev-certs https --trust
powershell -ExecutionPolicy RemoteSigned -File .\Start.ps1
```

Open https://localhost:7292 and sign in as **admin@example.com** using the password you entered. Set AdminEmail before starting to use your own email. Supply the password on the first run before allowing registrations. Seeding runs only while the database is empty. Subsequent runs can leave the prompt blank. Development OpenAPI UI is at /swagger.

## Catalog
Sign in as admin to add, edit and delete products. Public sign-up creates a member with read-only catalog access. Search by name or unique SKU. Unit prices use USD and stock is a nonnegative integer. Inventory value is price times quantity summed over all products.

GET /api/products and GET /api/products/{id} require login. Admins can POST to the collection and PUT or DELETE an individual product. The request body for writes is {"name":"Notebook","sku":"NB-01","price":4.95,"stock":25}.

## How it works
- ProductsController depends on IProductService. ProductService validates DTOs, applies Product domain rules and calls IProductRepository. EF Core saves each change atomically. A unique index enforces SKU uniqueness. Deleting the creator retains the product and clears the optional foreign key.
- AuthController delegates to IAuthService for Identity login and renewal. ITokenService issues access and refresh tokens.
- React Router and Auth context protect the dashboard and directory. The service keeps the bearer token in memory and shares one refresh request between simultaneous callers.
- API controllers enforce the Manage policy, map requests and compose scoped services through dependency injection. Public registration ignores any requested role.
- Application validates input with FluentValidation and prevents self-editing and self-deletion. Domain defines the member, access levels and repository contract.
- Infrastructure implements the repository via Identity and EF Core. The account holds a single access level projected into a JWT role claim. Identity manages password hashing, concurrency and failed login lockouts. Migrations apply at startup to HarborProducts. Override ConnectionStrings__Default for another SQL Server.
- JWTs expire in 10 minutes. A protected Secure HttpOnly SameSite Strict cookie allows renewal for up to seven days. Login and refresh rotate the security stamp, so there is one active session per user. Editing an account also invalidates its session. The signing key is process-local. Production replicas need shared signing and data protection keys, controlled migration deployment and configured secrets.

## Development and verification
Run `dotnet test` from the solution root. Integration tests create and drop a uniquely named LocalDB database. In frontend run `npm ci`, `npm run typecheck`, `npm test`, then `npm run build` to replace API/wwwroot. For live editing run `npm run dev` alongside the API. The Vite proxy trusts the local development certificate. The GitHub Actions workflow tests and publishes a deployable artifact. No deployment destination is configured.


