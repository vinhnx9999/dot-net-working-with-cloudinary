using MediatR;
using VinhManageFiles.Domain.Enums;
using VinhManageFiles.Domain.Interfaces;

namespace VinhManageFiles.Application.CQRS.Chats.Commands.UpdateChat;

public class UpdateChatCommandHandler(IChatRepository chatRepository) : IRequestHandler<UpdateChatCommand, bool>
{
    private readonly IChatRepository _chatRepository = chatRepository;

    public async Task<bool> Handle(UpdateChatCommand request, CancellationToken cancellationToken)
    {
        var chat = await _chatRepository.GetByIdAsync(request.UpdateChat.ChatId);

        if (chat == null)
        {
            return false;
        }

        var canUserChangeChat = chat.UserChats != null
                                     && chat.UserChats.Any(uc => uc.UserId == request.UserId
                                     && uc.Role is ChatRole.Admin or ChatRole.Owner);

        if (!canUserChangeChat)
        {
            return false;
        }

        try
        {
            chat.Title = request.UpdateChat.Title;

            await _chatRepository.UpdateAsync(chat);
            return true;
        }
        catch 
        {
        }

        return false;
    }
}