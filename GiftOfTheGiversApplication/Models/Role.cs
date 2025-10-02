using System.ComponentModel.DataAnnotations;

namespace GiftOfTheGiversApplication.Models
{
    public class Role
    {
        [Key]
        public int RoleId { get; set; }

        [Required, MaxLength(100)]
        public string Title { get; set; }

        public string Description { get; set; }

        public decimal GoalAmount { get; set; }
    }
}
