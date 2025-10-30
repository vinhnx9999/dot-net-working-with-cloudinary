namespace VinhManageFiles.Application.Common.Models.UserDTOs;

public record UpdateUserDto
{
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? Email { get; set; }
    public string Bio { get; set; } = string.Empty;
}