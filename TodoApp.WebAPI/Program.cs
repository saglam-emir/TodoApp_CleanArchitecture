using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.EntityFrameworkCore;
using System.Reflection;
using TodoApp.Application.Validations.Todo;
using TodoApp.Domain.Services;
using TodoApp.Infrastructure.Persistences.Context;
using TodoApp.WebAPI.Extensions;

var builder = WebApplication.CreateBuilder(args);

// Application ve Infrastructure servislerini ekleme
builder.Services.AddApplication();      // Extension method
builder.Services.AddInfrastructure(builder.Configuration);

// Connection string’i al
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

// DbContext’i ekle
builder.Services.AddDbContext<TodoAppDbContext>(options =>
    options.UseSqlServer(connectionString));

//  Controller desteði
builder.Services.AddControllers();

// ?? Controller desteði + FluentValidation
builder.Services.AddControllers()
    .AddFluentValidation(config =>
    {
        config.RegisterValidatorsFromAssembly(Assembly.GetExecutingAssembly());
        config.AutomaticValidationEnabled = true;
    });

// Tüm validator’larý bulunduðu assembly’den yükle
builder.Services.AddValidatorsFromAssemblyContaining<CreateTodoValidator>();

// Program.cs veya Infrastructure/Application extension method içinde
builder.Services.AddScoped<TodoManager>();



//  Swagger / OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ?? AutoMapper (Application assembly üzerinden mapping profilleri)
builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());

var app = builder.Build();

//  Development ortamýnda Swagger UI
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "TodoApp API v1");
        c.RoutePrefix = string.Empty; // swagger root URL’den açýlsýn
    });
}

app.UseHttpsRedirection();
app.UseAuthorization();

//  Controller route mapping
app.MapControllers();

app.Run();
