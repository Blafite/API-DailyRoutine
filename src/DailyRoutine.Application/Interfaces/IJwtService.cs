using DailyRoutine.Domain.Entities;

namespace DailyRoutine.Application.Interfaces;

public interface IJwtService
{
    string GenerateToken(User user);
}
