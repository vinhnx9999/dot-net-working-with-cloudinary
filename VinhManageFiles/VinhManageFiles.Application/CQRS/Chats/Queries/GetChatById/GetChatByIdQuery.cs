using MediatR;
using VinhManageFiles.Domain.Entities;

namespace VinhManageFiles.Application.CQRS.Chats.Queries.GetChatById;

public record GetChatByIdQuery(Guid ChatId, Guid UserId) : IRequest<VinhChat?>;
