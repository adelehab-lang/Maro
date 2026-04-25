using Canteen_Order_Management_System.Models;
using Canteen_Order_Management_System.Repos.Interfaces;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace Canteen_Order_Management_System.Repos.Imlamention
{
    public class StaffRepo : IStaff
    {
        private readonly AppDbContextes _context;
        public StaffRepo (AppDbContextes context)
        {
            _context = context;
        }

        public List<Staff> GetStaffList() => _context.Staffs.Include(f => f.User).ToList();
        public Staff GetStaffById(int id) => _context.Staffs.Find(id);

        public void AddStaff(Staff staff)
        {
            _context.Staffs.Add(staff);
            _context.SaveChanges();
        }

        public void DeleteStaff(int id)
        {
            var Staf = _context.Staffs.Find(id);
            if (Staf != null)
            {
                _context.Staffs.Remove(Staf);
                _context.SaveChanges();
            }
        }
        public void UpdateStaff(Staff staff)
        {
            _context.Staffs.Update(staff);
            _context.SaveChanges();
        }

        public Staff GetStaffById(int? staffId)
        {
            throw new NotImplementedException();
        }
    }
}
