# 🛒 E-Commerce Backend API (.NET 8)

A full-featured **E-Commerce Backend Web API** built with **ASP.NET Core (.NET 8)**, following Clean Architecture, SOLID principles, and production-ready patterns such as Repository, Unit of Work, and Specification.

---

## 🚀 Features

### 🔐 Authentication & Security
- JWT Authentication
- Role-Based Authorization
- Secure endpoints structure

### 🛍 Product Management
- Product Catalog
- Filtering
- Sorting
- Pagination
- Searching
- Dynamic Specification Pattern

### 🏬 Brands & Types
- Full CRUD support
- Category-based filtering

### 💳 Payment Integration
- Stripe Payment Gateway
- Order creation workflow
- Saving order history
- Payment status handling

### 🛒 Shopping Basket
- Basket handling service
- Redis caching for performance
- Persistent basket per user

### 📦 Orders Module
- Order creation
- Delivery methods
- Price calculation
- Tracking order status

### ⚙️ Infrastructure
- Entity Framework Core
- SQL Server
- Repository Pattern
- Unit of Work Pattern
- AutoMapper
- Caching (In-Memory / Redis)

---

## 📁 Project Architecture

```
/Core
  /Entities
  /Interfaces
  /Specifications

/Infrastructure
  /Data
  /Repositories
  /Services

/API
  /Controllers
  /DTOs
  /Extensions
  /Middleware
```

Designed with maintainability, separation of concerns, and scalability in mind.

---

## 🛠 Tech Stack

- ASP.NET Core (.NET 8)
- SQL Server
- Entity Framework Core
- AutoMapper
- Redis
- Stripe Payments
- Dependency Injection
- Clean Architecture

---

## ▶️ How to Run

1. Clone the repository:
   ```bash
   git clone <repo-url>
   ```

2. Update `appsettings.json` with:
   - SQL connection string  
   - Stripe secret key  
   - Redis connection (optional)

3. Run database migrations:
   ```bash
   dotnet ef database update
   ```

4. Start the API:
   ```bash
   dotnet run
   ```

---

## 📬 Contact  
If you'd like to discuss system design, backend architecture, or contribute — feel free to reach out!

---

