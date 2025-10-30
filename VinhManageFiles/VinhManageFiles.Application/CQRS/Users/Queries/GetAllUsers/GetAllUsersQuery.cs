using MediatR;
using VinhManageFiles.Domain.Entities;

namespace VinhManageFiles.Application.CQRS.Users.Queries.GetAllUsers;

public record GetAllUsersQuery() : IRequest<IEnumerable<User>>;
