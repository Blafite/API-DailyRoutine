using DailyRoutine.Application.Interfaces;
using DailyRoutine.Application.Services;
using DailyRoutine.Domain.Interfaces;
using DailyRoutine.Infrastructure.Data;
using DailyRoutine.Infrastructure.Repositories;
using DailyRoutine.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace DailyRoutine.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(
                configuration.GetConnectionString("DefaultConnection"),
                b => b.MigrationsAssembly(typeof(AppDbContext).Assembly.FullName)));

        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<ITaskRepository, TaskRepository>();
        services.AddScoped<IProjectRepository, ProjectRepository>();
        services.AddScoped<IGoalRepository, GoalRepository>();
        services.AddScoped<IFinanceRepository, FinanceRepository>();
        services.AddScoped<IHabitRepository, HabitRepository>();

        services.AddScoped<IJwtService, JwtService>();

        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<ITaskService, TaskService>();
        services.AddScoped<IProjectService, ProjectService>();
        services.AddScoped<IGoalService, GoalService>();
        services.AddScoped<IFinanceService, FinanceService>();
        services.AddScoped<IHabitService, HabitService>();

        return services;
    }
}
