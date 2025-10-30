using VinhManageFiles.Application.Common.Interfaces;
using VinhManageFiles.Application.Common.Models.UserDTOs;
using VinhManageFiles.Domain.Entities;
using VinhManageFiles.Domain.Interfaces;
namespace VinhManageFiles.Application.Services;

public class UserService(IUserRepository userRepository, IPasswordHasher passwordHasher) : IUserService  
{
    private readonly IUserRepository _userRepository = userRepository;
    private readonly IPasswordHasher _passwordHasher = passwordHasher;

    public async Task<Guid> Create(CreateUserDto? signUpDto)
    {
        ArgumentNullException.ThrowIfNull(signUpDto);

        var existingUser = await _userRepository.GetByUserNameAsync(signUpDto.UserName);

        if (existingUser != null)
        {
            throw new InvalidOperationException("GetUser with this username already exists.");
        }

        var hashedPassword = _passwordHasher.VinhHash(signUpDto.Password);

        var newUser = new User
        {
            Id = Guid.NewGuid(),
            FirstName = signUpDto.FirstName,
            LastName = signUpDto.LastName,
            Username = signUpDto.UserName,
            Email = signUpDto.Email,
            AccountCreatedAt = DateTime.UtcNow,
            PasswordHash = hashedPassword
        };

        await _userRepository.AddAsync(newUser);

        return newUser.Id;
    }

    public async Task<bool> IsExist(SignInDto? signInDto)
    {
        ArgumentNullException.ThrowIfNull(signInDto);

        var user = await _userRepository.GetByUserNameAsync(signInDto.Username);

        if (user == null)
        {
            return false;
        }

        var isPasswordValid = _passwordHasher.Verify(signInDto.Password, user.PasswordHash);

        return isPasswordValid;
    }

    public async Task<User?> GetUserByIdAsync(Guid userId) => await _userRepository.GetByIdAsync(userId);

    public async Task<bool> Update(User user)
    {
        var existingUser = await _userRepository.GetByIdAsync(user.Id);

        if (existingUser == null)
        {
            return false;
        }

        existingUser.FirstName = user.FirstName;
        existingUser.LastName = user.LastName;
        existingUser.Email = user.Email;
        existingUser.Bio = user.Bio;

        try
        {
            await _userRepository.UpdateAsync(existingUser);
            return true;
        }
        catch
        {
        }

        return false;
    }
}