using Canteen_Order_Management_System.Models;
using Canteen_Order_Management_System.Repos.Interfaces;

namespace Canteen_Order_Management_System.Repos.Imlamention
{
    public class UserRepo : IUser
    {
        private readonly AppDbContextes _context;
        public UserRepo(AppDbContextes context)
        {
            _context = context;
        }

        public List<User> GetAllUseres() => _context.Users.ToList();

        public User GetUser(int id) => _context.Users.Find(id);
        public void AddUser(User user)
        {
            _context.Users.Add(user);
            _context.SaveChanges();
        }

        public void UpdateUser(User user)
        {
           _context.Users.Update(user);
            _context.SaveChanges();
        }
        public void DeleteUser(int id)
        {
            var user = _context.Users.Find(id);
            if (user != null)
            {
                _context.Users.Remove(user);
                _context.SaveChanges();
            }
        }
    }
}
