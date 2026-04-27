using System.ComponentModel.DataAnnotations;
using System.Xml;

namespace Cantiens.Models
{
    public class User
    {
        [Key]
        public int UserId { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        [Required]
        //[StringLength (11,MinimumLength =11)]
        [MinLength (11)]
        [MaxLength (11)]
        public string phone { get; set; }
        [Required]
        [MinLength(8,ErrorMessage ="must be 8 or more")]
    
        public string Password { get; set; }
       public string role { get ; set; }
        public List<Order>? orders { get; set; } 
            public List<FoodItem> ?foodItems { get; set; }
        public List<Staff>? staffs { get; set; }

            

    }
    // ● UserId: Unique identifier
    //●	Name: Required
    //●	Email: Required, must be valid
    //●	Password: Required, more than 8 characters
    //●	Phone: Required, 11 digits
    //●	Role: (Admin / Customer)

}
