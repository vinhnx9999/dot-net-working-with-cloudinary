using MediatR;
using VinhManageFiles.Application.Common.Models.UserDTOs;

namespace VinhManageFiles.Application.CQRS.Users.Commands.SignIn;

public class SignInCommand(SignInDto signInDto) : IRequest<string?>
{
    public SignInDto SignInDto { get; set; } = signInDto;
}
