using Microsoft.EntityFrameworkCore;
using WebDelivOpAPI.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddDbContext<ApplicationDbContext>(
    options => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// Swagger
// Add endpoint API explorer service, which helps with discovering endpoints for documentation
builder.Services.AddEndpointsApiExplorer();
// Add Swagger generation service to the container, enabling Swagger/OpenAPI documentation
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Enables Swagger UI only in development(or always) and Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
