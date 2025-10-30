using VinhManageFiles.Application.Common.Models.UserDTOs;

namespace VinhManageFiles.Application.Common.Interfaces;

public interface IAccountService
{
    Task<string> SignUp(CreateUserDto? signUpDto);
    Task<string> SignIn(SignInDto signInDto);
}