using VinhManageFiles.Domain.Enums;

namespace VinhManageFiles.Application.Common.Models.ChatDTOs;

public class CreateChatDto
{
    public string? Title { get; set; } = "New Chat";
    public required ChatType ChatType { get; set; }
    public List<string> UserNames { get; set; } = [];
}
