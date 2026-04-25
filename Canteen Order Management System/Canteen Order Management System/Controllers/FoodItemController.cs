using Canteen_Order_Management_System.Models;
using Canteen_Order_Management_System.Repos.Interfaces;
using Canteen_Order_Management_System.View_Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Canteen_Order_Management_System.Controllers
{
    public class FoodItemController : Controller
    {
        private readonly IFoodItem _foodItem;
        private readonly IUser _user;
        public FoodItemController(IFoodItem foodItem, IUser user)
        {
            _foodItem = foodItem;
            _user = user;
        }

        // GET: FoodItemController
        public IActionResult Index()
        {
            var FoodItem = _foodItem.GetAllF();
            return View(FoodItem);
        }

        // GET: FoodItemController/Create
        public IActionResult Create()
        {
            var F = new FoodItemVM
            {
                users = _user.GetAllUseres().Where(u => u.Role == "Admin").ToList()
            };
            return View(F);
        }

        // POST: FoodItemController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(FoodItemVM foodItemVM)
        {
            var Food = new FoodItem
            {
                Name = foodItemVM.Name,
                Category = foodItemVM.Category,
                Price = foodItemVM.Price,
                UserId = foodItemVM.UserId
            };
            _foodItem.AddFoodItem(Food);
            return RedirectToAction(nameof(Index));
        }

        // GET: FoodItemController/Edit/5
        public IActionResult Edit(int id)
        {
            var Fo = _foodItem.GetById(id);
            if (Fo == null) return NotFound();

            var FoodIt = new FoodItemVM
            {
                Name = Fo.Name,
                Category = Fo.Category,
                Price = Fo.Price,
                UserId = Fo.UserId,
                users = _user.GetAllUseres()
            };
            return View(FoodIt);
        }

        // POST: FoodItemController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, FoodItemVM foodItem)
        {
            var ex = _foodItem.GetById(id);
            if (ex == null) return NotFound();
            ex.Name = foodItem.Name;
            ex.Category = foodItem.Category;
            ex.Price = foodItem.Price;
            ex.UserId = foodItem.UserId;
            _foodItem.UpdateFoodItem(ex);
            return RedirectToAction(nameof(Index));

        }

        // POST: FoodItemController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var F = _foodItem.GetById(id);
            if(F == null) return NotFound();
            _foodItem.DeleteFoodItem(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
