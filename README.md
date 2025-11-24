# Vaccination Management System  
A Desktop Application for Managing Citizen Vaccination Records  
(Reconstructed from my Bachelor’s Thesis Project)

This repository contains a reconstructed and documented version of the **Vaccination Management System** I originally developed as part of my Bachelor's thesis in Computer Engineering.

The application is a Windows Forms–based desktop system designed to support small-scale vaccination centers in managing citizen data, vaccine details, and vaccination records in a structured and reliable way.  
The project has been rebuilt and cleaned for demonstration, portfolio, and academic purposes.

---

## 🎯 Project Objectives

The system was designed to:

- Provide a simple and reliable interface for operators and admins  
- Store and manage personal information of citizens  
- Track vaccines, their manufacturers, and expiration dates  
- Register vaccination records including dose number and date  
- Enable role-based access (Admin / Operator)  
- Maintain a structured SQL Server database backend  

---

## 🧩 System Features

### 🔐 **Login System**
- Username/password authentication  
- Role-based access control  
- Admin and Operator roles  

### 🧍‍♂️ **Citizen Management**
- Add, edit, delete citizen records  
- Store:
  - Full name  
  - National ID  
  - Birth date  

### 💉 **Vaccine Management**
- Add, update, delete vaccine entries  
- Track:
  - Vaccine name  
  - Manufacturer  
  - Expiration date  

### 🗂 **Vaccination Records**
- Register when a citizen receives a vaccine  
- Track:
  - Citizen ID  
  - Vaccine ID  
  - Dose number  
  - Date of vaccination  

### 📋 **Reporting Base**
- Simple entry point for generating reports  
- Ready for extension depending on deployment needs  

---

## 🛠 Technologies Used

- **C# (.NET) – Windows Forms**
- **SQL Server**  
- **ADO.NET (SqlConnection, SqlCommand, SqlDataAdapter)**  
- **Visual Studio**

This reflects a traditional, database-driven desktop application architecture appropriate for small health-service organizations.

---

## 📂 Project Structure

---

## 🗄 Database Schema

The system uses **four main tables**:

- `Users` – Authentication and role management  
- `PersonalInf` – Citizen registry  
- `Vaccine` – Vaccine details  
- `VacDone` – Vaccination records

The SQL file (`create_tables.sql`) includes:

- Table creation scripts  
- Foreign key relations  
- A sample default admin user  

---

## ▶️ How to Run the Project

1. Install **SQL Server** and create a new database (`VaccinationDB`).
2. Execute the SQL script found in `database/create_tables.sql`.
3. Open Visual Studio and create a new **Windows Forms App (.NET Framework)** project.
4. Copy all files from `src/` into your project.
5. Update the `connectionString` inside each form to match your SQL Server instance.
6. Build and run the application.
7. Log in using the default admin user:

---

## 📘 About This Project

Username : admin
Password : admin123

This system was originally developed as my **Bachelor’s thesis project in Computer Engineering**, focusing on designing a practical, database-backed management system with real-world usability.  

This reconstructed version represents a clean, documented, and ready-to-showcase implementation designed for portfolio use and graduate-level applications.

---

## 👤 Author

**Fatemeh Naghdi Khouzani**  
Bachelor of Computer Engineering  
Azad University of Isfahan  





