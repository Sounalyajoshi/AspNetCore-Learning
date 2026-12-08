
using System.Linq;
    using System.Reflection.Metadata.Ecma335;

var builder = WebApplication.CreateBuilder(args);



builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();



var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.UseSwaggerUI(Options =>
    {
        Options.SwaggerEndpoint("/openapi/V1.json", "hi api");
    });
   
}

 // post method
app.MapPost("/EmployeeRecordes", (Employee employee) => {
    return $"employee name {employee.name} and  age is {employee.age}";
});

//put method

app.MapPut("/studentsrecords/{id}", (students student) =>
{
    return $" student records updated sucessefully";
});


app.MapPatch("/PartialEmployee/{id}/{name}/{email}", (int id, string name, string email) =>
{
    List<Employee> emp = new List<Employee>
 {
    new Employee { id = 1, name = "smith", email = "xyz@gmail.com" },

    new Employee { id = 2, name = "johb", email = "john@gmail.com" }
 };


    Employee firstEmployee = emp.First(X => X.id == id);

    firstEmployee.name = name;
    firstEmployee.email = email;
    return $"updated successfully{firstEmployee.name} and {firstEmployee.email}";
});

app.MapDelete("/students/{id}", (int id) =>
{
    List<student> students = new List<student>
    {
        new student{Id=1,Name="ravi"},
        new student{Id=2, Name="ramya"},
        new student{Id=3,Name="raki"}
    };

    var student = students.FirstOrDefault(s => s.Id == id);
    if (student == null)
    {
        return Results.NotFound("students not found");
    }
    students.Remove(student);
    return Results.Ok("students deleted successfully");
});

app.Run();


class Employee
{
    public int id { get; set; }
    public string name { get; set; }
    public string age { get; set; }

    public string salary { get; set; }

    public string email { get; set; }

}
class students
{
    public string name { get; set; }
    public string marks { get; set; }
    public string id { get; set; }

}
class student
{
    public int Id { get; set; }
    public string Name { get; set; }
}

