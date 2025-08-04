using System.ComponentModel.DataAnnotations;

namespace CRUD.Models
{
    public class Student
    {
        [Key]
       
        [Display (Name = "Student Id")]
        public int  StudentsId{ get; set; }
        [Required]
        [Display(Name="Name ")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Email is required")]
        [RegularExpression(@"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.(com|in|net|org)$",
    ErrorMessage = "Enter a valid email address (e.g., abc@example.com)")]
        public string Email { get; set; }
        [Required]
        [Display(Name="Gender")]
        public string Gender { get; set; }
        [Required]
        [Display(Name = " Course  ")]
        public string  Course{ get; set; }
        [Required]
        [Display(Name = "EnrollmentDate ")]
        public DateTime EnrollmentDate { get; set; }
    }
}
