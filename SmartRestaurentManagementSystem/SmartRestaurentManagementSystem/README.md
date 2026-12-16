🍽️ Smart Restaurant Management System (POS & ERP)

A full-stack, enterprise-grade Restaurant Management & POS Billing System built with ASP.NET Core MVC (.NET 10), PostgreSQL, Tabulator.js, ClosedXML, and QuestPDF. Designed with a modern Royal Blue-Purple enterprise UI, it streamlines restaurant operations from dining floor management to kitchen execution and executive sales analytics.

🚀 Key Features

• 📊 Executive Business Intelligence (BI) Dashboard:
	• Real-time KPI cards tracking Paid Revenue, Unpaid Bills, Total & Active Orders, Average Order Value, and Dine-in vs. Takeaway ratios.
	• Peak Sales Hours Analytics: Visual time-of-day revenue chart analyzing sales across Morning, Lunch, Evening, and Dinner shifts.
	• Top Selling Dishes: Automated ranking of best-selling menu items by quantity sold and revenue generated.
• 🛒 POS Order & Billing System:
	• Create multi-item dine-in or takeaway orders with customizable quantities and shift tracking.
	• Complete order lifecycle workflow (Pending → Cooking → Served → Paid) with automatic dining table occupancy synchronization.
• 👨‍🍳 Live Kitchen Display System (KDS):
	• Dedicated real-time kitchen queue displaying incoming orders for chefs with one-click status updates (Start Cooking / Mark Ready & Served).
• 🪑 Live Dining Floor & Table Management:
	• Visual table cards displaying seating capacity, dining zones, and real-time Available / Occupied status toggling.
• 🍔 Food Menu & Category Catalog:
	• Full CRUD management for food categories and signature dishes with interactive Tabulator data grids, live search, and availability toggles.
• 📄 Automated PDF & Excel Reporting:
	• QuestPDF: Generate and download formatted A5 customer tax invoices/receipts and A4 executive sales & branch reports.
	• ClosedXML: One-click export of restaurant sales and branch records into formatted .xlsx Excel spreadsheets.
• 🛡️ Multi-Branch & Role-Based Security (RBAC):
	• Powered by ASP.NET Core Identity supporting role-based access control (SuperAdmin, Admin, Manager, Cashier, Staff) across multiple restaurant branches.

🛠️ Technology Stack


Layer	Technologies
Backend Framework
	ASP.NET Core MVC (.NET 10), C#
Database & ORM
	PostgreSQL (Npgsql), Entity Framework Core (Code-First Migrations)
Authentication
	ASP.NET Core Identity (Custom ApplicationUser & ApplicationRole with int keys)
Frontend & UI
	Bootstrap 5, Custom Royal Blue-Purple Enterprise Theme, Tabulator.js
Reporting & Export
	QuestPDF (PDF Invoices & Reports), ClosedXML (Excel Export)


⚙️ Getting Started


Prerequisites

• .NET 10.0 SDK
• PostgreSQL (v15 or higher)
• Visual Studio 2022 / 2026

Installation & Setup

1. Clone the repository:bash
git clone https://github.com/your-username/SmartRestaurantManagementSystem.git
Use code with caution.
2. Configure Database Connection:
Update the DefaultConnection string in appsettings.json with your PostgreSQL credentials.
3. Apply Migrations:
Open Package Manager Console in Visual Studio and run:powershell
Update-Database
Use code with caution.
4. Run the Application:
Press F5 or click the https run button in Visual Studio.

🔑 Demo Admin Credentials

The system automatically seeds a default SuperAdmin account on first launch:
• Email: admin@restaurant.com
• Password: Admin@123