namespace VinhManageFiles.Application.Common.Models.UserDTOs;

public record GetUserDto
{
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public required string UserName { get; set; }
    public required string Email { get; set; }
    public string? Bio { get; set; }
    public bool? IsOnline { get; set; }
    public required DateTime AccountCreatedAt { get; init; }
}
