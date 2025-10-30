using MediatR;
using VinhManageFiles.Application.Common.Interfaces;
using VinhManageFiles.Domain.Entities;
using VinhManageFiles.Domain.Enums;
using VinhManageFiles.Domain.Interfaces;

namespace VinhManageFiles.Application.CQRS.Chats.Commands.CreateChat;

public class CreateChatCommandHandler(IUserRepository userRepository, IChatService chatService) : IRequestHandler<CreateChatCommand, VinhChat>
{
    private readonly IUserRepository _userRepository = userRepository;
    private readonly IChatService _chatService = chatService;

    public async Task<VinhChat> Handle(CreateChatCommand request, CancellationToken cancellationToken)
    {
        var userIds = new List<Guid>();
        foreach (var username in request.Usernames)
        {
            var user = await _userRepository.GetByUserNameAsync(username);
            if (user != null)
            {
                userIds.Add(user.Id);
            }
        }

        return request.Chat.ChatType switch
        {
            ChatType.Private => await _chatService.CreatePrivateChatAsync(request.CreatorId, userIds[0]),
            ChatType.Group => await _chatService.CreateGroupChatAsync(request.CreatorId, userIds),
            ChatType.Channel => await _chatService.CreateChannelChatAsync(request.CreatorId, userIds),
            _ => throw new ArgumentException("Unknown chat type")
        };
    }
}