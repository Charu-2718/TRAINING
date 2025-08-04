using System.ComponentModel.DataAnnotations;
namespace BusinessLayer.DTOs
{
    //a simple class used to carry
    //data between different parts of your program, especially between layers 


    //DTOs are used to send only the needed data between layers,
    //hide sensitive info,
    //keep your API stable even if your database changes,
    //and make data easier for the client to use.

    
    /// A DTO (Data Transfer Object) is a simple class used to carry data 
    /// between layers of an application — especially between the API and the client — 
    /// without exposing your internal domain models or database entities directly.
    
    public class CourseDto
    {
        public int Id { get; set; }

        [Required]
        public string CourseCode { get; set; }
        public string CourseName { get; set; }
        public int Credits { get; set; }
        public string? Department { get; set; }
        public string? Instructor { get; set; }
    }
}
