using VinhManageFiles.Application.Common.Models.MessageDTOs;
using VinhManageFiles.Application.Common.Models.UserChatDTOs;

namespace VinhManageFiles.Application.Common.Models.ChatDTOs;

public record GetChatDto
{
    public Guid Id { get; set; }
    public int ChatType { get; set; }
    public ICollection<GetUserChatDto>? UserChats { get; set; }
    public ICollection<GetMessageDto>? Messages { get; set; }
    public string Title { get; set; } = "New Chat";
}
