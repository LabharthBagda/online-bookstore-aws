# Online Bookstore System on AWS Cloud Infrastructure

An ASP.NET Core MVC full-stack bookstore for browsing, searching, and booking books. It uses ASP.NET Core Identity for authentication and role-based authorization, Entity Framework Core with SQL Server, Bootstrap 5, and AWS deployment guidance for Elastic Beanstalk plus Amazon RDS for SQL Server.

## Full Project Folder Structure

```text
BookstoreAws/
├── BookstoreAws.csproj
├── Program.cs
├── appsettings.json
├── appsettings.Development.json
├── Properties/
│   └── launchSettings.json
├── Controllers/
│   ├── AccountController.cs
│   ├── AdminController.cs
│   ├── BooksController.cs
│   ├── BookingsController.cs
│   ├── HomeController.cs
│   └── UserDashboardController.cs
├── Data/
│   ├── ApplicationDbContext.cs
│   ├── DbSeeder.cs
│   └── Migrations/
│       ├── 20260415170000_InitialCreate.cs
│       └── ApplicationDbContextModelSnapshot.cs
├── Models/
│   ├── ApplicationUser.cs
│   ├── AuditLog.cs
│   ├── Book.cs
│   ├── BookingOrder.cs
│   ├── BookingStatus.cs
│   ├── Category.cs
│   ├── ContactMessage.cs
│   └── ErrorViewModel.cs
├── Services/
│   ├── BookService.cs
│   ├── BookingService.cs
│   ├── DashboardService.cs
│   ├── IBookService.cs
│   ├── IBookingService.cs
│   └── IDashboardService.cs
├── ViewModels/
│   ├── AdminDashboardViewModel.cs
│   ├── BookingCreateViewModel.cs
│   ├── BookSearchViewModel.cs
│   ├── LoginViewModel.cs
│   ├── ProfileViewModel.cs
│   ├── RegisterViewModel.cs
│   └── UserDashboardViewModel.cs
├── Views/
│   ├── _ViewImports.cshtml
│   ├── _ViewStart.cshtml
│   ├── Account/
│   ├── Admin/
│   ├── Books/
│   ├── Bookings/
│   ├── Home/
│   ├── Shared/
│   └── UserDashboard/
└── wwwroot/
    └── css/
        └── site.css
```

## Appsettings Configuration

