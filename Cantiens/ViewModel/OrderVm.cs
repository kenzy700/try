using Cantiens.Models;
using System.ComponentModel.DataAnnotations;

namespace Cantiens.ViewModel
{
    public class OrderVm
    {
        public int OrderId { get; set; }
        public DateTime orderdate { get; set; }
        public int TotalPrice { get; set; }
        public string status { get; set; }
        public int StaffId { get; set; }
        public Staff? staff { get; set; }
        public int UserId { get; set; }
        public User? user { get; set; }
        public int FoodItemId { get; set; }
        public FoodItem? FoodItem { get; set; }
        public List<Staff>?staffs { get; set; }
        public List<FoodItem>? fooditems { get; set; }
        public List<User>? users { get; set; }
    }
}
