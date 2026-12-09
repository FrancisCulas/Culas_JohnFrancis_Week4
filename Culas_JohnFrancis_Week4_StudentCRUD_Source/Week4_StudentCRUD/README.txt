ITELEC2 WEEK 4 - STUDENT CRUD APP

PROJECT
Week4_StudentCRUD - Windows Forms CRUD application using SQL Server LocalDB.

REQUIREMENTS
- Windows
- Visual Studio with .NET desktop development workload
- .NET 8 SDK / Windows Desktop Runtime (or update target framework to an installed supported Windows .NET version)
- SQL Server LocalDB
- Internet connection during first restore to download Microsoft.Data.SqlClient NuGet package

SETUP
1. Open SQL Server Management Studio or Visual Studio SQL Server Object Explorer.
2. Connect to (localdb)\MSSQLLocalDB.
3. Open and execute Data\Setup_Week4_Database.sql.
4. Open Week4_StudentCRUD.csproj in Visual Studio.
5. Allow NuGet restore to install Microsoft.Data.SqlClient.
6. Press F5 to run.
7. Test Add, Refresh/GetAll, Update, Delete and validation cases.

IMPORTANT
- The app uses a local test database named ITELEC2_Week4_Test.
- Only fictional/synthetic data should be used.
- The repository class is separate from the GUI event handlers.
- SQL parameters use explicit SqlDbType and sizes.
- Update/Delete use the selected StudentId as the WHERE key.
- Connection, command and adapter resources are disposed with using.
- The app catches SqlException and shows a friendly message without exposing details.

IF LOCALDB IS NOT INSTALLED
Use Visual Studio Installer to add the SQL Server Express LocalDB component or ask your instructor which approved database to use. Do not silently change the connection string without matching the database setup.
