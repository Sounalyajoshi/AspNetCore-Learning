using Singleton.Interfaces;
using Singleton.Services;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllers();

builder.Services.AddOpenApi();

builder.Services.AddSingleton<ITea,  TeaService>();

builder.Services.AddSingleton<IStudent, StudentService>();


var app = builder.Build();


app.MapControllers();



app.Run();
