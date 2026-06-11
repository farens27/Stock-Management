# Mini Project Specification

# Inventory & Stock Management System

## Overview

Build a full-stack web application using **.NET C# Blazor (WebAssembly or Server)** for the frontend and an **ASP.NET Core Web API** for the backend. This application will allow warehouse administrators to manage product categories and track inventory stock levels.

The application uses a decoupled architecture where the Blazor frontend communicates with the .NET backend via REST APIs, storing data persistently in a **database (e.g., SQL Server, PostgreSQL, or an In-Memory Database for testing)**.

---

# Objectives

Participants will:

- Practice prompt engineering
- Use AI coding assistants to generate code
- Apply project rules
- Perform AI-assisted code review
- Refactor AI-generated code
- Understand API integration with Blazor

---

# Technology Stack

- **Frontend:** .NET 8/9 Blazor (WebAssembly or Server)
- **Backend:** ASP.NET Core Web API
- **Language:** C#
- **Styling:** Tailwind CSS / Bootstrap / MudBlazor (Choose one)
- **Database Access:** Entity Framework Core
- **Database:** SQL Server / PostgreSQL (or In-Memory for local dev)

---

# Authentication Module

## Login Page

URL:

```text
/login
```

Credentials:

```text
Username: admin
Password: admin123
```

Requirements:

- Validate username
- Validate password
- Store login session (JWT Token or Cookie)
- Redirect to dashboard after login

---

# Dashboard Module

URL:

```text
/dashboard
```

Display:

- Total Products in Catalog
- Total Categories
- Low Stock Alerts (Products with quantity < 10)
- Out of Stock Items

Requirements:

- Dashboard metric cards
- Responsive layout
- Real-time data fetched from the .NET Web API

---

# Category Management Module

## List Categories

URL:

```text
/categories
```

Features:

- View product categories
- Search categories by name
- Delete category
- Edit category

---

## Create Category

URL:

```text
/categories/new
```

Fields:

- Category Name
- Description

Validation:

- Required fields
- Minimum 3 characters for Category Name

---

## Edit Category

URL:

```text
/categories/edit/{id}
```

Requirements:

- Load existing data via API `GET` request
- Update category data via API `PUT` request
- Handle success/error notifications

---

# Category Data Model

```csharp
public class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}
```

---

# Product (Stock) Management Module

## List Products

URL:

```text
/products
```

Features:

- View inventory stock
- Filter by category
- Sort by stock quantity
- Delete product
- Quick update stock quantity (+ / -)

---

## Add New Product

URL:

```text
/products/new
```

Fields:

- Product Name
- SKU (Stock Keeping Unit)
- Category (Dropdown selection)
- Price
- Quantity in Stock

Validation:

- All fields required
- Price must be greater than 0
- Quantity cannot be negative

---

# Product Data Model

```csharp
public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string SKU { get; set; } = string.Empty;
    public int CategoryId { get; set; }
    public decimal Price { get; set; }
    public int Quantity { get; set; }
    
    // Navigation property
    public Category? Category { get; set; }
}
```

---

# Navigation

```text
Dashboard
Categories
Inventory (Products)
Logout
```

---

# Suggested Architecture Structure

```text
Solution (e.g., StockManagement.sln)
├── StockManagement.Api (Backend)
│   ├── Controllers/
│   │   ├── AuthController.cs
│   │   ├── CategoriesController.cs
│   │   └── ProductsController.cs
│   ├── Data/
│   │   └── AppDbContext.cs
│   ├── Models/
│   │   ├── Category.cs
│   │   └── Product.cs
│   └── Program.cs
│
├── StockManagement.Client (Frontend)
│   ├── Pages/
│   │   ├── Dashboard.razor
│   │   ├── Category/
│   │   └── Product/
│   ├── Services/
│   │   ├── ApiService.cs
│   │   └── AuthService.cs
│   ├── Shared/
│   │   ├── MainLayout.razor
│   │   └── NavMenu.razor
│   └── Program.cs
│
└── StockManagement.Shared (Class Library - Optional)
    ├── DTOs/
    └── ViewModels/
```

---

# Workshop Challenges

## Challenge 1

Generate:

- The .NET Solution structure
- Entity Framework Core models and `DbContext`
- Initial database migrations

## Challenge 2

Generate:

- The ASP.NET Core Web API Controllers for CRUD operations
- Blazor login page and JWT/Auth token handling

## Challenge 3

Generate:

- Category CRUD pages in Blazor
- HTTP Client service to talk to the Backend API

## Challenge 4

Generate:

- Product (Inventory) CRUD pages in Blazor
- Implement the "Low Stock" logic and dashboard data aggregation

## Challenge 5

Perform Code Review

Find:

- 1 Security Issue (e.g., missing authorization tags on controllers)
- 1 Performance Issue (e.g., over-fetching data)
- 1 Maintainability Issue

## Challenge 6

Refactor the project based on review findings.

---

# Acceptance Criteria

Application must:

- Backend API runs successfully (Swagger UI available)
- Blazor Frontend runs successfully and connects to the API
- Support Category CRUD
- Support Product/Stock CRUD
- Persist data in a database via Entity Framework Core
- Be responsive
- Follow project rules
