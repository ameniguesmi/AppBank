# AppBank (.NET Framework)

Simple banking management application developed in C# using .NET Framework and SQL Server.

## Project Structure
- `appbank.sln` → Visual Studio solution
- `appbank/` → Project folder
- `Database/dbbank.sql` → SQL script to create the database and tables

## Database Setup
1. Open SQL Server Management Studio (SSMS)
2. Execute `Database/dbbank.sql` to create the database (`dbbank`) and tables (`Customers`, `Accounts`, `Transactions`)
3. Update the connection string in `App.config` if necessary

# I used rowversion to ensure Multi-user operation but not very sure about it 

```xml
<connectionStrings>
  <add name="dbbankConnection"
       connectionString="Data Source=.;Initial Catalog=dbbank;Integrated Security=True" />
</connectionStrings>