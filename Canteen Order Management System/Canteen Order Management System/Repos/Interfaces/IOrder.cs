using Canteen_Order_Management_System.Models;

namespace Canteen_Order_Management_System.Repos.Interfaces
{
    public interface IOrder
    {
        List<Order> GetAllOrders();
        Order GetOrderById(int id);
        void AddOrder(Order order);
        void UpdateOrder(Order order);
        void DeleteOrder(int id);
    }
}