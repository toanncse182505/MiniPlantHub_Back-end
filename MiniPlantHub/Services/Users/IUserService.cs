using MiniPlantHub.Data.DTOs;
using MiniPlantHub.Data.DTOs.ResponseDtos.Users;

namespace MiniPlantHub.Services.Users;

public interface IUserService
{
    Task<UserResponseDto> RegisterAsync(CreateUserDto dto);
    Task<UserResponseDto> LoginAsync(LoginUserDto dto);
    Task<UserResponseDto> GetUserByIdAsync(int id);
    Task<UserResponseDto> GetUserBySessionIdAsync(string sessionId);
    Task<UserResponseDto> UpdateUserAsync(int id, UpdateUserDto dto);
    Task<bool> DeleteUserAsync(int id);
}