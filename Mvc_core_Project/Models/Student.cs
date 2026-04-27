using System.ComponentModel.DataAnnotations;
using System;
namespace Mvc_core_Project.Models
{
    public class Student
    {
        
        public int StudentId { get; set; }
        [Required(ErrorMessage = "Student Name")]
        public string? Name { get; set; }
        [Required(ErrorMessage = "Student Email")]
        public string? Email { get; set; }
        [Required(ErrorMessage = "Course Required")]
        public string? Course { get; set; }
        [Required(ErrorMessage = "Date is Required")]
        public DateTime? EnrollmentDate { get; set; }
    }
}
