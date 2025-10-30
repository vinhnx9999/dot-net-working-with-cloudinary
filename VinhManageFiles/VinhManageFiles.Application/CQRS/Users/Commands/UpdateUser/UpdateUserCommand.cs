using MediatR;
using VinhManageFiles.Domain.Entities;

namespace VinhManageFiles.Application.CQRS.Users.Commands.UpdateUser;

public class UpdateUserCommand(User updateUser) : IRequest<bool>
{
    public User UpdateUser { get; set; } = updateUser;
}
