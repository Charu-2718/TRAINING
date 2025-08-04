namespace BusinessLayer.DTOs
{
    
    /// A DTO (Data Transfer Object) is a simple C# class 
    /// used to carry data between layers of an application  
    /// especially between the API and the client 
    /// without exposing your internal domain models or database entities directly.
   
    public class StudentDto
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string Department { get; set; }
        public int Year { get; set; }
        public double GPA { get; set; }
        public DateTime EnrollmentDate { get; set; }
        public bool IsActive { get; set; }
    }
}
