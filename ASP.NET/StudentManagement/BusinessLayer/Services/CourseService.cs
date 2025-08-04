using BusinessLayer.DTOs;
using BusinessLayer.Interfaces;
using DataAccessLayer;
using DataAccessLayer.Models;
using Microsoft.EntityFrameworkCore;

namespace BusinessLayer.Services
{
    //a concrete implementation of the ICourseService interface
    public class CourseService : ICourseService
    {
        //code inside the same class can see or use the field
        //The field can only be assigned a value once
        private readonly AppDbContext _db;//Prevents accidental reassignments later in methods.

        //the EF Core database context
        //It represents the connection to the database and gives access to table
        public CourseService(AppDbContext db)
        {
            _db = db;// is stored in the private field so all methods can use it.
        }

        public async Task<CourseDto> CreateAsync(CourseDto dto)
        {
            if (await _db.Courses.AnyAsync(c => c.CourseCode == dto.CourseCode))//checks for unique course code
                throw new ArgumentException("Course code already exists.");

            var course = new Course
            {
                CourseCode = dto.CourseCode,
                CourseName = dto.CourseName,
                Credits = dto.Credits,
                Department = dto.Department,
                Instructor = dto.Instructor
            };

            _db.Courses.Add(course);
            await _db.SaveChangesAsync();//actually writes it to the database.
            dto.Id = course.Id;// sets the Id property of the DTO to the newly created course's Id.
            return dto;//returns the newly created course info including its database Id
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var c = await _db.Courses.FindAsync(id);
            if (c == null) return false;
            _db.Courses.Remove(c);
            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<CourseDto>> GetAllAsync()
        {
            return await _db.Courses
                .Select(c => ToDto(c))//converts each database Course entity into a CourseDto
                                      //internal model model is not exposed directly
                .ToListAsync();// retrieves all courses from the database and converts them to DTOs
        }


        public async Task<CourseDto?> GetByIdAsync(int id)
        {
            
            var c = await _db.Courses.FindAsync(id);
            return c == null ? null : ToDto(c);
        }

        public async Task<IEnumerable<CourseDto>> GetByDepartmentAsync(string department)
        {
            return await _db.Courses
                .Where(c => c.Department  == department)
                .Select(c => ToDto(c))
                .ToListAsync();
        }

        public async Task<bool> UpdateAsync(int id, CourseDto dto)
        {
            var existing = await _db.Courses.FindAsync(id);
            if (existing == null) return false;

            if (existing.CourseCode != dto.CourseCode)
            {
                if (await _db.Courses.AnyAsync(c => c.CourseCode == dto.CourseCode && c.Id != id))
                    throw new ArgumentException("Course code already exists.");
            }

            existing.CourseCode = dto.CourseCode;
            existing.CourseName = dto.CourseName;
            existing.Credits = dto.Credits;
            existing.Department = dto.Department;
            existing.Instructor = dto.Instructor;

            await _db.SaveChangesAsync();
            return true;
        }

        //static because it doesn’t need any instance state
        //Converts a Course entity into a CourseDto
        private static CourseDto ToDto(Course c) => new()//helps to keep a consistent shape for the DTO
        {
            Id = c.Id,
            CourseCode = c.CourseCode,
            CourseName = c.CourseName,
            Credits = c.Credits,
            Department = c.Department,
            Instructor = c.Instructor
        };
    }
}
