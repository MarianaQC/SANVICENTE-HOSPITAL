using System;

namespace HospitalManagementSystem.Models
{
    public enum EmailStatus
    {
        Sent,
        NotSent

    }
    
    public class EmailLog
    {
        public int Id { get; set; }
        public string ToEmail { get; set; } = String.Empty;
        public string Subject { get; set; } = String.Empty;
        public string Body { get; set; } = String.Empty;
        public EmailStatus Status { get; set; }
        public DateTime SentDate { get; set; }
    }
}