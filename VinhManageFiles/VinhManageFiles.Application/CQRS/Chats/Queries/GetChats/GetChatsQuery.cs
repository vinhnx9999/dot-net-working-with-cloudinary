using MediatR;
using VinhManageFiles.Application.Common.Models.ChatDTOs;

namespace VinhManageFiles.Application.CQRS.Chats.Queries.GetChats;

public record GetChatsQuery(Guid UserId) : IRequest<IEnumerable<GetChatSidebarDto>>;
