# Car Service Center Management System

## Overview
A console-based Car Service Center Management System built using C# and SQL Server. The application helps manage customers, cars, maintenance records, services, invoices, and payments.

## Features
- **Customer Management:** Add and view customer information.
- **Car Management:** Add and view cars linked to customers.
- **Maintenance Records:** Create, view, and update maintenance records.
- **Maintenance Issues:** Add and view reported vehicle issues.
- **Services Management:** View available maintenance services.
- **Service Assignment:** Assign services and prices to maintenance records.
- **Invoice Management:** Generate invoices based on assigned services, including 14% tax.
- **Payment Management:** Record full or partial payments and track remaining balances.

## Technologies Used
- C#
- .NET 10
- SQL Server
- ADO.NET
- Microsoft.Data.SqlClient
- Visual Studio

## Database
The application uses a SQL Server database named `CarServiceCenterDB` with tables for customers, cars, maintenance records, services, invoices, and payments.

## How to Run
1. Clone or download this repository.
2. Open `CarServiceCenter.slnx` in Visual Studio.
3. Make sure SQL Server is installed and the database schema is set up.
4. Update the connection string in `Program.cs` to match your SQL Server instance.
5. Build and run the project.

## Project Type
Console Application
