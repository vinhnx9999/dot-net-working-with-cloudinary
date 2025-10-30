using MediatR;
using VinhManageFiles.Domain.Entities;

namespace VinhManageFiles.Application.CQRS.Chats.Commands.CreateChat;

public record CreateChatCommand(VinhChat Chat, List<string> Usernames, Guid CreatorId) : IRequest<VinhChat>;
