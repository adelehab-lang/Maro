using Canteen_Order_Management_System.Models;
using Canteen_Order_Management_System.Repos.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Canteen_Order_Management_System.Repos.Imlamention
{
    public class OrderRepo : IOrder
    {
        private readonly AppDbContextes _contextes;
        public OrderRepo (AppDbContextes contextes)
        {
            _contextes = contextes;
        }
        public void AddOrder(Order order)
        {
            _contextes.Add(order);
            _contextes.SaveChanges();
        }
        public void DeleteOrder(int id)
        {
            var order = _contextes.Orders.Find(id);
            if(order != null)
            {
                _contextes.Orders.Remove(order);
                _contextes.SaveChanges();
            }
        }
        public List<Order> GetAllOrders() => _contextes.Orders
            .Include(e=>e.User)
            .Include(a=> a.FoodItem)
            .Include(s => s.Staff).ToList();
        public Order GetOrderById(int id) => _contextes.Orders.Find(id);
        public void UpdateOrder(Order order)
        {
            _contextes.Orders.Update(order);
            _contextes.SaveChanges();
        }
    }
}
