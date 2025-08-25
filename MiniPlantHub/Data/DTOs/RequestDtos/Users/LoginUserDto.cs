using System.ComponentModel.DataAnnotations;

namespace MiniPlantHub.Data.DTOs;
public class LoginUserDto
{
    [Required(ErrorMessage = "Username hoặc Email là bắt buộc")]
    public string UsernameOrEmail { get; set; }

    [Required(ErrorMessage = "Password là bắt buộc")]
    public string Password { get; set; }
}

