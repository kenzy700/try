using System.ComponentModel.DataAnnotations;

namespace Cantiens.Models
{
    public class Order
    {
        [Key]
        public int OrderId { get; set; }
        [Required]
        public DateTime orderdate { get; set; }
        [Range(1, 10000)]
        public int TotalPrice { get; set; }
        [Required]
        public string status { get; set; }
        public int StaffId { get; set; }
        public Staff? staff { get; set; }
        public int UserId {  get; set; }
        public User? user { get; set; }
        public int FoodItemId {  get; set; }
        public FoodItem? FoodItem { get; set; }


    }

}
