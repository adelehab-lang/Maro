using Canteen_Order_Management_System.Models;

namespace Canteen_Order_Management_System.Repos.Interfaces
{
    public interface IUser
    {
        List<User> GetAllUseres();
        User GetUser(int id);
        void AddUser(User user);
        void UpdateUser(User user);
        void DeleteUser(int id);
    }
}
