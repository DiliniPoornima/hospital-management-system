# Hospital Management System

A Windows desktop application for managing doctors, patients, diagnoses, and medicines. It was built with C# Windows Forms and uses ADO.NET to connect to Microsoft SQL Server.

## Features

| Screen | What it does |
| --- | --- |
| Login | Lets users enter a username and password. |
| Doctors | Manages doctor records, including specialty and years of experience. |
| Patients | Manages patient details, including age, contact information, and blood group. |
| Diagnosis | Records patient symptoms, diagnoses, and medicines. |
| Medicine | Manages medicine names, types, and associated doctors. |

The record management screens support adding, updating, deleting, and searching records.

## Technologies Used

- C#
- Windows Forms
- Microsoft SQL Server
- ADO.NET
- Visual Studio

## How to Run

1. Clone or download this repository.
2. Open the `.sln` file in Visual Studio. Make sure the **.NET desktop development** workload is installed.
3. Set up the `HospitalDB` database in SQL Server. If `database/HospitalDB.sql` is included, use it to create the required database tables.
4. Update the connection strings in `app.config` and any connection strings in the form code to match your SQL Server instance. For a local `SQLEXPRESS` instance using Windows Authentication, use:

   ```text
   Data Source=.\SQLEXPRESS;Initial Catalog=HospitalDB;Integrated Security=True
   ```

5. Press **F5** to build and run the application.

Use fictional patient records when testing or demonstrating the project.

## Screenshots

### Login
![Login](screenshots/Login.png)

### Login Success
![LoginSuccess](screenshots/LoginSuccess.png)

### Doctors Screen
![DoctorsScreen](screenshots/Doctor.png)

### Patients Screen
![PatientsScreen](screenshots/patient.png)

### Diagnosis Screen
![DiagnosisScreen](screenshots/diagnosis.png)

### Medicine Screen
![MedicineScreen](screenshots/medicine.png)
