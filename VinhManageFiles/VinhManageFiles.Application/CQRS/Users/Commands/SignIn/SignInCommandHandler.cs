using MediatR;
using VinhManageFiles.Application.Common.Interfaces;

namespace VinhManageFiles.Application.CQRS.Users.Commands.SignIn;

public class SignInCommandHandler(IAccountService accountService) : IRequestHandler<SignInCommand, string?>
{
    private readonly IAccountService _accountService = accountService;

    public async Task<string?> Handle(SignInCommand request, CancellationToken cancellationToken)
    {
        var token = await _accountService.SignIn(request.SignInDto);

        return token;
    }
}
