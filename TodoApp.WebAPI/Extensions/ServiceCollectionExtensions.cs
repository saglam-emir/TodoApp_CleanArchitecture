using Microsoft.EntityFrameworkCore;
using TodoApp.Application.Helpers;
using TodoApp.Application.Services.Implementations;
using TodoApp.Application.Services.Interfaces;
using TodoApp.Contracts.Interfaces;
using TodoApp.Infrastructure.Persistences.Context;
using TodoApp.Infrastructure.Persistences.Repositories;

namespace TodoApp.WebAPI.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<TodoAppDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

        // Repository registration
        services.AddScoped<ITodoRepository, TodoRepository>();
        services.AddScoped<IUserRepo, UserRepository>();

        return services;
    }

    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // Service registration
        services.AddScoped<ITodoService, TodoService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<ITokenService, JwtTokenService>();

        return services;
    }
}
