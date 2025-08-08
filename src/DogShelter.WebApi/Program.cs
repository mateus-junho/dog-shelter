
using DogShelter.Application.Interfaces;
using DogShelter.Application.Services;
using DogShelter.Data.Gateway.Gateways;
using DogShelter.Data.Repositories;
using DogShelter.Domain.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSingleton<IDogService, DogService>();
builder.Services.AddSingleton<IDogRepository, DogRepository>();
builder.Services.AddHttpClient<IDogInfoGateway, DogInfoGateway>(client =>
{
    client.BaseAddress = new Uri("https://api.thedogapi.com/v1/");
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
