using Canteen_Order_Management_System.Models;

namespace Canteen_Order_Management_System.Repos.Interfaces
{
    public interface IFoodItem
    {
        List<FoodItem> GetAllF();
        FoodItem GetById(int id);
        void AddFoodItem(FoodItem item);
        void UpdateFoodItem(FoodItem item);
        void DeleteFoodItem(int id);
    }
}
