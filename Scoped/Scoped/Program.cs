using Microsoft.AspNetCore.Http.HttpResults;
using Scoped.Interfaces;
using Scoped.Services;
using System.Reflection.Metadata.Ecma335;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllers();

builder.Services.AddOpenApi();
builder.Services.AddScoped<IShopping, ShoppingService>();

var app = builder.Build();

app.MapControllers();

app.MapGet("/shopping", (IShopping shopping1, IShopping shopping2) =>

{
   var results=new
    {
       item1= shopping1._Shopping,
        item2=shopping2._Shopping
    };
    return Results. Ok(results);

});

app.Run();
