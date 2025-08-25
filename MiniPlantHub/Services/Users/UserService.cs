using MiniPlantHub.Data.DTOs;
using MiniPlantHub.Data.DTOs.ResponseDtos.Users;
using MiniPlantHub.Data.Models;
using MiniPlantHub.Repositories.Users;

namespace MiniPlantHub.Services.Users;

    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<UserResponseDto> RegisterAsync(CreateUserDto dto)
        {
            // Kiểm tra username đã tồn tại
            if (await _userRepository.ExistsByUsernameAsync(dto.Username))
            {
                throw new ArgumentException("Username đã tồn tại");
            }

            // Kiểm tra email đã tồn tại
            if (await _userRepository.ExistsByEmailAsync(dto.Email))
            {
                throw new ArgumentException("Email đã tồn tại");
            }

            // Tạo SessionId unique
            var sessionId = await _userRepository.GenerateUniqueSessionIdAsync();

            var user = new User
            {
                Username = dto.Username,
                Password = dto.Password, // TODO: Hash password
                FullName = dto.FullName,
                Email = dto.Email,
                PhoneNumber = dto.PhoneNumber,
                SessionId = sessionId, // ← Gán SessionId unique
                CreatedDate = DateTime.UtcNow,
                IsActive = true
            };

            var createdUser = await _userRepository.AddAsync(user);
            return MapToUserResponseDto(createdUser);
        }

        public async Task<UserResponseDto> LoginAsync(LoginUserDto dto)
        {
            var user = await _userRepository.GetByUsernameOrEmailAsync(dto.UsernameOrEmail);
            
            if (user == null || user.Password != dto.Password) // TODO: Compare hashed password
            {
                throw new ArgumentException("Username/Email hoặc Password không đúng");
            }

            return MapToUserResponseDto(user);
        }

        public async Task<UserResponseDto> GetUserByIdAsync(int id)
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null || !user.IsActive)
            {
                throw new KeyNotFoundException($"User với ID {id} không tồn tại");
            }

            return MapToUserResponseDto(user);
        }

        public async Task<UserResponseDto> GetUserBySessionIdAsync(string sessionId)
        {
            var user = await _userRepository.GetBySessionIdAsync(sessionId);
            if (user == null)
            {
                throw new KeyNotFoundException($"User với SessionId {sessionId} không tồn tại");
            }

            return MapToUserResponseDto(user);
        }

        public async Task<UserResponseDto> UpdateUserAsync(int id, UpdateUserDto dto)
        {
            var user = await _userRepository.GetByIdAsync(id);
            if (user == null || !user.IsActive)
            {
                throw new KeyNotFoundException($"User với ID {id} không tồn tại");
            }

            // Kiểm tra email unique (ngoại trừ user hiện tại)
            if (!string.IsNullOrEmpty(dto.Email) && dto.Email != user.Email)
            {
                if (await _userRepository.ExistsByEmailAsync(dto.Email))
                {
                    throw new ArgumentException("Email đã tồn tại");
                }
            }

            // Update fields
            if (!string.IsNullOrEmpty(dto.FullName))
                user.FullName = dto.FullName;
            
            if (!string.IsNullOrEmpty(dto.Email))
                user.Email = dto.Email;
            
            if (!string.IsNullOrEmpty(dto.PhoneNumber))
                user.PhoneNumber = dto.PhoneNumber;

            var updatedUser = await _userRepository.UpdateAsync(user);
            return MapToUserResponseDto(updatedUser);
        }

        public async Task<bool> DeleteUserAsync(int id)
        {
            return await _userRepository.DeleteAsync(id);
        }

        private UserResponseDto MapToUserResponseDto(User user)
        {
            return new UserResponseDto
            {
                Id = user.Id,
                Username = user.Username,
                FullName = user.FullName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                SessionId = user.SessionId, // ← Trả về SessionId
                CreatedDate = user.CreatedDate,
                IsActive = user.IsActive
            };
        }
    }