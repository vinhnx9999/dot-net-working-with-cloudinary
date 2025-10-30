using MediatR;
using VinhManageFiles.Application.Common.Models.UserDTOs;

namespace VinhManageFiles.Application.CQRS.Users.Commands.AddUser;

public class AddUserCommand(CreateUserDto createUser) : IRequest<string?>
{
    public CreateUserDto CreateUser { get; set; } = createUser;
}
