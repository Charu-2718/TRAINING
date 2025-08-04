using Practice1.Services;


//Need a builder to register services and then build the pipeline
var builder = WebApplication.CreateBuilder(args);//Sets up the host 

// Registers controllers and
// services(model binding, validation, API conventions, etc.).
builder.Services.AddControllers();


// Registers an API endpoint metadata provider
// that discovers endpoints for Swagger generation 
//Required if you want to include swagger to your application
builder.Services.AddEndpointsApiExplorer();

//Registers BookService as the scoped( one instance per HTTP request)
//implementation of IBookService

//Needed if your controllers depend on IBookService
//Dependency injection

//Dependency Injection (DI) is a way to give a class the things
//it needs (its dependencies) from the outside instead of the class creating them itself.

// Register service classes so they can be injected where needed.
builder.Services.AddScoped<IBookService, BookService>();

//Registers the Swagger generator (Swashbuckle)
//to produce an OpenAPI document 
builder.Services.AddSwaggerGen();

//Creates the middleware pipeline host you’ll now configure and run.
var app = builder.Build();

// Configure the HTTP request pipeline.
//Checks the current environment 

if (app.Environment.IsDevelopment())//Enables Swagger only during development 
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

//Middleware that redirects HTTP requests to HTTPS 
app.UseHttpsRedirection();//Recommended for security

//Adds the Authorization middleware
//that enforces policies/roles and the [Authorize] attribute.
app.UseAuthorization();//can remove this line if not using auth

//Turns on controller routes
//so ASP.NET Core can match URLs to your [ApiController] actions.
app.MapControllers();//Without it, controllers won’t receive any requests.

//Starts the web app and begins
//listening for HTTP requests on the configured URLs 
app.Run();
