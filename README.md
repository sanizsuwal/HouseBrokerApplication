This project is a technical assessment developed using .NET 8.0. It utilizes an Entity Framework Core (EF Core) Code First approach
for database management.
Follow these steps to get the project running on your local machine:

1. Update Connection String
To ensure the application connects to your local database instance:

Open appsettings.json.

Locate the ConnectionStrings section.

Update the Server name to your local SQL Server instance (e.g., (localdb)\\mssqllocaldb or . ).
Since this project uses a Code First approach, the database schema must be created via migrations. 
Run the following command in your terminal/package manager console:
Add-Migration InitialCreate
Update-Database
