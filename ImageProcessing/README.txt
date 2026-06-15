ImageProcessing Project

This project is a C# Windows Forms application for image processing and performance comparison.

Used technologies:
- C#
- Windows Forms
- Dapper
- Microsoft.Data.SqlClient
- SQL Server Express
- JetBrains dotTrace
- JetBrains dotMemory

Image processing operations:
1. Brightness transformation
2. Medium blend
3. Focus stacking with Laplace transformation

The application processes multiple small images sequentially and compares slow and optimized versions.

Slow versions use simple pixel-by-pixel operations such as GetPixel and SetPixel.

Optimized versions use LockBits and byte buffer processing to improve performance.

Measured information:
- Duration in milliseconds
- Allocated memory in MB
- Working set memory in MB
- Optimized / non-optimized operation type

Database:
The project uses SQL Server Express with Dapper.

Required NuGet packages:
- Dapper
- Microsoft.Data.SqlClient

Database setup:
1. Install SQL Server Express.
2. Open SQL Server Management Studio or Visual Studio SQL Server Object Explorer.
3. Run database_setup.sql.
4. Check the connection string in Data/DbConnectionFactory.cs.

Default connection string:
Server=.\SQLEXPRESS;Database=ImageProcessingDb;Trusted_Connection=True;TrustServerCertificate=True;Encrypt=False;

If SQL Server Express is not installed, image processing still works.
Only the "Save Results To DB" button will show a database connection warning.

How to run:
1. Start the application.
2. Select an input folder with .jpg, .jpeg, .png or .bmp images.
3. Select an output folder or let the application create one automatically.
4. Run slow and optimized operations.
5. Compare duration and memory results on the screen.
6. If SQL Server Express is configured, click "Save Results To DB" to save processing results.