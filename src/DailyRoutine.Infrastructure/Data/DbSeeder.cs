using DailyRoutine.Domain.Entities;
using DailyRoutine.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace DailyRoutine.Infrastructure.Data;

public static class DbSeeder
{
    public static async System.Threading.Tasks.Task SeedAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        await context.Database.MigrateAsync();

        if (await context.Users.AnyAsync()) return;

        var user = new User
        {
            Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
            Name = "Demo User",
            Email = "demo@dailyroutine.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Demo@123")
        };

        var goal = new Goal
        {
            Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
            Title = "Launch Life OS MVP",
            Description = "Complete the Life OS system with all core modules working",
            TargetDate = DateTime.UtcNow.AddMonths(3),
            Status = GoalStatus.InProgress,
            UserId = user.Id
        };

        var project = new Project
        {
            Id = Guid.Parse("33333333-3333-3333-3333-333333333333"),
            Name = "Backend API Development",
            Description = "Build the .NET 8 Web API with Clean Architecture",
            Status = ProjectStatus.InProgress,
            StartDate = DateTime.UtcNow.AddDays(-7),
            EndDate = DateTime.UtcNow.AddMonths(1),
            GoalId = goal.Id,
            UserId = user.Id
        };

        var tasks = new List<TaskItem>
        {
            new()
            {
                Title = "Set up Clean Architecture structure",
                Description = "Create Domain, Application, Infrastructure, and API layers",
                Priority = TaskPriority.High,
                Impact = TaskImpact.High,
                Status = TaskItemStatus.Done,
                CompletedAt = DateTime.UtcNow.AddDays(-5),
                DueDate = DateTime.UtcNow.AddDays(-6),
                ProjectId = project.Id,
                GoalId = goal.Id,
                UserId = user.Id
            },
            new()
            {
                Title = "Implement JWT authentication",
                Description = "Add register and login endpoints with JWT token generation",
                Priority = TaskPriority.Critical,
                Impact = TaskImpact.High,
                Status = TaskItemStatus.Done,
                CompletedAt = DateTime.UtcNow.AddDays(-3),
                DueDate = DateTime.UtcNow.AddDays(-4),
                ProjectId = project.Id,
                GoalId = goal.Id,
                UserId = user.Id
            },
            new()
            {
                Title = "Add finance tracking module",
                Description = "CRUD for finance entries with monthly summary",
                Priority = TaskPriority.High,
                Impact = TaskImpact.Medium,
                Status = TaskItemStatus.InProgress,
                DueDate = DateTime.UtcNow.AddDays(3),
                ProjectId = project.Id,
                GoalId = goal.Id,
                UserId = user.Id
            },
            new()
            {
                Title = "Write API documentation",
                Description = "Document all endpoints with Swagger",
                Priority = TaskPriority.Medium,
                Impact = TaskImpact.Low,
                Status = TaskItemStatus.Todo,
                DueDate = DateTime.UtcNow.AddDays(14),
                ProjectId = project.Id,
                UserId = user.Id
            },
            new()
            {
                Title = "Buy groceries",
                Description = "Weekly grocery shopping",
                Priority = TaskPriority.Low,
                Impact = TaskImpact.Low,
                Status = TaskItemStatus.Todo,
                DueDate = DateTime.UtcNow.AddDays(1),
                UserId = user.Id
            }
        };

        var financeEntries = new List<FinanceEntry>
        {
            new()
            {
                Description = "Monthly Salary",
                Amount = 5000m,
                Type = FinanceType.Income,
                Category = "Salary",
                Date = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1, 0, 0, 0, DateTimeKind.Utc),
                UserId = user.Id
            },
            new()
            {
                Description = "Rent Payment",
                Amount = 1200m,
                Type = FinanceType.Expense,
                Category = "Housing",
                Date = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 5, 0, 0, 0, DateTimeKind.Utc),
                UserId = user.Id
            },
            new()
            {
                Description = "Cloud Hosting",
                Amount = 50m,
                Type = FinanceType.Expense,
                Category = "Technology",
                Date = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 10, 0, 0, 0, DateTimeKind.Utc),
                UserId = user.Id
            },
            new()
            {
                Description = "Freelance Project",
                Amount = 800m,
                Type = FinanceType.Income,
                Category = "Freelance",
                Date = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 15, 0, 0, 0, DateTimeKind.Utc),
                UserId = user.Id
            }
        };

        var habits = new List<Habit>
        {
            new()
            {
                Name = "Morning Exercise",
                Description = "30 minutes of workout",
                Frequency = HabitFrequency.Daily,
                IsActive = true,
                UserId = user.Id,
                Logs = new List<HabitLog>
                {
                    new() { CompletedAt = DateTime.UtcNow.AddDays(-2), Notes = "Ran 5km" },
                    new() { CompletedAt = DateTime.UtcNow.AddDays(-1), Notes = "Strength training" },
                    new() { CompletedAt = DateTime.UtcNow, Notes = "Yoga session" }
                }
            },
            new()
            {
                Name = "Read 30 minutes",
                Description = "Read technical or self-improvement books",
                Frequency = HabitFrequency.Daily,
                IsActive = true,
                UserId = user.Id,
                Logs = new List<HabitLog>
                {
                    new() { CompletedAt = DateTime.UtcNow.AddDays(-1), Notes = "Clean Architecture book" }
                }
            },
            new()
            {
                Name = "Weekly Review",
                Description = "Review goals and plan the next week",
                Frequency = HabitFrequency.Weekly,
                IsActive = true,
                UserId = user.Id
            }
        };

        context.Users.Add(user);
        context.Goals.Add(goal);
        context.Projects.Add(project);
        context.Tasks.AddRange(tasks);
        context.FinanceEntries.AddRange(financeEntries);
        context.Habits.AddRange(habits);

        await context.SaveChangesAsync();
    }
}
