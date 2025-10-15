using System;
using System.Net;
using System.Net.Mail;
using HospitalManagementSystem.Models;
using HospitalManagementSystem.Data;

namespace HospitalManagementSystem.Services
{
    public class EmailService
    {
        private readonly AppDbContext _context;

        public EmailService(AppDbContext context)
        {
            _context = context;
        }

        // NUEVO MÉTODO: recibe objetos reales → correo siempre completo
        public void SendEmail(string toEmail, Patient patient, Doctor doctor, Appointment appointment)
        {
            try
            {
                // ===== CONFIGURACIÓN GMAIL =====
                string smtpServer = "smtp.gmail.com";
                int port = 587;
                string fromEmail = "hospital.sanvicente.fundacion1@gmail.com";
                string fromPassword = "ajgechggiqtxnfla"; // app password

                // ===== CREACIÓN DEL MENSAJE =====
                MailMessage mail = new MailMessage();
                mail.From = new MailAddress(fromEmail);
                mail.To.Add(toEmail);
                mail.Subject = "Appointment Confirmation";

                // ===== CUERPO PROFESIONAL (CON TODOS LOS DATOS) =====
                mail.Body =
$@"Dear {patient.Name},

Your medical appointment has been confirmed:

📅 Date: {appointment.DateTime:dddd, dd MMMM yyyy}  
🕐 Time: {appointment.DateTime:HH:mm}  
👩‍⚕️ Doctor: Dr. {doctor.Name}  
🔬 Specialty: {doctor.Specialty}

Please arrive 10 minutes early.  
If you need to cancel or reschedule, call us at +57 319 566 2666.

Best regards,  
San Vicente Hospital Foundation  
Your health, our commitment.";

                mail.IsBodyHtml = false;

                // ===== ENVÍO POR SMTP =====
                using (SmtpClient smtp = new SmtpClient(smtpServer, port))
                {
                    smtp.Credentials = new NetworkCredential(fromEmail, fromPassword);
                    smtp.EnableSsl = true;
                    smtp.Send(mail);
                }

                // ===== GUARDAR LOG EN BD =====
                _context.EmailLogs.Add(new EmailLog
                {
                    ToEmail = toEmail,
                    Subject = mail.Subject,
                    Body = mail.Body,
                    Status = EmailStatus.Sent,
                    SentDate = DateTime.Now
                });
                _context.SaveChanges();

                Console.WriteLine($"✅ Email sent successfully to {toEmail}");
            }
            catch (Exception ex)
            {
                _context.EmailLogs.Add(new EmailLog
                {
                    ToEmail = toEmail,
                    Subject = "Appointment Confirmation",
                    Body = $"Error: {ex.Message}",
                    Status = EmailStatus.NotSent,
                    SentDate = DateTime.Now
                });
                _context.SaveChanges();

                Console.WriteLine($"❌ Email could not be sent to {toEmail}: {ex.Message}");
            }
        }
    }
}


