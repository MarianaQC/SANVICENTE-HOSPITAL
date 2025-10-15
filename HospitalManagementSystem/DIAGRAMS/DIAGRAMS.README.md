# README – UML Diagrams Explained
**San Vicente Hospital – Management System**
*Mariana Quintero Cardona – Clan Hopper – C#*

---

## Objective of this document
Explain **step by step** each element of the delivered diagrams (classes and use cases) ---

## 1. Class Diagram

![Class Diagram.drawio.png](Class%20Diagram.drawio.png)

### General Structure
- 4 main classes + 2 enumerations (AppointmentStatus, EmailStatus).
- UML Visibility:
  `-` private (key attributes), + public (business attributes/methods).
- **Data Types**: int, string, DateTime, enum.

### Relationships and Multiplicity (Arrows)

- | Patient → Appointment --> | 1 → 0..* | A patient **can have many appointments** (List<Appointment>)
- | Doctor → Appointment --> | 1 → 0..* | A doctor **can attend many appointments** |
- | Appointment → EmailLog --> | 1 → 0..1 | An appointment **can generate a single email log** (hidden from the user) |

---

## 2. Use-Case Diagram

![Use Case Diagram1.drawio.png](Use%20Case%20Diagram1.drawio.png)

### Actor
- **Receptionist (User)** → is the one who executes **the entire** program through the console.

### Use cases and their direct mapping to the menu

- Register Patient | 1 | RegisterNewPatient()
- List Patients | 2 | ListAllPatients()
- Register Doctor | 3 | RegisterNewDoctor()
- List Doctors | 4 | ListAllDoctors()
- Schedule Appointment | 5 | ScheduleNewAppointment()
- List Appointments by Patient | 6 | ListAppointmentsByPatient()
- List Appointments by Doctor | 7 | ListAppointmentsByDoctor()
- Cancel Appointment | 8 | CancelAppointment()
- Mark as Attended | 9 | MarkAppointmentAsAttended()
- Edit Patient	| 10 |	EditPatient()
- Edit Doctor	| 11 |	EditDoctor()
- include Send Confirmation Email| automatic | EmailService.SendEmail()

The **include** means that *“Schedule Appointment”* **always** executes *“Send Confirmation Email”* (via real Gmail).