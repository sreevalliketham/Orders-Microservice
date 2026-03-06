namespace BusinessAccessLayer.DTOs;

public record UserDTO(Guid UserID, string? Email, string? PersonName, string Gender);
