using BusinessLayer.DTOs;
using DataAccessLayer.Models;

namespace BusinessLayer.Interfaces
{
    //It defines a contract: what operations you can do with courses
    //without saying how they are done.
    public interface IStudentService
    {
        //task repesents an asynchronous operation
        //Task<T> is a placeholder for a future result of type T
        //IEnumerable<T> is a collection of items of type T
        //GetAllAsync is a method
        //that returns a task that will eventually yield a collection of Studentdto objects

        Task<IEnumerable<StudentDto>> GetAllAsync();
        Task<StudentDto?> GetByIdAsync(int id);
        Task<IEnumerable<StudentDto>> GetByDepartmentAsync(string department);
        Task<IEnumerable<StudentDto>> GetByYearAsync(int year);
        Task<string> GetGpaStatusAsync(int id);

        //create a new student
        //Input data for the new student. Dto

        Task<StudentDto> CreateAsync(StudentDto dto);
        Task<bool> UpdateAsync(int id, StudentDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
