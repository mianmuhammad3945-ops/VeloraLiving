# Velora Living â€” Furniture & Home Decor E-Commerce

**Velora Living** is an original Pakistani furniture and home-decor store: sheesham
sofas, beds, dining sets, lamps and hand-knotted rugs, priced in **PKR (Rs)**,
with **Cash on Delivery**. Built for the ASP.NET Core MVC 10 semester project.

## Features (all 12 assignment modules)

1. **Auth** â€” register, login, logout, ASP.NET Core Identity (hashed passwords,
   lockout), validation, `Admin` and `Customer` roles.
2. **Profile** â€” view/update personal and contact details, change password,
   delivery addresses (add / edit / delete / default).
3. **Products (admin)** â€” create, edit, delete/hide, image upload (JPG/PNG/WebP/SVG,
   max 5 MB), price, stock, active/featured.
4. **Categories (admin)** â€” create, edit, delete (blocked while products exist),
   browse products by category.
5. **Browsing & search** â€” all products, details page, search by name/description,
   filter by category, sort by price/name, in-stock filter, availability badges.
6. **Shopping cart** â€” stored in the database (`Cart` + `CartItem`), add / remove /
   update quantity, subtotal, delivery, total, stock validation. Login is required.
7. **Orders** â€” unique order number (`VL-YYYYMMDD-XXXXXXXX`), order details,
   history, status tracking; admin sets Pending / Confirmed / Processing /
   Shipped / Delivered / Cancelled.
8. **Checkout & payment** â€” saved or new delivery address, order summary,
   delivery **Rs 2,500, free at Rs 100,000+**, Cash on Delivery only, `Payment`
   record (Pending â†’ Paid on delivery, or Cancelled). No card details, ever.
9. **Admin dashboard** â€” customers, products, orders, sales, pending orders,
   low stock; manage products, categories, customers, orders, reviews.
10. **Inventory** â€” stock decreases when an order is placed, over-ordering is
    blocked in cart and again at checkout, cancellation restores stock exactly once.
11. **Reviews & ratings** â€” only a customer with a **non-cancelled order** for that
    product can review it (chosen so it is easy to demonstrate); reviews show on
    the product page; admin can delete inappropriate reviews.
12. **Reports** â€” customer order history/details; admin sales report,
    product-wise sales, and order-status report.

## Tech stack

C# Â· ASP.NET Core MVC (.NET 10, `net10.0`) Â· SQL Server Â· EF Core Code-First +
Migrations Â· ASP.NET Core Identity Â· Bootstrap 5 Â· xUnit Â· Docker Â· GitHub Actions

Entities: `ApplicationUser`, Identity roles, `CustomerProfile`, `Address`,
`Category`, `Product`, `Cart`, `CartItem`, `Order`, `OrderItem`, `Payment`,
`Review` â€” with foreign keys, unique indexes (order number, one cart per user,
one review per user/product), decimal precision and check constraints.

## Run it (easiest â€” Windows + Visual Studio)

Prerequisites: **.NET 10 SDK**, **Visual Studio 2022/2026** with the
*ASP.NET and web development* workload (this installs **SQL Server LocalDB**).

1. Unzip the project.
2. Open `VeloraLiving.sln`.
3. Make sure `VeloraLiving` is the startup project, then press **Run (F5)**.
4. Browser opens at **http://localhost:5123** (or the URL Visual Studio shows).

In Development the app automatically applies EF migrations and seeds categories,
12 products, roles and the demo accounts â€” you do not create the database by hand.
Default connection string (in `VeloraLiving/appsettings.json`, no secrets):

```
Server=(localdb)\mssqllocaldb;Database=VeloraLivingDb;Trusted_Connection=True;MultipleActiveResultSets=true
```

If LocalDB is missing, install it with Visual Studio Installer, use SQL Server
Express and change `DefaultConnection`, or use Docker below.

## Run it (command line)

```bash
dotnet run --project VeloraLiving --launch-profile http
# open http://localhost:5123
```

## Demo logins (Development only â€” change before any real use)

| Role | Email | Password |
|---|---|---|
| Admin | admin@veloraliving.pk | Admin12345 |
| Customer | customer@veloraliving.pk | Customer12345 |

These are development seed defaults. Override with environment variables
`Seed__AdminPassword` / `Seed__CustomerPassword`. Never use them in production.

Try the full flow: login as customer â†’ Shop â†’ add a sofa â†’ Cart â†’ Checkout â†’
add address â†’ Place order â†’ login as admin â†’ Admin â†’ Orders â†’ set Delivered â†’
Reports. Then review the product as the customer.

## Migrations

Migration files are included in `VeloraLiving/Data/Migrations/`.

```bash
dotnet tool install --global dotnet-ef
dotnet ef migrations add MyChange --project VeloraLiving
dotnet ef database update --project VeloraLiving
```

## Tests

```bash
dotnet test VeloraLiving.sln
```

xUnit tests cover delivery fee, totals, cart line total, stock validation,
order-number format, negative prices, and "cancelling twice restores stock once".
Also test manually for the viva: empty forms, invalid email, negative price,
too-large quantity, wrong password, and opening `/Admin` as a customer (blocked).

## Docker

Prerequisite: Docker Desktop.

```bash
cp .env.example .env        # then edit .env: set a strong SA_PASSWORD
docker compose up --build   # app + SQL Server
# open http://localhost:8080
docker compose down         # stop (add -v to also delete the database volume)
```

Secrets come from `.env` / environment variables. `.env` is git-ignored.

## GitHub and CI/CD

**Azure deployment is skipped for this project (instructor's decision).**
No Azure account, Azure SQL, publish profile or Azure secrets are needed.

The code is on GitHub: https://github.com/mianmuhammad3945-ops/VeloraLiving
It includes `Dockerfile`, `docker-compose.yml` and `.github/workflows/ci-cd.yml`.





1. Never commit `.env` or passwords.
2. Push to `main`: GitHub Actions restores, builds, tests, then builds and pushes
   a Docker image to GHCR (`ghcr.io/<you>/<repo>:latest`).
3. Open the **Actions** tab and check the pipeline is green. That is your
   CI/CD demonstration.

## Honest notes

- Product pictures are real photos stored locally in `wwwroot/images/products/`,
  so the shop looks complete offline. Admins can upload their own photos.
- Bootstrap/jQuery load from CDN, so the prettiest styling needs internet once.
- Demo passwords, LocalDB and automatic Development seeding are for class use.
- Learn the code before the viva: `VIVA_NOTES.md` explains every part.
