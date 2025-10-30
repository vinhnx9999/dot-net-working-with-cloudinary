namespace VinhManageFiles.Application.Common.Models.ChatDTOs;

public record UpdateChatDto
{
    public Guid ChatId { get; set; }
    public required string Title { get; set; }
}