# 🚀 ElevateMarketing

<div align="center">

![ASP.NET Core](https://img.shields.io/badge/ASP.NET_Core-9.0-purple?style=for-the-badge&logo=dotnet)
![C#](https://img.shields.io/badge/C%23-.NET-blue?style=for-the-badge&logo=csharp)
![SQL Server](https://img.shields.io/badge/SQL_Server-Database-red?style=for-the-badge&logo=microsoftsqlserver)
![JavaScript](https://img.shields.io/badge/JavaScript-ES6-yellow?style=for-the-badge&logo=javascript)
![HTML5](https://img.shields.io/badge/HTML5-Markup-orange?style=for-the-badge&logo=html5)
![CSS3](https://img.shields.io/badge/CSS3-Styling-blue?style=for-the-badge&logo=css3)

### Full Stack Digital Marketing Platform

*A modern web application built using ASP.NET Core Web API, SQL Server, HTML, CSS and JavaScript.*

</div>

---

# 📖 Overview

ElevateMarketing is a full-stack digital marketing platform designed to provide businesses with a centralized system for managing products, customers, authentication, marketing campaigns, and administrative operations.

The project follows a modern client-server architecture using **ASP.NET Core Web API** as the backend and **HTML/CSS/JavaScript** as the frontend.

---

# ✨ Features

## 👤 User Features

- User Registration
- Secure Login
- JWT Authentication
- Password Hashing (BCrypt)
- User Profile
- Product Catalog
- Product Search
- Product Filtering
- Product Details
- Shopping Cart
- Wishlist
- Customer Reviews
- Product Ratings
- Responsive Design

---

## 🛠 Admin Features

- Admin Dashboard
- Product Management
- User Management
- Inventory Management
- Category Management
- Order Management
- Dashboard Statistics
- Sales Reports

---

## ⭐ Special Features

- Live Product Search
- AI Product Recommendation (Planned)
- Customer Reviews
- Wishlist
- JWT Authentication
- Secure Password Encryption
- Responsive UI
- REST API Architecture

---

# 🖥 Technology Stack

## Backend

- ASP.NET Core 9 Web API
- C#
- Entity Framework Core
- SQL Server
- JWT Authentication
- BCrypt Password Hashing

---

## Frontend

- HTML5
- CSS3
- JavaScript (ES6)
- Fetch API

---

## Database

- Microsoft SQL Server
- Entity Framework Core
- Code First Approach

---

## Development Tools

- Visual Studio 2022
- SQL Server Management Studio (SSMS)
- Git
- GitHub
- Postman

---

# 📂 Project Structure

```text
ElevateMarketing.API
│
├── Controllers
│   ├── AuthController.cs
│   ├── ProductsController.cs
│   └── ...
│
├── Models
│
├── DTOs
│
├── Data
│
├── Services
│
├── Middleware
│
├── wwwroot
│   │
│   ├── css
│   │
│   ├── js
│   │
│   ├── images
│   │
│   └── index.html
│
├── Program.cs
├── appsettings.json
├── appsettings.Development.json
└── ElevateMarketing.API.csproj
```

---

# 🗄 Database

Main Tables

- Users
- Products
- Categories
- Orders
- OrderItems
- Reviews
- Wishlist
- Cart

---

# 🔐 Authentication

Authentication is implemented using:

- JWT Tokens
- BCrypt Password Hashing
- Role Based Authorization

API Endpoints

```http
POST /api/auth/register
```

```http
POST /api/auth/login
```

Example Login Response

```json
{
  "token": "JWT_TOKEN",
  "user": {
    "id": 1,
    "email": "user@example.com",
    "role": "Customer"
  }
}
```

---

# 🚀 Getting Started

## Clone Repository

```bash
git clone https://github.com/YOUR_USERNAME/ElevateMarketing.git
```

---

## Navigate to Project

```bash
cd ElevateMarketing.API
```

---

## Restore Packages

```bash
dotnet restore
```

---

## Update Connection String

Open

```text
appsettings.json
```

Update

```json
"ConnectionStrings": {
    "DefaultConnection": "YOUR_SQL_SERVER_CONNECTION"
}
```

---

## Apply Database

```bash
dotnet ef database update
```

---

## Run Application

```bash
dotnet run
```

or

Press

```
F5
```

inside Visual Studio.

---

# 📸 Screenshots

## Home Page

> Add screenshot here

```
screenshots/home.png
```

---

## Login Page

> Add screenshot here

```
screenshots/login.png
```

---

## Dashboard

> Add screenshot here

```
screenshots/dashboard.png
```

---

## Product Page

> Add screenshot here

```
screenshots/products.png
```

---

# 📈 Future Improvements

- Payment Gateway Integration
- Email Verification
- Forgot Password
- Live Chat
- AI Marketing Assistant
- Push Notifications
- Mobile Application
- Analytics Dashboard
- Coupon System
- QR Code Products
- Invoice Generation
- Excel Export
- PDF Reports

---

# 📚 Learning Objectives

This project demonstrates practical implementation of:

- ASP.NET Core Web API
- RESTful API Development
- Entity Framework Core
- SQL Server
- JWT Authentication
- CRUD Operations
- Responsive Frontend Design
- Git & GitHub Version Control
- Software Architecture
- Secure Authentication

---

# 🤝 Contributing

Contributions are welcome.

1. Fork the repository.
2. Create a feature branch.
3. Commit your changes.
4. Push to your branch.
5. Open a Pull Request.

---

# 👨‍💻 Author

**Jawad Ahmad**

- GitHub: https://github.com/jawad-ipynb

---

# 📄 License

This project was developed for educational purposes as a university Final Year Project.

© 2026 Jawad Ahmad. All Rights Reserved.

---

<div align="center">

⭐ If you found this project helpful, consider giving it a star on GitHub.

</div>
