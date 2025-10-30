using VinhManageFiles.Domain.Entities;

namespace VinhManageFiles.Application.Common.Interfaces;

public interface IChatService
{
    Task<VinhChat> CreatePrivateChatAsync(Guid firstUserId, Guid secondUserId);
    Task<VinhChat> CreateGroupChatAsync(Guid creatorUserId, List<Guid> memberUserIds);
    Task<VinhChat> CreateChannelChatAsync(Guid creatorUserId, List<Guid> viewerUserIds);
}