using Canteen_Order_Management_System.Models;

namespace Canteen_Order_Management_System.Repos.Interfaces
{
    public interface IStaff
    {
        List<Staff> GetStaffList();
        Staff GetStaffById(int id);
        void AddStaff(Staff staff);
        void UpdateStaff(Staff staff);
        void DeleteStaff(int id);
        Staff GetStaffById(int? staffId);
    }
}
