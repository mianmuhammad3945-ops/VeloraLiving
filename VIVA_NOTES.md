# Viva Notes — Velora Living (learn these, in your own words)

## One-minute summary
Velora Living is a furniture e-commerce site in ASP.NET Core MVC 10 with SQL
Server and EF Core Code-First. Customers browse, cart, check out with Cash on
Delivery, track orders and review purchased products. Admins manage products,
categories, customers, orders, reviews and reports.

## MVC flow (example: placing an order)
Browser → `CheckoutController.PlaceOrder` (POST, antiforgery token) → it loads the
database cart, re-checks stock, creates `Order` + `OrderItem`s + `Payment`,
reduces stock, clears the cart, one `SaveChangesAsync()` (one transaction) →
redirects to the confirmation View. Models = data/entities + ViewModels,
Views = Razor + Bootstrap, Controllers = logic. Services (`OrderPricingService`)
hold pricing rules so they can be unit tested. Dependency injection is set up in
`Program.cs` (`AddDbContext`, `AddIdentity`, `AddScoped<IOrderPricingService,...>`).

## Database design
- Identity tables + `ApplicationUser` 1—1 `CustomerProfile`, 1—many `Address`,
  `Order`, `Review`, and 1—1 `Cart`.
- `Category` 1—many `Product`; `Cart` 1—many `CartItem` (unique cart+product).
- `Order` 1—many `OrderItem`, 1—1 `Payment`, many—1 `Address`.
- `OrderItem` copies product name and unit price, so old invoices never change
  when an admin edits a product. That is intentional, not duplicate data.
- Constraints: unique order number, unique category name, one review per
  user/product, `decimal(18,2)` money, check constraints price > 0, stock ≥ 0,
  rating 1–5. `Restrict` deletes protect order history; a product with orders is
  hidden (`IsActive=false`) instead of deleted.

## Migrations
Code-First: I write C# entities and `ApplicationDbContext.OnModelCreating`
(Fluent API), then `dotnet ef migrations add InitialCreate` generates C# that
creates the SQL schema, and `database update` / `Database.MigrateAsync()` applies
it. Migration files are committed so any machine builds the same database.
Production: backup first, apply in a controlled/approved step — not automatically.

## Authentication & security
ASP.NET Core Identity hashes passwords (never plain text), unique emails, lockout
after 5 failed logins. `[Authorize]` for cart/profile/orders,
`[Authorize(Roles="Admin")]` for admin controllers. Antiforgery tokens on POSTs,
server + client validation, EF Core parameterised queries (no SQL injection),
uploaded images get random names + extension/size checks, secrets in environment
variables, no card details anywhere.

## Inventory logic to be ready to modify live
Delivery: Rs 2,500, free ≥ Rs 100,000 (`OrderPricingService` — one place to change).
Stock is checked when adding to cart AND again at checkout. Cancellation restores
stock once using `Order.StockRestored`; a cancelled order cannot be reopened.
Delivered marks the COD payment Paid. Review rule: non-cancelled order required.

## Docker
`Dockerfile` is multi-stage: SDK image restores/publishes, small ASP.NET runtime
image runs as a non-root user on port 8080. `docker-compose.yml` runs the web app
plus SQL Server 2022 with a named volume, healthcheck, and connection string from
environment variables (`.env`, never committed). `docker compose up --build`.

## CI/CD (GitHub Actions)
On push/PR to `main`: checkout → setup .NET 10 → restore → build Release → run
xUnit tests. On `main` only: build and push Docker image to GHCR, then an Azure
deploy job (production environment, can require approval) using GitHub secrets
`AZURE_WEBAPP_NAME` and `AZURE_WEBAPP_PUBLISH_PROFILE`. If tests fail, nothing
deploys. That is the point of CI/CD.

## Suggested honest Git commit plan (do this yourself)
Work in branches, run the app at each step, and commit what you understand:
1. `chore: scaffold ASP.NET Core MVC 10 solution and Bootstrap layout`
2. `feat: add EF Core entities, DbContext and InitialCreate migration`
3. `feat: Identity registration, login and Admin/Customer roles`
4. `feat: seed categories and products; product browsing, search and filters`
5. `feat: database shopping cart with stock validation`
6. `feat: checkout with Cash on Delivery, orders and inventory updates`
7. `feat: customer profile, addresses and order history`
8. `feat: admin dashboard, product/category management and image upload`
9. `feat: reviews, moderation and sales reports`
10. `test: xUnit pricing, stock and cancellation tests`
11. `chore: Dockerfile and Docker Compose with SQL Server`
12. `ci: GitHub Actions build, test, Docker and Azure deploy workflow`
13. `docs: README with run, Docker and Azure instructions`

## Likely viva questions
- Why a database cart, not session? It survives logout/restart and is relational.
- Why ViewModels? Views get exactly what they need; entities stay clean/safe.
- What if two people buy the last sofa? Checkout re-checks stock before saving;
  for high traffic you would add a row-version/concurrency token.
- How do you change the free-delivery limit? One constant in `OrderPricingService`,
  then update its test.
- Where are passwords? Hashed by Identity in `AspNetUsers`; demo passwords are
  Development seed values only.
