using System.ComponentModel.DataAnnotations;

namespace BusinessLayer.DTOs
{
    
    /// A DTO (Data Transfer Object) is a simple C# class 
    /// used to carry data between layers of an application  
    /// especially between the API and the client 
    /// without exposing your internal domain models or database entities directly.
   
    public class StudentDto
    {
        public int Id { get; set; }
        [Required, StringLength(50)]
        public string FirstName { get; set; }
        [Required, StringLength(50)]
        public string LastName { get; set; }
        [Required, EmailAddress]
        public string Email { get; set; }
        [Required, Phone]
        public string PhoneNumber { get; set; }
        [Required]
        public string Department { get; set; }
        [Range(1, 4)] // The value must be between min and max
        public int Year { get; set; }
        [Range(0.0, 4.0)] // The value must be between min and max
        public double GPA { get; set; }

        public DateTime EnrollmentDate { get; set; }
        public bool IsActive { get; set; }
    }
}
