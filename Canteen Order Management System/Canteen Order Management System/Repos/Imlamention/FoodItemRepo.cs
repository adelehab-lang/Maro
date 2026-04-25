using Canteen_Order_Management_System.Models;
using Canteen_Order_Management_System.Repos.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Canteen_Order_Management_System.Repos.Imlamention
{
    public class FoodItemRepo : IFoodItem
    {
        private readonly AppDbContextes _Context;
        public FoodItemRepo(AppDbContextes context)
        {
            _Context = context;
        }
        public  List<FoodItem> GetAllF() => _Context.FoodItems.Include(f => f.User)./*Include(f => f.Category).*/ToList();
       public FoodItem GetById(int id) => _Context.FoodItems.Find(id);
        public void AddFoodItem(FoodItem item)
        {
            _Context.FoodItems.Add(item);
            _Context.SaveChanges();
        }
        public void UpdateFoodItem(FoodItem item)
        {
            _Context.FoodItems.Update(item);
            _Context.SaveChanges();
        }
        public void DeleteFoodItem(int id)
        {
            var F = _Context.FoodItems.Find(id);
            if (F != null)
            {
                _Context.FoodItems.Remove(F);
                _Context.SaveChanges();
            }
        }
    }
}
