# Online Bookstore System on Cloud Infrastructure

Full-stack ASP.NET Core MVC bookstore with MongoDB, cookie authentication, role-based authorization, Bootstrap 5, and cloud deployment support. The same ASP.NET Core app serves both the backend and the Razor UI, so hosting the web app also hosts the UI.

## Project Structure

```text
BookstoreAws/
├── BookstoreAws.csproj
├── Program.cs
├── Dockerfile
├── render.yaml
├── appsettings.json
├── appsettings.Development.json
├── Controllers/
├── Data/
│   ├── DbSeeder.cs
│   ├── MongoDbContext.cs
│   └── MongoDbSettings.cs
├── Models/
├── Services/
├── ViewModels/
├── Views/
├── Properties/
└── wwwroot/
```

## Tech Stack

- Frontend/UI: ASP.NET Core MVC Razor views
- Backend: ASP.NET Core MVC with C#
- Database: MongoDB / MongoDB Atlas
- Authentication: secure cookie authentication with hashed passwords
- Authorization: role claims for `Admin` and `User`
- Styling: Bootstrap 5
- Cloud database: MongoDB Atlas M0 free cluster
- Cloud UI/backend hosting: Render free web service using Docker

## Configuration

Local development uses this default MongoDB configuration:

```json
{
  "MongoDb": {
    "ConnectionString": "mongodb://localhost:27017",
    "DatabaseName": "OnlineBookstoreCloudDb"
  }
}
```

Production uses environment variables:

```text
MongoDb__ConnectionString=mongodb+srv://<user>:<password>@<cluster-url>/OnlineBookstoreCloudDb?retryWrites=true&w=majority
MongoDb__DatabaseName=OnlineBookstoreCloudDb
ASPNETCORE_ENVIRONMENT=Production
SeedAdmin__Email=admin@bookstore.local
SeedAdmin__Password=Admin@12345
SeedAdmin__FullName=System Administrator
```

Do not commit real passwords or production connection strings.

## Models

- `ApplicationUser`: user profile, email, password hash, roles
- `ApplicationRole`: seeded role names
- `Category`: book category
- `Book`: title, author, ISBN, category, description, price, stock, image URL, timestamps
- `BookingOrder`: user, book, quantity, date, status, delivery address, contact number
- `AuditLog`: admin action log
- `ContactMessage`: optional support message table

MongoDB uses ObjectId string identifiers.

## Seed Data

At startup, the app creates:

- Roles: `Admin`, `User`
- Default admin user
- Sample categories
- Sample books
- MongoDB indexes for user email, roles, category names, ISBN, and order user IDs

Default admin:

```text
Email: admin@bookstore.local
Password: Admin@12345
```

Change this password for any public deployment.

## Local Run With MongoDB

Install:

- .NET 8 SDK
- MongoDB Community Server, or use MongoDB Atlas directly

Restore and build:

```powershell
cd "C:\Users\Admin\Documents\New project"
dotnet restore
dotnet build
```

If you have MongoDB running locally:

```powershell
dotnet run
```

Open:

```text
https://localhost:7068
http://localhost:5068
```

If you want to use MongoDB Atlas locally instead:

```powershell
$env:MongoDb__ConnectionString="mongodb+srv://<user>:<password>@<cluster-url>/OnlineBookstoreCloudDb?retryWrites=true&w=majority"
$env:MongoDb__DatabaseName="OnlineBookstoreCloudDb"
dotnet run
```

## Free Cloud Deployment

Recommended free setup:

- Database: MongoDB Atlas M0 free cluster
- UI and backend: Render free web service

MongoDB Atlas M0 is free for learning/prototyping with limited storage and throughput. Render free web services can host the Dockerized ASP.NET Core app, but they spin down after inactivity and are not for production workloads.

## Step 1: Push To GitHub

```powershell
cd "C:\Users\Admin\Documents\New project"
git remote add origin https://github.com/YOUR_USERNAME/online-bookstore-cloud.git
git push -u origin main
```

If `origin` already exists:

```powershell
git remote set-url origin https://github.com/YOUR_USERNAME/online-bookstore-cloud.git
git push -u origin main
```

## Step 2: Create MongoDB Atlas Free Cluster

1. Go to MongoDB Atlas.
2. Create a free M0 cluster.
3. Create a database user with password authentication.
4. In Network Access, add your IP for local testing.
5. For Render deployment, either add Render outbound IPs if available on your plan or temporarily allow:

```text
0.0.0.0/0
```

For a student/demo project this is simple, but for real production use restrict network access.

6. Copy the connection string.

It should look like:

```text
mongodb+srv://bookstoreUser:<password>@cluster0.xxxxx.mongodb.net/OnlineBookstoreCloudDb?retryWrites=true&w=majority
```

## Step 3: Deploy UI And Backend On Render

1. Go to Render.
2. Create a new **Web Service**.
3. Connect your GitHub repository.
4. Choose Docker deployment.
5. Select the free instance type.
6. Add environment variables:

```text
ASPNETCORE_ENVIRONMENT=Production
MongoDb__DatabaseName=OnlineBookstoreCloudDb
MongoDb__ConnectionString=mongodb+srv://<user>:<password>@<cluster-url>/OnlineBookstoreCloudDb?retryWrites=true&w=majority
SeedAdmin__Email=admin@bookstore.local
SeedAdmin__Password=Admin@12345
SeedAdmin__FullName=System Administrator
```

7. Deploy.

Render will build the Dockerfile and host the MVC UI plus backend at a URL like:

```text
https://online-bookstore-cloud.onrender.com
```

## Important Free Hosting Notes

- Render free web services spin down after idle time, so the first request after inactivity may be slow.
- MongoDB Atlas M0 is suitable for demos, learning, and final-year projects, not production traffic.
- Do not store secrets in `appsettings.json`.
- Use a stronger admin password before sharing the public URL.
- If the app fails on startup, check Render logs first. Most issues are MongoDB connection string or Atlas network access settings.

## Main Features

User:

- Register, login, logout
- Browse and search books
- View details and stock
- Place bookings/orders
- View confirmation and order history
- Manage profile

Admin:

- Role-protected admin dashboard
- Manage books
- Manage categories
- View users
- View orders
- Change order status
- Dashboard statistics and low-stock list

## Screenshots

Add screenshots after deployment:

- Home page
- Catalog
- Book details
- Booking confirmation
- User dashboard
- Admin dashboard
- Manage books
- Manage orders
