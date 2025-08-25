namespace MiniPlantHub.Data.DTOs.ResponseDtos.Users;

public class UserResponseDto
{
    public int Id { get; set; }
    public string Username { get; set; }
    public string FullName { get; set; }
    public string Email { get; set; }
    public string PhoneNumber { get; set; }
    public string SessionId { get; set; } // ← Quan trọng cho cart
    public DateTime CreatedDate { get; set; }
    public bool IsActive { get; set; }
}