using MediatR;
using VinhManageFiles.Domain.Entities;
using VinhManageFiles.Domain.Interfaces;

namespace VinhManageFiles.Application.CQRS.Chats.Queries.GetChatById;

public class GetChatByIdQueryHandler(IChatRepository chatRepository) : IRequestHandler<GetChatByIdQuery, VinhChat?>
{
    private readonly IChatRepository _chatRepository = chatRepository;

    public async Task<VinhChat?> Handle(GetChatByIdQuery request, CancellationToken cancellationToken)
    {
        var chat = await _chatRepository.GetByIdAsync(request.ChatId);

        if (chat == null)
        {
            return null;
        }

        var isUserInChat = chat.UserChats != null && chat.UserChats.Any(uc => uc.UserId == request.UserId);

        return isUserInChat ? chat : null;
    }
}