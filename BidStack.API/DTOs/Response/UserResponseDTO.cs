namespace BidStack.API.DTOs.Response;

public class UserResponseDTO
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Fullname { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Phonenumber { get; set; } = string.Empty; 
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

