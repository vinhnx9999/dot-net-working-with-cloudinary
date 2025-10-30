using VinhManageFiles.Application.Common.Interfaces;
using VinhManageFiles.Application.Common.Models.UserDTOs;
using VinhManageFiles.Domain.Interfaces;
namespace VinhManageFiles.Application.Services;

public class AccountService(IUserService userService, IUserRepository userRepository, IJwtProvider jwtProvider) : IAccountService
{
    private readonly IUserService _userService = userService;
    private readonly IUserRepository _userRepository = userRepository;
    private readonly IJwtProvider _jwtProvider = jwtProvider;

    public async Task<string> SignUp(CreateUserDto? signUpDto)
    {
        try
        {
            var userId = await _userService.Create(signUpDto);

            var user = await _userRepository.GetByIdAsync(userId) ?? throw new ArgumentNullException();
            var token = _jwtProvider.GenerateToken(user);

            return token;
        }
        catch (Exception e)
        {
            throw new Exception(e.Message);
        }
    }

    public async Task<string> SignIn(SignInDto? signInDto)
    {
        var isValidUser = await _userService.IsExist(signInDto);

        if (!isValidUser)
        {
            throw new Exception("Not valid user!");
        }

        var user = await _userRepository.GetByUserNameAsync(signInDto?.Username) ?? throw new Exception("Not found user");
        var token = _jwtProvider.GenerateToken(user);

        return token;
    }
}
