using CriptoApiNet10.Aplication;
using CriptoApiNet10.Domain;
using CriptoApiNet10.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Domain e Infrastructure
builder.Services.AddSingleton<ICryptoRepository, InMemoryCriptoRepository>();

// Application
builder.Services.AddSingleton<ICryptoPriceService, CryptoPriceService>();

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
