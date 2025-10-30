using VinhManageFiles.Application.Common.Interfaces;
using VinhManageFiles.Domain.Entities;
using VinhManageFiles.Domain.Enums;
using VinhManageFiles.Domain.Interfaces;
namespace VinhManageFiles.Application.Services;

public class ChatService(IChatRepository chatRepository, IUserRepository userRepository) : IChatService
{
    private readonly IChatRepository _chatRepository = chatRepository;
    private readonly IUserRepository _userRepository = userRepository;

    public async Task<VinhChat> CreatePrivateChatAsync(Guid firstUserId, Guid secondUserId)
    {
        var chat = new VinhChat
        {
            Id = Guid.NewGuid(),
            ChatType = ChatType.Private,
            Title = "Private Chat"
        };

        var fistUserChat = new UserChat
        {
            UserId = firstUserId,
            ChatId = chat.Id,
            Role = ChatRole.Owner,
            JoinedAt = DateTime.UtcNow,
            User = (await _userRepository.GetByIdAsync(firstUserId))!,
            Chat = chat

        };

        var secondUserChat = new UserChat
        {
            UserId = secondUserId,
            ChatId = chat.Id,
            Role = ChatRole.Owner,
            JoinedAt = DateTime.UtcNow,
            User = (await _userRepository.GetByIdAsync(secondUserId))!,
            Chat = chat
        };

        chat.UserChats?.Add(fistUserChat);
        chat.UserChats?.Add(secondUserChat);

        await _chatRepository.AddAsync(chat);

        return chat;
    }

    public async Task<VinhChat> CreateGroupChatAsync(Guid creatorId, List<Guid> memberUserIds)
    {
        var chat = new VinhChat
        {
            Id = Guid.NewGuid(),
            ChatType = ChatType.Group,
            Title = "Group Chat"
        };

        var creator = await _userRepository.GetByIdAsync(creatorId);

        var ownerUserChat = new UserChat
        {
            UserId = creatorId,
            ChatId = chat.Id,
            Role = ChatRole.Owner,
            JoinedAt = DateTime.UtcNow,
            User = creator!,
            Chat = chat
        };

        chat.UserChats?.Add(ownerUserChat);

        foreach (var memberUserId in memberUserIds)
        {
            var member = await _userRepository.GetByIdAsync(memberUserId);
            var memberUserChat = new UserChat
            {
                UserId = memberUserId,
                ChatId = chat.Id,
                Role = ChatRole.Member,
                JoinedAt = DateTime.UtcNow,
                User = member!,
                Chat = chat
            };

            chat.UserChats?.Add(memberUserChat);
        }

        await _chatRepository.AddAsync(chat);

        return chat;
    }

    public async Task<VinhChat> CreateChannelChatAsync(Guid creatorId, List<Guid> viewerUserIds)
    {
        var chat = new VinhChat
        {
            Id = Guid.NewGuid(),
            ChatType = ChatType.Channel,
            Title = "Channel Chat"
        };

        var creator = await _userRepository.GetByIdAsync(creatorId);
        var ownerUserChat = new UserChat
        {
            UserId = creatorId,
            ChatId = chat.Id,
            Role = ChatRole.Owner,
            JoinedAt = DateTime.UtcNow,
            User = creator!,
            Chat = chat
        };

        chat.UserChats?.Add(ownerUserChat);

        foreach (var viewerUserId in viewerUserIds)
        {
            var viewer = await _userRepository.GetByIdAsync(viewerUserId);
            var memberUserChat = new UserChat
            {
                UserId = viewerUserId,
                ChatId = chat.Id,
                Role = ChatRole.Viewer,
                JoinedAt = DateTime.UtcNow,
                User = viewer!,
                Chat = chat
            };

            chat.UserChats?.Add(memberUserChat);
        }

        await _chatRepository.AddAsync(chat);

        return chat;
    }
}