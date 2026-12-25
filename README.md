# NusaMart Back Office

A Windows Forms back-office desktop application for managing NusaMart products, goods receiving, and sales reports using C#, .NET 10, and SQL Server.

## Run

Open `NusaMartBackOfice.slnx` in Visual Studio and run the project, or run `dotnet run` from the project directory on Windows.

## Installation

1. Clone this repository:

   ```bash
   git clone https://github.com/mahendra-febrian/nusamart-back-office.git
   cd nusamart-back-office
   ```

2. Install the .NET 10 SDK (Windows) and SQL Server.
3. Ensure the `nusamart` database is available on your SQL Server instance, and update the connection string in `Configs/DatabaseConfig.cs` (used at runtime) and `App.config` if your server settings differ (See [NusaMart Database](https://github.com/mahendra-febrian/nusamart-database)).
4. Restore dependencies and build the project:

   ```bash
   dotnet restore
   dotnet build
   ```

## Usage

Launch the app and sign in using an active account from the `users` table (passwords are checked as SHA-256 hashes; 3 failed attempts trigger a 30-second lockout). Available menus depend on the user's role:

- **Admin**: Full access to **Master Product** (search, category filter, add, update, and soft delete with `NSM-XXXXX` SKU validation) and **Sales Report** (revenue summary, category and daily revenue charts, and top 10 products filtered by date range and branch).
- **Warehouse**: View-only access to **Master Product** and access to **Goods Receiving** (record supplier purchases, generate `PO-YYYYMMDD-XXXX` numbers, and increment product stock inside a SQL transaction).
- **Cashier**: Access is restricted; users are prompted to use the mobile application.

Note: **Master Member** currently only shows a placeholder dialog.
