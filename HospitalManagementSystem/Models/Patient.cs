using System.ComponentModel.DataAnnotations;

namespace HospitalManagementSystem.Models
{
    public class Patient
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public string Document { get; set; } = string.Empty;

        [Required] public int Age { get; set; }

        [Required]
        public string Phone { get; set; }  = string.Empty;

        [Required]
        public string Email { get; set; }
    }
}