using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Reflection;
using System.Text;
using TodoApp.Application.Validations.Todo;
using TodoApp.Domain.Services;
using TodoApp.Infrastructure.Persistences.Context;
using TodoApp.Infrastructure.Settings;
using TodoApp.WebAPI.Extensions;

var builder = WebApplication.CreateBuilder(args);

// ==================================================
// Application & Infrastructure servisleri
// ==================================================
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

// ==================================================
// DbContext
// ==================================================
builder.Services.AddDbContext<TodoAppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// ==================================================
// JwtSettings -> IOptions pattern
// ==================================================
builder.Services.Configure<JwtSettings>(
    builder.Configuration.GetSection("Jwt")
);

// ==================================================
// Authentication & JWT
// ==================================================
var jwtSection = builder.Configuration.GetSection("Jwt").Get<JwtSettings>();

builder.Services
    .AddAuthentication("Bearer")
    .AddJwtBearer("Bearer", options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtSection.Issuer,
            ValidAudience = jwtSection.Audience,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtSection.Secret))
        };
    });

// ==================================================
// Controllers + FluentValidation
// ==================================================
builder.Services.AddControllers()
    .AddFluentValidation(config =>
    {
        config.RegisterValidatorsFromAssembly(Assembly.GetExecutingAssembly());
        config.AutomaticValidationEnabled = true;
    });

builder.Services.AddValidatorsFromAssemblyContaining<CreateTodoValidator>();

// ==================================================
// HttpContext Accessor & AutoMapper
// ==================================================
builder.Services.AddHttpContextAccessor();
builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());

// ==================================================
// Custom Services
// ==================================================
builder.Services.AddScoped<TodoManager>();
// örn: builder.Services.AddScoped<IUserService, UserService>();
// örn: builder.Services.AddScoped<IUserRepository, UserRepository>();

// ==================================================
// Swagger
// ==================================================
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// ==================================================
// Middleware pipeline
// ==================================================
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "TodoApp API v1");
        c.RoutePrefix = string.Empty;
    });
}

app.UseHttpsRedirection();

app.UseAuthentication();   // ?? JWT için gerekli
app.UseAuthorization();

app.MapControllers();

app.Run();
