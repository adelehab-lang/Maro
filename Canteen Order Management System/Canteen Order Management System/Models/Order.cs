using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Canteen_Order_Management_System.Models
{
    public class Order
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public DateTime OrderDateTime { get; set; }
        [Range(1, double.MaxValue)]
        public decimal TotalPrice { get; set; }
        public string Status { get; set; }
        [ForeignKey("Staff")]
        public int? StaffId { get; set; }
        public Staff Staff { get; set; }
        [ForeignKey("User")]
        public int? UserId { get; set; }
        public User User { get; set; }
        [ForeignKey("FoodItem")]
        public int? FoodItemId { get; set; }
        public FoodItem FoodItem { get; set; }
    }
}
