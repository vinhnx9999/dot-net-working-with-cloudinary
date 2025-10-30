using MediatR;
using VinhManageFiles.Application.Common.Interfaces;

namespace VinhManageFiles.Application.CQRS.Users.Commands.AddUser;

public class AddUserCommandHandler(IAccountService accountService) : IRequestHandler<AddUserCommand, string?>
{
    private readonly IAccountService _accountService = accountService;

    public async Task<string?> Handle(AddUserCommand request, CancellationToken cancellationToken)
    {
        var token = await _accountService.SignUp(request.CreateUser);

        return token;
    }
}