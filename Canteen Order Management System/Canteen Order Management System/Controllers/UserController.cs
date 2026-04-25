using Canteen_Order_Management_System.Models;
using Canteen_Order_Management_System.Repos.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace Canteen_Order_Management_System.Controllers
{
    public class UserController : Controller
    {
        private readonly IUser _user;
        public UserController(IUser user)
        {
            _user = user;
        }

        // GET: UserController
        public IActionResult Index()
        {
            var user = _user.GetAllUseres();
            return View(user);
        }

        // GET: UserController/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: UserController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(User user)
        {
            _user.AddUser(user);
            return RedirectToAction(nameof(Index));
        }

        // GET: UserController/Edit/5
        public IActionResult Edit(int id)
        {
            var user = _user.GetUser(id);
            if (user == null)
            {
                return NotFound();
            }
            return View(user);
        }

        // POST: UserController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, User user)
        {
            var ex = _user.GetUser(id);
            if (ex == null)
            {
              return BadRequest();
            }
            ex.Name = user.Name;
            ex.Email = user.Email;
            ex.Password = user.Password;
            ex.Role = user.Role;
            ex.Phone = user.Phone;
            _user.UpdateUser(ex);
            return RedirectToAction(nameof(Index));
           
        }

        // POST: UserController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var user = _user.GetUser(id);
            if (user == null)
            {
                return BadRequest();
            }
            _user.DeleteUser(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
