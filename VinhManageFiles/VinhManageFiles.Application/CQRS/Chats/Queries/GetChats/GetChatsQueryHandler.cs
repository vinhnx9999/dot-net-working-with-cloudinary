using MediatR;
using VinhManageFiles.Application.Common.Models.ChatDTOs;
using VinhManageFiles.Domain.Interfaces;

namespace VinhManageFiles.Application.CQRS.Chats.Queries.GetChats;

public class GetChatsQueryHandler(IChatRepository chatRepository) : 
    IRequestHandler<GetChatsQuery, IEnumerable<GetChatSidebarDto>>
{
    private readonly IChatRepository _chatRepository = chatRepository;

    public async Task<IEnumerable<GetChatSidebarDto>> Handle(GetChatsQuery request, CancellationToken cancellationToken)
    {
        var chats = await _chatRepository.GetAllByUserAsync(request.UserId);

        var chatsDto = new List<GetChatSidebarDto>();

        foreach (var chat in chats)
        {
            if (chat == null)
            {
                continue;
            }

            var lastMessage = chat.Messages?.MaxBy(m => m.SentAt);

            var lastMessageFrom = lastMessage?.Sender.Username ?? string.Empty;
            var lastMessageContent = lastMessage?.Content ?? "Start The Conversation";
            var lastMessageSentAt = lastMessage?.SentAt;

            var unreadMessagesCount = chat.Messages?
                .Count(m => m.IsRead == false && m.SenderId != request.UserId) ?? 0;

            var chatDto = new GetChatSidebarDto
            {
                ChatId = chat.Id,
                Title = chat.Title,
                LastMessageFrom = lastMessageFrom,
                LastMessageContent = lastMessageContent,
                LastMessageSentAt = lastMessageSentAt,
                UnreadMessagesCount = unreadMessagesCount
            };

            chatsDto.Add(chatDto);
        }

        return chatsDto;
    }
}