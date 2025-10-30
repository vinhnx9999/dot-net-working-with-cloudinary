using MediatR;
using VinhManageFiles.Domain.Entities;

namespace VinhManageFiles.Application.CQRS.Users.Queries.GetUserById;

public record GetUserByIdQuery(Guid Id) : IRequest<User?>;
