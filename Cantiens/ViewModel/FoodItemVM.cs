using Cantiens.Models;
using System.ComponentModel.DataAnnotations;

namespace Cantiens.ViewModel
{
    public class FoodItemVM
    {
        public int FoodItemId { get; set; }
        public string name { get; set; }
        public int price { get; set; }
        public string category { get; set; }
        public int UserId { get; set; }
        public User? user { get; set; }
        public List<User> ?users { get; set; }
    }

}
