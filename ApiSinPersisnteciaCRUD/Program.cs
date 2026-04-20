using ApiSinPersisnteciaCRUD.Interfaces;
using ApiSinPersisnteciaCRUD.Services;
using Scalar.AspNetCore;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

//Agregamos en el scope del propyecto por medio de la inyección de depedendcias las clases e interfaces
// que tienen los métodos CRUD para hacer las operaciones básicas desde el controlador
builder.Services.AddScoped<IEventService, EventService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
