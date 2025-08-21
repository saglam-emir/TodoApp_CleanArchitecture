using FluentValidation;
using Microsoft.EntityFrameworkCore;
using TodoApp.Application.Mappings;
using TodoApp.Application.Services.Implementations;
using TodoApp.Application.Services.Interfaces;
using TodoApp.Application.Validations.Todo;
using TodoApp.Contracts.Interfaces;
using TodoApp.Infrastructure.Persistences.Context;
using TodoApp.Infrastructure.Persistences.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();

// Connection string’i al
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

// DbContext’i ekle
builder.Services.AddDbContext<TodoAppDbContext>(options =>
    options.UseSqlServer(connectionString));

// AutoMapper
builder.Services.AddAutoMapper(typeof(MappingProfile).Assembly);

// FluentValidation
builder.Services.AddValidatorsFromAssemblyContaining<CreateTodoValidator>();

// Repository & Service
builder.Services.AddScoped<ITodoRepository, TodoRepository>();
builder.Services.AddScoped<ITodoService, TodoService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

app.Run();
