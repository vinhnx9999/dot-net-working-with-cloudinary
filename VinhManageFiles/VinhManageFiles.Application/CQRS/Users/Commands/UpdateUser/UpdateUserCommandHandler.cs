using MediatR;
using VinhManageFiles.Application.Common.Interfaces;

namespace VinhManageFiles.Application.CQRS.Users.Commands.UpdateUser;

public class UpdateUserCommandHandler(IUserService userService) : IRequestHandler<UpdateUserCommand, bool>
{
    private readonly IUserService _userService = userService;

    public async Task<bool> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
    {
        var result = await _userService.Update(request.UpdateUser);

        return result;
    }
}