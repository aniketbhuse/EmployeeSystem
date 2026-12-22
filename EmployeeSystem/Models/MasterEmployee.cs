using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EmployeeSystem.Models
{
    [Table("MasterEmployee")]
    public class MasterEmployee
    {
        [Key]
        public int EmployeeId { get; set; }

        [Required(ErrorMessage = "Employee code is required.")]
        [StringLength(20, ErrorMessage = "Employee code cannot exceed 20 characters.")]
        public string EmployeeCode { get; set; }

        [Required(ErrorMessage = "Full name is required.")]
        [StringLength(100, ErrorMessage = "Full name cannot exceed 100 characters.")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Name should contain only letters.")]
        public string FullName { get; set; }

        [Required(ErrorMessage = "Gender is required.")]
        public string Gender { get; set; }

        public DateOnly? DateOfBirth { get; set; }

        public string? BloodGroup { get; set; }

        public string? MaritalStatus { get; set; }

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Enter a valid email address.")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Mobile number is required.")]
        [RegularExpression(@"^[6-9]\d{9}$", ErrorMessage = "Enter a valid 10-digit Indian mobile number.")]
        public string MobileNumber { get; set; }

        public string? Address { get; set; }

        [Required(ErrorMessage = "Department is required.")]
        public string Department { get; set; }

        [Required(ErrorMessage = "Designation is required.")]
        public string Designation { get; set; }

        [Required(ErrorMessage = "Joining date is required.")]
        public DateOnly JoiningDate { get; set; }

        public string? EmploymentType { get; set; }

        public string? ReportingManager { get; set; }

        [Required(ErrorMessage = "Salary is required.")]
        [Range(1, 10000000, ErrorMessage = "Salary must be greater than 0.")]
        public decimal Salary { get; set; }

        [Required(ErrorMessage = "Employee status is required.")]
        public string EmployeeStatus { get; set; }

        public DateTime CreatedDate { get; set; }

        public DateTime? UpdatedDate { get; set; }

        public bool IsDeleted { get; set; }
       
    }
}
