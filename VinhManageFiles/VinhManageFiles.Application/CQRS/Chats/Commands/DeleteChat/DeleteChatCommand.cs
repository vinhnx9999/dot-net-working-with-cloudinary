using MediatR;

namespace VinhManageFiles.Application.CQRS.Chats.Commands.DeleteChat;

public record DeleteChatCommand(Guid ChatId, Guid UserId) : IRequest<bool>;
