using System;
using System.Collections.Generic;
using HospitalManagementSystem.Data;
using HospitalManagementSystem.Models;
using HospitalManagementSystem.Services;
using HospitalManagementSystem.Utils;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagementSystem
{
    internal class Program
    {
        private static PatientService _patientService;
        private static DoctorService _doctorService;
        private static AppointmentService _appointmentService;
        private static EmailService _emailService;

        private static void Main(string[] args)
        {
            // MySQL Configuration
            string connectionString = "Server=localhost;Database=HospitalDB;User=root;Password=2739425;";
            var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
            optionsBuilder.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString));

            using var context = new AppDbContext(optionsBuilder.Options);
            context.Database.EnsureCreated(); // crea la BD y tablas si no existen

            // SERVICES
            _emailService = new EmailService(context);
            _patientService = new PatientService(context);
            _doctorService = new DoctorService(context);
            _appointmentService = new AppointmentService(context, _emailService);

            bool keepRunning = true;
            while (keepRunning)
            {
                ShowMainMenu();
                string option = Console.ReadLine().Trim();

                switch (option)
                {
                    case "1":
                        RegisterNewPatient();
                        break;
                    case "2":
                        ListAllPatients();
                        break;
                    case "3":
                        RegisterNewDoctor();
                        break;
                    case "4":
                        ListAllDoctors();
                        break;
                    case "5":
                        ScheduleNewAppointment();
                        break;
                    case "6":
                        ListAppointmentsByPatient();
                        break;
                    case "7":
                        ListAppointmentsByDoctor();
                        break;
                    case "8":
                        CancelAppointment();
                        break;
                    case "9":
                        MarkAppointmentAsAttended();
                        break;
                    case "10":
                        EditPatient();
                        break;
                    case "11":
                        EditDoctor();
                        break;
                    case "0":
                        keepRunning = false;
                        Console.WriteLine("  👋 Good-bye! Press any key to exit.");
                        Console.ReadKey();
                        break;
                    default:
                        Console.WriteLine("  ❌ Invalid option. Please try again.");
                        break;
                }

                Console.WriteLine("\n  Press any key to return to the main menu...");
                Console.ReadKey();
            }
        }

        private static void ShowMainMenu()
        {
            Console.Clear();
            Console.WriteLine("=== SAN VICENTE HOSPITAL 🏥🕊️ ===");
            Console.WriteLine("1.  Register New Patient");
            Console.WriteLine("2.  List All Patients");
            Console.WriteLine("3.  Register New Doctor");
            Console.WriteLine("4.  List All Doctors");
            Console.WriteLine("5.  Schedule New Appointment");
            Console.WriteLine("6.  List Appointments by Patient");
            Console.WriteLine("7.  List Appointments by Doctor");
            Console.WriteLine("8.  Cancel Appointment");
            Console.WriteLine("9.  Mark Appointment as Attended");
            Console.WriteLine("10. Edit Patient");
            Console.WriteLine("11. Edit Doctor");
            Console.WriteLine("0.  Exit");
            Console.Write("Select an option: ");
        }

        private static void RegisterNewPatient()
        {
            Console.Clear();
            Console.WriteLine("--- REGISTER NEW PATIENT ---");

            string name = InputValidator.ReadRequiredString("Enter full name: ");
            string document = InputValidator.ReadRequiredString("Enter document: ");
            int age = InputValidator.ReadRequiredInt("Enter age: ");
            string phone = InputValidator.ReadRequiredString("Enter phone: ");
            string email = InputValidator.ReadRequiredEmail("Enter email: ");

            var patient = new Patient
            {
                Name = name,
                Document = document,
                Age = age,
                Phone = phone,
                Email = email
            };

            bool ok = _patientService.AddPatient(patient);
            if (ok)
                Console.WriteLine("  ✅ Patient registered successfully.");
            else
                Console.WriteLine("  ❌ Could not register patient.");
        }

        private static void ListAllPatients()
        {
            Console.Clear();
            Console.WriteLine("--- LIST OF PATIENTS ---");

            List<Patient> list = _patientService.GetAllPatients();
            if (list.Count == 0)
            {
                Console.WriteLine("  No patients found.");
                return;
            }

            foreach (var p in list)
            {
                Console.WriteLine(
                    $"ID: {p.Id} | Name: {p.Name} | Document: {p.Document} | Age: {p.Age} | Phone: {p.Phone} | Email: {p.Email}");
            }
        }

        private static void RegisterNewDoctor()
        {
            Console.Clear();
            Console.WriteLine("--- REGISTER NEW DOCTOR ---");

            string name = InputValidator.ReadRequiredString("Enter full name: ");
            string document = InputValidator.ReadRequiredString("Enter document: ");
            string specialty = InputValidator.ReadRequiredString("Enter specialty: ");
            string phone = InputValidator.ReadRequiredString("Enter phone: ");
            string email = InputValidator.ReadRequiredEmail("Enter email: ");

            var doctor = new Doctor
            {
                Name = name,
                Document = document,
                Specialty = specialty,
                Phone = phone,
                Email = email
            };

            bool ok = _doctorService.AddDoctor(doctor);
            if (ok)
                Console.WriteLine("  ✅ Doctor registered successfully.");
            else
                Console.WriteLine("  ❌ Could not register doctor.");
        }

        private static void ListAllDoctors()
        {
            Console.Clear();
            Console.WriteLine("--- LIST OF DOCTORS ---");

            List<Doctor> list = _doctorService.GetAllDoctors();
            if (list.Count == 0)
            {
                Console.WriteLine("  No doctors found.");
                return;
            }

            foreach (var d in list)
            {
                Console.WriteLine(
                    $"ID: {d.Id} | Name: {d.Name} | Document: {d.Document} | Specialty: {d.Specialty} | Phone: {d.Phone} | Email: {d.Email}");
            }
        }

        private static void ScheduleNewAppointment()
        {
            Console.Clear();
            Console.WriteLine("--- SCHEDULE NEW APPOINTMENT ---");

            ListAllPatients();
            int patientId = InputValidator.ReadRequiredInt("Enter Patient ID: ");

            ListAllDoctors();
            int doctorId = InputValidator.ReadRequiredInt("Enter Doctor ID: ");

            DateTime dateTime = InputValidator.ReadRequiredDateTime("Enter appointment date and time");

            var appointment = new Appointment
            {
                PatientId = patientId,
                DoctorId = doctorId,
                DateTime = dateTime
            };

            bool ok = _appointmentService.ScheduleAppointment(appointment);
            if (ok)
                Console.WriteLine("  ✅ Appointment scheduled successfully.");
            else
                Console.WriteLine("  ❌ Could not schedule appointment.");
        }

        private static void ListAppointmentsByPatient()
        {
            Console.Clear();
            Console.WriteLine("--- APPOINTMENTS BY PATIENT ---");

            ListAllPatients();
            int patientId = InputValidator.ReadRequiredInt("Enter Patient ID: ");

            List<Appointment> apps = _appointmentService.GetAppointmentsByPatient(patientId);
            if (apps.Count == 0)
            {
                Console.WriteLine("  No appointments found for this patient.");
                return;
            }

            foreach (var a in apps)
            {
                Doctor d = _doctorService.GetDoctorById(a.DoctorId);
                Console.WriteLine(
                    $"ID: {a.Id} | Date: {a.DateTime:yyyy-MM-dd HH:mm} | Doctor: {d.Name} | Status: {a.Status}");
            }
        }

        private static void ListAppointmentsByDoctor()
        {
            Console.Clear();
            Console.WriteLine("--- APPOINTMENTS BY DOCTOR ---");

            ListAllDoctors();
            int doctorId = InputValidator.ReadRequiredInt("Enter Doctor ID: ");

            List<Appointment> apps = _appointmentService.GetAppointmentsByDoctor(doctorId);
            if (apps.Count == 0)
            {
                Console.WriteLine("  No appointments found for this doctor.");
                return;
            }

            foreach (var a in apps)
            {
                Patient p = _patientService.GetPatientById(a.PatientId);
                Console.WriteLine(
                    $"ID: {a.Id} | Date: {a.DateTime:yyyy-MM-dd HH:mm} | Patient: {p.Name} | Status: {a.Status}");
            }
        }

        private static void CancelAppointment()
        {
            Console.Clear();
            Console.WriteLine("--- CANCEL APPOINTMENT ---");

            int appointmentId = InputValidator.ReadRequiredInt("Enter Appointment ID: ");

            bool ok = _appointmentService.CancelAppointment(appointmentId);
            if (ok)
                Console.WriteLine("  ✅ Appointment cancelled successfully.");
            else
                Console.WriteLine("  ❌ Could not cancel appointment.");
        }

        private static void MarkAppointmentAsAttended()
        {
            Console.Clear();
            Console.WriteLine("--- MARK APPOINTMENT AS ATTENDED ---");

            int appointmentId = InputValidator.ReadRequiredInt("Enter Appointment ID: ");

            bool ok = _appointmentService.MarkAsAttended(appointmentId);
            if (ok)
                Console.WriteLine("  ✅ Appointment marked as attended.");
            else
                Console.WriteLine("  ❌ Could not update appointment.");
        }

        private static void EditPatient()
        {
            Console.Clear();
            Console.WriteLine("--- EDIT PATIENT ---");

            ListAllPatients();
            int patientId = InputValidator.ReadRequiredInt("Enter Patient ID to edit: ");

            Patient existing = _patientService.GetPatientById(patientId);
            if (existing == null)
            {
                Console.WriteLine("  ❌ Patient not found.");
                return;
            }

            Console.WriteLine($"Editing patient: {existing.Name} (Document: {existing.Document})");

            string newName = InputValidator.ReadRequiredString("Enter new full name: ");
            string newDocument = InputValidator.ReadRequiredString("Enter new document: ");
            int newAge = InputValidator.ReadRequiredInt("Enter new age: ");
            string newPhone = InputValidator.ReadRequiredString("Enter new phone: ");
            string newEmail = InputValidator.ReadRequiredEmail("Enter new email: ");

            var updatedPatient = new Patient
            {
                Id = patientId,
                Name = newName,
                Document = newDocument,
                Age = newAge,
                Phone = newPhone,
                Email = newEmail
            };

            bool ok = _patientService.UpdatePatient(updatedPatient);
            if (ok)
                Console.WriteLine("  ✅ Patient updated successfully.");
            else
                Console.WriteLine("  ❌ Could not update patient (document may be duplicated).");
        }
        

        private static void EditDoctor()
        {
            Console.Clear();
            Console.WriteLine("--- EDIT DOCTOR ---");

            ListAllDoctors();
            int doctorId = InputValidator.ReadRequiredInt("Enter Doctor ID to edit: ");

            Doctor existing = _doctorService.GetDoctorById(doctorId);
            if (existing == null)
            {
                Console.WriteLine("  ❌ Doctor not found.");
                return;
            }

            Console.WriteLine($"Editing doctor: {existing.Name} (Document: {existing.Document})");

            string newName = InputValidator.ReadRequiredString("Enter new full name: ");
            string newDocument = InputValidator.ReadRequiredString("Enter new document: ");
            string newSpecialty = InputValidator.ReadRequiredString("Enter new specialty: ");
            string newPhone = InputValidator.ReadRequiredString("Enter new phone: ");
            string newEmail = InputValidator.ReadRequiredEmail("Enter new email: ");

            var updatedDoctor = new Doctor
            {
                Id = doctorId,
                Name = newName,
                Document = newDocument,
                Specialty = newSpecialty,
                Phone = newPhone,
                Email = newEmail
            };

            bool ok = _doctorService.UpdateDoctor(updatedDoctor);
            if (ok)
                Console.WriteLine("  ✅ Doctor updated successfully.");
            else
                Console.WriteLine("  ❌ Could not update doctor (document may be duplicated).");
        }
    }
}