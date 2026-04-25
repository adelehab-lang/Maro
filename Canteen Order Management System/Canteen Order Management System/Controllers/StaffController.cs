using Canteen_Order_Management_System.Models;
using Canteen_Order_Management_System.Repos.Interfaces;
using Canteen_Order_Management_System.View_Model;
using Microsoft.AspNetCore.Mvc;

namespace Canteen_Order_Management_System.Controllers
{
    public class StaffController : Controller
    {
        private readonly IStaff _staff;
        private readonly IUser _user;

        public StaffController(IStaff staff, IUser user)
        {
            _staff = staff;
            _user = user;
        }

        // GET: Staff
        public IActionResult Index()
        {
            var staff = _staff.GetStaffList().Where(o => o.User.Role == "Admin").ToList();
            return View(staff);
        }

        // GET: Create
        public IActionResult Create()
        {
            var vm = new StaffVM
            {
                users = _user.GetAllUseres()
            };
            return View(vm);
        }

        // POST: Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(StaffVM vm)
        {
            var staff = new Staff
            {
                Name = vm.Name,
                JobTitle = vm.JobTitle,
                Phone = vm.Phone,
                Status = vm.Status,
                UserId = vm.UserId // ✅ الصح بدل User object
            };

            _staff.AddStaff(staff);
            return RedirectToAction(nameof(Index));
        }

        // GET: Edit
        public IActionResult Edit(int id)
        {
            var s = _staff.GetStaffById(id);
            if (s == null) return NotFound();

            var vm = new StaffVM
            {
                Id = s.Id,
                Name = s.Name,
                JobTitle = s.JobTitle,
                Phone = s.Phone,
                Status = s.Status,
                UserId = s.UserId,
                users = _user.GetAllUseres()
            };

            return View(vm);
        }

        // POST: Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, StaffVM vm)
        {
            var ex = _staff.GetStaffById(id);
            if (ex == null) return NotFound();

            ex.Name = vm.Name;
            ex.JobTitle = vm.JobTitle;
            ex.Phone = vm.Phone;
            ex.Status = vm.Status;
            ex.UserId = vm.UserId; // ✅ مهم جدًا

            _staff.UpdateStaff(ex);
            return RedirectToAction(nameof(Index));
        }

        // POST: Delete
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var s = _staff.GetStaffById(id);
            if (s == null) return NotFound();

            _staff.DeleteStaff(id);
            return RedirectToAction(nameof(Index));
        }
    }
}