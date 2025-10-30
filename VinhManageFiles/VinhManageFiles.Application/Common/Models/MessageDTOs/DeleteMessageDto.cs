namespace VinhManageFiles.Application.Common.Models.MessageDTOs;

public record DeleteMessageDto
{
    public required Guid SenderId { get; set; }
    public required Guid MessageId { get; set; }
}