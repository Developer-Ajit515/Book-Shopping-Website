# 📚 Book Shopping Website

A modern **Book Shopping Website** built with **ASP.NET Core MVC (.NET 8)** using **Entity Framework Core**, **Repository Pattern**, **SQL Server**, and **ASP.NET Core Identity**. The application provides a complete online bookstore experience with customer and admin functionalities including shopping cart, order management, authentication, Stripe payment integration, email notifications, and SMS support.

---

## 🚀 Features

### 👤 Customer Features

- User Registration & Login
- ASP.NET Core Identity Authentication
- Browse Books
- Search Books
- Product Categories
- Product Details
- Add to Cart
- Update Cart Quantity
- Remove Items from Cart
- Checkout
- Online Payment (Stripe)
- Order Confirmation
- Order History
- User Profile Management
- Address Management
- Coupon Support
- Blog Section
- Product Ratings

---

### 🛠️ Admin Features

- Admin Dashboard
- Product Management
- Category Management
- Cover Type Management
- Company Management
- Coupon Management
- Blog Management
- User Management
- Order Management
- Inventory Management
- Sales Dashboard
- Monthly Reports
- Top Selling Products
- Customer Analytics
- Refund OTP Verification

---

## 🏗️ Architecture

The project follows a clean layered architecture.

```
BookShoppingWebsite
│
├── Ecomm_Project_1                (MVC Web Application)
├── Ecomm_Project_1.Models         (Models & ViewModels)
├── Ecomm_Project_DataAccess_1     (Repository + DbContext)
├── Ecomm_Project_Utility_1        (Utilities & Services)
└── SQL Server Database
```

### Design Patterns

- Repository Pattern
- Unit of Work Pattern
- Dependency Injection
- MVC Architecture

---

## 🛠️ Technologies Used

### Backend

- ASP.NET Core MVC (.NET 8)
- C#
- Entity Framework Core
- LINQ
- ASP.NET Core Identity

### Frontend

- HTML5
- CSS3
- Bootstrap
- JavaScript
- jQuery

### Database

- SQL Server

### Third-Party Services

- Stripe Payment Gateway
- Twilio SMS
- Email Service

### Development Tools

- Visual Studio 2022
- Git
- GitHub

---

## 📂 Project Structure

```
Ecomm_Project_1
│
├── Areas
│   ├── Admin
│   ├── Customer
│   └── Identity
│
├── Controllers
├── Views
├── wwwroot
├── Models
├── ViewModels
├── Program.cs
└── appsettings.json

Ecomm_Project_DataAccess_1
│
├── Data
├── Repository
├── IRepository
└── UnitOfWork

Ecomm_Project_1.Models
│
├── Models
├── DTOs
└── ViewModels

Ecomm_Project_Utility_1
│
├── Services
├── Email
├── Twilio
├── Stripe
└── DbInitializer
```

---

## 🗄️ Database Tables

- Products
- Categories
- CoverTypes
- Companies
- ShoppingCart
- OrderHeader
- OrderDetails
- ApplicationUsers
- UserAddresses
- Coupons
- Blogs
- RefundOtp

---

## 🔐 Authentication

- ASP.NET Core Identity
- Role-Based Authorization
- Customer Login
- Admin Login
- Email Confirmation
- Two Factor Authentication (2FA)

---

## 💳 Payment Gateway

Integrated with **Stripe** for secure online payments.

Features:

- Secure Checkout
- Payment Confirmation
- Order Tracking

---

## 📱 SMS Notifications

Integrated with **Twilio** for:

- OTP Verification
- Order Notifications

---

## 📧 Email Notifications

- Registration Email
- Order Confirmation
- Password Reset
- Notification Emails

---

## 📊 Admin Dashboard

Dashboard provides:

- Total Orders
- Monthly Sales
- Revenue
- Customer Statistics
- Top Selling Books
- Product Analytics

---

## 🔄 Application Workflow

```
User Registration

↓

Login

↓

Browse Books

↓

View Product

↓

Add To Cart

↓

Checkout

↓

Stripe Payment

↓

Place Order

↓

Order Confirmation

↓

Order History
```

---

## ⚙️ Installation

### Clone Repository

```bash
git clone https://github.com/Developer-Ajit515/Book-Shopping-Website.git
```

### Open Solution

Open the solution using **Visual Studio 2022**.

### Configure Database

Update your connection string inside:

```
appsettings.json
```

Example:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=.;Database=BookShoppingDB;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

### Apply Migrations

```bash
Update-Database
```

or

```bash
dotnet ef database update
```

### Run Project

```bash
dotnet run
```

---

## 📦 NuGet Packages

- Microsoft.EntityFrameworkCore
- Microsoft.EntityFrameworkCore.SqlServer
- Microsoft.AspNetCore.Identity.EntityFrameworkCore
- Stripe.net
- Twilio
- Microsoft.AspNetCore.Identity.UI

---

## ⭐ Key Functionalities

- Repository Pattern
- Unit of Work
- Dependency Injection
- Entity Framework Core
- Authentication & Authorization
- Shopping Cart
- Stripe Payment
- Email Notifications
- Twilio SMS
- Admin Dashboard
- Product Reviews
- Order Management

---

## 🚀 Future Enhancements

- Wishlist
- Product Comparison
- AI Book Recommendation
- Invoice PDF Generation
- Inventory Alerts
- REST API
- Mobile Application
- Multi-Vendor Support
- Razorpay Integration
- Google Login
- Social Authentication

---

## 📸 Screenshots

You can add screenshots here:

- Home Page
- Product Listing
- Product Details
- Shopping Cart
- Checkout
- Stripe Payment
- Admin Dashboard
- Order Management
- Sales Report

---

## 👨‍💻 Developer

**Ajit Singh**

**Full Stack .NET Developer**

### Skills

- ASP.NET Core MVC
- ASP.NET MVC
- C#
- SQL Server
- Entity Framework Core
- Repository Pattern
- ASP.NET Identity
- LINQ
- HTML5
- CSS3
- Bootstrap
- JavaScript
- jQuery
- Git & GitHub

---

## 📜 License

This project is created for educational and portfolio purposes.

---

## ⭐ Support

If you found this project helpful, please consider giving it a **Star ⭐** on GitHub.
