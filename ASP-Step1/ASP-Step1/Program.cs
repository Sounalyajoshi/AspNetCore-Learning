var builder = WebApplication.CreateBuilder(args);



builder.Services.AddOpenApi();

builder.Services.AddEndpointsApiExplorer();


var app = builder.Build();


if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/V1.json", "hellooooooo");
    });
}

app.MapGet("/", () => "hello world!");

app.MapGet("/firstApi", () => "minimal api  learning and practicing");

app.MapGet("/Greet", () => "hello right now i am learning ASPNETCORE concept");




app.MapGet("/add/{a:int}/{b:int}", (int a, int b) => a + b);

app.MapGet("/maltiplication/{x:int}/{y:int}", (int x, int y) =>
{
    return $"The multiplication of {x} and{y}  is = {x * y}";
});
app.MapGet("/personName/{name}", (string name) =>
{
    return $"person name is{name}";
});

app.MapGet("/employee/{salary}", (int salary) =>
{
    return $" employee getting salary is:{salary}";
});

app.MapGet("/student/{age}", (int ages) =>
{
    return ages;
});


app.Run();
