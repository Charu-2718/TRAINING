using BusinessLayer.DTOs;

namespace BusinessLayer.Interfaces
{
    //It defines a contract: what operations you can do with courses
    //without saying how they are done.
    public interface ICourseService
    {
        //task repesents an asynchronous operation
        //Task<T> is a placeholder for a future result of type T
        //IEnumerable<T> is a collection of items of type T
        //GetAllAsync is a method
        //that returns a task that will eventually yield a collection of CourseDto objects
        Task<IEnumerable<CourseDto>> GetAllAsync();
        Task<CourseDto?> GetByIdAsync(int id);
        Task<IEnumerable<CourseDto>> GetByDepartmentAsync(string department);
        Task<CourseDto> CreateAsync(CourseDto dto);//The method can return either a valid CourseDto or null.

        //Returning null No course exist with that ID.”
        Task<bool> UpdateAsync(int id, CourseDto dto);
        Task<bool> DeleteAsync(int id);// delete a course by its ID
                               // true or false whether it worked
    }
}
