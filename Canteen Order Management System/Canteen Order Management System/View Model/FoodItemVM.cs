using Canteen_Order_Management_System.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Canteen_Order_Management_System.View_Model
{
    public class FoodItemVM
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public decimal Price { get; set; }
        [Required]
        public string Category { get; set; }
        public int? UserId { get; set; }
        public User User { get; set; }
        public List<User> users { get; set; }
    }
}
