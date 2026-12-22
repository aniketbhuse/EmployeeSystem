using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EmployeeSystem.Models
{
    [Table("UserLogin")]
    public class UserLogin
    {
        [Key]
        public int UserId { get; set; }

        public int EmployeeId { get; set; }

        [Required]
        public string Email { get; set; }

        [Required]
        public string Password { get; set; }

        public DateTime CreatedDate { get; set; }

        public DateTime? UpdatedDate { get; set; }

        // Navigation Property
        [ForeignKey("EmployeeId")]
        public MasterEmployee MasterEmployee { get; set; }
    }
}
