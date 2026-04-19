# Restaurant Management System 🍴

A comprehensive, full-stack Restaurant Management System built with **ASP.NET Core MVC 10**, **Entity Framework Core**, and **SQL Server**. This application provides a modern, responsive interface for managing restaurant operations including dining tables, reservations, orders, inventory, billing, and advanced reporting.

## 🚀 Features

*   **Role-Based Access Control (RBAC):** Secure login for `Admin`, `Waiter`, and `Cashier` roles.
*   **Table Management:** Interactive visual grid of tables. Track capacity, location (Indoor/Outdoor/Private), and real-time status (Available/Occupied/Reserved).
*   **Reservation System:** Book tables for customers with specific time slots, guest counts, and special notes. Auto-syncs table statuses.
*   **Inventory & Menu Management:** Track food items, categories, and prices. Automatic stock reduction on orders and low-stock alerts. Items are auto-disabled when out of stock.
*   **Order Processing (POS):** Create orders for dine-in (assigned to tables) or takeaway. Status workflow: Pending -> Preparing -> Served -> Completed.
*   **Billing & Receipts:** Process payments (Cash, Card, UPI) and generate printable, professional receipts with restaurant branding, tax placeholders, and cashier details.
*   **Customer Management:** Track customer records with duplicate validation for emails and phone numbers.
*   **Advanced Dashboard & Reports:** Real-time metrics, Chart.js 7-day sales trend, top-selling items ranking, waiter performance tracking, and payment method summaries.

## 🛠️ Technology Stack

*   **Backend:** C#, ASP.NET Core MVC 10
*   **Database & ORM:** SQL Server LocalDB, Entity Framework Core 10
*   **Authentication:** ASP.NET Core Identity
*   **Frontend:** HTML5, CSS3, Bootstrap 5, Chart.js (CDN), Bootstrap Icons
*   **Architecture:** MVC Pattern, Repository abstraction over EF Core

---

## 💻 Setup Instructions for a New PC

Follow these instructions to get the application up and running on a completely new environment.

### Prerequisites

1.  **Install .NET 10 SDK:** Download and install the latest .NET SDK from the [official Microsoft website](https://dotnet.microsoft.com/download).
2.  **Install SQL Server Express LocalDB:** If using Visual Studio, it is usually installed via the "Data storage and processing" workload. Alternatively, download SQL Server Express.
3.  **Install Git:** Make sure Git is installed on your system.

### Installation Steps

1.  **Clone the Repository:**
    Open your terminal/command prompt and run:
    ```bash
    git clone https://github.com/Sheshan-zero/Resutrant-Managment-System.git
    cd Resutrant-Managment-System
    ```

2.  **Restore NuGet Packages:**
    Run the following command to download all necessary dependencies:
    ```bash
    dotnet restore
    ```

3.  **Apply Database Migrations:**
    This app uses Entity Framework Core to build the database from code. Run the following command to create the database and apply the initial schema:
    ```bash
    dotnet ef database update
    ```
    *(Note: If `dotnet ef` command is not found, install the global tool by running: `dotnet tool install --global dotnet-ef`)*

4.  **Run the Application:**
    Start the server:
    ```bash
    dotnet run
    ```

5.  **Access the App:**
    Open your web browser and navigate to the URL provided in the terminal (usually `http://localhost:5000` or `https://localhost:5001`, or a specific port like `http://localhost:5062`).

### 🔑 Default Login Credentials

Upon the first run, the database is automatically seeded with sample data, including users, tables, menu items, and customers.

Use the following credentials to log in:

*   **Admin Access:**
    *   Email: `admin@rms.com`
    *   Password: `Admin@123`
*   **Waiter Access:**
    *   Email: `waiter@rms.com`
    *   Password: `Waiter@123`
*   **Cashier Access:**
    *   Email: `cashier@rms.com`
    *   Password: `Cashier@123`

---

## 📸 Screenshots

*(You can place screenshots of the dashboard, order screen, and reports here)*
