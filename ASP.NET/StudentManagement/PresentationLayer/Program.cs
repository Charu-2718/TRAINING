using BusinessLayer.Interfaces;
using BusinessLayer.Services;
using DataAccessLayer;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", builder =>
    {
        builder
            .AllowAnyOrigin()
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

// Add the database context so EF Core can talk to SQL Server.
// It gets the connection string named "DefaultConnection" from configuration.
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

//Dependency Injection (DI) is a way to give a class the things
//it needs (its dependencies) from the outside instead of the class creating them itself.

// Register service classes so they can be injected where needed.
// IStudentService will be fulfilled by StudentService, and ICourseService by CourseService.
builder.Services.AddScoped<IStudentService, StudentService>();
builder.Services.AddScoped<ICourseService, CourseService>();

// Add support for API controllers (the endpoints you write in Controller classes).
builder.Services.AddControllers();

// Enable OpenAPI/Swagger tools so you can see and test your API in the browser.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Make sure the database exists. This creates it if it doesn't.
// Using a scope because DbContext is a scoped service.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated(); // Simple way to apply schema for beginners 
}

// In development mode, enable the Swagger UI so you can explore the API.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowAll");


// Redirect HTTP requests to HTTPS.
app.UseHttpsRedirection();

// Authorization middleware - checks if user is allowed to access endpoints.
app.UseAuthorization();

// Wire up controller routes so HTTP requests reach your controller actions.
app.MapControllers();

// Start the application.
app.Run();
