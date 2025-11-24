
# Vaccination Management System (Reconstructed)

This repository contains a reconstructed version of a **Vaccination Management System** based on the original Bachelor thesis project.

The application is a desktop system for managing citizens, vaccines, and vaccination records using **C# (Windows Forms)** with **SQL Server** as the database.

## Features

- Login form with role-based access (admin / operator) – using a `Users` table
- Citizen management (personal information, national ID, birth date)
- Vaccine management (name, company, expiry date)
- Vaccination record management (which citizen received which vaccine, which dose, and when)
- Simple reporting entry point (extendable)

## Technologies

- C#, .NET (Windows Forms)
- SQL Server
- ADO.NET (SqlConnection, SqlCommand, SqlDataAdapter)

## Project Structure

- `src/` – C# source files for the forms and main program  
- `database/create_tables.sql` – SQL script for database tables  
- `docs/` – place to store documentation (e.g., thesis PDF)

## How to Use

1. Create a database in SQL Server (for example: `VaccinationDB`).
2. Run the script in `database/create_tables.sql` to create the tables.
3. Create a new **Windows Forms App** project in Visual Studio.
4. Add the C# files from the `src/` folder to your project.
5. Update the `connectionString` in the forms to match your SQL Server instance.
6. Build and run the application.

> NOTE: This project is a reconstructed, clean version for demonstration and portfolio use. It is designed to reflect the structure and functionality of the original thesis project.
