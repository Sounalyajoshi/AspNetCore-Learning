var builder = WebApplication.CreateBuilder(args);
builder.Services.AddHttpClient();



builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();
app.MapControllers();


app.MapGet("/getUser", async (HttpClient client) =>
{
    var response = await client.GetAsync(
        "https://jsonplaceholder.typicode.com/users/1");

    var data = await response.Content.ReadAsStringAsync();

    return Results.Content(data, "application/json");
});
app.Run();
