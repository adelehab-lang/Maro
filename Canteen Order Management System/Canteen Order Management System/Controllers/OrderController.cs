using Canteen_Order_Management_System.Models;
using Canteen_Order_Management_System.Repos.Interfaces;
using Canteen_Order_Management_System.View_Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Canteen_Order_Management_System.Controllers
{
    public class OrderController : Controller
    {
        private readonly IOrder _order;
        private readonly IStaff _staff;
        private readonly IFoodItem _foodItem;
        private readonly IUser _user;
        public OrderController(IOrder order, IStaff staff, IFoodItem foodItem, IUser user)
        {
            _order = order;
            _staff = staff;
            _foodItem = foodItem;
            _user = user;
        }

        // GET: OrderController
        public IActionResult Index()
        {
            var OrderG = _order.GetAllOrders();
            return View(OrderG);
        }

        // GET: OrderController/Create
        public IActionResult Create()
        {
            var OR = new OrderVM
            {
                foodItems = _foodItem.GetAllF(),
                StaffItems = _staff.GetStaffList(),
                users = _user.GetAllUseres().Where(u => u.Role == "Customer").ToList()
            };
            return View(OR);
        }

        // POST: OrderController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(OrderVM orderVM)
        {
            var ex = new Order
            {
                OrderDateTime = orderVM.OrderDateTime,
                TotalPrice = orderVM.TotalPrice,
                UserId = orderVM.UserId,
                StaffId = orderVM.StaffId,
                FoodItemId = orderVM.FoodItemId,
                Status = orderVM.Status,
            };
            _order.AddOrder(ex);
            return RedirectToAction(nameof(Index));

        }

        // GET: OrderController/Edit/5
        public IActionResult Edit(int id)
        {
            var O = _order.GetOrderById(id);
            if (O == null) return NotFound();
            var ex = new OrderVM
            {
                TotalPrice = O.TotalPrice,
                OrderDateTime = O.OrderDateTime,
                UserId = O.UserId,
                FoodItemId = O.FoodItemId,
                StaffId = O.StaffId,
                users = _user.GetAllUseres(),
                StaffItems = _staff.GetStaffList(),
                foodItems = _foodItem.GetAllF()
            };
            return View(ex);
        }

        // POST: OrderController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, OrderVM orderVM)
        {
            var e = _order.GetOrderById(id);
            if (e == null) return NotFound();
            e.TotalPrice = orderVM.TotalPrice;
            e.OrderDateTime = orderVM.OrderDateTime;
            e.UserId = orderVM.UserId;
            e.FoodItemId = orderVM.FoodItemId;
            e.StaffId = orderVM.StaffId;
            e.Status = orderVM.Status;
            _order.UpdateOrder(e);
            return RedirectToAction(nameof(Index));
        }

        // POST: OrderController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var ed = _order.GetOrderById(id);
            if (ed == null) return NotFound();
            _order.DeleteOrder(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
