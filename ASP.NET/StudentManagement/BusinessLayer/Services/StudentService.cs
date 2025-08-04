using BusinessLayer.DTOs;
using BusinessLayer.Interfaces;
using DataAccessLayer;
using DataAccessLayer.Models;
using Microsoft.EntityFrameworkCore;

namespace BusinessLayer.Services
{
    public class StudentService : IStudentService
    {
        private readonly AppDbContext _db;

        public StudentService(AppDbContext db)
        {
            _db = db;
        }

        public async Task<StudentDto> CreateAsync(StudentDto dto)
        {
            // duplicate email check
            if (await _db.Students.AnyAsync(s => s.Email == dto.Email))
                throw new ArgumentException("Email already exists.");

            var student = new Student
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email,
                PhoneNumber = dto.PhoneNumber,
                Department = dto.Department,
                Year = dto.Year,
                GPA = dto.GPA,
                EnrollmentDate = dto.EnrollmentDate,
                IsActive = dto.IsActive
            };

            _db.Students.Add(student);
            await _db.SaveChangesAsync();

            dto.Id = student.Id;
            return dto;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var s = await _db.Students.FindAsync(id);
            if (s == null) return false;
            _db.Students.Remove(s);
            await _db.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<StudentDto>> GetAllAsync()
        {
            return await _db.Students
                .Select(s => ToDto(s))
                .ToListAsync();
        }

        public async Task<StudentDto?> GetByIdAsync(int id)
        {
            var s = await _db.Students.FindAsync(id);
            return s == null ? null : ToDto(s);
        }

        public async Task<IEnumerable<StudentDto>> GetByDepartmentAsync(string department)
        {
            return await _db.Students
                .Where(s => s.Department == department)
                .Select(s => ToDto(s))
                .ToListAsync();
        }

        public async Task<IEnumerable<StudentDto>> GetByYearAsync(int year)
        {
            return await _db.Students
                .Where(s => s.Year == year)
                .Select(s => ToDto(s))
                .ToListAsync();
        }

        public async Task<string> GetGpaStatusAsync(int id)
        {
            var s = await _db.Students.FindAsync(id);
            if (s == null) throw new KeyNotFoundException("Student not found.");
            return s.GPA > 2.0 ? "Pass" : "Fail";
        }

        public async Task<bool> UpdateAsync(int id, StudentDto dto)
        {
            var existing = await _db.Students.FindAsync(id);
            if (existing == null) return false;

            if (existing.Email != dto.Email)
            {
                if (await _db.Students.AnyAsync(s => s.Email == dto.Email && s.Id != id))
                    throw new ArgumentException("Email already exists.");
            }

            existing.FirstName = dto.FirstName;
            existing.LastName = dto.LastName;
            existing.Email = dto.Email;
            existing.PhoneNumber = dto.PhoneNumber;
            existing.Department = dto.Department;
            existing.Year = dto.Year;
            existing.GPA = dto.GPA;
            existing.EnrollmentDate = dto.EnrollmentDate;
            existing.IsActive = dto.IsActive;

            await _db.SaveChangesAsync();
            return true;
        }

        private static StudentDto ToDto(Student s) => new()
        {
            Id = s.Id,
            FirstName = s.FirstName,
            LastName = s.LastName,
            Email = s.Email,
            PhoneNumber = s.PhoneNumber,
            Department = s.Department,
            Year = s.Year,
            GPA = s.GPA,
            EnrollmentDate = s.EnrollmentDate,
            IsActive = s.IsActive
        };

    }
}
