using System;
using System.Collections.Generic;
using System.Linq;
using HospitalManagementSystem.Data;
using HospitalManagementSystem.Models;

namespace HospitalManagementSystem.Services
{
    public class AppointmentService
    {
        private readonly AppDbContext _context;
        private readonly EmailService _emailService;

        public AppointmentService(AppDbContext context, EmailService emailService)
        {
            _context = context;
            _emailService = emailService;
        }

        public bool ScheduleAppointment(Appointment newAppointment)
        {
            try
            {
                bool doctorBusy = _context.Appointments
                    .Any(a => a.DoctorId == newAppointment.DoctorId &&
                              a.DateTime == newAppointment.DateTime &&
                              a.Status != AppointmentStatus.Cancelled);

                if (doctorBusy)
                {
                    Console.WriteLine("  ❌ Doctor already has an appointment at this time.");
                    return false;
                }

                bool patientBusy = _context.Appointments
                    .Any(a => a.PatientId == newAppointment.PatientId &&
                              a.DateTime == newAppointment.DateTime &&
                              a.Status != AppointmentStatus.Cancelled);

                if (patientBusy)
                {
                    Console.WriteLine("  ❌ Patient already has an appointment at this time.");
                    return false;
                }

                _context.Appointments.Add(newAppointment);
                _context.SaveChanges();
                
                // SEARCH FOR PATIENT AND DOCTOR
                Patient patient = _context.Patients.Find(newAppointment.PatientId);
                Doctor doctor   = _context.Doctors.Find(newAppointment.DoctorId);

                // WE DECLARE SUBJECT BEFORE USING IT 
                string subject = "Appointment Confirmation";

                // MAIL BODY
                string body =
                    $@"{patient.Name}

                    ¡Your medical appointment has been confirmed!

                    📅 Date: {newAppointment.DateTime:dddd, dd MMMM yyyy}  
                    🕐 Time: {newAppointment.DateTime:HH:mm}  
                    👩‍⚕️ Doctor: Dr. {doctor.Name}  
                    🔬 Specialty: {doctor.Specialty}

                    Please arrive 10 minutes early. 
                    If you need to cancel or reschedule, call us at +57 319 566 2666.

                    Best regards,  
                    San Vicente Hospital Foundation
                    Your health, our commitment.";

                    // SEND THE MAIL 
                _emailService.SendEmail(patient.Email, patient, doctor, newAppointment);

                return true;
                
            }
            catch (Exception ex)
            {
                Console.WriteLine($"  ❌ Error scheduling appointment: {ex.Message}");
                return false;
            }
        }

        public bool CancelAppointment(int appointmentId)
        {
            try
            {
                Appointment appointment = _context.Appointments.Find(appointmentId);
                if (appointment == null)
                {
                    Console.WriteLine("  ❌ Appointment not found.");
                    return false;
                }

                if (appointment.Status == AppointmentStatus.Cancelled)
                {
                    Console.WriteLine("  ❌ Appointment is already cancelled.");
                    return false;
                }

                appointment.Status = AppointmentStatus.Cancelled;
                _context.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"  ❌ Error cancelling appointment: {ex.Message}");
                return false;
            }
        }

        public bool MarkAsAttended(int appointmentId)
        {
            try
            {
                Appointment appointment = _context.Appointments.Find(appointmentId);
                if (appointment == null)
                {
                    Console.WriteLine("  ❌ Appointment not found.");
                    return false;
                }

                if (appointment.Status != AppointmentStatus.Scheduled)
                {
                    Console.WriteLine("  ❌ Only scheduled appointments can be marked as attended.");
                    return false;
                }

                appointment.Status = AppointmentStatus.Attended;
                _context.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"  ❌ Error updating appointment: {ex.Message}");
                return false;
            }
        }

        public List<Appointment> GetAppointmentsByPatient(int patientId)
        {
            return _context.Appointments
                .Where(a => a.PatientId == patientId)
                .OrderBy(a => a.DateTime)
                .ToList();
        }

        public List<Appointment> GetAppointmentsByDoctor(int doctorId)
        {
            return _context.Appointments
                .Where(a => a.DoctorId == doctorId)
                .OrderBy(a => a.DateTime)
                .ToList();
        }

        public Appointment GetAppointmentById(int id)
        {
            return _context.Appointments.Find(id);
        }
    }
}
