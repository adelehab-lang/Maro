using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Canteen_Order_Management_System.Models
{
    public class Staff
    {
        [Key]
        public int Id { get; set; }
       [Required]
       public string Name { get; set; }
       [Required]
       public string JobTitle { get; set; }
        [Required]
        [Range(1, 11)]
        public string Phone { get; set; }
        public string Status { get; set; }
        [ForeignKey("User")]
        public int? UserId { get; set; }
        public User User { get; set; }
        public List<Order>? Orders { get; set; }
    }
}
