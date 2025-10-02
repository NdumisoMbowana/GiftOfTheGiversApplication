using System.ComponentModel.DataAnnotations;

namespace GiftOfTheGiversApplication.Models
{
    public class Project
    {
        [Key]
        public int ProjectId { get; set; }

        [Required, MaxLength(200)]
        public string Name { get; set; }

        public string Description { get; set; }

        [MaxLength(200)]
        public string Location { get; set; }

        // Navigation properties
        public ICollection<VolunteerRegistration> VolunteerRegistrations { get; set; }
        public ICollection<Donation> Donations { get; set; }
    }
}