Local development uses SQL Server LocalDB by default:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=OnlineBookstoreAwsLocalDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
  },
  "SeedAdmin": {
    "Email": "admin@bookstore.local",
    "Password": "Admin@12345",
    "FullName": "System Administrator"
  },
  "LowStockThreshold": 5
}
```

For AWS production, override values using Elastic Beanstalk environment variables:

```text
ConnectionStrings__DefaultConnection=Server=<rds-endpoint>,1433;Database=OnlineBookstoreAwsDb;User Id=<user>;Password=<password>;Encrypt=True;TrustServerCertificate=True;MultipleActiveResultSets=true
SeedAdmin__Email=admin@example.com
SeedAdmin__Password=<strong-password>
SeedAdmin__FullName=System Administrator
ASPNETCORE_ENVIRONMENT=Production
```

Do not commit production secrets.

## Models

Core EF Core entities:

- `ApplicationUser`: Identity user with `FullName`, `Address`, `CreatedAt`, and order navigation.
- `Category`: bookstore category with unique name.
- `Book`: title, author, ISBN, category, description, price, stock, image URL, timestamps.
- `BookingOrder`: user, book, quantity, order date, status, delivery address, contact number.
- `AuditLog`: simple admin activity tracking.
- `ContactMessage`: optional support/contact table.

## Data Layer And DbContext

`ApplicationDbContext` inherits from `IdentityDbContext<ApplicationUser>` and exposes:

- `Categories`
- `Books`
- `BookingOrders`
- `ContactMessages`
- `AuditLogs`

Important database rules:

- Unique category names.
- Unique ISBN values.
- `Book -> Category` uses restricted delete.
- `BookingOrder -> Book` uses restricted delete.
- `BookingOrder.Status` is stored as a readable string.

## Seed Data

`DbSeeder` creates:

- Roles: `Admin`, `User`
- Admin user: `admin@bookstore.local`
- Admin password: `Admin@12345`
- Sample categories: Computer Science, Business, Fiction, Self Help
- Sample books with realistic stock, price, ISBN, and image URLs

Change the seeded admin credentials before production deployment.

## Authentication And Role Setup

The app uses ASP.NET Core Identity:

- Users register through `/Account/Register`.
- Registered users are assigned the `User` role.
- The seeded admin account is assigned the `Admin` role.
- Admin controller actions are protected with `[Authorize(Roles = "Admin")]`.
- Booking and dashboard actions require authenticated users.

## Controllers

- `HomeController`: landing page and error handling.
- `AccountController`: registration, login, logout, profile, access denied.
- `BooksController`: catalog search/filter and book details.
- `BookingsController`: order form, availability validation, confirmation, history.
- `UserDashboardController`: user summary and recent orders.
- `AdminController`: dashboard, books, categories, users, orders, reports, status updates.

## Views

Razor views include:

- Home page with search and featured books.
- Login and register forms.
- Catalog page with category filtering.
- Book details page with availability display.
- Booking form and confirmation page.
- User dashboard and order history.
- Admin dashboard, inventory, categories, users, orders, and reports.

Bootstrap 5 is loaded from CDN and custom styles live in `wwwroot/css/site.css`.

## Startup / Program Configuration

`Program.cs` configures:

- SQL Server EF Core context.
- ASP.NET Core Identity with roles.
- Application cookie paths.
- MVC routing.
- Service registration for book, booking, and dashboard services.
- Automatic database migration and seed execution at startup.
- Production exception handling and HSTS.

## Local Setup

Prerequisites:

- .NET 8 SDK
- SQL Server LocalDB, SQL Server Express, or SQL Server Developer Edition
- Optional: `dotnet-ef` CLI tool

Install EF tool if needed:

```bash
dotnet tool install --global dotnet-ef
```

Restore packages:

```bash
dotnet restore
```

Apply migrations:

```bash
dotnet ef database update
```

Run locally:

```bash
dotnet run
```

Open:

```text
https://localhost:7068
```

Default admin:

```text
Email: admin@bookstore.local
Password: Admin@12345
```

## Database Migration Commands

Create a new migration after model changes:

```bash
dotnet ef migrations add MigrationName
```

Apply migrations:

```bash
dotnet ef database update
```

Generate SQL script for review or deployment:

```bash
dotnet ef migrations script --idempotent -o migrations.sql
```

## AWS Elastic Beanstalk Deployment

Elastic Beanstalk is the recommended hosting path for this academic cloud project because it simplifies provisioning, deployment, health checks, logs, and scaling.

1. Create an AWS account and install the AWS CLI.
2. Install the Elastic Beanstalk CLI if you want command-line deployments.
3. Create an Elastic Beanstalk application using the `.NET on Windows Server` platform.
4. Create an environment, preferably load-balanced for production-like scaling.
5. Publish the app:

```bash
dotnet publish -c Release -o publish
```

6. Zip the contents of the `publish` folder and upload it to Elastic Beanstalk.
7. Add environment variables in Elastic Beanstalk configuration:

```text
ASPNETCORE_ENVIRONMENT=Production
ConnectionStrings__DefaultConnection=<RDS SQL Server connection string>
SeedAdmin__Email=<admin email>
SeedAdmin__Password=<strong admin password>
SeedAdmin__FullName=System Administrator
```

8. Deploy and review Elastic Beanstalk health status.
9. Check logs through the Elastic Beanstalk console or CloudWatch Logs.

## AWS RDS SQL Server Setup

1. Create an Amazon RDS SQL Server instance.
2. Use a private subnet group where possible.
3. Create a database named `OnlineBookstoreAwsDb`.
4. Configure a security group for the RDS instance.
5. Allow inbound TCP 1433 only from the Elastic Beanstalk environment security group.
6. Use a strong master password and store it in Elastic Beanstalk environment variables or AWS Secrets Manager.
7. Use this connection string pattern:

```text
Server=<rds-endpoint>,1433;Database=OnlineBookstoreAwsDb;User Id=<user>;Password=<password>;Encrypt=True;TrustServerCertificate=True;MultipleActiveResultSets=true
```

## Security Groups

- Elastic Beanstalk app security group:
  - Inbound: HTTP 80 and HTTPS 443 from users/load balancer.
  - Outbound: SQL Server 1433 to RDS security group.
- RDS security group:
  - Inbound: SQL Server 1433 only from Elastic Beanstalk app security group.
  - Do not open SQL Server directly to the public internet.

## Scaling And Reliability Notes

- Use a load-balanced Elastic Beanstalk environment for multiple EC2 instances.
- Keep session state cookie-based or move distributed state to ElastiCache if needed.
- Use RDS automated backups and Multi-AZ for higher availability.
- Add database indexes for frequent reporting/search fields as usage grows.
- Serve uploaded book images from S3 or CloudFront in a production extension.
- Use CloudWatch metrics and alarms for CPU, memory, HTTP 5xx, latency, and RDS storage.
- Run migrations carefully in production; for stricter environments, deploy reviewed SQL scripts instead of automatic startup migrations.

## Logging And Monitoring

- ASP.NET Core logging is enabled through the default logging providers.
- Elastic Beanstalk can stream application and IIS logs to CloudWatch.
- Use CloudWatch alarms for application health and RDS CPU/storage.
- Consider AWS X-Ray or OpenTelemetry for distributed tracing in a larger system.

## Screenshots

Add screenshots after running the project:

- Home page
- Book catalog
- Book details
- Booking confirmation
- User dashboard
- Admin dashboard
- Manage books
- Manage orders

## Notes

This project is intentionally practical but compact enough for a final-year cloud application submission. The structure separates models, data access, services, controllers, views, and configuration while keeping the deployment path understandable.
