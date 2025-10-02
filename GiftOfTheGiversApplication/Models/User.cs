using System.ComponentModel.DataAnnotations;

namespace GiftOfTheGiversApplication.Models
{
    public class User
    {
        [Key]
        public int UserId { get; set; }

        [Required, MaxLength(100)]
        public string FullName { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        [Phone]
        public string Phone { get; set; }

        // Navigation properties
        public ICollection<VolunteerRegistration> VolunteerRegistrations { get; set; }
        public ICollection<Donation> Donations { get; set; }
    }
}
