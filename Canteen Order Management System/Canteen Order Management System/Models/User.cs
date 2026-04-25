using System.ComponentModel.DataAnnotations;

namespace Canteen_Order_Management_System.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public string Email { get; set; }
        [Required]
        public string Password { get; set; }
        [Required]
        [Range(1, 11)]
        public string Phone { get; set; }
        public string Role { get; set; }
        public List<Staff>? Staffs { get; set; }
        public List<FoodItem>? FoodItems { get; set; }
        public List<Order>? Orders { get; set; }

    }
}
