--- -

# San Vicente Hospital - Hospital Management System

-----

##   System overview 

- Simple **console application** built with **C# (.NET 8)** and **MySQL** (Pomelo.EntityFrameworkCore.MySql)
- That manages **patients, doctors and medical appointments** while avoiding double bookings and **sending real confirmation e-mails**.

---

## Author Information
- **Name**: Mariana Quintero Cardona
- **Clan**: Hopper - C#
- **Email**: quinteromc.098@gmail.com
- **Document**: 1020110313

---

## - - - - System overview - - - -
- Register, edit and list **patients** (unique document).
- Register, edit and list **doctors** (unique document + filter by specialty).
- **Schedule, cancel and mark appointments** as attended.
- **Prevents duplicate appointments** for the same doctor or patient at the same time.
- **Sends real e-mail confirmations** to any patient e-mail address using **hospital.sanvicente.fundacion1@gmail.com** via Gmail SMTP.
- Stores e-mail log with status **Sent / NotSent**.
- Uses **MySQL** as the main database (no SQLite).
- Built with **POO principles**, **LINQ**, **List<>**, **Dictionary** (EF Core tracking), **try-catch** error handling and **clear user messages**.

---

## Prerequisites
1. [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) installed.
2. **MySQL Server** (XAMPP, MySQL Workbench or standalone) running.

---

## Quick MySQL Setup
1. Start MySQL service.
2. Create database **once**:
   ```sql
   CREATE DATABASE HospitalDB;
   ```
3. **User / password**:
- ROOT LOCALHOST
  ALTER USER 'root'@'localhost' IDENTIFIED BY 'Init_abc123!';
- Password: **empty** → change in connection string if you set one.

---

## E-mail Setup (Real Mail Delivery)
- **Sender account**: `hospital.sanvicente.fundacion1@gmail.com`
- **SMTP**: Gmail (`smtp.gmail.com:587`)
- **Security**: TLS + App-Password (16 chars)
- **Receiver**: **any valid e-mail** the user types (no restrictions)

---

## How to Run (step-by-step)

1. **Clone / unzip** the project folder.
2. **Open a terminal** inside the project folder (where `.csproj` is located).
3. **Install MySQL package** (already referenced, but just in case):
   ```bash
   dotnet add package Pomelo.EntityFrameworkCore.MySql
   ```
4. **Build**:
   ```bash
   dotnet build
   ```
5. **Start MySQL** service.

6. **Run the app**:
   ```bash
   dotnet run
   ```
7. **Follow the on-screen menu** to manage patients, doctors and appointments.  
   When you schedule an appointment, the patient receives a **real confirmation e-mail**!

---

## Main Features
- | Feature 
- | Register / list Patients 
- | Register / list Doctors 
- | Schedule Appointment
- | Cancel Appointment 
- | Mark as Attended 
- | List by Patient / Doctor 
- | Edit Patient with unique document
  | Edit Doctor With unique document
- | **Real e-mail confirmation** 
- | **MySQL persistence** (Pomelo EF) 
- | **Unique document validation** 
- | **Clear error messages** 
- | **UML diagrams included** 

---

## Technologies Used
- **C# 12 / .NET 8**
- **Pomelo.EntityFrameworkCore.MySql** (MySQL driver)
- **LINQ**, **List<>**, **Dictionary** (EF Core change-tracking)
- **System.Net.Mail** (real SMTP Gmail)

---

## Sample Screenshots

# Register New Patient

![REGISTERPATIENT.png](SampleScreenshots/REGISTERPATIENT.png)

# List All Patients

![LISTPATIENTS.png](SampleScreenshots/LISTPATIENTS.png)

✅ Appointment scheduled successfully.


# Email sent successfully to Hospital.Sanvicente.Fundacion1@gmail.com

![Email.jpeg](SampleScreenshots/Email.jpeg)


## Usage Examples

1. **Register a patient**  
   Menu → 1 → enter name, document, age, phone, e-mail.

2. **Register a doctor**  
   Menu → 3 → enter name, document, specialty, phone, e-mail.

3. **Schedule an appointment**  
   Menu → 5 → pick patient ID, doctor ID, date & time.  
   If no conflict exists, the appointment is saved and a confirmation e-mail is “sent” (logged on screen).

4. **Cancel an appointment**  
   Menu → 8 → enter appointment ID.

5. **Mark as attended**  
   Menu → 9 → enter appointment ID.

---


# Usage Diagram


![Use Case Diagram1.drawio.png](DIAGRAMS/Use%20Case%20Diagram1.drawio.png)


Also you can see the usage diagram from this link:  [!https://imgur.com/q0V7IDB]
---

---

# Class Diagram

![Class Diagram.drawio.png](DIAGRAMS/Class%20Diagram.drawio.png)

##### Also You can see the class diagram from this link: [!https://imgur.com/a/1IIgxTb]
---

---

# If you want to know more information about the diagrams, go to the DIAGRAMS folder where you will find another Redmi with the explanation of each one!


---

cd /home/mary/Escritorio/PRUEBAFINAL/ConsoleApp1/HospitalManagementSystem
dotnet build
dotnet run