using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniPlantHub.Data;
using MiniPlantHub.Data.DTOs;
using MiniPlantHub.Data.Models;

namespace MiniPlantHub.Controllers;

[Route("api/[controller]")]
[ApiController]
public class UsersController : ControllerBase
{
    private readonly PlantDbContext _context;

    public UsersController(PlantDbContext context)
    {
        _context = context;
    }

    // POST: api/Users/register
    [HttpPost("register")]
    public async Task<IActionResult> RegisterUser([FromBody] CreateUserDto userDto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        try
        {
            // Kiểm tra username đã tồn tại
            if (await _context.Users.AnyAsync(u => u.Username == userDto.Username))
            {
                return Conflict("Username đã tồn tại");
            }

            // Kiểm tra email đã tồn tại  
            if (await _context.Users.AnyAsync(u => u.Email == userDto.Email))
            {
                return Conflict("Email đã tồn tại");
            }

            // ← QUAN TRỌNG: Tạo SessionId unique cho user mới
            var newSessionId = Guid.NewGuid().ToString();
            
            // ← QUAN TRỌNG: Hash password trước khi lưu
            var hashedPassword = BCrypt.Net.BCrypt.HashPassword(userDto.Password);

            var user = new User
            {
                Username = userDto.Username,
                Password = hashedPassword, // TODO: Hash password
                FullName = userDto.FullName,
                Email = userDto.Email,
                PhoneNumber = userDto.PhoneNumber,
                SessionId = newSessionId, // ← Gán SessionId
                CreatedDate = DateTime.UtcNow,
                IsActive = true
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            // Trả về user info kèm SessionId
            var result = new
            {
                user.Id,
                user.Username,
                user.FullName,
                user.Email,
                user.PhoneNumber,
                user.SessionId, // ← Trả về SessionId để client lưu lại
                user.CreatedDate,
                user.IsActive
            };

            return CreatedAtAction(nameof(GetUser), new { id = user.Id }, result);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Lỗi server: {ex.Message}");
        }
    }

    // GET: api/Users/{id}
    [HttpGet("{id}")]
    public async Task<IActionResult> GetUser(int id)
    {
        try
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null || !user.IsActive)
            {
                return NotFound($"User với ID {id} không tồn tại");
            }

            var result = new
            {
                user.Id,
                user.Username,
                user.FullName,
                user.Email,
                user.PhoneNumber,
                user.SessionId,
                user.CreatedDate,
                user.IsActive
            };

            return Ok(result);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Lỗi server: {ex.Message}");
        }
    }
}
