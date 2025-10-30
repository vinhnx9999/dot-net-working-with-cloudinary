using VinhManageFiles.Application.Common.Models.UserDTOs;
using VinhManageFiles.Domain.Entities;

namespace VinhManageFiles.Application.Common.Interfaces;

public interface IUserService
{
    Task<Guid> Create(CreateUserDto? signUpDto);
    Task<bool> IsExist(SignInDto? signInDto);
    Task<User?> GetUserByIdAsync(Guid userId);
    Task<bool> Update(User user);
}
