using System.ComponentModel.DataAnnotations;

namespace VinhManageFiles.Application.Common.Models.UserDTOs;

public record SignInDto
{
    [Required]
    public required string Username { get; set; }

    [Required]
    [DataType(DataType.Password)]
    public required string Password { get; set; }
}
