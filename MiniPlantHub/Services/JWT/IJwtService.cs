using MiniPlantHub.Data.Models;

namespace MiniPlantHub.Services.JWT;

public interface IJwtService
{
    string GenerateToken(User user);
}