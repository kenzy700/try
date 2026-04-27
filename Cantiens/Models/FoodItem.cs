using System.ComponentModel.DataAnnotations;

namespace Cantiens.Models
{
    public class FoodItem
    {
        [Key]
        public int FoodItemId { get; set; }
        [Required]
        public string name {  get; set; }
        [Range(0,100000)]
        public int price { get; set; }
        [Required]
        public string category {  get; set; }
        public int UserId { get; set; }
        public User user {  get; set; }
        public List<Order>? orders { get; set; } 
    }
}
