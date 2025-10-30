namespace VinhManageFiles.Application.Common.Models.MessageDTOs;

public record CreateMessageDto
{
    public required Guid ChatId { get; set; }
    public required string Content { get; set; }
}
