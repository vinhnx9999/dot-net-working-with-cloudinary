namespace VinhManageFiles.Application.Common.Models.MessageDTOs;

public record UpdateMessageDto
{
    public required Guid MessageId { get; set; }
    public required string Content { get; set; }
}