using Microsoft.EntityFrameworkCore;
using DataAccessLayer.Models;

namespace DataAccessLayer
{
    public class AppDbContext : DbContext
    {
        //DbSet<Student> : A collection of all Student entities in the database.
        //This line of code is for  Entity Framework which
        //represents the Students table in the database
        public DbSet<Student> Students => Set<Student>();
        //Set<Student>() it calls EF Core’s built-in method which returns a collection of students

        //represents the Courses table in the database
        public DbSet<Course> Courses => Set<Course>();

        //the constructor for your AppDbContext
        //It takes DbContextOptions<AppDbContext> as a parameter.
        //This allows you to configure the context,
        //such as setting the database provider and connection string.
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        //DbContextOptions<AppDbContext> options is a container that holds settings EF Core needs
        //base(options) calls the constructor of the parent class




        //OnModelCreating is a method that allows you to configure the model
        //before it is used to create the database.
        //It is where you can define relationships, constraints, and seed data.
        //This is a method in your DbContext class 
        //that EF Core calls when it is building the internal model of your database schema.
        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //calls the base class’s implementation of OnModelCreating
            //It ensures you you don't miss any configurations
            //that the base class might have set up.
            base.OnModelCreating(modelBuilder);

            // Unique constraints
            modelBuilder.Entity<Student>()//It returns object for configuring details of the Student table.
                .HasIndex(s => s.Email)//It provides an index on the Email property of the Student.
                .IsUnique();//database will reject any attempt to insert two different Student records with the same Email

            modelBuilder.Entity<Course>()
                .HasIndex(c => c.CourseCode)
                .IsUnique();

            // Seed data for Students
            modelBuilder.Entity<Student>().HasData(
                new Student
                {
                    Id = 1,
                    FirstName = "Alice",
                    LastName = "Smith",
                    Email = "alice@example.com",
                    PhoneNumber = "123-456-7890",
                    Department = "Computer Science",
                    Year = 2,
                    GPA = 3.5,
                    EnrollmentDate = new DateTime(2023, 8, 15),
                    IsActive = true
                },
                new Student
                {
                    Id = 2,
                    FirstName = "Bob",
                    LastName = "Johnson",
                    Email = "bob@example.com",
                    PhoneNumber = "987-654-3210",
                    Department = "Mathematics",
                    Year = 3,
                    GPA = 2.8,
                    EnrollmentDate = new DateTime(2022, 9, 1),
                    IsActive = true
                }
            );

            // Seed data for Courses
            modelBuilder.Entity<Course>().HasData(
                new Course
                {
                    Id = 1,
                    CourseCode = "CS101",
                    CourseName = "Introduction to Programming",
                    Credits = 4,
                    Department = "Computer Science",
                    Instructor = "Dr. Alan Turing"
                },
                new Course
                {
                    Id = 2,
                    CourseCode = "MATH201",
                    CourseName = "Linear Algebra",
                    Credits = 3,
                    Department = "Mathematics",
                    Instructor = "Prof. Ada Lovelace"
                }
            );
        }

    }
}
