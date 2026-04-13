# ContactApp

An educational demonstration project built to explore and understand the fundamentals of N-Tier (3-Tier) architecture and database interactions using ADO.NET.

## Tech Stack

- **Language:** C#
- **Framework:** .NET Framework
- **UI:** Windows Forms (WinForms) & Console
- **Database:** Microsoft SQL Server
- **Data Access:** ADO.NET (`System.Data.SqlClient`)

## Project Structure

The project cleanly separates UI from internal business logic and data access using a formal 3-Tier architecture:
- `WinForm_PresentationLayer/` & `ConsoleApp_PresentationLayer/` - Contains the user interfaces that render data and receive inputs.
- `BusinessLayer/` - The intelligent middle-man containing the core mechanics, mapping tables to respective objects (`clsContact`, `clsCountry`), and handling business rules.
- `DataAccessLayer/` - Handles all interactions directly with the database, safely packaging variables and executing raw SQL queries securely.

## How It Works

ContactApp decouples the visual interface from underlying SQL operations:
1. As you interact with the primary UI dashboard (`frmMain` or `frmAddEditContact`), UI events simply pass input values to the Business Layer.
2. The Business Layer processes and delegates these requests using standard CRUD instructions against the Data Access Layer, which runs explicitly configured ADO.NET SQL operations.
3. Database results are efficiently passed back up to the frontend through standard `ref`/`out` parameters and bound `DataTable` outputs for the GUI.

## Important Notes

- **UI & Logic Connection:** The Presentation Layer never interacts directly with SQL Server. It relies strictly on instantiating and coordinating Business Layer objects, preserving a clean separation of concerns.
- **Stateful Save Logic:** Both adding and modifying database records are managed simultaneously utilizing an internal `enMode` enum. This allows a shared `.Save()` method to intelligently toggle between Insert and Update operations without front-end friction.
- **Alternative Console Runner:** The application ships with a CLI integration test suite, allowing you to invoke, test, and assert Business Layer CRUD capabilities systematically without having to launch the WinForms application.
