using MediatR;
using VinhManageFiles.Application.Common.Models.ChatDTOs;

namespace VinhManageFiles.Application.CQRS.Chats.Commands.UpdateChat;

public record UpdateChatCommand(UpdateChatDto UpdateChat, Guid UserId) : IRequest<bool>;
