# Sales and Inventory Management System

## Description
Desktop Sales and Inventory Management System for managing inventory, invoices, stock movements, and financial operations.

## Architecture
- Presentation Layer
- Business Layer
- Data Access Layer
- Shared Layer (common DTOs and utilities)


## Technologies
- C#
- .NET Framework
- SQL Server
- ADO.NET
- WinForms

## Features
- Inventory management using product batches
- Manual active batch selection for each product
- Automatic quantity deduction from batches
- Purchase invoice management with automatic batch creation
- Purchase return invoice management 
- Sales invoice management
- Sales return invoice management
- Tracking return invoices and validating returned quantities
- Expense invoice management
- Invoice filtering with multiple search options
- Transactional consistency between invoices and batches
- Stock movement tracking with movement reasons and filtering support
- User authentication and permissions system
- Reports for total and sales cash flow with filtering support

## Deployment
1. Clone the repository
2. Execute the database scripts in SQL Server
3. Update the connection string
4. Run the application