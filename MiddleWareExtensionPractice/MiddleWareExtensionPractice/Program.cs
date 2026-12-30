using MiddleWareExtensionPractice.Middleware;

var builder = WebApplication.CreateBuilder(args);



builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

app.UseMiddleware<StudentMiddleware>();

app.MapGet("/student", () =>
{
    Console.WriteLine("student endpoint");
    return "student";
});

app.MapControllers();

app.Run();
