using System.ComponentModel.DataAnnotations;

namespace Cantiens.Models
{
    public class Staff
    {
        [Key]
        public int StaffId { get; set; }
        [Required]
        public string StaffName { get; set; }
        [Required]
        public string JobTitle { get; set; }
        [Required]
        //[StringLength(11,MinimumLength =11)]
        [MinLength(11)]
        [MaxLength(11)]
        public string Phone { get; set; }
        [Required]
        public string Status { get; set; }
        public int UserId { get; set; }
        public User? user {  get; set; } 
        public List<Order>? orders {  get; set; }
    }
}
