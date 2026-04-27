using Cantiens.Models;
using System.ComponentModel.DataAnnotations;

namespace Cantiens.ViewModel
{
    public class StaffVM
    {
        public int StaffId { get; set; }
        public string StaffName { get; set; }
        public string JobTitle { get; set; }
        public string Phone { get; set; }
        public string Status { get; set; }
        public int UserId { get; set; }
        public User? user { get; set; }
public List<User>? users { get; set; }
    }
}
