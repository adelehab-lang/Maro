using Canteen_Order_Management_System.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Canteen_Order_Management_System.View_Model
{
    public class OrderVM
    {
        public int Id { get; set; }
        [Required]
        public DateTime OrderDateTime { get; set; }
        [Range(1, double.MaxValue)]
        public decimal TotalPrice { get; set; }
        public string Status { get; set; }
        public int? StaffId { get; set; }
        public Staff Staff { get; set; }
        public int? UserId { get; set; }
        public User User { get; set; }
        public int? FoodItemId { get; set; }
        public FoodItem FoodItem { get; set; }
        public List<User>? users { get; set; }
        public List<FoodItem>? foodItems { get; set; }
        public List<Staff>? StaffItems { get; set; }
    }
}
