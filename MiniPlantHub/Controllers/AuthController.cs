using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniPlantHub.Data;
using MiniPlantHub.Data.DTOs;
using MiniPlantHub.Services.JWT;

namespace MiniPlantHub.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly PlantDbContext _context;
        private readonly IJwtService _jwtService;

        public AuthController(PlantDbContext context, IJwtService jwtService)
        {
            _context = context;
            _jwtService = jwtService;
        }

[HttpPost("login")]
public async Task<IActionResult> Login([FromBody] LoginUserDto loginDto)
{
    // Kiểm tra null và validation
    if (loginDto == null)
    {
        return BadRequest("Dữ liệu đăng nhập không được để trống");
    }

    if (string.IsNullOrWhiteSpace(loginDto.UsernameOrEmail))
    {
        return BadRequest("Username hoặc Email là bắt buộc");
    }

    if (string.IsNullOrWhiteSpace(loginDto.Password))
    {
        return BadRequest("Password là bắt buộc");
    }

    if (!ModelState.IsValid)
    {
        return BadRequest(ModelState);
    }

    try
    {
        // Tìm user với null check
        var user = await _context.Users
            .FirstOrDefaultAsync(u => (u.Username == loginDto.UsernameOrEmail || 
                                     u.Email == loginDto.UsernameOrEmail) && 
                                     u.IsActive == true);

        if (user == null)
        {
            return Unauthorized("Tên đăng nhập hoặc mật khẩu không đúng");
        }

        // Kiểm tra password hash không null
        if (string.IsNullOrEmpty(user.Password))
        {
            return Unauthorized("Tài khoản chưa được thiết lập mật khẩu");
        }

        // BCrypt verify với null check
        bool isValidPassword;
        try
        {
            isValidPassword = BCrypt.Net.BCrypt.Verify(loginDto.Password, user.Password);
        }
        catch (Exception ex)
        {
            // Log lỗi BCrypt
            return StatusCode(500, "Lỗi xác thực mật khẩu");
        }

        if (!isValidPassword)
        {
            return Unauthorized("Tên đăng nhập hoặc mật khẩu không đúng");
        }

        // Tạo JWT token với null check
        string token;
        try
        {
            token = _jwtService.GenerateToken(user);
            
            if (string.IsNullOrEmpty(token))
            {
                return StatusCode(500, "Lỗi tạo token xác thực");
            }
        }
        catch (Exception ex)
        {
            // Log lỗi JWT
            return StatusCode(500, "Lỗi tạo token xác thực");
        }

        var result = new
        {
            message = "Đăng nhập thành công",
            token = token,
            tokenType = "Bearer",
            expiresIn = 86400,
            user = new
            {
                user.Id,
                user.Username,
                user.FullName,
                user.Email,
                user.PhoneNumber,
                user.SessionId,
                user.CreatedDate,
                user.IsActive
            }
        };

        return Ok(result);
    }
    catch (Exception ex)
    {
        // Log chi tiết lỗi
        return StatusCode(500, $"Lỗi server: {ex.Message}");
    }
}

    

        // POST: api/Auth/check-username
        [HttpPost("check-username")]
        public async Task<IActionResult> CheckUsername([FromBody] CheckUsernameDto checkDto)
        {
            var exists = await _context.Users
                .AnyAsync(u => u.Username == checkDto.Username);

            return Ok(new { exists = exists });
        }
    }
}
